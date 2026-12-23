using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Drawing;

/// <summary>
/// Summary description for StopEntry
/// </summary>
public class StopEntry
{
	public StopEntry()
	{
		//
		// TODO: Add constructor logic here
		//
	}
   
        
        public string pickupamt
        {
            get;
            set;
        }

        
        public int Cdpsealid
        {
            get;
            set;

        }

        
        public int StopId { get; set; }


        
        public DateTime pickupdate
        {

            get;
            set;
        }
        
        public int dailyrunstopid
        {
            get;
            set;
        }
        
        public string depslipno
        {
            get;
            set;
        }
        
        public string scratchcardno
        {
            get;
            set;
        }
        
        public int branchid
        {
            get;
            set;
        }
        
        public string sealno
        {
            get;
            set;
        }
        
        public int dsn1000
        {
            get;
            set;
        }
        
        public int pcn1000
        {
            get;
            set;
        }
        
        public int dsn500
        {
            get;
            set;
        }
        
        public int pcn500
        {
            get;
            set;
        }
        
        public int dsn100
        {
            get;
            set;
        }
        
        public int pcn100
        {
            get;
            set;
        }
        
        public int dsn50
        {
            get;
            set;
        }
        
        public int pcn50
        {
            get;
            set;
        }
        
        public int dsn20
        {
            get;
            set;
        }
        
        public int pcn20
        {
            get;
            set;
        }
        
        public int dsn10
        {
            get;
            set;
        }
        
        public int pcn10
        {
            get;
            set;
        }
        
        public int dsn5
        {
            get;
            set;
        }
        

        public int pcn5
        {
            get;
            set;
        }
        
        public int dsn2
        {
            get;
            set;
        }
        
        public int pcn2
        {
            get;
            set;
        }
        
        public int dsn1
        {
            get;
            set;
        }
        
        public int pcn1
        {
            get;
            set;
        }
        
        public int dsc5
        {
            get;
            set;
        }
        
        public int pcc5
        {
            get;
            set;
        }
        
        public int dsc2
        {
            get;
            set;
        }
        
        public int pcc2
        {
            get;
            set;
        }
        
        public int dsc1
        {
            get;
            set;
        }
        
        public int pcc1
        {
            get;
            set;
        }
        
        public int dsc50
        {
            get;
            set;
        }
        
        public int pcc50
        {
            get;
            set;
        }
        
        public int dsc25
        {
            get;
            set;
        }
        
        public int pcc25
        {
            get;
            set;
        }
        
        public int dsc020
        {
            get;
            set;
        }
        
        public int pcc020
        {
            get;
            set;
        }
        
        public int dsc010
        {
            get;
            set;
        }
        
        public int pcc010
        {
            get;
            set;
        }
        
        public int dsc05
        {
            get;
            set;
        }
        
        public int pcc05
        {
            get;
            set;
        }
        
        public int dsc01
        {
            get;
            set;
        }
        
        public int pcc01
        {
            get;
            set;
        }

        
        public int dsc10
        {
            get;
            set;
        }
        
        public int pcc10
        {
            get;
            set;
        }
        
    // discrepancy column
        public int M1000 { get; set; }
        public int M500 { get; set; }
        public int M100 { get; set; }
        public int M50 { get; set; }
        public int M20 { get; set; }
        public int M10 { get; set; }
        public int M5 { get; set; }
        public int MTotal { get; set; }
        public int F1000 { get; set; }
        public int F500 { get; set; }
        public int F100 { get; set; }
        public int F50 { get; set; }
        public int F20 { get; set; }
        public int F10 { get; set; }

        public int F5 { get; set; }
        public int FTotal { get; set; }
        public int SH1000 { get; set; }
        public int SH500 { get; set; }
        public int SH100 { get; set; }
        public int SH50 { get; set; }

        public int SH20 { get; set; }
        public int SH10 { get; set; }
        public int SH5 { get; set; }
        public int SHTotal { get; set; }

        public int EX1000 { get; set; }
        public int EX500 { get; set; }
        public int EX100 { get; set; }
        public int EX50 { get; set; }
        public int EX20 { get; set; }
        public int EX10 { get; set; }
        public int EX5 { get; set; }
        public int EXTotal { get; set; }
        public string isDiscrepency { get; set; }
        public string isdeleted { get; set; }
        public string disremarks { get; set; }
        public int M2 { get; set; }

