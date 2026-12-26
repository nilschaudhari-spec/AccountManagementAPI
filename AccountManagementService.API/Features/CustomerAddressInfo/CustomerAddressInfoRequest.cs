using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.CustomerAddressInfo
{
    public class CustomerAddressInfoRequest
    {
        public long IadSerialNo { get; set; }
        public string IadAddressType { get; set; } = string.Empty;
        [Sensitive] public string? IadAddress1 { get; set; }
        [Sensitive] public string? IadAddress2 { get; set; }
        [Sensitive] public string? IadAddress3 { get; set; }
        [Sensitive] public string? IadAddress4 { get; set; }
        public string? IadCityCd { get; set; }
        public string? IadStateCd { get; set; }
        public string? IadCountryCd { get; set; }
        [Sensitive] public string? IadPin { get; set; }
        [Sensitive] public string? IadTelRes { get; set; }
        [Sensitive] public string? IadTelOff { get; set; }
        [Sensitive] public string? IadFaxOff { get; set; }
        public string? IadTelex { get; set; }
        [Sensitive] public string? IadPager { get; set; }
        [Sensitive] public string? IadMobile { get; set; }
        public string? IadMailAddressFlg { get; set; }
        public string? DelFlag { get; set; }
        public long? IadJhAlias { get; set; }
        public string Caller { get; set; } = string.Empty;
        public string? DepositoryType { get; set; }
        public string? IadAddressSameAsCorr { get; set; }
        [Sensitive] public string? IadUpdateIp { get; set; }
        public string? IadUpdateChannel { get; set; }
        public string? IadTelOffIsd { get; set; }
        public string? IadTelOffStd { get; set; }
        public string? IadTelResIsd { get; set; }
        public string? IadTelResStd { get; set; }
        public string? IadMobileIsd { get; set; }
        public string? IadRedirectedFrom { get; set; }
        public string? IadMobileRelation { get; set; }
        public string? IadRmPreferredLocPin { get; set; }
        public string? IadAddressSubType { get; set; }
        public string? IadAppJurisFlg { get; set; }
        [Sensitive] public string? IadMaskedMobile { get; set; }
        public DateTime? IadEmModEsignedDt { get; set; }
        public string? IadActiveFlag { get; set; }
        public string? IadMobileRelationDoctype { get; set; }
    }

    public class CustomerAddressInfoRequestValidator : AbstractValidator<CustomerAddressInfoRequest>
    {
        public CustomerAddressInfoRequestValidator()
        {
            RuleFor(x => x.IadSerialNo).GreaterThan(0);

            RuleFor(x => x.IadAddressType)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z");

            RuleFor(x => x.IadAddress1)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadAddress1));

            RuleFor(x => x.IadAddress2)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadAddress2));

            RuleFor(x => x.IadAddress3)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadAddress3));

            RuleFor(x => x.IadAddress4)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadAddress4));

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

            RuleFor(x => x.IadTelRes)
                .Matches(@"\A\+?[0-9\- ]{4,25}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadTelRes));

            RuleFor(x => x.IadTelOff)
                .Matches(@"\A\+?[0-9\- ]{4,25}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadTelOff));

            RuleFor(x => x.IadFaxOff)
                .Matches(@"\A\+?[0-9\- ]{4,25}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadFaxOff));

            RuleFor(x => x.IadTelex)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadTelex));

            RuleFor(x => x.IadPager)
                .Matches(@"\A\+?[0-9\- ]{4,25}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadPager));

            RuleFor(x => x.IadMobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobile));

            RuleFor(x => x.IadMailAddressFlg)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMailAddressFlg));

            RuleFor(x => x.DelFlag)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.DelFlag));

            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.DepositoryType)
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.DepositoryType));

            RuleFor(x => x.IadAddressSameAsCorr)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadAddressSameAsCorr));

            RuleFor(x => x.IadUpdateIp)
                .Matches(@"\A[A-Fa-f0-9:.]{3,64}\z")
                .WithMessage("Invalid IP address format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IadUpdateIp));

            RuleFor(x => x.IadUpdateChannel)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadUpdateChannel));

            RuleFor(x => x.IadTelOffIsd)
                .Matches(@"\A\+?[0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadTelOffIsd));

            RuleFor(x => x.IadTelOffStd)
                .Matches(@"\A[0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadTelOffStd));

            RuleFor(x => x.IadTelResIsd)
                .Matches(@"\A\+?[0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadTelResIsd));

            RuleFor(x => x.IadTelResStd)
                .Matches(@"\A[0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadTelResStd));

            RuleFor(x => x.IadMobileIsd)
                .Matches(@"\A\+?[0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobileIsd));

            RuleFor(x => x.IadRedirectedFrom)
                .Matches(@"\A[A-Za-z0-9_.\-/]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadRedirectedFrom));

            RuleFor(x => x.IadMobileRelation)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobileRelation));

            RuleFor(x => x.IadRmPreferredLocPin)
                .Matches(@"\A[A-Za-z0-9\- ]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadRmPreferredLocPin));

            RuleFor(x => x.IadAddressSubType)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadAddressSubType));

            RuleFor(x => x.IadAppJurisFlg)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadAppJurisFlg));

            RuleFor(x => x.IadMaskedMobile)
                .Matches(@"\A[0-9Xx*+\-]{4,25}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMaskedMobile));

            RuleFor(x => x.IadActiveFlag)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadActiveFlag));

            RuleFor(x => x.IadMobileRelationDoctype)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IadMobileRelationDoctype));
        }
    }
}
