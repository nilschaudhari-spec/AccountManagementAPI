using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.Cersai
{
    public class CersaiReqDtlsRequest
    {
        [Sensitive] public string PanNo { get; set; } = string.Empty;
        /// <summary>Calling module, e.g. SVC_OLN_ACCTCLR ...</summary>
        public string Caller { get; set; } = string.Empty;
    }

    public class CersaiReqDtlsRequestValidator : AbstractValidator<CersaiReqDtlsRequest>
    {
        public CersaiReqDtlsRequestValidator()
        {
            // Indian PAN format: 5 letters, 4 digits, 1 letter.
            RuleFor(x => x.PanNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z]{5}[0-9]{4}[A-Za-z]\z")
                .WithMessage("Invalid PAN format.");

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_]{1,50}\z");
        }
    }
}
