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

Partial Class REPORTS_viewCDP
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
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            Dim rblShowReport = Request.QueryString("rblShowReport")

            'If rblShowReport = "1" Then
            ReportViewer1.ServerReport.ReportPath = "/rptCDPMISNEWALL"
            'ElseIf rblShowReport = "2" Then
            'ReportViewer1.ServerReport.ReportPath = "/rptCDPCustomerMISNEW"
            'ElseIf rblShowReport = "3" Then
            'ReportViewer1.ServerReport.ReportPath = "/rptCDPGBOCustomerMISNEW"
            'End If



            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(1) {}
            reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
            reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
            ReportViewer1.ShowToolBar = True


            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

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

    'Private Sub ShowReport()
    '    Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    Dim ds As New DataSet

    '    branchid = Request.QueryString("branchid")
    '    branchname = Request.QueryString("branchname")
    '    billtocustomerid = Request.QueryString("billtocustid")
    '    billtocustomer = Request.QueryString("billtocust")
    '    customerid = Request.QueryString("custid")
    '    customername = Request.QueryString("customername")
    '    fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
    '    todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
    '    Dim frommonthf, tomonthf, billcust, branchnam, customernam, billtocust As FormulaFieldDefinition
    '    Dim configPath As String = "/CDP"
    '    Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings

    '    crReportDocument.Load(Server.MapPath("..\Reports\Viewcustdt1.rpt"), OpenReportMethod.OpenReportByTempCopy)

    '    Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

    '    If branchid <> "" Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDP_MIS_DS.branchid} in[" & branchid & "] ") Else QryBuilder.Append(" {V_CDP_MIS_DS.branchid} in[" & branchid & "] ")
    '    Else
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDP_MIS_DS.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_CDP_MIS_DS.branchid} in [" & Session("branchids") & "]")
    '    End If

    '    If billtocustomerid <> "" Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDP_MIS_DS.billtocustomerid}  in  [" & billtocustomerid & "]") Else QryBuilder.Append("{V_CDP_MIS_DS.billtocustomerid}   in  [" & billtocustomerid & "]")
    '    End If

    '    If customerid <> "" Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDP_MIS_DS.customerid}  in  [" & customerid & "]") Else QryBuilder.Append("{V_CDP_MIS_DS.customerid}   in  [" & customerid & "]")
    '    End If
    '    If Trim(fromdate) <> "" And Trim(todate) <> "" Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDP_MIS_DS.pickupdate} in Date('" & fromdate & "') to Date('" & todate & "')") Else QryBuilder.Append(" {V_CDP_MIS_DS.pickupdate} in Date('" & fromdate & "') to Date('" & todate & "')")
    '    End If

    '    Me.CRVcustdetail.SelectionFormula = QryBuilder.ToString
    '    crReportDocument.Refresh()
    '    Me.CRVcustdetail.ReportSource = crReportDocument


    '    frommonthf = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
    '    frommonthf.Text = "'" & Request.QueryString("fromdate").Replace("'", "") & "'"

    '    tomonthf = crReportDocument.DataDefinition.FormulaFields.Item("Todate")
    '    tomonthf.Text = "'" & Request.QueryString("todate") & "'"

    '    If billtocustomerid <> "" Then
    '        billcust = crReportDocument.DataDefinition.FormulaFields.Item("billcust")
    '        billcust.Text = "'" & Request.QueryString("billtocust").Replace("'", "") & "'"
    '    Else
    '        billcust = crReportDocument.DataDefinition.FormulaFields.Item("billcust")
    '        billcust.Text = "'" & "ALL" & "'"
    '    End If
    'End Sub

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
