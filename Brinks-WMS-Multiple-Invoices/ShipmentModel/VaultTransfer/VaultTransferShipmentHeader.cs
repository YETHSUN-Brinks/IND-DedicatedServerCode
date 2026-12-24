using ShipmentModel.ShipDetailModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class VaultTransferShipmentHeader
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
        public Guid transfer_to_shipment_guid { get; set; }
        public Guid original_shipment_Guid { get; set; }
        public Guid transfer_to_hawb_guid { get; set; }
        public int transfer_from_branchid { get; set; }
        public int transfer_to_branchid { get; set; }
        public Guid transfer_from_vault_Guid { get; set; }
        public Guid transfer_to_vault_Guid { get; set; }
        public Guid carrier_Guid { get; set; }
        public int transfer_qty { get; set; }
        public decimal transfer_weight { get; set; }
        public Guid transfer_weight_type_Guid { get; set; }
        public int vehicleid { get; set; }
        public DateTime transferdate { get; set; }
        public string selectedtransferdate { get; set; }
        [DataType(DataType.MultilineText)]
        public string remarks { get; set; }   
        public int createdby { get; set; }
        public Guid transfer_from_shipment_Guid { get; set; }
        public Guid transfer_from_hawbid_Guid { get; set; }

        public List<ModeTransfer> ModeTransfers { get; set; }
        public string SelectedModeTransfers { get; set; }
        public string vehicalNo { get; set; }
        public string typeofVehical { get; set; }

        public int RO_qty { get; set; }
        public decimal RO_weight { get; set; }
        public int Ship_qty { get; set; }
        public decimal Ship_weight { get; set; }
    }
}
