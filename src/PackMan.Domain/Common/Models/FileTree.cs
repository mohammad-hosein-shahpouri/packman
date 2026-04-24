namespace PackMan.Domain.Common.Models;

public class FileTree
{
    public required string Name { get; set; }
    public bool IsDirectory { get; set; }
    public List<FileTree> Nodes { get; set; } = [];

    public FileTree? this[string key]
    {
        get
        {
            return Nodes.FirstOrDefault(x => x.Name == key);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="path"></param>
    public void Append(string path)
    {
        var tree = this;
        Append(ref tree, path);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="paths"></param>
    /// <returns></returns>
    public static FileTree Create(params List<string> paths)
    {
        var normalizedPaths = paths.Select(s => s.Trim('/'));
        var tree = new FileTree
        {
            Name = "/",
            IsDirectory = true,
            Nodes = []
        };

        foreach (var path in normalizedPaths)
            Append(ref tree, path);


        return tree;
    }

    private static void Append(ref FileTree tree, string path)
       => Append(ref tree, [.. path.Split('/').Where(w => !string.IsNullOrWhiteSpace(w))]);
    private static void Append(ref FileTree tree, string[] path)
    {
        if (path.Length == 0)
            return;

        var node = tree.Nodes.FirstOrDefault(a => a.Name.Equals(path[0]));

        if (node is null)
        {
            tree.Nodes.Add(new FileTree
            {
                Name = path[0],
                IsDirectory = path.Length > 1,
                Nodes = []
            });
            node = tree.Nodes.FirstOrDefault(a => a.Name.Equals(path[0]));
        }
        Append(ref node!, path[1..]);
    }

}