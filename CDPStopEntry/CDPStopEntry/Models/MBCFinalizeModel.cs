using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CDPStopEntry.Models
{
    public class mbcFinalizeModel
    {
        public int branchid { get; set; }
        public int billtocustomerid { get; set; }
        public int customerid { get; set; }
        public int employeeid { get; set; }
        public string pickupDate { get; set; }
        public string rejectedreasonid { get; set; }
        public List<mbcbranch> mbranchList { get; set; }
        public List<mbcbillingCustomer> mbillingcustomerList { get; set; }
        public List<mbcServiceCustomer> mcustomerList { get; set; }
        public List<mbcbillingEmployee> mbillingEmpList { get; set; }
        public List<mbcbRejectedReason> mbillingRejected { get; set; }
    }

    public class mbcbranch
    {
        public int branchid { get; set; }
        public string branchname { get; set; }
    }
    public class mbcbillingCustomer
    {
        public int billtocustomerid { get; set; }
        public string billtocustomer { get; set; }
    }
    public class mbcbillingEmployee
    {
        public int employeeid { get; set; }
        public string employeename { get; set; }
        public string employeerole { get; set; }
    }
    public class mbcbRejectedReason
    {
        public int rejectedreasonid { get; set; }
        public string rejectedreason { get; set; }
    }
    public class mbcServiceCustomer
    {
        public int customerid { get; set; }
        public string customername { get; set; }
    }
    public class searchMBCStopModel
    {
        public string branchid { get; set; }
        public string billtocustomerid { get; set; }
        public string servicecustomerid { get; set; }
        public string rundate { get; set; }
        public string dataEntryStatus { get; set; }
        public string dailyrunmbcheaderid { get; set; }
        public List<mbcFinalizeList> finalizeList { get; set; }
        public List<EmployeeList> EMPList { get; set; }
    }
    public class mbcFinalizeList
    {
        public string rundate { get; set; }
        public string billtocustomerid { get; set; }
        public string billtocustomer { get; set; }
        public string customerid { get; set; }
        public string customername { get; set; }
        public string branchid { get; set; }
        public string branchname { get; set; }
        public string stopname { get; set; }
        public string stopdesc { get; set; }
        public string mbcrole { get; set; }
        public string mbcroleid { get; set; }
        public string mbcemployeeid { get; set; }
        public string DataEntryStatus { get; set; }
        public string dailyrunmbcheaderid { get; set; }
        public string dailyrunmbcid { get; set; }
        public string stopid { get; set; }
        public string dataentryfrom { get; set; }
    }

    public class EmployeeList
    {
        public int employeeid { get; set; }
        public string employeename { get; set; }
        public string employeerole { get; set; }
    }


    public class classMBCFinalizeData
    {
        public string rundate { get; set; }
        public string branchid { get; set; }
        public string addedby { get; set; }
        public string dailyrunmbcheaderid { get; set; }
        public string retStatus { get; set; }
        public string retMessage { get; set; }
        public List<FinalizeMBCStops> MBCStopsList { get; set; }
    }
    public class FinalizeMBCStops
    {
        public string stopid { get; set; }
        public string employeeid { get; set; }
        public string dailyrunmbcheaderid { get; set; }
        public string dailyrunmbcid { get; set; }
        public string dataentrystatus { get; set; }

    }

    public class mbcDataentryModel
    {
        public int branchid { get; set; }
        public int billtocustomerid { get; set; }
        public int customerid { get; set; }
        public string pickupDate { get; set; }
        public List<mbcbranch> mbranchList { get; set; }
        public List<mbcbillingCustomer> mbillingcustomerList { get; set; }
        public List<mbcServiceCustomer> mcustomerList { get; set; }
    }

    public class searchMBCEntryModel
    {
        public string branchid { get; set; }
        public string billtocustomerid { get; set; }
        public string servicecustomerid { get; set; }
        public string rundate { get; set; }
        public string stopName { get; set; }
        public string mbcEmployee { get; set; }
        public string dailyrunmbcheaderid { get; set; }
        public List<dataEntryList> dEntryList { get; set; }
        public List<dataEntryList> finalEntryList { get; set; }
    }
    public class dataEntryList
    {
        public string dailyrunmbcheaderid { get; set; }
        public string dailyrunmbcid { get; set; }
        public string branchid { get; set; }
        public string branchname { get; set; }
        public string billtocustomerid { get; set; }
        public string billtocustomer { get; set; }
        public string customerid { get; set; }
        public string customername { get; set; }
        public string stopid { get; set; }
        public string stopname { get; set; }
        public string stopdesc { get; set; }
        public string arrivaldate { get; set; }
        public string arrivaltime { get; set; }
        public string arrivaldatetime { get; set; }
        public string departuredate { get; set; }
        public string departuretime { get; set; }
        public string departuredatetime { get; set; }
        public string bundelcount_physical { get; set; }
        public string bundelcount_machine { get; set; }
        public string employeeid { get; set; }
        public string employeename { get; set; }
        public string roleid { get; set; }
        public string role { get; set; }
        public string statusid { get; set; }
        public string dataentrystatus { get; set; }
        public string remarks { get; set; }
        public string DutyHourSetting { get; set; }
        public string isMBCBudelCountRequired { get; set; }
        public string reasonid { get; set; }
        public string dataentryfrom { get; set; }
    }

    public class clsSubmitMBCDataEntry
    {
        public string dailyrunmbcheaderid { get; set; }
        public string dailyrunmbcid { get; set; }
        public string arrivaldate { get; set; }
        public string arrivaltime { get; set; }
        public string departuredate { get; set; }
        public string departuretime { get; set; }
        public string bundelcount_physical { get; set; }
        public string bundelcount_machine { get; set; }
        public string remarks { get; set; }
        public string addedby { get; set; }
        public string retStatus { get; set; }
        public string retMessage { get; set; }
    }

    public class clsCancelSubmitMBCDataEntry
    {
        public string dailyrunmbcheaderid { get; set; }
        public string dailyrunmbcid { get; set; }
        public string reasonid { get; set; }
        public string remarks { get; set; }
        public string addedby { get; set; }
        public string retStatus { get; set; }
        public string retMessage { get; set; }
    }
}