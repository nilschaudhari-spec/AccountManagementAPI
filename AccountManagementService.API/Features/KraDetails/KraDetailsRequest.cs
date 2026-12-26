using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.KraDetails
{
    public class KraDetailsRequest
    {
        [Sensitive] public string IkdPanNo { get; set; } = string.Empty;
        public string? IkdStatus { get; set; }
        public DateTime? IkdStatusDtInKra { get; set; }
        public string? IkdRejectionRemark { get; set; }
        public string? IkdDumpType { get; set; }
        public DateTime? IkdDownloadDt { get; set; }
        public long? IkdKraProvider { get; set; }
        public string AppCallerName { get; set; } = string.Empty;
        [Sensitive] public string? IkdToken { get; set; }
        public DateTime? IkdTokenDate { get; set; }
        public string? IkdWebsvcStatusCode { get; set; }
        public DateTime? IkdWebsvcStatusDate { get; set; }
        public DateTime? IkdWebsvcKraDate { get; set; }
        public long? IkdKycMode { get; set; }
        public string? IkdIpvFlag { get; set; }
        public DateTime? IkdCvlkraAppEntryDt { get; set; }
        public DateTime? IkdCvlkraAppModDt { get; set; }
        public string? IkdCvlkraAppUpdtStatus { get; set; }
        public string? IkdCvlkraAppHldDactRmk { get; set; }
        public string? IkdCvlkraAppUpdtRmks { get; set; }
        public string? IkdCvlkraAppStatusDelta { get; set; }
        public string? IkdCvlkraAppUboFlag { get; set; }
        public string? IkdCvlkraAppResStatus { get; set; }
        [Sensitive] public string? IkdCvlkraAppEmail { get; set; }
        [Sensitive] public string? IkdCvlkraAppMobile { get; set; }
        public string? IkdCvlkraAppCorrAddPrf { get; set; }
        public string? IkdCvlkraAppPerAddPrf { get; set; }
    }

    public class KraDetailsRequestValidator : AbstractValidator<KraDetailsRequest>
    {
        public KraDetailsRequestValidator()
        {
            RuleFor(x => x.IkdPanNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z]{5}[0-9]{4}[A-Za-z]\z")
                .WithMessage("Invalid PAN format.");

            RuleFor(x => x.IkdStatus)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdStatus));

            RuleFor(x => x.IkdRejectionRemark)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdRejectionRemark));

            RuleFor(x => x.IkdDumpType)
                .Matches(@"\A[A-Za-z0-9]{1,10}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdDumpType));

            RuleFor(x => x.IkdKraProvider)
                .GreaterThanOrEqualTo(0)
                .When(x => x.IkdKraProvider.HasValue);

            RuleFor(x => x.AppCallerName)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");

            RuleFor(x => x.IkdToken)
                .Matches(@"\A[A-Za-z0-9_.\-:=/+]{1,200}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdToken));

            RuleFor(x => x.IkdWebsvcStatusCode)
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdWebsvcStatusCode));

            RuleFor(x => x.IkdKycMode)
                .GreaterThanOrEqualTo(0)
                .When(x => x.IkdKycMode.HasValue);

            RuleFor(x => x.IkdIpvFlag)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdIpvFlag));

            RuleFor(x => x.IkdCvlkraAppUpdtStatus)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppUpdtStatus));

            RuleFor(x => x.IkdCvlkraAppHldDactRmk)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppHldDactRmk));

            RuleFor(x => x.IkdCvlkraAppUpdtRmks)
                .Matches(@"\A[^\r\n\x00-\x1F]{1,500}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppUpdtRmks));

            RuleFor(x => x.IkdCvlkraAppStatusDelta)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppStatusDelta));

            RuleFor(x => x.IkdCvlkraAppUboFlag)
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppUboFlag));

            RuleFor(x => x.IkdCvlkraAppResStatus)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,50}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppResStatus));

            RuleFor(x => x.IkdCvlkraAppEmail)
                .MaximumLength(200)
                .EmailAddress()
                .Matches(@"\A[^\r\n\x00-\x1F]+\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppEmail));

            RuleFor(x => x.IkdCvlkraAppMobile)
                .Matches(@"\A\+?[0-9]{7,15}\z")
                .WithMessage("Invalid mobile number format.")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppMobile));

            RuleFor(x => x.IkdCvlkraAppCorrAddPrf)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppCorrAddPrf));

            RuleFor(x => x.IkdCvlkraAppPerAddPrf)
                .Matches(@"\A[A-Za-z0-9_\- ]{1,100}\z")
                .When(x => !string.IsNullOrWhiteSpace(x.IkdCvlkraAppPerAddPrf));
        }
    }
}
