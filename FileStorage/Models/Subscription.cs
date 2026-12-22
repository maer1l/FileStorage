using System;
using System.Collections.Generic;

namespace FileStorage.Models;

public partial class Subscription
{
    public int SubscriptionId { get; set; }

    public string Subscription1 { get; set; } = null!;

    public decimal SubscriptionPricePerMonth { get; set; }

    public long SubscriptionStorageLimit { get; set; }

    public virtual ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();
}
