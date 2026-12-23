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

Partial Class Run_RS_RPT_ViewRouteSheet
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
    Dim branchid As String
    Dim rundate, serviceid As String
    Dim fromtime, totime As String
    Dim frommin, tomin As String
    Dim brname As String
    Dim custname As String
    Dim timestatus As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                'Put user code to initialize the page here
                If Request.QueryString("style").Equals("HTML") Then
                    ShowReport()
                ElseIf Request.QueryString("style").Equals("PDF") Then
                    ShowReport()
                    showPDF()
                ElseIf Request.QueryString("style").Equals("Excel") Then
                    ShowReport()
                    showEXL()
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

        timestatus = Request.QueryString("timestatus")
        branchid = Request.QueryString("branchid")
        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
        fromtime = Request.QueryString("fromtime")
        totime = Request.QueryString("totime")
        frommin = Request.QueryString("frommin")
        tomin = Request.QueryString("tomin")
        Dim fromdt, todt, fromtm, totm, Reporttype As FormulaFieldDefinition
        'Dim configPath As String = "/bass"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        crReportDocument.Load(Server.MapPath("~/MIS/DaywiseSitereport/DaywiseRpt.rpt"), OpenReportMethod.OpenReportByTempCopy)
        'Me.crReportDocument.SetDatabaseLogon("ebass", "ebass!@#4", "10.195.20.250", "ebass")
        Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
        If branchid <> "-1" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DayWiseSiteTime.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_DayWiseSiteTime.branchid} in [" & branchid & "]")
        ElseIf branchid > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DayWiseSiteTime.branchid} in [" & branchid & "]") Else QryBuilder.Append(" {V_DayWiseSiteTime.branchid} in [" & branchid & "]")
        End If

        If fromdate <> "" And todate <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DayWiseSiteTime.rundate} in Date('" & fromdate & "') to Date('" & todate & "')") Else QryBuilder.Append(" {V_DayWiseSiteTime.rundate} in Date('" & fromdate & "') to Date('" & todate & "')")
        End If

        If Len(fromtime) > 0 And Len(totime) > 0 Then
            If timestatus = "Premise Time" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DayWiseSiteTime.RTime} in (" & frommin & ") to (" & tomin & ")") Else QryBuilder.Append(" {V_DayWiseSiteTime.RTime} in (" & frommin & ") to (" & tomin & ")")
            ElseIf timestatus = "Travel Time" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DayWiseSiteTime.TTime} in (" & frommin & ") to (" & tomin & ")") Else QryBuilder.Append(" {V_DayWiseSiteTime.TTime} in (" & frommin & ") to (" & tomin & ")")
            End If
        End If

            Me.crviewer.SelectionFormula = QryBuilder.ToString
            crReportDocument.Refresh()
            Me.crviewer.ReportSource = crReportDocument

            If fromdate <> "" Then
                fromdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
                fromdt.Text = "'" & ObjCommon.getBritishFormatDate(fromdate) & "'"
            Else
                fromdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
                fromdt.Text = "'" & "ALL" & "'"
            End If

            If todate <> "" Then
                todt = crReportDocument.DataDefinition.FormulaFields.Item("Todate")
                todt.Text = "'" & ObjCommon.getBritishFormatDate(todate) & "'"
            Else
                todt = crReportDocument.DataDefinition.FormulaFields.Item("Todate")
                todt.Text = "'" & "ALL" & "'"
            End If
        If Len(fromtime) <> 0 Then
            fromtm = crReportDocument.DataDefinition.FormulaFields.Item("fromtime")
            fromtm.Text = "'" & fromtime.ToString & "'"
        Else
            fromtm = crReportDocument.DataDefinition.FormulaFields.Item("fromtime")
            fromtm.Text = "'" & "ALL" & "'"
        End If
        If Len(totime) <> 0 Then
            totm = crReportDocument.DataDefinition.FormulaFields.Item("totime")
            totm.Text = "'" & totime.ToString & "'"
        Else
            totm = crReportDocument.DataDefinition.FormulaFields.Item("totime")
            totm.Text = "'" & "ALL" & "'"
        End If

        Reporttype = crReportDocument.DataDefinition.FormulaFields.Item("ReportType")
        Reporttype.Text = "'" & timestatus.ToString() & "'"
        ' Call TrapError(er)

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