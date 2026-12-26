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
            services.AddScoped<INonIciciAccountRepository, NonIciciAccountRepository>();
            services.AddScoped<IFnoCdxValidationRepository, FnoCdxValidationRepository>();
            services.AddScoped<IPersonalDetailsRepository, PersonalDetailsRepository>();
            services.AddScoped<IClientDetailsRepository, ClientDetailsRepository>();
            services.AddScoped<IKraDetailsRepository, KraDetailsRepository>();
            services.AddScoped<IAddressDetailsRepository, AddressDetailsRepository>();
            services.AddScoped<IIdentificationDetailsRepository, IdentificationDetailsRepository>();
            services.AddScoped<IAccountInfoRepository, AccountInfoRepository>();
            services.AddScoped<IGenerateOioRepository, GenerateOioRepository>();
            services.AddScoped<IGenerateInstaRepository, GenerateInstaRepository>();
            services.AddScoped<IUccDetailsRepository, UccDetailsRepository>();
            services.AddScoped<IAgreementDetailsRepository, AgreementDetailsRepository>();
            services.AddScoped<ICustomerAddressInfoRepository, CustomerAddressInfoRepository>();
            services.AddScoped<INpsInternalTransferRepository, NpsInternalTransferRepository>();
            services.AddScoped<INpsRegistrationRepository, NpsRegistrationRepository>();
            services.AddScoped<IOnlineProductUpgradeRepository, OnlineProductUpgradeRepository>();
            services.AddScoped<ICustomerAccountInfoRepository, CustomerAccountInfoRepository>();
            services.AddScoped<ISelfHelpRekycRepository, SelfHelpRekycRepository>();
            services.AddScoped<IDpDataPushRepository, DpDataPushRepository>();
            services.AddScoped<INriMatchSchemeRepository, NriMatchSchemeRepository>();

            services.AddHealthChecks().AddCheck<OracleHealthCheck>("oracle", tags: ["ready"]);
            return services;
        }
    }
}
