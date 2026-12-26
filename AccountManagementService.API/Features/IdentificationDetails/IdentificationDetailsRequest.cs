using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.IdentificationDetails
{
    public class IdentificationDetailsRequest
    {
        public long IidSerialNo { get; set; }
        public string IidType { get; set; } = string.Empty;
        [Sensitive] public string IidNo { get; set; } = string.Empty;
        public DateTime? IidIssueDt { get; set; }
        public DateTime? IidExpiryDt { get; set; }
        public string? IidIssuePlace { get; set; }
        [Sensitive] public string? IidDet { get; set; }
        public string? IidVerifyFlg { get; set; }
        public string? IidBranchCode { get; set; }
        public string? DelFlag { get; set; }
        public long? IidJhAlias { get; set; }
        public string? IidBankType { get; set; }
        public string AppCaller { get; set; } = string.Empty;
    }

    public class IdentificationDetailsRequestValidator : AbstractValidator<IdentificationDetailsRequest>
    {
        public IdentificationDetailsRequestValidator()
        {
            RuleFor(x => x.IidSerialNo).GreaterThan(0);

            RuleFor(x => x.IidType)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z");

            RuleFor(x => x.IidNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9\-/ ]{1,100}\z")
                .WithMessage("Invalid identification document number format.");

            RuleFor(x => x.IidIssuePlace)
                .Matches(@"\A[\p{L}\p{N} .,'\-]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IidIssuePlace));

            RuleFor(x => x.IidDet)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IidDet));

            RuleFor(x => x.IidVerifyFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IidVerifyFlg));

            RuleFor(x => x.IidBranchCode)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IidBranchCode));

            RuleFor(x => x.DelFlag)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.DelFlag));

            RuleFor(x => x.IidBankType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IidBankType));

            RuleFor(x => x.AppCaller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");
        }
    }
}
