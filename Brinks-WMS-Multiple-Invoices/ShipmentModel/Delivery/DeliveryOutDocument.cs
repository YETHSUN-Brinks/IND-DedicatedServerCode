using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShipmentModel.Delivery
{
    public class DeliveryOutDocument
    {
        public Guid Document_Guid { get; set; }
        public Guid DeliveryOut_Guid { get; set; }
        public string document_type { get; set; }
        public HttpFileCollectionBase files { get; set; }
        public string path { get; set; }
        public string ShipmentId { get; set; }
        public string ParentShipmentId { get; set; }
        public string filename { get; set; }
        public string remarks { get; set; }
        public int CreatedBy { get; set; }
        public string DocketNo { get; set; }
        public bool IsRejected { get; set; }
        public string RejectType { get; set; }
        public string RejectReason { get; set; }
        public string DeliveryType { get; set; }
        public string DeliveryCustomer { get; set; }
        public string DeliveryAddress { get; set; }
        public string IntransitBranch { get; set; }
        public string StatusId { get; set; }
        public string IntransitBranchName { get; set; }
        public string Combine_Tracking_No { get; set; }
        public string StatusName { get; set; }
    }
}
