
Partial Class REPORT_StopDataWithLastPickupDate
    Inherits System.Web.UI.Page



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials()
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            ReportViewer1.ServerReport.ReportPath = "/StopDataWithLastPickupDate"
            ReportViewer1.ServerReport.Refresh()
        End If

    End Sub

End Class