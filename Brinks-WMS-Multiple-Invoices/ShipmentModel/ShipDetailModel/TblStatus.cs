using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
    public class TblStatus
    {
        public int statusid { get; set; }
        [Display(Name = "Status Name")]
        public string statusname { get; set; }
    }
    public class TblShipmentOrigin
    {
        public int shipmentid { get; set; }

        public string shipmentname { get; set; }
    }
}
