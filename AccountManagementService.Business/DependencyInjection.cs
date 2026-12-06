using AccountManagementService.Business.Features.Accounts;
using AccountManagementService.Business.Features.Cersai;
using AccountManagementService.Business.Features.EclsReenable;
using AccountManagementService.Business.Features.MobileValidation;
using AccountManagementService.Business.Features.NameDob;
using AccountManagementService.Business.Features.Ucc;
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

            return services;
        }
    }
}
