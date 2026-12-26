using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.DpDataPush
{
    public class DpDataPushRequest
    {
        public string AppCaller { get; set; } = string.Empty;
        [Sensitive] public string DpClientId { get; set; } = string.Empty;
        public string SerialNo { get; set; } = string.Empty;
        [Sensitive] public string? Mobile { get; set; }
        [Sensitive] public string? Email { get; set; }
        public string? Type { get; set; }
        public string? UpdateFlag { get; set; }
        public string? RecordType { get; set; }
    }

    public class DpDataPushRequestValidator : AbstractValidator<DpDataPushRequest>
    {
        public DpDataPushRequestValidator()
        {
            RuleFor(x => x.AppCaller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.DpClientId)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z");

            RuleFor(x => x.SerialNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z");

            RuleFor(x => x.Mobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.Mobile));

            RuleFor(x => x.Email)
                .MaximumLength(200)
                .EmailAddress()
                .Matches(@"\A[^\r\n\x00-\x1F]+\z")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.Type)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.Type));

            RuleFor(x => x.UpdateFlag)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.UpdateFlag));

            RuleFor(x => x.RecordType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.RecordType));
        }
    }
}
