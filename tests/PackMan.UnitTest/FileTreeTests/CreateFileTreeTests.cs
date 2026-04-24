using FluentAssertions;
using PackMan.Domain.Common.Models;

namespace PackMan.UnitTest.FileTreeTests;

public class CreateFileTreeTests
{
    [Test]
    public void ShouldCreateFileTree()
    {
        var files = new List<string>
        {
            "/folder1/sub_folder1/file1.txt",
            "/folder1/sub_folder2/file2.txt",
            "/folder2/file1.txt",
            "/folder2/file2.txt",
            "/file1.txt"
        };

        var actualFileTree = FileTree.Create(files);

        var expectedFileTee = new FileTree
        {
            Name = "/",
            IsDirectory = true,
            Nodes =
            [
                new FileTree
                {
                    Name = "folder1",
                    IsDirectory = true,
                    Nodes =
                    [
                        new()
                        {
                            Name = "sub_folder1",
                            IsDirectory = true,
                            Nodes = new List<FileTree>
                            {
                                new() {
                                    Name = "file1.txt",
                                    IsDirectory = false,
                                    Nodes = new List<FileTree>()
                                }
                            }
                        },
                        new()
                        {
                            Name = "sub_folder2",
                            IsDirectory = true,
                            Nodes =
                            [
                                new() {
                                    Name = "file2.txt",
                                    IsDirectory = false,
                                    Nodes = new List<FileTree>()
                                }
                            ]
                        }
                    ]
                },
                new FileTree
                {
                    Name = "folder2",
                    IsDirectory = true,
                    Nodes =
                    [
                        new()
                        {
                            Name = "file1.txt",
                            IsDirectory = false,
                            Nodes = []
                        },
                        new ()
                        {
                            Name = "file2.txt",
                            IsDirectory = false,
                            Nodes = []
                        }
                    ]
                },
                new ()
                {
                    Name = "file1.txt",
                    IsDirectory = false,
                    Nodes = []
                }
            ]
        };

        actualFileTree.Should().BeEquivalentTo(expectedFileTee);

    }
}