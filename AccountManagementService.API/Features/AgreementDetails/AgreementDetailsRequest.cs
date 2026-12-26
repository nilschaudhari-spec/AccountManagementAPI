using FluentValidation;

namespace AccountManagementService.API.Features.AgreementDetails
{
    public class AgreementDetailsRequest
    {
        public long IeadSerialNo { get; set; }
        public string IeadAgreementCd { get; set; } = string.Empty;
        public DateTime? IeadAgreementDt { get; set; }
        public string? IeadRemarks { get; set; }
        public string? IeadActiveFlag { get; set; }
        public string Caller { get; set; } = string.Empty;
    }

    public class AgreementDetailsRequestValidator : AbstractValidator<AgreementDetailsRequest>
    {
        public AgreementDetailsRequestValidator()
        {
            RuleFor(x => x.IeadSerialNo).GreaterThan(0);

            RuleFor(x => x.IeadAgreementCd)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z");

            RuleFor(x => x.IeadRemarks)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IeadRemarks));

            RuleFor(x => x.IeadActiveFlag)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IeadActiveFlag));

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");
        }
    }
}
