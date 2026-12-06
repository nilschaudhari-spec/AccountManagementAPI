using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.CrossCutting.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Serilog.Filters;

namespace AccountManagementService.CrossCutting.Logging
{
    [NoLog]
    public static class SerilogBootstrap
    {
        public static WebApplicationBuilder AddEnterpriseLogging(this WebApplicationBuilder builder)
        {
            var jsonFormatter = new FlatJsonFormatter();

            var logBaseDir = ResolveLogBaseDirectory(builder.Configuration["Logging:LogPath"]);
            Directory.CreateDirectory(logBaseDir);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithProperty(LogCategoryConstants.PropertyName, LogCategoryConstants.Business)
                .Enrich.With(new AmbientRecordEnricher())

                // 1. Console Sink (Information+)
                .WriteTo.Console(
                    restrictedToMinimumLevel: LogEventLevel.Information,
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{LogCategory}] {Message:lj}{NewLine}{Exception}")

                // 2. Audit Log File (JSON, 365 days retention)
                .WriteTo.Logger(lc => lc
                    .Filter.ByIncludingOnly(Matching.WithProperty(LogCategoryConstants.PropertyName, LogCategoryConstants.Audit))
                    .WriteTo.Async(a => a.File(
                        formatter: jsonFormatter,
                        path: Path.Combine(logBaseDir, "audit", "audit-.json"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 365,
                        flushToDiskInterval: TimeSpan.FromSeconds(1),
                        shared: true)))

                // 3. Business Log File (JSON, Information+, 60 days retention, 100MB roll)
                .WriteTo.Logger(lc => lc
                    .Filter.ByIncludingOnly(e =>
                        e.Level >= LogEventLevel.Information &&
                        (Matching.WithProperty(LogCategoryConstants.PropertyName, LogCategoryConstants.Business)(e) ||
                         Matching.FromSource("EnterpriseApi")(e)))
                    .WriteTo.Async(a => a.File(
                        formatter: jsonFormatter,
                        path: Path.Combine(logBaseDir, "business", "business-.json"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 60,
                        fileSizeLimitBytes: 100 * 1024 * 1024,
                        rollOnFileSizeLimit: true)))

                // 4. Debug Log File (JSON, Debug/Verbose, 7 days retention, 2MB roll)
                .WriteTo.Logger(lc => lc
                    .Filter.ByIncludingOnly(e =>
                        e.Level <= LogEventLevel.Debug ||
                        Matching.WithProperty(LogCategoryConstants.PropertyName, LogCategoryConstants.Debug)(e))
                    .WriteTo.Async(a => a.File(
                        formatter: jsonFormatter,
                        path: Path.Combine(logBaseDir, "debug", "debug-.json"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 7,
                        fileSizeLimitBytes: 2 * 1024 * 1024,
                        rollOnFileSizeLimit: true)))
                .CreateLogger();

            builder.Logging.ClearProviders();
            builder.Host.UseSerilog(Log.Logger, dispose: true);

            builder.Services.AddScoped<IAuditLogger, AuditLogger>();

            return builder;
        }

        public static WebApplication UseEnterpriseLogging(this WebApplication app)
        {
            var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
            AppLoggerProvider.Initialize(loggerFactory);
            return app;
        }

        private static string ResolveLogBaseDirectory(string? configuredPath)
        {
            if (string.IsNullOrWhiteSpace(configuredPath))
                return Path.Combine(AppContext.BaseDirectory, "logs");

            var trimmed = configuredPath.Trim();
            if (trimmed.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
                throw new InvalidOperationException("Logging:LogPath contains invalid path characters.");

            return Path.IsPathRooted(trimmed)
                ? Path.GetFullPath(trimmed)
                : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, trimmed));
        }
    }
}
