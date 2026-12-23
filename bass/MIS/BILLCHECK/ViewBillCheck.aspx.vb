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

Partial Class ViewBillCheck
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
    Dim branchid As Integer
    Dim rundate, runno As String
    Dim brname As String
    Dim custname As String
    Dim lobid As String
    Dim servicegroupid As String
    Dim servicesubgroupid As String
    Dim serviceid As String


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
            'crReportDocument.Close()
            'crReportDocument.Dispose()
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
        Dim period As FormulaFieldDefinition

        customerid = Request.QueryString("customerid")
        lobid = Request.QueryString("lobid")
        servicegroupid = Request.QueryString("servicegroupid")
        servicesubgroupid = Request.QueryString("servicesubgroupid")
        serviceid = Request.QueryString("serviceid")
        fromdate = Request.QueryString("fromdate")
        todate = Request.QueryString("todate")




        Dim configPath As String = "/bass"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        crReportDocument.Load("C:\Inetpub\wwwroot\bass\mis\billcheck\rpt\rptBillCheck.rpt", OpenReportMethod.OpenReportByTempCopy)
        'Me.crReportDocument.SetDatabaseLogon("ebass", "ebass!@#4", "10.195.20.250", "ebass")
        Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
        'Me.crReportDocument.DataSourceConnections.Item(0).Attributes.Collection.

        If customerid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_AtmBillCheck.customerid} in [" & customerid & "]") Else QryBuilder.Append(" {V_AtmBillCheck.customerid} in [" & customerid & "]")
        End If

        If lobid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_AtmBillCheck.lobid} in [" & lobid & "]") Else QryBuilder.Append(" {V_AtmBillCheck.lobid} in [" & lobid & "]")
        End If

        If servicegroupid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_AtmBillCheck.servicegroupid} in [" & servicegroupid & "]") Else QryBuilder.Append(" {V_AtmBillCheck.servicegroupid} in [" & servicegroupid & "]")
        End If

        If servicesubgroupid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_AtmBillCheck.servicesubgroupid} in [" & servicesubgroupid & "]") Else QryBuilder.Append(" {V_AtmBillCheck.servicesubgroupid} in [" & servicesubgroupid & "]")
        End If

        If serviceid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_AtmBillCheck.servicetypeid} in [" & serviceid & "]") Else QryBuilder.Append(" {V_AtmBillCheck.servicetypeid} in [" & serviceid & "]")
        End If

        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_AtmBillCheck.rundate} in date('" & ObjCommon.GetUSFormatDate(fromdate) & "') to date('" & ObjCommon.GetUSFormatDate(todate) & "')") Else QryBuilder.Append(" {V_AtmBillCheck.rundate} in date('" & ObjCommon.GetUSFormatDate(fromdate) & "') to date('" & ObjCommon.GetUSFormatDate(todate) & "')")


        Me.crviewer.SelectionFormula = QryBuilder.ToString
        crReportDocument.Refresh()
        Me.crviewer.ReportSource = crReportDocument

        Dim periodstr As String = "'" & fromdate & " To " & todate & "'"

        period = crReportDocument.DataDefinition.FormulaFields.Item("Period")
        period.Text = periodstr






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