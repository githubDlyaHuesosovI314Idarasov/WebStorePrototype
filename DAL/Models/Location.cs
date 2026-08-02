using DAL.Models.Enums;
using Redis.OM.Modeling;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class Location : Entity
    {
        public Guid UserStoreId { get; set; }
        public AddressInfo Address { get; set; } = null!;
        public UserStore? UserStore { get; set; } = null!;
        public IEnumerable<Stock> Stocks { get; set; } = new List<Stock>();


    }
}
