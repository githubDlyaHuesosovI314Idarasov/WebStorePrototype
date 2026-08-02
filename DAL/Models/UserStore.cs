using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class UserStore : Entity
    {
        public String UserId { get; set; } = null!;
        public Guid UserStoreNotificationsId { get; set; }
        public String Name { get; set; } = null!;
        public Double Rating { get; set; }
        public String ThumbnailUrl { get; set; } = null!;
        public UserStoreNotifiactions UserStoreNotifications { get; set; } = null!;
        public IEnumerable<PaymentMethod> PaymentMethods { get; set; } = new List<PaymentMethod>();
        public IEnumerable<Location> Locations { get; set; } = new List<Location>();
        public IEnumerable<Review> Reviews { get; set; } = new List<Review>();
        public IEnumerable<Order> Orders { get; set; } = new List<Order>();
        public IEnumerable<Product> Products { get; set; } = new List<Product>();

    }
}
