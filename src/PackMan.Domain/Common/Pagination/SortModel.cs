namespace PackMan.Domain.Common.Pagination;

public class SortModel
{
    public string ColumnName { get; set; } = "Id";
    public bool IsAsc { get; set; } = false;
}
