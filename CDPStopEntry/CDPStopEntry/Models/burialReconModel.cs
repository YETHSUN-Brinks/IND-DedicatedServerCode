using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CDPStopEntry.Models
{
    public class burialReconModel
    {
        public int branchid { get; set; }
        public int billtocustomerid { get; set; }
        public int customerid { get; set; }
        public string pickupDate { get; set; }
        public string dailyrunid { get; set; }
        public string stopName { get; set; }
        public string depSLipNo { get; set; }
        public string scratchCardNo { get; set; }
    }
    public class vaultEntryPage
    {
        public int branchid { get; set; }
        public string depositeDate { get; set; }
        public List<branchBurial> branchList { get; set; }
        public List<bankBurial> bankList { get; set; }
    }
    public class depositEntryPage
    {
        public int branchid { get; set; }
        public int bankid { get; set; }
        public string depositeDate { get; set; }
        public List<branchBurial> branchList { get; set; }
        public List<bankBurial> bankList { get; set; }
    }
    public class branchBurial
    {
        public int branchid { get; set; }
        public string branchname { get; set; }
    }
    public class bankBurial
    {
        public int burialbankid { get; set; }
        public string bankname { get; set; }
        public string bankcode { get; set; }
    }
    public class bankAccount
    {
        public int burialaccountid { get; set; }
        public string accountnumber { get; set; }
        public string accountname { get; set; }
    }
    public class searchDepositData
    {
        public string branchid { get; set; }
        public string billtocustomerid { get; set; }
        public string customerid { get; set; }
        public string depositdate { get; set; }
        public string dailyrunid { get; set; }
        public string stopName { get; set; }
        public string depslipno { get; set; }
        public string scratchcardno { get; set; }
        public string flag { get; set; }
        public List<depositDataList> depositList { get; set; }
    }
    public class depositDataList
    {
        public string discripency { get; set; }
        public string date { get; set; }
        public string branch { get; set; }
        public string bankName { get; set; }
        public string accountNo { get; set; }
        public string depSlip { get; set; }
        public string depositAmt { get; set; }
        public string discripencyAmt { get; set; }
        public string actualDepositAmt { get; set; }
    }
}