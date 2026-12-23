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

Partial Class ViewVehicleUL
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
    Dim vehicleid As String
    Dim branchid, branchname, billcustomerid, sgroup As String
    Dim rundate, routeno As String
    Dim brname As String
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
        sgroup = Request.QueryString("sgroup")
        Dim WhereClause As String

        'Dim rdate, route, branch As FormulaFieldDefinition
        Dim configPath As String = "/BASS"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings

        Dim reportParameterCollection As ReportParameter() = New ReportParameter(0) {}
        Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
        Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
        ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))


        Try


            If QryBuilder.Length = 0 Then
                QryBuilder.Append(" where T_DailyRun.branchid = " & branchid)
            Else
                QryBuilder.Append(" and T_DailyRun.branchid = " & branchid)
            End If

            If routeno <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and T_DailyRun.routeid in(  " & routeno & ")") Else QryBuilder.Append("T_DailyRun.routeid in(  " & routeno & ")")
            End If

            If Trim(rundate) <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and rundate = '" & rundate & "'") Else QryBuilder.Append(" rundate = Date('" & rundate & "')")
            End If
            If sgroup <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and T_ServiceGroup.servicegroupid  in (" & sgroup & ")") Else QryBuilder.Append(" T_ServiceGroup.servicegroupid   in  (" & sgroup & ")")
            End If
            WhereClause = QryBuilder.ToString

            If WhereClause <> "" Then
                Me.ReportViewer1.ShowCredentialPrompts = False
                Me.ReportViewer1.ShowParameterPrompts = False
                Me.ReportViewer1.ShowPrintButton = True
                Me.ReportViewer1.ServerReport.ReportPath = "/RouteReconcillationDetails_RPT"
                reportParameterCollection(0) = New ReportParameter("whereclause", WhereClause)
               
                Me.ReportViewer1.ShowToolBar = True

                Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                Me.ReportViewer1.ServerReport.Refresh()
            Else
                'Dim jscript As String
                'jscript = "<script language=JavaScript>window.open(""RPTIndent.aspx?whereclause=" & WhereClause & "&atmoid=" & ATMOid & """)<" & "/" & "script>"
                'Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If
        Catch er As Exception
            TrapError(er)
        Finally
            ObjCommon.Dispose()
        End Try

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