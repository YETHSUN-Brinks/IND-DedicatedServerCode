using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class BrinksSiteViewModel
    {
        public Guid guid { get; set; }

        public string code { get; set; }

        public string name { get; set; }

        public string Country { get; set; }

        public Guid Country_Guid { get; set; }

        public string Sitecode { get; set; }

        public string Site { get; set; }

        public string TimeZone { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedUser { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string CityGuid { get; set; }
        public dynamic CityList { get; set; }
    }
}
