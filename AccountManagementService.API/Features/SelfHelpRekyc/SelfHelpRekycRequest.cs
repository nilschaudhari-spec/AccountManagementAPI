using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.SelfHelpRekyc
{
    public class SelfHelpRekycRequest
    {
        public long SerialNo { get; set; }
        [Sensitive] public string PanNo { get; set; } = string.Empty;
        public string Caller { get; set; } = string.Empty;
        [Sensitive] public string? UidaiAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        [Sensitive] public string? Pincode { get; set; }
        [Sensitive] public string? Email { get; set; }
        public string? EmailRelation { get; set; }
        [Sensitive] public string? Mobile { get; set; }
        public string? MobileRelation { get; set; }
        [Sensitive] public string? UpdateIp { get; set; }
        public string? EmModEsignedFor { get; set; }
        public DateTime? EmModEsignedDt { get; set; }
        public string? MaritialStatus { get; set; }
        [Sensitive] public string? AadharLast4Dgt { get; set; }
    }

    public class SelfHelpRekycRequestValidator : AbstractValidator<SelfHelpRekycRequest>
    {
        public SelfHelpRekycRequestValidator()
        {
            RuleFor(x => x.SerialNo).GreaterThan(0);

            RuleFor(x => x.PanNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z]{5}[0-9]{4}[A-Za-z]\z")
                .WithMessage("Invalid PAN format.");

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.UidaiAddress)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.UidaiAddress));

            RuleFor(x => x.City)
                .Matches(@"\A[\p{L}\p{N} .'\-_]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.City));

            RuleFor(x => x.State)
                .Matches(@"\A[\p{L}\p{N} .'\-_]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.State));

            RuleFor(x => x.Country)
                .Matches(@"\A[\p{L}\p{N} .'\-_]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.Country));

            RuleFor(x => x.Pincode)
                .Matches(@"\A[A-Za-z0-9\- ]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.Pincode));

            RuleFor(x => x.Email)
                .MaximumLength(200)
                .EmailAddress()
                .Matches(@"\A[^\r\n\x00-\x1F]+\z")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.EmailRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.EmailRelation));

            RuleFor(x => x.Mobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.Mobile));

            RuleFor(x => x.MobileRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.MobileRelation));

            RuleFor(x => x.UpdateIp)
                .Matches(@"\A[A-Fa-f0-9:.]{3,64}\z")
                .WithMessage("Invalid IP address format.")
                .When(x => !string.IsNullOrWhiteSpace(x.UpdateIp));

            RuleFor(x => x.EmModEsignedFor)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.EmModEsignedFor));

            RuleFor(x => x.MaritialStatus)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.MaritialStatus));

            RuleFor(x => x.AadharLast4Dgt)
                .Matches(@"\A[0-9]{4}\z")
                .WithMessage("Aadhaar last 4 digits must be exactly 4 digits.")
                .When(x => !string.IsNullOrWhiteSpace(x.AadharLast4Dgt));
        }
    }
}
