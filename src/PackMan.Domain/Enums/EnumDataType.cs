namespace PackMan.Domain.Enums;

public enum EnumDataType
{
    Number = 1,
    CommaSeparatedNumber,

    //Float,
    String,

    Date,
    Time,
    DateTime,
    Boolean,

    /// <summary>
    /// Use for dropdown
    /// </summary>
    Enum,

    Rate,
    Email,
    PhoneNumber
}
