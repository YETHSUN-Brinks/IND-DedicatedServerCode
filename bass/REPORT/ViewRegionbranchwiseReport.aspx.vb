Imports System.Web.Mail
Imports System
Imports System.Data
Imports System.Text
Imports System.IO
Imports BASS.GlobalValues
Imports System.Web.Configuration
Imports System.Configuration
Imports System.Collections.Generic
Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized
Partial Class REPORT_ViewRegionbranchwiseReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                Call ShowReport()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub ShowReport()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim strReportName As String
        Dim branchname As String
        Dim Regionname As String
        Dim MonthYear As String

        branchname = Request.QueryString("branchname")
        Regionname = Request.QueryString("Regionname")
        MonthYear = Request.QueryString("MonthYear")
        strReportName = "ProductivityMetricsReport"
        Dim reportth As String = ""
        Try
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials()
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            ReportViewer1.ServerReport.ReportPath = "/" & strReportName
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
            reportParameterCollection(0) = New ReportParameter("Branch", branchname)
            reportParameterCollection(1) = New ReportParameter("Region", Regionname)
            reportParameterCollection(2) = New ReportParameter("Months", MonthYear)
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()
        Catch er As Exception
            TrapError(er)
        Finally
            objcommon.Dispose()
        End Try
    End Sub

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub

    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub
End Class
