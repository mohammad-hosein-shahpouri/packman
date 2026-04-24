namespace PackMan.Domain.Enums;

/// <summary>
/// Debian package architecture types
/// </summary>
public enum EnumArchitecture : byte
{
    All = 1,
    Amd64 = 2,
    I386 = 3,
    Arm64 = 4,
    Armhf = 5,
    Armel = 6,
    Mips64el = 7,
    Mipsel = 8,
    Ppc64el = 9,
    S390x = 10,
    Source = 11
}