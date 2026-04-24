namespace PackMan.Domain.Enums;

/// <summary>
/// Multi-Architecture support types
/// </summary>
public enum EnumMultiArchType : byte
{
    None = 1,
    Foreign = 2,
    Same = 3,
    Allowed = 4
}