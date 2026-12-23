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
    Dim irno As Integer
    Dim destinationcityid As Integer
    Dim consolid As Integer
    Dim chaid As Integer
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim branchid As String
    Dim rundate, serviceid As String
    Dim brname As String
    Dim custname As String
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
        branchid = Request.QueryString("branchid")
        serviceid = Trim(Request.QueryString("srgroup"))
        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
        Dim fromdt, todt As FormulaFieldDefinition
        'Dim configPath As String = "/bass"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        crReportDocument.Load(Server.MapPath("~/MIS/Servicewisereport/Servicewise.rpt"), OpenReportMethod.OpenReportByTempCopy)
        'Me.crReportDocument.SetDatabaseLogon("ebass", "ebass!@#4", "10.195.20.250", "ebass")
        Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
        If branchid <> "-1" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RouteSW.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_RouteSW.branchid} in [" & Session("branchids") & "]")
        ElseIf branchid > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RouteSW.branchid} in [" & branchid & "]") Else QryBuilder.Append(" {V_RouteSW.branchid} in [" & branchid & "]")
        End If

        If serviceid <> "-1" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RouteSW.servicegroupid} in [" & serviceid & "]") Else QryBuilder.Append(" {V_RouteSW.servicegroupid} in [" & serviceid & "]")
        End If

        If fromdate <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RouteSW.rundate} in Date('" & fromdate & "') to Date('" & todate & "')") Else QryBuilder.Append(" {V_RouteSW.rundate} in Date('" & fromdate & "') to Date('" & todate & "')")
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