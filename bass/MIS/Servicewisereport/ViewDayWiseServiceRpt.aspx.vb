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

Partial Class ViewDayWiseServiceRpt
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
    Dim rundate, kmrun, hrs, mins, time As String
    Dim flag As Boolean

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
            'Call TrapError(ex)
            'Response.Redirect(Server.MapPath("~/Blankpage.aspx"))

        Finally

        End Try
    End Sub
    Private Sub showPDF()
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
        Dim dsReportData As New DataSet
        Dim period As FormulaFieldDefinition
        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))

        'branchid = Request.QueryString("branchid")
        'Dim customerid = Request.QueryString("custid")
        'Dim Service = Request.QueryString("Service")

        'Dim ServiceGroup = Request.QueryString("ServiceGroup")
        'Dim ServiceSubGroup = Request.QueryString("ServiceSubGroup")


       
        Dim radio = Request.QueryString("chk")
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        'If branchid = "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" and  V_RouteServiceStatistic_Rpt.branchid in (" & Session("branchids") & ")")
        'ElseIf branchid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" and  V_RouteServiceStatistic_Rpt.branchid in (" & branchid & ")")
        'End If

        'If customerid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.customerid in (" & customerid & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.customerid in (" & customerid & ")")
        'End If

        ''''' NEW CHANGES
        'If ServiceGroup <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicegroupid in (" & ServiceGroup & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicegroupid in (" & ServiceGroup & ")")
        'End If
        'If ServiceSubGroup <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicesubgroupid in (" & ServiceSubGroup & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicesubgroupid in (" & ServiceSubGroup & ")")
        'End If
        'If Service <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicetypeid in (" & Service & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicetypeid in (" & Service & ")")
        'End If
        ''''' NEW CHANGES

        'If QryBuilder.Length > 0 Then QryBuilder.Append(" and rundate between '" & fromdate & "' and '" & todate & "'") Else QryBuilder.Append(" and rundate between '" & fromdate & "' and '" & todate & "'")

        'dsReportData = GetReportData(QryBuilder.ToString, "SP_DayWiseServiceReport")
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        dsReportData = GetReportData(Session("Query"), "SP_DayWiseServiceReport")
        Session("Query") = Nothing
        crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
        If radio = 0 Then
            crReportDocument.Load(Server.MapPath("~/MIS/Servicewisereport/DayWiseServiceOffered.rpt"), OpenReportMethod.OpenReportByTempCopy)
        Else
            crReportDocument.Load(Server.MapPath("~/MIS/Servicewisereport/MonthWiseServiceOffered.rpt"), OpenReportMethod.OpenReportByTempCopy)
        End If

        crReportDocument.SetDataSource(dsReportData.Tables(0))
        If dsReportData.Tables(0).Rows.Count > 1 Then
            flag = True
            crReportDocument.Refresh()
            crviewer.ReportSource = crReportDocument
            period = crReportDocument.DataDefinition.FormulaFields.Item("period")
            period.Text = "'" & Request.QueryString("fromdate") & " To " & Request.QueryString("todate") & "'"
        Else
            flag = False
        End If
    End Sub

    Private Function GetReportData(ByVal StrQuery As String, ByVal SP_Name As String) As DataSet
        Dim sqlparam(2) As SqlParameter
        Dim ds As New DataSet
        sqlparam(0) = New SqlParameter("@whereclause", StrQuery)
        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, SP_Name, sqlparam)
        Return ds
    End Function

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        'Server.Transfer(ERROR_PAGE)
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