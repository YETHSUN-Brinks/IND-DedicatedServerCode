using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Configuration;
//using data;
using System.Web.UI.WebControls;
using System.Data.Common;
using BAIPL.BusinessLogic;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Reflection;
using System.Net.Mail;
using BAIPL.DataAccessLayer;

//StopClientCodeMobileOTP.aspx

public partial class management_cit_StopClientCodeMobileOTP_StopClientCodeMobileOTP : System.Web.UI.Page
{
    public static string Connectionstring
    {
        get
        {
            return ConfigurationManager.ConnectionStrings["connectionString"].ToString();
        }
    }
    public static SqlConnection getConnection()
    {
        return new SqlConnection(Connectionstring);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var constr = ConfigurationManager.AppSettings["connectionString"];

            if (!string.IsNullOrEmpty(Session["UserName"] as string))
            {
                MPBASSMain BassMst = new MPBASSMain();

                string GroupId = Convert.ToString(HttpContext.Current.Session["GroupId"]);

                SqlConnection sqlcon = getConnection();
                lblusername.Text = (string)Session["UserName"];
                 if (sqlcon.State != ConnectionState.Open)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("SP_Authorize", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageName", "StopClientCodeMobileOTP.aspx");
                cmd.Parameters.AddWithValue("@groupid", GroupId);
                cmd.Parameters.Add("@accessid", SqlDbType.BigInt, 64);
                cmd.Parameters["@accessid"].Direction = ParameterDirection.Output;
                cmd.ExecuteNonQuery();

                long RetValue = (long)cmd.Parameters["@accessid"].Value;

                int IsAddAllowed = Convert.ToInt32((RetValue & 2) / (double)2);
                int IsEditAllowed = Convert.ToInt32((RetValue & 4) / (double)4);
                int IsDeleteAllowed = Convert.ToInt32((RetValue & 8) / (double)8);
                int IsApproveAllowed = Convert.ToInt32((RetValue & 16) / (double)16);
                int IsCopyAllowed = Convert.ToInt32((RetValue & 64) / (double)64);


                int IsCheckIn = Convert.ToInt32((RetValue & 536870912) / (double)536870912);
                //int IsAddStopAllowed = Convert.ToInt32((RetValue & 256) / (double)256); //(RetValue And 256) / 256

                Session["IsAddAllowed"] = Convert.ToString(IsAddAllowed);
                Session["IsEditAllowed"] = Convert.ToString(IsEditAllowed);
                Session["IsViewAllowed"] = "1";
                Session["IsDeleteAllowed"] = Convert.ToString(IsDeleteAllowed);
                Session["IsApproveAllowed"] = Convert.ToString(IsApproveAllowed);
                Session["IsCopyAllowed"] = Convert.ToString(IsCopyAllowed);
                // Session["IsCheckIn"] = Convert.ToString(IsCopyAllowed);
                // Session("IsCheckIn") = (RetValue And 536870912) / 536870912

                //Session["IsAddAllowed"] = "1";
                //Session["IsEditAllowed"] = "1";
                //Session["IsViewAllowed"] = "1";
                //Session["IsDeleteAllowed"] = "1";
                //Session["IsApproveAllowed"] = "1";
            }
            else
            {
                Server.Transfer("~/logout.aspx");
            }
            string dailyrunid = Request.QueryString["id"];
        }

    }
    private static OTPAction getPageAction()
    {
        OTPAction otp = new OTPAction();
        otp.IsAddAllowed = Convert.ToInt32(HttpContext.Current.Session["IsAddAllowed"].ToString());
        otp.IsEditAllowed = Convert.ToInt32(HttpContext.Current.Session["IsEditAllowed"].ToString());
        otp.IsViewAllowed = Convert.ToInt32(HttpContext.Current.Session["IsViewAllowed"].ToString());
        otp.IsDeleteAllowed = Convert.ToInt32(HttpContext.Current.Session["IsDeleteAllowed"].ToString());
        otp.IsApproveAllowed = Convert.ToInt32(HttpContext.Current.Session["IsApproveAllowed"].ToString());
        return otp;
    }
    // [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetStopBranchBill(string PageNum, string PageSize)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            AssignMobileBranch mobile = new AssignMobileBranch();
            try
            {
                mobile.BilingCustomerList = BilingCustomerBind();
                mobile.StopBranchList = BranchBind();
                // mobile.stopHeaderClass = BindStopForHeaderList(0, 0, 0, "", PageNum, PageSize);

                mobile.otp = getPageAction();
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(mobile);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
    private static List<BilingCustomer> BilingCustomerBind()
    {
        List<BilingCustomer> ListRoute = new List<BilingCustomer>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "SP_GETCITBillingCustomer";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListRoute = (from DataRow row in dtStatus.Rows
                         select new BilingCustomer()
                         {
                             billtocustomerid = Convert.ToInt32(String.IsNullOrEmpty(row["billtocustomerid"].ToString()) ? "" : row["billtocustomerid"].ToString()),
                             billtocustomer = String.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString()
                         }).ToList();
        }
        return ListRoute;
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string searchStopForHeader_OTP(int branchid, int billtocustomerid, int customerid, string stopname, string PageNum, string PageSize)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            AssignMobileBranch mobile = new AssignMobileBranch();
            //mobile.OTPDataforResendList = BindOTPDataforResendList(stopid, branchid, billtocustomerid, customerid);
            //mobile.NoPickupReasonList = NoPickupReasonBind();
            if (branchid != 0)
            {
                mobile.stopHeaderClass = BindStopForHeaderList(branchid, billtocustomerid, customerid, stopname, PageNum, PageSize);
            }
            mobile.otp = getPageAction();
            return JsonConvert.SerializeObject(mobile);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }


