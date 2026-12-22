using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Folder
{
    public int FolderId { get; set; }

    public int StorageId { get; set; }

    public string Name { get; set; } = null!;

    public long Weight { get; set; }

    public DateTime DateOfLoading { get; set; }

    public DateTime? DateOfLastUsage { get; set; }

    public virtual ICollection<FoldersFile> FoldersFiles { get; set; } = new List<FoldersFile>();

    public virtual Storage Storage { get; set; } = null!;

    public virtual ICollection<Folder> ExternalFolders { get; set; } = new List<Folder>();

    public virtual ICollection<Folder> InteriorFolders { get; set; } = new List<Folder>();
}
