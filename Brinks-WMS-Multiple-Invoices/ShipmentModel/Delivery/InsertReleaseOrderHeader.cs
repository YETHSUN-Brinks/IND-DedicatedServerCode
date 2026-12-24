using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
    public class InsertReleaseOrderHeader
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string mawbno { get; set; }
        public string branchid { get; set; }
        public string referenceno { get; set; }
        public DateTime releaseorderdate { get; set; }
        public DateTime releaseondate { get; set; }

        public string request_flag { get; set; }
        public string selectedreleaseorderdate { get; set; }
        public string selectedreleaseondate { get; set; }
        public int releaseqty { get; set; }
        //[RegularExpression(@"^\d{0,6}(\.\d{1,2})?$", ErrorMessage = "Invalid Rlease weight")]
        public decimal releaseweight { get; set; }
        public decimal OBweight { get; set; }
        public int CreatedBy { get; set; }
        [DataType(DataType.MultilineText)]
        public string ROremarks { get; set; }
        public string OBremarks { get; set; }
        public int statusid { get; set; }
        public bool isCreatedInternally { get; set; }
        public Guid releaseorder_Guid { get; set; }
        public bool isapproved { get; set; }
        public string statusname { get; set; }
        public string brinksref_no { get; set; }
        [Display(Name = "Consignee Name")]
        public string consignee_name { get; set; }
        public string invoiceno { get; set; }

        public List<InvoiceViewModel> invoiceList { get; set; }
        public bool IsPackListMandatory { get; set; }
        public int releaseordertypeid { get; set; }
        public Nullable<int> ROABranchId { get; set; }
    }
}