    private static StopForHeaderClass BindStopForHeaderList(int branchid, int billtocustomerid, int customerid, string stopname, string PageNum, string PageSize)
    {
        StopForHeaderClass stopHeader = new StopForHeaderClass();
        List<StopForHeader> ListHeader = new List<StopForHeader>();
        DataSet dsRoute = new DataSet();
        //SqlParameter[] sqlparams = new SqlParameter[0];
        SqlParameter[] sqlparams = new SqlParameter[6];
        sqlparams[0] = new SqlParameter("@branchid", branchid);
        sqlparams[1] = new SqlParameter("@billtocustomerid", billtocustomerid);
        sqlparams[2] = new SqlParameter("@customerid", customerid);
        sqlparams[3] = new SqlParameter("@stopname", stopname);
        sqlparams[4] = new SqlParameter("@pageSize", PageSize);
        sqlparams[5] = new SqlParameter("@pageNumber", PageNum);
        string proc = "usp_GetStopForHeader_OTP";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListHeader = (from DataRow row in dtStatus.Rows
                          select new StopForHeader()
                          {
                              stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                              stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                              stopdesc = String.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                              billtocustomer = String.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                              customername = String.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                              branchname = String.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                              isOTPVerified = Convert.ToInt16(String.IsNullOrEmpty(row["isOTPVerified"].ToString()) ? "" : row["isOTPVerified"].ToString()),
                              isApproved = Convert.ToInt16(String.IsNullOrEmpty(row["isApproved"].ToString()) ? "" : row["isApproved"].ToString())
                          }).ToList();
            if (dsRoute.Tables[1].Rows.Count > 0)
            {
                stopHeader.countAll = Convert.ToInt32(dsRoute.Tables[1].Rows[0][0].ToString());
            }
        }
        stopHeader.StopForHeaderList = ListHeader;
        return stopHeader;
    }

    private static List<StopBranch> BranchBind()
    {
        List<StopBranch> ListBranch = new List<StopBranch>();
        DataSet dsRoute = new DataSet();
        string branch_ids = Convert.ToString(HttpContext.Current.Session["branch_ids"]);
        SqlParameter[] sqlparams = new SqlParameter[1];
        sqlparams[0] = new SqlParameter("@branchids", branch_ids);
        string proc = "usp_GetBranch";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListBranch = (from DataRow row in dtStatus.Rows
                          select new StopBranch()
                          {
                              branchid = Convert.ToInt32(String.IsNullOrEmpty(row["branchid"].ToString()) ? "" : row["branchid"].ToString()),
                              branchcode = String.IsNullOrEmpty(row["branchcode"].ToString()) ? "" : row["branchcode"].ToString(),
                              branchname = String.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString()
                          }).ToList();
        }
        return ListBranch;
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetServiceCustomer(string billtocustomerid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            List<ServiceCustomer> ListService = new List<ServiceCustomer>();
            try
            {

                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[1];
                sqlparams[0] = new SqlParameter("@billincustomerid", billtocustomerid);
                string proc = "SP_GETCITServiceCustomer";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    ListService = (from DataRow row in dtStatus.Rows
                                   select new ServiceCustomer()
                                   {
                                       customerid = Convert.ToInt32(String.IsNullOrEmpty(row["customerid"].ToString()) ? "" : row["customerid"].ToString()),
                                       customername = String.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString()
                                   }).ToList();
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(ListService);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetStopForClientCodeMobile(string billtocustomerid, string branchid, string customerid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            List<StopClientCode> ListClientCode = new List<StopClientCode>();
            try
            {
                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[3];
                sqlparams[0] = new SqlParameter("@branchid", branchid);
                sqlparams[1] = new SqlParameter("@billtocustomerid", billtocustomerid);
                sqlparams[2] = new SqlParameter("@customerid", customerid);
                string proc = "usp_GetStopForClientCodeMobile";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    if (dtStatus.Rows.Count > 0)
                    {
                        ListClientCode = (from DataRow row in dtStatus.Rows
                                          select new StopClientCode()
                                          {
                                              stopid = Convert.ToInt32(String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString()),
                                              stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString()
                                          }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(ListClientCode);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string searchStopAssignMobile(string billtocustomerid, string branchid, string customerid, string stopid)
    {
        int returnVal = 0;
        AssignEmailMobileSearch EmailMobile = new AssignEmailMobileSearch();
        List<AssignMobileSearch> ListClientCodeMobile = new List<AssignMobileSearch>();
        List<AssignEmailSearch> ListClientCodeEmail = new List<AssignEmailSearch>();
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            if (stopid != "")
            {
                try
                {

                    DataSet dsRoute = new DataSet();
                    SqlParameter[] sqlparams = new SqlParameter[1];
                    sqlparams[0] = new SqlParameter("@stopid", stopid);
                    string proc = "usp_GetStopClientCodeForClientCodeMobile";
                    dsRoute = ExecuteProcedure(proc, sqlparams);
                    if (dsRoute.Tables.Count != 0)
                    {
                        DataTable dtStatus = dsRoute.Tables[0];
                        if (dtStatus.Rows.Count > 0)
                        {
                            ListClientCodeMobile = (from DataRow row in dtStatus.Rows
                                                    select new AssignMobileSearch()
                                                    {
                                                        StopClientCodeID = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeID"].ToString()) ? "" : row["StopClientCodeID"].ToString()),
                                                        ClientCodeID = Convert.ToInt32(String.IsNullOrEmpty(row["ClientCodeID"].ToString()) ? "" : row["ClientCodeID"].ToString()),
                                                        ClientCode = String.IsNullOrEmpty(row["ClientCode"].ToString()) ? "" : row["ClientCode"].ToString(),
                                                        isMobile1Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isMobile1Exists"].ToString()) ? "" : row["isMobile1Exists"].ToString()),
                                                        mobile1 = String.IsNullOrEmpty(row["mobile1"].ToString()) ? "" : row["mobile1"].ToString(),
                                                        person1 = String.IsNullOrEmpty(row["person1"].ToString()) ? "" : row["person1"].ToString(),
                                                        isMobile2Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isMobile2Exists"].ToString()) ? "" : row["isMobile2Exists"].ToString()),
                                                        mobile2 = String.IsNullOrEmpty(row["mobile2"].ToString()) ? "" : row["mobile2"].ToString(),
                                                        person2 = String.IsNullOrEmpty(row["person2"].ToString()) ? "" : row["person2"].ToString(),
                                                        isMobile3Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isMobile3Exists"].ToString()) ? "" : row["isMobile3Exists"].ToString()),
                                                        mobile3 = String.IsNullOrEmpty(row["mobile3"].ToString()) ? "" : row["mobile3"].ToString(),
                                                        person3 = String.IsNullOrEmpty(row["person3"].ToString()) ? "" : row["person3"].ToString(),
                                                        isMobile4Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isMobile4Exists"].ToString()) ? "" : row["isMobile4Exists"].ToString()),
                                                        mobile4 = String.IsNullOrEmpty(row["mobile4"].ToString()) ? "" : row["mobile4"].ToString(),
                                                        person4 = String.IsNullOrEmpty(row["person4"].ToString()) ? "" : row["person4"].ToString()
                                                    }).ToList();
                        }
                        if (dsRoute.Tables[1].Rows.Count > 0)
                        {
                            DataTable dtEmail = dsRoute.Tables[1];
                            ListClientCodeEmail = (from DataRow row in dtEmail.Rows
                                                   select new AssignEmailSearch()
                                                   {
                                                       StopClientCodeID = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeID"].ToString()) ? "" : row["StopClientCodeID"].ToString()),
                                                       ClientCodeID = Convert.ToInt32(String.IsNullOrEmpty(row["ClientCodeID"].ToString()) ? "" : row["ClientCodeID"].ToString()),
                                                       ClientCode = String.IsNullOrEmpty(row["ClientCode"].ToString()) ? "" : row["ClientCode"].ToString(),
                                                       isEmail1Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isEmail1Exists"].ToString()) ? "" : row["isEmail1Exists"].ToString()),
                                                       email1 = String.IsNullOrEmpty(row["email1"].ToString()) ? "" : row["email1"].ToString(),
                                                       isEmail2Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isEmail2Exists"].ToString()) ? "" : row["isEmail2Exists"].ToString()),
                                                       email2 = String.IsNullOrEmpty(row["email2"].ToString()) ? "" : row["email2"].ToString(),
                                                       isEmail3Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isEmail3Exists"].ToString()) ? "" : row["isEmail3Exists"].ToString()),
                                                       email3 = String.IsNullOrEmpty(row["email3"].ToString()) ? "" : row["email3"].ToString(),
                                                       isEmail4Exists = Convert.ToInt32(String.IsNullOrEmpty(row["isEmail4Exists"].ToString()) ? "" : row["isEmail4Exists"].ToString()),
                                                       email4 = String.IsNullOrEmpty(row["email4"].ToString()) ? "" : row["email4"].ToString()
                                                   }).ToList();
                        }
                    }
                }
                catch (Exception ex)
                {
                }
                EmailMobile.EmailList = ListClientCodeEmail;
                EmailMobile.MobileList = ListClientCodeMobile;
            }
            return JsonConvert.SerializeObject(EmailMobile);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }



    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string getStopCLientCodeMobileData(string stopid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            mobileStopDataView stopDataView = new mobileStopDataView();
            List<StopCLientCodeMobileData> ListMobile = new List<StopCLientCodeMobileData>();
            List<StopCLientCodeEmailData> ListEmail = new List<StopCLientCodeEmailData>();
            try
            {
                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[1];
                sqlparams[0] = new SqlParameter("@stopid", stopid);
                string proc = "usp_GetStopCLientCodeMobileData_OTP";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    if (dtStatus.Rows.Count > 0)
                    {
                        ListMobile = (from DataRow row in dtStatus.Rows
                                      select new StopCLientCodeMobileData()
                                      {
                                          StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                          stopid = Convert.ToInt32(String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString()),
                                          stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                          stopdesc = String.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                          clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                          seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                          personname = String.IsNullOrEmpty(row["personname"].ToString()) ? "" : row["personname"].ToString(),
                                          mobileno = String.IsNullOrEmpty(row["mobileno"].ToString()) ? "" : row["mobileno"].ToString(),
                                          status = String.IsNullOrEmpty(row["status"].ToString()) ? "" : row["status"].ToString(),
                                          isOTPVerified = String.IsNullOrEmpty(row["isOTPVerified"].ToString()) ? "" : row["isOTPVerified"].ToString()
                                      }).ToList();
                    }

                    if (dsRoute.Tables[1].Rows.Count > 0)
                    {
                        DataTable dtEmail = dsRoute.Tables[1];
                        ListEmail = (from DataRow row in dtEmail.Rows
                                     select new StopCLientCodeEmailData()
                                     {
                                         StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                         stopid = Convert.ToInt32(String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString()),
                                         stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                         stopdesc = String.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                         clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                         seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                         emailID = String.IsNullOrEmpty(row["emailID"].ToString()) ? "" : row["emailID"].ToString(),
                                         status = String.IsNullOrEmpty(row["status"].ToString()) ? "" : row["status"].ToString(),
                                         isOTPVerified = String.IsNullOrEmpty(row["isOTPVerified"].ToString()) ? "" : row["isOTPVerified"].ToString()
                                     }).ToList();
                    }
                }
                stopDataView.EmailList = ListEmail;
                stopDataView.MobileList = ListMobile;
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(stopDataView);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod]
    [ScriptMethod]
    public static string submitStopAssignMobile(ClientCodeMobileClass mobileOTP)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            //List<StopForHeader> head = new List<StopForHeader>();

            mobileOTP.addedby = HttpContext.Current.Session["UserId"].ToString();

            mobileOTP = submitStopAssignMobileOTP(mobileOTP);
            // mobileOTP.stopHeaderClass = BindStopForHeaderList(0, 0, 0, "", mobileOTP.PageNum, mobileOTP.PageSize);
            return JsonConvert.SerializeObject(mobileOTP);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }
 
    public static DataTable SetColumnsOrder(DataTable table, params String[] columnNames)
    {
        //params String[] columnNames
        int columnIndex = 0;
        foreach (var columnName in columnNames)
        {
            table.Columns[columnName].SetOrdinal(columnIndex);
            columnIndex++;
        }
        return table;
    }
    public static ClientCodeMobileClass submitStopAssignMobileOTP(ClientCodeMobileClass value)
    {
        string val = string.Empty;
        DataTable dtTables = ToDataTable(value.AssignMobileList);
        DataTable dtArrange = SetColumnsOrder(dtTables, new string[] { "stopid", "stopclientcodeid", "clientcodeid", "clientcode", "personname1", "mobileno1", "personname2", "mobileno2", "personname3", "mobileno3", "personname4", "mobileno4", "isMobile1Exists", "isMobile2Exists", "isMobile3Exists", "isMobile4Exists" });
        //DataTable dtArrange = SetColumnsOrder(dtTables);
        DataTable dtTablesEmail = ToDataTable(value.AssignEmailList);
        DataTable dtArrangeEmail = SetColumnsOrder(dtTablesEmail, new string[] { "stopid", "stopclientcodeid", "clientcodeid", "clientcode", "email1", "email2", "email3", "email4", "isEmail1Exists", "isEmail2Exists", "isEmail3Exists", "isEmail4Exists" });

        SqlConnection sqlcon = getConnection();
        if (sqlcon.State == ConnectionState.Closed)
        {
            sqlcon.Open();
        }
        SqlCommand cmd = new SqlCommand("usp_InsertStopClientCodeMobileMapping_OTP", sqlcon);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@addedby", value.addedby);
        cmd.Parameters.AddWithValue("@stopid", value.stopid);
        SqlParameter tvparam = cmd.Parameters.AddWithValue("@udt_tblStopClientCodeMobileOTP", dtArrange);
        tvparam.SqlDbType = SqlDbType.Structured;

        SqlParameter emparam = cmd.Parameters.AddWithValue("@udt_tblStopClientCodeEmailOTP", dtArrangeEmail);
        emparam.SqlDbType = SqlDbType.Structured;

        SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.Int, 30);
        retVal.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(retVal);
        try
        {
            cmd.ExecuteNonQuery();
            value.retVal = (int)cmd.Parameters["@retVal"].Value;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception caught: {0}", ex);
            value.retVal = 0;
        }
        if (sqlcon.State == ConnectionState.Open)
        {
            sqlcon.Close();
        }
        return value;
    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string sendOTPforSTOP(string MobileHeaderId, string MobileOPTId, string stopid)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            try
            {
                var verifiedby = HttpContext.Current.Session["UserId"].ToString();
                SqlConnection sqlcon = getConnection();
                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("usp_SendOTP_StopClientCodeMobile", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StopClientCodeMobileHeaderId", MobileHeaderId);
                cmd.Parameters.AddWithValue("@stopid", stopid);
                cmd.Parameters.AddWithValue("@stopClientCodeMobileOPTId", MobileOPTId);
                cmd.Parameters.AddWithValue("@otpsendby", verifiedby);
                try
                {
                    int i = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception caught: {0}", ex);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(returnVal);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }



    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string EmailsendOTPforSTOP(string EmailHeaderId, string EmailOPTId, string stopid, string stopname, string clientcode, string toEmail)
    {
        string returnVal = string.Empty;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        string subjects = "Verify OTP for DSB CODE : " + stopname + ", CLIENT CODE : " + clientcode;
        if (resendBy != 0)
        {
            try
            {
                var verifiedby = HttpContext.Current.Session["UserId"].ToString();
                SqlConnection sqlcon = getConnection();
                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("usp_SendOTP_StopClientCodeEmail", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StopClientCodeMobileHeaderId", EmailHeaderId);
                cmd.Parameters.AddWithValue("@stopid", stopid);
                cmd.Parameters.AddWithValue("@stopClientCodeEmailOPTId", EmailOPTId);
                cmd.Parameters.AddWithValue("@otpsendby", verifiedby);
                SqlParameter retVal = new SqlParameter("@returnOTP", SqlDbType.VarChar, 10);
                retVal.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retVal);
                try
                {
                    int i = cmd.ExecuteNonQuery();
                    returnVal = Convert.ToString(cmd.Parameters["@returnOTP"].Value);
                    string body = "<table style=\"font-size: 13px;margin-left: 18px;\"><tr><td> Dear Sir / Madam, </td></tr>" +
                     "<tr><td> &nbsp; </td></tr> " +
                     "<tr><td>" + returnVal + " IS OTP FOR DSB CODE : " + stopname + ", CLIENT CODE : " + clientcode + ", Email :" + toEmail + "  </td></tr>  " +
                     "<tr><td> &nbsp; </td></tr> " +
                     "<tr><td> &nbsp; </td></tr> " +
                     "<tr><td colspan=8> Regards, </td></tr>" +
                     "<tr><td colspan=8> Brinks IT Team </td></tr></table>";
                    toSendMailforVerify(toEmail, "brinks@BrinksGlobal.com", subjects, body);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception caught: {0}", ex);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(returnVal);
        }
        else
        {
            returnVal = "Exception";
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string VerifyClientCodeOTP(string MobileHeaderId, string stopid, string MobileOPTId, string otp)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            try
            {
                var verifiedby = HttpContext.Current.Session["UserId"].ToString();
                SqlConnection sqlcon = getConnection();
                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("usp_VerifyClientCodeOTP", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StopClientCodeMobileHeaderId", MobileHeaderId);
                cmd.Parameters.AddWithValue("@stopid", stopid);
                cmd.Parameters.AddWithValue("@stopClientCodeMobileOPTId", MobileOPTId);
                cmd.Parameters.AddWithValue("@otp", otp);
                cmd.Parameters.AddWithValue("@verifiedby", verifiedby);
                SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.Int, 30);
                retVal.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retVal);
                try
                {
                    int i = cmd.ExecuteNonQuery();
                    returnVal = Convert.ToInt32(cmd.Parameters["@retVal"].Value);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception caught: {0}", ex);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(returnVal);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string VerifyClientCodeEmailOTP(string EmailHeaderId, string stopid, string EmailOPTId, string otp)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            try
            {
                var verifiedby = HttpContext.Current.Session["UserId"].ToString();
                SqlConnection sqlcon = getConnection();
                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("usp_VerifyClientCodeOTPEmail", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StopClientCodeMobileHeaderId", EmailHeaderId);
                cmd.Parameters.AddWithValue("@stopid", stopid);
                cmd.Parameters.AddWithValue("@stopClientCodeEmailOPTId", EmailOPTId);
                cmd.Parameters.AddWithValue("@otp", otp);
                cmd.Parameters.AddWithValue("@verifiedby", verifiedby);
                SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.Int, 30);
                retVal.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retVal);
                try
                {
                    int i = cmd.ExecuteNonQuery();
                    returnVal = Convert.ToInt32(cmd.Parameters["@retVal"].Value);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception caught: {0}", ex);
                }
                if (sqlcon.State == ConnectionState.Open)
                {
                    sqlcon.Close();
                }
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(returnVal);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }



    [WebMethod]
    [ScriptMethod]
    public static string SubmitApproveRejectClientCodeOTP(MyValues user)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            MyValues stop = new MyValues();
            user.approvedby = HttpContext.Current.Session["UserId"].ToString();
            DataSet dts = ApproveRejectClientCodeOTP(user);
            return JsonConvert.SerializeObject(dts);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    public static DataSet ApproveRejectClientCodeOTP(MyValues value)
    {
        string val = string.Empty;
        DataSet dsData = new DataSet();
        DataTable dtable = new DataTable();
        //DataTable dtTables = ToDataTable(value.ApproveList);
        DataTable dtTable = ToDataTable(value.ApproveList);
        DataTable dtMobileArrange = SetColumnsOrder(dtTable, new string[] { "StopClientCodeMobileHeaderId", "stopClientCodeMobileOPTId", "StopID" });

        DataTable dtEmailTable = ToDataTable(value.ApproveEmailList);
        DataTable dtEmailArrange = SetColumnsOrder(dtEmailTable, new string[] { "StopClientCodeMobileHeaderId", "stopClientCodeEmailOPTId", "StopID" });

        SqlConnection sqlcon = getConnection();
        if (sqlcon.State == ConnectionState.Closed)
        {
            sqlcon.Open();
        }
        SqlCommand cmd = new SqlCommand("usp_ApproveRejectClientCodeOTP", sqlcon);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@approvedby", value.approvedby);
        cmd.Parameters.AddWithValue("@approve_reject", value.approve_reject);

        SqlParameter tvparam = cmd.Parameters.AddWithValue("@udt_ApproveRejectClientCodeOTP", dtMobileArrange);
        tvparam.SqlDbType = SqlDbType.Structured;

        SqlParameter emailparam = cmd.Parameters.AddWithValue("@udt_ApproveRejectClientCodeOTPEmail", dtEmailArrange);
        emailparam.SqlDbType = SqlDbType.Structured;

        SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.Int, 30);
        retVal.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(retVal);

        try
        {
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dsData);

            value.retVal = (int)cmd.Parameters["@retVal"].Value;

            if (dtMobileArrange.Rows.Count > 0 && dtEmailArrange.Rows.Count > 0) 
            {
                dsData.Tables[0].TableName = "dtMobileStatus";
                dsData.Tables[1].TableName = "dtEmailStatus";
            }
            if (dtMobileArrange.Rows.Count > 0)
            {
                dsData.Tables[0].TableName = "dtMobileStatus";
            }
            else if (dtEmailArrange.Rows.Count > 0)
            {
                dsData.Tables[0].TableName = "dtEmailStatus";
            }


            int T_Count = 0;
            if (dsData.Tables.Contains("dtMobileStatus") == false)
            {
                T_Count = 0;
            }
            else
            {
                T_Count = 1;
            }

            if (dsData.Tables[T_Count].Rows.Count > 0)
            {
                for (int i = 0; i < dsData.Tables[T_Count].Rows.Count; i++)
                {
                    string toEmail = dsData.Tables[T_Count].Rows[i][4].ToString();
                    string subjects = dsData.Tables[T_Count].Rows[i][6].ToString();
                    string body = dsData.Tables[T_Count].Rows[i][5].ToString();
                    toSendMailforVerify(toEmail, "brinks@BrinksGlobal.com", subjects, body);
                }                
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception caught: {0}", ex);
        }

        return dsData;
    }

    public static DataTable ToDataTable<T>(List<T> items)
    {
        DataTable dataTable = new DataTable(typeof(T).Name);
        PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (PropertyInfo prop in Props)
        {
            dataTable.Columns.Add(prop.Name);
        }

        foreach (T item in items)
        {
            var values = new object[Props.Length];
            for (int i = 0; i < Props.Length; i++)
            {
                values[i] = Props[i].GetValue(item, null);
            }
            dataTable.Rows.Add(values);
        }
        return dataTable;
    }
    //----------- Delete Record
    [WebMethod]
    [ScriptMethod]
    public static string SubmitDeleteStopCLinetCodeMobileOTP(MyValuesDelete users)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            MyValuesDelete stop = new MyValuesDelete();
            users.approvedby = HttpContext.Current.Session["UserId"].ToString();
            DataSet dts = DeleteStopCLinetCodeMobileOTP(users);
            return JsonConvert.SerializeObject(dts);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    public static DataSet DeleteStopCLinetCodeMobileOTP(MyValuesDelete value)
    {
        string val = string.Empty;
        DataTable dtable = new DataTable();
        DataSet dsData = new DataSet();
        DataTable dtMobileArrange = new DataTable();
        DataTable dtEmailArrange = new DataTable();
        if (value.DeleteStopList != null)
        {
            dtMobileArrange = ToDataTable(value.DeleteStopList);
        }
        if (value.DeleteStopEmailList != null)
        {
            dtEmailArrange = ToDataTable(value.DeleteStopEmailList);
        }
        DataSet dsDataEmail = new DataSet();
        SqlConnection sqlcon = getConnection();
        if (sqlcon.State == ConnectionState.Closed)
        {
            sqlcon.Open();
        }
        SqlCommand cmd = new SqlCommand("usp_DeleteStopCLinetCodeMobileOTP", sqlcon);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@deletedby", value.approvedby);
        cmd.Parameters.AddWithValue("@isapproved", value.approve_reject);
        cmd.Parameters.AddWithValue("@stopid", value.stopid);
        SqlParameter tvparam = cmd.Parameters.AddWithValue("@udt_DeleteStopClientCodeMobileOTP", dtMobileArrange);
        tvparam.SqlDbType = SqlDbType.Structured;
        SqlParameter tvparam1 = cmd.Parameters.AddWithValue("@udt_DeleteStopClientCodeEmailOTP", dtEmailArrange);
        tvparam1.SqlDbType = SqlDbType.Structured;

        SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.Int, 30);
        retVal.Direction = ParameterDirection.Output;
        cmd.Parameters.Add(retVal);

        try
        {
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dsData);

            value.retVal = (int)cmd.Parameters["@retVal"].Value;
            if (dtMobileArrange.Rows.Count > 0 && dtEmailArrange.Rows.Count > 0)
            {
                dsData.Tables[0].TableName = "dtMobileStatus";
                dsData.Tables[1].TableName = "dtEmailStatus";
            }
            if (dtMobileArrange.Rows.Count > 0)
            {
                dsData.Tables[0].TableName = "dtMobileStatus";
            }
            else if (dtEmailArrange.Rows.Count > 0)
            {
                dsData.Tables[0].TableName = "dtEmailStatus";
            }


            int T_Count = 0;
            if (dsData.Tables.Contains("dtMobileStatus") == false)
            {
                T_Count = 0;
            }
            else
            {
                T_Count = 1;
            }


            if (dsData.Tables[T_Count].Rows.Count > 0)
            {
                for (int i = 0; i < dsData.Tables[T_Count].Rows.Count; i++)
                {
                    string toEmail = dsData.Tables[T_Count].Rows[i][4].ToString();
                    string subjects = dsData.Tables[T_Count].Rows[i][6].ToString();
                    string body = dsData.Tables[T_Count].Rows[i][5].ToString();
                    toSendMailforVerify(toEmail, "brinks@BrinksGlobal.com", subjects, body);
                }
            }

            value.retVal = (int)cmd.Parameters["@retVal"].Value;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception caught: {0}", ex);
        }

        return dsData;
    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetNotApprovedOTPStop(string stopid, string mobile)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            notVerifyEmailMobile verify = new notVerifyEmailMobile();
            List<NotVerifiedMobileOTPStop> MobileList = new List<NotVerifiedMobileOTPStop>();
            List<NotVerifiedEmailOTPStop> EmailList = new List<NotVerifiedEmailOTPStop>();
            try
            {
                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[2];
                sqlparams[0] = new SqlParameter("@stopid", stopid);
                sqlparams[1] = new SqlParameter("@mobileno", mobile.ToString().Trim() == "" ? (object)DBNull.Value : mobile.ToString().Trim());
                string proc = "usp_GetNotApprovedOTPStop";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    if (dtStatus.Rows.Count > 0)
                    {
                        MobileList = (from DataRow row in dtStatus.Rows
                                              select new NotVerifiedMobileOTPStop()
                                              {
                                                  StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                                  stopClientCodeMobileOPTId = Convert.ToInt32(String.IsNullOrEmpty(row["stopClientCodeMobileOPTId"].ToString()) ? "" : row["stopClientCodeMobileOPTId"].ToString()),
                                                  seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                                  stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                                  stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                                  clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                                  mobileno = String.IsNullOrEmpty(row["mobileno"].ToString()) ? "" : row["mobileno"].ToString(),
                                                  personname = String.IsNullOrEmpty(row["personname"].ToString()) ? "" : row["personname"].ToString()
                                              }).ToList();
                    }

                    if (dsRoute.Tables[1].Rows.Count > 0)
                    {
                        DataTable dtEmail = dsRoute.Tables[1];
                        EmailList = (from DataRow row in dtEmail.Rows
                                     select new NotVerifiedEmailOTPStop()
                                     {
                                         StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                         stopClientCodeEmailOPTId = Convert.ToInt32(String.IsNullOrEmpty(row["stopClientCodeEmailOPTId"].ToString()) ? "" : row["stopClientCodeEmailOPTId"].ToString()),
                                         seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                         stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                         stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                         clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                         emailID = String.IsNullOrEmpty(row["emailID"].ToString()) ? "" : row["emailID"].ToString()
                                     }).ToList();
                    }
                }
                verify.otpMobileList = MobileList;
                verify.otpEmailList = EmailList;
            }
            catch (Exception ex)
            {
            }
            return JsonConvert.SerializeObject(verify);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string getOTPVerifyMobile(string stopid, string mobile)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            notVerifyEmailMobile notverify = new notVerifyEmailMobile();
            List<NotVerifiedMobileOTPStop> MobileList = new List<NotVerifiedMobileOTPStop>();
            List<NotVerifiedEmailOTPStop> EmailList = new List<NotVerifiedEmailOTPStop>();
            try
            {
                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[2];
                sqlparams[0] = new SqlParameter("@stopid", stopid);
                sqlparams[1] = new SqlParameter("@mobileno", mobile.ToString().Trim() == "" ? (object)DBNull.Value : mobile.ToString().Trim());
                string proc = "usp_GetNotVerifiedOTPStop";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    if (dtStatus.Rows.Count > 0)
                    {
                        MobileList = (from DataRow row in dtStatus.Rows
                                      select new NotVerifiedMobileOTPStop()
                                      {
                                          StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                          stopClientCodeMobileOPTId = Convert.ToInt32(String.IsNullOrEmpty(row["stopClientCodeMobileOPTId"].ToString()) ? "" : row["stopClientCodeMobileOPTId"].ToString()),
                                          seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                          stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                          stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                          clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                          mobileno = String.IsNullOrEmpty(row["mobileno"].ToString()) ? "" : row["mobileno"].ToString(),
                                          personname = String.IsNullOrEmpty(row["personname"].ToString()) ? "" : row["personname"].ToString()
                                      }).ToList();
                    }

                    if (dsRoute.Tables[1].Rows.Count > 0)
                    {
                        DataTable dtEmail = dsRoute.Tables[1];
                        EmailList = (from DataRow row in dtEmail.Rows
                                     select new NotVerifiedEmailOTPStop()
                                     {
                                         StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                         stopClientCodeEmailOPTId = Convert.ToInt32(String.IsNullOrEmpty(row["stopClientCodeEmailOPTId"].ToString()) ? "" : row["stopClientCodeEmailOPTId"].ToString()),
                                         seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                         stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                         stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                         clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                         emailID = String.IsNullOrEmpty(row["emailID"].ToString()) ? "" : row["emailID"].ToString()
                                     }).ToList();
                    }
                }
                notverify.otpEmailList = EmailList;
                notverify.otpMobileList = MobileList;
            }
            catch (Exception ex)
            {
            }

            return JsonConvert.SerializeObject(notverify);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetStopClientCodeMobileOTPForDelete(string stopid, string mobile)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            stopdataforDelete stopdata = new stopdataforDelete();
            List<StopClientCodeMobileOTPForDelete> mobileList = new List<StopClientCodeMobileOTPForDelete>();
            List<StopClientCodeEmailOTPForDelete> emailList = new List<StopClientCodeEmailOTPForDelete>();
            try
            {
                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[2];
                sqlparams[0] = new SqlParameter("@stopid", stopid);
                sqlparams[1] = new SqlParameter("@mobileno", mobile.ToString().Trim() == "" ? (object)DBNull.Value : mobile.ToString().Trim());
                string proc = "usp_GetStopClientCodeMobileOTPForDelete";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    if (dtStatus.Rows.Count > 0)
                    {
                        mobileList = (from DataRow row in dtStatus.Rows
                                              select new StopClientCodeMobileOTPForDelete()
                                              {
                                                  StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                                  stopClientCodeMobileOPTId = Convert.ToInt32(String.IsNullOrEmpty(row["stopClientCodeMobileOPTId"].ToString()) ? "" : row["stopClientCodeMobileOPTId"].ToString()),
                                                  seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                                  clientcodeid = Convert.ToInt32(String.IsNullOrEmpty(row["clientcodeid"].ToString()) ? "" : row["clientcodeid"].ToString()),
                                                  stopclientcodeid = Convert.ToInt32(String.IsNullOrEmpty(row["stopclientcodeid"].ToString()) ? "" : row["stopclientcodeid"].ToString()),
                                                  stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                                  stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                                  clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                                  mobileno = String.IsNullOrEmpty(row["mobileno"].ToString()) ? "" : row["mobileno"].ToString(),
                                                  personname = String.IsNullOrEmpty(row["personname"].ToString()) ? "" : row["personname"].ToString()
                                              }).ToList();
                    }

                    if (dsRoute.Tables[1].Rows.Count > 0)
                    {
                        DataTable dtEmail = dsRoute.Tables[1];
                        emailList = (from DataRow row in dtEmail.Rows
                                               select new StopClientCodeEmailOTPForDelete()
                                               {
                                                   StopClientCodeMobileHeaderId = Convert.ToInt32(String.IsNullOrEmpty(row["StopClientCodeMobileHeaderId"].ToString()) ? "" : row["StopClientCodeMobileHeaderId"].ToString()),
                                                   stopClientCodeEmailOPTId = Convert.ToInt32(String.IsNullOrEmpty(row["stopClientCodeEmailOPTId"].ToString()) ? "" : row["stopClientCodeEmailOPTId"].ToString()),
                                                   seq = Convert.ToInt32(String.IsNullOrEmpty(row["seq"].ToString()) ? "" : row["seq"].ToString()),
                                                   clientcodeid = Convert.ToInt32(String.IsNullOrEmpty(row["clientcodeid"].ToString()) ? "" : row["clientcodeid"].ToString()),
                                                   stopclientcodeid = Convert.ToInt32(String.IsNullOrEmpty(row["stopclientcodeid"].ToString()) ? "" : row["stopclientcodeid"].ToString()),
                                                   stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                                   stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                                   clientcode = String.IsNullOrEmpty(row["clientcode"].ToString()) ? "" : row["clientcode"].ToString(),
                                                   emailID = String.IsNullOrEmpty(row["emailID"].ToString()) ? "" : row["emailID"].ToString()
                                               }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
            }
            stopdata.deleteEmailList = emailList;
            stopdata.deleteMobileList = mobileList;
            return JsonConvert.SerializeObject(stopdata);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }


    public class MyValues
    {
        public List<ApproveRejectList> ApproveList { get; set; }
        public List<ApproveRejectEmailList> ApproveEmailList { get; set; }
        public string approve_reject { get; set; }
        public string approvedby { get; set; }
        public int retVal { get; set; }
    }
    public class ApproveRejectList
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopid { get; set; }
        public int stopClientCodeMobileOPTId { get; set; }
    }
    public class ApproveRejectEmailList
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopid { get; set; }
        public int stopClientCodeEmailOPTId { get; set; }
    }


    public class ClientCodeMobileClass
    {
        public List<ClientCodeMobileOTP> AssignMobileList { get; set; }
        public List<ClientCodeEmailOTP> AssignEmailList { get; set; }
        public string addedby { get; set; }
        public int stopid { get; set; }
        public int retVal { get; set; }
        public string PageNum { get; set; }
        public string PageSize { get; set; }
        public string retMessage { get; set; }
        public StopForHeaderClass stopHeaderClass { get; set; }
    }
    public class ClientCodeMobileOTP
    {
        public string stopid { get; set; }
        public string stopclientcodeid { get; set; }
        public string clientcodeid { get; set; }
        public string clientcode { get; set; }
        public string mobileno1 { get; set; }
        public string personname1 { get; set; }
        public string mobileno2 { get; set; }
        public string personname2 { get; set; }
        public string mobileno3 { get; set; }
        public string personname3 { get; set; }
        public string mobileno4 { get; set; }
        public string personname4 { get; set; }
        public string isMobile1Exists { get; set; }
        public string isMobile2Exists { get; set; }
        public string isMobile3Exists { get; set; }
        public string isMobile4Exists { get; set; }
    }

    public class ClientCodeEmailOTP
    {
        public string stopid { get; set; }
        public string stopclientcodeid { get; set; }
        public string clientcodeid { get; set; }
        public string clientcode { get; set; }
        public string email1 { get; set; }
        public string email2 { get; set; }
        public string email3 { get; set; }
        public string email4 { get; set; }
        public string isEmail1Exists { get; set; }
        public string isEmail2Exists { get; set; }
        public string isEmail3Exists { get; set; }
        public string isEmail4Exists { get; set; }
    }



    public static DataSet ExecuteProcedure(string procName, SqlParameter[] Parameters)
    {
        DataSet ds = new DataSet();
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter da = new SqlDataAdapter();
        SqlConnection con = getConnection();
        cmd = new SqlCommand(procName, con);
        cmd.CommandType = CommandType.StoredProcedure;
        if (Parameters != null)
        {
            foreach (SqlParameter para in Parameters)
            {
                cmd.Parameters.AddWithValue(para.ParameterName, para.Value);
            }
        }
        cmd.Connection.Open();
        da.SelectCommand = cmd;
        da.Fill(ds);
        if (con.State == ConnectionState.Open)
        {
            con.Close();
        }
        return ds;
    }
    public class AssignMobileBranch
    {
        public OTPAction otp { get; set; }
        public List<BilingCustomer> BilingCustomerList { get; set; }
        public List<ServiceCustomer> ServiceCustomerList { get; set; }
        public List<StopBranch> StopBranchList { get; set; }
        public StopForHeaderClass stopHeaderClass { get; set; }
    }
    public class OTPAction
    {
        public int IsAddAllowed { get; set; }
        public int IsEditAllowed { get; set; }
        public int IsViewAllowed { get; set; }
        public int IsDeleteAllowed { get; set; }
        public int IsApproveAllowed { get; set; }
    }
    public class StopForHeaderClass
    {
        public int countAll { get; set; }
        public int PageNum { get; set; }
        public int PageSize { get; set; }
        public List<StopForHeader> StopForHeaderList { get; set; }
    }
    public class StopForHeader
    {
        public string stopid { get; set; }
        public string stopname { get; set; }
        public string stopdesc { get; set; }
        public string billtocustomer { get; set; }
        public string customername { get; set; }
        public string branchname { get; set; }
        public int isOTPVerified { get; set; }
        public int isApproved { get; set; }
    }
    public class notVerifyEmailMobile
    {
        public List<NotVerifiedMobileOTPStop> otpMobileList { get; set; }
        public List<NotVerifiedEmailOTPStop> otpEmailList { get; set; }
    }

    public class NotVerifiedEmailOTPStop
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int seq { get; set; }
        public int stopClientCodeEmailOPTId { get; set; }
        public string stopid { get; set; }
        public string stopname { get; set; }
        public string clientcode { get; set; }
        public string emailID { get; set; }
    }
    public class NotVerifiedMobileOTPStop
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int seq { get; set; }
        public int stopClientCodeMobileOPTId { get; set; }
        public string stopid { get; set; }
        public string stopname { get; set; }
        public string clientcode { get; set; }
        public string mobileno { get; set; }
        public string personname { get; set; }
    }

    public class stopdataforDelete
    {
        public List<StopClientCodeMobileOTPForDelete> deleteMobileList { get; set; }
        public List<StopClientCodeEmailOTPForDelete> deleteEmailList { get; set; }
    }

    public class StopClientCodeEmailOTPForDelete
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopClientCodeEmailOPTId { get; set; }
        public string stopid { get; set; }
        public string stopname { get; set; }
        public string clientcode { get; set; }
        public int clientcodeid { get; set; }
        public int stopclientcodeid { get; set; }
        public string emailID { get; set; }
        public int seq { get; set; }
    }

    public class StopClientCodeMobileOTPForDelete
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopClientCodeMobileOPTId { get; set; }
        public string stopid { get; set; }
        public string stopname { get; set; }
        public string clientcode { get; set; }
        public int clientcodeid { get; set; }
        public int stopclientcodeid { get; set; }
        public string mobileno { get; set; }
        public int seq { get; set; }
        public string personname { get; set; }
    }
    public class MyValuesDelete
    {
        public List<DeleteStopClientCodeMobile> DeleteStopList { get; set; }
        public List<DeleteStopClientCodeEmail> DeleteStopEmailList { get; set; }
        public string approve_reject { get; set; }
        public string approvedby { get; set; }
        public int stopid { get; set; }
        public int retVal { get; set; }
    }
    public class DeleteStopClientCodeEmail
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopClientCodeEmailOPTId { get; set; }
        public int seq { get; set; }
        public int stopid { get; set; }
        public int stopclientcodeid { get; set; }
        public int clientcodeid { get; set; }
        public string clientcode { get; set; }
        public int isReplacement { get; set; }
        public string replace_Email { get; set; }
    }
    public class DeleteStopClientCodeMobile
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopClientCodeMobileOPTId { get; set; }
        public int seq { get; set; }
        public int stopid { get; set; }
        public int stopclientcodeid { get; set; }
        public int clientcodeid { get; set; }
        public string clientcode { get; set; }
        public int isReplacement { get; set; }
        public string replace_mobileno { get; set; }
        public string replace_contactperson { get; set; }
    }
    public class AssignMobileSearch
    {
        public int StopClientCodeID { get; set; }
        public int ClientCodeID { get; set; }
        public string ClientCode { get; set; }
        public int isMobile1Exists { get; set; }
        public string mobile1 { get; set; }
        public string person1 { get; set; }
        public int isMobile2Exists { get; set; }
        public string mobile2 { get; set; }
        public string person2 { get; set; }
        public int isMobile3Exists { get; set; }
        public string mobile3 { get; set; }
        public string person3 { get; set; }
        public int isMobile4Exists { get; set; }
        public string mobile4 { get; set; }
        public string person4 { get; set; }
    }

    public class AssignEmailMobileSearch
    {
        public List<AssignMobileSearch> MobileList { get; set; }
        public List<AssignEmailSearch> EmailList { get; set; }
    }

    public class AssignEmailSearch
    {
        public int StopClientCodeID { get; set; }
        public int ClientCodeID { get; set; }
        public string ClientCode { get; set; }
        public int isEmail1Exists { get; set; }
        public string email1 { get; set; }
        public int isEmail2Exists { get; set; }
        public string email2 { get; set; }
        public int isEmail3Exists { get; set; }
        public string email3 { get; set; }
        public int isEmail4Exists { get; set; }
        public string email4 { get; set; }
    }

    public class StopClientCode
    {
        public int stopid { get; set; }
        public string stopname { get; set; }
    }
    public class BilingCustomer
    {
        public int billtocustomerid { get; set; }
        public string billtocustomer { get; set; }
    }
    public class StopBranch
    {
        public int branchid { get; set; }
        public string branchcode { get; set; }
        public string branchname { get; set; }
    }
    public class ServiceCustomer
    {
        public int customerid { get; set; }
        public string customername { get; set; }
    }

    public class mobileStopDataView
    {
        public List<StopCLientCodeMobileData> MobileList { get; set; }
        public List<StopCLientCodeEmailData> EmailList { get; set; }
    }
    public class StopCLientCodeEmailData
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopid { get; set; }
        public string stopname { get; set; }
        public string stopdesc { get; set; }
        public string clientcode { get; set; }
        public string emailID { get; set; }
        public int seq { get; set; }
        public string status { get; set; }
        public string isOTPVerified { get; set; }
    }

    public class StopCLientCodeMobileData
    {
        public int StopClientCodeMobileHeaderId { get; set; }
        public int stopid { get; set; }
        public string stopname { get; set; }
        public string stopdesc { get; set; }
        public string clientcode { get; set; }
        public string mobileno { get; set; }
        public string personname { get; set; }
        public int seq { get; set; }
        public string status { get; set; }
        public string isOTPVerified { get; set; }
    }
    private static bool toSendMailforVerify(string toEmail, string fromEmail, string subject, string body)
    {
        SmtpClient Smtp_Server = new SmtpClient();
        System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
        Smtp_Server.UseDefaultCredentials = false;
        Smtp_Server.Host = ConfigurationManager.AppSettings["MailServerIP"].ToString();
        Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\vaghelacn", "Brinks@1982");
        e_mail = new System.Net.Mail.MailMessage();

        e_mail.From = new MailAddress(fromEmail);

        if (!String.IsNullOrEmpty(toEmail))
        {

            foreach (string stremailid in toEmail.Split(';'))
            {
                if (e_mail.To.Where(c => c.Address == stremailid).Count() == 0)
                {
                    e_mail.To.Add(stremailid.Trim());
                }
            }
        }
        e_mail.Subject = subject;
        e_mail.IsBodyHtml = true;
        e_mail.Body = body;
        try
        {
            Smtp_Server.Send(e_mail);
            return true;

        }
        catch (SmtpFailedRecipientException ex)
        {
            return false;
        }
        catch (Exception ex)
        {
            return false;
        }

    }
}