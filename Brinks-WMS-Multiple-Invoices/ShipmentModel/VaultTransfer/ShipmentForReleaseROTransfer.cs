using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace ShipmentModel.VaultTransfer
{
    public class ShipmentForReleaseROTransfer
    {
        public Guid shipmentid { get; set; }
        public int branchid { get; set; }
        public string branchname { get; set; }
        public string mawbno { get; set; }
        public string Invoiceno { get; set; }
        public string Shipper { get; set; }
        public string Consignee { get; set; }
        [Display(Name = "Vaultin Date")]
        public DateTime vaultindate { get; set; }
        public string Commodity { get; set; }
        [Display(Name = "Release Avail Qty")]
        public int Release_Available_Qty { get; set; }
        [Display(Name = "Release Avail. WT")]
        public decimal Release_Available_Weight { get; set; }
        [Display(Name = "Net Qty")]
        public int contentqty { get; set; }
        [Display(Name = "Net WT")]
        public decimal netweight { get; set; }
        public Guid branchname_guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string hawbno { get; set; }
        public Boolean IsPackingListMandatoryInRO { get; set; }
    }
    public class ReleaseDetail_ReleaseTransfer
    {
        public Guid ReleaseOrderId_Guid { get; set; }
        [Display(Name = "RoRef No")]
        public string roreferenceno { get; set; }
        [Display(Name = "Release Qty")]
        public string releaseqty { get; set; }

        [Display(Name = "Release Weight")]
        public string releaseweight { get; set; }
        [Display(Name = "Available Qty")]
        public string available_qty { get; set; }
        [Display(Name = "Available Weight")]
        public string available_weight { get; set; }
        [Display(Name = "RO Date")]
        public string releaseorderdate { get; set; }
        public int ChildFlag { get; set; }
        public string ROAction { get; set; }
        public bool CheckBoxValue { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public string finnessid { get; set; }
    }

    public class ReleaseInvoiceDetail_ReleaseTransfer
    {
        public Guid shipmentid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid shipmentInvoceid { get; set; }
        [Display(Name = "Invoice No")]
        public string invoiceno { get; set; }
        public string IBInvoiceNumber { get; set; }
        [Display(Name = "RO Qty")]
        public string ROQTY { get; set; }
        [Display(Name = "RO Wt")]
        public string ROWT { get; set; }
        [Display(Name = "Invoice Date")]
        public string invoicedate { get; set; }
        public string CommodityName { get; set; }

        public Guid shipmentInvocecommodityid { get; set; }
        [Display(Name = "Avail Qty")]
        public string shipment_available_qty { get; set; }
        [Display(Name = "Avail Wt")]
        public string shipment_available_weight { get; set; }
        [Display(Name = "MAWB #")]
        public string mawbno { get; set; }
        [Display(Name = "RoRef No")]
        public string referenceno { get; set; }
        public Guid ro_guid { get; set; }
        [Display(Name = "Selected Qty For RT")] 
        //[RegularExpression(@"^[0-9]$",ErrorMessage ="Qty should be a valid numeric value")]
        [RegularExpression(@"^\d{0,9}?$", ErrorMessage = "Qty should be a valid numeric value.Maximum nine digits.")]
        public int selectedQtyForDO { get; set; }
        [Display(Name = "Selected WT For RT")]
        //[RegularExpression(@"(^\d*\.?\d*[1-9]+\d*$)|(^[1-9]+\d*\.\d*$)", ErrorMessage ="Weight should be a valid decimal value")]
        [RegularExpression(@"^\d{0,6}(\.\d{1,4})?$", ErrorMessage = "Invalid Target Weight; Maximum Four Decimal Points.")]
        public decimal selectedWeightForDO { get; set; }
        public int ChildFlag { get; set; }
        public string ROAction { get; set; }
        public string USED_NONUSED { get; set; }
        public string finnessid { get; set; }
    }

    public class ReleaseDetail_DataTable
    {
        public Guid shipmentid_guid { get; set; }
        public Guid releaseorder_guid { get; set; }
        public Guid shipmentinvoice_guid { get; set; }
        public Guid shipmentinvoicecommodity_guid { get; set; }
        public string RO_Available_Qty { get; set; }
        public string RO_Available_Weight { get; set; }
        public int RO_Selected_Qty { get; set; }
        public decimal RO_Selected_Weight { get; set; }
    }

    public class ReleaseTransfer_DataTable
    {
        public Guid shipmentid_guid { get; set; }
        public Guid releaseorder_guid { get; set; }
        public Guid shipmentinvoice_guid { get; set; }
        public Guid shipmentinvoicecommodity_guid { get; set; }
        public string RO_Available_Qty { get; set; }
        public string RO_Available_Weight { get; set; }
        public int RO_Selected_Qty { get; set; }
        public decimal RO_Selected_Weight { get; set; }
    }
    public class RTPackingListViewModel
    {
        public Guid packinglistid_to { get; set; }
        public Guid parent_packinglist_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        [Required]
        public string barno { get; set; }
        [Required]
        public decimal weight { get; set; }
        [Required]
        public Guid weight_UOM_Guid { get; set; }
        public string weight_Unit { get; set; }
        [Required]
        public string brand { get; set; }
        public string bartype { get; set; }
        public string containerno { get; set; }
        [Required]
        public string boxmark { get; set; }
        [Required]
        public string fineness { get; set; }
        public int statusid { get; set; }
        public string dbStatus { get; set; }
        public string action { get; set; }
        public string ibinvoiceno { get; set; }
        public string invoiceno { get; set; }
        public Guid bar_type_Guid { get; set; }
        public string Code { get; set; }
        public string Barname { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public Guid shipmentInvoceid { get; set; }
        public Guid shipment_commodity_id { get; set; }

        public string Commodity { get; set; }

        public string MawbNo { get; set; }
        public decimal InKgs { get; set; }
        public decimal InOz { get; set; }
        public string inbound_invoice_no { get; set; }
        public string outbound_invoice_no { get; set; }
        public Guid commoditytypeid { get; set; }
        public string New_Old { get; set; }
        [Display(Name = "RoRef No")]
        public string referenceno { get; set; }
        [Display(Name = "RO Date")]
        public string releaseorderdate { get; set; }
        public string releaserorderid_guid { get; set; }
        public string finnessid { get; set; }
    }

    public class RTPackingListModel
    {
        public Guid packinglistid_to { get; set; }
        public Guid parent_packinglist_Guid { get; set; }
        public string barno { get; set; }
        public Guid hawbid_Guid_to { get; set; }
        public Guid shipmentInvoceid_to { get; set; }
        public Guid shipmentInvocecommodityid_to { get; set; }
        public string inbound_invoice_no { get; set; }
        public string outbound_invoice_no { get; set; }
        public Guid commoditytypeid { get; set; }
        public string old_new { get; set; }
        public string releaserorderid_guid { get; set; }
    }
}
