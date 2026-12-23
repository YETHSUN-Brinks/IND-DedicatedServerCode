using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
//using data;
using System.Web.UI.WebControls;
using System.Data.Common;
using BAIPL.BusinessLogic;
using BASS.BrinksArya.BusinessLogicLayer;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Reflection;
using System.Net.Mail;
using BAIPL.DataAccessLayer;

public partial class management_cit_StopClientCodeMobileOTP_ResendOTP : System.Web.UI.Page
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
            if (!string.IsNullOrEmpty(Session["UserName"] as string))
            {
                lblCurrentDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                lblusername.Text = (string)Session["UserName"];

                string GroupId = Convert.ToString(HttpContext.Current.Session["GroupId"]);

                //SqlConnection sqlcon = getConnection();
                //lblusername.Text = (string)Session["UserName"];
                //if (sqlcon.State != ConnectionState.Open)
                //{
                //    sqlcon.Open();
                //}
                //SqlCommand cmd = new SqlCommand("SP_Authorize", sqlcon);
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@PageName", "ResendOTP.aspx");
                //cmd.Parameters.AddWithValue("@groupid", GroupId);
                //cmd.Parameters.Add("@accessid", SqlDbType.BigInt, 64);
                //cmd.Parameters["@accessid"].Direction = ParameterDirection.Output;
                //cmd.ExecuteNonQuery();

                //long RetValue = (long)cmd.Parameters["@accessid"].Value;

                //int IsAddAllowed = Convert.ToInt32((RetValue & 2) / (double)2);
                //int IsEditAllowed = Convert.ToInt32((RetValue & 4) / (double)4);
                //int IsDeleteAllowed = Convert.ToInt32((RetValue & 8) / (double)8);
                //int IsCopyAllowed = Convert.ToInt32((RetValue & 64) / (double)64);

                //Session["IsCopyAllowed"] = Convert.ToString(IsCopyAllowed);
                Session["IsAddAllowed"] = "1";
                Session["IsEditAllowed"] = "1";
                Session["IsViewAllowed"] = "1";
                Session["IsDeleteAllowed"] = "1";
                Session["IsApproveAllowed"] = "1";
                Session["IsCopyAllowed"] = "1";
            }
            else
            {
                Server.Transfer("~/logout.aspx");
            }
            //string dailyrunid = Request.QueryString["id"];
            //GetRouteStop(dailyrunid);
        }
    }
    private static void checkSession()
    {
        if (HttpContext.Current.Session == null)
        {
            HttpContext.Current.Response.Redirect("~/logout.aspx");
        }
        //if (HttpContext.Current.Session != null){
        //}
        //else
        //{
        //   HttpContext.Current.Server.Transfer("~/logout.aspx");
        //}
    }
    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetServiceCustomer(string billtocustomerid)
    {
        checkSession();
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


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string ViewClientCodeOTPData(string stopClientCodeOTPid,int pageNum)
    {
        int returnVal = 0;
        int viewBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (viewBy != 0)
        {
            var photopath = ConfigurationManager.AppSettings["MailServerIP"].ToString();
            viewClientOTPDetails otpClass = new viewClientOTPDetails();
            List<imageData> imgList = new List<imageData>();
            List<viewClientOTPClass> ListNotVerifiedOTP = new List<viewClientOTPClass>();
            try
            {
                DataSet dsRoute = new DataSet();
                SqlParameter[] sqlparams = new SqlParameter[3];
                sqlparams[0] = new SqlParameter("@stopClientCodeOTPid", stopClientCodeOTPid);
                sqlparams[1] = new SqlParameter("@viewby", viewBy);
                sqlparams[2] = new SqlParameter("@photopath", photopath);
                string proc = "usp_viewOTP_Resend";
                dsRoute = ExecuteProcedure(proc, sqlparams);
                if (dsRoute.Tables.Count != 0)
                {
                    DataTable dtStatus = dsRoute.Tables[0];
                    if (dtStatus.Rows.Count > 0)
                    {
                        ListNotVerifiedOTP = (from DataRow row in dtStatus.Rows
                                              select new viewClientOTPClass()
                                              {
                                                  stopClientCodeOTPid = Convert.ToInt32(String.IsNullOrEmpty(row["stopClientCodeOTPid"].ToString()) ? "" : row["stopClientCodeOTPid"].ToString()),
                                                  branchname = String.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                                  billtocustomer = String.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                                                  customername = String.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                                                  stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                                  ClientCode = String.IsNullOrEmpty(row["ClientCode"].ToString()) ? "" : row["ClientCode"].ToString(),
                                                  stopdesc = String.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                                  otp = String.IsNullOrEmpty(row["otp"].ToString()) ? "" : row["otp"].ToString(),
                                                  generatedon = String.IsNullOrEmpty(row["generatedon"].ToString()) ? "" : row["generatedon"].ToString(),
                                                  geneartedByName = String.IsNullOrEmpty(row["geneartedByName"].ToString()) ? "" : row["geneartedByName"].ToString()
                                              }).ToList();
                    }
                    if (dsRoute.Tables[1].Rows.Count > 0)
                    {
                        //capturedon { get; set; }
                        //depslipamount { get; set; }
                        //photopath_internet_url { get; set; }
                        //photopath_local_url { get; set; }
                        DataTable dtImage = dsRoute.Tables[1];
                        imgList = (from DataRow row in dtImage.Rows
                                   select new imageData()
                                   {
                                       totaldepslipamount = String.IsNullOrEmpty(row["totaldepslipamount"].ToString()) ? "" : row["totaldepslipamount"].ToString(),
                                       capturedon = String.IsNullOrEmpty(row["capturedon"].ToString()) ? "" : row["capturedon"].ToString(),
                                       depslipamount = String.IsNullOrEmpty(row["depslipamount"].ToString()) ? "" : row["depslipamount"].ToString(),
                                       photopath_internet_url = String.IsNullOrEmpty(row["photopath"].ToString()) ? "" : row["photopath"].ToString()
                                   }).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
            otpClass.ImageList = imgList;
            otpClass.OTPList = ListNotVerifiedOTP;
            return JsonConvert.SerializeObject(otpClass);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string searchDepositeOTP(int stopClientCodeOTPid, int reason, int isAmountMatch, string remark)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            try
            {
                var generatedby = HttpContext.Current.Session["UserId"].ToString();
                SqlConnection sqlcon = getConnection();
                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("usp_SubmitOTPdatabySlip", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@stopClientCodeOTPid", stopClientCodeOTPid);
                cmd.Parameters.AddWithValue("@generatedby", generatedby);
                cmd.Parameters.AddWithValue("@Remarks", remark);
                cmd.Parameters.AddWithValue("@Reason", reason);
                cmd.Parameters.AddWithValue("@isAmountMatch", isAmountMatch);

                SqlParameter retVal = new SqlParameter("@otpdata", SqlDbType.Int, 30);
                retVal.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retVal);
                try
                {
                    int i = cmd.ExecuteNonQuery();
                    returnVal = (int)cmd.Parameters["@otpdata"].Value;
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
    public static string GetRouteForStopClient(string branchid)
    {
        checkSession();
        //StopTWClass stop = new StopTWClass();
        List<routeList> ListRoute = new List<routeList>();
        try
        {
            DataSet dsRoute = new DataSet();
            SqlParameter[] sqlparams = new SqlParameter[1];
            sqlparams[0] = new SqlParameter("@branchid", branchid);
            string proc = "usp_GetRouteForStopClientCodeMobile_OTP";
            dsRoute = ExecuteProcedure(proc, sqlparams);
            if (dsRoute.Tables.Count != 0)
            {
                DataTable dtStatus = dsRoute.Tables[0];
                ListRoute = (from DataRow row in dtStatus.Rows
                               select new routeList()
                               {
                                   routeid = Convert.ToInt32(String.IsNullOrEmpty(row["routeid"].ToString()) ? "" : row["routeid"].ToString()),
                                   routeno = String.IsNullOrEmpty(row["routeno"].ToString()) ? "" : row["routeno"].ToString()
                               }).ToList();
            }
        }
        catch (Exception ex)
        {
        }

        return JsonConvert.SerializeObject(ListRoute);
    }


    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetStopForClientCodeMobile(string billtocustomerid, string branchid, string customerid)
    {
        checkSession();
        //StopTWClass stop = new StopTWClass();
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

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string searchResendOTPData(int stopid, int branchid, int billtocustomerid, int customerid, int routeid, string PageNum, string PageSize)
    {
        checkSession();
        AssignMobileBranch mobile = new AssignMobileBranch();
        mobile.OTPDataforResendList = BindOTPDataforResendList(stopid, branchid, billtocustomerid, customerid, routeid, PageNum, PageSize);
        mobile.NoPickupReasonList = NoPickupReasonBind();
        mobile.IsCopyAllowed = 1; //Convert.ToInt32(HttpContext.Current.Session["IsCopyAllowed"].ToString());
        return JsonConvert.SerializeObject(mobile);
    }
    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string GetResendOTPData(string PageNum, string PageSize)
    {
        checkSession();
        AssignMobileBranch mobile = new AssignMobileBranch();
        try
        {
            mobile.BilingCustomerList = BilingCustomerBind();
            mobile.StopBranchList = BranchBind();
           // mobile.OTPDataforResendList = BindOTPDataforResendList(0, 0, 0, 0, 0, PageNum,PageSize);
            mobile.NoPickupReasonList = NoPickupReasonBind();
            mobile.IsCopyAllowed = Convert.ToInt32(HttpContext.Current.Session["IsCopyAllowed"].ToString());
        }
        catch (Exception ex)
        {
        }
        return JsonConvert.SerializeObject(mobile);
    }
    private static List<NoPickupReason> NoPickupReasonBind()
    {
        List<NoPickupReason> ListBranch = new List<NoPickupReason>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[0];
        string proc = "usp_getNoPickupReasonForCIT";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            ListBranch = (from DataRow row in dtStatus.Rows
                          select new NoPickupReason()
                          {
                              rejectedreasonid = Convert.ToInt32(String.IsNullOrEmpty(row["rejectedreasonid"].ToString()) ? "" : row["rejectedreasonid"].ToString()),
                              rejectedreason = String.IsNullOrEmpty(row["rejectedreason"].ToString()) ? "" : row["rejectedreason"].ToString()
                          }).ToList();
        }
        return ListBranch;
    }

    [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
    public static string resendOTPdata(string dailyrunstopid, int stopClientCodeOTPid, string pickupAmount, string pickupType, string rejectedreasonid, string rejectedreason)
    {
       // checkSession();
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            try
            {

                DataSet dsData = new DataSet();
                SqlConnection sqlcon = getConnection();
                if (sqlcon.State == ConnectionState.Closed)
                {
                    sqlcon.Open();
                }
                SqlCommand cmd = new SqlCommand("usp_ResendOTP_SMS", sqlcon);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@dailyrunstopid", dailyrunstopid);
                cmd.Parameters.AddWithValue("@stopClientCodeOTPid", stopClientCodeOTPid);
                cmd.Parameters.AddWithValue("@resendBy", resendBy);
                cmd.Parameters.AddWithValue("@pickupAmount", pickupAmount);
                cmd.Parameters.AddWithValue("@rejectedreasonid", rejectedreasonid);
                cmd.Parameters.AddWithValue("@pickupType", pickupType);
                cmd.Parameters.AddWithValue("@reason", rejectedreason);
                SqlParameter retVal = new SqlParameter("@retVal", SqlDbType.Int, 30);
                retVal.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retVal);
                try
                {
                   // cmd.ExecuteNonQuery();
                    //returnVal = Convert.ToString(cmd.Parameters["@retVal"].Value);
                   // returnVal = (int)cmd.Parameters["@retVal"].Value;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dsData);
                    returnVal = (int)cmd.Parameters["@retVal"].Value;

                    if (dsData.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsData.Tables[0].Rows.Count; i++)
                        {
                            int isEmailSend =Convert.ToInt32(dsData.Tables[0].Rows[i][5].ToString());
                            if (isEmailSend == 1)
                            {
                                string toEmail = dsData.Tables[0].Rows[i][0].ToString();
                                string body = dsData.Tables[0].Rows[i][1].ToString();
                                string subjects = dsData.Tables[0].Rows[i][2].ToString();
                                string ccEmail = dsData.Tables[0].Rows[i][3].ToString();
                                string bccEmail = dsData.Tables[0].Rows[i][4].ToString();
                                string fromEmail = ConfigurationManager.AppSettings["fromEmail"].ToString();
                                int stopid = Convert.ToInt32(dsData.Tables[0].Rows[i][6].ToString());
                                string rundate = dsData.Tables[0].Rows[i][7].ToString();
                                int stopclientcodeid = Convert.ToInt32(dsData.Tables[0].Rows[i][8].ToString());
                                string clientcode = dsData.Tables[0].Rows[i][9].ToString();
                                toSendMailforVerify(toEmail, fromEmail, ccEmail, bccEmail, subjects, body, dailyrunstopid, stopClientCodeOTPid, pickupType, rundate, stopid,stopclientcodeid,clientcode);
                            }
                            //toEmail, string fromEmail, string ccEmail, string bccEmail, string subject, string body
                        }
                    }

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
        else {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
        //return JsonConvert.SerializeObject(OTPDataforResendList);
    }

    private static List<OTPDataforResend> BindOTPDataforResendList(int stopid, int branchid, int billtocustomerid, int customerid, int routeid, string PageNum, string PageSize)
    {
        List<OTPDataforResend> ListRoute = new List<OTPDataforResend>();
        DataSet dsRoute = new DataSet();
        SqlParameter[] sqlparams = new SqlParameter[7];
        sqlparams[0] = new SqlParameter("@stopid", stopid);
        sqlparams[1] = new SqlParameter("@branchid", branchid);
        sqlparams[2] = new SqlParameter("@billtocustomerid", billtocustomerid);
        sqlparams[3] = new SqlParameter("@customerid", customerid);
        sqlparams[4] = new SqlParameter("@routeid", routeid);
        sqlparams[5] = new SqlParameter("@pageSize", PageSize);
        sqlparams[6] = new SqlParameter("@pageNumber", PageNum);
        string proc = "usp_getStopClientOTPDataforResend";
        dsRoute = ExecuteProcedure(proc, sqlparams);
        if (dsRoute.Tables.Count != 0)
        {
            DataTable dtStatus = dsRoute.Tables[0];
            if (dtStatus.Rows.Count > 0)
            {
                ListRoute = (from DataRow row in dtStatus.Rows
                             select new OTPDataforResend()
                             {
                                 branchname = String.IsNullOrEmpty(row["branchname"].ToString()) ? "" : row["branchname"].ToString(),
                                 billtocustomer = String.IsNullOrEmpty(row["billtocustomer"].ToString()) ? "" : row["billtocustomer"].ToString(),
                                 routeno = Convert.ToInt32(String.IsNullOrEmpty(row["routeno"].ToString()) ? "" : row["routeno"].ToString()),
                                 customername = String.IsNullOrEmpty(row["customername"].ToString()) ? "" : row["customername"].ToString(),
                                 stopid = String.IsNullOrEmpty(row["stopid"].ToString()) ? "" : row["stopid"].ToString(),
                                 stopname = String.IsNullOrEmpty(row["stopname"].ToString()) ? "" : row["stopname"].ToString(),
                                 dailyrunstopid = String.IsNullOrEmpty(row["dailyrunstopid"].ToString()) ? "" : row["dailyrunstopid"].ToString(),
                                 ClientCode = String.IsNullOrEmpty(row["ClientCode"].ToString()) ? "" : row["ClientCode"].ToString(),
                                 stopdesc = String.IsNullOrEmpty(row["stopdesc"].ToString()) ? "" : row["stopdesc"].ToString(),
                                 stopClientCodeOTPid = String.IsNullOrEmpty(row["stopClientCodeOTPid"].ToString()) ? "" : row["stopClientCodeOTPid"].ToString(),
                                 otp = String.IsNullOrEmpty(row["otp"].ToString()) ? "" : row["otp"].ToString(),
                                 generatedon = String.IsNullOrEmpty(row["generatedon"].ToString()) ? "" : row["generatedon"].ToString(),
                                 countAll = String.IsNullOrEmpty(row["countAll"].ToString()) ? "" : row["countAll"].ToString()
                             }).ToList();
            }
        }
        return ListRoute;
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
    //private static bool toSendMailforVerify(string toEmail, string fromEmail, string subject, string body)
    //{
    //    SmtpClient Smtp_Server = new SmtpClient();
    //    System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
    //    Smtp_Server.UseDefaultCredentials = false;
    //    Smtp_Server.Host = ConfigurationManager.AppSettings["MailServerIP"].ToString();
    //    Smtp_Server.Credentials = new System.Net.NetworkCredential("apac\vaghelacn", "Brinks@1982");
    //    e_mail = new System.Net.Mail.MailMessage();
    //    e_mail.From = new MailAddress(fromEmail);
    //    if (!String.IsNullOrEmpty(toEmail))
    //    {
    //        foreach (string stremailid in toEmail.Split(';'))
    //        {
    //            if (e_mail.To.Where(c => c.Address == stremailid).Count() == 0)
    //            {
    //                e_mail.To.Add(stremailid.Trim());
    //            }
    //        }
    //    }
    //    e_mail.Subject = subject;
    //    e_mail.IsBodyHtml = true;
    //    e_mail.Body = body;
    //    try
    //    {
    //        Smtp_Server.Send(e_mail);
    //        return true;
    //    }
    //    catch (SmtpFailedRecipientException ex)
    //    {
    //        return false;
    //    }
    //    catch (Exception ex)
    //    {
    //        return false;
    //    }
    //}

    private static bool toSendMailforVerify(string toEmail, string fromEmail, string ccEmail, string bccEmail, string subject, string body,string dailyrunstopid,int stopClientCodeOTPid,string pickupType,string rundate, int stopid, int stopclientcodeid, string clientcode)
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
        if (!String.IsNullOrEmpty(ccEmail))
        {
            foreach (string stremailid in ccEmail.Split(';'))
            {
                if (e_mail.CC.Where(c => c.Address == stremailid).Count() == 0)
                {
                    e_mail.CC.Add(stremailid.Trim());
                }
            }
        }
        if (!String.IsNullOrEmpty(bccEmail))
        {
            foreach (string stremailid in bccEmail.Split(';'))
            {
                if (e_mail.Bcc.Where(c => c.Address == stremailid).Count() == 0)
                {
                    e_mail.Bcc.Add(stremailid.Trim());
                }
            }
        }
        e_mail.Subject = subject;
        e_mail.IsBodyHtml = true;
        e_mail.Body = body;
        try
        {
            Smtp_Server.Send(e_mail);
            int iseMailDelivered = 1;
            string deliveryMessage = "Mail Send Successfuly";
            InsertOTPeMailLog(toEmail, fromEmail, ccEmail, bccEmail, subject, body, dailyrunstopid, stopClientCodeOTPid, pickupType, rundate, stopid, stopclientcodeid, clientcode, iseMailDelivered, deliveryMessage);
            return true;

        }
        catch (SmtpFailedRecipientException ex)
        {
            int iseMailDelivered = 0;
            string deliveryMessage = ex.Message;
            InsertOTPeMailLog(toEmail, fromEmail, ccEmail, bccEmail, subject, body, dailyrunstopid, stopClientCodeOTPid, pickupType, rundate, stopid, stopclientcodeid, clientcode, iseMailDelivered, deliveryMessage);
            return false;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public static string InsertOTPeMailLog(string toEmail, string fromEmail, string ccEmail, string bccEmail, string subject, string body, string dailyrunstopid, int stopClientCodeOTPid, string pickupType, string rundate, int stopid, int stopclientcodeid, string clientcode,int iseMailDelivered,string deliveryMessage)
    {
        int returnVal = 0;
        int resendBy = Convert.ToInt32(HttpContext.Current.Session["UserId"].ToString());
        if (resendBy != 0)
        {
            SqlConnection sqlcon = getConnection();
            if (sqlcon.State == ConnectionState.Closed)
            {
                sqlcon.Open();
            }
            SqlCommand cmd = new SqlCommand("usp_InsertOTPeMailLog", sqlcon);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@fromemailid", fromEmail);
            cmd.Parameters.AddWithValue("@toemailids", toEmail);
            cmd.Parameters.AddWithValue("@ccemailids", ccEmail);
            cmd.Parameters.AddWithValue("@bccemailids", bccEmail);
            cmd.Parameters.AddWithValue("@body", body);
            cmd.Parameters.AddWithValue("@subject", subject);
            cmd.Parameters.AddWithValue("@resendby", resendBy);
            cmd.Parameters.AddWithValue("@dailyrunstopid", dailyrunstopid);
            cmd.Parameters.AddWithValue("@stopClientCodeOTPid", stopClientCodeOTPid);
            cmd.Parameters.AddWithValue("@pickupType", pickupType);
            cmd.Parameters.AddWithValue("@rundate", rundate);
            cmd.Parameters.AddWithValue("@stopid", stopid);
            cmd.Parameters.AddWithValue("@stopclientcodeid", stopclientcodeid);
            cmd.Parameters.AddWithValue("@clientcode", clientcode);
            cmd.Parameters.AddWithValue("@iseMailDelivered", iseMailDelivered);
            cmd.Parameters.AddWithValue("@deliveryMessage", deliveryMessage);
            try
            {
                returnVal = cmd.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught: {0}", ex);
            }
            if (sqlcon.State == ConnectionState.Open)
            {
                sqlcon.Close();
            }
            return JsonConvert.SerializeObject(returnVal);
        }
        else
        {
            returnVal = -1;
            return JsonConvert.SerializeObject(returnVal);
        }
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
    public class ServiceCustomer
    {
        public int customerid { get; set; }
        public string customername { get; set; }
    }
    public class routeList
    {
        public int routeid { get; set; }
        public string routeno { get; set; }
    }

    public class viewClientOTPDetails
    {
        public List<imageData> ImageList { get; set; }
        public List<viewClientOTPClass> OTPList { get; set; }
    }
    public class imageData
    {
        public string totaldepslipamount { get; set; }
        public string capturedon { get; set; }
        public string depslipamount { get; set; }
        public string photopath_internet_url { get; set; }
        public string photopath_local_url { get; set; }
    }
    public class viewClientOTPClass
    {
        public int stopClientCodeOTPid { get; set; }
        public string branchname { get; set; }
        public string billtocustomer { get; set; }
        public string customername { get; set; }
        public string stopname { get; set; }
        public string ClientCode { get; set; }
        public string stopdesc { get; set; }
        public string otp { get; set; }
        public string generatedon { get; set; }
        public string geneartedByName { get; set; }
    }

    public class AssignMobileBranch
    {
        public int IsCopyAllowed { get; set; }       
        public List<BilingCustomer> BilingCustomerList { get; set; }
        public List<ServiceCustomer> ServiceCustomerList { get; set; }
        public List<StopBranch> StopBranchList { get; set; }
        public List<OTPDataforResend> OTPDataforResendList { get; set; }
        public List<NoPickupReason> NoPickupReasonList { get; set; }

    }
    public class NoPickupReason
    {
        public int rejectedreasonid { get; set; }
        public string rejectedreason { get; set; }

    }

    public class OTPDataforResend
    {
        public string branchname { get; set; }
        public string billtocustomer { get; set; }
        public string customername { get; set; }
        public int routeno { get; set; }
        public string stopid { get; set; }
        public string stopname { get; set; }
        public string ClientCode { get; set; }
        public string stopdesc { get; set; }
        public string stopClientCodeOTPid { get; set; }
        public string dailyrunstopid { get; set; }
        public string otp { get; set; }
        public string generatedon { get; set; }
        public string countAll { get; set; }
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
}