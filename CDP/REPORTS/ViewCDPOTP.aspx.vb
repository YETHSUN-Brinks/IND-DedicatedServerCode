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

Partial Class REPORTS_ViewCDPOTP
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
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim branchid, branchname As String
    Dim rundate, runno As String
    Dim brname As String
    Dim custname As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then


                ShowReport()

            End If
        Catch ex As Exception
            ' Call TrapError(ex)

        End Try
    End Sub
    Private Sub showPDF()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/pdf"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Private Sub showEXL()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/vnd.ms-excel"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Private Sub ShowReport()
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim dsBranchWise As New DataSet
        Dim ds As New DataSet

        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        Dim branchid = Request.QueryString("branchid")
        Dim customerid As String = Session("customerid")
        Dim billtocustomerid As String = Session("Billtocustomerid")
        Dim zoneid As String = Session("Zoneid")



        'Dim count As String = Trim(Request.QueryString("count"))
        Dim branchname1 = Session("branchname")
        fromdate = Request.QueryString("fromdate")
        'todate = Request.QueryString("todate")
        'Dim configPath As String = "/CDP"

        'If branchid = "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in(" & Session("branchids") & ")") Else QryBuilder.Append(" WHERE branchid in (" & Session("branchids") & ")")
        'ElseIf branchid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in (" & branchid & ")") Else QryBuilder.Append(" WHERE branchid in (" & branchid & ")")
        'End If
        'If customerid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and customerid in (" & customerid & ")") Else QryBuilder.Append(" WHERE customerid  in (" & customerid & ")")
        'End If


        'Dim sqlParams(5) As SqlParameter
        'sqlParams(0) = New SqlParameter("@zoneid", Zoneid)
        'sqlParams(1) = New SqlParameter("@branchids", branchid)
        'sqlParams(2) = New SqlParameter("@billtocustomerid", billtocustomerid)
        'sqlParams(3) = New SqlParameter("@customerid", customerid)
        'sqlParams(4) = New SqlParameter("@date", fromdate)

        'ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_get_OTP_DCPDatails", sqlParams)

        'crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
        'crReportDocument.Load(Server.MapPath("..\OTP_CDPDatails.rpt"), OpenReportMethod.OpenReportByTempCopy)
        'Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
        'crReportDocument.SetDataSource(ds.Tables(0))

        'fdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        'fdt.Text = "'" & GetDateTime(fromdate) & "'"


        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
        ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
        ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))



        Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(5) {}



        ReportViewer1.ServerReport.ReportPath = "/OTP_DCPDatails"


        Dim param As New Microsoft.Reporting.WebForms.ReportParameter("paramBranch")
        Dim p1 As String = branchname1

        Dim p2() As String = p1.Split(",")
        param.Values.AddRange(p2)



        ReportViewer1.ShowCredentialPrompts = False
        ReportViewer1.ShowParameterPrompts = False


        ReportViewer1.ShowPrintButton = True


        reportParameterCollection1(0) = New ReportParameter("zoneid", zoneid)
        reportParameterCollection1(1) = New ReportParameter("branchids", branchid)
        reportParameterCollection1(2) = New ReportParameter("billtocustomerid", billtocustomerid)
        reportParameterCollection1(3) = New ReportParameter("customerid", customerid)
        reportParameterCollection1(4) = New ReportParameter("date", fromdate)
        reportParameterCollection1(5) = New ReportParameter("paramBranch", p2)



        ReportViewer1.ShowToolBar = True
        ReportViewer1.ShowParameterPrompts = False


        ReportViewer1.ShowCredentialPrompts = False
        ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
        ReportViewer1.ServerReport.Refresh()




    End Sub
    Public Function GetDateTime(ByVal Date1 As DateTime) As String
        Return Format(Date1, "d MMM  yyyy")
    End Function
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        crReportDocument.Close()
        crReportDocument.Dispose()
    End Sub
End Class