        public int M1 { get; set; }
        public int F2 { get; set; }
        public int F1 { get; set; }
        public int SH2 { get; set; }
        public int SH1 { get; set; }
        public int EX2 { get; set; }
        public int EX1 { get; set; }


    // end discr



        public int addedby
        {
            get;
            set;
        }
        
        public string cdpid
        {
            get;
            set;
        }
        
        public string remarks
        {
            get;
            set;
        }
        
        public string flag
        {
            get;
            set;
        }
        
        public int currencyid
        {
            get;
            set;
        }
        
        public string challannumber
        {
            get;
            set;
        }

        
        public int servicetypeid
        {
            get;
            set;
        }

        
        public string uniquecode
        {
            get;
            set;
        }
       
        
        public int burialaccountid { get; set; }
        
        public int burialbankbranchid { get; set; }
        
        public int stopclientcodeId { get; set; }
        public int? subcustcodeid { get; set; }
        public string _pickupCdpids { get; set; } // only for burial deposit

}
public class BurialToCustomer_Header_Detail
{
    public long headerid { get; set; }
    public string branchids { get; set; }
    public int billtocustomerid { get; set; }
    public double pickupamt_depslip { get; set; }
    public double pickupamount_phy { get; set; }
    public double burialamount { get; set; }
    public DateTime burialdate { get; set; }
    public double diff { get; set; }
    public int reasonid { get; set; }
    public string remarks { get; set; }
    public int addedby { get; set; }
    public string dailyrinstopids { get; set; }
    public double  TotalDepositedAmount { get; set; }
}

public class T_BurialFileUploaded
{
    public long headerid { get; set; }
    public string OriginalFileName { get; set; }
    public string BurialFileName { get; set; }
    public string  virtualpath { get; set; }
    public string PhysicalPath { get; set; }
    public string localip { get; set; }
    public string staticip { get; set; }
    public int uploadedby { get; set; }
  
}
public class NillpickupStopEntry
{
    public int? StopId
    {
        get;
        set;
    }
    public DateTime? pickupdate
    {

        get;
        set;
    }
    public long dailyrunstopid
    {
        get;
        set;
    }
    public string depslipno
    {
        get;
        set;
    }

    public string scratchcardno
    {
        get;
        set;
    }
    public int branchid
    {
        get;
        set;
    }

    public string sealno
    {
        get;
        set;
    }
    public int addedby
    {
        get;
        set;
    }
    public string remarks
    {
        get;
        set;
    }
    public int reasonid
    {
        get;
        set;
    }
    public string cdpid
    {
        get;
        set;

    }
    public string challannumber
    {
        get;
        set;
    }
    public int servicetypeid
    {
        get;
        set;
    }

   
    public string uniquecode
    {
        get;
        set;
    }
    public int stopclientcodeid 
    { 
        get;
        set;
    }
    public int subcustcodeId
    { 
        get; 
        set; 
    }

}
public class StopResult
{
    //protected StopResult()
    //{ 
    
    //}
    //private  static StopResult singleTonObject;

    //public static StopResult GetObject()
    //    {
    //        if (singleTonObject == null )
    //        {
    //            singleTonObject = new StopResult();
    //        }
    //        return singleTonObject;
    //   }


   

    private int stopid;
    private int dailyrunstopid;

    private string cdpid;

    private DateTime rundate;

    private string servicetype;

    private int routeno;

    private string stopname;

    private string operat;
    private string isamtrequired;

    private decimal pickupamount;

    private string addedit;
    private int cdpsealid;

    private String sealno;
    private int pickuptype;
    private string depslipno;
    private string customer;
    private string billingcustomer;
    private string stopdesc;
    private int servicetypeid;
    private int drservicetypeid;
    private string pickuptypenew;


    private string dailyrunid;
    private int vehicleid;
    private int km;
    private DateTime arrivaltime;
    private DateTime departuretime;
    private int libamt;
    private int kmout;
    private DateTime statrttime;

