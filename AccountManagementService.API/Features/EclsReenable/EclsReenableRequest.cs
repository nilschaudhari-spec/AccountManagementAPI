using FluentValidation;

namespace AccountManagementService.API.Features.EclsReenable
{
    public class EclsReenableRequest
    {
        /// <summary>Calling module, e.g. SP_IDA_INFO_DP_ACCNTS, svc_actv_acct, TRG_AFT_UPD_DEL_ICD ...</summary>
        public string Caller { get; set; } = string.Empty;
        public string SerialNo { get; set; } = string.Empty;
        public string Flag { get; set; } = "Y";
    }

    public class EclsReenableRequestValidator : AbstractValidator<EclsReenableRequest>
    {
        public EclsReenableRequestValidator()
        {
            RuleFor(x => x.Caller)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_]{1,50}\z");

            RuleFor(x => x.SerialNo)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,50}\z");

            RuleFor(x => x.Flag)
                .NotEmpty()
                .Matches(@"\A[A-Za-z0-9_\-]{1,20}\z");
        }
    }
}
