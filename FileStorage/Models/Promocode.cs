using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Promocode
{
    public int PromocodeId { get; set; }

    public string Promocode1 { get; set; } = null!;

    public decimal Discount { get; set; }

    public int Usages { get; set; }

    public DateTime PromocodeStart { get; set; }

    public DateTime PromocodeEnd { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
