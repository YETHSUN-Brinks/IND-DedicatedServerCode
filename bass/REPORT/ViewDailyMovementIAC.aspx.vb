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

Partial Class REPORTS_ViewDailyMovementIAC
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Dim irno As Integer
    Dim destinationcityid As Integer
    Dim consolid As Integer
    Dim chaid As Integer
    Dim hours As String
    Dim minutes As Integer
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim billtocustomerid As String
    Dim branchid, branchname, customername, billtocustomer As String
    Dim rundate, runno As String
    Dim brname As String
    Dim custname As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                'If Request.QueryString("style").Equals("HTML") Then
                '    ShowReport()
                'ElseIf Request.QueryString("style").Equals("PDF") Then
                '    ShowReport()
                '    showPDF()
                'ElseIf Request.QueryString("style").Equals("Excel") Then
                '    ShowReport()
                '    showEXL()
                'End If
                Call reportdemo()
            End If
        Catch ex As Exception


        End Try
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(5) {}
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))


            'Dim FromDtTm = Request.QueryString("FromDtTm")
            'Dim ToDtTm = Request.QueryString("ToDtTm")
            'Dim WhereClause = Request.QueryString("WhereClause")


            Dim FromDtTm = Request.QueryString("FromDtTm")
            Dim ToDtTm = Request.QueryString("ToDtTm")
            Dim Regionids = Request.QueryString("regionid")
            Dim Branchids = Request.QueryString("branchid")
            Dim Billtocustomer = Request.QueryString("billtocustid")
            Dim Customerids = Request.QueryString("customerids")
            'Dim reporttype = Request.QueryString("reporttype")


            'Dim result As SqlDataReader = objcommon.GetReportName(billtocustid)
            'If (result.HasRows) Then
            '    If rblShowReport = "1" Then
            '        Do While result.Read
            'If (reporttype = "Summary") Then
            ReportViewer1.ServerReport.ReportPath = "/IACDailyMovementRpt"
            'ElseIf (reporttype = "Active") Then
            'ReportViewer1.ServerReport.ReportPath = "/ActiveAtmDetail"
            'ElseIf (reporttype = "HandOver") Then
            'ReportViewer1.ServerReport.ReportPath = "/ActiveAtmHandOverDetail"
            'ElseIf (reporttype = "TakeOver") Then
            'ReportViewer1.ServerReport.ReportPath = "/ActiveAtmTakeOverDetail"
            'End If

            'Loop
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            'Dim reportParameterCollection As ReportParameter() = New ReportParameter(0) {}

            'reportParameterCollection(0) = New ReportParameter("WhereClause", Request.QueryString("WhereClause"))
            'reportParameterCollection(1) = New ReportParameter("FromDate", objcommon.GetUSFormatDate(Request.QueryString("FromDtTm")))
            'reportParameterCollection(2) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("ToDtTm")))
            'ReportViewer1.ShowToolBar = True

            reportParameterCollection(0) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("FromDtTm")))
            reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustid"))
            reportParameterCollection(2) = New ReportParameter("branchids", Request.QueryString("branchid"))
            reportParameterCollection(3) = New ReportParameter("customerid", Request.QueryString("customerids"))
            reportParameterCollection(4) = New ReportParameter("zoneid", Regionids)
            reportParameterCollection(5) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("ToDtTm")))
            ReportViewer1.ShowToolBar = True



            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()
        Catch ex As Exception

        Finally
            objcommon.Dispose()
        End Try
    End Sub
    Private Sub showPDF()
        crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/pdf"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub

    Private Sub showEXL()
        crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/vnd.ms-excel"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub



    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub

    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        crReportDocument.Close()
        crReportDocument.Dispose()
    End Sub
End Class
