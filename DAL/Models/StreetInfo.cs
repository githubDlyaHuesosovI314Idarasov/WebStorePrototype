using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
    public class StreetInfo
    {
        public String Name { get; set; } = null!;
        public String State { get; set; } = null!;
        public String City { get; set; } = null!;
        public String Suburb { get; set; } = null!;
        public String PostalCode { get; set; } = null!;
    }
}
