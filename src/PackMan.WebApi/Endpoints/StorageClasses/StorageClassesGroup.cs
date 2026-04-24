namespace PackMan.WebApi.Endpoints.StorageClasses;

public class StorageClassesGroup : Group
{
    private const string GroupName = "StorageClass";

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
