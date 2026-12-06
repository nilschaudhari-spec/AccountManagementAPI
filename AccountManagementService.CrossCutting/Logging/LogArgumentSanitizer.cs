using AccountManagementService.CrossCutting.Attributes;
using Microsoft.AspNetCore.Http;
using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using System.Data;
using System.IO.Pipelines;
using System.Text.RegularExpressions;

namespace AccountManagementService.CrossCutting.Logging
{
    [NoLog]
    public static partial class LogArgumentSanitizer
    {
        // CWE-532: never write secrets / PII into logs. Matches on the parameter NAME.
        [GeneratedRegex("pass(word)?|pwd|secret|token|api[-_]?key|authorization|credential|cvv|card(number|no)?|aadhaar|ssn|otp|^pin$|pan(no)?|dob|birth(date|day)?|holder[-_]?name|full[-_]?name|balance|email|mobile|phone|match[-_]?acc",
            RegexOptions.IgnoreCase | RegexOptions.Compiled)]
        private static partial Regex SensitiveNameRegex();

        public const string Redacted = "***REDACTED***";

        public static bool ShouldLogValue(object? value)
        {
            if (value is null or string)
                return true;

            // 1. Block Collections, DataTables, and CancellationTokens
            if (value is DataTable or DataSet or IEnumerable or CancellationToken)
                return false;

            // 2. Block ASP.NET Core HTTP / Stream / DI objects (prevents massive graph serialization & crashes!)
            if (value is HttpContext or HttpRequest or HttpResponse or Stream or PipeReader or PipeWriter or IServiceProvider or Delegate)
                return false;

            // 3. Block any Microsoft.AspNetCore.* or System.Reflection.* framework types
            var ns = value.GetType().Namespace;
            if (ns != null && (ns.StartsWith("Microsoft.AspNetCore") || ns.StartsWith("System.Reflection")))
                return false;

            return true;
        }

        public static Dictionary<string, object?>? NullIfEmpty(Dictionary<string, object?> args)
            => args.Count > 0 ? args : null;

        public static Dictionary<string, object?>? Sanitize(Dictionary<string, object?>? rawArgs)
        {
            if (rawArgs == null || rawArgs.Count == 0)
                return null;

            var sanitized = new Dictionary<string, object?>();

            foreach (var (key, value) in rawArgs)
            {
                if (SensitiveNameRegex().IsMatch(key))
                {
                    sanitized[key] = Redacted;
                }
                else if (ShouldLogValue(value))
                {
                    sanitized[key] = Mask(value);
                }
            }

            return sanitized.Count > 0 ? sanitized : null;
        }

        public static object? SanitizeResult(object? result)
        {
            if (result == null || !ShouldLogValue(result))
                return null;

            return Mask(result);
        }

        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> ReadableProps = new();

        /// <summary>Recursively redacts properties marked [Sensitive] on DTOs and collections before they reach the log.</summary>
        public static object? Mask(object? value)
            => MaskInternal(value, depth: 0, new HashSet<object>(ReferenceEqualityComparer.Instance));

        private static object? MaskInternal(object? value, int depth, HashSet<object> visited)
        {
            if (value is null or string) return value;

            var type = value.GetType();
            if (type.IsPrimitive || type.IsEnum || value is decimal or DateTime or DateTimeOffset or DateOnly or TimeOnly or Guid)
                return value;

            if (depth >= 5) return "[MAX_DEPTH]";
            if (!type.IsValueType && !visited.Add(value)) return "[CIRCULAR]";

            try
            {
                if (value is IDictionary dict)
                {
                    var sanitizedDict = new Dictionary<string, object?>();
                    foreach (DictionaryEntry entry in dict)
                    {
                        var key = entry.Key?.ToString() ?? string.Empty;
                        sanitizedDict[key] = SensitiveNameRegex().IsMatch(key)
                            ? Redacted
                            : MaskInternal(entry.Value, depth + 1, visited);
                    }
                    return sanitizedDict;
                }

                if (value is IEnumerable seq)
                {
                    var items = new List<object?>();
                    foreach (var item in seq)
                    {
                        if (!ShouldLogValue(item) && item is not IEnumerable) continue;
                        items.Add(MaskInternal(item, depth + 1, visited));
                    }
                    return items;
                }

                var props = ReadableProps.GetOrAdd(type, static t =>
                    t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                     .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                     .ToArray());

                var masked = new Dictionary<string, object?>(props.Length);
                foreach (var p in props)
                {
                    if (p.IsDefined(typeof(SensitiveAttribute), true) ||
                        p.IsDefined(typeof(NoLogAttribute), true) ||
                        SensitiveNameRegex().IsMatch(p.Name))
                    {
                        masked[p.Name] = Redacted;
                        continue;
                    }

                    var propVal = p.GetValue(value);
                    masked[p.Name] = propVal is null || ShouldLogValue(propVal) || propVal is IEnumerable
                        ? MaskInternal(propVal, depth + 1, visited)
                        : Redacted;
                }
                return masked;
            }
            finally
            {
                if (!type.IsValueType) visited.Remove(value);
            }
        }

    }


}
