using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
   public  class CommodityType_ViewModel:CommodityGroup_ViewModel
    {
        public int CommodityTypeID { get; set; }
        public string  CommodityTypeName { get; set; }
    }
}
