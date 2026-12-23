using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
/// <summary>
/// Summary description for CDPService
/// </summary>
public class CDPService
{
    public CDPService()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["connectionString"]);
   
    SqlCommand cmd;
    public DataSet GetRouteSheetAllInfo(string dailyrunid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@dailyrunid", dailyrunid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_RouteSheetData_CSharp", sqlparams);
       
    }

    public DataSet GetAddress()
    {
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetAddress_Csharp");
    }
    public DataSet GetProvisionalPendingBurialtoCustomer(int BillToCustomer, string bracnhids, string Pickupfromdate)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@BillingcustomerId", BillToCustomer);
        sqlparams[1] = new SqlParameter("@BranchIds", bracnhids);
        sqlparams[2] = new SqlParameter("@pickupfromdate", Convert.ToDateTime(Pickupfromdate));
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_GetProvisionalPendingBurialtoCustomer", sqlparams);
    }
    public DataSet GetPendingBurialToCustomer(int BillToCustomer, string bracnhids, string Pickupfromdate)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@BillingcustomerId", BillToCustomer);
        sqlparams[1] = new SqlParameter("@BranchIds", bracnhids);
        sqlparams[2] = new SqlParameter("@pickupfromdate", Convert.ToDateTime(Pickupfromdate));
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_GetPendingBurialtoCustomer", sqlparams);
    }
    public DataTable GetBurialAccountNo()
    {
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_BurialAccountMaster_Csharp").Tables[0];
    }
    public DataTable GetStopClientCode(int? stopid)
    { 
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@stopid",stopid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_StopClientCode_Csharp", sqlparams).Tables[0];
    }
    public DataTable GetBurialbankbrinksbranchdetail(int branchid, int burialbankid)
    {
        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@burialbankid", burialbankid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_burialbankbrinksbranchdetail_Csharp", sqlparams).Tables[0];
    }
    public DataSet GetShortages_Overages(string Pickupfromdate)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];

        sqlparams[0] = new SqlParameter("@BURIALDATE", Convert.ToDateTime(Pickupfromdate));
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "GET_SHORTAGE_OVERAGES", sqlparams);
    }
    public string MoveClientCode(int stopclientcodeid, string cdpids)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@stopclientCode", stopclientcodeid);
        sqlparams[1] = new SqlParameter("@cdpids", cdpids);
        sqlparams[2] = new SqlParameter("@addedby", Convert.ToInt32(HttpContext.Current.Session["userid"]));
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_MoveClientCode_Csharp", sqlparams).ToString() ;
    }
    public DataSet GetProvisionalBurialToCustomer(int BillToCustomer, string bracnhids, string Pickupfromdate, string Pickuptodate)
    { 
        SqlParameter[] sqlparams = new SqlParameter[4];
        sqlparams[0] = new SqlParameter("@BillingcustomerId", BillToCustomer);
        sqlparams[1] = new SqlParameter("@BranchIds", bracnhids);
        sqlparams[2] = new SqlParameter("@pickupfromdate", Convert.ToDateTime(Pickupfromdate));
        sqlparams[3] = new SqlParameter("@pickuptodate", Convert.ToDateTime(Pickuptodate));
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_GetProvisionalBurialtoCustomer", sqlparams);
    }
    
    public DataSet GetBurialToCustomer(int BillToCustomer, string bracnhids, string Pickupfromdate, string Pickuptodate,string customerids)
    { 
        SqlParameter[] sqlparams = new SqlParameter[5];
        sqlparams[0] = new SqlParameter("@BillingcustomerId", BillToCustomer);
        sqlparams[1] = new SqlParameter("@BranchIds", bracnhids);
        sqlparams[2] = new SqlParameter("@pickupfromdate", Convert.ToDateTime(Pickupfromdate));
        sqlparams[3] = new SqlParameter("@pickuptodate", Convert.ToDateTime(Pickuptodate));
        sqlparams[4] = new SqlParameter("@customerids", customerids);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_GetBurialtoCustomer", sqlparams);
    }
    public DataSet GetPickupDetails(long dailyrunstopid,int stopclientcodeid,int subcustcodeid)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[1] = new SqlParameter("@stopClientCodeID", stopclientcodeid);
        sqlparams[2] = new SqlParameter("@SubCustcodeId", subcustcodeid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetPickupDetail_CDP_CSharp", sqlparams);
       
    }
   
    public int GetCountOfCDPEntry(long dailyrunstopid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        return Convert.ToInt32(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "Sp_CountCdpStopEntry_CSharp", sqlparams));
         
    }
      public int CountNormal_Nill_Pickup_CSharp(long dailyrunstopid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        return Convert.ToInt32(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "Sp_CountNormal_Nill_Pickup_CSharp", sqlparams));
         
    }
      public DataSet GET_NEW_ECDP_Config_CSharp(int branchid)
      { 
          
         SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@branchid", branchid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_NEW_ECDP_Config_CSharp", sqlparams);
      }
    public int? GetstopUpdateCancel(long dailyrunstopid, int reasonid, string remarks, int addedby)
    {
        SqlParameter[] sqlparams = new SqlParameter[4];
        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[1] = new SqlParameter("@reasonid", reasonid);
        sqlparams[2] = new SqlParameter("@remarks", remarks);
        sqlparams[3] = new SqlParameter("@addedby", addedby);
       
        return Convert.ToInt32(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateStopCancel_Csharp", sqlparams));


    }
    public string UpdateNoPickup(NillpickupStopEntry updatenopickup)
    {
        SqlParameter[] sqlparams = new SqlParameter[5];
        sqlparams[0] = new SqlParameter("@cdpid", updatenopickup.cdpid);
        sqlparams[1] = new SqlParameter("@addedby", updatenopickup.addedby);
        sqlparams[2] = new SqlParameter("@remarks", updatenopickup.remarks);
        sqlparams[3] = new SqlParameter("@reasonid", updatenopickup.reasonid);
        sqlparams[4] = new SqlParameter("@servicetypeid", updatenopickup.servicetypeid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateNoPickUpStopEntry_CDP_CSharp", sqlparams).ToString();

    }
    public string InsertNoPickup(NillpickupStopEntry nopickup)
    {
        SqlParameter[] sqlparams = new SqlParameter[10];
        sqlparams[0] = new SqlParameter("@stopid", nopickup.StopId);
        sqlparams[1] = new SqlParameter("@pickupdate", nopickup.pickupdate);
        sqlparams[2] = new SqlParameter("@dailyrunstopid", nopickup.dailyrunstopid);
        sqlparams[3] = new SqlParameter("@branchid", nopickup.branchid);
        sqlparams[4] = new SqlParameter("@addedby", nopickup.addedby);
        sqlparams[5] = new SqlParameter("@remarks", nopickup.remarks);
        sqlparams[6] = new SqlParameter("@reasonid", nopickup.reasonid);
        sqlparams[7] = new SqlParameter("@servicetypeid", nopickup.servicetypeid);
        sqlparams[8] = new SqlParameter("@stopclientcodeid", nopickup.stopclientcodeid);
        sqlparams[9] = new SqlParameter("@subcustcodeId", nopickup.subcustcodeId);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertNoPickUpStopEntry_CDP_CSharp", sqlparams).ToString();

    }
    public string UpdateNilPickUp(NillpickupStopEntry updateNillpickup)
    { 
           SqlParameter[] sqlparams = new SqlParameter[13];
           sqlparams[0] = new SqlParameter("@cdpid", updateNillpickup.cdpid);
           sqlparams[1] = new SqlParameter("@stopid", updateNillpickup.StopId);
           sqlparams[2] = new SqlParameter("@pickupdate", updateNillpickup.pickupdate);
           sqlparams[3] = new SqlParameter("@depslipno", updateNillpickup.depslipno);
           sqlparams[4] = new SqlParameter("@scratchcardno", updateNillpickup.scratchcardno);
           sqlparams[5] = new SqlParameter("@branchid", updateNillpickup.branchid);
           sqlparams[6] = new SqlParameter("@sealno", updateNillpickup.sealno);
           sqlparams[7] = new SqlParameter("@addedby", updateNillpickup.addedby);
           sqlparams[8] = new SqlParameter("@remarks", updateNillpickup.remarks);
           sqlparams[9] = new SqlParameter("@challanno", updateNillpickup.challannumber);
           sqlparams[10] = new SqlParameter("@servicetypeid", updateNillpickup.servicetypeid);
           sqlparams[11] = new SqlParameter("@uniquecode", updateNillpickup.uniquecode);
           sqlparams[12] = new SqlParameter("@reasonid", updateNillpickup.reasonid);
         return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateNilPickUpStopEntry_CDP_CSharp", sqlparams).ToString(); 
    
    }
    public string InsertNillPickupStopEntry(NillpickupStopEntry nillpickupinsert)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
     SqlParameter[] sqlparams = new SqlParameter[15];
     sqlparams[0] = new SqlParameter("@stopid", nillpickupinsert.StopId);
     sqlparams[1] = new SqlParameter("@pickupdate", nillpickupinsert.pickupdate);
     sqlparams[2] = new SqlParameter("@dailyrunstopid", nillpickupinsert.dailyrunstopid);
     sqlparams[3] = new SqlParameter("@depslipno", nillpickupinsert.depslipno);
     sqlparams[4] = new SqlParameter("@scratchcardno", nillpickupinsert.scratchcardno);
     sqlparams[5] = new SqlParameter("@branchid", nillpickupinsert.branchid);
     sqlparams[6] = new SqlParameter("@sealno", nillpickupinsert.sealno);
     sqlparams[7] = new SqlParameter("@addedby", nillpickupinsert.addedby);
     sqlparams[8] = new SqlParameter("@remarks", nillpickupinsert.remarks);
     sqlparams[9] = new SqlParameter("@challanno", nillpickupinsert.challannumber);
     sqlparams[10] = new SqlParameter("@servicetypeid", nillpickupinsert.servicetypeid);
     sqlparams[11] = new SqlParameter("@uniquecode", nillpickupinsert.uniquecode);
     sqlparams[12] = new SqlParameter("@reasonid", nillpickupinsert.reasonid);
     sqlparams[13] = new SqlParameter("@stopclientcodeid", nillpickupinsert.stopclientcodeid);
     sqlparams[14] = new SqlParameter("@subcustcodeId", nillpickupinsert.subcustcodeId);
         return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertNilPickUpStopEntry_CDP_CSharp", sqlparams).ToString();  
     }
    public byte[] GetSigimage(string depslipno)
    {
    
       string str = "select signature from t_cdpStopentry where depslipno = '" + depslipno + "'";
       return (byte[])BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.Text , str);
 
    }
    public DataSet GetCustomer(int billtocustomerid)
    {
        string str = " Select customerid ,customername,billtocustomerid from V_BILLTOCUST_CUSTOMER where billtocustomerid=" + billtocustomerid + " order by customername asc";
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.Text, str);
    }
    public DataSet GetDailyRunStop(long dailyrunstopid)
    { 
     string str ="select dailyrunstopid,dailyrunid,stopid,stopname,runno,branchname,rundate from V_DailyRunStopCancel where dailyrunstopid in('" + dailyrunstopid + "') " ;
     return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.Text, str);
    }
    public DataSet GetHeaderDailyRun(string dailyrunid)
    { 
            string str = "select *  from V_DailyRun where dailyrunid ='"+ dailyrunid+"'" ;//).ToList();

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.Text, str);
       
    }
    public SqlDataReader GetRejectedReason()
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string str = "select rejectedreasonid,rejectedreason,remarks,parentid   from V_RejectedReason where parentid =44 ";//).ToList();

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(con, CommandType.Text, str);

    }
    public SqlDataReader GetRejectedReason_Nill()
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string str = "select rejectedreasonid,rejectedreason,remarks,parentid   from V_RejectedReason where parentid =250 ";//).ToList();

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(con, CommandType.Text, str);

    }
    

    public DataSet GetStopCancelReason()
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string str = "  select rejectedreasonid,parentid,rejectedreason,remarks from V_StopCancelReasson";
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.Text, str);
    }
    public SqlDataReader GetBranch(string branches)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string str = "select branchname,branchid from V_Branch where branchid in(" + branches + ") order by branchname asc ";//).ToList();

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(con, CommandType.Text, str);

    }
    public SqlDataReader BillCustomer()
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string str = "select billtocustomer,billtocustomerid from V_Stop_BillingCustomer order by billtocustomer asc ";

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(con, CommandType.Text, str);

    }
    public SqlDataReader GetBranchCustomer(int p, int p_2)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string str = "select customername,customerid from V_Stop_BranchCustomer where branchid = '" + p + "' and billtocustomerid ='" + p_2 + "' order by customername asc ";

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(con, CommandType.Text, str);

    }
   
    public SqlDataReader Getkmreadingconfig(int parmid)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        string str = "select pvalue  from v_parameter ";

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(con, CommandType.Text, str);

    }
     public DataSet Getimgesfromphypath(long dailyrunstopid)
        {
         SqlParameter[] sqlparams = new SqlParameter[1];
         sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
             return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con,CommandType.StoredProcedure,"SP_Stopimages_CSharp",sqlparams);
        }
     public DataSet GetDailyRoute(DateTime date, int branchid, byte etclose)
     {
         SqlParameter[] sqlparams = new SqlParameter[3];
         sqlparams[0] = new SqlParameter("@date", date);
         sqlparams[1] = new SqlParameter("@branchid", branchid);
         sqlparams[2] = new SqlParameter("@isclose", etclose);

         return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetDailyRunRoute_CDP_CSharp", sqlparams);

     }
     public DataSet GetListOfBurialToCustomer(string burialFrom, string  BurialTo,string BilltoCustomerid,bool isprov)
     {
         SqlParameter[] sqlparams = new SqlParameter[4];
         sqlparams[0] = new SqlParameter("@burialfromDate", burialFrom);
         sqlparams[1] = new SqlParameter("@burialToDate", BurialTo);
         sqlparams[2] = new SqlParameter("@BillingcustomerId", BilltoCustomerid);
         sqlparams[3] = new SqlParameter("@IsProvisional", isprov);


         return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_BurialToCustomer_List", sqlparams);
     }
    public DataSet   GetStopsnames(string whereclause, string whereclause1, string flag)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlParameter[] sqlparams = new SqlParameter[3];

        sqlparams[0] = new SqlParameter("@whereclause", whereclause);
        sqlparams[1] = new SqlParameter("@whereclause1", whereclause1);
        sqlparams[2] = new SqlParameter("@flag", flag);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetRouteStop_CDP_Csharp", sqlparams);


    }
    public DataSet GetStopsnames_NEW(int  branchid, string rundate , string billtocustomer, string customerid,string routeid ,string stopname, string depslipno,string scratchcardno,string pickupamount,string sealno,string dailyrunstopid, string flag)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlParameter[] sqlparams = new SqlParameter[12];

        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@rundate", Convert.ToDateTime(rundate));
        sqlparams[2] = new SqlParameter("@billtocustomerid", billtocustomer);
        sqlparams[3] = new SqlParameter("@customerid", customerid);
        sqlparams[4] = new SqlParameter("@routeid", routeid);
        sqlparams[5] = new SqlParameter("@stopname", stopname);
        sqlparams[6] = new SqlParameter("@depslipno", depslipno);
        sqlparams[7] = new SqlParameter("@scratchcardno", scratchcardno);
        sqlparams[8] = new SqlParameter("@pickupamount", pickupamount);
        sqlparams[9] = new SqlParameter("@sealno", sealno);
        sqlparams[10] = new SqlParameter("@DailyRunStop", dailyrunstopid);
        sqlparams[11] = new SqlParameter("@flag", flag);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetRouteStop_CDP_NEW_Csharp", sqlparams);


    }

    public DataTable GetDepSlipConfiguration(int billtocustomerid,string customername, string customerid)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@billtocustomerid", billtocustomerid);
        sqlparams[1] = new SqlParameter("@customername", customername);
        sqlparams[2] = new SqlParameter("@customerid", customerid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "GetDepSlipConfig_Csharp", sqlparams).Tables[0];

    }

    public SqlDataReader GetServicetype(int servicetypeid)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlParameter[] sqlparams = new SqlParameter[1];

        sqlparams[0] = new SqlParameter("@srvicetypeid", servicetypeid);


        return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(con, CommandType.StoredProcedure, "SP_Servicetype", sqlparams);

    }
    public int? UpdateDailyRouteSheetStop(long dailyrunstopid, string dailyrunid, int km, DateTime arrivaltime, DateTime departuretime, int comodityid, decimal parcelvalue, decimal amount, int quantity, int servicetypeid, int addedby, bool counted)
    {
        SqlParameter[] sqlparams = new SqlParameter[12];
        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[1] = new SqlParameter("@dailyrunid", dailyrunid);
        sqlparams[2] = new SqlParameter("@km", km);
        sqlparams[3] = new SqlParameter("@arrivaltime", arrivaltime);
        sqlparams[4] = new SqlParameter("@departuretime", departuretime);
        sqlparams[5] = new SqlParameter("@comodityid", comodityid);
        sqlparams[6] = new SqlParameter("@parcelvalue", parcelvalue);
        sqlparams[7] = new SqlParameter("@amount", amount);
        sqlparams[8] = new SqlParameter("@quantity", quantity);
        sqlparams[9] = new SqlParameter("@servicetypeid", servicetypeid);
        sqlparams[10] = new SqlParameter("@ADDEDBY", addedby);
        sqlparams[11] = new SqlParameter("@counted", counted);
        return Convert.ToInt32( BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateDailyRouteSheetStop_CSharp", sqlparams));
       
    }
    public int? RoutesheetTimeKmCheck(string _Dailyrunid, int km, DateTime DDatet, DateTime ADatet, long _Dailyrunstopid, int _Vehicleid)
    {
        SqlParameter[] sqlparams = new SqlParameter[6];
        sqlparams[0] = new SqlParameter("@dailyrunid", _Dailyrunid);
        sqlparams[1] = new SqlParameter("@km", km);
        sqlparams[2] = new SqlParameter("@departuretime", DDatet);
        sqlparams[3] = new SqlParameter("@arrivaltime", ADatet);
        sqlparams[4] = new SqlParameter("@dailyrunatmid", _Dailyrunstopid);
        sqlparams[5] = new SqlParameter("@vehicletypeid", _Vehicleid);
        return Convert.ToInt32(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_RoutesheetTimeKmCheck_CSharp", sqlparams));
       
    }
    public DataSet Getstopstatus(int branchid,string depslipno,DateTime? pickupdate)
    { 
      SqlParameter[] sqlparams = new SqlParameter[3];
      sqlparams[0] = new SqlParameter("@baranchid", branchid);
      sqlparams[1] = new SqlParameter("@depslipno", depslipno);
      sqlparams[2] = new SqlParameter("@pickupdate", pickupdate);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_CDPDepslipnumberstatus_CSharp", sqlparams);
       
    }
    
         public DataSet GetSelectedProvisionalBurialToCustomer(long headerid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@headerid", headerid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetSelectedProvisionalBurialToCustomer", sqlparams);
    }
     public DataSet GetProvisonalData(long headerid)
     {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@headerid", headerid);

         return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_GetProvisonalData", sqlparams);
      }
    public DataSet GetSelectedBurialToCustomer(long headerid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@headerid", headerid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetSelectedBurialToCustomer", sqlparams);
    }
    public DataSet GetSelectedPickups_Burial(string cdpid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@cdpid", cdpid);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_SelectedPickups_Burial_Csharp", sqlparams);
    }
    public DataSet InsertedDiscrepancy_Burial(string cdpid)
    { 
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@cdpid",cdpid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_InsertedDiscr_Burial_Csharp", sqlparams);
      
    }
    public DataSet GetPendingPickups_Burial(DateTime? runfromdate,DateTime? runtodate,int branchid,string billtocustomer,string customer)
    {
        SqlParameter[] sqlparams = new SqlParameter[5];
        sqlparams[0] = new SqlParameter("@fromrundate", runfromdate);
        sqlparams[1] = new SqlParameter("@Torundate", runtodate);
        sqlparams[2] = new SqlParameter("@branchid", branchid);
        sqlparams[3] = new SqlParameter("@billtoCutomer", billtocustomer);
        sqlparams[4] = new SqlParameter("@customer", customer == "0" ? "": customer); 

        
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_PendingPickups_Burial_CSharp", sqlparams);
    }
    public DataSet GetPendingPickups_CIT(DateTime? runfromdate, DateTime? runtodate, int branchid, string billtocustomer, string customer)
    {
        SqlParameter[] sqlparams = new SqlParameter[5];
        sqlparams[0] = new SqlParameter("@runfromdate", runfromdate);
        sqlparams[1] = new SqlParameter("@runtodate", runtodate);
        sqlparams[2] = new SqlParameter("@branchid", branchid);
        sqlparams[3] = new SqlParameter("@BilltoCustomer", billtocustomer);
        sqlparams[4] = new SqlParameter("@customerid", customer == "0" ? "" : customer);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_PendingPickups_CIT_CSHARP", sqlparams);
    }
    public DataSet GetPickupSealDetail_CDP(int cdpsealid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@cdpsealid", cdpsealid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetPickupSealDetail_CDP_CSharp", sqlparams);

    }
    public DataSet GetBurialFileData(string headerid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@headerid", Convert.ToInt64(headerid));

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_getburialfileupload", sqlparams);
    }
    public DataSet GetPickupDetail_CDP(long dailyrunstopid, int stopClientCodeID)
    {
        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[1] = new SqlParameter("@stopClientCodeID", stopClientCodeID);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetPickupDetail_CDP_CSharp", sqlparams);

    }
    
    public DataSet Getprevkmreading(string dailyrunid, long dailyrunstopid, DateTime arrivaltime)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@dailyrunid", dailyrunid);
        sqlparams[1] = new SqlParameter("@dailyrunatmid", dailyrunstopid);
        sqlparams[2] = new SqlParameter("@arrivaltime", arrivaltime);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetPrevKmReading_CSharp", sqlparams);
    }
    public int CountBurialDayEnd_Branch(int branchid, DateTime transdate)
    {
        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@transdate", transdate);
        return (int)BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_CountBurialDayEnd_Branch_Csharp", sqlparams);
    
    }
    public string InsertCDPDiscrStopEntry(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[45];

           sqlparams[0] = new SqlParameter("@cdpid", cdpinsert.cdpid);
         sqlparams[1] = new SqlParameter("@M1000", cdpinsert.M1000);
        sqlparams[2] = new SqlParameter("@M500", cdpinsert.M500);
        sqlparams[3] = new SqlParameter("@M100", cdpinsert.M100);
        sqlparams[4] = new SqlParameter("@M50", cdpinsert.M50);
        sqlparams[5] = new SqlParameter("@M20", cdpinsert.M20);
        sqlparams[6] = new SqlParameter("@M10", cdpinsert.M10);
        sqlparams[7] = new SqlParameter("@M5", cdpinsert.M5);
        sqlparams[8] = new SqlParameter("@MTotal", cdpinsert.MTotal);
        sqlparams[9] = new SqlParameter("@F1000", cdpinsert.F1000);
        sqlparams[10] = new SqlParameter("@F500", cdpinsert.F500);
        sqlparams[11] = new SqlParameter("@F100", cdpinsert.F100);
        sqlparams[12] = new SqlParameter("@F50", cdpinsert.F50);
        sqlparams[13] = new SqlParameter("@F20", cdpinsert.F20);
        sqlparams[14] = new SqlParameter("@F10", cdpinsert.F10);
        sqlparams[15] = new SqlParameter("@F5", cdpinsert.F5);
        sqlparams[16] = new SqlParameter("@FTotal", cdpinsert.FTotal);
        sqlparams[17] = new SqlParameter("@SH1000", cdpinsert.SH1000);
        sqlparams[18] = new SqlParameter("@SH500", cdpinsert.SH500);
        sqlparams[19] = new SqlParameter("@SH100", cdpinsert.SH100);
        sqlparams[20] = new SqlParameter("@SH50", cdpinsert.SH50);
        sqlparams[21] = new SqlParameter("@SH20", cdpinsert.SH20);
        sqlparams[22] = new SqlParameter("@SH10", cdpinsert.SH10);
        sqlparams[23] = new SqlParameter("@SH5", cdpinsert.SH5);
        sqlparams[24] = new SqlParameter("@SHTotal", cdpinsert.SHTotal);
        sqlparams[25] = new SqlParameter("@EX1000", cdpinsert.EX1000);
        sqlparams[26] = new SqlParameter("@EX500", cdpinsert.EX500);
        sqlparams[27] = new SqlParameter("@EX100", cdpinsert.EX100);
        sqlparams[28] = new SqlParameter("@EX50", cdpinsert.EX50);
        sqlparams[29] = new SqlParameter("@EX20", cdpinsert.EX20);
        sqlparams[30] = new SqlParameter("@EX10", cdpinsert.EX10);
        sqlparams[31] = new SqlParameter("@EX5", cdpinsert.EX5);
        sqlparams[32] = new SqlParameter("@EXTotal", cdpinsert.EXTotal);

         sqlparams[33] = new SqlParameter("@isDiscrepency", cdpinsert.isDiscrepency);
         sqlparams[34] = new SqlParameter("@remarks", cdpinsert.disremarks);
         sqlparams[35] = new SqlParameter("@addedby", cdpinsert.addedby);
         sqlparams[36] = new SqlParameter("@isdeleted", cdpinsert.isdeleted );

        sqlparams[37] = new SqlParameter("@M2", cdpinsert.M2 );
        sqlparams[38] = new SqlParameter("@M1", cdpinsert.M1 );
        sqlparams[39] = new SqlParameter("@F2", cdpinsert.F2 );
        sqlparams[40] = new SqlParameter("@F1", cdpinsert.F1 );
        sqlparams[41] = new SqlParameter("@SH2", cdpinsert.SH2 );
        sqlparams[42] = new SqlParameter("@SH1", cdpinsert.SH1 );
        sqlparams[43] = new SqlParameter("@EX2", cdpinsert.EX2 );
        sqlparams[44] = new SqlParameter("@EX1", cdpinsert.EX1 );

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertCdpDiscrepStopEntry_Csharp", sqlparams).ToString();
    
        
    }
    public string UpdateCDPDIdcrepancy( StopEntry cdpinsert)
    {
         SqlParameter[] sqlparams = new SqlParameter[45];
          sqlparams[0] = new SqlParameter("@cdpid", cdpinsert.cdpid);
         sqlparams[1] = new SqlParameter("@M1000", cdpinsert.M1000);
        sqlparams[2] = new SqlParameter("@M500", cdpinsert.M500);
        sqlparams[3] = new SqlParameter("@M100", cdpinsert.M100);
        sqlparams[4] = new SqlParameter("@M50", cdpinsert.M50);
        sqlparams[5] = new SqlParameter("@M20", cdpinsert.M20);
        sqlparams[6] = new SqlParameter("@M10", cdpinsert.M10);
        sqlparams[7] = new SqlParameter("@M5", cdpinsert.M5);
        sqlparams[8] = new SqlParameter("@MTotal", cdpinsert.MTotal);
        sqlparams[9] = new SqlParameter("@F1000", cdpinsert.F1000);
        sqlparams[10] = new SqlParameter("@F500", cdpinsert.F500);
        sqlparams[11] = new SqlParameter("@F100", cdpinsert.F100);
        sqlparams[12] = new SqlParameter("@F50", cdpinsert.F50);
        sqlparams[13] = new SqlParameter("@F20", cdpinsert.F20);
        sqlparams[14] = new SqlParameter("@F10", cdpinsert.F10);
        sqlparams[15] = new SqlParameter("@F5", cdpinsert.F5);
        sqlparams[16] = new SqlParameter("@FTotal", cdpinsert.FTotal);
        sqlparams[17] = new SqlParameter("@SH1000", cdpinsert.SH1000);
        sqlparams[18] = new SqlParameter("@SH500", cdpinsert.SH500);
        sqlparams[19] = new SqlParameter("@SH100", cdpinsert.SH100);
        sqlparams[20] = new SqlParameter("@SH50", cdpinsert.SH50);
        sqlparams[21] = new SqlParameter("@SH20", cdpinsert.SH20);
        sqlparams[22] = new SqlParameter("@SH10", cdpinsert.SH10);
        sqlparams[23] = new SqlParameter("@SH5", cdpinsert.SH5);
        sqlparams[24] = new SqlParameter("@SHTotal", cdpinsert.SHTotal);
        sqlparams[25] = new SqlParameter("@EX1000", cdpinsert.EX1000);
        sqlparams[26] = new SqlParameter("@EX500", cdpinsert.EX500);
        sqlparams[27] = new SqlParameter("@EX100", cdpinsert.EX100);
        sqlparams[28] = new SqlParameter("@EX50", cdpinsert.EX50);
        sqlparams[29] = new SqlParameter("@EX20", cdpinsert.EX20);
        sqlparams[30] = new SqlParameter("@EX10", cdpinsert.EX10);
        sqlparams[31] = new SqlParameter("@EX5", cdpinsert.EX5);
        sqlparams[32] = new SqlParameter("@EXTotal", cdpinsert.EXTotal);

         sqlparams[33] = new SqlParameter("@isDiscrepency", cdpinsert.isDiscrepency);
         sqlparams[34] = new SqlParameter("@remarks", cdpinsert.disremarks);
         sqlparams[35] = new SqlParameter("@modifiedby", cdpinsert.addedby);
         sqlparams[36] = new SqlParameter("@isdeleted", cdpinsert.isdeleted );

        sqlparams[37] = new SqlParameter("@M2", cdpinsert.M2 );
        sqlparams[38] = new SqlParameter("@M1", cdpinsert.M1 );
        sqlparams[39] = new SqlParameter("@F2", cdpinsert.F2 );
        sqlparams[40] = new SqlParameter("@F1", cdpinsert.F1 );
        sqlparams[41] = new SqlParameter("@SH2", cdpinsert.SH2 );
        sqlparams[42] = new SqlParameter("@SH1", cdpinsert.SH1 );
        sqlparams[43] = new SqlParameter("@EX2", cdpinsert.EX2 );
        sqlparams[44] = new SqlParameter("@EX1", cdpinsert.EX1 );

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateCdpDiscrepStopEntry_Csharp", sqlparams).ToString();
    
    }
    public DataSet GetDiscrepancyDetails(string cdpid)
    { 
         SqlParameter[] sqlparams = new SqlParameter[1];
          sqlparams[0] = new SqlParameter("@cdpid", cdpid);


          return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetDiscrepancyDetails_Csharp", sqlparams);
    }
    public DataSet PendingDiscrepancy_Burial(DateTime? fromdate, DateTime? todate, int branchid)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@fromdate", fromdate);
        sqlparams[1] = new SqlParameter("@todate", todate);
        sqlparams[2] = new SqlParameter("@branchid", branchid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_PendingDiscrepancy_Burial_csharp", sqlparams);

    }
    public string UpdateBurialCdpDiscrepStopEntry(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[96];
        sqlparams[0] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[1] = new SqlParameter("@Cdpsealid", cdpinsert.Cdpsealid);
        sqlparams[2] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[3] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[4] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[5] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[6] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[44] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[45] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[46] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@challanno", cdpinsert.challannumber );
        sqlparams[49] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[50] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[51] = new SqlParameter("@pickupamt", cdpinsert.pickupamt);
        sqlparams[52] = new SqlParameter("@M1000", cdpinsert.M1000);
        sqlparams[53] = new SqlParameter("@M500", cdpinsert.M500);
        sqlparams[54] = new SqlParameter("@M100", cdpinsert.M100);
        sqlparams[55] = new SqlParameter("@M50", cdpinsert.M50);
        sqlparams[56] = new SqlParameter("@M20", cdpinsert.M20);
        sqlparams[57] = new SqlParameter("@M10", cdpinsert.M10);
        sqlparams[58] = new SqlParameter("@M5", cdpinsert.M5);
        sqlparams[59] = new SqlParameter("@MTotal", cdpinsert.MTotal);
        sqlparams[60] = new SqlParameter("@F1000", cdpinsert.F1000);
        sqlparams[61] = new SqlParameter("@F500", cdpinsert.F500);
        sqlparams[62] = new SqlParameter("@F100", cdpinsert.F100);
        sqlparams[63] = new SqlParameter("@F50", cdpinsert.F50);
        sqlparams[64] = new SqlParameter("@F20", cdpinsert.F20);
        sqlparams[65] = new SqlParameter("@F10", cdpinsert.F10);
        sqlparams[66] = new SqlParameter("@F5", cdpinsert.F5);
        sqlparams[67] = new SqlParameter("@FTotal", cdpinsert.FTotal);
        sqlparams[68] = new SqlParameter("@SH1000", cdpinsert.SH1000);
        sqlparams[69] = new SqlParameter("@SH500", cdpinsert.SH500);
        sqlparams[70] = new SqlParameter("@SH100", cdpinsert.SH100);
        sqlparams[71] = new SqlParameter("@SH50", cdpinsert.SH50);
        sqlparams[72] = new SqlParameter("@SH20", cdpinsert.SH20);
        sqlparams[73] = new SqlParameter("@SH10", cdpinsert.SH10);
        sqlparams[74] = new SqlParameter("@SH5", cdpinsert.SH5);
        sqlparams[75] = new SqlParameter("@SHTotal", cdpinsert.SHTotal);
        sqlparams[76] = new SqlParameter("@EX1000", cdpinsert.EX1000);
        sqlparams[77] = new SqlParameter("@EX500", cdpinsert.EX500);
        sqlparams[78] = new SqlParameter("@EX100", cdpinsert.EX100);
        sqlparams[79] = new SqlParameter("@EX50", cdpinsert.EX50);
        sqlparams[80] = new SqlParameter("@EX20", cdpinsert.EX20);
        sqlparams[81] = new SqlParameter("@EX10", cdpinsert.EX10);
        sqlparams[82] = new SqlParameter("@EX5", cdpinsert.EX5);
        sqlparams[83] = new SqlParameter("@EXTotal", cdpinsert.EXTotal);

        sqlparams[84] = new SqlParameter("@discremarks", cdpinsert.disremarks);
        sqlparams[85] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[86] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[87] = new SqlParameter("@pickupCdpids", cdpinsert._pickupCdpids);
        sqlparams[88] = new SqlParameter("@M2", cdpinsert.M2);
        sqlparams[89] = new SqlParameter("@M1", cdpinsert.M1);
        sqlparams[90] = new SqlParameter("@F2", cdpinsert.F2);
        sqlparams[91] = new SqlParameter("@F1", cdpinsert.F1);
        sqlparams[92] = new SqlParameter("@SH2", cdpinsert.SH2);
        sqlparams[93] = new SqlParameter("@SH1", cdpinsert.SH1);
        sqlparams[94] = new SqlParameter("@EX2", cdpinsert.EX2);
        sqlparams[95] = new SqlParameter("@EX1", cdpinsert.EX1);
     
        //sqlparams[56] = new SqlParameter (

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateBurialCdpDiscrepStopEntry_Csharp", sqlparams).ToString();
    }
   
    public string InsertBurialCdpDiscrepStopEntry(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[100];
        sqlparams[0] = new SqlParameter("@stopid", cdpinsert.StopId);
        sqlparams[1] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[2] = new SqlParameter("@dailyrunstopid", cdpinsert.dailyrunstopid);
        sqlparams[3] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[4] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[5] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[6] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[44] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[45] = new SqlParameter("@flag", cdpinsert.flag);
        sqlparams[46] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[47] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[48] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[49] = new SqlParameter("@challanano", cdpinsert.challannumber);
        sqlparams[50] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[51] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[52] = new SqlParameter("@M1000", cdpinsert.M1000);
        sqlparams[53] = new SqlParameter("@M500",  cdpinsert.M500);
        sqlparams[54] = new SqlParameter("@M100",  cdpinsert.M100);
        sqlparams[55] = new SqlParameter("@M50", cdpinsert.M50);
        sqlparams[56] = new SqlParameter("@M20", cdpinsert.M20);
        sqlparams[57] = new SqlParameter("@M10", cdpinsert.M10);
        sqlparams[58] = new SqlParameter("@M5", cdpinsert.M5);
        sqlparams[59] = new SqlParameter("@MTotal", cdpinsert.MTotal);
        sqlparams[60] = new SqlParameter("@F1000", cdpinsert.F1000);
        sqlparams[61] = new SqlParameter("@F500", cdpinsert.F500);
        sqlparams[62] = new SqlParameter("@F100", cdpinsert.F100);
        sqlparams[63] = new SqlParameter("@F50", cdpinsert.F50);
        sqlparams[64] = new SqlParameter("@F20", cdpinsert.F20);
        sqlparams[65] = new SqlParameter("@F10", cdpinsert.F10);
        sqlparams[66] = new SqlParameter("@F5", cdpinsert.F5);
        sqlparams[67] = new SqlParameter("@FTotal", cdpinsert.FTotal);
        sqlparams[68] = new SqlParameter("@SH1000", cdpinsert.SH1000);
        sqlparams[69] = new SqlParameter("@SH500", cdpinsert.SH500);
        sqlparams[70] = new SqlParameter("@SH100", cdpinsert.SH100);
        sqlparams[71] = new SqlParameter("@SH50", cdpinsert.SH50);
        sqlparams[72] = new SqlParameter("@SH20", cdpinsert.SH20);
        sqlparams[73] = new SqlParameter("@SH10", cdpinsert.SH10);
        sqlparams[74] = new SqlParameter("@SH5", cdpinsert.SH5);
        sqlparams[75] = new SqlParameter("@SHTotal", cdpinsert.SHTotal);
        sqlparams[76] = new SqlParameter("@EX1000", cdpinsert.EX1000);
        sqlparams[77] = new SqlParameter("@EX500", cdpinsert.EX500);
        sqlparams[78] = new SqlParameter("@EX100", cdpinsert.EX100);
        sqlparams[79] = new SqlParameter("@EX50", cdpinsert.EX50);
        sqlparams[80] = new SqlParameter("@EX20", cdpinsert.EX20);
        sqlparams[81] = new SqlParameter("@EX10", cdpinsert.EX10);
        sqlparams[82] = new SqlParameter("@EX5", cdpinsert.EX5);
        sqlparams[83] = new SqlParameter("@EXTotal", cdpinsert.EXTotal);
        sqlparams[84] = new SqlParameter("@isDiscrepency", cdpinsert.isDiscrepency);
        sqlparams[85] = new SqlParameter("@isdeleted", cdpinsert.isdeleted);
        sqlparams[86] = new SqlParameter("@discremarks", cdpinsert.disremarks);
        sqlparams[87] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[88] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[89] = new SqlParameter("@pickupCdpids", cdpinsert._pickupCdpids);
        sqlparams[90] = new SqlParameter("@M2", cdpinsert.M2);
        sqlparams[91] = new SqlParameter("@M1", cdpinsert.M1);
        sqlparams[92] = new SqlParameter("@F2", cdpinsert.F2);
        sqlparams[93] = new SqlParameter("@F1", cdpinsert.F1);
        sqlparams[94] = new SqlParameter("@SH2", cdpinsert.SH2);
        sqlparams[95] = new SqlParameter("@SH1", cdpinsert.SH1);
        sqlparams[96] = new SqlParameter("@EX2", cdpinsert.EX2);
        sqlparams[97] = new SqlParameter("@EX1", cdpinsert.EX1);
        sqlparams[98] = new SqlParameter("@stopclientcodeid", cdpinsert.stopclientcodeId);
        sqlparams[99] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid); 

        //sqlparams[56] = new SqlParameter (

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertBurialCdpDiscrepStopEntry_Csharp", sqlparams).ToString();
    }



    public string InsertBurialDeposit_pendingdiscr(StopEntry cdpinsert, DataTable pd)
    {
       
        pd.Columns.Remove("stopname");
        pd.Columns.Remove("Remaining_Amt");
        pd.Columns.Remove("pickupdate");
        //pd.Columns.Remove("isCheck");

        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlParameter[] sqlparams = new SqlParameter[59];
        sqlparams[0] = new SqlParameter("@stopid", cdpinsert.StopId);
        sqlparams[1] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[2] = new SqlParameter("@dailyrunstopid", cdpinsert.dailyrunstopid);
        sqlparams[3] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[4] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[5] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[6] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[44] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[45] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[46] = new SqlParameter("@flag", cdpinsert.flag);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[49] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[50] = new SqlParameter("@challanano", cdpinsert.challannumber);
        sqlparams[51] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[52] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[53] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[54] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[55] = new SqlParameter("@stopclientcodeid", cdpinsert.stopclientcodeId);
        sqlparams[56] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid);
        sqlparams[57] = new SqlParameter("@pickupCdpids", cdpinsert._pickupCdpids);
        sqlparams[58] = new SqlParameter("@PendingDiscrpency", pd);
        // sqlparams[56] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid);
        //sqlparams[56] = new SqlParameter (

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertCDPStopEntry_CDP_Burial_pd_Csharp", sqlparams).ToString();

    }
    public string InsertBurialCDPDiscrepStopEntry_DPP(StopEntry cdpinsert, DataTable pd)
    {
        SqlParameter[] sqlparams = new SqlParameter[101];
        sqlparams[0] = new SqlParameter("@stopid", cdpinsert.StopId);
        sqlparams[1] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[2] = new SqlParameter("@dailyrunstopid", cdpinsert.dailyrunstopid);
        sqlparams[3] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[4] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[5] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[6] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[44] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[45] = new SqlParameter("@flag", cdpinsert.flag);
        sqlparams[46] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[47] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[48] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[49] = new SqlParameter("@challanano", cdpinsert.challannumber);
        sqlparams[50] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[51] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[52] = new SqlParameter("@M1000", cdpinsert.M1000);
        sqlparams[53] = new SqlParameter("@M500", cdpinsert.M500);
        sqlparams[54] = new SqlParameter("@M100", cdpinsert.M100);
        sqlparams[55] = new SqlParameter("@M50", cdpinsert.M50);
        sqlparams[56] = new SqlParameter("@M20", cdpinsert.M20);
        sqlparams[57] = new SqlParameter("@M10", cdpinsert.M10);
        sqlparams[58] = new SqlParameter("@M5", cdpinsert.M5);
        sqlparams[59] = new SqlParameter("@MTotal", cdpinsert.MTotal);
        sqlparams[60] = new SqlParameter("@F1000", cdpinsert.F1000);
        sqlparams[61] = new SqlParameter("@F500", cdpinsert.F500);
        sqlparams[62] = new SqlParameter("@F100", cdpinsert.F100);
        sqlparams[63] = new SqlParameter("@F50", cdpinsert.F50);
        sqlparams[64] = new SqlParameter("@F20", cdpinsert.F20);
        sqlparams[65] = new SqlParameter("@F10", cdpinsert.F10);
        sqlparams[66] = new SqlParameter("@F5", cdpinsert.F5);
        sqlparams[67] = new SqlParameter("@FTotal", cdpinsert.FTotal);
        sqlparams[68] = new SqlParameter("@SH1000", cdpinsert.SH1000);
        sqlparams[69] = new SqlParameter("@SH500", cdpinsert.SH500);
        sqlparams[70] = new SqlParameter("@SH100", cdpinsert.SH100);
        sqlparams[71] = new SqlParameter("@SH50", cdpinsert.SH50);
        sqlparams[72] = new SqlParameter("@SH20", cdpinsert.SH20);
        sqlparams[73] = new SqlParameter("@SH10", cdpinsert.SH10);
        sqlparams[74] = new SqlParameter("@SH5", cdpinsert.SH5);
        sqlparams[75] = new SqlParameter("@SHTotal", cdpinsert.SHTotal);
        sqlparams[76] = new SqlParameter("@EX1000", cdpinsert.EX1000);
        sqlparams[77] = new SqlParameter("@EX500", cdpinsert.EX500);
        sqlparams[78] = new SqlParameter("@EX100", cdpinsert.EX100);
        sqlparams[79] = new SqlParameter("@EX50", cdpinsert.EX50);
        sqlparams[80] = new SqlParameter("@EX20", cdpinsert.EX20);
        sqlparams[81] = new SqlParameter("@EX10", cdpinsert.EX10);
        sqlparams[82] = new SqlParameter("@EX5", cdpinsert.EX5);
        sqlparams[83] = new SqlParameter("@EXTotal", cdpinsert.EXTotal);
        sqlparams[84] = new SqlParameter("@isDiscrepency", cdpinsert.isDiscrepency);
        sqlparams[85] = new SqlParameter("@isdeleted", cdpinsert.isdeleted);
        sqlparams[86] = new SqlParameter("@discremarks", cdpinsert.disremarks);
        sqlparams[87] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[88] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[89] = new SqlParameter("@pickupCdpids", cdpinsert._pickupCdpids);
        sqlparams[90] = new SqlParameter("@M2", cdpinsert.M2);
        sqlparams[91] = new SqlParameter("@M1", cdpinsert.M1);
        sqlparams[92] = new SqlParameter("@F2", cdpinsert.F2);
        sqlparams[93] = new SqlParameter("@F1", cdpinsert.F1);
        sqlparams[94] = new SqlParameter("@SH2", cdpinsert.SH2);
        sqlparams[95] = new SqlParameter("@SH1", cdpinsert.SH1);
        sqlparams[96] = new SqlParameter("@EX2", cdpinsert.EX2);
        sqlparams[97] = new SqlParameter("@EX1", cdpinsert.EX1);
        sqlparams[98] = new SqlParameter("@PendingDiscrpency", pd);
        sqlparams[99] = new SqlParameter("@stopclientcodeid", cdpinsert.stopclientcodeId);
        sqlparams[100] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid); 


        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertBurialCdpDiscrepStopEntry_Csharp_DPP", sqlparams).ToString();

    }
    public string UpdateBurialDeposit_pendingDiscr(StopEntry cdpinsert, DataTable  pd)
    {
      
        pd.Columns.Remove("stopname");
        pd.Columns.Remove("Remaining_Amt");
        pd.Columns.Remove("pickupdate");
       
        //pd.Columns.Remove("isCheck");
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlParameter[] sqlparams = new SqlParameter[55];
        sqlparams[0] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[1] = new SqlParameter("@Cdpsealid", cdpinsert.Cdpsealid);
        sqlparams[2] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[3] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[4] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[5] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[6] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[44] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[45] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[46] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@challanno", cdpinsert.challannumber);
        sqlparams[49] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[50] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[51] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[52] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[53] = new SqlParameter("@pickupCdpids", cdpinsert._pickupCdpids);
        sqlparams[54] = new SqlParameter("@PendingDiscrpency", pd);


        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateCDPStopEntry_CDP_burial_pd_Csharp", sqlparams).ToString();

    }
    public string InsertCDPStopEntryDeliver(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[56];
        sqlparams[0] = new SqlParameter("@stopid", cdpinsert.StopId);
        sqlparams[1] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[2] = new SqlParameter("@dailyrunstopid", cdpinsert.dailyrunstopid);
        sqlparams[3] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[4] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[5] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[6] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[44] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[45] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[46] = new SqlParameter("@flag", cdpinsert.flag);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[49] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[50] = new SqlParameter("@challanano", cdpinsert.challannumber);
        sqlparams[51] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[52] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[53] = new SqlParameter("@pickupamt", cdpinsert.pickupamt);
        sqlparams[54] = new SqlParameter("@stopclientcodeId", cdpinsert.stopclientcodeId);
        sqlparams[55] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid);
      
        //sqlparams[56] = new SqlParameter (

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertCDPStopEntryDelivery_CDP_CSharp", sqlparams).ToString();
    }

    public string InsertCDPStopEntryBurial(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[58];
        sqlparams[0] = new SqlParameter("@stopid", cdpinsert.StopId);
        sqlparams[1] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[2] = new SqlParameter("@dailyrunstopid", cdpinsert.dailyrunstopid);
        sqlparams[3] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[4] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[5] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[6] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[44] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[45] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[46] = new SqlParameter("@flag", cdpinsert.flag);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[49] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[50] = new SqlParameter("@challanano", cdpinsert.challannumber);
        sqlparams[51] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[52] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[53] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[54] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[55] = new SqlParameter("@stopclientcodeid", cdpinsert.stopclientcodeId);
        sqlparams[56] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid);
        sqlparams[57] = new SqlParameter("@pickupCdpids", cdpinsert._pickupCdpids);
        //sqlparams[56] = new SqlParameter (

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertCDPStopEntry_CDP_Burial_CSharp", sqlparams).ToString();
    }
    public DataTable GetStopWiseClientCode(int? stopid, long dailyrunstopid, int stopclientcodeid)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@stopid", stopid);
        sqlparams[1] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[2] = new SqlParameter("@stopclientcodeid", stopclientcodeid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure,"sp_GetStopwiseClientCode_Csharp", sqlparams).Tables[0];
    }
    public string InsertCDPStopEntry(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[57];
        sqlparams[0] = new SqlParameter("@stopid", cdpinsert.StopId);
        sqlparams[1] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[2] = new SqlParameter("@dailyrunstopid", cdpinsert.dailyrunstopid);
        sqlparams[3] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[4] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[5] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[6] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[44] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[45] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[46] = new SqlParameter("@flag", cdpinsert.flag);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[49] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[50] = new SqlParameter("@challanano", cdpinsert.challannumber);
        sqlparams[51] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[52] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[53] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[54] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[55] = new SqlParameter("@stopclientcodeid", cdpinsert.stopclientcodeId);
        sqlparams[56] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid );
        //sqlparams[56] = new SqlParameter (

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertCDPStopEntry_CDP_CSharp", sqlparams).ToString();
    }
    public string UpdateCDPStopEntry_CDP_burial(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[55];
        sqlparams[0] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[1] = new SqlParameter("@Cdpsealid", cdpinsert.Cdpsealid);
        sqlparams[2] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[3] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[4] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[5] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[6] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[44] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[45] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[46] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@challanno", cdpinsert.challannumber);
        sqlparams[49] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[50] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[51] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[52] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[53] = new SqlParameter("@stopclientcodeid", cdpinsert.stopclientcodeId);
        sqlparams[54] = new SqlParameter("@pickupCdpids", cdpinsert._pickupCdpids);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateCDPStopEntry_CDP_burial_csharp", sqlparams).ToString();
    }
    public string UpdateCDPStopEntry(StopEntry cdpinsert)
    {
        SqlParameter[] sqlparams = new SqlParameter[54];
        sqlparams[0] = new SqlParameter("@cdpid", cdpinsert.cdpid);
        sqlparams[1] = new SqlParameter("@Cdpsealid", cdpinsert.Cdpsealid);
        sqlparams[2] = new SqlParameter("@depslipno", cdpinsert.depslipno);
        sqlparams[3] = new SqlParameter("@scratchcardno", cdpinsert.scratchcardno);
        sqlparams[4] = new SqlParameter("@sealno", cdpinsert.sealno);
        sqlparams[5] = new SqlParameter("@pickupdate", cdpinsert.pickupdate);
        sqlparams[6] = new SqlParameter("@branchid", cdpinsert.branchid);
        sqlparams[7] = new SqlParameter("@dsn1000", cdpinsert.dsn1000);
        sqlparams[8] = new SqlParameter("@pcn1000", cdpinsert.pcn1000);
        sqlparams[9] = new SqlParameter("@dsn500", cdpinsert.dsn500);
        sqlparams[10] = new SqlParameter("@pcn500", cdpinsert.pcn500);
        sqlparams[11] = new SqlParameter("@dsn100", cdpinsert.dsn100);
        sqlparams[12] = new SqlParameter("@pcn100", cdpinsert.pcn100);
        sqlparams[13] = new SqlParameter("@dsn50", cdpinsert.dsn50);
        sqlparams[14] = new SqlParameter("@pcn50", cdpinsert.pcn50);
        sqlparams[15] = new SqlParameter("@dsn20", cdpinsert.dsn20);
        sqlparams[16] = new SqlParameter("@pcn20", cdpinsert.pcn20);
        sqlparams[17] = new SqlParameter("@dsn10", cdpinsert.dsn10);
        sqlparams[18] = new SqlParameter("@pcn10", cdpinsert.pcn10);
        sqlparams[19] = new SqlParameter("@dsn5", cdpinsert.dsn5);
        sqlparams[20] = new SqlParameter("@pcn5", cdpinsert.pcn5);
        sqlparams[21] = new SqlParameter("@dsn2", cdpinsert.dsn2);
        sqlparams[22] = new SqlParameter("@pcn2", cdpinsert.pcn2);
        sqlparams[23] = new SqlParameter("@dsn1", cdpinsert.dsn1);
        sqlparams[24] = new SqlParameter("@pcn1", cdpinsert.pcn1);
        sqlparams[25] = new SqlParameter("@dsc5", cdpinsert.dsc5);
        sqlparams[26] = new SqlParameter("@pcc5", cdpinsert.pcc5);
        sqlparams[27] = new SqlParameter("@dsc2", cdpinsert.dsc2);
        sqlparams[28] = new SqlParameter("@pcc2", cdpinsert.pcc2);
        sqlparams[29] = new SqlParameter("@dsc1", cdpinsert.dsc1);
        sqlparams[30] = new SqlParameter("@pcc1", cdpinsert.pcc1);
        sqlparams[31] = new SqlParameter("@dsc50", cdpinsert.dsc50);
        sqlparams[32] = new SqlParameter("@pcc50", cdpinsert.pcc50);
        sqlparams[33] = new SqlParameter("@dsc25", cdpinsert.dsc25);
        sqlparams[34] = new SqlParameter("@pcc25", cdpinsert.pcc25);
        sqlparams[35] = new SqlParameter("@dsc020", cdpinsert.dsc020);
        sqlparams[36] = new SqlParameter("@pcc020", cdpinsert.pcc020);
        sqlparams[37] = new SqlParameter("@dsc010", cdpinsert.dsc010);
        sqlparams[38] = new SqlParameter("@pcc010", cdpinsert.pcc010);
        sqlparams[39] = new SqlParameter("@dsc05", cdpinsert.dsc05);
        sqlparams[40] = new SqlParameter("@pcc05", cdpinsert.pcc05);
        sqlparams[41] = new SqlParameter("@dsc01", cdpinsert.dsc01);
        sqlparams[42] = new SqlParameter("@pcc01", cdpinsert.pcc01);
        sqlparams[43] = new SqlParameter("@dsc10", cdpinsert.dsc10);
        sqlparams[44] = new SqlParameter("@pcc10", cdpinsert.pcc10);
        sqlparams[45] = new SqlParameter("@addedby", cdpinsert.addedby);
        sqlparams[46] = new SqlParameter("@remarks", cdpinsert.remarks);
        sqlparams[47] = new SqlParameter("@currencyid", cdpinsert.currencyid);
        sqlparams[48] = new SqlParameter("@challanno", cdpinsert.challannumber);
        sqlparams[49] = new SqlParameter("@servicetypeid", cdpinsert.servicetypeid);
        sqlparams[50] = new SqlParameter("@uniquecode", cdpinsert.uniquecode);
        sqlparams[51] = new SqlParameter("@burialaccountid", cdpinsert.burialaccountid);
        sqlparams[52] = new SqlParameter("@burialbankbranchid", cdpinsert.burialbankbranchid);
        sqlparams[53] = new SqlParameter("@stopclientcodeid", cdpinsert.stopclientcodeId);
        //sqlparams[54] = new SqlParameter("@subcustcodeid", cdpinsert.subcustcodeid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_UpdateCDPStopEntry_CDP_CSharp", sqlparams).ToString();
    }
    public Int32 ConvertprovisionaltoActual(long headerid , int convertedby)
    {

        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@headerid", headerid);
        sqlparams[1] = new SqlParameter("@ConvertedBy", convertedby);

        return Convert.ToInt32(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_CONVERT_PROVISIONAL_TO_ACTUAL", sqlparams));
    }
    public Int32 UpdateBurialToCustomer(BurialToCustomer_Header_Detail burialtocustdetail, DataTable dtdetail)
    {

        SqlParameter[] sqlparams = new SqlParameter[12];
        sqlparams[0] = new SqlParameter("@headerid", burialtocustdetail.headerid);
        sqlparams[1] = new SqlParameter("@billtocustomerid", burialtocustdetail.billtocustomerid);
        sqlparams[2] = new SqlParameter("@pickupamt_depslip", burialtocustdetail.pickupamt_depslip);
        sqlparams[3] = new SqlParameter("@pickupamount_phy", burialtocustdetail.pickupamount_phy);
        sqlparams[4] = new SqlParameter("@burialamount", burialtocustdetail.burialamount);
        sqlparams[5] = new SqlParameter("@burialdate", burialtocustdetail.burialdate);
        sqlparams[6] = new SqlParameter("@diff", burialtocustdetail.diff);
        sqlparams[7] = new SqlParameter("@reasonid", burialtocustdetail.reasonid);
        sqlparams[8] = new SqlParameter("@remarks", burialtocustdetail.remarks);
        sqlparams[9] = new SqlParameter("@addedby", burialtocustdetail.addedby);
        sqlparams[10] = new SqlParameter("@burialtocustomerdetail", dtdetail);
        sqlparams[11] = new SqlParameter("@TotalDepositedAmount", burialtocustdetail.TotalDepositedAmount);
        return Convert.ToInt32(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "sp_UpdateBurialToCustomer", sqlparams));
    }
    public int InsertBurialFile(T_BurialFileUploaded objburialfile)
    {
        SqlParameter[] sqlparams = new SqlParameter[9];
        //sqlparams[0] = new SqlParameter("@branchid", burialtocustdetail.branchids);
        sqlparams[0] = new SqlParameter("@headerid", objburialfile.headerid);
        sqlparams[1] = new SqlParameter("@OriginalFileName", objburialfile.OriginalFileName);
        sqlparams[2] = new SqlParameter("@BurialFileName", objburialfile.BurialFileName);
        sqlparams[3] = new SqlParameter("@PhysicalPath", objburialfile.PhysicalPath);
        sqlparams[4] = new SqlParameter("@virtualPath", objburialfile.virtualpath);
        sqlparams[5] = new SqlParameter("@uploadedBy", objburialfile.uploadedby);
        sqlparams[6] = new SqlParameter("@staticip", objburialfile.staticip);
        sqlparams[7] = new SqlParameter("@localip", objburialfile.localip);
        return Convert.ToInt32(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InserBurialFile", sqlparams));
    
    }

    public Int64 InsertProvisionalBurialToCustomer(BurialToCustomer_Header_Detail burialtocustdetail, DataTable dtdetail,bool isprov)
    {
        
        SqlParameter[] sqlparams = new SqlParameter[11];
        //sqlparams[0] = new SqlParameter("@branchid", burialtocustdetail.branchids);
        sqlparams[0] = new SqlParameter("@billtocustomerid", burialtocustdetail.billtocustomerid);
        sqlparams[1] = new SqlParameter("@pickupamt_depslip", burialtocustdetail.pickupamt_depslip);
        sqlparams[2] = new SqlParameter("@pickupamount_phy", burialtocustdetail.pickupamount_phy);
        sqlparams[3] = new SqlParameter("@burialamount", burialtocustdetail.burialamount);
        sqlparams[4] = new SqlParameter("@burialdate", burialtocustdetail.burialdate );
        sqlparams[5] = new SqlParameter("@diff", burialtocustdetail.diff);
        sqlparams[6] = new SqlParameter("@reasonid", burialtocustdetail.reasonid);
        sqlparams[7] = new SqlParameter("@remarks", burialtocustdetail.remarks);
        sqlparams[8] = new SqlParameter("@addedby", burialtocustdetail.addedby);
        sqlparams[9] = new SqlParameter("@burialtocustomerdetail", dtdetail );
        sqlparams[10] = new SqlParameter("@IsProvisional", isprov);


        return Convert.ToInt64(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertProvisionalBurialToCustomer", sqlparams));
    }
    public Int64  InsertBurialToCustomer(BurialToCustomer_Header_Detail burialtocustdetail,DataTable dtdetail)
    {
        
        SqlParameter[] sqlparams = new SqlParameter[11];
        //sqlparams[0] = new SqlParameter("@branchid", burialtocustdetail.branchids);
        sqlparams[0] = new SqlParameter("@billtocustomerid", burialtocustdetail.billtocustomerid);
        sqlparams[1] = new SqlParameter("@pickupamt_depslip", burialtocustdetail.pickupamt_depslip);
        sqlparams[2] = new SqlParameter("@pickupamount_phy", burialtocustdetail.pickupamount_phy);
        sqlparams[3] = new SqlParameter("@burialamount", burialtocustdetail.burialamount);
        sqlparams[4] = new SqlParameter("@burialdate", burialtocustdetail.burialdate );
        sqlparams[5] = new SqlParameter("@diff", burialtocustdetail.diff);
        sqlparams[6] = new SqlParameter("@reasonid", burialtocustdetail.reasonid);
        sqlparams[7] = new SqlParameter("@remarks", burialtocustdetail.remarks);
        sqlparams[8] = new SqlParameter("@addedby", burialtocustdetail.addedby);
        sqlparams[9] = new SqlParameter("@burialtocustomerdetail", dtdetail );
        sqlparams[10] = new SqlParameter("@TotalDepositedAmount", burialtocustdetail.TotalDepositedAmount);

        return Convert.ToInt64(BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertBurialToCustomer", sqlparams));
    }

 //Added By Aslam for OTP Resend on 02-09-2016
    public DataSet GetDailyRoute_ByBranchId(DateTime date, int branchid)
    {
        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@date", date);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetRoute_ByBrId", sqlparams);
    }

    public DataSet GetbilltoCust_ByRoute(DateTime date, int branchid,int RouteId)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        
        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@date", date);
        sqlparams[2] = new SqlParameter("@RouteId", RouteId);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetbillToCust_byRoute", sqlparams);
    }

    public DataSet GetServiceCust_ByRoute(DateTime date, int branchid, int billToCust, int RouteId)
    {
        SqlParameter[] sqlparams = new SqlParameter[4];

        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@date", date);
        sqlparams[2] = new SqlParameter("@BillTOCust", billToCust);
        sqlparams[3] = new SqlParameter("@RouteId", RouteId);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetServiceToCust_byRoute", sqlparams);
    }

    public DataSet GetOTPDetail_Parent(DateTime date, int branchid, int billToCust, int RouteId, int ServiceCust, string StopName)
    {
        SqlParameter[] sqlparams = new SqlParameter[6];

        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@date", date);
        sqlparams[2] = new SqlParameter("@BillTOCust", billToCust);
        sqlparams[3] = new SqlParameter("@RouteId", RouteId);
        sqlparams[4] = new SqlParameter("@CutomerId", ServiceCust);
        sqlparams[5] = new SqlParameter("@StopName", StopName);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetOTPDetails_Parent", sqlparams);
    }

    public DataSet GetOTPDetail_Child(string dailyrunstopid ,DateTime date, int branchid, int billToCust, int RouteId, int ServiceCust, string StopName)
    {
        SqlParameter[] sqlparams = new SqlParameter[7];
        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[1] = new SqlParameter("@branchid", branchid);
        sqlparams[2] = new SqlParameter("@date", date);
        sqlparams[3] = new SqlParameter("@BillTOCust", billToCust);
        sqlparams[4] = new SqlParameter("@RouteId", RouteId);
        sqlparams[5] = new SqlParameter("@CutomerId", ServiceCust);
        sqlparams[6] = new SqlParameter("@StopName", StopName);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetOTPDetails", sqlparams);
    }

    public DataSet GetOTPViewDetail(string dailyrunstopid,DateTime date, string MobileNo,string StopName)
    {
        SqlParameter[] sqlparams = new SqlParameter[4];

        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[1] = new SqlParameter("@date", date);
        sqlparams[2] = new SqlParameter("@MobileNo", MobileNo);
        sqlparams[3] = new SqlParameter("@StopName", StopName);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetOTPDetailsView", sqlparams);
    }

    public DataSet GetOTPViewDetail_Parent(string dailyrunstopid,DateTime date, string StopName)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];

        sqlparams[0] = new SqlParameter("@dailyrunstopid", dailyrunstopid);
        sqlparams[1] = new SqlParameter("@date", date);
        sqlparams[2] = new SqlParameter("@StopName", StopName);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Sp_GetOTPDetailsView_Parent", sqlparams);
    }

    public int InsertSendOTPSMS(string StopName, DateTime RunDate)
    {
        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@StopName", StopName);
        sqlparams[1] = new SqlParameter("@RunDate", RunDate);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings["connectionString"], CommandType.StoredProcedure, "Sp_SendOTPSMS", sqlparams);
    }

    public int InsertSendOTPEmail(string StopName)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@StopName", StopName);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings["connectionString"], CommandType.StoredProcedure, "Sp_SendOTPEmail", sqlparams);
    }

    public int InsertSendOTPSMS_MobileNo(string StopName,string MobileNo, DateTime RunDate)
    {
        SqlParameter[] sqlparams = new SqlParameter[3];
        sqlparams[0] = new SqlParameter("@StopName", StopName);
        sqlparams[1] = new SqlParameter("@MobileNo", MobileNo);
        sqlparams[2] = new SqlParameter("@RunDate", RunDate);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings["connectionString"], CommandType.StoredProcedure, "Sp_SendOTPSMS_MobileNo", sqlparams);
    }

    public int InsertSendOTPEmail_EmailID(string StopName, string EmailId)
    {
        SqlParameter[] sqlparams = new SqlParameter[2];
        sqlparams[0] = new SqlParameter("@StopName", StopName);
        sqlparams[1] = new SqlParameter("@EmailId", EmailId);
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings["connectionString"], CommandType.StoredProcedure, "Sp_SendOTPEmail_EmailId", sqlparams);
    }
    //Added By Aslam for OTP Resend on 02-09-2016


     public string InsertCDPCashProcessing( int cdpsealid,int pcn1000, int pcn500,int pcn100, int pcn50,int pcn20,int pcn10,int pcn5, int pcn2,int pcn1,
 int pcc5, int pcc2,int pcc1,int pcc50,int pcc25, int pcc010, int pcc05, int pcc01,int pcc020,int pcc10
       ,int  physicalcash,int COUNTERFEIT_N_1000,int COUNTERFEIT_N_500,int COUNTERFEIT_N_100,int COUNTERFEIT_N_50,int COUNTERFEIT_N_20,int COUNTERFEIT_N_10, 
        int COUNTERFEIT_N_5,int COUNTERFEIT_N_2,int COUNTERFEIT_N_1, int COUNTERFEIT_C_10, int COUNTERFEIT_C_5,int COUNTERFEIT_C_2,int COUNTERFEIT_C_1,
        int COUNTERFEIT_C_50,int COUNTERFEIT_C_25,int COUNTERFEIT_C_010,int COUNTERFEIT_C_05,int COUNTERFEIT_C_01,
       int COUNTERFEIT_C_020,int MUTILATED_N_1000,int MUTILATED_N_500,int MUTILATED_N_100,int MUTILATED_N_50,int MUTILATED_N_20,int MUTILATED_N_10,
        int MUTILATED_N_5,int MUTILATED_N_2,int MUTILATED_N_1,int MUTILATED_C_10
        ,int MUTILATED_C_5,int MUTILATED_C_2,int MUTILATED_C_1,int MUTILATED_C_50,int MUTILATED_C_25,int MUTILATED_C_010,int MUTILATED_C_05,int MUTILATED_C_01,
        int MUTILATED_C_020, int SHORT_N_1000,int SHORT_N_500,int SHORT_N_100,int SHORT_N_50,int SHORT_N_20,int SHORT_N_10,int SHORT_N_5,int SHORT_N_2,
        int SHORT_N_1,int SHORT_C_10,int SHORT_C_5, int SHORT_C_2,int SHORT_C_1,int SHORT_C_50 ,int SHORT_C_25,int SHORT_C_010,int SHORT_C_05,
        int SHORT_C_01,int SHORT_C_020, int  EXCESS_N_1000, int EXCESS_N_500,int EXCESS_N_100,int EXCESS_N_50,int EXCESS_N_20,int EXCESS_N_10,int EXCESS_N_5,
        int EXCESS_N_2,int EXCESS_N_1, int EXCESS_C_10,int EXCESS_C_5,int EXCESS_C_2,int EXCESS_C_1,int EXCESS_C_50 ,
       int EXCESS_C_25,int EXCESS_C_010,int EXCESS_C_05,int EXCESS_C_01,int EXCESS_C_020, int CASHTYPEID_N_1000, int CASHTYPEID_N_500, int CASHTYPEID_N_100,
        int CASHTYPEID_N_50 ,int CASHTYPEID_N_20,int CASHTYPEID_N_10,int CASHTYPEID_N_5,int CASHTYPEID_N_2,
        int CASHTYPEID_N_1,int CASHTYPEID_C_10, int CASHTYPEID_C_5, int CASHTYPEID_C_2,int CASHTYPEID_C_1,int CASHTYPEID_C_50,int CASHTYPEID_C_25,
        int CASHTYPEID_C_020,int CASHTYPEID_C_010, int CASHTYPEID_C_05, int CASHTYPEID_C_01, int addedby,string cashprocessing_remarks,String camerano,
        String StartDate, String StartTime, int pcn2000, int COUNTERFEIT_N_2000, int MUTILATED_N_2000, int SHORT_N_2000, int EXCESS_N_2000, int CASHTYPEID_N_2000,
        int pcc20Rupee, int COUNTERFEIT_C_20Rupee, int MUTILATED_C_20Rupee, int SHORT_C_20Rupee, int EXCESS_C_20Rupee, int CASHTYPEID_C_20Rupee
        )
    {

        try
        {
            SqlParameter[] sqlparams = new SqlParameter[133];
            sqlparams[0] = new SqlParameter("@cdpsealid", cdpsealid);
            sqlparams[1] = new SqlParameter("@pcn1000 ", pcn1000);
            sqlparams[2] = new SqlParameter("@pcn500", pcn500);
            sqlparams[3] = new SqlParameter("@pcn100", pcn100);
            sqlparams[4] = new SqlParameter("@pcn50", pcn50);
            sqlparams[5] = new SqlParameter("@pcn20", pcn20);
            sqlparams[6] = new SqlParameter("@pcn10", pcn10);
            sqlparams[7] = new SqlParameter("@pcn5", pcn5);
            sqlparams[8] = new SqlParameter("@pcn2", pcn2);
            sqlparams[9] = new SqlParameter("@pcn1", pcn1);
            sqlparams[10] = new SqlParameter("@pcc5", pcc5);
            sqlparams[11] = new SqlParameter("@pcc2", pcc2);
            sqlparams[12] = new SqlParameter("@pcc1 ", pcc1);
            sqlparams[13] = new SqlParameter("@pcc50 ", pcc50);
            sqlparams[14] = new SqlParameter("@pcc25", pcc25);
            sqlparams[15] = new SqlParameter("@pcc010", pcc010);
            sqlparams[16] = new SqlParameter("@pcc05 ", pcc05);
            sqlparams[17] = new SqlParameter("@pcc01 ", pcc01);
            sqlparams[18] = new SqlParameter("@pcc020", pcc020);
            sqlparams[19] = new SqlParameter("@pcc10", pcc10);
            sqlparams[20] = new SqlParameter("@physicalcash", physicalcash);
            sqlparams[21] = new SqlParameter("@COUNTERFEIT_N_1000", COUNTERFEIT_N_1000);
            sqlparams[22] = new SqlParameter("@COUNTERFEIT_N_500 ", COUNTERFEIT_N_500);
            sqlparams[23] = new SqlParameter("@COUNTERFEIT_N_100", COUNTERFEIT_N_100);
            sqlparams[24] = new SqlParameter("@COUNTERFEIT_N_50 ", COUNTERFEIT_N_50);
            sqlparams[25] = new SqlParameter("@COUNTERFEIT_N_20", COUNTERFEIT_N_20);
            sqlparams[26] = new SqlParameter("@COUNTERFEIT_N_10", COUNTERFEIT_N_10);
            sqlparams[27] = new SqlParameter("@COUNTERFEIT_N_5 ", COUNTERFEIT_N_5);
            sqlparams[28] = new SqlParameter("@COUNTERFEIT_N_2 ", COUNTERFEIT_N_2);
            sqlparams[29] = new SqlParameter("@COUNTERFEIT_N_1 ", COUNTERFEIT_N_1);
            sqlparams[30] = new SqlParameter("@COUNTERFEIT_C_10 ", COUNTERFEIT_C_10);
            sqlparams[31] = new SqlParameter("@COUNTERFEIT_C_5 ", COUNTERFEIT_C_5);
            sqlparams[32] = new SqlParameter("@COUNTERFEIT_C_2 ", COUNTERFEIT_C_2);
            sqlparams[33] = new SqlParameter("@COUNTERFEIT_C_1 ", COUNTERFEIT_C_1);
            sqlparams[34] = new SqlParameter("@COUNTERFEIT_C_50 ", COUNTERFEIT_C_50);
            sqlparams[35] = new SqlParameter("@COUNTERFEIT_C_25 ", COUNTERFEIT_C_25);


            sqlparams[36] = new SqlParameter("@COUNTERFEIT_C_010", COUNTERFEIT_C_010);
            sqlparams[37] = new SqlParameter("@COUNTERFEIT_C_05", COUNTERFEIT_C_05);
            sqlparams[38] = new SqlParameter("@COUNTERFEIT_C_01", COUNTERFEIT_C_01);
            sqlparams[39] = new SqlParameter("@COUNTERFEIT_C_020", COUNTERFEIT_C_020);
            sqlparams[40] = new SqlParameter("@MUTILATED_N_1000", MUTILATED_N_1000);
            sqlparams[41] = new SqlParameter("@MUTILATED_N_500", MUTILATED_N_500);
            sqlparams[42] = new SqlParameter("@MUTILATED_N_100 ", MUTILATED_N_100);
            sqlparams[43] = new SqlParameter("@MUTILATED_N_50  ", MUTILATED_N_50);
            sqlparams[44] = new SqlParameter("@MUTILATED_N_20  ", MUTILATED_N_20);
            sqlparams[45] = new SqlParameter("@MUTILATED_N_10", MUTILATED_N_10);
            sqlparams[46] = new SqlParameter("@MUTILATED_N_5 ", MUTILATED_N_5);
            sqlparams[47] = new SqlParameter("@MUTILATED_N_2", MUTILATED_N_2);
            sqlparams[48] = new SqlParameter("@MUTILATED_N_1 ", MUTILATED_N_1);
            sqlparams[49] = new SqlParameter("@MUTILATED_C_10", MUTILATED_C_10);
            sqlparams[50] = new SqlParameter("@MUTILATED_C_5 ", MUTILATED_C_5);
            sqlparams[51] = new SqlParameter("@MUTILATED_C_2 ", MUTILATED_C_2);
            sqlparams[52] = new SqlParameter("@MUTILATED_C_1 ", MUTILATED_C_1);
            sqlparams[53] = new SqlParameter("@MUTILATED_C_50 ", MUTILATED_C_50);
            sqlparams[54] = new SqlParameter("@MUTILATED_C_25 ", MUTILATED_C_25);
            sqlparams[55] = new SqlParameter("@MUTILATED_C_010", MUTILATED_C_010);
            sqlparams[56] = new SqlParameter("@MUTILATED_C_05 ", MUTILATED_C_05);
            sqlparams[57] = new SqlParameter("@MUTILATED_C_01 ", MUTILATED_C_01);
            sqlparams[58] = new SqlParameter("@MUTILATED_C_020", MUTILATED_C_020);
            sqlparams[59] = new SqlParameter("@SHORT_N_1000", SHORT_N_1000);
            sqlparams[60] = new SqlParameter("@SHORT_N_500", SHORT_N_500);
            sqlparams[61] = new SqlParameter("@SHORT_N_100", SHORT_N_100);
            sqlparams[62] = new SqlParameter("@SHORT_N_50 ", SHORT_N_50);
            sqlparams[63] = new SqlParameter("@SHORT_N_20 ", SHORT_N_20);
            sqlparams[64] = new SqlParameter("@SHORT_N_10", SHORT_N_10);
            sqlparams[65] = new SqlParameter("@SHORT_N_5 ", SHORT_N_5);
            sqlparams[66] = new SqlParameter("@SHORT_N_2", SHORT_N_2);
            sqlparams[67] = new SqlParameter("@SHORT_N_1", SHORT_N_1);
            sqlparams[68] = new SqlParameter("@SHORT_C_10", SHORT_C_10);
            sqlparams[69] = new SqlParameter("@SHORT_C_5 ", SHORT_C_5);
            sqlparams[70] = new SqlParameter("@SHORT_C_2 ", SHORT_C_2);
            sqlparams[71] = new SqlParameter("@SHORT_C_1 ", SHORT_C_1);
            sqlparams[72] = new SqlParameter("@SHORT_C_50", SHORT_C_50);
            sqlparams[73] = new SqlParameter("@SHORT_C_25 ", SHORT_C_25);
            sqlparams[74] = new SqlParameter("@SHORT_C_010 ", SHORT_C_010);
            sqlparams[75] = new SqlParameter("@SHORT_C_05 ", SHORT_C_05);
            sqlparams[76] = new SqlParameter("@SHORT_C_01 ", SHORT_C_01);
            sqlparams[77] = new SqlParameter("@SHORT_C_020 ", SHORT_C_020);
            sqlparams[78] = new SqlParameter("@EXCESS_N_1000", EXCESS_N_1000);
            sqlparams[79] = new SqlParameter("@EXCESS_N_500", EXCESS_N_500);
            sqlparams[80] = new SqlParameter("@EXCESS_N_100", EXCESS_N_100);
            sqlparams[81] = new SqlParameter("@EXCESS_N_50 ", EXCESS_N_50);
            sqlparams[82] = new SqlParameter("@EXCESS_N_20 ", EXCESS_N_20);
            sqlparams[83] = new SqlParameter("@EXCESS_N_10 ", EXCESS_N_10);
            sqlparams[84] = new SqlParameter("@EXCESS_N_5  ", EXCESS_N_5);
            sqlparams[85] = new SqlParameter("@EXCESS_N_2 ", EXCESS_N_2);
            sqlparams[86] = new SqlParameter("@EXCESS_N_1 ", EXCESS_N_1);
            sqlparams[87] = new SqlParameter("@EXCESS_C_10 ", EXCESS_C_10);
            sqlparams[88] = new SqlParameter("@EXCESS_C_5", EXCESS_C_5);
            sqlparams[89] = new SqlParameter("@EXCESS_C_2 ", EXCESS_C_2);
            sqlparams[90] = new SqlParameter("@EXCESS_C_1 ", EXCESS_C_1);
            sqlparams[91] = new SqlParameter("@EXCESS_C_50 ", EXCESS_C_50);
            sqlparams[92] = new SqlParameter("@EXCESS_C_25", EXCESS_C_25);
            sqlparams[93] = new SqlParameter("@EXCESS_C_010", EXCESS_C_010);
            sqlparams[94] = new SqlParameter("@EXCESS_C_05", EXCESS_C_05);
            sqlparams[95] = new SqlParameter("@EXCESS_C_01 ", EXCESS_C_01);
            sqlparams[96] = new SqlParameter("@EXCESS_C_020", EXCESS_C_020);
            sqlparams[97] = new SqlParameter("@addedby ", addedby);
            sqlparams[98] = new SqlParameter("@camerano", camerano);
            sqlparams[99] = new SqlParameter("@cashprocessing_remarks", cashprocessing_remarks);
            sqlparams[100] = new SqlParameter("@CASHTYPEID_N_1000", CASHTYPEID_N_1000);
            sqlparams[101] = new SqlParameter("@CASHTYPEID_N_500", CASHTYPEID_N_500);
            sqlparams[102] = new SqlParameter("@CASHTYPEID_N_100", CASHTYPEID_N_100);
            sqlparams[103] = new SqlParameter("@CASHTYPEID_N_50 ", CASHTYPEID_N_50);
            sqlparams[104] = new SqlParameter("@CASHTYPEID_N_20", CASHTYPEID_N_20);
            sqlparams[105] = new SqlParameter("@CASHTYPEID_N_10", CASHTYPEID_N_10);
            sqlparams[106] = new SqlParameter("@CASHTYPEID_N_5", CASHTYPEID_N_5);
            sqlparams[107] = new SqlParameter("@CASHTYPEID_N_2", CASHTYPEID_N_2);
            sqlparams[108] = new SqlParameter("@CASHTYPEID_N_1", CASHTYPEID_N_1);
            sqlparams[109] = new SqlParameter("@CASHTYPEID_C_10", CASHTYPEID_C_10);
            sqlparams[110] = new SqlParameter("@CASHTYPEID_C_5", CASHTYPEID_C_5);
            sqlparams[111] = new SqlParameter("@CASHTYPEID_C_2", CASHTYPEID_C_2);
            sqlparams[112] = new SqlParameter("@CASHTYPEID_C_1", CASHTYPEID_C_1);
            sqlparams[113] = new SqlParameter("@CASHTYPEID_C_50", CASHTYPEID_C_50);
            sqlparams[114] = new SqlParameter("@CASHTYPEID_C_25", CASHTYPEID_C_25);
            sqlparams[115] = new SqlParameter("@CASHTYPEID_C_020", CASHTYPEID_C_020);
            sqlparams[116] = new SqlParameter("@CASHTYPEID_C_010 ", CASHTYPEID_C_010);
            sqlparams[117] = new SqlParameter("@CASHTYPEID_C_05", CASHTYPEID_C_05);
            sqlparams[118] = new SqlParameter("@CASHTYPEID_C_01", CASHTYPEID_C_01);
            sqlparams[119] = new SqlParameter("@StartDate", StartDate);
            sqlparams[120] = new SqlParameter("@StartTime", StartTime);
            sqlparams[121] = new SqlParameter("@pcn2000", pcn2000);
            sqlparams[122] = new SqlParameter("@COUNTERFEIT_N_2000", COUNTERFEIT_N_2000);
            sqlparams[123] = new SqlParameter("@MUTILATED_N_2000", MUTILATED_N_2000);
            sqlparams[124] = new SqlParameter("@SHORT_N_2000 ", SHORT_N_2000);
            sqlparams[125] = new SqlParameter("@EXCESS_N_2000", EXCESS_N_2000);
            sqlparams[126] = new SqlParameter("@CASHTYPEID_N_2000", CASHTYPEID_N_2000);
            sqlparams[127] = new SqlParameter("@pcc20Rupee", pcc20Rupee);
            sqlparams[128] = new SqlParameter("@COUNTERFEIT_C_20Rupee", COUNTERFEIT_C_20Rupee);
            sqlparams[129] = new SqlParameter("@MUTILATED_C_20Rupee", MUTILATED_C_20Rupee);
            sqlparams[130] = new SqlParameter("@SHORT_C_20Rupee", SHORT_C_20Rupee);
            sqlparams[131] = new SqlParameter("@EXCESS_C_20Rupee", EXCESS_C_20Rupee);
            sqlparams[132] = new SqlParameter("@CASHTYPEID_C_20Rupee", CASHTYPEID_C_20Rupee);



           // return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(con, CommandType.StoredProcedure, "SP_InsertCashProcessingInfo", sqlparams).ToString();
            return (BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "SP_InsertCashProcessingInfo", sqlparams)).ToString();

           // return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings["connectionString"], CommandType.StoredProcedure, "SP_InsertCashProcessingInfo", sqlparams).ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        }

    public string UpdateCDPCashProcessing(int cdpsealid, int pcn1000, int pcn500, int pcn100, int pcn50, int pcn20, int pcn10, int pcn5, int pcn2, int pcn1,
int pcc5, int pcc2, int pcc1, int pcc50, int pcc25, int pcc010, int pcc05, int pcc01, int pcc020, int pcc10
      , int physicalcash, int COUNTERFEIT_N_1000, int COUNTERFEIT_N_500, int COUNTERFEIT_N_100, int COUNTERFEIT_N_50, int COUNTERFEIT_N_20, int COUNTERFEIT_N_10,
       int COUNTERFEIT_N_5, int COUNTERFEIT_N_2, int COUNTERFEIT_N_1, int COUNTERFEIT_C_10, int COUNTERFEIT_C_5, int COUNTERFEIT_C_2, int COUNTERFEIT_C_1,
       int COUNTERFEIT_C_50, int COUNTERFEIT_C_25, int COUNTERFEIT_C_010, int COUNTERFEIT_C_05, int COUNTERFEIT_C_01,
      int COUNTERFEIT_C_020, int MUTILATED_N_1000, int MUTILATED_N_500, int MUTILATED_N_100, int MUTILATED_N_50, int MUTILATED_N_20, int MUTILATED_N_10,
       int MUTILATED_N_5, int MUTILATED_N_2, int MUTILATED_N_1, int MUTILATED_C_10
       , int MUTILATED_C_5, int MUTILATED_C_2, int MUTILATED_C_1, int MUTILATED_C_50, int MUTILATED_C_25, int MUTILATED_C_010, int MUTILATED_C_05, int MUTILATED_C_01,
       int MUTILATED_C_020, int SHORT_N_1000, int SHORT_N_500, int SHORT_N_100, int SHORT_N_50, int SHORT_N_20, int SHORT_N_10, int SHORT_N_5, int SHORT_N_2,
       int SHORT_N_1, int SHORT_C_10, int SHORT_C_5, int SHORT_C_2, int SHORT_C_1, int SHORT_C_50, int SHORT_C_25, int SHORT_C_010, int SHORT_C_05,
       int SHORT_C_01, int SHORT_C_020, int EXCESS_N_1000, int EXCESS_N_500, int EXCESS_N_100, int EXCESS_N_50, int EXCESS_N_20, int EXCESS_N_10, int EXCESS_N_5,
       int EXCESS_N_2, int EXCESS_N_1, int EXCESS_C_10, int EXCESS_C_5, int EXCESS_C_2, int EXCESS_C_1, int EXCESS_C_50,
      int EXCESS_C_25, int EXCESS_C_010, int EXCESS_C_05, int EXCESS_C_01, int EXCESS_C_020, int CASHTYPEID_N_1000, int CASHTYPEID_N_500, int CASHTYPEID_N_100,
       int CASHTYPEID_N_50, int CASHTYPEID_N_20, int CASHTYPEID_N_10, int CASHTYPEID_N_5, int CASHTYPEID_N_2,
       int CASHTYPEID_N_1, int CASHTYPEID_C_10, int CASHTYPEID_C_5, int CASHTYPEID_C_2, int CASHTYPEID_C_1, int CASHTYPEID_C_50, int CASHTYPEID_C_25,
       int CASHTYPEID_C_020, int CASHTYPEID_C_010, int CASHTYPEID_C_05, int CASHTYPEID_C_01, int addedby, string cashprocessing_remarks, String camerano,
        String StartDate, String StartTime,int pcn2000, int COUNTERFEIT_N_2000, int MUTILATED_N_2000, int SHORT_N_2000, int EXCESS_N_2000, int CASHTYPEID_N_2000)
    {
         
        try
        {
            SqlParameter[] sqlparams = new SqlParameter[127];
            sqlparams[0] = new SqlParameter("@cdpsealid", cdpsealid);
            sqlparams[1] = new SqlParameter("@pcn1000 ", pcn1000);
            sqlparams[2] = new SqlParameter("@pcn500", pcn500);
            sqlparams[3] = new SqlParameter("@pcn100", pcn100);
            sqlparams[4] = new SqlParameter("@pcn50", pcn50);
            sqlparams[5] = new SqlParameter("@pcn20", pcn20);
            sqlparams[6] = new SqlParameter("@pcn10", pcn10);
            sqlparams[7] = new SqlParameter("@pcn5", pcn5);
            sqlparams[8] = new SqlParameter("@pcn2", pcn2);
            sqlparams[9] = new SqlParameter("@pcn1", pcn1);
            sqlparams[10] = new SqlParameter("@pcc5", pcc5);
            sqlparams[11] = new SqlParameter("@pcc2", pcc2);
            sqlparams[12] = new SqlParameter("@pcc1 ", pcc1);
            sqlparams[13] = new SqlParameter("@pcc50 ", pcc50);
            sqlparams[14] = new SqlParameter("@pcc25", pcc25);
            sqlparams[15] = new SqlParameter("@pcc010", pcc010);
            sqlparams[16] = new SqlParameter("@pcc05 ", pcc05);
            sqlparams[17] = new SqlParameter("@pcc01 ", pcc01);
            sqlparams[18] = new SqlParameter("@pcc020", pcc020);
            sqlparams[19] = new SqlParameter("@pcc10", pcc10);
            sqlparams[20] = new SqlParameter("@physicalcash", physicalcash);
            sqlparams[21] = new SqlParameter("@COUNTERFEIT_N_1000", COUNTERFEIT_N_1000);
            sqlparams[22] = new SqlParameter("@COUNTERFEIT_N_500 ", COUNTERFEIT_N_500);
            sqlparams[23] = new SqlParameter("@COUNTERFEIT_N_100", COUNTERFEIT_N_100);
            sqlparams[24] = new SqlParameter("@COUNTERFEIT_N_50 ", COUNTERFEIT_N_50);
            sqlparams[25] = new SqlParameter("@COUNTERFEIT_N_20", COUNTERFEIT_N_20);
            sqlparams[26] = new SqlParameter("@COUNTERFEIT_N_10", COUNTERFEIT_N_10);
            sqlparams[27] = new SqlParameter("@COUNTERFEIT_N_5 ", COUNTERFEIT_N_5);
            sqlparams[28] = new SqlParameter("@COUNTERFEIT_N_2 ", COUNTERFEIT_N_2);
            sqlparams[29] = new SqlParameter("@COUNTERFEIT_N_1 ", COUNTERFEIT_N_1);
            sqlparams[30] = new SqlParameter("@COUNTERFEIT_C_10 ", COUNTERFEIT_C_10);
            sqlparams[31] = new SqlParameter("@COUNTERFEIT_C_5 ", COUNTERFEIT_C_5);
            sqlparams[32] = new SqlParameter("@COUNTERFEIT_C_2 ", COUNTERFEIT_C_2);
            sqlparams[33] = new SqlParameter("@COUNTERFEIT_C_1 ", COUNTERFEIT_C_1);
            sqlparams[34] = new SqlParameter("@COUNTERFEIT_C_50 ", COUNTERFEIT_C_50);
            sqlparams[35] = new SqlParameter("@COUNTERFEIT_C_25 ", COUNTERFEIT_C_25);

            sqlparams[36] = new SqlParameter("@COUNTERFEIT_C_010", COUNTERFEIT_C_010);
            sqlparams[37] = new SqlParameter("@COUNTERFEIT_C_05", COUNTERFEIT_C_05);
            sqlparams[38] = new SqlParameter("@COUNTERFEIT_C_01", COUNTERFEIT_C_01);
            sqlparams[39] = new SqlParameter("@COUNTERFEIT_C_020", COUNTERFEIT_C_020);
            sqlparams[40] = new SqlParameter("@MUTILATED_N_1000", MUTILATED_N_1000);
            sqlparams[41] = new SqlParameter("@MUTILATED_N_500", MUTILATED_N_500);
            sqlparams[42] = new SqlParameter("@MUTILATED_N_100 ", MUTILATED_N_100);
            sqlparams[43] = new SqlParameter("@MUTILATED_N_50  ", MUTILATED_N_50);
            sqlparams[44] = new SqlParameter("@MUTILATED_N_20  ", MUTILATED_N_20);
            sqlparams[45] = new SqlParameter("@MUTILATED_N_10", MUTILATED_N_10);
            sqlparams[46] = new SqlParameter("@MUTILATED_N_5 ", MUTILATED_N_5);
            sqlparams[47] = new SqlParameter("@MUTILATED_N_2", MUTILATED_N_2);
            sqlparams[48] = new SqlParameter("@MUTILATED_N_1 ", MUTILATED_N_1);
            sqlparams[49] = new SqlParameter("@MUTILATED_C_10", MUTILATED_C_10);
            sqlparams[50] = new SqlParameter("@MUTILATED_C_5 ", MUTILATED_C_5);
            sqlparams[51] = new SqlParameter("@MUTILATED_C_2 ", MUTILATED_C_2);
            sqlparams[52] = new SqlParameter("@MUTILATED_C_1 ", MUTILATED_C_1);
            sqlparams[53] = new SqlParameter("@MUTILATED_C_50 ", MUTILATED_C_50);
            sqlparams[54] = new SqlParameter("@MUTILATED_C_25 ", MUTILATED_C_25);
            sqlparams[55] = new SqlParameter("@MUTILATED_C_010", MUTILATED_C_010);
            sqlparams[56] = new SqlParameter("@MUTILATED_C_05 ", MUTILATED_C_05);
            sqlparams[57] = new SqlParameter("@MUTILATED_C_01 ", MUTILATED_C_01);
            sqlparams[58] = new SqlParameter("@MUTILATED_C_020", MUTILATED_C_020);
            sqlparams[59] = new SqlParameter("@SHORT_N_1000", SHORT_N_1000);
            sqlparams[60] = new SqlParameter("@SHORT_N_500", SHORT_N_500);
            sqlparams[61] = new SqlParameter("@SHORT_N_100", SHORT_N_100);
            sqlparams[62] = new SqlParameter("@SHORT_N_50 ", SHORT_N_50);
            sqlparams[63] = new SqlParameter("@SHORT_N_20 ", SHORT_N_20);
            sqlparams[64] = new SqlParameter("@SHORT_N_10", SHORT_N_10);
            sqlparams[65] = new SqlParameter("@SHORT_N_5 ", SHORT_N_5);
            sqlparams[66] = new SqlParameter("@SHORT_N_2", SHORT_N_2);
            sqlparams[67] = new SqlParameter("@SHORT_N_1", SHORT_N_1);
            sqlparams[68] = new SqlParameter("@SHORT_C_10", SHORT_C_10);
            sqlparams[69] = new SqlParameter("@SHORT_C_5 ", SHORT_C_5);
            sqlparams[70] = new SqlParameter("@SHORT_C_2 ", SHORT_C_2);
            sqlparams[71] = new SqlParameter("@SHORT_C_1 ", SHORT_C_1);
            sqlparams[72] = new SqlParameter("@SHORT_C_50", SHORT_C_50);
            sqlparams[73] = new SqlParameter("@SHORT_C_25 ", SHORT_C_25);
            sqlparams[74] = new SqlParameter("@SHORT_C_010 ", SHORT_C_010);
            sqlparams[75] = new SqlParameter("@SHORT_C_05 ", SHORT_C_05);
            sqlparams[76] = new SqlParameter("@SHORT_C_01 ", SHORT_C_01);
            sqlparams[77] = new SqlParameter("@SHORT_C_020 ", SHORT_C_020);
            sqlparams[78] = new SqlParameter("@EXCESS_N_1000", EXCESS_N_1000);
            sqlparams[79] = new SqlParameter("@EXCESS_N_500", EXCESS_N_500);
            sqlparams[80] = new SqlParameter("@EXCESS_N_100", EXCESS_N_100);
            sqlparams[81] = new SqlParameter("@EXCESS_N_50 ", EXCESS_N_50);
            sqlparams[82] = new SqlParameter("@EXCESS_N_20 ", EXCESS_N_20);
            sqlparams[83] = new SqlParameter("@EXCESS_N_10 ", EXCESS_N_10);
            sqlparams[84] = new SqlParameter("@EXCESS_N_5  ", EXCESS_N_5);
            sqlparams[85] = new SqlParameter("@EXCESS_N_2 ", EXCESS_N_2);
            sqlparams[86] = new SqlParameter("@EXCESS_N_1 ", EXCESS_N_1);
            sqlparams[87] = new SqlParameter("@EXCESS_C_10 ", EXCESS_C_10);
            sqlparams[88] = new SqlParameter("@EXCESS_C_5", EXCESS_C_5);
            sqlparams[89] = new SqlParameter("@EXCESS_C_2 ", EXCESS_C_2);
            sqlparams[90] = new SqlParameter("@EXCESS_C_1 ", EXCESS_C_1);
            sqlparams[91] = new SqlParameter("@EXCESS_C_50 ", EXCESS_C_50);
            sqlparams[92] = new SqlParameter("@EXCESS_C_25", EXCESS_C_25);
            sqlparams[93] = new SqlParameter("@EXCESS_C_010", EXCESS_C_010);
            sqlparams[94] = new SqlParameter("@EXCESS_C_05", EXCESS_C_05);
            sqlparams[95] = new SqlParameter("@EXCESS_C_01 ", EXCESS_C_01);
            sqlparams[96] = new SqlParameter("@EXCESS_C_020", EXCESS_C_020);
            sqlparams[97] = new SqlParameter("@addedby ", addedby);
            sqlparams[98] = new SqlParameter("@camerano", camerano);
            sqlparams[99] = new SqlParameter("@cashprocessing_remarks", cashprocessing_remarks);
            sqlparams[100] = new SqlParameter("@CASHTYPEID_N_1000", CASHTYPEID_N_1000);
            sqlparams[101] = new SqlParameter("@CASHTYPEID_N_500", CASHTYPEID_N_500);
            sqlparams[102] = new SqlParameter("@CASHTYPEID_N_100", CASHTYPEID_N_100);
            sqlparams[103] = new SqlParameter("@CASHTYPEID_N_50 ", CASHTYPEID_N_50);
            sqlparams[104] = new SqlParameter("@CASHTYPEID_N_20", CASHTYPEID_N_20);
            sqlparams[105] = new SqlParameter("@CASHTYPEID_N_10", CASHTYPEID_N_10);
            sqlparams[106] = new SqlParameter("@CASHTYPEID_N_5", CASHTYPEID_N_5);
            sqlparams[107] = new SqlParameter("@CASHTYPEID_N_2", CASHTYPEID_N_2);
            sqlparams[108] = new SqlParameter("@CASHTYPEID_N_1", CASHTYPEID_N_1);
            sqlparams[109] = new SqlParameter("@CASHTYPEID_C_10", CASHTYPEID_C_10);
            sqlparams[110] = new SqlParameter("@CASHTYPEID_C_5", CASHTYPEID_C_5);
            sqlparams[111] = new SqlParameter("@CASHTYPEID_C_2", CASHTYPEID_C_2);
            sqlparams[112] = new SqlParameter("@CASHTYPEID_C_1", CASHTYPEID_C_1);
            sqlparams[113] = new SqlParameter("@CASHTYPEID_C_50", CASHTYPEID_C_50);
            sqlparams[114] = new SqlParameter("@CASHTYPEID_C_25", CASHTYPEID_C_25);
            sqlparams[115] = new SqlParameter("@CASHTYPEID_C_020", CASHTYPEID_C_020);
            sqlparams[116] = new SqlParameter("@CASHTYPEID_C_010 ", CASHTYPEID_C_010);
            sqlparams[117] = new SqlParameter("@CASHTYPEID_C_05", CASHTYPEID_C_05);
            sqlparams[118] = new SqlParameter("@CASHTYPEID_C_01", CASHTYPEID_C_01);
            sqlparams[119] = new SqlParameter("@StartDate", StartDate);
            sqlparams[120] = new SqlParameter("@StartTime", StartTime);
            sqlparams[121] = new SqlParameter("@pcn2000", pcn2000);
            sqlparams[122] = new SqlParameter("@COUNTERFEIT_N_2000", COUNTERFEIT_N_2000);
            sqlparams[123] = new SqlParameter("@MUTILATED_N_2000", MUTILATED_N_2000);
            sqlparams[124] = new SqlParameter("@SHORT_N_2000 ", SHORT_N_2000);
            sqlparams[125] = new SqlParameter("@EXCESS_N_2000", EXCESS_N_2000);
            sqlparams[126] = new SqlParameter("@CASHTYPEID_N_2000", CASHTYPEID_N_2000);
           
            return (BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "SP_UpdateCashProcessingInfo", sqlparams)).ToString();

            // return BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings["connectionString"], CommandType.StoredProcedure, "SP_InsertCashProcessingInfo", sqlparams).ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataSet GetSealNoForCashProcessing(int branchid, string rundate, string billtocustomer, string customerid, string routeid, string stopname, string depslipno, string scratchcardno, string pickupamount, string sealno, string strBranchIds, string flag,string ccv_nonccv )
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlParameter[] sqlparams = new SqlParameter[14];

        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@pickupdate", Convert.ToDateTime(rundate));
        sqlparams[2] = new SqlParameter("@billtocustomerid", billtocustomer);
        sqlparams[3] = new SqlParameter("@customerid", customerid);
        sqlparams[4] = new SqlParameter("@routeid", routeid);
        sqlparams[5] = new SqlParameter("@stopname", stopname);
        sqlparams[6] = new SqlParameter("@depslipno", depslipno);
        sqlparams[7] = new SqlParameter("@scratchcardno", scratchcardno);
        sqlparams[8] = new SqlParameter("@pickupamount", pickupamount);
        sqlparams[9] = new SqlParameter("@sealno", sealno);
        sqlparams[10] = new SqlParameter("@Branchids", strBranchIds);
        sqlparams[11] = new SqlParameter("@ccv_nonccv", ccv_nonccv);



        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetPendingCDPSealData_CASHPROCESS", sqlparams);


    }
    public DataSet GetSealNoForCashProcessingCompleted(int branchid, string rundate, string billtocustomer, string customerid, string routeid, string stopname, string depslipno, string scratchcardno, string pickupamount, string sealno, string strBranchIds, string flag,string ccv_nonccv)
    {
        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }
        SqlParameter[] sqlparams = new SqlParameter[14];

        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@pickupdate", Convert.ToDateTime(rundate));
        sqlparams[2] = new SqlParameter("@billtocustomerid", billtocustomer);
        sqlparams[3] = new SqlParameter("@customerid", customerid);
        sqlparams[4] = new SqlParameter("@routeid", routeid);
        sqlparams[5] = new SqlParameter("@stopname", stopname);
        sqlparams[6] = new SqlParameter("@depslipno", depslipno);
        sqlparams[7] = new SqlParameter("@scratchcardno", scratchcardno);
        sqlparams[8] = new SqlParameter("@pickupamount", pickupamount);
        sqlparams[9] = new SqlParameter("@sealno", sealno);
        sqlparams[10] = new SqlParameter("@Branchids", strBranchIds);
        sqlparams[11] = new SqlParameter("@ccv_nonccv", ccv_nonccv);


        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetCompletedCDPSealData_CASHPROCESS", sqlparams);


    }


   
    public DataSet GetPickupSealDetail_CashProcessing(int cdpsealid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@cdpsealid", cdpsealid);

        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "SP_GetCDPSealData_CASHPROCESS", sqlparams);

    }


 public DataSet GetsharinhBranch( int branchid)
    {
        SqlParameter[] sqlparams = new SqlParameter[1];

        sqlparams[0] = new SqlParameter("@branchid", branchid);

        DataSet ds;
        return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "sp_cashprocessingsharingBranch", sqlparams);
          

    }






}