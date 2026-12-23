Imports Microsoft.Reporting.WebForms
Imports System.Configuration


Partial Class BASS_ClientBin_Reports_CommonReportViewer
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim reportname As String
            reportname = Request.QueryString("reporturl")
            Dim reportth As String = ""
         
            MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True

            If Request.QueryString("showmonthid") = 0 Then
                MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                Dim rptServerNetworkCredentials As New ReportServerNetworkCredentials()
                rptServerNetworkCredentials.IsAdminServer = True
                MyReportViewer.ServerReport.ReportServerCredentials = rptServerNetworkCredentials

                MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS1_ServerName"))
                MyReportViewer.ServerReport.ReportPath = "/" & Request.QueryString("reporturl")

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


            ElseIf Request.QueryString("showmonthid") = 1 Then
                If reportname = "FSSATMSBI" Then
                    MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                    MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials(reportname, reportth)
                    MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://10.195.20.185/ReportServer")
                    MyReportViewer.ServerReport.ReportPath = "/" & Request.QueryString("reporturl")
                    Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
                    reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                    reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustomerid"))
                    reportParameterCollection(2) = New ReportParameter("servicecustomerid", Request.QueryString("servicecustomerid"))
                    reportParameterCollection(3) = New ReportParameter("monthid", Request.QueryString("month"))
                    reportParameterCollection(4) = New ReportParameter("yearid", Request.QueryString("year"))

                    MyReportViewer.ShowToolBar = True

                    MyReportViewer.ShowParameterPrompts = False
                    MyReportViewer.ShowCredentialPrompts = False
                    MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
                    MyReportViewer.ServerReport.Refresh()

                ElseIf reportname = "RPT_ATMConsumableConsumptionReport_Diebold" Then
                    MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                    MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials(reportname, reportth)
                    MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
                    MyReportViewer.ServerReport.ReportPath = "/" & Request.QueryString("reporturl")
                    Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
                    reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                    reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustomerid"))
                    reportParameterCollection(2) = New ReportParameter("servicecustomerid", Request.QueryString("servicecustomerid"))
                    reportParameterCollection(3) = New ReportParameter("monthid", Request.QueryString("month"))
                    reportParameterCollection(4) = New ReportParameter("yearid", Request.QueryString("year"))

                    MyReportViewer.ShowToolBar = True
                    MyReportViewer.ShowParameterPrompts = False
                    MyReportViewer.ShowCredentialPrompts = False
                    MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
                    MyReportViewer.ServerReport.Refresh()

                ElseIf reportname = "FSSATMICICI" Then
                    MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                    MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials(reportname, reportth)
                    MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://10.195.20.185/ReportServer")
                    MyReportViewer.ServerReport.ReportPath = "/" & Request.QueryString("reporturl")
                    Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
                    reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                    reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustomerid"))
                    reportParameterCollection(2) = New ReportParameter("servicecustomerid", Request.QueryString("servicecustomerid"))
                    reportParameterCollection(3) = New ReportParameter("monthid", Request.QueryString("month"))
                    reportParameterCollection(4) = New ReportParameter("yearid", Request.QueryString("year"))

                    MyReportViewer.ShowToolBar = True
                    MyReportViewer.ShowParameterPrompts = False
                    MyReportViewer.ShowCredentialPrompts = False
                    MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
                    MyReportViewer.ServerReport.Refresh()




                Else
                    MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                    Dim rptServerNetworkCredentials As New ReportServerNetworkCredentials()
                    rptServerNetworkCredentials.IsAdminServer = True
                    MyReportViewer.ServerReport.ReportServerCredentials = rptServerNetworkCredentials
                    MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS1_ServerName"))
                    MyReportViewer.ServerReport.ReportPath = "/" & Request.QueryString("reporturl")
                    Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
                    reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                    reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustomerid"))
                    reportParameterCollection(2) = New ReportParameter("servicecustomerid", Request.QueryString("servicecustomerid"))
                    reportParameterCollection(3) = New ReportParameter("monthid", Request.QueryString("month"))
                    reportParameterCollection(4) = New ReportParameter("yearid", Request.QueryString("year"))
                    MyReportViewer.ShowToolBar = True
                    MyReportViewer.ShowParameterPrompts = False
                    MyReportViewer.ShowCredentialPrompts = False
                    MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
                    MyReportViewer.ServerReport.Refresh()
                End If


            End If
        End If

    End Sub
End Class
