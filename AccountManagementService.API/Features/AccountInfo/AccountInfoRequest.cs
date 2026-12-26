using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.AccountInfo
{
    public class AccountInfoRequest
    {
        public long IaiSerialNo { get; set; }
        public string? IaiType { get; set; }
        [Sensitive] public string? IaiBnkAccountNo { get; set; }
        [Sensitive] public string? IaiMatchAccountNo { get; set; }
        public DateTime? IaiMatchAccountOpenDt { get; set; }
        public long? IaiMatchAccountStatus { get; set; }
        public string Caller { get; set; } = string.Empty;
        public string? IaiBnkBranchCd { get; set; }
        public string? IaiBnkAccountType { get; set; }
        public DateTime? IaiBnkAccountOpenDt { get; set; }
        public string? IaiBnkAccountFlag { get; set; }
    }

    public class AccountInfoRequestValidator : AbstractValidator<AccountInfoRequest>
    {
        public AccountInfoRequestValidator()
        {
            RuleFor(x => x.IaiSerialNo).GreaterThan(0);

            RuleFor(x => x.IaiType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiType));

            RuleFor(x => x.IaiBnkAccountNo)
                .Matches(@"\A[A-Za-z0-9\-]{4,40}\z")
                .WithMessage("Invalid bank account number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkAccountNo));

            RuleFor(x => x.IaiMatchAccountNo)
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .WithMessage("Invalid match account number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiMatchAccountNo));

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.IaiBnkBranchCd)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkBranchCd));

            RuleFor(x => x.IaiBnkAccountType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkAccountType));

            RuleFor(x => x.IaiBnkAccountFlag)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkAccountFlag));
        }
    }
}
