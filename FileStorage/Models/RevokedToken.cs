using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class RevokedToken
{
    public string Jti { get; set; } = null!;

    public DateTime TokenDeadDate { get; set; }
}
