using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Foldersfile
{
    public int FolderFileId { get; set; }

    public int FolderId { get; set; }

    public int FileId { get; set; }

    public string Filename { get; set; } = null!;

    public DateTime DateOfLoading { get; set; }

    public DateTime DateOfLastUsage { get; set; }

    public virtual Usersfile File { get; set; } = null!;

    public virtual Folder Folder { get; set; } = null!;
}
