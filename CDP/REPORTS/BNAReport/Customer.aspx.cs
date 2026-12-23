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


public partial class REPORTS_Customer : System.Web.UI.Page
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
    private void Checksession()
    {
        int userid = Convert.ToInt32(Session["userid"]);

        if (userid == 0)
        {
            Response.Redirect("../Login.aspx");
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ddlbilltocustomer.SelectedValue.Equals("3") && ddlservicecustomer.SelectedValue.Equals("5937"))
        {
            showreportLT();
        }
        else if (ddlbilltocustomer.SelectedValue.Equals("3") && ddlservicecustomer.SelectedValue.Equals("5936"))
        {
            showreportDMart();

        }
        else if (ddlbilltocustomer.SelectedValue.Equals("11") && ddlservicecustomer.SelectedValue.Equals("5870"))
        {
            showreportMetro();
        }
        else if (ddlbilltocustomer.SelectedValue.Equals("3") && ddlservicecustomer.SelectedValue.Equals("5670"))
        {
            showreportKalyani();
        }
        else if (ddlbilltocustomer.SelectedValue.Equals("3") && ddlservicecustomer.SelectedValue.Equals("3195"))
        {
            showreportSTFC();
        }
        else if (ddlbilltocustomer.SelectedValue.Equals("3") && ddlservicecustomer.SelectedValue.Equals("5888"))
        {
            showreportManipal();
        }
        else if (ddlbilltocustomer.SelectedValue.Equals("3") && ddlservicecustomer.SelectedValue.Equals("1364"))
        {
            showreportWamanHari();
        }
        else if (ddlbilltocustomer.SelectedValue.Equals("3") && ddlservicecustomer.SelectedValue.Equals("1269"))
        {
            showreportIndigo();
        }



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

    private void showreportLT()
    {

        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            //ReportViewer1.Width = Unit.Percentage(100);
            //ReportViewer1.Height = Unit.Percentage(100);
            //ReportViewer1.AsyncRendering = false;
            //ReportViewer1.ShowPrintButton = true;
            //ReportViewer1.ShowParameterPrompts = false;
            //ReportViewer1.ShowCredentialPrompts = false;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/LNTPickupDepositCDP";
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[6];
            par[0] = new ReportParameter("Kioskid", txtsafe.Text);
            par[1] = new ReportParameter("FromDate", txtfromdate.Text);
            par[2] = new ReportParameter("ToDate", txttodate.Text);
            par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }

    }

    private void showreportDMart()
    {

        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            //ReportViewer1.Width = Unit.Percentage(100);
            //ReportViewer1.Height = Unit.Percentage(100);
            //ReportViewer1.AsyncRendering = false;
            //ReportViewer1.ShowPrintButton = true;
            //ReportViewer1.ShowParameterPrompts = false;
            //ReportViewer1.ShowCredentialPrompts = false;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/DemartPickupDepositCDP";
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[6];
            par[0] = new ReportParameter("Kioskid", txtsafe.Text);
            par[1] = new ReportParameter("FromDate", txtfromdate.Text);
            par[2] = new ReportParameter("ToDate", txttodate.Text);
            par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }

    }

    private void showreportMetro()
    {
        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/DepositTxnSummaryMetroCDP";
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[6];
            par[0] = new ReportParameter("Kioskid", txtsafe.Text);
            par[1] = new ReportParameter("FromDate", txtfromdate.Text);
            par[2] = new ReportParameter("ToDate", txttodate.Text);
            par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }

    }

    private void showreportKalyani()
    {
        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/PickupDepositsummaryKalyaniCDP";
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[6];
            par[0] = new ReportParameter("Kioskid", txtsafe.Text);
            par[1] = new ReportParameter("FromDate", txtfromdate.Text);
            par[2] = new ReportParameter("ToDate", txttodate.Text);
            par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }

    }

    private void showreportSTFC()
    {
        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/PickupDepositsummarySTFCCDP";
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[6];
            par[0] = new ReportParameter("Kioskid", txtsafe.Text);
            par[1] = new ReportParameter("FromDate", txtfromdate.Text);
            par[2] = new ReportParameter("ToDate", txttodate.Text);
            par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }

    }

    private void showreportManipal()
    {
        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/PickupDepositsummaryManipalCDP";//pending report
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[6];
            par[0] = new ReportParameter("Kioskid", txtsafe.Text);
            par[1] = new ReportParameter("FromDate", txtfromdate.Text);
            par[2] = new ReportParameter("ToDate", txttodate.Text);
            par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }
    
    }

    private void showreportWamanHari()
    {
        try
        {

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
            ReportViewer1.SizeToReportContent = true;
            ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
            ReportViewer1.ServerReport.ReportPath = "/WamanHariPickupDepositCDP";//pending report
            ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

            ReportParameter[] par = new ReportParameter[6];
            par[0] = new ReportParameter("Kioskid", txtsafe.Text);
            par[1] = new ReportParameter("FromDate", txtfromdate.Text);
            par[2] = new ReportParameter("ToDate", txttodate.Text);
            par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
            par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
            par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
            ReportViewer1.ServerReport.SetParameters(par);

            ReportViewer1.ServerReport.Refresh();


        }
        catch (Exception ex)
        {
        }

    }

    private void showreportIndigo()
    {
        try
        {
            if (ddlindigo.SelectedValue.Equals("1"))
            {
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.SizeToReportContent = true;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
                ReportViewer1.ServerReport.ReportPath = "/IndigoTransactionLogs";//pending report
                ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

                ReportParameter[] par = new ReportParameter[6];
                par[0] = new ReportParameter("Kioskid", txtsafe.Text);
                par[1] = new ReportParameter("FromDate", txtfromdate.Text);
                par[2] = new ReportParameter("ToDate", txttodate.Text);
                par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
                par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
                par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
                ReportViewer1.ServerReport.SetParameters(par);

                ReportViewer1.ServerReport.Refresh();
            }
            else
            {
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.SizeToReportContent = true;
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + System.Configuration.ConfigurationManager.AppSettings["localIP"] + "/" + System.Configuration.ConfigurationManager.AppSettings["ReportServerName"]);
                ReportViewer1.ServerReport.ReportPath = "/IndigoDepositSummary";//pending report
                ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerCredentials(System.Configuration.ConfigurationManager.AppSettings["administrator"], System.Configuration.ConfigurationManager.AppSettings["AdministratorPass"]);

                ReportParameter[] par = new ReportParameter[6];
                par[0] = new ReportParameter("Kioskid", txtsafe.Text);
                par[1] = new ReportParameter("FromDate", txtfromdate.Text);
                par[2] = new ReportParameter("ToDate", txttodate.Text);
                par[3] = new ReportParameter("billtocustomerid1", ddlbilltocustomer.SelectedValue);
                par[4] = new ReportParameter("customerid1", ddlservicecustomer.SelectedValue);
                par[5] = new ReportParameter("Brnachid", ddlbranchname.SelectedValue);
                ReportViewer1.ServerReport.SetParameters(par);

                ReportViewer1.ServerReport.Refresh();
            }



        }
        catch (Exception ex)
        {
        }

    }
}