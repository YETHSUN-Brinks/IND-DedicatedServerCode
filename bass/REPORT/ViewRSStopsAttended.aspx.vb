Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized
Partial Class REPORT_ViewRSStopsAttended
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       If Not Page.IsPostBack Then
            reportdemo()
        End If
    End Sub
    Sub reportdemo()
        Try
            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            If Request.QueryString("rtype") = 0 Then
                MyReportViewer.ServerReport.ReportPath = "/RSStopsAttendedBranchwise"
            ElseIf Request.QueryString("rtype") = 1 Then
                MyReportViewer.ServerReport.ReportPath = "/RSStopsAttended"
            ElseIf Request.QueryString("rtype") = 2 Then
                MyReportViewer.ServerReport.ReportPath = "/RSStopsAttendedSummary"
            End If

            MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(8) {}
            'reportParameterCollection(0) = New ReportParameter("FromDate", Request.QueryString("FromDate"))
            'reportParameterCollection(1) = New ReportParameter("ToDate", Request.QueryString("ToDate"))
            reportParameterCollection(0) = New ReportParameter("custid", Request.QueryString("custids"))
            reportParameterCollection(1) = New ReportParameter("billtocustid", Request.QueryString("billtocustid"))
            reportParameterCollection(2) = New ReportParameter("branchid", Request.QueryString("bids"))
            reportParameterCollection(3) = New ReportParameter("frommonth", Request.QueryString("frommonth"))
            reportParameterCollection(4) = New ReportParameter("fromyear", Request.QueryString("fromyear"))
            reportParameterCollection(5) = New ReportParameter("tomonth", Request.QueryString("tomonth"))
            reportParameterCollection(6) = New ReportParameter("toyear", Request.QueryString("toyear"))
            reportParameterCollection(7) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
            reportParameterCollection(8) = New ReportParameter("todate", Request.QueryString("todate"))
            MyReportViewer.ShowToolBar = True

            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub
End Class
