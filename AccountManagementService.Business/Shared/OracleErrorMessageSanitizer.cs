using System.Text.RegularExpressions;
using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.CrossCutting.Logging;

namespace AccountManagementService.Business.Shared
{
    /// <summary>
    /// Prevents raw Oracle error text (e.g. ORA-XXXXX, PL/SQL stack traces) returned via OUT
    /// parameters from leaking schema or database internals to API clients.
    /// </summary>
    [NoLog]
    internal static partial class OracleErrorMessageSanitizer
    {
        private const string GenericFailureMessage = "The request could not be processed.";

        [GeneratedRegex(@"(ORA-\d{4,5}|PLS-\d{4,5}|PL/SQL|TNS-\d{4,5}|SP2-\d{4})", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
        private static partial Regex OracleInternalPattern();

        public static string? Sanitize(string? raw, IAppLogger logger, string procedureName)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            var trimmed = raw.Trim();
            if (OracleInternalPattern().IsMatch(trimmed))
            {
                logger.BusinessWarning("Sanitized internal Oracle error text from {Procedure}: {RawError}", procedureName, trimmed);
                return GenericFailureMessage;
            }

            return trimmed;
        }
    }
}
