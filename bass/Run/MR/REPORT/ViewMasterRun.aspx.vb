'Imports CrystalDecisions.CrystalReports.Engine
'Imports CrystalDecisions.Shared
Imports System.Web.Mail
'Imports CrystalDecisions.Web
Imports System
Imports System.Data
Imports System.Text
Imports System.IO
Imports BASS.GlobalValues
Imports System.Web.Configuration
Imports System.Configuration
Imports System.Collections.Generic
Imports Microsoft.Reporting.WebForms

Partial Class ViewMasterRun
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    'Dim crTableLogOnInfo As New TableLogOnInfo
    'Dim crConnectionInfo As New ConnectionInfo
    'Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    'Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    'Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    'Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Dim irno As Integer
    Dim destinationcityid As Integer
    Dim consolid As Integer
    Dim chaid As Integer
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim branchid As Integer
    Dim day As String
    Dim rundate, routno As String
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
                    'showPDF()
                ElseIf Request.QueryString("style").Equals("Excel") Then
                    ShowReport()
                    'showEXL()
                End If
            End If
        Catch ex As Exception
        Finally
            'crReportDocument.Close()
            'crReportDocument.Dispose()
        End Try
    End Sub
    Private Sub showPDF()
        ''crReportDocument.RecordSelectionFormula = qrybuilder.ToString
        'Dim oStream As New MemoryStream
        'oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        'Response.Clear()
        'Response.Buffer = True
        'Page.Response.ContentType = "application/pdf"
        'Response.BinaryWrite(oStream.ToArray())
        'Response.End()
    End Sub

    Private Sub showEXL()
        ''crReportDocument.RecordSelectionFormula = qrybuilder.ToString
        'Dim oStream As New MemoryStream
        'oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
        'Response.Clear()
        'Response.Buffer = False
        'Page.Response.ContentType = "application/vnd.ms-excel"
        'Response.BinaryWrite(oStream.ToArray())
        'Response.End()
    End Sub

    Private Sub ShowReport()
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim dsFlmCallCountDt As New DataSet
        Dim dsFlmCallCountDt1 As New DataSet
        branchid = Convert.ToInt32(Request.QueryString("branchid"))
        routno = Trim(Request.QueryString("routno"))
        day = Trim(Request.QueryString("day"))
        Dim configPath As String = "/bass"


        If branchid = 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_GetMasterRunReport.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" where V_GetMasterRunReport.branchid in (" & Session("branchids") & ")")
        ElseIf branchid > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_GetMasterRunReport.branchid =" & branchid) Else QryBuilder.Append(" where V_GetMasterRunReport.branchid =" & branchid)
        End If

        If routno <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_GetMasterRunReport.routeno in (" & routno & ")") Else QryBuilder.Append(" V_GetMasterRunReport.routeno= in (" & routno & ")")
        End If

        If day <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_GetMasterRunReport.dayno in (" & day & ")") Else QryBuilder.Append(" V_GetMasterRunReport.dayno= in (" & day & ")")
        End If

        Dim sqlquery1 As String = "select * from V_GetMasterRunReport" & QryBuilder.ToString & " ORDER BY  routeno,dayno,atmnumber"

        dsFlmCallCountDt = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sqlquery1)

        'crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
        'crReportDocument.Load(Server.MapPath("\Bass\Run\MR\REPORT\MRun.rpt"), OpenReportMethod.OpenReportByTempCopy)
        ''crReportDocument.Load("C:\Inetpub\wwwroot\BASS\Run\MR\REPORT\MRun.rpt", OpenReportMethod.OpenReportByTempCopy)

        'crConnectionInfo.ServerName = ConfigurationManager.AppSettings("servername")
        'crConnectionInfo.DatabaseName = ConfigurationManager.AppSettings("databasename")
        'crConnectionInfo.UserID = ConfigurationManager.AppSettings("user")
        'crConnectionInfo.Password = ConfigurationManager.AppSettings("Password")

        'crDatabase = crReportDocument.Database
        '' crReportDocument.ReportDocument.SetDatabaseLogon("vehicle", "vehicle", "10.195.20.250,3314", "vehicle")
        'crTables = crDatabase.Tables

        'For Each crTable In crTables
        '    crTableLogOnInfo = crTable.LogOnInfo
        '    crTableLogOnInfo.ConnectionInfo = crConnectionInfo
        '    crTable.ApplyLogOnInfo(crTableLogOnInfo)
        'Next

        'crReportDocument.SetDataSource(dsFlmCallCountDt.Tables(0))

        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local
        ReportViewer1.LocalReport.ReportPath = Server.MapPath("MRun.rdl")

        Dim dataSource As New Microsoft.Reporting.WebForms.ReportDataSource("V_GetMasterRunReport", dsFlmCallCountDt.Tables(0))
        ReportViewer1.LocalReport.DataSources.Add(dataSource)
        ReportViewer1.LocalReport.Refresh()

        'Dim FlmcallisStr As String = " select routeid,timezoneid,dayno,runno,shiftid,masterrunatmid,arrivaltime,servicetypeid,branchcode,branchname,customername,masterrunid,branchid,customerid,landmarkname,locationname,distkmfrombranch,updated,atmid,atmnumber,servicetype,atmsite,atmidforreport,atmsiteforreport,id from V_GetMasterRunAtmStop  where masterrunid in (  " & sqlquery1.Replace("*", "masterrunid") & ") order by arrivaltime"

        'dsFlmCallCountDt1 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, FlmcallisStr)

        'For Each section As CrystalDecisions.CrystalReports.Engine.Section In crReportDocument.ReportDefinition.Sections
        '    'foreach (CrystalDecisions.CrystalReports.Engine.ReportObject reportObject in section.ReportObjects)
        '    For Each reportObject As CrystalDecisions.CrystalReports.Engine.ReportObject In section.ReportObjects
        '        If reportObject.Kind = ReportObjectKind.SubreportObject Then
        '            Dim subReport As SubreportObject = reportObject
        '            'subReport = reportObject
        '            Dim subDocument As ReportDocument = subReport.OpenSubreport(subReport.SubreportName)
        '            subDocument.SetDataSource(dsFlmCallCountDt1.Tables(0))
        '        End If
        '    Next
        'Next

        'crReportDocument.Refresh()
        'Me.crviewer.ReportSource = crReportDocument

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
        'crReportDocument.Close()
        'crReportDocument.Dispose()
    End Sub

    'Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
    '    Response.Redirect("~/Run/MR/REPORT/MRReport.aspx")
    'End Sub
End Class