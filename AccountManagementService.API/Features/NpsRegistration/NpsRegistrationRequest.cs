using System.Linq.Expressions;
using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.NpsRegistration
{
    public class NpsRegistrationRequest
    {
        public long NpsSerialNo { get; set; }
        [Sensitive] public string? NpsFirstNameFn { get; set; }
        [Sensitive] public string? NpsMiddleNameFn { get; set; }
        [Sensitive] public string? NpsLastNameFn { get; set; }
        [Sensitive] public DateTime? NpsDobFn { get; set; }
        public decimal? NpsPercentageFn { get; set; }
        public string? NpsMinorFlagFn { get; set; }
        public string? NpsNomRelationshipFn { get; set; }
        [Sensitive] public string? NpsGuardianFirstNameFn { get; set; }
        [Sensitive] public string? NpsGuardianMiddleNameFn { get; set; }
        [Sensitive] public string? NpsGuardianLastNameFn { get; set; }
        [Sensitive] public string? NpsFirstNameSn { get; set; }
        [Sensitive] public string? NpsMiddleNameSn { get; set; }
        [Sensitive] public string? NpsLastNameSn { get; set; }
        [Sensitive] public DateTime? NpsDobSn { get; set; }
        public decimal? NpsPercentageSn { get; set; }
        public string? NpsMinorFlagSn { get; set; }
        public string? NpsNomRelationshipSn { get; set; }
        [Sensitive] public string? NpsGuardianFirstNameSn { get; set; }
        [Sensitive] public string? NpsGuardianMiddleNameSn { get; set; }
        [Sensitive] public string? NpsGuardianLastNameSn { get; set; }
        [Sensitive] public string? NpsFirstNameTn { get; set; }
        [Sensitive] public string? NpsMiddleNameTn { get; set; }
        [Sensitive] public string? NpsLastNameTn { get; set; }
        [Sensitive] public DateTime? NpsDobTn { get; set; }
        public decimal? NpsPercentageTn { get; set; }
        public string? NpsMinorFlagTn { get; set; }
        public string? NpsNomRelationshipTn { get; set; }
        [Sensitive] public string? NpsGuardianFirstNameTn { get; set; }
        [Sensitive] public string? NpsGuardianMiddleNameTn { get; set; }
        [Sensitive] public string? NpsGuardianLastNameTn { get; set; }
        public string? NpsStdCode { get; set; }
        public string? NpsIfscCode { get; set; }
        public string? NpsSmsAlert { get; set; }
        public long? NpsClientCategory { get; set; }
        [Sensitive] public string? NpsAppFatherFirstName { get; set; }
        [Sensitive] public string? NpsAppFatherMidName { get; set; }
        [Sensitive] public string? NpsAppFatherLastName { get; set; }
        public string NpsPageCalling { get; set; } = string.Empty;
        public string? NpsTierType { get; set; }
        [Sensitive] public string? NpsNomi1Addr1 { get; set; }
        [Sensitive] public string? NpsNomi1Addr2 { get; set; }
        [Sensitive] public string? NpsNomi1Addr3 { get; set; }
        public string? NpsNomi1CityCd { get; set; }
        public string? NpsNomi1StateCd { get; set; }
        public string? NpsNomi1CountryCd { get; set; }
        [Sensitive] public string? NpsNomi1Pin { get; set; }
        [Sensitive] public string? NpsNomi2Addr1 { get; set; }
        [Sensitive] public string? NpsNomi2Addr2 { get; set; }
        [Sensitive] public string? NpsNomi2Addr3 { get; set; }
        public string? NpsNomi2CityCd { get; set; }
        public string? NpsNomi2StateCd { get; set; }
        public string? NpsNomi2CountryCd { get; set; }
        [Sensitive] public string? NpsNomi2Pin { get; set; }
        [Sensitive] public string? NpsNomi3Addr1 { get; set; }
        [Sensitive] public string? NpsNomi3Addr2 { get; set; }
        [Sensitive] public string? NpsNomi3Addr3 { get; set; }
        public string? NpsNomi3CityCd { get; set; }
        public string? NpsNomi3StateCd { get; set; }
        public string? NpsNomi3CountryCd { get; set; }
        [Sensitive] public string? NpsNomi3Pin { get; set; }
        public string? NpsCustomerQualifcation { get; set; }
        [Sensitive] public string? NpsUpdateIp { get; set; }
        [Sensitive] public string? NpsAppMotherFirstName { get; set; }
        [Sensitive] public string? NpsAppMotherMiddleName { get; set; }
        [Sensitive] public string? NpsAppMotherLastName { get; set; }
        [Sensitive] public string? NpsAppMaidenFirstName { get; set; }
        [Sensitive] public string? NpsAppMaidenMiddleName { get; set; }
        [Sensitive] public string? NpsAppMaidenLastName { get; set; }
        [Sensitive] public string? NpsAppSpouseFirstName { get; set; }
        [Sensitive] public string? NpsAppSpouseMiddleName { get; set; }
        [Sensitive] public string? NpsAppSpouseLastName { get; set; }
        public string? NpsAppMaritalStatus { get; set; }
        public string? NpsAppAddressSubTypePmt { get; set; }
        public string? NpsAppAddressSubTypeCor { get; set; }
        [Sensitive] public string? NpsMobile { get; set; }
    }

    public class NpsRegistrationRequestValidator : AbstractValidator<NpsRegistrationRequest>
    {
        public NpsRegistrationRequestValidator()
        {
            RuleFor(x => x.NpsSerialNo).GreaterThan(0);

            NameRule(x => x.NpsFirstNameFn);
            NameRule(x => x.NpsMiddleNameFn);
            NameRule(x => x.NpsLastNameFn);
            NameRule(x => x.NpsGuardianFirstNameFn);
            NameRule(x => x.NpsGuardianMiddleNameFn);
            NameRule(x => x.NpsGuardianLastNameFn);
            NameRule(x => x.NpsFirstNameSn);
            NameRule(x => x.NpsMiddleNameSn);
            NameRule(x => x.NpsLastNameSn);
            NameRule(x => x.NpsGuardianFirstNameSn);
            NameRule(x => x.NpsGuardianMiddleNameSn);
            NameRule(x => x.NpsGuardianLastNameSn);
            NameRule(x => x.NpsFirstNameTn);
            NameRule(x => x.NpsMiddleNameTn);
            NameRule(x => x.NpsLastNameTn);
            NameRule(x => x.NpsGuardianFirstNameTn);
            NameRule(x => x.NpsGuardianMiddleNameTn);
            NameRule(x => x.NpsGuardianLastNameTn);
            NameRule(x => x.NpsAppFatherFirstName);
            NameRule(x => x.NpsAppFatherMidName);
            NameRule(x => x.NpsAppFatherLastName);
            NameRule(x => x.NpsAppMotherFirstName);
            NameRule(x => x.NpsAppMotherMiddleName);
            NameRule(x => x.NpsAppMotherLastName);
            NameRule(x => x.NpsAppMaidenFirstName);
            NameRule(x => x.NpsAppMaidenMiddleName);
            NameRule(x => x.NpsAppMaidenLastName);
            NameRule(x => x.NpsAppSpouseFirstName);
            NameRule(x => x.NpsAppSpouseMiddleName);
            NameRule(x => x.NpsAppSpouseLastName);

            RuleFor(x => x.NpsDobFn).LessThanOrEqualTo(_ => DateTime.UtcNow.Date).When(x => x.NpsDobFn.HasValue);
            RuleFor(x => x.NpsDobSn).LessThanOrEqualTo(_ => DateTime.UtcNow.Date).When(x => x.NpsDobSn.HasValue);
            RuleFor(x => x.NpsDobTn).LessThanOrEqualTo(_ => DateTime.UtcNow.Date).When(x => x.NpsDobTn.HasValue);

            RuleFor(x => x.NpsPercentageFn).InclusiveBetween(0m, 100m).When(x => x.NpsPercentageFn.HasValue);
            RuleFor(x => x.NpsPercentageSn).InclusiveBetween(0m, 100m).When(x => x.NpsPercentageSn.HasValue);
            RuleFor(x => x.NpsPercentageTn).InclusiveBetween(0m, 100m).When(x => x.NpsPercentageTn.HasValue);

            CodeRule(x => x.NpsMinorFlagFn, 10);
            CodeRule(x => x.NpsMinorFlagSn, 10);
            CodeRule(x => x.NpsMinorFlagTn, 10);
            CodeRule(x => x.NpsNomRelationshipFn, 100);
            CodeRule(x => x.NpsNomRelationshipSn, 100);
            CodeRule(x => x.NpsNomRelationshipTn, 100);
            CodeRule(x => x.NpsStdCode, 15);
            CodeRule(x => x.NpsIfscCode, 20);
            CodeRule(x => x.NpsSmsAlert, 20);
            CodeRule(x => x.NpsTierType, 30);
            CodeRule(x => x.NpsCustomerQualifcation, 100);
            CodeRule(x => x.NpsAppMaritalStatus, 50);
            CodeRule(x => x.NpsAppAddressSubTypePmt, 50);
            CodeRule(x => x.NpsAppAddressSubTypeCor, 50);

            AddressRule(x => x.NpsNomi1Addr1);
            AddressRule(x => x.NpsNomi1Addr2);
            AddressRule(x => x.NpsNomi1Addr3);
            CodeRule(x => x.NpsNomi1CityCd, 50);
            CodeRule(x => x.NpsNomi1StateCd, 50);
            CodeRule(x => x.NpsNomi1CountryCd, 50);
            CodeRule(x => x.NpsNomi1Pin, 20);

            AddressRule(x => x.NpsNomi2Addr1);
            AddressRule(x => x.NpsNomi2Addr2);
            AddressRule(x => x.NpsNomi2Addr3);
            CodeRule(x => x.NpsNomi2CityCd, 50);
            CodeRule(x => x.NpsNomi2StateCd, 50);
            CodeRule(x => x.NpsNomi2CountryCd, 50);
            CodeRule(x => x.NpsNomi2Pin, 20);

            AddressRule(x => x.NpsNomi3Addr1);
            AddressRule(x => x.NpsNomi3Addr2);
            AddressRule(x => x.NpsNomi3Addr3);
            CodeRule(x => x.NpsNomi3CityCd, 50);
            CodeRule(x => x.NpsNomi3StateCd, 50);
            CodeRule(x => x.NpsNomi3CountryCd, 50);
            CodeRule(x => x.NpsNomi3Pin, 20);

            RuleFor(x => x.NpsPageCalling)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.NpsUpdateIp)
                .Matches(@"\A[A-Fa-f0-9:.]{3,64}\z")
                .WithMessage("Invalid IP address format.")
                .When(x => !string.IsNullOrWhiteSpace(x.NpsUpdateIp));

            RuleFor(x => x.NpsMobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.NpsMobile));
        }

        private void NameRule(Expression<Func<NpsRegistrationRequest, string?>> prop)
        {
            var compiled = prop.Compile();
            RuleFor(prop)
                .Matches(@"\A[\p{L}][\p{L}\p{M} .'\-]{0,149}\z")
                .When(x => !string.IsNullOrWhiteSpace(compiled(x)));
        }

        private void AddressRule(Expression<Func<NpsRegistrationRequest, string?>> prop)
        {
            var compiled = prop.Compile();
            RuleFor(prop)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(compiled(x)));
        }

        private void CodeRule(Expression<Func<NpsRegistrationRequest, string?>> prop, int maxLen)
        {
            var compiled = prop.Compile();
            RuleFor(prop)
                .MaximumLength(maxLen)
                .Matches(@"\A[A-Za-z0-9_.\-/ ]+\z")
                .When(x => !string.IsNullOrWhiteSpace(compiled(x)));
        }
    }
}
