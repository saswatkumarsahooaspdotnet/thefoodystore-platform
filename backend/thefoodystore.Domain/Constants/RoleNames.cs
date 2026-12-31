using System;
using System.Collections.Generic;
using System.Text;

namespace thefoodystore.Domain.Constants
{
    public static class RoleNames
    {
        public const string Customer = "Customer";
        public const string RestaurantAdmin = "RestaurantAdmin";
        public const string DeliveryPartner = "DeliveryPartner";
        public const string SuperAdmin = "SuperAdmin";

        public static readonly string[] All = [Customer, RestaurantAdmin, DeliveryPartner, SuperAdmin];
    }
}
