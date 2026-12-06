using System.ComponentModel.DataAnnotations;
using AccountManagementService.CrossCutting.Attributes;

namespace AccountManagementService.Data.Oracle
{
    /// <summary>
    /// Oracle settings. The connection string must NEVER be committed:
    /// supply it via environment variable (Oracle__ConnectionString), user-secrets or a vault.
    /// </summary>
    [NoLog]
    public sealed class OracleOptions
    {
        public const string SectionName = "Oracle";

        [Required(AllowEmptyStrings = false)]
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>Command timeout in seconds.</summary>
        [Range(1, 600)]
        public int CommandTimeoutSeconds { get; set; } = 30;

        /// <summary>Path to JSON file containing AllowedProcedures.</summary>
        public string AllowedProceduresFile { get; set; } = "allowed-procedures.json";

        /// <summary>
        /// Allow-list of procedures that may be executed (e.g. "PKG_ACCOUNT.GET_ACCOUNT").
        /// Empty = no procedure can be executed (fail closed).
        /// </summary>
        public string[] AllowedProcedures { get; set; } = Array.Empty<string>();
    }
}
