using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Microsoft.Reporting.WebForms;
using System.Security.Principal;
using System.Net;


public partial class REPORTS_Register : System.Web.UI.Page
{
    SqlHelper objhelper = new SqlHelper();
    protected void Page_Load(object sender, EventArgs e)
    {
         if (!IsPostBack)
        {
            Checksession();
            Bindbilltocustomer();
            Bindservicecustomer();
            BindBranchName();
        }
    }

    private void Checksession()
    {
        int userid = Convert.ToInt32(Session["userid"]);

        if (userid == 0)
        {
            Response.Redirect("../Login.aspx");
        }
    }

    private void Bindbilltocustomer()
    {
        try
        {
            DataSet ds = objhelper.ExecuteDataSetwithoutparamCDM("USP_GetBilltoCustomer");
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlbilltocustomer.DataSource = ds;
                ddlbilltocustomer.DataTextField = "billtocustomer";
                ddlbilltocustomer.DataValueField = "billtocustomerid";
                ddlbilltocustomer.DataBind();
            }
            ddlbilltocustomer.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    private void Bindservicecustomer()
    {
        try
        {
            DataSet ds = objhelper.ExecuteDataSetwithoutparamCDM("USP_GetServiceCustomer");
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlservicecustomer.DataSource = ds;
                ddlservicecustomer.DataTextField = "customername";
                ddlservicecustomer.DataValueField = "customerid";
                ddlservicecustomer.DataBind();
            }
            ddlservicecustomer.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void BindBranchName()
    {
        try
        {
            DataSet ds = objhelper.ExecuteDataSetwithoutparamCDM("USP_GetBranchName");
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlbranchname.DataSource = ds;
                ddlbranchname.DataTextField = "branchname";
                ddlbranchname.DataValueField = "branchid";
                ddlbranchname.DataBind();
            }
            ddlbranchname.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        showreport();
    }

    public class ReportServerCredentials : IReportServerCredentials
    {
        private string _userName;
        private string _password;
        private string _domain;

        public ReportServerCredentials(string userName, string password)
        {
            _userName = userName;
            _password = password;

        }

        public WindowsIdentity ImpersonationUser
        {
            get
            {
                // Use default identity.
                return null;
            }
        }

        public System.Net.ICredentials NetworkCredentials
        {
            get
            {
                // Use default identity.
                return new System.Net.NetworkCredential(_userName, _password);
            }
        }

        public bool GetFormsCredentials(out Cookie authCookie, out string user, out string password, out string authority)
        {
            // Do not use forms credentials to authenticate.
            authCookie = null;
            user = password = authority = null;
            return false;
        }
    }

    private void showreport()
    {

        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/PickupDepositsummaryCDPNew";
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[9];
            par[0] = new ReportParameter("safe", txtsafe.Text);
            par[1] = new ReportParameter("fromdatetime", txtfromdate.Text);
            par[2] = new ReportParameter("Todatetime", txttodate.Text);
            par[3] = new ReportParameter("fromdate", "00:00:00");
            par[4] = new ReportParameter("totime", "23:59:59");
            par[5] = new ReportParameter("transid", "");
            par[6] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[7] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[8] = new ReportParameter("branchid", ddlbranchname.SelectedValue);
         
         
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }

    }
}