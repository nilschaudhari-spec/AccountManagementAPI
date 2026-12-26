using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.UccDetails
{
    public class UccDetailsRequest
    {
        public long IudSerialNo { get; set; }
        public string IudUccCd { get; set; } = string.Empty;
        [Sensitive] public string? IudMatchAccnt { get; set; }
        public DateTime? IudModifyDt { get; set; }
        public string Caller { get; set; } = string.Empty;
    }

    public class UccDetailsRequestValidator : AbstractValidator<UccDetailsRequest>
    {
        public UccDetailsRequestValidator()
        {
            RuleFor(x => x.IudSerialNo).GreaterThan(0);

            RuleFor(x => x.IudUccCd)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z");

            RuleFor(x => x.IudMatchAccnt)
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .WithMessage("Invalid match account number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IudMatchAccnt));

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");
        }
    }
}