    private int statusid;
    private int isclose;
    // 23092015 added stoptypeid,BillToCustomerId
    private int stoptypeid;
    private int billtocustomerid;
    private int _burial_id;
    private int _burialaccountid;
    private int _burialbankbranchid;
    private int stopclientcodeid;

    
    public int StopClientCodeId
    {
        get { return stopclientcodeid; }
        set { stopclientcodeid = value; }
    }
    
    public int Burialbankbranchid
    {
        get { return _burialbankbranchid; }
        set { _burialbankbranchid = value; }
    }
    
    public int Burialaccountid
    {
        get { return _burialaccountid; }
        set { _burialaccountid = value; }
    }
    
    public int Burial_id
    {
        get { return _burial_id; }
        set { _burial_id = value; }
    }
    
    public int BillToCustomerId
    {
        get { return billtocustomerid; }
        set { billtocustomerid = value; }
    }
    
    public int StopTypeId
    {
        get { return stoptypeid; }
        set { stoptypeid = value; }
    }
    // end 23092015
    
    public int IsClose
    {
        get { return isclose; }
        set { isclose = value; }
    }

    
    public DateTime Statrttime
    {
        get { return statrttime; }
        set { statrttime = value; }
    }

    
    public int KmOut
    {
        get { return kmout; }
        set { kmout = value; }
    }


    
    public int StatusId
    {
        get { return statusid; }
        set { statusid = value; }
    }


    
    public int Libamt
    {
        get { return libamt; }
        set { libamt = value; }
    }

    
    public string Dailyrunid
    {
        get { return dailyrunid; }
        set { dailyrunid = value; }
    }

    
    public int KM
    {
        get { return km; }
        set { km = value; }
    }
    
    public int Vehicleid
    {
        get { return vehicleid; }
        set { vehicleid = value; }
    }
    
    public DateTime Arrivaltime
    {
        get { return arrivaltime; }
        set { arrivaltime = value; }
    }
    
    public DateTime Departuretime
    {
        get { return departuretime; }
        set { departuretime = value; }
    }


    
    public string Pickuptypenew
    {
        get { return pickuptypenew; }
        set { pickuptypenew = value; }
    }
    
    public string Customer
    {
        get { return customer; }
        set { customer = value; }
    }
    
    public string Billingcustomer
    {
        get { return billingcustomer; }
        set { billingcustomer = value; }
    }
    
    public string Stopdesc
    {
        get { return stopdesc; }
        set { stopdesc = value; }
    }

    
    public int Servicetypeid
    {
        get { return servicetypeid; }
        set { servicetypeid = value; }

    }
    
    public int DRServicetypeid
    {
        get { return drservicetypeid; }
        set { drservicetypeid = value; }

    }

    
    public string DepSlipNo
    {
        get { return depslipno; }
        set { depslipno = value; }
    }

    
    public int Pickuptype
    {
        get { return pickuptype; }
        set { pickuptype = value; }
    }

    
    public int Stopid
    {

        get { return stopid; }
        set { stopid = value; }
    }


    
    public String Sealno
    {

        get { return sealno; }
        set { sealno = value; }
    }


    public int CDPSealid
    {
        get { return cdpsealid; }
        set { cdpsealid = value; }

    }

    
    public int Dailyrunstopid
    {
        get { return dailyrunstopid; }
        set { dailyrunstopid = value; }
    }
    
    public string CDPID
    {
        get { return cdpid; }
        set { cdpid = value; }
    }
    
    public DateTime Rundate
    {
        get { return rundate; }
        set { rundate = value; }
    }
    
    public string Servicetype
    {
        get { return servicetype; }
        set { servicetype = value; }
    }
    
    public int Routeno
    {
        get { return routeno; }
        set { routeno = value; }
    }
    
    public string Stopname
    {
        get { return stopname; }
        set { stopname = value; }

    }
    
    public string Operat
    {
        get { return operat; }
        set { operat = value; }

    }
    
    public string Isamtrequired
    {
        get { return isamtrequired; }
        set { isamtrequired = value; }

    }
    
    public decimal Pickupamount
    {
        get { return pickupamount; }
        set { pickupamount = value; }

    }

    
    public string Addedit
    {

        get { return addedit; }
        set { addedit = value; }

    }

}
public class Imglst
{
    public string imgname { get; set; }
    public string imgid { get; set; }
    public string dailystopid { get; set; }
    public Bitmap imgsource { get; set; }
    public string depslipno { get; set; }
}