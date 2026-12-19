using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Usersubscription
{
    public int UserSubscriptionId { get; set; }

    public int PurchaseId { get; set; }

    public int SubscriptionId { get; set; }

    public string UserId { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public virtual Purchase Purchase { get; set; } = null!;

    public virtual Subscription Subscription { get; set; } = null!;

    public virtual AspNetUser User { get; set; } = null!;
}
