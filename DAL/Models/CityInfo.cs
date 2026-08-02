using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class CityInfo
    {
        public String Name { get; set; } = null!;
        public String State { get; set; } = null!;
        public String District { get; set; } = null!;
        public String Country { get; set; } = null!;
        public String PostalCode { get; set; } = null!;
        public String PlaceId { get; set; } = null!;

    }
}
