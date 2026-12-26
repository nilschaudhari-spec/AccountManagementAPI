using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.GenerateInsta
{
    public class GenerateInstaRequest
    {
        [Sensitive] public string PanNo { get; set; } = string.Empty;
        [Sensitive] public string? UserId { get; set; }
        [Sensitive] public string? Password { get; set; }
        public string? ExistingCust { get; set; }
        [Sensitive] public string? UpdateIp { get; set; }
        public string CallerPage { get; set; } = string.Empty;
        public string? FormNo { get; set; }
        public string? IedEmployerNameOthers { get; set; }
        public string? IedClientDesgOthers { get; set; }
        public string? IedEmployerCode { get; set; }
        public string? IedClientDesgCode { get; set; }
        [Sensitive] public string? IadMobile { get; set; }
    }

    public class GenerateInstaRequestValidator : AbstractValidator<GenerateInstaRequest>
    {
        public GenerateInstaRequestValidator()
        {
            RuleFor(x => x.PanNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z]{5}[0-9]{4}[A-Za-z]\z")
                .WithMessage("Invalid PAN format.");

            RuleFor(x => x.UserId)
                .Matches(@"\A[A-Za-z0-9_.@\-]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.UserId));

            RuleFor(x => x.Password)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,128}\z")
                .When(x => !string.IsNullOrEmpty(x.Password));

            RuleFor(x => x.ExistingCust)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.ExistingCust));

            RuleFor(x => x.UpdateIp)
                .Matches(@"\A[A-Fa-f0-9:.]{3,64}\z")
                .WithMessage("Invalid IP address format.")
                .When(x => !string.IsNullOrWhiteSpace(x.UpdateIp));

            RuleFor(x => x.CallerPage)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.FormNo)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.FormNo));

            RuleFor(x => x.IedEmployerNameOthers)
                .Matches(@"\A[\p{L}\p{N} .,'&()\-/]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IedEmployerNameOthers));

            RuleFor(x => x.IedClientDesgOthers)
                .Matches(@"\A[\p{L}\p{N} .,'&()\-/]{1,150}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IedClientDesgOthers));

            RuleFor(x => x.IedEmployerCode)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IedEmployerCode));

            RuleFor(x => x.IedClientDesgCode)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IedClientDesgCode));

            RuleFor(x => x.IadMobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobile));
        }
    }
}
