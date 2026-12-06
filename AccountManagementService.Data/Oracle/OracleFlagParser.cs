using AccountManagementService.CrossCutting.Attributes;

namespace AccountManagementService.Data.Oracle
{
    [NoLog]
    public static class OracleFlagParser
    {
        private static readonly HashSet<string> SuccessValues =
            new(StringComparer.OrdinalIgnoreCase) { "Y", "YES", "S", "SUCCESS", "TRUE", "1" };

        private static readonly HashSet<string> AffirmativeValues =
            new(StringComparer.OrdinalIgnoreCase) { "Y", "YES", "TRUE", "1" };

        public static bool IsSuccess(string? flag)
            => flag is not null && SuccessValues.Contains(flag.Trim());

        public static bool IsAffirmative(string? flag)
            => flag is not null && AffirmativeValues.Contains(flag.Trim());
    }
}
