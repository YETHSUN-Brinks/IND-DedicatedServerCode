using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class TrackingShipmentVM
    {
        public Guid ShipmentId { get; set; }
        public Guid ParentShipmentId { get; set; }
        public int StatusId { get; set; }
        public string Remark { get; set; }

        public string OBTruckNumber { get; set; }
        public string OBAWBNumber { get; set; }
        public string ModeofTransport { get; set; }
        public string TruckNumber { get; set; }
        public string AirLineName { get; set; }
        public string AWBNumber { get; set; }
        public string Typeofvehicle { get; set; }
        public string Vendorname { get; set; }
        public string DocketNo { get; set; }
        public string PickupDocketNo { get; set; }
        public string BankRefNo { get; set; }
        public string IntrsnasitStatusDatetime { get; set; }
        public string OpenStatusDatetime { get; set; }
        public string VaultingDeliveryDatetime { get; set; }
        public string Reject { get; set; }
        public string Type { get; set; }
        public string Reason { get; set; }
        public string AddlCharges { get; set; }

        public List<TrackingShipmentRowVM> TrackingList { get; set; }
        public int retstatus { get; set; }
        public string retvalue { get; set; }
    }

    public class TrackingShipmentRowVM
    {
        public Guid ShipmentId { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string DocketNo { get; set; }
        public string ConsigneeName { get; set; }
        public string DeliveryType { get; set; }
        public string DeliveryAddress { get; set; }
        public int Statusid { get; set; }
        public string DeliveryBranch { get; set; }
        public string CustomerName { get; set; }
        public DateTime IntrsnasitStatusDatetime { get; set; }
        public DateTime VaultingDeliveryDatetime { get; set; }
        public bool Reject { get; set; }
        public string Type { get; set; }
        public string Reason { get; set; }
    }
}
