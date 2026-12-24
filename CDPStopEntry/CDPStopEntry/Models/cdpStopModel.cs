using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CDPStopEntry.Models
{
    //public class cdpStopModel
    //{
    //}
    public class cdpStopPage
    {
        public int branchid { get; set; }
        public int billtocustomerid { get; set; }
        public int customerid { get; set; }
        public string pickupDate { get; set; }
        public string dailyrunid { get; set; }
        public string stopName { get; set; }
        public string depSLipNo { get; set; }
        public string scratchCardNo { get; set; }
        public string sealNo { get; set; }
        public string pickupAmount { get; set; }
        public List<branch> branchList { get; set; }
        public List<billingCustomer> billingcustomerList { get; set; }
        public List<serviceCustomer> customerList { get; set; }
        public List<dailyRunRoute> dailyRunList { get; set; }
    }

    public class branch
    {
        public int branchid { get; set; }
        public string branchname { get; set; }
    }
    public class billingCustomer
    {
        public int billtocustomerid { get; set; }
        public string billtocustomer { get; set; }
    }
    public class FeederBranch
    {
        public int FeederBranchId { get; set; }
        public string FeederBranchName { get; set; }
    }
    public class dailyRunRoute
    {
        public string dailyrunid { get; set; }
        public string routeno { get; set; }
    }
    public class serviceCustomer
    {
        public int customerid { get; set; }
        public string customername { get; set; }
    }
    public class searchCdpStop
    {
        public string branchid { get; set; }
        public string billtocustomerid { get; set; }
        public string customerid { get; set; }
        public string pickupdate { get; set; }
        public string dailyrunid { get; set; }
        public string stopName { get; set; }
        public string depslipno { get; set; }
        public string scratchcardno { get; set; }
        public string flag { get; set; }
        public List<cdpStopList> stopList { get; set; }
    }
    public class cdpStopList
    {
        public string stopid { get; set; }
        public string dailyrunstopid { get; set; }
        public string rundate { get; set; }
        public string servicetype { get; set; }
        public string srvicetypeid { get; set; }
        public string drservicetypeid { get; set; }
        public string nil_servicetypeid { get; set; }
        public string no_servicetypeid { get; set; }
        public string routeno { get; set; }
        public string stopname { get; set; }
        public string pickupamount { get; set; }
        public string pickuptype { get; set; }
        public string pickuptypenew { get; set; }
        public string statusid { get; set; }
        public string addedit { get; set; }
        public string depslipno { get; set; }
        public string billtocustomerid { get; set; }
        public string stopclientcodeid { get; set; }
        public string customer { get; set; }
        public string billingcustomer { get; set; }
        public string stopdesc { get; set; }
        public string UniqueCode { get; set; }
        public string dailyrunid { get; set; }
        public string vehicleid { get; set; }
        public string arrivaltime { get; set; }
        public string departuretime { get; set; }
        public string km { get; set; }
        public string libamount { get; set; }
        public string kmout { get; set; }
        public string starttime { get; set; }
        public string stoptypeid { get; set; }
        public string Reason { get; set; }
        public string activity { get; set; }
        public string activity1 { get; set; }
        public string arrival_date { get; set; }
        public string arrival_time { get; set; }
        public string departure_date { get; set; }
        public string departure_time { get; set; }
        public string vehicletypeid { get; set; }
        public string depslip_isalphanumeric { get; set; }
        public string depslip_maximum_legth { get; set; }
        public string depslip_minimum_legth { get; set; }
        public string scratchcard_isalphanumeric { get; set; }
        public string scratchcard_maximum_legth { get; set; }
        public string scratchcard_minimum_legth { get; set; }
        public string entryFrom { get; set; }
        public string stoptype { get; set; }
        public string IsDfsVisible { get; set; }
        public string IsCancelIconVisible { get; set; }

        public string isBurialCustomerVCBCompleted { get; set; }
        public string ExtratColumn1_displayText { get; set; }
        public string ExtratColumn1_minlength { get; set; }
        public string ExtratColumn1_maxlength { get; set; }
        public string ExtratColumn1_isalphanumeric { get; set; }
        public string isExtraField1mandatory { get; set; }
    }

    public class clsCDPStopEntryByStop
    {
        public List<clsStopClientCodeList> clientCodeList { get; set; }
        public List<clsCurrencyList> currencyList { get; set; }
        public clsServiceType clsService { get; set; }
        public classReason clsReason { get; set; }
    }
    public class clsStopClientCodeList
    {
        public string ClientCodeID { get; set; }
        public string ClientCode { get; set; }
        public string StopId { get; set; }
        public string StopClientCodeID { get; set; }
        public string DFSStop { get; set; }
    }
    public class classReason
    {
        public List<nillPickupReasonList> nillPickList { get; set; }
        public List<noPickupReasonList> noPickList { get; set; }
        public List<cancelPickupReasonList> cancelPickList { get; set; }
    }
    public class nillPickupReasonList
    {
        public string rejectedreasonid { get; set; }
        public string rejectedreason { get; set; }
    }
    public class noPickupReasonList
    {
        public string rejectedreasonid { get; set; }
        public string rejectedreason { get; set; }
    }
    public class cancelPickupReasonList
    {
        public string rejectedreasonid { get; set; }
        public string rejectedreason { get; set; }
    }
    public class clsCurrencyList
    {
        public string currencyid { get; set; }
        public string currencycode { get; set; }
    }
    public class clsServiceType
    {
        public List<servicePickup> PickList { get; set; }
        public List<serviceNILPickup> nilPickList { get; set; }
        public List<serviceFailurePickup> failPickList { get; set; }
    }
    public class servicePickup
    {
        public string servicetypeid { get; set; }
        public string servicetype { get; set; }
    }
    public class serviceNILPickup
    {
        public string servicetypeid { get; set; }
        public string servicetype { get; set; }
    }
    public class serviceFailurePickup
    {
        public string servicetypeid { get; set; }
        public string servicetype { get; set; }
    }

    public class classPickupData
    {
        public string dailyrunid { get; set; }
        public string dailyrunstopid { get; set; }
        public string km { get; set; }
        public string vehicletypeid { get; set; }
        public string departure_date { get; set; }
        public string departure_time { get; set; }
        public string arrival_date { get; set; }
        public string arrival_time { get; set; }
        public string stopid { get; set; }
        public string rundate { get; set; }
        public string depslipno { get; set; }
        public string scratchcardno { get; set; }
        public string branchid { get; set; }
        public string sealno { get; set; }
        public string addedby { get; set; }
        public string pickupAmount { get; set; }
        public string ByDenoAmt { get; set; }
        public string cdpid { get; set; }
        public string cdpsealid { get; set; }
        public string remarks { get; set; }
        public string flag { get; set; }
        public string currencyid { get; set; } // pass null
        public string challanano { get; set; }
        public string servicetypeid { get; set; }
        public string shiftno { get; set; }
        public string posno { get; set; }
        public string casherno { get; set; }
        public string uniquecode { get; set; }
        public string stopclientcodeid { get; set; }
        public string isFirstTime { get; set; }
        public string retVal { get; set; }
        public string retMessage { get; set; }
        public string ret_cdpid { get; set; }
        public string ret_cdpsealid { get; set; }
        public string retErrorData { get; set; }
        public List<DenominationClass> DenominationList { get; set; }
    }
    public class PickUpDataATM
    {
        public string CdpId { get; set; }
        public int StopId { get; set; }
        public int DailyRunStopId { get; set; }
        public string TparrTime { get; set; }
        public string ArrDate { get; set; }
        public string PickupDate { get; set; }
        public string PickupTime { get; set; }
        public int KM { get; set; }
        public int AddedBy { get; set; }
        public int ServiceTypeId { get; set; }
        public long LiabilityAmt { get; set; }
        public long TotalAmount { get; set; }
        public int BillToCutomerId { get; set; }
        public int CustomerId { get; set; }
        public int FeederBranchId { get; set; }
        public long SealNumber { get; set; }
        public string Remarks { get; set; }
        public long W2000 { get; set; }
        public long W1000 { get; set; }
        public long W500 { get; set; }
        public long W200 { get; set; }
        public long W100 { get; set; }
        public long W50 { get; set; }
        public long W2000_Actual { get; set; }
        public long W1000_Actual { get; set; }
        public long W500_Actual { get; set; }
        public long W200_Actual { get; set; }
        public long W100_Actual { get; set; }
        public long W50_Actual { get; set; }
        public int BranchId { get; set; }
        public string Flag { get; set; }
        public string CdpId_ret { get; set; }
        public string RetStatus { get; set; }
        public string RetMessage { get; set; }
    }

    public class PickUpDataCheque
    {
        public string Cdpid { get; set; }
        public string DailyRunId { get; set; }
        public int DailyRunStopId { get; set; }
        public int KM { get; set; }
        public int vehicletypeid { get; set; }
        public string PickupDate { get; set; }
        public string PickupTime { get; set; }
        public string ArrivlTime { get; set; }
        public string ArrivlDate { get; set; }
        public int StopId { get; set; }
        public string RunDate { get; set; }
        public int BranchId { get; set; }
        public int AddedBy { get; set; }
        public int ServiceTypeId { get; set; }
        public string PickupAmt { get; set; }
        public string RequestNo { get; set; }
        public int Quantity { get; set; }
        public string ChequeCustName { get; set; }
        public string ChequeAddress { get; set; }
        public string stopclientcodeid { get; set; }
        public string Sealno { get; set; }
        public string IsFirstTime { get; set; }
        public string RetValue { get; set; }
        public string RetMessage { get; set; }
    }

    public class DenominationClass
    {
        public string denomination { get; set; }
        public string Note_Coin { get; set; }
        public string DepSlip { get; set; }
        public string Phy { get; set; }
    }

    public class classNilPickupData
    {
        public string dailyrunid { get; set; }
        public string dailyrunstopid { get; set; }
        public string km { get; set; }
        public string vehicletypeid { get; set; }
        public string departure_date { get; set; }
        public string departure_time { get; set; }
        public string arrival_date { get; set; }
        public string arrival_time { get; set; }
        public string stopid { get; set; }
        public string rundate { get; set; }
        public string depslipno { get; set; }
        public string scratchcardno { get; set; }
        public string branchid { get; set; }
        public string sealno { get; set; }
        public string addedby { get; set; }
        public string cdpid { get; set; }
        public string remarks { get; set; }
        public string flag { get; set; }
        public string currencyid { get; set; } // pass null
        public string challanano { get; set; }
        public string servicetypeid { get; set; }
        public string uniquecode { get; set; }
        public string stopclientcodeid { get; set; }
        public string isFirstTime { get; set; }
        public string shiftno { get; set; }
        public string posno { get; set; }
        public string casherno { get; set; }
        public string Reason { get; set; }
        public string retVal { get; set; }
        public string retMessage { get; set; }
        public string ret_cdpid { get; set; }
        public string ret_cdpsealid { get; set; }
        public string retErrorData { get; set; }
    }

    public class classNoPickupData
    {
        public string dailyrunid { get; set; }
        public string dailyrunstopid { get; set; }
        public string km { get; set; }
        public string vehicletypeid { get; set; }
        public string departure_date { get; set; }
        public string departure_time { get; set; }
        public string arrival_date { get; set; }
        public string arrival_time { get; set; }
        public string stopid { get; set; }
        public string rundate { get; set; }
        public string branchid { get; set; }
        public string servicetypeid { get; set; }
        public string addedby { get; set; }
        public string cdpid { get; set; }
        public string remarks { get; set; }
        public string flag { get; set; }
        public string stopclientcodeid { get; set; }
        public string isFirstTime { get; set; }
        public string Reason { get; set; }
        public string retVal { get; set; }
        public string retMessage { get; set; }
        public string ret_cdpid { get; set; }
        public string ret_cdpsealid { get; set; }
        public string retErrorData { get; set; }
    }

    public class classCancelPickupData
    {
        public string dailyrunid { get; set; }
        public string dailyrunstopid { get; set; }
        public string stopid { get; set; }
        public string branchid { get; set; }
        public string addedby { get; set; }
        public string remarks { get; set; }
        public string flag { get; set; }
        public string Reason { get; set; }
        public string retStatus { get; set; }
        public string retMessage { get; set; }
        public string retErrorData { get; set; }
    }

    public class classDepositeSlipDetails
    {
        public string branchid { get; set; }
        public string billtocustomerid { get; set; }
        public string customerid { get; set; }
        public string pickupdate { get; set; }
        public string dailyrunid { get; set; }
        public string dailyrunstopid { get; set; }
        public string flag { get; set; }
        public string stopName { get; set; }
        public string depslipno { get; set; }
        public string scratchcardno { get; set; }
        public string UserID { get; set; }
        public string stopid { get; set; }
        public string requestno { get; set; }
        public string ChequeAmt { get; set; }
        public string Quantity { get; set; }
        public string cilentcode { get; set; }
        public List<classDepositeSlipUnderStopList> DepositeSlipList { get; set; }
        public List<classCompletedStopInRouteList> CompletedStopList { get; set; }

        public List<classDepositeSlipUnderStopListATM> DepositeSlipListATM { get; set; }
        public List<classDepositeSlipUnderStopListCheque> DepositeSlipListCheque { get; set; }

        public List<billingCustomer> billingCustomerList { get; set; }

        public List<serviceCustomer> CustomerList { get; set; }
        public List<FeederBranch> FeederBranchList { get; set; }
        public List<cdpStopList> stopList { get; set; }
        public classReason cancelPickListCheque { get; set; }
        public string cdpid { get; set; }  // 7-4-2022
    }

    public class classDepositeSlipUnderStopListATM
    {
        public string cdpid { get; set; }

        public string sealno { get; set; }
        public string sealno1 { get; set; }
        public string DetailPickupAmount { get; set; }
        public string billtocustomer { get; set; }
        public string customername { get; set; }
        public string FeederBranchName { get; set; }
        public string cilentcode { get; set; }
        public string requestno { get; set; }
        public string pickupAmt { get; set; }
        public string pickupQty { get; set; }

    }

    public class classDepositeSlipUnderStopListCheque
    {
        public string ChequeAddress { get; set; }
        public string ChequeCustName { get; set; }
        public string PickupAmount { get; set; }
        public string RequestNo { get; set; }
        public int quantitycheque { get; set; }
        public string CdpId { get; set; }
        public string sealno { get; set; }
    }


    public class classDepositeSlipUnderStopList
    {
        public string RowNumber { get; set; }
        public string cdpid { get; set; }
        public string dailyrunstopid { get; set; }
        public string stopid { get; set; }
        public string cdpsealid { get; set; }
        public string stopname { get; set; }
        public string depslipno { get; set; }
        public string scratchcardno { get; set; }
        public string sealno { get; set; }
        public string Reason { get; set; }
        public string header_sealno { get; set; }

        public string NOTE_DS_PCS_2000 { get; set; }
        public string NOTE_DS_AMT_2000 { get; set; }
        public string NOTE_PHY_PCS_2000 { get; set; }
        public string NOTE_PHY_AMT_2000 { get; set; }
        public string NOTE_DIFF_PCS_2000 { get; set; }
        //-----------
        public string NOTE_DS_PCS_500 { get; set; }
        public string NOTE_DS_AMT_500 { get; set; }
        public string NOTE_PHY_PCS_500 { get; set; }
        public string NOTE_PHY_AMT_500 { get; set; }
        public string NOTE_DIFF_PCS_500 { get; set; }
        //-----------
        public string NOTE_DS_PCS_200 { get; set; }
        public string NOTE_DS_AMT_200 { get; set; }
        public string NOTE_PHY_PCS_200 { get; set; }
        public string NOTE_PHY_AMT_200 { get; set; }
        public string NOTE_DIFF_PCS_200 { get; set; }
        //-----------
        public string NOTE_DS_PCS_100 { get; set; }
        public string NOTE_DS_AMT_100 { get; set; }
        public string NOTE_PHY_PCS_100 { get; set; }
        public string NOTE_PHY_AMT_100 { get; set; }
        public string NOTE_DIFF_PCS_100 { get; set; }
        //-----------
        public string NOTE_DS_PCS_OLD_50 { get; set; }
        public string NOTE_DS_AMT_OLD_50 { get; set; }
        public string NOTE_PHY_PCS_OLD_50 { get; set; }
        public string NOTE_PHY_AMT_OLD_50 { get; set; }
        public string NOTE_DIFF_PCS_OLD_50 { get; set; }
        //-----------
        public string NOTE_DS_PCS_NEW_50 { get; set; }
        public string NOTE_DS_AMT_NEW_50 { get; set; }
        public string NOTE_PHY_PCS_NEW_50 { get; set; }
        public string NOTE_PHY_AMT_NEW_50 { get; set; }
        public string NOTE_DIFF_PCS_NEW_50 { get; set; }
        //-----------
        public string NOTE_DS_PCS_20 { get; set; }
        public string NOTE_DS_AMT_20 { get; set; }
        public string NOTE_PHY_PCS_20 { get; set; }
        public string NOTE_PHY_AMT_20 { get; set; }
        public string NOTE_DIFF_PCS_20 { get; set; }
        //-----------
        public string NOTE_DS_PCS_10 { get; set; }
        public string NOTE_DS_AMT_10 { get; set; }
        public string NOTE_PHY_PCS_10 { get; set; }
        public string NOTE_PHY_AMT_10 { get; set; }
        public string NOTE_DIFF_PCS_10 { get; set; }
        //-----------
        public string NOTE_DS_PCS_5 { get; set; }
        public string NOTE_DS_AMT_5 { get; set; }
        public string NOTE_PHY_PCS_5 { get; set; }
        public string NOTE_PHY_AMT_5 { get; set; }
        public string NOTE_DIFF_PCS_5 { get; set; }
        //-----------
        public string NOTE_DS_PCS_2 { get; set; }
        public string NOTE_DS_AMT_2 { get; set; }
        public string NOTE_PHY_PCS_2 { get; set; }
        public string NOTE_PHY_AMT_2 { get; set; }
        public string NOTE_DIFF_PCS_2 { get; set; }
        //-----------
        public string NOTE_DS_PCS_1 { get; set; }
        public string NOTE_DS_AMT_1 { get; set; }
        public string NOTE_PHY_PCS_1 { get; set; }
        public string NOTE_PHY_AMT_1 { get; set; }
        public string NOTE_DIFF_PCS_1 { get; set; }
        //-----------
        public string COIN_DS_PCS_50 { get; set; }
        public string COIN_DS_AMT_50 { get; set; }
        public string COIN_PHY_PCS_50 { get; set; }
        public string COIN_PHY_AMT_50 { get; set; }
        public string COIN_DIFF_PCS_50 { get; set; }
        //-----------
        public string COIN_DS_PCS_20 { get; set; }
        public string COIN_DS_AMT_20 { get; set; }
        public string COIN_PHY_PCS_20 { get; set; }
        public string COIN_PHY_AMT_20 { get; set; }
        public string COIN_DIFF_PCS_20 { get; set; }
        //-----------
        public string COIN_DS_PCS_10 { get; set; }
        public string COIN_DS_AMT_10 { get; set; }
        public string COIN_PHY_PCS_10 { get; set; }
        public string COIN_PHY_AMT_10 { get; set; }
        public string COIN_DIFF_PCS_10 { get; set; }
        //-----------
        public string COIN_DS_PCS_5 { get; set; }
        public string COIN_DS_AMT_5 { get; set; }
        public string COIN_PHY_PCS_5 { get; set; }
        public string COIN_PHY_AMT_5 { get; set; }
        public string COIN_DIFF_PCS_5 { get; set; }
        //-----------
        public string COIN_DS_PCS_2 { get; set; }
        public string COIN_DS_AMT_2 { get; set; }
        public string COIN_PHY_PCS_2 { get; set; }
        public string COIN_PHY_AMT_2 { get; set; }
        public string COIN_DIFF_PCS_2 { get; set; }
        //-----------
        public string COIN_DS_PCS_1 { get; set; }
        public string COIN_DS_AMT_1 { get; set; }
        public string COIN_PHY_PCS_1 { get; set; }
        public string COIN_PHY_AMT_1 { get; set; }
        public string COIN_DIFF_PCS_1 { get; set; }
        //-----------
        public string COIN_DS_PCS_001 { get; set; }
        public string COIN_DS_AMT_001 { get; set; }
        public string COIN_PHY_PCS_001 { get; set; }
        public string COIN_PHY_AMT_001 { get; set; }
        public string COIN_DIFF_PCS_001 { get; set; }

        public string DetailPickupAmount { get; set; }
        public string reasonid { get; set; }
        public string remarks { get; set; }
        public string challannumber { get; set; }
        public string uniquecode { get; set; }
        public string requestno { get; set; }
        public string quantitycheque { get; set; }
        public string chequeaddress { get; set; }
        public string chequecustname { get; set; }
        public string StopClientCodeId { get; set; }
        public string IsSaveButtonVisible { get; set; }
        public string IsDfsVisible { get; set; }
        public string posno { get; set; }
        public string casherno { get; set; }
        public string shiftno { get; set; }
        public string activity { get; set; }
        public string NOTE_AMT_TOTAL { get; set; }
        public string COIN_AMT_TOTAL { get; set; }
        public string FINAL_AMT_TOTAL { get; set; }
        public string ByDenoAmt { get; set; }
        public string entryFrom { get; set; }
        public string isExtraField1mandatory { get; set; }
        public string ExtratColumn1_displayText { get; set; }
        public string ExtratColumn1_maxlength { get; set; }
        public string ExtratColumn1_minlength { get; set; }
        public string ExtratColumn1_isalphanumeric { get; set; }
    }

    public class classCompletedStopInRouteList
    {
        public string dailyrunatmid { get; set; }
        public string billtocustomer { get; set; }
        public string km { get; set; }
        public string arrivaltime { get; set; }
        public string departuretime { get; set; }
        public string closeseal { get; set; }
        public string auditcount { get; set; }
        public string atmid { get; set; }
        public string atmnumber { get; set; }
        public string statusid { get; set; }
        public string rundate { get; set; }
        public string dailyrunid { get; set; }
        public string upperlockid { get; set; }
        public string lowerlockid { get; set; }
        public string statusname { get; set; }
        public string atmofficer1name { get; set; }
        public string rsp1 { get; set; }
        public string rsp2 { get; set; }
        public string comodity { get; set; }
        public string parcelvalue { get; set; }
        public string comodityid { get; set; }
        public string servicetype { get; set; }
        public string servicetypeid { get; set; }
        public string quantity { get; set; }
        public string servicegroupid { get; set; }
        public string iscounted { get; set; }
        public string oprresult { get; set; }
        public string stoptypeid { get; set; }
        public string swapamount { get; set; }
        public string repleamount { get; set; }
        public string atmamount { get; set; }
        public string operators { get; set; }
        public string atmofficer1id { get; set; }
        public string vehicleid { get; set; }
        public string isamtrequired { get; set; }
        public string isotccloserequired { get; set; }
        public string atmofficer2id { get; set; }
        public string atmsite { get; set; }
        public string atmstatusid { get; set; }
        public string shipmenttypeid { get; set; }
        public string runtypeid { get; set; }
        public string flmcallid { get; set; }
        public string DBCheque { get; set; }
        public string StopAtm { get; set; }
        public string vehicletypeid { get; set; }
    }

    public class headerInformation
    {
        public string dailyrunid { get; set; }
        public string routeno { get; set; }
        public string rundate { get; set; }
        public string vehicleno { get; set; }
        public string crew1 { get; set; }
        public string cellnumber1 { get; set; }
        public string driver { get; set; }
        public string crew2 { get; set; }
        public string cellnumber2 { get; set; }
        public string kmout { get; set; }
        public string Gunman1 { get; set; }
        public string Loader1 { get; set; }
        public string starttime { get; set; }
        public string Gunman2 { get; set; }
        public string Loader2 { get; set; }
    }

    public class DepositeBindingDataATM
    {
        public string Cdpid { get; set; }
        public int BillToCustomerid { get; set; }
        public int CustomerId { get; set; }
        public int FeederBranchid { get; set; }
        public string Sealno { get; set; }
        public string Remarks { get; set; }
        public string W2000 { get; set; }
        public string W2000_Amt { get; set; }
        public string W500 { get; set; }
        public string W500_Amt { get; set; }
        public string W200 { get; set; }
        public string W200_Amt { get; set; }
        public string W100 { get; set; }
        public string W100_Amt { get; set; }
        public string W50 { get; set; }
        public string W50_Amt { get; set; }
        public string W2000_Actual { get; set; }
        public string W500_Actual { get; set; }
        public string W200_Actual { get; set; }
        public string W100_Actual { get; set; }
        public string W50_Actual { get; set; }
        public string W2000_Diff { get; set; }
        public string W500_Diff { get; set; }
        public string W200_Diff { get; set; }
        public string W100_Diff { get; set; }
        public string W50_Diff { get; set; }
    }

    public class depSlipDetails
    {
        public string photoid { get; set; }
        public string dailyrunstopid { get; set; }
        public string capturedon { get; set; }
        public string depslipno { get; set; }
        public string sealno { get; set; }
        public string phototype { get; set; }
        public string photoURL { get; set; }
    }
    public class ImageModel
    {
        public string dailyrunStopId { get; set; }
        public string cdpid { get; set; }
        public string type { get; set; }
        public string sign { get; set; }
        public byte[] Data { get; set; }
        public string path { get; set; }
    }

    //-----25-3-2022
    public class cdpListPage
    {
        public int branchid { get; set; }
        public int billtocustomerid { get; set; }
        public int customerid { get; set; }
        public string stopid { get; set; }
        public string custstopid { get; set; }
        public string stopName { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string slipNo { get; set; }
        public string dealerCode { get; set; }
        public string sealNo { get; set; }
        public string status { get; set; }
        public string discrepancy { get; set; }
        public string stopType { get; set; }
        public List<branch> branchList { get; set; }
        public List<billingCustomer> billingcustomerList { get; set; }
        public List<serviceCustomer> customerList { get; set; }
        public List<cdpList> cdpList { get; set; }
    }
    public class searchCdplist
    {
        public string branchid { get; set; }
        public string billtocustomerid { get; set; }
        public string customerid { get; set; }
        public string stopid { get; set; }
        public string custstopid { get; set; }
        public string stopName { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string depslipno { get; set; }
        public string dealercode { get; set; }
        public string sealno { get; set; }
        public string status { get; set; }
        public string discrepancyEntry { get; set; }
        public string stoptype { get; set; }
        //public List<cdpList> cdpList { get; set; }
    }
    public class cdpList
    {
        public string cdpid { get; set; }
        public string branch { get; set; }
        public string stopid { get; set; }
        public string custstopid { get; set; }
        public string depslipno { get; set; }
        public string stopname { get; set; }
        public string addedon { get; set; }
        public string slipAmt { get; set; }
        public string PhyAmt { get; set; }
        public string disc { get; set; }
        public string stoptype { get; set; }
        public string entryfrom { get; set; }
        public string pickupDate { get; set; }
        public string branchid { get; set; }

    }
    public class searchCdpStop_new
    {
        public string branchid { get; set; }
        public string billtocustomerid { get; set; }
        public string customerid { get; set; }
        public string pickupdate { get; set; }
        public string dailyrunid { get; set; }
        public string stopName { get; set; }
        public string depslipno { get; set; }
        public string scratchcardno { get; set; }
        public string flag { get; set; }
        public string cdpid { get; set; }
        //Added new criteria for search - SanthoshV 07/06/2023
        public string pickupamount { get; set; }
        public List<cdpStopList> stopList { get; set; }
    }
    //-----25-3-2022
    public class adhocPage
    {
        public int branchid { get; set; }
        public int billtocustomerid { get; set; }
        public int customerid { get; set; }
        public string stopid { get; set; }
        public string custstopid { get; set; }
        public string stopName { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }

        public List<branch> branchList { get; set; }
        public List<billingCustomer> billingcustomerList { get; set; }
        public List<serviceCustomer> customerList { get; set; }
        public List<cdpList> cdpList { get; set; }
    }
    public class AdhocDataModel
    {
        public string dailyrunstopid { get; set; }
        public string cdpid { get; set; }
        public string branchid { get; set; }
        public string stopId { get; set; }
        public string branchName { get; set; }
        public string dateOfTransit { get; set; }
        public string bankName { get; set; }
        public string fromLocation { get; set; }
        public string toLocation { get; set; }
        public string amount { get; set; }
        public string type { get; set; }
        public string Status { get; set; }
        public string stop { get; set; }
        public string AdhocId { get; set; }
        public string displaytype { get; set; }
        public string ADD_EDIT { get; set; }
        public string isEditIconVisible { get; set; }
        public string isBMApprovedIconVisible { get; set; }
        public string isHOApprovedIconVisible { get; set; }
        public string TotalCharges { get; set; }
        public string adhoc_requestno { get; set; }
        public string adhoc_dailyrunid { get; set; }
        public string RouteNo { get; set; }
       

    }
    public class DenominationData
    {
        public int Note2000 { get; set; }
        public int Note500 { get; set; }
        public int Note200 { get; set; }
        public int Note100 { get; set; }
        public int Note50 { get; set; }
        public int Note20 { get; set; }
        public int Note10 { get; set; }
        public int Note5 { get; set; }
        public int Coin2 { get; set; }
        public int Coin10 { get; set; }
        public int Coin5 { get; set; }
        public int Coin2Again { get; set; }
        public int Coin1 { get; set; }
        public decimal PickupAmount { get; set; }
    }
    public class AdhocChargesModel
    {
        public long DailyRunStopId { get; set; }
        public string CdpId { get; set; }
        public string StopId { get; set; }
        public int TransitCharge { get; set; }
        public int IssuableBurial500P { get; set; }
        public int IssuableBurial200P { get; set; }
        public int IssuableBurial100P { get; set; }
        public decimal BurialRate500 { get; set; }
        public decimal BurialRate200 { get; set; }
        public decimal BurialRate100 { get; set; }
        public decimal BurialTotal500 { get; set; }
        public decimal BurialTotal200 { get; set; }
        public decimal BurialTotal100 { get; set; }
        public decimal BurialRatePer100 { get; set; }
        public decimal ConversionNIper500P { get; set; }
        public decimal ConversionNIper200P { get; set; }
        public decimal ConversionNIper100P { get; set; }
        public decimal ConversionNIper50P { get; set; }
        public decimal ConversionNIper20P { get; set; }
        public decimal ConversionNIper10P { get; set; }
        public decimal ConversionNIper5P { get; set; }
        public decimal ConversionNIper2P { get; set; }
        public decimal PercentageRateNI { get; set; }
        public decimal ConversionNITotal500P { get; set; }
        public decimal ConversionNITotal200P { get; set; }
        public decimal ConversionNITotal100P { get; set; }
        public decimal ConversionNITotal50P { get; set; }
        public decimal ConversionNITotal20P { get; set; }
        public decimal ConversionNITotal10P { get; set; }
        public decimal ConversionNITotal5P { get; set; }
        public decimal ConversionNITotal2P { get; set; }
        public decimal ConversionIssuablePer100P { get; set; }
        public decimal ConversionIssuablePer50P { get; set; }
        public decimal ConversionIssuablePer20P { get; set; }
        public decimal ConversionIssuablePer10P { get; set; }
        public decimal ConversionIssuablePer5P { get; set; }
        public decimal ConversionIssuablePer2P { get; set; }
        public decimal ConversionIssuablePer20C { get; set; }
        public decimal ConversionIssuablePer10C { get; set; }
        public decimal ConversionIssuablePer5C { get; set; }
        public decimal ConversionIssuablePer2C { get; set; }
        public decimal ConversionIssuablePer1C { get; set; }
        public decimal ConversionIssuableTotal100P { get; set; }
        public decimal ConversionIssuableTotal50P { get; set; }
        public decimal ConversionIssuableTotal20P { get; set; }
        public decimal ConversionIssuableTotal10P { get; set; }
        public decimal ConversionIssuableTotal5P { get; set; }
        public decimal ConversionIssuableTotal2P { get; set; }
        public decimal ConversionIssuableTotal20C { get; set; }
        public decimal ConversionIssuableTotal10C { get; set; }
        public decimal ConversionIssuableTotal5C { get; set; }
        public decimal ConversionIssuableTotal2C { get; set; }
        public decimal ConversionIssuableTotal1C { get; set; }
        public decimal Denomination2000 { get; set; }
        public decimal Denomination500 { get; set; }
        public decimal Denomination200 { get; set; }
        public decimal Denomination100 { get; set; }
        public decimal Denomination50 { get; set; }
        public decimal Denomination20 { get; set; }
        public decimal Denomination10 { get; set; }
        public decimal Denomination5 { get; set; }
        public decimal Denomination2 { get; set; }
        public decimal Denomination1 { get; set; }
        public decimal PickupAmount { get; set; }
        public decimal ConversionNIAMT500 { get; set; }
        public decimal ConversionNIAMT200 { get; set; }
        public decimal ConversionNIAMT100 { get; set; }
        public decimal ConversionNIAMT50 { get; set; }
        public decimal ConversionNIAMT20 { get; set; }
        public decimal ConversionNIAMT10 { get; set; }
        public decimal ConversionNIAMT5 { get; set; }
        public decimal ConversionNIAMT2 { get; set; }
        public decimal ConversionIssuableAMT100 { get; set; }
        public decimal ConversionIssuableAMT50 { get; set; }
        public decimal ConversionIssuableAMT20 { get; set; }
        public decimal ConversionIssuableAMT10 { get; set; }
        public decimal ConversionIssuableAMT5 { get; set; }
        public decimal ConversionIssuableAMT2 { get; set; }
        public decimal ConversionNI100 { get; set; }
        public decimal CommonBurialRate { get; set; }
        public decimal ConversionNIRate { get; set; }
        public decimal ConversionIssuableRate { get; set; }
        public string CustomerSolId { get; set; }
        public decimal BurialTotal { get; set; }
        public decimal ConversionNITotal { get; set; }
        public decimal ConversionIssuableTotal { get; set; }
        public decimal TotalCharge { get; set; }
        public decimal ConversionChargeIss100 { get; set; }
        public decimal ConversionChargeIss50 { get; set; }
        public decimal ConversionChargeIss20 { get; set; }
        public decimal ConversionChargeIss10 { get; set; }
        public decimal ConversionChargeIss5 { get; set; }
        public decimal ConversionChargeIss2 { get; set; }
        public decimal ConversionChargeIss20Coin { get; set; }
        public decimal ConversionChargeIss10Coin { get; set; }
        public decimal ConversionChargeIss5Coin { get; set; }
        public decimal ConversionChargeIss2Coin { get; set; }
        public decimal ConversionChargeIss1Coin { get; set; }
        public string mode { get; set; }

        public int AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string RetValue { get; set; }
        public string RetMessage { get; set; }
        public int AdhocId { get; set; }
        public string ApprovedBy { get; set; }
        public string Branch { get; set; }
        public string Bank { get; set; }
        public string TransitDate { get; set; }
        public string StopName { get; set; }
        public string DailyRunId { get; set; }
        public string Amount { get; set; }
        public string fromlocation { get; set; }
        public string tolocation { get; set; }
    }
    public class RejectionModel
    {
        public long DailyRunStopId { get; set; }
        public Guid CdpId { get; set; }
        public string StopId { get; set; }
        public int AdhocId { get; set; }
        public int AddedBy { get; set; }
        public int ReasonId { get; set; }
        public string Comment { get; set; }
        public string RetValue { get; set; }
        public string RetMessage { get; set; }
        public string Amount { get; set; }
        public string Branch { get; set; }
        public string Bank { get; set; }
        public string StopName { get; set; }
        public string TransitDate { get; set; }
    }
    public class AuditTrailModel
    {
        public int AdhocId { get; set; }
        public string Status { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedOn { get; set; }
    }
    public class stopdetails
    {
        public string billtocustomer { get; set; }
        public string fromlacation { get; set; }
        public string tolocation { get; set; }
        public string pickupamount { get; set; }
        public string adhoc_requestno { get; set; }
    }
    public class UploadedEmailFile
    {
        public long DailyRunStopId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadedDate { get; set; }
    }

    public class AdhocBillingRemidance
    {
        public long DailyRunStopId { get; set; }
        public string CdpId { get; set; }
        public string StopId { get; set; }

        public string CityType { get; set; }
        public string ChargeType { get; set; }
        public decimal FixedCharge { get; set; }
        public decimal UptoKM { get; set; }
        public DateTime? UptoHours { get; set; }
        public decimal TollCharge { get; set; }

        public decimal KMStart { get; set; }
        public decimal KMEnd { get; set; }
        public decimal TotalKM { get; set; }
        public decimal ExtraKM { get; set; }
        public decimal RatePerKM { get; set; }
        public decimal KMCharge { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string TravelTime { get; set; }
        public decimal OTHours { get; set; }
        public DateTime? PerHoursOTCharge { get; set; }
        public decimal TotalOTCharge { get; set; }

        public decimal NightCharge { get; set; }
        public decimal TotalFixedCharge { get; set; }
        public decimal TotalTollCharge { get; set; }
        public decimal TotalKMCharge { get; set; }
        public decimal RemTotalOTCharge { get; set; }
        public decimal TotalRemCharge { get; set; }
        public string RemType { get; set; }
        public string Mode { get; set; }
        public decimal perkmrate { get; set; }
        public decimal extrakmrate { get; set; }
        public decimal extrakmcharge { get; set; }
        public decimal othourscharge { get; set; }
        public String StartDate { get; set; }
        public String EndDate { get; set; }
        public string Reqbranchstate { get; set; }
        public string Reqbybankbranch { get; set; }
        public string EmailId { get; set; }
        public string Mobileno { get; set; }
        public string Billingaddress { get; set; }
        public string BillingBranchName { get; set; }
        public string Billingbranchsolid { get; set; }
        public decimal Permitpaid { get; set; }
        public int AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string RetValue { get; set; }
        public string RetMessage { get; set; }
        public string AdhocId { get; set; }
        public string ApprovedBy { get; set; }
        public string DailyRunId { get; set; }
        public string Amount { get; set; }
        public string Branch { get; set; }
        public string Bank { get; set; }
        public string TransitDate { get; set; }
        public string StopName { get; set; }
        public string adhoc_requestno { get; set; }
        public string Reason { get; set; }
        public string ChargeNoCharge { get; set; }
        public string Remarks { get; set; }

    }
    public class NoChargePickup
    {
        public string dailyrunstopid { get; set; }
        public string cdpid { get; set; }
        public string stopid { get; set; }
        public string AdhocId { get; set; }
        public string ApprovedBy { get; set; }
        public string Reason { get; set; }
        public string Remarks { get; set; }
        public string RetValue { get; set; }
        public string RetMessage { get; set; }
        public int AddedBy { get; set; }
        public DateTime AddedOn { get; set; }
        public string Mode { get; set; }
        public string DailyRunId { get; set; }
        public string ChargeNoCharge { get; set; }
    }
        public class UploadedFile
    {
        public int FileId { get; set; }
        public string Filename { get; set; }
        public string OriginalFileName { get; set; }
        public string FilePath { get; set; }
        public long Dailyrunstopid { get; set; }
    }
    public class PermissionsModel
    {
        public bool IsViewAllowed { get; set; }
        public bool IsAddAllowed { get; set; }
        public bool IsEditAllowed { get; set; }
        public bool IsDeleteAllowed { get; set; }
        public bool IsBOApproved { get; set; }
        public bool IsHOApproved { get; set; }
    }
    public class adhocReport
    {
        public int branchid { get; set; }
        public int billtocustomerid { get; set; }
        public string stopName { get; set; }
        public List<branch> branchList { get; set; }
        public List<billingCustomer> billingcustomerList { get; set; }
    }
    public class TransferReport1
    {
        public int branchid { get; set; }
        public List<branch> branchList { get; set; }
    }
}