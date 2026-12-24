using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
  public  class TBL_RODOMapping
    {
        public Guid shipmentid_Guid { get; set; }

        public Guid hawbid_Guid { get; set; }


        public Guid RO_Guid { get; set; }

        public Guid DO_Guid { get; set; }

        public int RO_Avbl_Qty { get; set; }

        public decimal RO_Avbl_Weight { get; set; }

        public int RO_Selected_Qty { get; set; }

        public decimal RO_Selected_Weight { get; set; }
        public int ChildFlag { get; set; }











        public Guid InvoiceId { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public Guid delivaryorderid { get; set; }
        public string selectedQtyForDO { get; set; }
        public string selectedWeightForDO { get; set; }
        public string AvailableQty { get; set; }
        public string AvailableWeight { get; set; }
    }
}
