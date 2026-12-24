using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class OrigineSite_Viewmodel
    {
        public Guid GUID { get; set; }
        [Display(Name = "Site Name")]
        public string SiteName { get; set; }
        [Display(Name = "Site Code")]
        public int SiteCode { get; set; }
        [Display(Name = "City Name")]
        public string City { get; set; }
        [Display(Name = "Address")]
        public string Address { get; set; }
        [Display(Name = "State Name")]
        public string State { get; set; }
        public string PostalCode { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string TimeZoneID { get; set; }
        public string MasterCountry_ID { get; set; }
        [Display(Name ="Country Name")]
        public string MasterCountryName { get; set; }
        [Display(Name = "Country Name")]
        public string MasterCountryAbbreviation { get; set; }

        public string Airportcode { get; set; }
    }
}
