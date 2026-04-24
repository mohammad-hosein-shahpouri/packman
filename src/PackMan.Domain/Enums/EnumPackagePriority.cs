namespace PackMan.Domain.Enums;

/// <summary>
/// Package priority levels
/// </summary>
public enum EnumPackagePriority : byte
{
    Required = 1,
    Important = 2,
    Standard = 3,
    Optional = 4,
    Extra = 5
}