using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class REPORT_vehicledutyhrs : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ReportDemo();
        }
    }
    private void ReportDemo()
    {

        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote;
        ReportViewer1.ServerReport.ReportServerCredentials = new ReportServerNetworkCredentials();

        ReportViewer1.ServerReport.ReportServerUrl = new Uri(ConfigurationManager.AppSettings["SSRS_ServerName"]);
        ReportViewer1.ServerReport.ReportPath = "/vehicleroutedutyhrs";

        ReportViewer1.ShowPrintButton = true;

        ReportViewer1.ShowToolBar = true;
        ReportViewer1.ShowParameterPrompts = true;
        ReportViewer1.ShowCredentialPrompts = false;
        //ReportViewer1.ServerReport.SetParameters(reportParameterCollection);
        ReportViewer1.ServerReport.Refresh();
    }
}