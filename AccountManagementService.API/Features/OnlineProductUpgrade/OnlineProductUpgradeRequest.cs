using System.Linq.Expressions;
using AccountManagementService.CrossCutting.Attributes;
using FluentValidation;

namespace AccountManagementService.API.Features.OnlineProductUpgrade
{
    public class OnlineProductUpgradeRequest
    {
        public long UsrCategory { get; set; }
        [Sensitive] public string MatchAccount { get; set; } = string.Empty;
        public string EqFlg { get; set; } = "N";
        public string MfFlg { get; set; } = "N";
        public string FnoFlg { get; set; } = "N";
        public string CommFlg { get; set; } = "N";
        public string PosFlg { get; set; } = "N";
        public string IpoFlg { get; set; } = "N";
        public string InsFlg { get; set; } = "N";
        public string LoansFlg { get; set; } = "N";
        public string CdxFlg { get; set; } = "N";
        public string FiFlg { get; set; } = "N";
        public string NpsFlg { get; set; } = "N";
    }

    public class OnlineProductUpgradeRequestValidator : AbstractValidator<OnlineProductUpgradeRequest>
    {
        public OnlineProductUpgradeRequestValidator()
        {
            RuleFor(x => x.UsrCategory).GreaterThanOrEqualTo(0);

            RuleFor(x => x.MatchAccount)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,30}\z")
                .WithMessage("Invalid match account number format.");

            FlagRule(x => x.EqFlg);
            FlagRule(x => x.MfFlg);
            FlagRule(x => x.FnoFlg);
            FlagRule(x => x.CommFlg);
            FlagRule(x => x.PosFlg);
            FlagRule(x => x.IpoFlg);
            FlagRule(x => x.InsFlg);
            FlagRule(x => x.LoansFlg);
            FlagRule(x => x.CdxFlg);
            FlagRule(x => x.FiFlg);
            FlagRule(x => x.NpsFlg);
        }

        private void FlagRule(Expression<Func<OnlineProductUpgradeRequest, string>> prop)
            => RuleFor(prop).NotEmpty().Matches(@"\A[YNyn]\z").WithMessage("Must be 'Y' or 'N'.");
    }
}
