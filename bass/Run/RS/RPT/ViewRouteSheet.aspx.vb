Imports System.Web.Mail
Imports System
Imports System.Data
Imports System.Text
Imports System.IO
Imports BASS.GlobalValues
Imports System.Web.Configuration
Imports System.Configuration
Imports System.Collections.Generic
Imports Microsoft.Reporting.WebForms

Partial Class Run_RS_RPT_ViewRouteSheet
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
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
    Dim branchid As String
    Dim rundate, runno As String
    Dim brname As String
    Dim custname As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                ShowReportSSRS()

                'Put user code to initialize the page here
                'If Request.QueryString("rpttype") = "SSRSRouteSheet" Then
                '    ShowReportSSRS()
                'ElseIf Request.QueryString("rpttype") = "CryRouteSheet" Then
                '    If Request.QueryString("style").Equals("HTML") Then
                '        ShowReport()
                '    ElseIf Request.QueryString("style").Equals("PDF") Then
                '        ShowReport()
                '        showPDF()
                '    ElseIf Request.QueryString("style").Equals("Excel") Then
                '        ShowReport()
                '        showEXL()
                '    End If
                'End If
            End If
        Catch ex As Exception
        Finally

        End Try
    End Sub
    Public Function GetConnectionString() As String
        Return ConfigurationManager.ConnectionStrings(Request.QueryString("yr") & "_Report").ConnectionString.ToString()
    End Function

    Private Sub ShowReportSSRS()


        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            branchid = Convert.ToInt32(Request.QueryString("branchid"))

            rundate = objcommon.GetUSFormatDate(Request.QueryString("rundate"))

            Dim _routeids As String = IIf(String.IsNullOrEmpty((Request.QueryString("routeids").ToString)), "", Request.QueryString("routeids"))

            Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            'Data Source=10.195.20.249;Initial Catalog=ebass
            If Request.QueryString("RunType").ToString = "NR" Then
                If Request.QueryString("rpttype") = "Completed" Then
                    Me.ReportViewer1.ServerReport.ReportPath = "/SSRSReport/RouteSheetPrintOut_Latest"
                ElseIf Request.QueryString("rpttype") = "Blank" Then
                    Me.ReportViewer1.ServerReport.ReportPath = "/SSRSReport/RouteSheetPrintOut_Blank_Latest"
                End If
                reportParameterCollection(0) = New ReportParameter("rundate", rundate)
                reportParameterCollection(1) = New ReportParameter("branchid", branchid)
                reportParameterCollection(2) = New ReportParameter("routeids", _routeids)
                reportParameterCollection(3) = New ReportParameter("ConnectionString", GetConnectionString())
            Else
                If Request.QueryString("rpttype") = "Completed" Then
                    Me.ReportViewer1.ServerReport.ReportPath = "/SSRSReport/RouteSheetHRPrintOut_Latest"
                ElseIf Request.QueryString("rpttype") = "Blank" Then
                    Me.ReportViewer1.ServerReport.ReportPath = "/SSRSReport/RouteSheetPrintOut_Blank_HR_Latest"
                End If
                reportParameterCollection(0) = New ReportParameter("rundate", rundate)
                reportParameterCollection(1) = New ReportParameter("branchid", branchid)
                reportParameterCollection(2) = New ReportParameter("routeids", _routeids)
                reportParameterCollection(3) = New ReportParameter("ConnectionString", GetConnectionString())
            End If

            Me.ReportViewer1.ShowCredentialPrompts = False
            Me.ReportViewer1.ShowParameterPrompts = False
            Me.ReportViewer1.ShowPrintButton = True


            Me.ReportViewer1.ShowToolBar = True

            Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            Me.ReportViewer1.ServerReport.Refresh()

        Catch er As Exception
            TrapError(er)
        Finally
            objcommon.Dispose()
        End Try
    End Sub

    'Private Sub ShowReport()
    '    Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    branchid = Convert.ToInt32(Request.QueryString("branchid"))
    '    runno = Trim(Request.QueryString("runno"))
    '    Dim _routeids As String = IIf(String.IsNullOrEmpty((Request.QueryString("routeids").ToString)), "", Request.QueryString("routeids"))
    '    rundate = ObjCommon.GetUSFormatDate(Request.QueryString("rundate"))
    '    Dim configPath As String = "/BASS"
    '    Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
    '    'crReportDocument.Load(Server.MapPath("~\Run\RS\RPT\RouteSheet.rpt"), OpenReportMethod.OpenReportByTempCopy)
    '    'crReportDocument.Load("C:\inetpub\wwwroot\bass\run\RS\RPT\RouteSheet.rpt", OpenReportMethod.OpenReportByTempCopy)
    '    crReportDocument.Load("D:\Brinks Application\Live\bass\run\RS\RPT\RouteSheet.rpt", OpenReportMethod.OpenReportByTempCopy)
    '    'Me.crReportDocument.SetDatabaseLogon("sa", "passWORD!@#", "10.195.20.249", "ebass")
    '    Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
    '    If branchid = 0 Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DailyRun.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_DailyRun.branchid} in [" & Session("branchids") & "]")
    '    ElseIf branchid > 0 Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DailyRun.branchid} =" & branchid) Else QryBuilder.Append(" {V_DailyRun.branchid} =" & branchid)
    '    End If

    '    If Len(runno) > 10 Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DailyRun.routeid} IN [" & _routeids & "]") Else QryBuilder.Append(" {V_DailyRun.routeid} IN [" & _routeids & "]")
    '    End If

    '    If Not rundate Is Nothing Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_DailyRun.rundate} = Date('" & rundate & "')") Else QryBuilder.Append(" {V_DailyRun.rundate} = Date('" & rundate & "')")
    '    End If

    '    Me.crviewer.SelectionFormula = QryBuilder.ToString
    '    crReportDocument.Refresh()
    '    Me.crviewer.ReportSource = crReportDocument



    '    ' Call TrapError(er)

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

    'Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
    '    crReportDocument.Close()
    '    crReportDocument.Dispose()
    'End Sub
End Class