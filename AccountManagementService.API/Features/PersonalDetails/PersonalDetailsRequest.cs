using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.PersonalDetails
{
    public class PersonalDetailsRequest
    {
        public long IpdSerialNo { get; set; }
        public string? IpdType { get; set; }
        public string? IpdTitle { get; set; }
        [Sensitive] public string? IpdFirstName { get; set; }
        [Sensitive] public string? IpdMiddleName { get; set; }
        [Sensitive] public string? IpdLastName { get; set; }
        [Sensitive] public DateTime? IpdDob { get; set; }
        public string? IpdSex { get; set; }
        public string? IpdMinorFlg { get; set; }
        [Sensitive] public string? IpdEmail { get; set; }
        [Sensitive] public string? IpdEmail2 { get; set; }
        public string? IpdCountryBirth { get; set; }
        public string? IpdNationality { get; set; }
        public string? DelFlag { get; set; }
        public string? IpdDesignation { get; set; }
        public string? IpdAuthorizedPersonCd { get; set; }
        public string? IpdRelation { get; set; }
        [Sensitive] public string? IpdUserId { get; set; }
        public long? IpdJhAlias { get; set; }
        public string PageCalling { get; set; } = string.Empty;
        [Sensitive] public string? IpdUpdateIp { get; set; }
        public string? IpdUpdateChannel { get; set; }
        public string? IpdPoliticalConnet { get; set; }
        public string? IpdUsPerson { get; set; }
        public string? IpdTaxFilingCountry1 { get; set; }
        [Sensitive] public string? IpdTaxFilingCountryTin1 { get; set; }
        public string? IpdFatcaClientsForm { get; set; }
        public DateTime? IpdFatcaClntFrmRecdDt { get; set; }
        public DateTime? IpdFatcaDeclrnAccptDt { get; set; }
        public string? IpdTaxFilingCountry2 { get; set; }
        [Sensitive] public string? IpdTaxFilingCountryTin2 { get; set; }
        [Sensitive] public string? IpdPlaceOfBirth { get; set; }
        public string? IpdFatcaSourceOfWealth { get; set; }
        public string? IpdFatcaNatureOfBusiness { get; set; }
        [Sensitive] public string? IpdFatcaIpAddress { get; set; }
        public string? IpdEmailRelation { get; set; }
    }

    public class PersonalDetailsRequestValidator : AbstractValidator<PersonalDetailsRequest>
    {
        public PersonalDetailsRequestValidator()
        {
            RuleFor(x => x.IpdSerialNo).GreaterThan(0);

            RuleFor(x => x.IpdType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdType));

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

            RuleFor(x => x.IpdDob)
                .LessThanOrEqualTo(_ => DateTime.UtcNow.Date)
                .WithMessage("Date of birth cannot be in the future.")
                .When(x => x.IpdDob.HasValue);

            RuleFor(x => x.IpdSex)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdSex));

            RuleFor(x => x.IpdMinorFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdMinorFlg));

            RuleFor(x => x.IpdEmail)
                .MaximumLength(200)
                .EmailAddress()
                .Matches(@"\A[^\r\n\x00-\x1F]+\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdEmail));

            RuleFor(x => x.IpdEmail2)
                .MaximumLength(200)
                .EmailAddress()
                .Matches(@"\A[^\r\n\x00-\x1F]+\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdEmail2));

            RuleFor(x => x.IpdCountryBirth)
                .Matches(@"\A[\p{L}\p{N} .'\-_]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdCountryBirth));

            RuleFor(x => x.IpdNationality)
                .Matches(@"\A[\p{L}\p{N} .'\-_]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdNationality));

            RuleFor(x => x.DelFlag)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.DelFlag));

            RuleFor(x => x.IpdDesignation)
                .Matches(@"\A[\p{L}\p{N} .,'&()\-/]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdDesignation));

            RuleFor(x => x.IpdAuthorizedPersonCd)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdAuthorizedPersonCd));

            RuleFor(x => x.IpdRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdRelation));

            RuleFor(x => x.IpdUserId)
                .Matches(@"\A[A-Za-z0-9_.@\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdUserId));

            RuleFor(x => x.PageCalling)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.IpdUpdateIp)
                .Matches(@"\A[A-Fa-f0-9:.]{3,64}\z")
                .WithMessage("Invalid IP address format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdUpdateIp));

            RuleFor(x => x.IpdUpdateChannel)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdUpdateChannel));

            RuleFor(x => x.IpdPoliticalConnet)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdPoliticalConnet));

            RuleFor(x => x.IpdUsPerson)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdUsPerson));

            RuleFor(x => x.IpdTaxFilingCountry1)
                .Matches(@"\A[\p{L}\p{N} .'\-_]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdTaxFilingCountry1));

            RuleFor(x => x.IpdTaxFilingCountryTin1)
                .Matches(@"\A[A-Za-z0-9\-/]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdTaxFilingCountryTin1));

            RuleFor(x => x.IpdFatcaClientsForm)
                .Matches(@"\A[A-Za-z0-9_.\- ]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdFatcaClientsForm));

            RuleFor(x => x.IpdTaxFilingCountry2)
                .Matches(@"\A[\p{L}\p{N} .'\-_]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdTaxFilingCountry2));

            RuleFor(x => x.IpdTaxFilingCountryTin2)
                .Matches(@"\A[A-Za-z0-9\-/]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdTaxFilingCountryTin2));

            RuleFor(x => x.IpdPlaceOfBirth)
                .Matches(@"\A[\p{L}\p{N} .,'\-]{1,150}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdPlaceOfBirth));

            RuleFor(x => x.IpdFatcaSourceOfWealth)
                .Matches(@"\A[\p{L}\p{N} .,'&()\-/]{1,150}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdFatcaSourceOfWealth));

            RuleFor(x => x.IpdFatcaNatureOfBusiness)
                .Matches(@"\A[\p{L}\p{N} .,'&()\-/]{1,150}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdFatcaNatureOfBusiness));

            RuleFor(x => x.IpdFatcaIpAddress)
                .Matches(@"\A[A-Fa-f0-9:.]{3,64}\z")
                .WithMessage("Invalid FATCA IP address format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdFatcaIpAddress));

            RuleFor(x => x.IpdEmailRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IpdEmailRelation));
        }
    }
}
