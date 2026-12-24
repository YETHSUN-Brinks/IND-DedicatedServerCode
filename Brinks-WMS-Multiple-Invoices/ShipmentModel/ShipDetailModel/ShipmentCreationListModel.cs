using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
    public class ShipmentCreationListModel
    {
        public string shipmentid { get; set; }
        public string modeoftransportid_Guid { get; set; }
        public string modeoftransport { get; set; }
        public string Combine_Tracking_No { get; set; }
        public string pickuptype { get; set; }
        [Display(Name = "MAWB#")]
        public string mawbno { get; set; }
        [Display(Name = "Schedule Date of Arrival")]
        public Nullable<DateTime> schedule_arrival_date { get; set; }
        [Display(Name = "Execution Date")]
        public Nullable<DateTime> executiondate { get; set; }
        public string shipmenttypeid_Guid { get; set; }
        public string shipmenttype { get; set; }
        public string shipper_customer_Guid { get; set; }
        [Display(Name = "Shipper Name")]
        public string shipper_name { get; set; }
        public string origin_site_Guid { get; set; }
        [Display(Name = "Origine Site Code")]
        public string originsite_code { get; set; }
        public string originsite_name { get; set; }
        public string consignee_customer_Guid { get; set; }
        [Display(Name = "Consignee Name")]
        public string consignee_name { get; set; }
        public string port_of_clearance_site_Guid { get; set; }
        [Display(Name = "Destination Site Code")]
        public string port_of_clearance_site_code { get; set; }
        public string port_of_clearance_name { get; set; }
        public string OfflineSite_Guid { get; set; }
        public string OfflineSite_code { get; set; }
        public string OfflineSite_name { get; set; }
        public string commoditygroup_Guid { get; set; }
        [Display(Name = "Commodity Group")]
        public string commodityGroup { get; set; }
        [Display(Name = "Number Of Pallet")]
        public string number_of_pallet { get; set; }
        [Display(Name = "Gross Wt")]
        public string grossweight { get; set; }
        [Display(Name = "Tracking Bits")]
        public string trackingno_BITS { get; set; }
        [Display(Name = "Net Wt")]
        public string netweight { get; set; }
        [Display(Name = "No. of Pices")]
        public string no_of_quantity { get; set; }
        public string invoiceno { get; set; }
        public Nullable<DateTime> invoicedate { get; set; }
        public string shipmentcontroller_Guid { get; set; }
        public string ShipmentController { get; set; }
        public string brinksliablity { get; set; }
        public string customvalue { get; set; }
        public string transport_expenses { get; set; }
        public string destination_duty_tax { get; set; }
        public string invoicevalue { get; set; }
        public string servicetype_Guid { get; set; }
        [Display(Name = "Service Type")]
        public string servicetype { get; set; }
        public string carrier_Guid { get; set; }
        public string carrier { get; set; }
        public string remarks { get; set; }
        public string billofentry { get; set; }
        public string userclearancefees { get; set; }
        public int statusid { get; set; }
        [Display(Name = "Status")]
        public string statusname { get; set; }
        public bool ispackinglistrequired { get; set; }

        [Display(Name = "Online/Offline")]
        public string IsOnline { get; set; }

        [Display(Name = "VaultIn Branch")]
        public string VaultIn_Branch { get; set; }
        public bool Is_FTWZ { get; set; }
        public string FTWZ_Name { get; set; }
        public string InBound_OutBound { get; set; }
        public string out_bound_type { get; set; }

        //added for domestic

        public string parent_shipment_Guid { get; set; }
        public string Typeofdelivery { get; set; }
        public string Delivery_Destination_VaultIn_Branch { get; set; }
        public string InTranstBranch { get; set; }
        public string DeliveryCustomer { get; set; }
        public string DeliveryAddress { get; set; }
        public string VehicleNo { get; set; }
        public string VaultModeOfTansfer { get; set; }
        public string delivery_customer_gstnno { get; set; }
        public Nullable<DateTime> pickupdate { get; set; }
        public string BrinksDocNo { get; set; }
        public string PrimaryPickupBrinksDocNo { get; set; }
    }
}
