using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class CartProduct : Entity
    {
        public String? UserId { get; set; }
        public Int32 Quantity { get; set; }
        public Guid? AnonymousId { get; set; }
        public Guid ProductId { get; set; }
        public Product? Product { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
