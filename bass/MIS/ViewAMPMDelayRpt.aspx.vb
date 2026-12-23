Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized
Partial Class REPORT_ViewAMPMDelayRpt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            reportdemo()
        End If
    End Sub
    Sub reportdemo()
        Try
            If Request.QueryString("registertype") = "AMPMDelay" Then
                MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
                MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
                If (Request.QueryString("reporttype").Trim = "route") Then
                    'MyReportViewer.ServerReport.ReportPath = "/rptAMPMDelayByRoute"
                    MyReportViewer.ServerReport.ReportPath = "/AMPMDelayReportByRutes"
                Else
                    'MyReportViewer.ServerReport.ReportPath = "/rptAMPMDelayByEmp"
                    MyReportViewer.ServerReport.ReportPath = "/AMPMDelayReportByRoles"
                End If

                MyReportViewer.ShowCredentialPrompts = False
                MyReportViewer.ShowParameterPrompts = False
                MyReportViewer.ShowPrintButton = True
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(15) {}
                'reportParameterCollection(0) = New ReportParameter("FromDate", Request.QueryString("FromDate"))
                'reportParameterCollection(1) = New ReportParameter("ToDate", Request.QueryString("ToDate"))
                reportParameterCollection(0) = New ReportParameter("zoneid", Request.QueryString("zoneid"))
                reportParameterCollection(1) = New ReportParameter("branchid", Request.QueryString("branchid"))
                reportParameterCollection(2) = New ReportParameter("employeeid", Request.QueryString("employeeid"))
                reportParameterCollection(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                reportParameterCollection(4) = New ReportParameter("todate", Request.QueryString("todate"))
                reportParameterCollection(5) = New ReportParameter("dutyhour", Request.QueryString("dutyhrs").Trim)
                reportParameterCollection(6) = New ReportParameter("ot", Request.QueryString("ot").Trim)
                reportParameterCollection(7) = New ReportParameter("amdelay", Request.QueryString("AMDelay").Trim)
                reportParameterCollection(8) = New ReportParameter("pmdelay", Request.QueryString("PMDelay").Trim)
                reportParameterCollection(9) = New ReportParameter("amdelay_symbol", Request.QueryString("AMDelaycond").Trim)
                reportParameterCollection(10) = New ReportParameter("pmdelay_symbol", Request.QueryString("PMDelaycond").Trim)
                reportParameterCollection(11) = New ReportParameter("dutyhour_symbol", Request.QueryString("dutyhrscond").Trim)
                reportParameterCollection(12) = New ReportParameter("ot_symbol", Request.QueryString("otcond").Trim)
                reportParameterCollection(13) = New ReportParameter("roll", "Off Role")
                reportParameterCollection(14) = New ReportParameter("branchall", Request.QueryString("branchall"))
                reportParameterCollection(15) = New ReportParameter("zoneall", Request.QueryString("zoneall"))
                MyReportViewer.ShowToolBar = True
                MyReportViewer.ShowParameterPrompts = False
                MyReportViewer.ShowCredentialPrompts = False
                MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
                MyReportViewer.ServerReport.Refresh()
            ElseIf Request.QueryString("registertype") = "AttendanceReg" Then
                MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
                MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
                MyReportViewer.ServerReport.ReportPath = "/AttendanceRegisterReport"
                MyReportViewer.ShowCredentialPrompts = False
                MyReportViewer.ShowParameterPrompts = False
                MyReportViewer.ShowPrintButton = True
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(7) {}
                reportParameterCollection(0) = New ReportParameter("zoneid", Request.QueryString("zoneid"))
                reportParameterCollection(1) = New ReportParameter("branchid", Request.QueryString("branchid"))
                reportParameterCollection(2) = New ReportParameter("employeeid", Request.QueryString("employeeid"))
                reportParameterCollection(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                reportParameterCollection(4) = New ReportParameter("todate", Request.QueryString("todate"))
                reportParameterCollection(5) = New ReportParameter("branchall", Request.QueryString("branchall"))
                reportParameterCollection(6) = New ReportParameter("zoneall", Request.QueryString("zoneall"))
                reportParameterCollection(7) = New ReportParameter("roll", Request.QueryString("roll"))
                MyReportViewer.ShowToolBar = True
                MyReportViewer.ShowParameterPrompts = False
                MyReportViewer.ShowCredentialPrompts = False
                MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
                MyReportViewer.ServerReport.Refresh()
            Else
                MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
                MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
                MyReportViewer.ServerReport.ReportPath = "/rptEmpAttendancereport"
                MyReportViewer.ShowCredentialPrompts = False
                MyReportViewer.ShowParameterPrompts = False
                MyReportViewer.ShowPrintButton = True
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(5) {}
                reportParameterCollection(0) = New ReportParameter("zoneid", Request.QueryString("zoneid"))
                reportParameterCollection(1) = New ReportParameter("branchid", Request.QueryString("branchid"))
                reportParameterCollection(2) = New ReportParameter("employeeid", Request.QueryString("employeeid"))
                reportParameterCollection(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                reportParameterCollection(4) = New ReportParameter("todate", Request.QueryString("todate"))
                'reportParameterCollection(5) = New ReportParameter("branchall", Request.QueryString("branchall"))
                'reportParameterCollection(6) = New ReportParameter("zoneall", Request.QueryString("zoneall"))
                reportParameterCollection(5) = New ReportParameter("roll", Request.QueryString("roll"))
                MyReportViewer.ShowToolBar = True
                MyReportViewer.ShowParameterPrompts = False
                MyReportViewer.ShowCredentialPrompts = False
                MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
                MyReportViewer.ServerReport.Refresh()
            End If
        Catch ex As Exception

        End Try

    End Sub
End Class
