Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Web.Mail
Imports CrystalDecisions.Web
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
Partial Class Report_viewIncentivedata
    Inherits System.Web.UI.Page
    Dim fromdate As String
    Dim todate As String
    Dim branchid As String
    Dim brname As String
    Dim isHist As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Page.Title = Request.QueryString("RptTitle")
            If Not Page.IsPostBack Then

                Call reportdemo()


            End If
        Catch ex As Exception
        End Try
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

        Dim strReportName As String
        Dim isHist As String

        Dim branchid As String


        Dim sb As New StringBuilder
        Dim fromdate As Date
        Dim todate As Date

        'fromdate = objcommon.GetUSFormatDate(Request.QueryString("fromdate"))
        'todate = objcommon.GetUSFormatDate(Request.QueryString("todate"))
        fromdate = Request.QueryString("fromdate")
        todate = Request.QueryString("todate")
        branchid = Request.QueryString("branchids")
        isHist = Request.QueryString("isHist")
        strReportName = "Incentivedata"

        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
        ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
        ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
        'ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRSServerName_dba"))
        ReportViewer1.ServerReport.ReportPath = "/" & strReportName
        ReportViewer1.ShowCredentialPrompts = False
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ShowPrintButton = True

        Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
        reportParameterCollection(0) = New ReportParameter("branchid", branchid)
        reportParameterCollection(1) = New ReportParameter("fromdate", fromdate)
        reportParameterCollection(2) = New ReportParameter("todate", todate)
        reportParameterCollection(3) = New ReportParameter("ID3mancrew", isHist)

        ReportViewer1.ShowToolBar = True
        ReportViewer1.ShowParameterPrompts = False
        ReportViewer1.ShowCredentialPrompts = False
        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
        ReportViewer1.ServerReport.Refresh()


    End Sub
End Class
