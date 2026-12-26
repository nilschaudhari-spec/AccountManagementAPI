using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.FnoCdxValidation
{
    public class FnoCdxValidationRequest
    {
        [Sensitive] public string MatchAccountNo { get; set; } = string.Empty;
        /// <summary>Calling module, e.g. SVC_ACTV_ACCT_A, SVC_RESET_PSSWD_X, SVC_ACTV_ACCT_E, SVC_ACTV_ACCT_U, BAT_ACTV_ACCT_E.</summary>
        public string Caller { get; set; } = string.Empty;
        public string TobeEnableFlg { get; set; } = string.Empty;
        /// <summary>Validation type, e.g. FNO, CDX ...</summary>
        public string ValidationType { get; set; } = string.Empty;
    }

    public class FnoCdxValidationRequestValidator : AbstractValidator<FnoCdxValidationRequest>
    {
        public FnoCdxValidationRequestValidator()
        {
            RuleFor(x => x.MatchAccountNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .WithMessage("Invalid match account number format.");

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_]{1,50}\z");

            RuleFor(x => x.TobeEnableFlg)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z");

            RuleFor(x => x.ValidationType)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z");
        }
    }
}
