using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{

    public class Shipment
    {
        public string ShipmentID { get; set; }
        public string HAWBID { get; set; }
        public string PickupID { get; set; }
        public string ConsingeeID { get; set; }
        public string DeliveryID { get; set; }

        public string ShipmentNameAddress { get; set; }
        public string PickupNameAddress { get; set; }
        public string ConsingeeNameAddress { get; set; }
        public string DeliveryNameAddress { get; set; }

        public string HAWBNo { get; set; }
        public string MAWBNo { get; set; }
        public string TrackingNo { get; set; }
        public int ServiceTypeID { get; set; }
        public int TransportID { get; set; }

        public string ShipperRefernceNo { get; set; }
        public int OrginSiteNo { get; set; }
        public int DestSiteNo { get; set; }

        public DateTime OrginSiteDate { get; set; }
        public DateTime DestSiteDate { get; set; }

        public int OffshoreSiteNo { get; set; }
        public bool Offshore { get; set; }
        public string OffshoreInstructions { get; set; }

        public bool CONODNotifications { get; set; }

        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }

        public int NoOfPkg { get; set; }
        public string CommodityDesc { get; set; }

        public int ContentQuantity { get; set; }
        public decimal CommodityWT { get; set; }
        public decimal NetWtKG { get; set; }
        public decimal GrossWtKG { get; set; }
        public decimal LVPCarrierWtKG { get; set; }
        public decimal VolumentricGrossWtKG { get; set; }
        public decimal ChargeableGrossWtKG { get; set; }

        public decimal NetWtLB { get; set; }
        public decimal GrossWtLB { get; set; }
        public decimal LVPCarrierWtLB { get; set; }
        public decimal VolumentricGrossWtLB { get; set; }
        public decimal ChargeableGrossWtLB { get; set; }


        public decimal LocalCust { get; set; }
        public decimal CustomValue { get; set; }
        public decimal BrinksLiability { get; set; }
        public decimal BrinksAmount { get; set; }
        public decimal DestnDutyTax { get; set; }
        public decimal TransportExpense { get; set; }
        public decimal OtherExpense { get; set; }
        public decimal InsuranceExpense { get; set; }

        public bool BrinskChargesPrPaid { get; set; }
        public bool BrinskChargesCollect { get; set; }
        public bool UserClearancePrPaid { get; set; }
        public bool UserClearanceCollect { get; set; }

        public string ShipmentNotes { get; set; }

        public bool WindowDropOff { get; set; }
        public bool WndowDelivery { get; set; }
        public bool DeliveryAddrs { get; set; }
        public bool LVP { get; set; }
        public bool Hold { get; set; }
        public bool Tracer { get; set; }
        public int showID { get; set; }
        public int DestinationCustomID { get; set; }
        public int commodityID { get; set; }
        public int CommodityUOMID { get; set; }
        public int TypeID { get; set; }

        public DateTime ScheduledDate { get; set; }
        public DateTime ExecutionDate { get; set; }

        public string remarks { get; set; }

        public int carrierID { get; set; }


        /// <summary>
        /// Created By ashish
        /// 22-Jan-2018
        /// </summary>
        public string CommodityName { get; set; }
        public string CommodityType { get; set; }

        public string ConsigneName { get; set; }
        public string HWAB { get; set; }
        public string NoOFPackages { get; set; }
        public string ContentQty { get; set; }
        public string NetWt { get; set; }
        public string NetWtType { get; set; }
        public string GrossWt { get; set; }


        public string  Shipper { get; set; }
        public string  ROOrderNo { get; set; }
        public string  ReleaseDate { get; set; }
        public string  Qty { get; set; }
        public string  Weight { get; set; }
        public string  Status { get; set; }

        public string  DORefNo { get; set; }
        public string    DeliveryTO { get; set; }
        public  string   DeliveryType { get; set; }
        public string  VehicleNo { get; set; }

        //added by rupali26-02-2018
        public HAWB_VieModel HAWB { get; set; }
    }

    public class Carrier
    {
        public int carrierID { get; set; }
        public string carrierName { get; set; }
    }
      public class ServiceType
    {
        public int ServiceTypeID { get; set; }
        public string ServiceTypeName { get; set; }
    }

    public class TransportBy
    {
        public int TransportID { get; set; }
        public string TransportByName { get; set; }
    }

    public class Show
    {
        public int ShowID { get; set; }
        public string ShowName { get; set; }
    }

    public class DestinationCustom
    {
        public int DestinationCustomID { get; set; }
        public string DestinationCustomName { get; set; }
    }

    public class Commodity
    {
        public Guid CommodityID { get; set; }
        public string CommodityName { get; set; }
    }

    public class CommodityUOM
    {
        public int CommodityUOMID { get; set; }
        public string CommodityUOMName { get; set; }
    }

    public class ConvertRuppee
    {
        public int TypeID { get; set; }
        public string TypeName { get; set; }
    }

    public class Term
    {
        public int TermID { get; set; }
        public string TermName { get; set; }
    }

    public class UPS
    {
        public int UPSID { get; set; }
        public string UPSName { get; set; }
    }
    public class commodityType
    {
        public int commodityTypeID { get; set; }
        public string commodityTypeName { get; set; }
    }
    public class HAWBDetails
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
    public class WeightType
    {
        public int WeightTypeID { get; set; }
        public string Weight { get; set; }
    }
    public class ShipmentCreation
    {
        //  //public ShipmentDetails_ViewModel ShipmentDetails_ViewModel { get; set; }
        //   public ShipmentDetails_ViewModel ShipmentDetails_ViewModel { get; set; }
        // public IEnumerable<HAWB_VieModel> HAWB_VieModel { get; set; }
        public HAWB_VieModel HAWB { get; set; }
        public PackingList_VieModel packinglist { get; set; }
        //   public IEnumerable<PackingList_VieModel> PackingList_VieModel { get; set; }
        public Document_VieModel Document_VieModel { get; set; }
        //   public IEnumerable<Document_VieModel> Document_VieModel { get; set; }
    }
    public class ShipmentDetails_ViewModel
    {
        public int shipmentid { get; set; }
        [Required(ErrorMessage = "*")]
        public int shipmenttypeid { get; set; }
        [Required(ErrorMessage = "*")]
        public int shipper_customer_id { get; set; }
        [Required(ErrorMessage = "*")]
        public int consignee_customer_id { get; set; }
        [Required(ErrorMessage = "*")]
        [RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public string billofentry { get; set; }
        [Required(ErrorMessage = "*")]
        public int pickup_site_id { get; set; }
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
        public DateTime schedule_arrival_date { get; set; }
        public string mawbno { get; set; }
        [Required(ErrorMessage = "*")]
        public string hawbno { get; set; }
        [Required(ErrorMessage = "*")]
        public int carrierid { get; set; }
        [Required(ErrorMessage = "*")]
        public int servicetypeid { get; set; }
        [Required(ErrorMessage = "*")]
        public int modeoftransportid { get; set; }
        [Required(ErrorMessage = "*")]
        public string invoiceno { get; set; }
        public DateTime invoicedate { get; set; }
        [Required(ErrorMessage = "*")]
        public string trackingno { get; set; }
        public string show { get; set; }
        [Required(ErrorMessage = "*")]
        public string offshoreinstruction { get; set; }
        public double localcustomvalue { get; set; }
        [Required(ErrorMessage = "*")]
        public double customvalue { get; set; }
        [Required(ErrorMessage = "*")]
        public double brinksliablity { get; set; }
        [Required(ErrorMessage = "*")]
        public int customvalue_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        public int brinksliablity_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        [RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public double brinksamount { get; set; }
        public int brinksamount_currencyid { get; set; }
        public int netweight { get; set; }
        public int netweightTypeId { get; set; }
        [Required(ErrorMessage = "*")]
        public int grossweight { get; set; }
        [Required(ErrorMessage = "*")]
        public Guid commodityid { get; set; }
        [Required(ErrorMessage = "*")]
        public int noofpackages { get; set; }
        [Required(ErrorMessage = "*")]
        public int contentqty { get; set; }
        [Required(ErrorMessage = "*")]
        public double destination_duty_tax { get; set; }
        [Required(ErrorMessage = "*")]
        public int destination_duty_tax_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        [RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public double transport_expenses { get; set; }
        [Required(ErrorMessage = "*")]
        public int transport_expenses_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        [RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public double insurance_expenses { get; set; }
        [Required(ErrorMessage = "*")]
        public int insurance_expenses_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        [RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public double other_expenses { get; set; }
        [Required(ErrorMessage = "*")]
        public int other_expenses_currencyid { get; set; }
        [Required(ErrorMessage = "*")]
        [RegularExpression(@"^[0-9]$", ErrorMessage = "The value must be a number")]
        public string brinkscharges { get; set; }
        [Required(ErrorMessage = "*")]
        public bool conod_enotification { get; set; }
        public string userclearancefees { get; set; }
        public string remarks { get; set; }
        public bool ispackinglistrequired { get; set; }
        public int addedby { get; set; }
        public DateTime addedon { get; set; }
        public int modifiedby { get; set; }
        public DateTime modifiedon { get; set; }
        public int statusid { get; set; }

        // Origin Site
        public string OrigineSitename { get; set; }
        public string Distisitename { get; set; }
    }

    //Creted by rupali
    public class HAWB_VieModel
    {
        public int shipmentid { get; set; }
        public string ShipmentType { get; set; }
        public string shipperName { get; set; }
        public string ConsigneeName { get; set; }
        public string MAWBNo { get; set; }
        public List<HAWBDetails> details { get; set; }
    }
    //ended by rupali
    public class PackingList_VieModel
    {

    }

    public class Document_VieModel
    {

    }
}
