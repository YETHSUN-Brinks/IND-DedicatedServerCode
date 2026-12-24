using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DischargePortViewmodel
    {
        public Guid seaportid { get; set; }
        [Display(Name = "State Name")]
        public string StateName { get; set; }
        public string StateGuid { get; set; }
        [Display(Name = "City Name")]
        public string CityName { get; set; }
        public string CityGuid { get; set; }
        [Display(Name = "Port Code")]
        public string portcode { get; set; }
        [Display(Name = "Port Name")]
        public string portname { get; set; }
               
    }
}
