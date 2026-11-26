using System;
using System.Collections.Generic;
using System.Text;

namespace AttributeExample
{
    [Discaunt(30, IsAddable = false)]
    [Discaunt(40, IsAddable = false)]
    internal class SubscriptionProduct : Product
    {
        public byte Duration { get; set; }
    }
}
