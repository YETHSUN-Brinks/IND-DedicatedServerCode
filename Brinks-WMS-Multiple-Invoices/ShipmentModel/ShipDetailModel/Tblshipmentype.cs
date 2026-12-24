using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
   public  class Tblshipmentype
    {
        public Guid Guid { get; set; }
        [Display(Name = "Shipment Type")]
        public string ShipmentType { get; set; }

    }
}
