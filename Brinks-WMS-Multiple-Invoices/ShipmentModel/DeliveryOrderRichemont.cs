using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DeliveryOrderRichemont
    {
        public Guid DeliveryGuid { get; set; }
        public string deliveryto_Guid { get; set; }
        public string deliveryDate { get; set; }
        public string deliveryorderweight { get; set; }
        public string deliverytype_Guid { get; set; }
        public string authPerson { get; set; }
        public string deliveryOrderQty { get; set; }
        public string doNumber { get; set; }
        public string isInterCityDelivery { get; set; }
        public string interCity { get; set; }
        public decimal doInvoiceValue { get; set; }
        public string remarks { get; set; }
        public string statusid { get; set; }
        public bool ExportShipment { get; set; }
        public string billtocustomerid { get; set; }
        public int branchid { get; set; }


    }

    public class DeliveryUDTModel
    {
        public Guid shipmentid { get; set; }
        public string shipmentinvoiceid { get; set; }
        public string DocketNo { get; set; }
        public string Invoiceno { get; set; }
        public string Invoicedate { get; set; }
        public Guid consignee_customer_Guid { get; set; }
        public string noofboxes { get; set; }
        public string commodity_Guid { get; set; }
        public string netweight { get; set; }
        public string branchid { get; set; }
        public string commodity { get; set; }
    }
    public class DeliveryTrackingModel
    {
        public Guid ParentShipmentId { get; set; }
        public Guid DeliveryOrder_Guid { get; set; }

        public DateTime? Deliveryoutdate { get; set; }
        public DateTime? Intransitdate { get; set; }
        public DateTime? Delivereddate { get; set; }

        public Guid Routeno { get; set; }

        public string ModeofTransport { get; set; }
        public string VehicleNo { get; set; }
        public string AirLineName { get; set; }
        public string AWBNumber { get; set; }
        public string Vendorname { get; set; }
        public string DocketNo { get; set; }
        public string BankRefNo { get; set; }

        public string ReturnShipment { get; set; }
        public string ReasonRemarks { get; set; }
        public string Remarks { get; set; }

        public bool ReturnType { get; set; }
        public int Statusid { get; set; }
        public string BrinksHired { get; set; }
        public string AddedBy { get; set; }
    }
}
