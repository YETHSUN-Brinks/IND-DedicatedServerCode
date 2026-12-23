using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Microsoft.Reporting.WebForms;
public partial class BurialAccount_ViewReconStatement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                reportdemo();
            }
        }
        catch (Exception)
        {
            
            throw;
        }
    }

    private void reportdemo()
    {
        try
        {
                ReportParameter[] reportParameterCollection1 = new ReportParameter[4];
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
                ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerNetworkCredentials();
                ReportViewer1.ServerReport.ReportServerUrl = new Uri("http://" + ConfigurationManager.AppSettings["localIP"] + "/" + ConfigurationManager.AppSettings["ReportServerName"]);
                ReportViewer1.ServerReport.ReportPath = "/BurialReconStatement";
                ReportViewer1.ShowCredentialPrompts = false ;
                ReportViewer1.ShowParameterPrompts = false;
                ReportViewer1.ShowPrintButton = true ;

                reportParameterCollection1[0] = new ReportParameter("BillingcustomerId", Request.QueryString["billcustid"]);
                reportParameterCollection1[1] = new ReportParameter("CustomerIds", Request.QueryString["custmerids"]);
                reportParameterCollection1[2] = new ReportParameter("BranchIds", Request.QueryString["brinchids"]);
                reportParameterCollection1[3] = new ReportParameter("pickupdate", Request.QueryString["date"]);
                ReportViewer1.ShowToolBar = true;
                ReportViewer1.ShowParameterPrompts = false;
                ReportViewer1.ShowCredentialPrompts = false;
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection1);
                ReportViewer1.ServerReport.Refresh();
        }
        catch (Exception)
        {
            
            throw;
        }
    }
}