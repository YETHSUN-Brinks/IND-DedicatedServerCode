using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ShipmentModel
{
    public class ShipperViewModel
    {
        public int ShipperID { get; set; }
        public string ShipperName { get; set; }
        public string CountryName { get; set; }
        public string Address { get; set; }
        public string  CustomerMail { get; set; }
        public string  TelePhone { get; set; }
    }
}