using System;
using System.Collections.Generic;
using System.Text;

namespace thefoodystore.Domain.Constants
{
    public static class OrderStatuses
    {
        public const string Placed = "Placed";
        public const string Accepted = "Accepted";
        public const string Preparing = "Preparing";
        public const string ReadyForPickup = "ReadyForPickup";
        public const string PickedUp = "PickedUp";
        public const string Delivered = "Delivered";
        public const string Cancelled = "Cancelled";
    }
}
