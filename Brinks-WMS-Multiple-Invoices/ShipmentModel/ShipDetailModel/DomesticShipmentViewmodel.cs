using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
    public class DomesticShipmentViewmodel
    {
        public string shipmentid { get; set; }
        //public string hwabid { get; set; }
        public int branchid { get; set; }
        public string date_of_req { get; set; }
        public string collectionDate { get; set; }
        public string shipper_customer_Guid { get; set; }
        [Required(ErrorMessage = "*")]
        public string invoiceno { get; set; }
        public string address { get; set; }
        public string commoditygroup_Guid { get; set; }
        public string gstno { get; set; }
        [Required(ErrorMessage = "*")]
        public decimal grossweight { get; set; }
        public decimal netweight { get; set; }
        public string netweight_UOM_Guid { get; set; }
        public string quantity { get; set; }
        public string noofpackages { get; set; }
        public string shipmentvalue { get; set; }
        public string shipmentCurrency { get; set; }
        public string routeno { get; set; }
        public string Custodian { get; set; }
        public string vehicle { get; set; }
        public string sealno { get; set; }
        public string billofentry { get; set; }
        public string remarks { get; set; }
        public int statusid { get; set; }
        public string Liability { get; set; }
        public string invoicetype { get; set; }
        public string shipperaddress { get; set; }
        public string primarypickup { get; set; }
        public string primarypickupbranchid { get; set; }
        public string wetrequired { get; set; }
        public string billEntryDate { get; set; }
        public string docketno { get; set; }
        //public string invoicedate { get; set; }
        public string ispackinglistrequired { get; set; }
        //public string commoditygroupid { get; set; }

        [Required(ErrorMessage = "*")]
        public string pickup_site_Guid { get; set; }
        [Required(ErrorMessage = "*")]
        public int pickup_site_code { get; set; }
        [Required(ErrorMessage = "*")]
        public int delivery_site_id { get; set; }
        [Required(ErrorMessage = "*")]
        public int delivery_site_code { get; set; }
        [Required(ErrorMessage = "*")]
        public int origin_site_id { get; set; }
        [Required(ErrorMessage = "*")]
        public DateTime origin_date { get; set; }
        [Required(ErrorMessage = "*")]
        public int destination_site_id { get; set; }
        [Required(ErrorMessage = "*")]
        public int destination_site_code { get; set; }
        [Required(ErrorMessage = "*")]
        public DateTime destination_date { get; set; }
        public bool isThisRoundTrip { get; set; }
        public string primaryGuid { get; set; }
        public bool isthisclubmovement { get; set; }
        public string ClubGuid { get; set; }
        //private DateTime _schedule_arrival_date = DateTime.Now;
        //public DateTime schedule_arrival_date {
        //    get
        //    {
        //        return _schedule_arrival_date;
        //    }
        //    set
        //    {
        //        _schedule_arrival_date = value;
        //    }
        //}
        public string schedule_arrival_date { get; set; }
        public string mawbno { get; set; }
        [Required(ErrorMessage = "*")]
        public string hawbno { get; set; }
        [Required(ErrorMessage = "*")]
        public string carrierid { get; set; }
        public string carrier_guid { get; set; }
        [Required(ErrorMessage = "*")]
        public Guid ServiceTypeID { get; set; }
        [Required(ErrorMessage = "*")]
        public string modeoftransportid { get; set; }
        public string grossweight_UOM_Guid { get; set; }
        [Required(ErrorMessage = "*")]
        public int contentqty { get; set; }

        //private DateTime _invoice_date = DateTime.Now;
        //public DateTime invoice_date {
        //    get
        //    {
        //        return _invoice_date;
        //    }
        //    set
        //    {
        //        _invoice_date = value;
        //    }
        //}
        public string invoice_date { get; set; }
        public string invoicedate { get; set; }
        [Required(ErrorMessage = "*")]
        public string trackingno { get; set; }
        public string show { get; set; }
        [Required(ErrorMessage = "*")]
        public string offshoreinstruction { get; set; }
        public double? localcustomvalue { get; set; }
        [Required(ErrorMessage = "*")]
        public double? customvalue { get; set; }
        [Required(ErrorMessage = "*")]
        public double? brinksliablity { get; set; }
        [Required(ErrorMessage = "*")]
        public int customvalue_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        public int brinksliablity_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        //[RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public double brinksamount { get; set; }
        public int brinksamount_currencyid { get; set; }

        public int netweightTypeId { get; set; }

        [Required(ErrorMessage = "*")]
        public int commodityid { get; set; }


        //[Required(ErrorMessage = "*")]
        //public Nullable<double> destination_duty_tax { get; set; }
        public string destination_duty_tax { get; set; }
        [Required(ErrorMessage = "*")]
        public int destination_duty_tax_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        //[RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public double? transport_expenses { get; set; }
        [Required(ErrorMessage = "*")]
        public int transport_expenses_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        //[RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public double? insurance_expenses { get; set; }
        [Required(ErrorMessage = "*")]
        public int insurance_expenses_currencyid { get; set; }
        //[Required(ErrorMessage = "*")]
        //[RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]


        [Required(ErrorMessage = "*")]
        public int other_expenses_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        //[RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public string brinkscharges { get; set; }
        [Required(ErrorMessage = "*")]
        public bool conod_enotification { get; set; }
        public string userclearancefees { get; set; }

        //public bool ispackinglistrequired { get; set; }
        public int addedby { get; set; }
        public DateTime addedon { get; set; }
        public int modifiedby { get; set; }
        public DateTime modifiedon { get; set; }

        //private DateTime _executiondate = DateTime.Now;
        //public DateTime executiondate {
        //    get
        //    {
        //      return  _executiondate;
        //    }
        //    set
        //    {
        //         _executiondate = value;
        //    }
        //}
        public string executiondate { get; set; }

        public string servicetype_Guid { get; set; }
        public string pickup_customer_Guid { get; set; }
        public string delivery_customer_guid { get; set; }
        public string origin_site_Guid { get; set; }
        public string destination_site_Guid { get; set; }
        public string shipctrollerGuid { get; set; }
        [Display(Name = "Shipment Controller")]
        public string ShipmentControl { get; set; }
        public bool CONODNotifications { get; set; }
        public string modeof_transportid { get; set; }
        public string shipment_typeid { get; set; }
        // Origin Site
        public string OrigineSitename { get; set; }
        public string Distisitename { get; set; }
        public string servicetype { get; set; }
        public string delivery_site_Guid { get; set; }

        public string commoditytypeid { get; set; }
        public string shipmentcontroller_Guid { get; set; }

        public string consignee_customer_Guid { get; set; }
        public string HAWBID { get; set; }

        public HAWB_VieModel HAWB { get; set; }
        public List<CommodityType> _commodityList { get; set; }
        public List<Tblflight> _flightlist { get; set; }

        public List<Tblcarrier> Tblcarriers { get; set; }
        public List<Tblshipmentcontroller> Tblshipmentcontrollers { get; set; }
        public string Selectedshipcontrol { get; set; }
        public List<TblCommodityUOM> TblCommodityUOMs { get; set; }
        public List<Tblshipmentype> Tblshipmentypes { get; set; }
        public string Selectedshiptype { get; set; }
        public List<ModeTransfer> ModeTransfers { get; set; }
        public string SelectedModeTransfers { get; set; }
        public string flightguid { get; set; }
        public string LiabilityCurrency_Guid { get; set; }
        public string InvoiceCurrency_Guid { get; set; }
        public double? invoicevalue { get; set; }


        public double? other_expenses { get; set; }
        public string chaname { get; set; }
        public string customvalue_currency_Guid { get; set; }
        public string out_bound_type { get; set; }
        public string packing_list { get; set; }
        public string country_Guid { get; set; }
        public Guid tolocation_Guid { get; set; }
        public bool Is_FTWZ { get; set; }
        public string FTWZ_Guid { get; set; }
        public string FTWZ_Name { get; set; }

        public Guid seaportid { get; set; }
        public string FPDid { get; set; }
        public string hdn_dischargeport_code { get; set; }
        public string vesselno { get; set; }
        public string voyageno { get; set; }
        public double netweightinoz { get; set; }
        public string Netunitinozguid { get; set; }
        public double kgtoozcrate { get; set; }
        // Updated On 18/06/2024 
        public string BillToCustomer { get; set; }
        public List<DomesticMultipleInvoiceviewmodel> multiple_invoice_list { get; set; }
    }

    public class DomesticTblShipmentMaster
    {
        public int branchid { get; set; }
        public string mawbdate { get; set; }
        public string pickupdate { get; set; }
        public Guid shipper_customer_Guid { get; set; }
        public string invoiceno { get; set; }
        public string commoditygroupid { get; set; }
        public decimal grossweight { get; set; }
        public decimal netweight { get; set; }
        public string noofpackages { get; set; }
        public int contentqty { get; set; }
        public string routeno_pickup { get; set; }
        public string custodian1name_domestic { get; set; }
        public string vehicleno { get; set; }
        public string customevalue { get; set; }
        public string sealno { get; set; }
        public string liablitycoverdby { get; set; }
        public string billofentry { get; set; }
        public string invoicetype { get; set; }
        public string isprimarypickup { get; set; }
        public bool isThisRoundTrip { get; set; }
        public string Shipment_Guid { get; set; }
        public string shipperaddress { get; set; }
        public string primarypickup { get; set; }
        public string primarypickupbranchid { get; set; }
        public string gstno { get; set; }
        public string Docketno { get; set; }
        public string billEntryDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Guid shipmentid { get; set; }
        public Guid shipmenttypeid { get; set; }
        public Guid consignee_customer_Guid { get; set; }
        public Guid pickup_customer_Guid { get; set; }
        public Guid pickup_site_Guid { get; set; }
        public Guid delivery_customer_guid { get; set; }
        public Guid delivery_site_Guid { get; set; }
        public Guid origin_site_Guid { get; set; }
        public Guid destination_site_Guid { get; set; }
        public string schedule_arrival_date { get; set; }
        public string mawbno { get; set; }
        public string hawbno { get; set; }
        public Guid carrier_guid { get; set; }
        public Guid servicetype_Guid { get; set; }
        public Guid modeoftransportid { get; set; }
        public string invoicedate { get; set; }
        public string trackingno { get; set; }
        public double? customvalue { get; set; }
        public double? brinksliablity { get; set; }
        public string destination_duty_tax { get; set; }
        public int transport_expenses { get; set; }
        public string remarks { get; set; }
        public string ispackinglistrequired { get; set; }
        public string wetrequired { get; set; }
        public int addedby { get; set; }
        public int statusid { get; set; }
        public string executiondate { get; set; }
        public string commoditygroup_Guid { get; set; }
        public string shipmentcontroller_Guid { get; set; }
        public double? invoicevalue { get; set; }
        public string action { get; set; }
        public Guid LiabilityCurrency_Guid { get; set; }
        public Guid InvoiceCurrency_Guid { get; set; }
        public Guid grossweight_UOM_Guid { get; set; }
        public Guid netweight_UOM_Guid { get; set; }
        public Guid customvalue_currency_Guid { get; set; }
        public double? other_expenses { get; set; }
        public string primaryGuid { get; set; }
        // Updated On 18/06/2024
        public Guid BillToCustomer { get; set; }
        public bool isthisclubmovement { get; set; }
        public string ClubGuid { get; set; }

    }
    public class DomesticTblOutBoundShipmentMaster
    {
        public Guid shipmentid { get; set; }
        public Guid shipmenttypeid { get; set; }
        public Guid shipper_customer_Guid { get; set; }
        public Guid consignee_customer_Guid { get; set; }
        public string billofentry { get; set; }
        public Guid pickup_customer_Guid { get; set; }
        public Guid pickup_site_Guid { get; set; }
        public Guid delivery_customer_guid { get; set; }
        public Guid delivery_site_Guid { get; set; }
        public Guid origin_site_Guid { get; set; }
        public Guid destination_site_Guid { get; set; }
        public string schedule_arrival_date { get; set; }

        public string mawbno { get; set; }
        public string hawbno { get; set; }
        public Guid carrier_guid { get; set; }
        public Guid servicetype_Guid { get; set; }
        public Guid modeoftransportid { get; set; }

        public string invoiceno { get; set; }
        public string invoicedate { get; set; }
        public string trackingno { get; set; }
        public double? customvalue { get; set; }

        public double? brinksliablity { get; set; }
        public decimal netweight { get; set; }


        public decimal grossweight { get; set; }
        public int noofpackages { get; set; }
        public int contentqty { get; set; }
        public int destination_duty_tax { get; set; }
        public int transport_expenses { get; set; }
        public string remarks { get; set; }
        public bool ispackinglistrequired { get; set; }
        public int addedby { get; set; }
        //public string addedon { get; set; }
        public int statusid { get; set; }
        public string executiondate { get; set; }
        public string commoditygroup_Guid { get; set; }
        public string shipmentcontroller_Guid { get; set; }
        public double? invoicevalue { get; set; }
        public string action { get; set; }
        public Guid LiabilityCurrency_Guid { get; set; }
        public Guid InvoiceCurrency_Guid { get; set; }
        public Guid grossweight_UOM_Guid { get; set; }
        public Guid netweight_UOM_Guid { get; set; }
        public Guid customvalue_currency_Guid { get; set; }
        public double? other_expenses { get; set; }
        public string chaname { get; set; }
        public bool Is_FTWZ { get; set; }
        public Guid FTWZ_Guid { get; set; }
        public string InBound_OutBound { get; set; }
        public string out_bound_type { get; set; }
        public string packing_list { get; set; }
        public string country_Guid { get; set; }
        public int branchid { get; set; }
    }

    public class DomesticTblShipmentFlightDetail
    {
        public Guid Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public string flight_Guid { get; set; }
        public string action { get; set; }
    }
    public class DomesticTblflight
    {
        public Guid Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid flight_Guid { get; set; }
        public Guid airline_guid { get; set; }
        [Display(Name = "Flight No")]
        public string flightno { get; set; }
        public Guid fromairport_guid { get; set; }
        public Guid toairport_guid { get; set; }
        public DateTime departuretime { get; set; }
        public DateTime arrivaltime { get; set; }
        public int addedby { get; set; }
        public int addedon { get; set; }
        public bool isdeleted { get; set; }
        public string FromAirPort { get; set; }
        public string ToAirPort { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public string action { get; set; }

    }

    public class DomesticTblShipmentCommodity
    {

        public Guid shipmentcommodityid { get; set; }
        public Guid shipmentid { get; set; }
        public Guid commodityid { get; set; }

    }
    //public class CommodityGroup
    //{
    //    public string Guid { get; set; }
    //    public string Name { get; set; }
    //}
    public class Domestictest
    {
        public string guid { get; set; }
        public string description { get; set; }
    }
    //public class CommodityType : CommodityGroup
    //{
    //    public string guid_Com { get; set; }
    //    public string description { get; set; }
    //    public string shipmentid { get; set; }

    //}

    public class DomesticTblShipmentCommodityDetail
    {
        public Guid shipmentcommodityid { get; set; }
        public Guid shipmentid { get; set; }
        public Guid commodityid { get; set; }
        public string action { get; set; }
    }

    public class DomesticHAWBDetails
    {
        public Guid hawbid { get; set; }
        public string shipmentid_Guid { get; set; }
        public string consignee_customer_Guid { get; set; }
        public string consignee_customer_name { get; set; }
        [Display(Name = "HAWB No.")]
        [Required(ErrorMessage = "hawbno is required")]
        public string hawbno { get; set; }
        public string commoditygroup_Guid { get; set; }
        public string commodity_Guid { get; set; }
        [Display(Name = "Net Weight")]
        [Required(ErrorMessage = "netweight is required")]
        public decimal netweight { get; set; }
        public string netweight_UOM_Guid { get; set; }
        [Display(Name = "Gross Weight")]
        [Required(ErrorMessage = "grossweight is required")]
        public decimal grossweight { get; set; }
        public string grossweight_UOM_Guid { get; set; }
        [Display(Name = "No Of Pkgs")]
        [Required(ErrorMessage = "NoOfPkgs is required")]
        public int noofpackages { get; set; }
        [Display(Name = "Content Qty")]
        [Required(ErrorMessage = "ContentQty is required")]
        public int contentqty { get; set; }
        public string action { get; set; }
        public string CommdityName { get; set; }
        public string Status { get; set; }
        public string HAWID_Guid { get; set; }

    }

    public class DomesticInsertHAWBDetails
    {
        public Guid hawbid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid consignee_customer_Guid { get; set; }
        public string consignee_customer_name { get; set; }
        public string hawbno { get; set; }
        public Guid commoditygroup_Guid { get; set; }
        public Guid commodity_Guid { get; set; }
        public decimal netweight { get; set; }
        public decimal grossweight { get; set; }
        public int noofpackages { get; set; }
        public int contentqty { get; set; }
        public string action { get; set; }

    }

    /// <summary>
    /// </summary>
    public class DomesticTblShipmentDocument
    {
        public Guid Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public string docTypes { get; set; }
        public string document_type { get; set; }
        public string path { get; set; }
        [Display(Name = "FileName")]
        public string filename { get; set; }
        [Display(Name = "Individual Consolidate")]
        public string individual_consolidate { get; set; }
        [Display(Name = "Remarks")]
        public string remarks { get; set; }
        public DateTime DateCreated { get; set; }
        public int CreatedBy { get; set; }
        public DateTime DateModified { get; set; }
        public int ModifiedBy { get; set; }
    }
    public class DomesticTblShipStatus
    {
        // public Guid Guid { get; set; }
        public Guid ShipmentId { get; set; }

        public Nullable<DateTime> OpenDate { get; set; }
        public Nullable<DateTime> ReadyDate { get; set; }
        public Nullable<DateTime> ArrivedDate { get; set; }
        public Nullable<DateTime> CustomClearedDate { get; set; }
        public Nullable<DateTime> TransitDate { get; set; }
        public Nullable<DateTime> VaultInDate { get; set; }
        public Nullable<DateTime> SaveDraftDate { get; set; }
        public Nullable<DateTime> RequestedDate { get; set; }
        public Nullable<DateTime> ArrAtAirportDate { get; set; }
        public Nullable<DateTime> ArrAtBranchDate { get; set; }
        public Nullable<DateTime> VaultOutfromSRICityDate { get; set; }
        public Nullable<bool> VaultOut { get; set; }
        public string OBTruckNumber { get; set; }
        public string OBAWBNumber { get; set; }
        public Nullable<DateTime> QualityCheckDate { get; set; }
    }
    public class DomesticBranchAccess
    {
        public string LoginUserBranch { get; set; }
        public string LoginUserBranchAccessList { get; set; }
        public string ShipmentBranch { get; set; }
        public string OutBoundToBranchID { get; set; }
        public string OutBoundFromBranch { get; set; }
    }
    public class DomesticTblShipTrackStatus
    {
        public Guid ShipmentId { get; set; }
        public int status { get; set; }
        public DateTime StatusDate { get; set; }
        public string StatusDatenew { get; set; }
        public int AddedBy { get; set; }
    }

    public class DomesticclsInvoicePackingDetailsForImport
    {
        public string Invoice { get; set; }
        public string CommodityType { get; set; }
        public int InvoiceQuantity { get; set; }
        public decimal InvoiceWeight { get; set; }
        public int PackingGrdQuantity { get; set; }
        public decimal PackingGrdWeight { get; set; }
    }
    public class DomesticShipmentList
    {
        public Guid Shipment_Guid { get; set; }
    }

    public class DomesticPackingListBarList
    {
        public Guid packinglistid { get; set; }
    }

    public class DomesticOBSelectedMAWBList
    {
        public string MawbNo { get; set; }
    }


}
