using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.CrossCutting.Constants;
using Microsoft.Extensions.Logging;

namespace AccountManagementService.CrossCutting.Logging
{
    [NoLog]
    public class AppLogger<T> : IAppLogger<T>
    {
        private const string BusinessCategory = "Business";
        private const string AuditCategory = "Audit";
        private const string DebugCategory = "Debug";

        private readonly ILogger<T> _logger;

        public AppLogger(ILogger<T> logger) => _logger = logger;

        private IDisposable? BeginCategoryScope(string category)
            => _logger.BeginScope(new Dictionary<string, object> { [LogCategoryConstants.PropertyName] = category });

        // --- Business ---
        public void BusinessInfo(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(BusinessCategory);
            _logger.LogInformation(message, args);
        }

        public void BusinessWarning(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(BusinessCategory);
            _logger.LogWarning(message, args);
        }

        public void BusinessWarning(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(BusinessCategory);
            _logger.LogWarning(ex, message, args);
        }

        public void BusinessError(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(BusinessCategory);
            _logger.LogError(message, args);
        }

        public void BusinessError(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(BusinessCategory);
            _logger.LogError(ex, message, args);
        }

        public void BusinessFatal(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(BusinessCategory);
            _logger.LogCritical(ex, message, args);
        }

        // --- Audit ---
        public void AuditInfo(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(AuditCategory);
            _logger.LogInformation(message, args);
        }

        public void AuditWarning(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(AuditCategory);
            _logger.LogWarning(message, args);
        }

        public void AuditWarning(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(AuditCategory);
            _logger.LogWarning(ex, message, args);
        }

        public void AuditError(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(AuditCategory);
            _logger.LogError(message, args);
        }

        public void AuditError(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(AuditCategory);
            _logger.LogError(ex, message, args);
        }

        public void AuditFatal(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(AuditCategory);
            _logger.LogCritical(ex, message, args);
        }

        // --- Dev / Debug ---
        public void DevDebug(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(DebugCategory);
            _logger.LogDebug(message, args);
        }

        public void DevInfo(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(DebugCategory);
            _logger.LogInformation(message, args);
        }

        public void DevWarning(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(DebugCategory);
            _logger.LogWarning(message, args);
        }

        public void DevWarning(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(DebugCategory);
            _logger.LogWarning(ex, message, args);
        }

        public void DevError(string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(DebugCategory);
            _logger.LogError(message, args);
        }

        public void DevError(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(DebugCategory);
            _logger.LogError(ex, message, args);
        }

        public void DevFatal(Exception? ex, string message, params object?[] args)
        {
            using var _ = BeginCategoryScope(DebugCategory);
            _logger.LogCritical(ex, message, args);
        }
    }
}
