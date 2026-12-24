using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
    public class DeliveryOutModel
    {
        public Guid deliveryorder_Guid { get; set; }
        public Guid deliveryout_Guid { get; set; }

        [Display(Name = "Mawb No")]
        public string mawbno { get; set; }

        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }
        [Display(Name = "Delivery Party")]
        public string DeliveryParty { get; set; }
        [Display(Name = "Delivery Date")]
        public DateTime deliverydate { get; set; }
        [Display(Name = "No Of Pices")]
        public int noofpices { get; set; }
        [Display(Name = "Delivery Weight")]
        public double deliveryweight { get; set; }
        [Display(Name = "Delivery Type")]
        public string deliverytype { get; set; }
        public Guid DeliveryTypeGuid { get; set; }
        [Display(Name = "Vehicle No")]
        public string vehicleno { get; set; }
        public string typeofVehical { get; set; }
        public int VehicleId { get; set; }
        [Display(Name = "Status Name")]
        public string statusname { get; set; }
        [Display(Name = "Hawb No")]
        public string hawbno { get; set; }
        [Display(Name = "Branch Name")]
        public string branchname { get; set; }
        public string ShipperName { get; set; }
        public string DORefNo { get; set; }
        public string RORefNo { get; set; }
        public string Unit { get; set; }
        public int statusId { get; set; }
        public int isApproved { get; set; }
        //public int brinkscustodianid { get; set; }

        public int brinkscustodian1id { get; set; }
        public int brinkscustodian2id { get; set; }
        public int brinksgunman1id { get; set; }
        public int brinksgunman2id { get; set; }
        public int brinksloader1id { get; set; }
        public int brinksloader2id { get; set; }
        public int brinksdriverid { get; set; }
        public string brinkscustodian1name { get; set; }
        public string brinkscustodian2name { get; set; }
        public string brinksgunman1name { get; set; }
        public string brinksgunman2name { get; set; }
        public string brinksloader1name { get; set; }
        public string brinksloader2name { get; set; }
        public string brinksdrivername { get; set; }
        public string brinkscustodian1Code { get; set; }
        public string brinkscustodian2Code { get; set; }
        public string brinksgunman1Code { get; set; }
        public string brinksgunman2Code { get; set; }
        public string brinksloader1Code { get; set; }
        public string brinksloader2Code { get; set; }
        public string brinksdriverCode { get; set; }
        //added by priyanka
        public string Invoice { get; set; }
        public string OutstationDelivery { get; set; }
        public string DeliveryOutstationCity { get; set; }
        public string Shipper { get; set; }
        public string PDAEntry { get; set; }
        public string InvoiceNo { get; set; }
        public string Commodity { get; set; }
        public string DOEmailReceivedOn { get; set; }
        public string DOCreatedOn { get; set; }
        public string DOApprovedOn { get; set; }
        public string DeliveredOn { get; set; }
        public string routeno { get; set; }
        public string Custodian1 { get; set; }
        public string TimeDelayInDelivery { get; set; }
        public string DeliveryRemarks { get; set; }

        public string routeid { get; set; }
        public string WeightType { get; set; }
        public string branchid { get; set; }

        // public int statusid { get; set; }
        public string airwayBillNo { get; set; }
        public string airno { get; set; }
        public string modeofTransport { get; set; }
        public string vendorname { get; set; }
        public string docketnumber { get; set; }
    }

    public class DeliveryReport
    {
        public Guid deliveryorder_Guid { get; set; }
        [Display(Name = "Branch Name")]
        public string branchname { get; set; }
        [Display(Name = "Mawb No")]
        public string mawbno { get; set; }
        [Display(Name = "Shipper Name")]
        public string ShipperName { get; set; }
        [Display(Name = "Consignee Name")]
        public string ConsigneeName { get; set; }
        [Display(Name = "Delivery Party Name")]
        public string DeliveryPartyName { get; set; }
        [Display(Name = "DO Date")]
        public DateTime do_date { get; set; }
        [Display(Name = "DO Number")]
        public string do_number { get; set; }
        [Display(Name = "Delivery Date")]
        public DateTime deliverydate { get; set; }
        [Display(Name = "Delivery Qty")]
        public int deliveryorderqty { get; set; }
        [Display(Name = "Delivery Weight")]
        public double deliveryorderweight { get; set; }
        [Display(Name = "Commodity")]
        public string commodity { get; set; }
        [Display(Name = "Mawb Date")]
        public DateTime mawbdate { get; set; }
        [Display(Name = "Delivery Type")]
        public string DeliveryType { get; set; }
    }
    public class ReportTYpe
    {
        public string ReportType { get; set; }
    }
}
