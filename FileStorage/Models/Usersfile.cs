using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Usersfile
{
    public int FileId { get; set; }

    public string Path { get; set; } = null!;

    public long Weight { get; set; }

    public string? Extension { get; set; }

    public string? Type { get; set; }

    public DateTime DateOfLoading { get; set; }

    public DateTime DateOfLastUsage { get; set; }

    public bool Encrypted { get; set; }

    public bool NeedEncryption { get; set; }

    public virtual ICollection<Foldersfile> Foldersfiles { get; set; } = new List<Foldersfile>();
}
