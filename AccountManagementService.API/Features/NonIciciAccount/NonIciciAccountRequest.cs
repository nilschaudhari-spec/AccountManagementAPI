using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.NonIciciAccount
{
    public class NonIciciAccountRequest
    {
        public long InaiSerialNo { get; set; }
        public long? InaiBnkCode { get; set; }
        [Sensitive] public string InaiBnkAccountNo { get; set; } = string.Empty;
        public string? InaiBnkBranchName { get; set; }
        public string? InaiType { get; set; }
        public string? InaiMicrCd { get; set; }
        public string? InaiDefaultAccountFlg { get; set; }
        public string? InaiActiveFlg { get; set; }
        public string? InaiTypeOfProofMi { get; set; }
        public string? InaiOtherRemarks { get; set; }
        public string? InaiAccTyp { get; set; }
        public string? InaiIfscCd { get; set; }
        public string Mode { get; set; } = string.Empty;
        public string Caller { get; set; } = string.Empty;
        [Sensitive] public string? InaiCustFullName { get; set; }
        public string? InaiBankCity { get; set; }
        public long? OldInaiBnkCode { get; set; }
        public string? MandateFlag { get; set; }
        [Sensitive] public string? InaiVpa { get; set; }
        public string? InaiUpiStatus { get; set; }
        public string InaiNonMfMndtFlg { get; set; } = "N";
    }

    public class NonIciciAccountRequestValidator : AbstractValidator<NonIciciAccountRequest>
    {
        public NonIciciAccountRequestValidator()
        {
            RuleFor(x => x.InaiSerialNo).GreaterThan(0);
            RuleFor(x => x.InaiBnkCode).GreaterThan(0).When(x => x.InaiBnkCode.HasValue);
            RuleFor(x => x.OldInaiBnkCode).GreaterThan(0).When(x => x.OldInaiBnkCode.HasValue);

            RuleFor(x => x.InaiBnkAccountNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9\-]{4,40}\z")
                .WithMessage("Invalid bank account number format.");

            RuleFor(x => x.InaiBnkBranchName)
                .Matches(@"\A[\p{L}\p{N} .,'&()\-/]{1,150}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiBnkBranchName));

            RuleFor(x => x.InaiType)
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiType));

            RuleFor(x => x.InaiMicrCd)
                .Matches(@"\A[A-Za-z0-9]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiMicrCd));

            RuleFor(x => x.InaiDefaultAccountFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiDefaultAccountFlg));

            RuleFor(x => x.InaiActiveFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiActiveFlg));

            RuleFor(x => x.InaiTypeOfProofMi)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiTypeOfProofMi));

            RuleFor(x => x.InaiOtherRemarks)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiOtherRemarks));

            RuleFor(x => x.InaiAccTyp)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiAccTyp));

            RuleFor(x => x.InaiIfscCd)
                .Matches(@"\A[A-Za-z0-9]{4,20}\z")
                .WithMessage("Invalid IFSC code format.")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiIfscCd));

            RuleFor(x => x.Mode)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9]{1,10}\z");

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_]{1,50}\z");

            RuleFor(x => x.InaiCustFullName)
                .Matches(@"\A[\p{L}][\p{L}\p{M} .'\-]{1,199}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiCustFullName));

            RuleFor(x => x.InaiBankCity)
                .Matches(@"\A[\p{L}\p{N} .'\-]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiBankCity));

            RuleFor(x => x.MandateFlag)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.MandateFlag));

            RuleFor(x => x.InaiVpa)
                .Matches(@"\A[A-Za-z0-9._\-]+@[A-Za-z0-9.\-]+\z")
                .MaximumLength(150)
                .WithMessage("Invalid VPA format.")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiVpa));

            RuleFor(x => x.InaiUpiStatus)
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.InaiUpiStatus));

            RuleFor(x => x.InaiNonMfMndtFlg)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z");
        }
    }
}
