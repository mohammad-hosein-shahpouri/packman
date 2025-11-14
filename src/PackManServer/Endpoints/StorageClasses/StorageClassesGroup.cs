namespace PackManServer.Endpoints.StorageClasses;

public class StorageClassesGroup : Group
{
    private const string GroupName = "StorageClasss";

    /// <summary>
    /// the constructor
    /// </summary>
    public StorageClassesGroup()
    {
        Configure(GroupName, _ =>
        {
        });
    }
}
