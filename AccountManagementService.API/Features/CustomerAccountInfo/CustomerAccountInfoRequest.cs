using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.CustomerAccountInfo
{
    public class CustomerAccountInfoRequest
    {
        public long IaiSerialNo { get; set; }
        public string? IaiType { get; set; }
        [Sensitive] public string? IaiBnkAccountNo { get; set; }
        [Sensitive] public string? IaiBnkCustomerId { get; set; }
        public string? IaiBnkBranchCd { get; set; }
        public string? IaiBnkAccountType { get; set; }
        public string? IaiBnkAccountExNewFlg { get; set; }
        public DateTime? IaiBnkAccountOpenDt { get; set; }
        public string? IaiIkitFlg { get; set; }
        public long? IaiBnkAccountStatus { get; set; }
        [Sensitive] public string? IaiMatchAccountNo { get; set; }
        public DateTime? IaiMatchAccountOpenDt { get; set; }
        public long? IaiMatchAccountStatus { get; set; }
        public string? DelFlag { get; set; }
        public string Caller { get; set; } = string.Empty;
        public string? MckrFlag { get; set; }
        public string? IaimRemark { get; set; }
        public string? IcadUpgrdSerialNo { get; set; }
        public string? IaiCpCode { get; set; }
        public long? IaiClassDownloadRunNo { get; set; }
        public string? IaiBnkAccountFlag { get; set; }
        public string? IaiBankType { get; set; }
    }

    public class CustomerAccountInfoRequestValidator : AbstractValidator<CustomerAccountInfoRequest>
    {
        public CustomerAccountInfoRequestValidator()
        {
            RuleFor(x => x.IaiSerialNo).GreaterThan(0);

            RuleFor(x => x.IaiType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiType));

            RuleFor(x => x.IaiBnkAccountNo)
                .Matches(@"\A[A-Za-z0-9\-]{4,40}\z")
                .WithMessage("Invalid bank account number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkAccountNo));

            RuleFor(x => x.IaiBnkCustomerId)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkCustomerId));

            RuleFor(x => x.IaiBnkBranchCd)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkBranchCd));

            RuleFor(x => x.IaiBnkAccountType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkAccountType));

            RuleFor(x => x.IaiBnkAccountExNewFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkAccountExNewFlg));

            RuleFor(x => x.IaiIkitFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiIkitFlg));

            RuleFor(x => x.IaiMatchAccountNo)
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .WithMessage("Invalid match account number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiMatchAccountNo));

            RuleFor(x => x.DelFlag)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.DelFlag));

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.MckrFlag)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.MckrFlag));

            RuleFor(x => x.IaimRemark)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaimRemark));

            RuleFor(x => x.IcadUpgrdSerialNo)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcadUpgrdSerialNo));

            RuleFor(x => x.IaiCpCode)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiCpCode));

            RuleFor(x => x.IaiBnkAccountFlag)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBnkAccountFlag));

            RuleFor(x => x.IaiBankType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IaiBankType));
        }
    }
}
