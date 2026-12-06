using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.NameDob
{
    public class NameDobRequest
    {
        public long SerialNo { get; set; }
        [Sensitive] public string? MatchAcc { get; set; }
        [Sensitive] public string? PanNo { get; set; }
        /// <summary>Calling module, e.g. SVC_MF_SUB_TRN, FETCH_KRA_NAME ...</summary>
        public string Caller { get; set; } = string.Empty;
    }

    public class NameDobRequestValidator : AbstractValidator<NameDobRequest>
    {
        public NameDobRequestValidator()
        {
            RuleFor(x => x.SerialNo).GreaterThan(0);

            // Format-only check (not a fixed list) so new callers added in the procedure keep working.
            RuleFor(x => x.Caller).NotEmpty().Matches(@"\A[A-Za-z0-9_]{1,50}\z");

            RuleFor(x => x.MatchAcc).Matches(@"\A[A-Za-z0-9_\-]{1,30}\z").When(x => !string.IsNullOrEmpty(x.MatchAcc));

            // Indian PAN format: 5 letters, 4 digits, 1 letter.
            RuleFor(x => x.PanNo).Matches(@"\A[A-Za-z]{5}[0-9]{4}[A-Za-z]\z")
                .WithMessage("Invalid PAN format.").When(x => !string.IsNullOrEmpty(x.PanNo));
        }
    }
}
