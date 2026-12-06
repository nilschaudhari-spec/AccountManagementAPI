using AccountManagementService.Data.Oracle;
using AccountManagementService.Data.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AccountManagementService.Data
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddOracleData(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<OracleOptions>()
                .Bind(configuration.GetSection(OracleOptions.SectionName))
                .Configure(options =>
                {
                    var fromJson = configuration.GetSection("AllowedProcedures").Get<string[]>();
                    if (fromJson is not null)
                    {
                        options.AllowedProcedures = fromJson
                            .Where(p => !string.IsNullOrWhiteSpace(p))
                            .Select(p => p.Trim())
                            .ToArray();
                    }
                })
                .ValidateDataAnnotations()
                .ValidateOnStart();            // fail fast if the connection string is missing

            services.AddSingleton<IOracleConnectionFactory, OracleConnectionFactory>();
            services.AddScoped<IStoredProcedureExecutor, StoredProcedureExecutor>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IUccRedownloadRepository, UccRedownloadRepository>();
            services.AddScoped<INameDobRepository, NameDobRepository>();
            services.AddScoped<IMobileValidationRepository, MobileValidationRepository>();
            services.AddScoped<IEclsReenableRepository, EclsReenableRepository>();
            services.AddScoped<ICersaiReqDtlsRepository, CersaiReqDtlsRepository>();

            services.AddHealthChecks().AddCheck<OracleHealthCheck>("oracle", tags: ["ready"]);
            return services;
        }
    }
}
