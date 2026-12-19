using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Purchase
{
    public int PurchaseId { get; set; }

    public int? PromocodeId { get; set; }

    public string UserId { get; set; } = null!;

    public DateTime PurchaseDate { get; set; }

    public decimal Purchase1 { get; set; }

    public virtual Promocode? Promocode { get; set; }

    public virtual AspNetUser User { get; set; } = null!;

    public virtual Usersubscription? Usersubscription { get; set; }
}
