
Imports Microsoft.Reporting.WebForms
Partial Class BASS_ClientBin_Reports_ATMWiseHubDataRequirement
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
        MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
        MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
        MyReportViewer.ServerReport.ReportPath = "/ATMWiseHubRequirement"
        MyReportViewer.ShowCredentialPrompts = False
        MyReportViewer.ShowParameterPrompts = False
        MyReportViewer.ShowPrintButton = True
        Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}

        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

        reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
        reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustomerid"))
        reportParameterCollection(2) = New ReportParameter("servicecustomerid", Request.QueryString("servicecustomerid"))
        reportParameterCollection(3) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
        reportParameterCollection(4) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))

        MyReportViewer.ShowToolBar = True

        MyReportViewer.ShowParameterPrompts = False
        MyReportViewer.ShowCredentialPrompts = False
        MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
        MyReportViewer.ServerReport.Refresh()
    End Sub
End Class
