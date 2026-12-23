Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized
Partial Class REPORT_ViewFuelStopRpt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            reportdemo()
        End If
    End Sub
    Sub reportdemo()
        Try
            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            If (Request.QueryString("reporttype") = "stop") Then
                MyReportViewer.ServerReport.ReportPath = "/FuelByStopRpt"
            Else
                MyReportViewer.ServerReport.ReportPath = "/FuelByServiceTypeRpt"
            End If

            MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(8) {}
            reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
            reportParameterCollection(1) = New ReportParameter("servicegroupid", "11")
            reportParameterCollection(2) = New ReportParameter("servicesubgroupid", Request.QueryString("servicesubgrpid").Trim)
            reportParameterCollection(3) = New ReportParameter("servicetypeid", Request.QueryString("servicetype").Trim)
            reportParameterCollection(4) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
            reportParameterCollection(5) = New ReportParameter("todate", Request.QueryString("todate"))
            reportParameterCollection(6) = New ReportParameter("stopatmname", Request.QueryString("stopname").Trim)
            reportParameterCollection(7) = New ReportParameter("branchname", Request.QueryString("branch"))
            reportParameterCollection(8) = New ReportParameter("servicesubgroup", Request.QueryString("servicesubgrp").Trim)

            MyReportViewer.ShowToolBar = True

            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub
End Class
