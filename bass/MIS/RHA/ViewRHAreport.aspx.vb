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
Imports Microsoft.Reporting.WebForms

Partial Class ViewRHAreport
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument

    Dim fromdate As String
    Dim todate As String
    Dim branchid, vehicleOptionid As String
    Dim rundate, kmrun, hrs, mins, frmtime, totime As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try


            Me.Title = "Route Header Analysis Report - Routewise"
            If Not Page.IsPostBack Then
                'Put user code to initialize the page here
                If Request.QueryString("style").Equals("HTML") Then
                    ShowReport()
                ElseIf Request.QueryString("style").Equals("PDF") Then
                    ShowReport()
                    'showPDF()
                ElseIf Request.QueryString("style").Equals("Excel") Then
                    ShowReport()
                    'showEXL()
                End If
            End If
        Catch ex As Exception
        Finally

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
    Private Sub ShowReport()

        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim isop, kmtorun, isexceed As String
        isop = Request.QueryString("op")
        branchid = Request.QueryString("branchid")

        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
        kmrun = Request.QueryString("frmkm")
        kmtorun = Request.QueryString("tokm")
        frmtime = Request.QueryString("frmtime")
        totime = Request.QueryString("totime")
        isexceed = Request.QueryString("exceed")
        vehicleOptionid = Request.QueryString("vehicleoptid")

        If branchid <> "-1" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" WHERE branchid IN (" & branchid & ")")
        ElseIf branchid > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND branchid in (" & branchid & ")") Else QryBuilder.Append(" WHERE branchid IN (" & branchid & ")")
        End If
        If fromdate <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND CAST(rundate AS DATE) BETWEEN CAST('" & fromdate & "' AS DATE) AND CAST('" & todate & "' AS DATE)") Else QryBuilder.Append(" WHERE CAST(rundate AS DATE) = CAST('" & fromdate & "' AS DATE)")
        End If
        If kmrun > 0 Then
            If isop = "1" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND km > " & kmrun) Else QryBuilder.Append(" WHERE km >" & kmrun)
            ElseIf isop = "2" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND km < " & kmrun) Else QryBuilder.Append(" WHERE km <" & kmrun)
            ElseIf isop = "3" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND km >= " & kmrun) Else QryBuilder.Append(" WHERE km >=" & kmrun)
            ElseIf isop = "4" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND km <= " & kmrun) Else QryBuilder.Append(" WHERE km <=" & kmrun)
            ElseIf isop = "5" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND km = " & kmrun) Else QryBuilder.Append(" WHERE km =" & kmrun)
            ElseIf isop = "6" AndAlso kmtorun > 0 Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND km BETWEEN " & kmrun & " AND " & kmtorun) Else QryBuilder.Append(" WHERE km between " & kmrun & " AND " & kmtorun)
            End If

        End If
        If frmtime > 0 Then
            If isop = "1" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND otmin > " & frmtime) Else QryBuilder.Append(" WHERE otmin > " & frmtime)
            ElseIf isop = "2" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND otmin < " & frmtime) Else QryBuilder.Append(" WHERE otmin > " & frmtime)
            ElseIf isop = "3" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND otmin >= " & frmtime) Else QryBuilder.Append(" WHERE otmin > " & frmtime)
            ElseIf isop = "4" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND otmin <= " & frmtime) Else QryBuilder.Append(" WHERE otmin > " & frmtime)
            ElseIf isop = "5" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND otmin = " & frmtime) Else QryBuilder.Append(" WHERE otmin > " & frmtime)
            ElseIf isop = "6" AndAlso totime > 0 Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND otmin BETWEEN " & frmtime & " AND " & totime) Else QryBuilder.Append(" WHERE otmin between " & frmtime & " AND " & totime)
            End If

        End If
        If vehicleOptionid <> "-1" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND vehicleoptionid in (" & vehicleOptionid & ")") Else QryBuilder.Append(" WHERE vehicleoptionid in (" & vehicleOptionid & ")")
        ElseIf vehicleOptionid > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND vehicleoptionid in (" & vehicleOptionid & ")") Else QryBuilder.Append(" WHERE vehicleoptionid in (" & vehicleOptionid & ")")
        End If
        If isexceed = "1" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND tot >" & 510) Else QryBuilder.Append(" WHERE tot > " & 510)
        ElseIf isexceed = "2" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" AND tot <=" & 510) Else QryBuilder.Append(" WHERE tot <=" & 510)
            'ElseIf isexceed = "3" Then
            '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RHANew.tot} in [" & vehicleOptionid & "]") Else QryBuilder.Append(" {V_RHANew.vehicleoptionid} in [" & vehicleOptionid & "]")

        End If
     
        Try

            rv.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            rv.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials()
            rv.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName").ToString())
            rv.ServerReport.ReportPath = "/RHARoutewise_RPT"
            rv.ShowCredentialPrompts = False
            rv.ShowParameterPrompts = False
            rv.ShowPrintButton = True
            Dim reportParameterCollection(2) As ReportParameter

            reportParameterCollection(0) = New ReportParameter("whereclause", QryBuilder.ToString())
            reportParameterCollection(1) = New ReportParameter("frmDate", fromdate)
            reportParameterCollection(2) = New ReportParameter("toDate", todate)

            rv.ShowToolBar = True
            rv.ShowParameterPrompts = False
            rv.ShowCredentialPrompts = False
            rv.ServerReport.SetParameters(reportParameterCollection)
            rv.ServerReport.Refresh()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
        'Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        'branchid = Request.QueryString("branchid")
        'fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        'todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
        'kmrun = Request.QueryString("km")
        'hrs = Request.QueryString("hours")
        'mins = Request.QueryString("min")
        'If hrs = "--Select--" And mins = "--Select--" Then
        '    hrs = 0
        '    mins = 0
        'End If
        'time = Convert.ToInt32(hrs) * 60 + Convert.ToInt32(mins)
        'Dim fromdt, todt As FormulaFieldDefinition
        ''Dim configPath As String = "/bass"
        'Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        'crReportDocument.Load(Server.MapPath("~/MIS/RHA/RHArptNew.rpt"), OpenReportMethod.OpenReportByTempCopy)
        ''Me.crReportDocument.SetDatabaseLogon("ebass", "ebass!@#4", "10.195.20.250", "ebass")
        'Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

        'If branchid <> "-1" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RHANew.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_RHANew.branchid} in [" & branchid & "]")
        'ElseIf branchid > 0 Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RHANew.branchid} in [" & branchid & "]") Else QryBuilder.Append(" {V_RHANew.branchid} in [" & branchid & "]")
        'End If
        'If fromdate <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RHANew.rundate} in Date('" & fromdate & "') to Date('" & todate & "')") Else QryBuilder.Append(" {V_RHANew.rundate} in Date('" & fromdate & "') to Date('" & todate & "')")
        'End If
        'If kmrun > 0 Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RHANew.Km} > " & kmrun) Else QryBuilder.Append(" {V_RHANew.Km} >" & kmrun)
        'End If
        'If hrs > 0 Or mins > 0 Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RHANew.traveledtime} > " & time) Else QryBuilder.Append(" {V_RHANew.traveledtime} > " & time)
        'End If
        'Me.crviewer.SelectionFormula = QryBuilder.ToString
        'crReportDocument.Refresh()
        'Me.crviewer.ReportSource = crReportDocument

        'If fromdate <> "" Then
        '    fromdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        '    fromdt.Text = "'" & ObjCommon.getBritishFormatDate(fromdate) & "'"
        'Else
        '    fromdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        '    fromdt.Text = "'" & "ALL" & "'"
        'End If

        'If todate <> "" Then
        '    todt = crReportDocument.DataDefinition.FormulaFields.Item("todate")
        '    todt.Text = "'" & ObjCommon.getBritishFormatDate(todate) & "'"
        'Else
        '    todt = crReportDocument.DataDefinition.FormulaFields.Item("todate")
        '    todt.Text = "'" & "ALL" & "'"
        'End If

        '' Call TrapError(er)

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