using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
    public class RelaseOrderCancelData
    {

        public List<ReleaseOrderCancelPackingList> pckList { get; set; }
        public ReleaseOrderDocument docs { get; set; }
        public CancelReleaseOrderHeader Cancelheader { get; set; }
        public List<InvoiceViewModel> invoiceList { get; set; }
    }

    public class CancelReleaseOrderHeader
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string mawbno { get; set; }
        public string RoNo { get; set; }
        public Guid releaseorder_Guid { get; set; }
        public Guid Cancel_Guid { get; set; }
        public int cancelqty { get; set; }
        public decimal cancelweight { get; set; }
        public int CreatedBy { get; set; }
        public string cancelremarks { get; set; }
    }

    public class ReleaseOrderCancelPackingList
    {
        public Guid ROPackingList_Guid { get; set; }
        public Guid ReleaseOrder_Guid { get; set; }
        public Guid packinglistid_Guid { get; set; }
        public Guid cancel_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public decimal weight { get; set; }
        public int statusid { get; set; }
        public Guid bar_type_Guid { get; set; }
        public Guid shipment_invoice_commodity_id { get; set; }
        public Guid shipment_invoice_id { get; set; }
    }
}

