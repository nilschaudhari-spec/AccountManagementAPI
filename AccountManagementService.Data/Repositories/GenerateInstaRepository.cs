using AccountManagementService.CrossCutting.Attributes;
using AccountManagementService.Data.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Repositories
{
    public sealed class GenerateInstaParams
    {
        [Sensitive] public string PanNo { get; init; } = string.Empty;
        [Sensitive] public string? UserId { get; init; }
        [Sensitive] public string? Password { get; init; }
        public string? ExistingCust { get; init; }
        [Sensitive] public string? UpdateIp { get; init; }
        public string CallerPage { get; init; } = string.Empty;
        public string? FormNo { get; init; }
        public string? IedEmployerNameOthers { get; init; }
        public string? IedClientDesgOthers { get; init; }
        public string? IedEmployerCode { get; init; }
        public string? IedClientDesgCode { get; init; }
        [Sensitive] public string? IadMobile { get; init; }
    }

    /// <summary>OUT parameters of SP_GENERATE_INSTA_FOR_SITE.</summary>
    public sealed class GenerateInstaOutput
    {
        public string? SuccessFlag { get; init; }
        public string? ErrorMsg { get; init; }
    }

    public interface IGenerateInstaRepository
    {
        Task<GenerateInstaOutput> ExecuteAsync(GenerateInstaParams p, CancellationToken ct = default);
    }

    [NoLog]
    public sealed class GenerateInstaRepository : IGenerateInstaRepository
    {
        public const string ProcedureName = "SP_GENERATE_INSTA_FOR_SITE";
        private readonly IStoredProcedureExecutor _executor;

        public GenerateInstaRepository(IStoredProcedureExecutor executor) => _executor = executor;

        public async Task<GenerateInstaOutput> ExecuteAsync(GenerateInstaParams p, CancellationToken ct = default)
        {
            var o = await _executor.ExecuteAsync(ProcedureName,
            [
                ProcParam.In("V_PAN_NO",                   OracleDbType.Varchar2, p.PanNo, 20),
                ProcParam.In("V_USER_ID",                  OracleDbType.Varchar2, p.UserId, 100),
                ProcParam.In("V_PASSWORD",                 OracleDbType.Varchar2, p.Password, 128),
                ProcParam.In("V_EXISTINGCUST",             OracleDbType.Char,     p.ExistingCust, 10),
                ProcParam.In("V_UPDATE_IP",                OracleDbType.Varchar2, p.UpdateIp, 64),
                ProcParam.In("V_CALLER_PAGE",              OracleDbType.Varchar2, p.CallerPage, 100),
                ProcParam.Out("V_SUCCESS_FLG",             OracleDbType.Char,     20),
                ProcParam.Out("V_ERROR_MSG",               OracleDbType.Varchar2, 4000),
                ProcParam.In("V_FORM_NO",                  OracleDbType.Varchar2, p.FormNo, 50),
                ProcParam.In("V_IED_EMPLOYER_NAME_OTHERS", OracleDbType.Varchar2, p.IedEmployerNameOthers, 200),
                ProcParam.In("V_IED_CLIENT_DESG_OTHERS",   OracleDbType.Varchar2, p.IedClientDesgOthers, 150),
                ProcParam.In("V_IED_EMPLOYER_CODE",        OracleDbType.Varchar2, p.IedEmployerCode, 50),
                ProcParam.In("V_IED_CLIENT_DESG_CODE",     OracleDbType.Varchar2, p.IedClientDesgCode, 50),
                ProcParam.In("V_IAD_MOBILE",               OracleDbType.Varchar2, p.IadMobile, 30),
            ], ct,
            commitWhen: outputs => OracleFlagParser.IsSuccess((outputs["V_SUCCESS_FLG"] as string)?.Trim()));

            return new GenerateInstaOutput
            {
                SuccessFlag = (o["V_SUCCESS_FLG"] as string)?.Trim(),
                ErrorMsg = o["V_ERROR_MSG"] as string
            };
        }
    }
}
