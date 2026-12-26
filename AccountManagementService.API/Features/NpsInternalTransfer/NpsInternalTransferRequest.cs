using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.NpsInternalTransfer
{
    public class NpsInternalTransferRequest
    {
        public long NpsSourceSerialNo { get; set; }
        public long NpsDestSerialNo { get; set; }
        [Sensitive] public string NpsSourcePan { get; set; } = string.Empty;
        public string NpsPageCalling { get; set; } = string.Empty;
    }

    public class NpsInternalTransferRequestValidator : AbstractValidator<NpsInternalTransferRequest>
    {
        public NpsInternalTransferRequestValidator()
        {
            RuleFor(x => x.NpsSourceSerialNo).GreaterThan(0);
            RuleFor(x => x.NpsDestSerialNo).GreaterThan(0);

            RuleFor(x => x.NpsSourcePan)
                .NotEmpty()
                .Matches(@"\A[A-Za-z]{5}[0-9]{4}[A-Za-z]\z")
                .WithMessage("Invalid PAN format.");

            RuleFor(x => x.NpsPageCalling)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_.\-]{1,100}\z");
        }
    }
}
