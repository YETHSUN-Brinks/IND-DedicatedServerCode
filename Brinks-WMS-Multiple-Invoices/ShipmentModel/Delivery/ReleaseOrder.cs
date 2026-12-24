using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
   public class ReleaseOrder
    {
        public Guid RO_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        [Display(Name = "MAWB#")]
        public string mawbno { get; set; }
        [Display(Name = "Shipper Name")]
        public string ShipperName { get; set; }
        [Display(Name = "Consignee Name")]
        public string ConsigneeName { get; set; }
        [Display(Name = "Commodity")]
        public string CommodityType { get; set; }
        [Display(Name = "Release Qty")]
        public int releaseqty { get; set; }
        [Display(Name = "Release Wt.")]
        public decimal releaseweight { get; set; }
        [Display(Name = "Balance Qty")]
        public int BalanceStock { get; set; }
        [Display(Name = "Balance Wt.")]
        public decimal BalanceWeight { get; set; }
        [Display(Name = "Release Order Date")]
        public DateTime releaseorderdate { get; set; }
        [Display(Name = "Ref. #")]
        public string referenceno { get; set; }
        [Display(Name = "Status")]
        public string statusname { get; set; }
        public string branchname { get; set; }
        public string WeightType { get; set; }
        public bool IsPackListMandatory { get; set; }
        public string InvoiceNumber { get; set; }
    }
}

