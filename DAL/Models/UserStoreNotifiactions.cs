using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class UserStoreNotifiactions : Entity
    {
        public Guid UserStoreId { get; set; }
        public UserStore UserStore { get; set; } = null!;
        public IEnumerable<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
