using AccountManagementService.Business.Features.AccountInfo;
using AccountManagementService.Business.Features.Accounts;
using AccountManagementService.Business.Features.AddressDetails;
using AccountManagementService.Business.Features.AgreementDetails;
using AccountManagementService.Business.Features.Cersai;
using AccountManagementService.Business.Features.ClientDetails;
using AccountManagementService.Business.Features.CustomerAccountInfo;
using AccountManagementService.Business.Features.CustomerAddressInfo;
using AccountManagementService.Business.Features.DpDataPush;
using AccountManagementService.Business.Features.EclsReenable;
using AccountManagementService.Business.Features.FnoCdxValidation;
using AccountManagementService.Business.Features.GenerateInsta;
using AccountManagementService.Business.Features.GenerateOio;
using AccountManagementService.Business.Features.IdentificationDetails;
using AccountManagementService.Business.Features.KraDetails;
using AccountManagementService.Business.Features.MobileValidation;
using AccountManagementService.Business.Features.NameDob;
using AccountManagementService.Business.Features.NonIciciAccount;
using AccountManagementService.Business.Features.NpsInternalTransfer;
using AccountManagementService.Business.Features.NpsRegistration;
using AccountManagementService.Business.Features.NriMatchScheme;
using AccountManagementService.Business.Features.OnlineProductUpgrade;
using AccountManagementService.Business.Features.PersonalDetails;
using AccountManagementService.Business.Features.SelfHelpRekyc;
using AccountManagementService.Business.Features.Ucc;
using AccountManagementService.Business.Features.UccDetails;
using Microsoft.Extensions.DependencyInjection;

namespace AccountManagementService.Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            // Repositories
            //.AddScoped<IAccountRepository, AccountRepository>();

            // Services
            services.AddScoped<IAcc, Acc>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IUccRedownloadService, UccRedownloadService>();
            services.AddScoped<INameDobService, NameDobService>();
            services.AddScoped<IMobileValidationService, MobileValidationService>();
            services.AddScoped<IEclsReenableService, EclsReenableService>();
            services.AddScoped<ICersaiReqDtlsService, CersaiReqDtlsService>();
            services.AddScoped<INonIciciAccountService, NonIciciAccountService>();
            services.AddScoped<IFnoCdxValidationService, FnoCdxValidationService>();
            services.AddScoped<IPersonalDetailsService, PersonalDetailsService>();
            services.AddScoped<IClientDetailsService, ClientDetailsService>();
            services.AddScoped<IKraDetailsService, KraDetailsService>();
            services.AddScoped<IAddressDetailsService, AddressDetailsService>();
            services.AddScoped<IIdentificationDetailsService, IdentificationDetailsService>();
            services.AddScoped<IAccountInfoService, AccountInfoService>();
            services.AddScoped<IGenerateOioService, GenerateOioService>();
            services.AddScoped<IGenerateInstaService, GenerateInstaService>();
            services.AddScoped<IUccDetailsService, UccDetailsService>();
            services.AddScoped<IAgreementDetailsService, AgreementDetailsService>();
            services.AddScoped<ICustomerAddressInfoService, CustomerAddressInfoService>();
            services.AddScoped<INpsInternalTransferService, NpsInternalTransferService>();
            services.AddScoped<INpsRegistrationService, NpsRegistrationService>();
            services.AddScoped<IOnlineProductUpgradeService, OnlineProductUpgradeService>();
            services.AddScoped<ICustomerAccountInfoService, CustomerAccountInfoService>();
            services.AddScoped<ISelfHelpRekycService, SelfHelpRekycService>();
            services.AddScoped<IDpDataPushService, DpDataPushService>();
            services.AddScoped<INriMatchSchemeService, NriMatchSchemeService>();

            return services;
        }
    }
}
