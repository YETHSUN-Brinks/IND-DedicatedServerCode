using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Configuration;
using System.Text;

public partial class OTP_ResendOTP : System.Web.UI.Page
{
    CDPService objCDP;
    DataSet dsChild;

    protected void Page_Load(object sender, EventArgs e)
    {
        string branchids;
        DataTable dtParent = new DataTable();
        DataTable dt = new DataTable();
        if (Page.IsPostBack == false)
        {
            branchids = Session["branchids"].ToString();
            FillBranch(branchids);
            txtdate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            dtParent = (DataTable)ViewState["dsParent"];

            if (dtParent == null)
            {

                //dt.Columns.Add("StopName");
                //dt.Columns.Add("BranchName");
                //dt.Columns.Add("BillToCustomer");
                //dt.Columns.Add("ServiceCustomer");
                //dt.Columns.Add("StopDesc");
                //dt.Columns.Add("branchid");
                //dt.Columns.Add("routeID");
                //dt.Columns.Add("billtocustomerid");
                //dt.Columns.Add("customerid");
                //dt.Columns.Add("routeno");
                //dt.Columns.Add("dailyrunstopid");
                //DataRow dr = dt.NewRow();
                //dr["StopName"] = string.Empty;
                //dr["BranchName"] = string.Empty;
                //dr["BillToCustomer"] = string.Empty;
                //dr["ServiceCustomer"] = string.Empty;
                //dr["StopDesc"] = string.Empty;
                //dr["branchid"] = string.Empty;
                //dr["routeID"] = string.Empty;
                //dr["billtocustomerid"] = string.Empty;
                //dr["customerid"] = string.Empty;
                //dr["routeno"] = string.Empty;
                //dr["dailyrunstopid"] = string.Empty;
                //dt.Rows.Add(dr);
                dt = CreateDataTable();
                grdParent.DataSource = dt;
                grdParent.DataBind();
                //grdParent.Rows[0].Visible = false;

                int Col = grdParent.Rows[0].Cells.Count;
                grdParent.Rows[0].Cells.Clear();
                grdParent.Rows[0].Cells.Add(new TableCell());
                grdParent.Rows[0].Cells[0].ColumnSpan = Col;
                grdParent.Rows[0].Cells[0].Text = "No Record Found..";
            }
        }
        else
        {

            dtParent = (DataTable)ViewState["dsParent"];

            if (dtParent == null)
            {
                //dt.Columns.Add("StopName");
                //dt.Columns.Add("BranchName");
                //dt.Columns.Add("BillToCustomer");
                //dt.Columns.Add("ServiceCustomer");
                //dt.Columns.Add("StopDesc");
                //dt.Columns.Add("branchid");
                //dt.Columns.Add("routeID");
                //dt.Columns.Add("billtocustomerid");
                //dt.Columns.Add("customerid");
                //dt.Columns.Add("routeno");
                //dt.Columns.Add("dailyrunstopid");

                //DataRow dr = dt.NewRow();
                //dr["StopName"] = string.Empty;
                //dr["BranchName"] = string.Empty;
                //dr["BillToCustomer"] = string.Empty;
                //dr["ServiceCustomer"] = string.Empty;
                //dr["StopDesc"] = string.Empty;
                //dr["branchid"] = string.Empty;
                //dr["routeID"] = string.Empty;
                //dr["billtocustomerid"] = string.Empty;
                //dr["customerid"] = string.Empty;
                //dr["routeno"] = string.Empty;
                //dr["dailyrunstopid"] = string.Empty;
                //dt.Rows.Add(dr);
                dt = CreateDataTable();
                grdParent.DataSource = dt;
                grdParent.DataBind();
                //grdParent.Rows[0].Visible = false;

                int Col = grdParent.Rows[0].Cells.Count;
                grdParent.Rows[0].Cells.Clear();
                grdParent.Rows[0].Cells.Add(new TableCell());
                grdParent.Rows[0].Cells[0].ColumnSpan = Col;
                grdParent.Rows[0].Cells[0].Text = "No Record Found..";
           }
        }
    }
    private DataTable CreateDataTable()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("StopName");
        dt.Columns.Add("BranchName");
        dt.Columns.Add("BillToCustomer");
        dt.Columns.Add("ServiceCustomer");
        dt.Columns.Add("StopDesc");
        dt.Columns.Add("branchid");
        dt.Columns.Add("routeID");
        dt.Columns.Add("billtocustomerid");
        dt.Columns.Add("customerid");
        dt.Columns.Add("routeno");
        dt.Columns.Add("dailyrunstopid");
        dt.Columns.Add("OTP_NUMBER");
        dt.Columns.Add("ADDEDON");
        DataRow dr = dt.NewRow();
        dr["StopName"] = string.Empty;
        dr["BranchName"] = string.Empty;
        dr["BillToCustomer"] = string.Empty;
        dr["ServiceCustomer"] = string.Empty;
        dr["StopDesc"] = string.Empty;
        dr["branchid"] = string.Empty;
        dr["routeID"] = string.Empty;
        dr["billtocustomerid"] = string.Empty;
        dr["customerid"] = string.Empty;
        dr["routeno"] = string.Empty;
        dr["dailyrunstopid"] = string.Empty;
        dr["OTP_NUMBER"] = string.Empty;
        dr["ADDEDON"] = string.Empty;
        dt.Rows.Add(dr);

