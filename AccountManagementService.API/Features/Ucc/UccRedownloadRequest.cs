using System.Linq.Expressions;
using FluentValidation;

namespace AccountManagementService.API.Features.Ucc
{
    public class UccRedownloadRequest
    {
        public long SerialNumber { get; set; }
        public string Bse { get; set; } = "N";
        public string Nse { get; set; } = "N";
        public string Fno { get; set; } = "N";
        public string Cdx { get; set; } = "N";
        public string AtsBse { get; set; } = "N";
        public string AtsFno { get; set; } = "N";
        public string AtsNse { get; set; } = "N";
        public string All { get; set; } = "N";
        public string Mcx { get; set; } = "N";
        public string EmailMobileChange { get; set; } = "N";
    }

    public class UccRedownloadRequestValidator : AbstractValidator<UccRedownloadRequest>
    {
        public UccRedownloadRequestValidator()
        {
            RuleFor(x => x.SerialNumber).GreaterThan(0);

            // ASSUMPTION: flags are Y/N. Change FlagRule if the procedure accepts other values.
            FlagRule(x => x.Bse);
            FlagRule(x => x.Nse);
            FlagRule(x => x.Fno);
            FlagRule(x => x.Cdx);
            FlagRule(x => x.AtsBse);
            FlagRule(x => x.AtsFno);
            FlagRule(x => x.AtsNse);
            FlagRule(x => x.All);
            FlagRule(x => x.Mcx);
            FlagRule(x => x.EmailMobileChange);
        }

        private void FlagRule(Expression<Func<UccRedownloadRequest, string>> property)
            => RuleFor(property).NotEmpty().Matches(@"\A[YNyn]\z").WithMessage("Must be 'Y' or 'N'.");
    }
}
