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

Partial Class ViewVehicleUL
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
  

    Dim vehicleid As String
    Dim branchid, branchname, billcustomerid, cstid, sgroup As String
    Dim rundate, routeno As String
    Dim brname, type As String
    Dim custname As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                If Request.QueryString("style").Equals("HTML") Then
                    ShowReport()
                ElseIf Request.QueryString("style").Equals("PDF") Then
                    ShowReport()
                    showPDF()
                ElseIf Request.QueryString("style").Equals("EXCEL") Then
                    ShowReport()
                    showEXL()
                End If
            End If
        Catch ex As Exception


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
        branchname = Request.QueryString("bname")
        routeno = Request.QueryString("routeno")
        rundate = ObjCommon.GetUSFormatDate(Request.QueryString("rundate"))
        billcustomerid = Request.QueryString("bcust")
        cstid = Request.QueryString("scust")
        type = Request.QueryString("type")
        sgroup = Request.QueryString("sgroup")

        Dim rdate, route, branch As FormulaFieldDefinition
        Dim configPath As String = "/BASS"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings


        If type = 0 Then
            crReportDocument.Load(Server.MapPath("..\Report\Rsdreport.rpt"), OpenReportMethod.OpenReportByTempCopy)
        Else
            crReportDocument.Load(Server.MapPath("..\Report\Rsdreportservice.rpt"), OpenReportMethod.OpenReportByTempCopy)
        End If


        Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

        If branchid = "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RSDreport.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_RSDreport.branchid} in [" & Session("branchids") & "]")
        ElseIf branchid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RSDreport.branchid} in [" & branchid & "]") Else QryBuilder.Append(" {V_RSDreport.branchid} in [" & branchid & "]")
        End If

        If routeno <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RSDreport.routeid}  in  [" & routeno & "]") Else QryBuilder.Append("{V_RSDreport.routeid}   in  [" & routeno & "]")
        End If

        If billcustomerid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RSDreport.billtocustomerid}  in  [" & billcustomerid & "]") Else QryBuilder.Append("{V_RSDreport.billtocustomerid}   in  [" & billcustomerid & "]")
        End If

        If cstid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RSDreport.customerid}  in  [" & cstid & "]") Else QryBuilder.Append("{V_RSDreport.customerid}   in  [" & cstid & "]")
        End If

        If sgroup <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RSDreport.servicegroupid}  in  [" & sgroup & "]") Else QryBuilder.Append("{V_RSDreport.servicegroupid}   in  [" & sgroup & "]")
        End If

        If Trim(rundate) <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_RSDreport.rundate} = Date('" & rundate & "')") Else QryBuilder.Append(" {V_RSDreport.rundate} = Date('" & rundate & "')")
        End If

        Me.crviewer.SelectionFormula = QryBuilder.ToString
        crReportDocument.Refresh()
        Me.crviewer.ReportSource = crReportDocument

        rdate = crReportDocument.DataDefinition.FormulaFields.Item("date")
        rdate.Text = "'" & Request.QueryString("rundate") & "'"

        'route = crReportDocument.DataDefinition.FormulaFields.Item("Routeno")
        'route.Text = "'" & routeno & "'"

        branch = crReportDocument.DataDefinition.FormulaFields.Item("branch")
        branch.Text = "'" & branchname & "'"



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