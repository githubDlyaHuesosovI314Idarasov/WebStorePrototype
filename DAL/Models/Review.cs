using System;
using System.Collections.Generic;
using System.Text;


namespace DAL.Models
{
    public class Review : Entity
    {
        public String? UserId { get; set; }
        public Double Rating { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? UserStoreId { get; set; }
        public DateTime CreatedAt { get; set; }
        public Product? Product { get; set; }
        public Comment UserComment { get; set; } = null!;
        public UserStore? UserStore { get; set; } 
        public IEnumerable<Comment> Comments { get; set; } = new List<Comment>();
    }
}
