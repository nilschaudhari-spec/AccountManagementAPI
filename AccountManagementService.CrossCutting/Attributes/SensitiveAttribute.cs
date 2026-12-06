namespace AccountManagementService.CrossCutting.Attributes
{
    /// <summary>
    /// Marks a property as personal/sensitive data (PAN, DOB, name...).
    /// LogArgumentSanitizer replaces its value with ***REDACTED*** in method-argument and result logs.
    /// It does NOT affect the JSON returned to the API caller.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public sealed class SensitiveAttribute : Attribute
    {
    }
}
