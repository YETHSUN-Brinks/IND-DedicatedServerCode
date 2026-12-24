using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
    public class Do_ViewModel
    {
        public Guid DO_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        [Display(Name = "MAWB #")]
        public string mawbno { get; set; }
        [Display(Name = "Invoice No")]
        public string invoiceno { get; set; }
        [Display(Name = "Shipper Name")]
        public string ShipperName { get; set; }
        [Display(Name = "Consignee Name")]
        public string ConsigneeName { get; set; }
        [Display(Name = "Commodity")]
        public string CommodityType { get; set; }
        [Display(Name = "DeliveryOrder Qty")]
        public int deliveryorderqty { get; set; }
        [Display(Name = "Delivery Weight")]
        public double deliveryorderweight { get; set; }
        [Display(Name = "Balance Stock")]
        public int BalanceStock { get; set; }
        [Display(Name = "Delivery Date")]
        public DateTime? deliverydate { get; set; }
        public string _deliverydate { get; set; }
        [Display(Name = "DO RefNo")]
        public string doreferenceno { get; set; }
        [Display(Name = "Status")]
        public string statusname { get; set; }
        [Display(Name = "Branch")]
        public string branchname { get; set; }
        //added by priyanka for Domestic
        public string shipmentCategory_ID { get; set; }
        public string parent_shipment_Guid { get; set; }
        public string Combine_Tracking_No { get; set; }
        public string Dorefno { get; set; }
        public string DeliveryOrderGuid { get; set; }
        public string DeliveryType { get; set; }
    }

    /// <summary>
    /// DO Creation
    /// </summary>
    public class DoCreation_Viewmodel
    {
        public string ShipmentControllerCode { get; set; }
        public string ShipmentControl { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        [Display(Name = "MAWB #")]
        public string mawbno { get; set; }
        [Display(Name = "Shipper Name")]
        public string ShipperName { get; set; }
        [Display(Name = "Consignee Name")]
        public string ConsigneeName { get; set; }
        [Display(Name = "Commodity")]
        public string Commodity { get; set; }
        [Display(Name = "Available Qty")]
        public int AvailableQty { get; set; }
        [Display(Name = "Available Weight")]
        public decimal AvailableWeight { get; set; }
        [Display(Name = "Net Qty")]
        public int NetQty { get; set; }
        [Display(Name = "Net Weight")]
        public double NetWeight { get; set; }
        [Display(Name = "Branch")]
        public string branchname { get; set; }
        public int branchid { get; set; }
        [Display(Name = "HAWB #")]
        public string hawbno { get; set; }
        public double DOWt { get; set; }
        public double DoQty { get; set; }
        public string netweighttype { get; set; }
        public string OBInvoiceNo { get; set; }
        //added by priyanka 25042023
        public string ConsigneeCode { get; set; }
        public string commoditygroup_Guid { get; set; }

        public string invoicedate { get; set; }
        public string vaultindate { get; set; }
    }


    //Sagar

    public class DoCreationMultipleRO_Viewmodel
    {
        public string ShipmentControllerCode { get; set; }
        public string ShipmentControl { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        [Display(Name = "RO No #")]
        public string referenceno { get; set; }
        [Display(Name = "RO Qty")]
        public string releaseqty { get; set; }
        [Display(Name = "RO Weight")]
        public string releaseweight { get; set; }

        [Display(Name = "Available Qty")]
        public int AvailableQty { get; set; }
        [Display(Name = "Available Weight")]
        public decimal AvailableWeight { get; set; }

        [Display(Name = "RO Date")]
        public string ROdate { get; set; }
        //[Display(Name = "Net Qty")]
        //public int NetQty { get; set; }
        //[Display(Name = "Net Weight")]
        //public double NetWeight { get; set; }
        //[Display(Name = "Branch")]
        //public string branchname { get; set; }
        //public int branchid { get; set; }
        //[Display(Name = "HAWB #")]
        //public string hawbno { get; set; }
        //public double DOWt { get; set; }
        //public double DoQty { get; set; }
        //public string netweighttype { get; set; }
    }

    //Sagar













    /// <summary>
    /// DO_Insert Details
    /// </summary>
    public class DoInsert_Viewmodel
    {
        public string ShipmentControllerCode { get; set; }
        public Guid deliveryorder_guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid deliveryto_Guid { get; set; }
        public string _deliverydate { get; set; }
        public DateTime deliverydate { get; set; }
        public Guid deliverytype_Guid { get; set; }
        public string mawbno { get; set; }
        public int branchid { get; set; }
        public string doreferenceno { get; set; }
        public int deliveryorderqty { get; set; }
        public decimal deliveryorderweight { get; set; }
        public Guid authorizedperson_Guid { get; set; }
        public int routeid { get; set; }
        public int brinkscustodian1id { get; set; }
        public string remarks { get; set; }
        public DateTime DateCreated { get; set; }
        public int CreatedBy { get; set; }
        public DateTime DateModified { get; set; }
        public int ModifiedBy { get; set; }
        public int statusid { get; set; }
        public DateTime DateApproved { get; set; }
        public bool ApprovedBy { get; set; }
        public Guid deliveryorder_guid_edit { get; set; }
        public string deliveryorder_guid_editt { get; set; }

        //added by priyanka
        public string deliverydateEmail { get; set; }
        public string deliverytime { get; set; }
        public string refereanceno { get; set; }

        public List<RO_DOChild> Typerodo { get; set; }

        //   public List<RO_DOChild> roDOMapping { get; set; }
        public List<InvoiceViewModelForDO> Typerodo1 { get; set; }

        public List<InvoiceUDTForDO> uniqueInvoiceList { get; set; }
        public Guid InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }

        public string hawbno { get; set; }
        //Start: IsInterCityDelivery: May2023 - AnithaByval
        public int isInterCityDelivery { get; set; }
        public Nullable<Guid> InterCityDelivery_CityID { get; set; }
        public int  ExportShipment { get; set; }
        public string CountryName { get; set; }
        public string HSNNo { get; set; }
        public string InvoiceValue { get; set; }
        //end
        public string Bankrefno { get; set; }
    }

    /// <summary>
    /// List of Delivery Type
    /// </summary>
    public class DeliveryTypeList
    {
        public Guid deliveryType_Guid { get; set; }
        public string DeliveryTypeCode { get; set; }
        public string DeliveryType { get; set; }
    }
    /// <summary>
    /// Get list of Brinks custodian
    /// </summary>
    public class BrinksCutodian
    {
        public int employeeid { get; set; }
        public string employeename { get; set; }
    }
    /// <summary>
    /// Get listof Route
    /// </summary>
    public class RouteList
    {
        public string routeid { get; set; }
        public string routeno { get; set; }
    }
    public class DO_packinglist
    {
        // barno,weight,brand,boxmark,fineness
        public Guid releaseorder_Guid { get; set; }

        public Guid packinglistid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        [Display(Name = "BarNo")]
        public string barno { get; set; }
        [Display(Name = "Weigth")]
        public double weight { get; set; }
        public Guid weight_UOM_Guid { get; set; }
        [Display(Name = "Brand")]
        public string brand { get; set; }
        [Display(Name = "Boxmark")]
        public string boxmark { get; set; }
        [Display(Name = "Fineness")]
        public string fineness { get; set; }
        public string weighttype { get; set; }
        public Guid barType_Guid { get; set; }
        public string Bartype { get; set; }

        public string CommodityName { get; set; }
        public string InvoiceNumber { get; set; }

        public Guid shipment_invoice_id { get; set; }
        public Guid shipment_invoice_commodity_id { get; set; }
        [Display(Name = "RO Ref. No")]
        public string referenceno { get; set; }
        [Display(Name = "Ro Date")]
        public string ROdate { get; set; }
        public string ROPLMandatory { get; set; }
        public string inbound_invoice_no { get; set; }
    }

    public class Insert_Dopackinglist
    {
        //public Guid Guid { get; set; }
        public Guid DOPackingList_Guid { get; set; }
        public Guid DeliveryOrder_Guid { get; set; }
        public Guid ReleaseOrder_Guid { get; set; }
        public Guid packinglistid_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public int statusid { get; set; }
    }
    public class DO_DocumentUpload
    {
        public Guid Guid { get; set; }
        public Guid DeliveryOrder_Guid { get; set; }
        public string document_type { get; set; }
        public string path { get; set; }
        public string filename { get; set; }
        public string remarks { get; set; }
        public DateTime DateCreated { get; set; }
        public int CreatedBy { get; set; }

        public DateTime DateModified { get; set; }

        public int ModifiedBy { get; set; }
        public int Userid { get; set; }
        public string DocumentType { get; set; }
    }
    public class Ro_Do_Childmaster
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid ro_guid { get; set; }
        [Display(Name = "MAWB #")]
        public string mawbno { get; set; }
        [Display(Name = "Shipper Name")]
        public string ShipperName { get; set; }
        [Display(Name = "Consignee Name")]
        public string ConsigneeName { get; set; }
        [Display(Name = "Commodity")]
        public string Commodity { get; set; }
        [Display(Name = "Available Qty")]
        public int AvailableQty { get; set; }
        [Display(Name = "Available Weight")]
        public decimal AvailableWeight { get; set; }
        [Display(Name = "Net Qty")]
        public int NetQty { get; set; }
        [Display(Name = "Net Weight")]
        public double NetWeight { get; set; }
        [Display(Name = "Branch")]
        public string branchname { get; set; }
        [Display(Name = "HAWB #")]
        public string hawbno { get; set; }
        public double DOWt { get; set; }
        public int DoQty { get; set; }
        [Display(Name = "RoRef No")]

        public string referenceno { get; set; }
        public int ChildFlag { get; set; }
        public string ROdate { get; set; }
        public string ROAction { get; set; }

        //Sagar - to add release weight and qty

        public double releaseQty { get; set; }
        public int releaseWeight { get; set; }
        //Sagar
        public bool CheckBoxValue { get; set; }
    }
    public class TblShipStatus
    {
        // public Guid Guid { get; set; }
        public Guid DeliveryorderId { get; set; }
        public Guid DeliveryoutId { get; set; }

        public Nullable<DateTime> VaultDate { get; set; }
        public Nullable<DateTime> TransitDate { get; set; }
        public Nullable<DateTime> DeliveryDate { get; set; }
        //added for richemont shipment
        public string VehicleNo { get; set; }
        public string ModeofTransport { get; set; }
        public string AirLineName { get; set; }
        public string DocketNo { get; set; }
        public string BankRefNo { get; set; }
        public string AWBNumber { get; set; }
        public string VendorName { get; set; }
        public string ReturnRemarks { get; set; }
        public string ReturnShipment { get; set; }
        public string ReturnType { get; set; }
        public string BrinksHired { get; set; }

    }
    public class TblShipTrackStatus
    {
        public Guid DeliveryorderId { get; set; }
        public Guid DeliveryoutId { get; set; }
        public int status { get; set; }
        public DateTime StatusDate { get; set; }
        public string StatusDatenew { get; set; }
        public int AddedBy { get; set; }
    }
    public class EmployeeModel
    {
        public int employeeid { get; set; }
        public string employeecode { get; set; }
        public string employeename { get; set; }
    }
    public class DeliveryDetails_ViewModel
    {
        public Guid DO_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public string mawbno { get; set; }
        public string invoiceno { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public string CommodityType { get; set; }
        public string branchname { get; set; }

        public int SelectedROQty { get; set; }
        public double SelectedROWeight { get; set; }
        public int releaseqty { get; set; }
        public double releaseweight { get; set; }
        public int deliveryorderqty { get; set; }
        public double deliveryorderweight { get; set; }
        public DateTime deliverydate { get; set; }
        public string RODate { get; set; }
        public string doreferenceno { get; set; }
        public string statusname { get; set; }
    }
    /* AnithaByval - InterCityDelivery CityId */
    public class InterCity_ViewModel
    {
        [Display(Name = "City Name")]
        public string CityName { get; set; }
        [Display(Name = "City Id")]
        public Guid CityId { get; set; }

    }
    /* AnithaByval - RO packing list details in DO */
    public class ROPackinglistViewModel
    {
        public Guid packinglistid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid ro_guid { get; set; }
        [Display(Name = "MAWB #")]
        public string mawbno { get; set; }

        [Display(Name = "RoRef No")]

        public string ROReferenceno { get; set; }

        public string releaseorderdate { get; set; }

        public string invoiceno { get; set; }
        public string barno { get; set; }
        public string weight { get; set; }
        public string barStatus { get; set; }
        [Display(Name = "DO Ref No")]
        public string doreferenceno { get; set; }

        public string deliverydate { get; set; }

        
    }


}