        return dt;
    }
    private void FillBranch(string branchids)
    {
        objCDP = new CDPService();

        SqlDataReader drBranch = objCDP.GetBranch(branchids);
        ddlBranch.DataTextField = "branchname";
        ddlBranch.DataValueField = "branchid";
        //drBranch.Read();
        ddlBranch.DataSource = drBranch;
        ddlBranch.DataBind();
        ddlBranch.Items.Insert(0, new ListItem("--Select--", "0"));

        drBranch.Close();
        objCDP = null;
    }

    protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlBranch.SelectedIndex >= 1)
        {
            DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
            FillDdRouteNo(date1, Convert.ToInt32(ddlBranch.SelectedValue));
        }
    }

    private void FillDdRouteNo(DateTime dtpickup, int branchid)
    {
        objCDP = new CDPService();

        DataSet drRouteNo = objCDP.GetDailyRoute_ByBranchId(dtpickup, branchid);
        ddlRouteNo.DataTextField = "routeno";
        ddlRouteNo.DataValueField = "routeid";
        ddlRouteNo.DataSource = drRouteNo;
        ddlRouteNo.DataBind();
        ddlRouteNo.Items.Insert(0, new ListItem("--Select--", "0"));
        ddlRouteNo.SelectedIndex = 0;
        objCDP = null;
    }

    protected void ddlRouteNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
        FillddlbilltoCust(date1, Convert.ToInt32(ddlBranch.SelectedValue),Convert.ToInt32(ddlRouteNo.SelectedValue));
    }

    private void FillddlbilltoCust(DateTime dtpickup, int branchid, int RouteId)
    {
        objCDP = new CDPService();

        DataSet dsBilltoCust = objCDP.GetbilltoCust_ByRoute(dtpickup, branchid,RouteId);
        ddlBillingcust.DataTextField = "billtocustomer";
        ddlBillingcust.DataValueField = "billtocustomerid";
        ddlBillingcust.DataSource = dsBilltoCust;
        ddlBillingcust.DataBind();
        ddlBillingcust.Items.Insert(0, new ListItem("--Select--", "0"));
        ddlBillingcust.SelectedIndex = 0;
        objCDP = null;
    }

    protected void ddlBillingcust_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
        FillddlServiceCust(date1, Convert.ToInt32(ddlBranch.SelectedValue), Convert.ToInt32(ddlBillingcust.SelectedValue), Convert.ToInt32(ddlRouteNo.SelectedValue));
    }

    private void FillddlServiceCust(DateTime dtpickup, int branchid, int billToCust, int RouteId)
    {
        objCDP = new CDPService();
        DataSet drBranchCustomer = objCDP.GetServiceCust_ByRoute(dtpickup, branchid, billToCust,RouteId);
        ddlservicecust.DataTextField = "customername";
        ddlservicecust.DataValueField = "customerid";
        ddlservicecust.DataSource = drBranchCustomer;
        ddlservicecust.DataBind();
        ddlservicecust.Items.Insert(0, new ListItem("--Select--", "0"));
        ddlservicecust.SelectedIndex = 0;
        objCDP = null;
    }

    protected void ibsearch_Click(object sender, ImageClickEventArgs e)
    {
        int BranchId = Convert.ToInt32(ddlBranch.SelectedValue == "" ? "0" : ddlBranch.SelectedValue);
        int RouteId = Convert.ToInt32(ddlRouteNo.SelectedValue == "" ? "0" : ddlRouteNo.SelectedValue);
        int BillToCustId = Convert.ToInt32(ddlBillingcust.SelectedValue == "" ? "0" : ddlBillingcust.SelectedValue);
        int ServiceCust = Convert.ToInt32(ddlservicecust.SelectedValue == "" ? "0" : ddlservicecust.SelectedValue);
        DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
        string StopName = txtstopname.Text;

        objCDP = new CDPService();
        DataSet dsParent = objCDP.GetOTPDetail_Parent(date1, BranchId, BillToCustId, RouteId, ServiceCust, StopName);

        if (dsParent.Tables[0].Rows.Count == 0)
        {
            //DataTable dt = new DataTable();
            //dt.Columns.Add("StopName");
            //dt.Columns.Add("BranchName");
            //dt.Columns.Add("BillToCustomer");
            //dt.Columns.Add("ServiceCustomer");
            //dt.Columns.Add("StopDesc");
            //dt.Columns.Add("branchid");
            //dt.Columns.Add("routeID");
            //dt.Columns.Add("billtocustomerid");
            //dt.Columns.Add("customerid");
            //dt.Columns.Add("routeno");
            //dt.Columns.Add("dailyrunstopid");
            //DataRow dr = dt.NewRow();
            //dr["StopName"] = string.Empty;
            //dr["BranchName"] = string.Empty;
            //dr["BillToCustomer"] = string.Empty;
            //dr["ServiceCustomer"] = string.Empty;
            //dr["StopDesc"] = string.Empty;
            //dr["branchid"] = string.Empty;
            //dr["routeID"] = string.Empty;
            //dr["billtocustomerid"] = string.Empty;
            //dr["customerid"] = string.Empty;
            //dr["routeno"] = string.Empty;
            //dr["dailyrunstopid"] = string.Empty;
            //dt.Rows.Add(dr);
           DataTable  dt = CreateDataTable();
            grdParent.DataSource = dt;
            grdParent.DataBind();

            int Col = grdParent.Rows[0].Cells.Count;
            grdParent.Rows[0].Cells.Clear();
            grdParent.Rows[0].Cells.Add(new TableCell());
            grdParent.Rows[0].Cells[0].ColumnSpan = Col;
            grdParent.Rows[0].Cells[0].Text = "No Record Found..";
        }
        else
        {
            grdParent.DataSource = dsParent.Tables[0];
            ViewState["dsParent"] = dsParent.Tables[0];
            grdParent.DataBind();
        }
    }

    protected void grdParent_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objCDP = new CDPService();

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            GridView gvChild = e.Row.FindControl("gvChild") as GridView;
            Label lblBranchid = (Label)e.Row.FindControl("lblBranchid");
            Label lblrouteID = (Label)e.Row.FindControl("lblrouteID");
            Label lblbilltocustomerid = (Label)e.Row.FindControl("lblbilltocustomerid");
            Label lblcustomerid = (Label)e.Row.FindControl("lblcustomerid");
            Label lblStopName = (Label)e.Row.FindControl("lblStopName");
            Label lbldailyrunstopid = (Label)e.Row.FindControl("lbldailyrunstopid");

            int BranchId = Convert.ToInt32(lblBranchid.Text == "" ? "0" : lblBranchid.Text);
            int RouteId = Convert.ToInt32(lblrouteID.Text == "" ? "0" : lblrouteID.Text);
            int BillToCustId = Convert.ToInt32(lblbilltocustomerid.Text == "" ? "0" : lblbilltocustomerid.Text);
            int ServiceCust = Convert.ToInt32(lblcustomerid.Text == "" ? "0" : lblcustomerid.Text);
            DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
            string StopName = lblStopName.Text;

            dsChild = new DataSet();
            dsChild = objCDP.GetOTPDetail_Child(lbldailyrunstopid.Text , date1, BranchId, BillToCustId, RouteId, ServiceCust, StopName);
            ViewState["dsChild"] = dsChild.Tables[0];
            gvChild.DataSource = dsChild.Tables[0];
            gvChild.DataBind();
        }
    }

    protected void grdParent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "SendSMS")
        {
            ImageButton btnSendSMS = (ImageButton)e.CommandSource;
            string StopName = btnSendSMS.CommandArgument;
            DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
            SendSMS(StopName,date1);
        }

        if (e.CommandName == "SendEmail")
        {
            ImageButton btnSendEmail = (ImageButton)e.CommandSource;
            string StopName = btnSendEmail.CommandArgument;
            SendEmail(StopName);
        }

        if (e.CommandName == "SendEmailSMS")
        {
            ImageButton btnSMSEmail = (ImageButton)e.CommandSource;
            string StopName = btnSMSEmail.CommandArgument;
            DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
            SendSMSEmail(StopName,date1);
        }
    }

    protected void SendSMS(string StopName, DateTime RunDate)
    {
        objCDP = new CDPService();
        try
        {
            int i = objCDP.InsertSendOTPSMS(StopName,RunDate);
            if (i > 0)
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send via SMS Successfully.')", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            }
        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            throw;
        }
    }

    protected void SendEmail(string StopName)
    {
        objCDP = new CDPService();
        try
        {
            StartTask();
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send via Email Successfully.')", true);
        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            throw;
        }
    }

    protected void SendSMSEmail(string StopName, DateTime RunDate)
    {
        objCDP = new CDPService();
        try
        {
            int i = objCDP.InsertSendOTPSMS(StopName,RunDate);
            StartTask();
            if (i > 0)
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send via SMS/Email Successfully.')", true);
            }
        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            throw;
        }
    }

    protected void gvChild_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "SendSMS")
        {
            ImageButton btnSendSMS = (ImageButton)e.CommandSource;
            string[] arg = new string[2];
            arg = btnSendSMS.CommandArgument.ToString().Split(';');
            string MobleNo  = arg[0];
            string StopName = arg[1];
            DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null); 
            SendSMS_MobileNo(StopName,MobleNo,date1);
        }

        if (e.CommandName == "SendEmail")
        {
            ImageButton btnSendEmail = (ImageButton)e.CommandSource;
            string[] arg = new string[2];
            arg = btnSendEmail.CommandArgument.ToString().Split(';');
            string EmailId = arg[0];
            string StopName = arg[1];
            SendEmail_EmailId(StopName,EmailId);
        }

        if (e.CommandName == "SendEmailSMS")
        {
            ImageButton btnSMSEmail = (ImageButton)e.CommandSource;
            string[] arg = new string[3];
            arg = btnSMSEmail.CommandArgument.ToString().Split(';');
            string MobileNo = arg[0];
            string EmailID = arg[1];
            string StopName = arg[2];
            DateTime date1 = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", null);
            SendSMSEmail_MobileEmail(StopName,MobileNo,EmailID,date1);
        }
    }

    protected void SendSMS_MobileNo(string StopName,string MobileNo, DateTime RunDate)
    {
        objCDP = new CDPService();
        try
        {
            int i = objCDP.InsertSendOTPSMS_MobileNo(StopName,MobileNo,RunDate);
            if (i > 0)
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send via SMS Successfully.')", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            }
        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            throw;
        }
    }

    protected void SendEmail_EmailId(string StopName,string EmailId)
    {
        objCDP = new CDPService();
        try
        {
            StartTask();
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send via Email Successfully.')", true);
        }
        catch (Exception)
        {    
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            throw;
        }
    }

    protected void SendSMSEmail_MobileEmail(string StopName, string MobileNo, string EmailId, DateTime RunDate)
    {
        objCDP = new CDPService();
        try
        {
            int i = objCDP.InsertSendOTPSMS_MobileNo(StopName,MobileNo,RunDate);
            if (i > 0)
            {
                ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send via SMS/Email Successfully.')", true);
            }
        }
        catch (Exception)
        {
            ScriptManager.RegisterClientScriptBlock(Page, GetType(), "alert", "alert('OTP Send fail!! Please contact Admin..')", true);
            throw;
        }
    }

    protected void StartTask()
    {
        DataTable dt = new DataTable();
        dt = (DataTable)ViewState["dsChild"];

        DataView dv1 = dt.DefaultView;
        dv1.RowFilter = " StopName = '" + txtstopname.Text + "' AND EmailId <> ''";
        DataTable dtNew = dv1.ToTable();

        foreach (DataRow dr in dtNew.Rows)
        {
            try
            {
                string subject = "OTP For Location :" + dr["StopDesc"].ToString() + "";
                string fromemailId = ConfigurationManager.AppSettings["SendFrom"].ToString();
                string emailid = dr["EmailId"].ToString(); //"aslamshaikh@orientindia.net";
                string bccemail = "Chetan.Vaghela@BrinksGlobal.com";//dr["bccEmail"].ToString();
                string ccemail = "";//dr["ccEmail"].ToString();
                StringBuilder messageText = new StringBuilder();
                messageText.AppendLine("Dear Sir/Madam ,<br><br>");
                messageText.AppendLine("Your OTP for " + dr["StopDesc"].ToString() + " Pickup Point is as below.<br>");
                messageText.AppendLine();

                messageText.AppendLine("OTP: " + dr["OTP"].ToString() + "<br>");
                messageText.AppendLine();
                messageText.AppendLine("Note : This is an auto generated mail please DO NOT reply to this E-mail  <br><br>");
                messageText.AppendLine();
                messageText.AppendLine("Regards,<br>");
                messageText.AppendLine("<br>");
                messageText.AppendLine("Brinks India Pvt Ltd<br>");
                if (emailid != "")
                {
                    SendMail(emailid, fromemailId, ccemail, bccemail, subject, messageText.ToString());
                }
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(Environment.CurrentDirectory + "\\ErrorLog.txt", DateTime.Now.ToString() + "  ::   " + ex.ToString());
            }
        }
    }

    protected void SendMail(string toEmail, string fromEmail, string ccEmail, string bccEmail, string subject, string body)
        //, System.Net.Mail.Attachment atch1, System.Net.Mail.Attachment atch2)
    {
        SmtpClient Smtp_Server = new SmtpClient();
        System.Net.Mail.MailMessage e_mail = new System.Net.Mail.MailMessage();
        Smtp_Server.UseDefaultCredentials = false;
        Smtp_Server.Host = ConfigurationManager.AppSettings["Host"].ToString();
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
        //e_mail.Attachments.Add(atch2);
        //e_mail.Attachments.Add(atch1);
        try
        {
            Smtp_Server.Send(e_mail);
        }
        catch (SmtpFailedRecipientException ex)
        {
            //Return 0
        }
        catch (Exception ex)
        {
            //Return 0
        }
    }
}