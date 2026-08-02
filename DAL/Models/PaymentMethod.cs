using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class PaymentMethod : Entity
    {
        public Guid UserStoreId { get; set; }
        public UserStore UserStore { get; set; } = null!;
        public String Name { get; set; } = null!;
        public String Description { get; set; } = null!;
        public String? Value { get; set; }
        public String? ThumbnailUrl { get; set; }
    }
}
