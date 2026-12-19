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

    public DateTime DateOfLastUsage { get; set; }

    public virtual ICollection<Foldersfile> Foldersfiles { get; set; } = new List<Foldersfile>();

    public virtual Storage Storage { get; set; } = null!;
}
