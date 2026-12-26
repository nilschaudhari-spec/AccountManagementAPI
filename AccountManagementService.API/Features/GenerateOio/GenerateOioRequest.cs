using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.GenerateOio
{
    public class GenerateOioRequest
    {
        public string? IfaCode { get; set; }
        public string? IcdCustType { get; set; }
        [Sensitive] public string IcdPanNo { get; set; } = string.Empty;
        public string? IpdSex { get; set; }
        [Sensitive] public DateTime? IpdDob { get; set; }
        public string? IpdTitle { get; set; }
        [Sensitive] public string? IpdFirstName { get; set; }
        [Sensitive] public string? IpdMiddleName { get; set; }
        [Sensitive] public string? IpdLastName { get; set; }
        [Sensitive] public string? IadCorAddress1 { get; set; }
        [Sensitive] public string? IadCorAddress2 { get; set; }
        [Sensitive] public string? IadCorAddress3 { get; set; }
        [Sensitive] public string? IadPemtAddress1 { get; set; }
        [Sensitive] public string? IadPemtAddress2 { get; set; }
        [Sensitive] public string? IadPemtAddress3 { get; set; }
        public string? IadCityCd { get; set; }
        public string? IadStateCd { get; set; }
        public string? IadCountryCd { get; set; }
        [Sensitive] public string? IadPin { get; set; }
        [Sensitive] public string? IadUpdateIp { get; set; }
        [Sensitive] public string? IpdEmail { get; set; }
        [Sensitive] public string? IadMobile { get; set; }
        public string? IcdOccCd { get; set; }
        public string? IcdIncomeCatCd { get; set; }
        public string? CallerId { get; set; }
        public string CallerPage { get; set; } = string.Empty;
        [Sensitive] public string? UserId { get; set; }
        [Sensitive] public string? Password { get; set; }
        public string? ExistingCust { get; set; }
        public string? IadMobileRelation { get; set; }
        public string? IpdEmailRelation { get; set; }
        public string? MrfTaxStatus { get; set; }
    }

    public class GenerateOioRequestValidator : AbstractValidator<GenerateOioRequest>
    {
        public GenerateOioRequestValidator()
        {
            RuleFor(x => x.IfaCode)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IfaCode));

            RuleFor(x => x.IcdCustType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdCustType));

            RuleFor(x => x.IcdPanNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z]{5}[0-9]{4}[A-Za-z]\z")
                .WithMessage("Invalid PAN format.");

            RuleFor(x => x.IpdSex)
                .Matches(@"\A[A-Za-z0-9]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdSex));

            RuleFor(x => x.IpdDob)
                .LessThanOrEqualTo(_ => DateTime.UtcNow.Date)
                .WithMessage("Date of birth cannot be in the future.")
                .When(x => x.IpdDob.HasValue);

            RuleFor(x => x.IpdTitle)
                .Matches(@"\A[A-Za-z. ]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdTitle));

            RuleFor(x => x.IpdFirstName)
                .Matches(@"\A[\p{L}][\p{L}\p{M} .'\-]{0,149}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdFirstName));

            RuleFor(x => x.IpdMiddleName)
                .Matches(@"\A[\p{L}][\p{L}\p{M} .'\-]{0,149}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdMiddleName));

            RuleFor(x => x.IpdLastName)
                .Matches(@"\A[\p{L}][\p{L}\p{M} .'\-]{0,149}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdLastName));

            RuleFor(x => x.IadCorAddress1)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadCorAddress1));

            RuleFor(x => x.IadCorAddress2)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadCorAddress2));

            RuleFor(x => x.IadCorAddress3)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadCorAddress3));

            RuleFor(x => x.IadPemtAddress1)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadPemtAddress1));

            RuleFor(x => x.IadPemtAddress2)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadPemtAddress2));

            RuleFor(x => x.IadPemtAddress3)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadPemtAddress3));

            RuleFor(x => x.IadCityCd)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadCityCd));

            RuleFor(x => x.IadStateCd)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadStateCd));

            RuleFor(x => x.IadCountryCd)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadCountryCd));

            RuleFor(x => x.IadPin)
                .Matches(@"\A[A-Za-z0-9\- ]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadPin));

            RuleFor(x => x.IadUpdateIp)
                .Matches(@"\A[A-Fa-f0-9:.]{3,64}\z")
                .WithMessage("Invalid IP address format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IadUpdateIp));

            RuleFor(x => x.IpdEmail)
                .MaximumLength(200)
                .EmailAddress()
                .Matches(@"\A[^\r\n\x00-\x1F]+\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdEmail));

            RuleFor(x => x.IadMobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobile));

            RuleFor(x => x.IcdOccCd)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdOccCd));

            RuleFor(x => x.IcdIncomeCatCd)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IcdIncomeCatCd));

            RuleFor(x => x.CallerId)
                .Matches(@"\A[A-Za-z0-9_.\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.CallerId));

            RuleFor(x => x.CallerPage)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.UserId)
                .Matches(@"\A[A-Za-z0-9_.@\-]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.UserId));

            RuleFor(x => x.Password)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,128}\z")
                .When(x => !string.IsNullOrEmpty(x.Password));

            RuleFor(x => x.ExistingCust)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.ExistingCust));

            RuleFor(x => x.IadMobileRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobileRelation));

            RuleFor(x => x.IpdEmailRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdEmailRelation));

            RuleFor(x => x.MrfTaxStatus)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.MrfTaxStatus));
        }
    }
}
