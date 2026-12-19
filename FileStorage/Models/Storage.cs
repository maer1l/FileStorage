using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Storage
{
    public int StorageId { get; set; }

    public string UserId { get; set; } = null!;

    public long UsedCapacity { get; set; }

    public virtual ICollection<Folder> Folders { get; set; } = new List<Folder>();

    public virtual AspNetUser User { get; set; } = null!;
}
