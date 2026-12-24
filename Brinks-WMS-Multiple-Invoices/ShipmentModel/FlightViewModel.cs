using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class FlightViewModel
    {
        public Guid FlightGuid { get; set; }
        [Display(Name = "Airline")]
        public Guid AirlineGuid { get; set; }
        public string AirlineName { get; set; }
        public string FlightNo { get; set; }
        public string FromAirport { get; set; }
        public string ToAirport { get; set; }
        public Guid fromAirport_guid { get; set; }
        public Guid toAirport_guid { get; set; }
        public Guid fromCountry_guid { get; set; }
        public Guid toCountry_guid { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public string DepartureTime { get; set; }
        public string ArrivalTime { get; set; }
        public string AddedByUser { get; set; }
        public string AddedOnDate { get; set; }
        public List<AirPortViewModel> FromAirportList { get; set; } = new List<AirPortViewModel>();
        public List<AirPortViewModel> ToAirportList { get; set; } = new List<AirPortViewModel>();
    }
    public class CountryViewModel
    {
        public Guid guid { get; set; }
        public string name { get; set; }
    }

    public class AirPortViewModel
    {
        public Guid guid { get; set; }
        public string name { get; set; }
    }

    public class AirLineViewModel
    {
        public Guid guid { get; set; }
        public string name { get; set; }
    }

    public class CityViewModel
    {
        public Guid guid { get; set; }
        public string name { get; set; }
    }

}
