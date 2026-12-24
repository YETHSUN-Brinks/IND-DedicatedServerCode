using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CDPStopEntry.Models
{
    public class FeasibilityExcel
    {
        public long FeasibilityID { get; set; }
        public DateTime? PickUpDate { get; set; }
        public decimal AvgPickupDeliveryCashLimit { get; set; }
        public string CountNVerificationRequired { get; set; }
        public string HolidayPickupRequired { get; set; }
        public string RequestUUId { get; set; }
        public DateTime? ResponseDateAndTime { get; set; }
        public string Feasible { get; set; }
        public string AgencyCashPickupCharges { get; set; }
        public string AgencyCountingNVerificationLimit { get; set; }
        public string AgencyCountingNVerificationRate { get; set; }
        public string AgencyCashExceededLimit { get; set; }
        public string AgencyCashExceededRate { get; set; }
        public string HolidayPickupCharges { get; set; }
        public string VaultingCharges { get; set; }
        public int StationeryindentNo { get; set; }
        public string PickupPointCode { get; set; }
        public string PickupLocationCode { get; set; }
        public string DepositSlipNo { get; set; }
        public string HclSlipNo { get; set; }
        public decimal PickupAmtDepositSlipWise { get; set; }
        public decimal PickupAmtBillingWise { get; set; }
        public decimal BeatCharge { get; set; }
        public decimal OnCallCharge { get; set; }
        public decimal TotalPickupCharge { get; set; }
        public decimal ExtraLimitCharge { get; set; }
        public decimal CountingCharge { get; set; }
        public decimal HolidayCharge { get; set; }
        public decimal BurialCharge { get; set; }
        public decimal InsuranceCharge { get; set; }
        public decimal TotalCharge { get; set; }
        public decimal GstCharge { get; set; }
        public decimal GrandTotalIncludingGST { get; set; }
        public int NoOfTrips { get; set; }
        public string VaultingServiceRequired { get; set; }
        public string InsuranceRequired { get; set; }
        public string PickupTimingSlot { get; set; }
        public string Mha { get; set; }
        public string ShopId { get; set; }
        public string UniqueLeadId { get; set; }
       public DateTime ResponseUpdatedOn { get; set; }
        public string ResponseSentBy { get; set; }
        public string BusinessUnit { get; set; }
        public string RequestType { get; set; }
        public string ClOrBCL { get; set; }
        public string AgencyName { get; set; }
        public string AgencyCode { get; set; }
        public string ApiCode { get; set; }
        public string loiconfirm { get; set; }


    }
}