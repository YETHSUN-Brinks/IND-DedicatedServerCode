using System;
using System.Collections.Generic;

namespace ShipmentModel
{
    public class CITYViewModel
    {
        public Guid Guid { get; set; }
        public string Country { get; set; }
        public Guid Country_Guid { get; set; }
        public string State { get; set; }
        public Guid State_Guid { get; set; }
        public string City { get; set; }
        public string CreatedUser { get; set; }
        public List<CountryViewModel> CountryList { get; set; } = new List<CountryViewModel>();
        public dynamic StateList { get; set; }
        public string AirportCode { get; set; }
    }
}
