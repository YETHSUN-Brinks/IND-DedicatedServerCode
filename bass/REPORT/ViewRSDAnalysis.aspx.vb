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

Partial Class ViewRSD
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
    Dim frmonth As String
    Dim fryear As String
    Dim tomonth As String
    Dim toyear As String

    Dim branchid, custid As String

    Dim type, rptview As String
    Dim zoneid As String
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
            Call TrapError(ex)
        End Try
    End Sub
    Private Sub showPDF()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        Response.Clear()
        Response.Buffer = False
        Page.Response.ContentType = "application/pdf"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Private Sub showEXL()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
        Response.Clear()
        Response.Buffer = False
        Page.Response.ContentType = "application/vnd.ms-excel"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub


    Private Sub ShowReport()

        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim ds As New DataSet

        branchid = Request.QueryString("branchid")
        custid = Request.QueryString("cstid")
        zoneid = Request.QueryString("zoneid")
        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
        frmonth = Request.QueryString("frmonth")
        fryear = Request.QueryString("fryear")
        tomonth = Request.QueryString("tomonth")
        toyear = Request.QueryString("toyear")
        type = Request.QueryString("type")
        rptview = Request.QueryString("vtype")

        

        Dim rdate, route, branch As FormulaFieldDefinition
        ''Dim configPath As String = "/BASS"
        'Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings






       
        'Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

        If branchid = "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RS_RouteData.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" where V_RS_RouteData.branchid in (" & Session("branchids") & ")")
        ElseIf branchid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RS_RouteData.branchid in (" & branchid & ")") Else QryBuilder.Append(" where V_RS_RouteData.branchid in (" & branchid & ")")
        End If

        If zoneid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RS_RouteData.zoneid  in  (" & zoneid & ")") Else QryBuilder.Append(" where V_RS_RouteData.zoneid   in  (" & zoneid & ")")
        End If

        'If custid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RS_RouteData.customerid  in  (" & custid & ")") Else QryBuilder.Append(" where V_RS_RouteData.customerid in  (" & custid & ")")
        'End If
        If rptview = 1 Then
            If fromdate <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RS_RouteData.stoprundate between '" & fromdate & "' and '" & todate & "'") Else QryBuilder.Append(" where V_RS_RouteData.stoprundate between '" & fromdate & "' and '" & todate & "'")
            End If
        ElseIf rptview = 2 Then

        End If


        Dim sqlquery As String = "Select * from V_RS_RouteData " & QryBuilder.ToString
        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sqlquery)

        crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()

        If type = 1 Then
            crReportDocument.Load(Server.MapPath("..\Report\rsrpt.rpt"), OpenReportMethod.OpenReportByTempCopy)
        Else
            crReportDocument.Load(Server.MapPath("..\Report\rsrptdtl.rpt"), OpenReportMethod.OpenReportByTempCopy)
        End If


        crReportDocument.SetDataSource(ds.Tables(0))
        'CRVFlmCall.SelectionFormula = QryBuilder.ToString()
        crReportDocument.Refresh()
        crviewer.ReportSource = crReportDocument

        'rdate = crReportDocument.DataDefinition.FormulaFields.Item("rundate")
        'rdate.Text = "'" & Request.QueryString("rundate") & "'"

        'route = crReportDocument.DataDefinition.FormulaFields.Item("Routeno")
        'route.Text = "'" & routeno & "'"

        'branch = crReportDocument.DataDefinition.FormulaFields.Item("Branch")
        'branch.Text = "'" & branchname & "'"

        ObjCommon.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        crReportDocument.Close()
        crReportDocument.Dispose()
    End Sub
End Class