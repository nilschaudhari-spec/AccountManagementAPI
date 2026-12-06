using System.Data;
using AccountManagementService.CrossCutting.Attributes;
using Oracle.ManagedDataAccess.Client;

namespace AccountManagementService.Data.Oracle
{
    /// <summary>A bound parameter for a stored procedure call. Values are never concatenated into SQL.</summary>
    [NoLog]
    public sealed record ProcParam(
        string Name,
        OracleDbType Type,
        ParameterDirection Direction = ParameterDirection.Input,
        object? Value = null,
        int Size = 0)
    {
        public static ProcParam In(string name, OracleDbType type, object? value, int size = 0)
            => new(name, type, ParameterDirection.Input, value ?? DBNull.Value, size);

        public static ProcParam Out(string name, OracleDbType type, int size = 0)
            => new(name, type, ParameterDirection.Output, null, size);

        public static ProcParam RefCursorOut(string name)
            => new(name, OracleDbType.RefCursor, ParameterDirection.Output);
    }
}
