using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.ClientDetails
{
    public class ClientDetailsRequest
    {
        public long IcdSerialNo { get; set; }
        public string? IcdRskCtgry { get; set; }
        public string? IcdGstRegistered { get; set; }
        [Sensitive] public string? IcdGstin { get; set; }
        public string? IcdGstSpclExemption { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string? IcdBrkgMdlFlg { get; set; }
    }

    public class ClientDetailsRequestValidator : AbstractValidator<ClientDetailsRequest>
    {
        public ClientDetailsRequestValidator()
        {
            RuleFor(x => x.IcdSerialNo).GreaterThan(0);

            RuleFor(x => x.IcdRskCtgry)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdRskCtgry));

            RuleFor(x => x.IcdGstRegistered)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdGstRegistered));

            RuleFor(x => x.IcdGstin)
                .Matches(@"\A[A-Za-z0-9]{1,20}\z")
                .WithMessage("Invalid GSTIN format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdGstin));

            RuleFor(x => x.IcdGstSpclExemption)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdGstSpclExemption));

            RuleFor(x => x.PageName)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.IcdBrkgMdlFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdBrkgMdlFlg));
        }
    }
}
