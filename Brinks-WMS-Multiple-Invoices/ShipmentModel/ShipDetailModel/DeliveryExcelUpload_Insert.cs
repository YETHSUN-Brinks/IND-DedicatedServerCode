using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
    public class DeliveryExcelUpload_Insert
    {

        public Guid DeliveryOrder_Guid { get; set; }
        public Guid releaseorder_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string mawbno { get; set; }
        public int  barno { get; set; }
        public decimal weight { get; set; }
        public string weighttype { get; set; }
        public Guid weighttype_Guid { get; set; }
        public string brand { get; set; }
        public string boxmark { get; set; }
        public string fineness { get; set; }
        public string filename { get; set; }
        public string filepath { get; set; }
        public DateTime uploadedon { get; set; }
        public int uploadedb { get; set; }
        public string type { get; set; }
        public string problem { get; set; }
        public bool isproblematic { get; set; }
        public string packinglistid_Guid { get; set; }
        public string problematic_data { get; set; }
        public string bartype { get; set; }
        public string invoiceno { get; set; }
        public string CommodityName { get; set; }

    }
}
