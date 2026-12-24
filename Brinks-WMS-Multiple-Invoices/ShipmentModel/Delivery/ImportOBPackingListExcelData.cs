using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
   public class ImportOBPackingListExcelData
    {

        public string packinglistid_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string inboundmawbno { get; set; }
        public string inboundinvoicenumber { get; set; }
        public string inboundcommoditytype { get; set; }
        public string barno { get; set; }
        public string bar_type_Guid { get; set; }
        public string mawbNo { get; set; }
        public decimal weight { get; set; }
        public string weighttype { get; set; }
        public Guid weighttype_Guid { get; set; }
        public string brand { get; set; }
        public string containerno { get; set; }
        public string boxmark { get; set; }
        public string fineness { get; set; }
        public decimal InKgs { get; set; }
        public decimal InOz { get; set; }
        public string problem { get; set; }
        public bool isproblematic { get; set; }
        public string bartype { get; set; }
        public string weight_Unit { get; set; }
        public Guid weight_UOM_Guid { get; set; }
        public string problematic_data { get; set; }
    }
}
