using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.MobileValidation
{
    public class MobileValidationRequest
    {
        public long IadSerialNo { get; set; }
        public string IadAddressType { get; set; } = string.Empty;
        [Sensitive] public string? IadMobile { get; set; }
        public string? IadMobileRelation { get; set; }
        /// <summary>Calling module, e.g. SVC_MF_SUB_TRN, KYC_MODIFICATION ...</summary>
        public string Caller { get; set; } = string.Empty;
        [Sensitive] public DateTime? IpdDob { get; set; }
        public string? IpdSex { get; set; }
        public string? MaritalStatusSpouse { get; set; }
    }

    public class MobileValidationRequestValidator : AbstractValidator<MobileValidationRequest>
    {
        public MobileValidationRequestValidator()
        {
            RuleFor(x => x.IadSerialNo).GreaterThan(0);

            RuleFor(x => x.IadAddressType)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z");

            RuleFor(x => x.IadMobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobile));

            RuleFor(x => x.IadMobileRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobileRelation));

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_]{1,50}\z");

            RuleFor(x => x.IpdDob)
                .LessThanOrEqualTo(_ => DateTime.UtcNow.Date)
                .WithMessage("Date of birth cannot be in the future.")
                .When(x => x.IpdDob.HasValue);

            RuleFor(x => x.IpdSex)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdSex));

            RuleFor(x => x.MaritalStatusSpouse)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.MaritalStatusSpouse));
        }
    }
}
