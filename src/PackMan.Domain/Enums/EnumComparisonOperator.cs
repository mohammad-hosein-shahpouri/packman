namespace PackMan.Domain.Enums;

[Flags]
public enum EnumComparisonOperator
{
    EqualTo = 1,
    NotEqualTo,
    GreaterThan,
    LessThan,
    GreaterThanOrEqual,
    LessThanOrEqual,
    Contains,
    NotContains,
    StartsWith,
    EndsWith
}
