using DAL.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class AddressInfo
    {
        public CityInfo City { get; set; } = null!;
        public StreetInfo Street { get; set; } = null!;
        public String HouseNumber { get; set; } = null!;
        public LocalityType LocalityType { get; set; }
    }
}
