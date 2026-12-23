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

Partial Class REPORTS_viewcdpcutoff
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
    Dim hours As String
    Dim minutes As Integer
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim billtocustomerid As String
    Dim branchid, branchname, customername, billtocustomer As String
    Dim rundate, runno As String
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
                ElseIf Request.QueryString("style").Equals("Excel") Then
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
        Dim ds As New DataSet

        branchid = Request.QueryString("branchid")
        branchname = Request.QueryString("branchname")
        billtocustomerid = Request.QueryString("billtocustid")
        billtocustomer = Request.QueryString("billtocust")
        customerid = Request.QueryString("custid")
        customername = Request.QueryString("customername")
        hours = Request.QueryString("hours")
        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        Dim frommonthf, branchnam, customernam, hrtime, billtocust As FormulaFieldDefinition
        Dim configPath As String = "/CDP"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings

        Dim sqlparams(4) As SqlParameter
        sqlparams(0) = New SqlParameter("@branchids", branchid)
        sqlparams(1) = New SqlParameter("@customerids", customerid)
        sqlparams(2) = New SqlParameter("@pdate", fromdate)
        sqlparams(3) = New SqlParameter("@cutotime ", hours)

        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetDailyEmailLog", sqlparams)
        crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()

        crReportDocument.Load(Server.MapPath("..\Reports\cutoff.rpt"), OpenReportMethod.OpenReportByTempCopy)
        'Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
        crReportDocument.SetDataSource(ds.Tables(0))

        crReportDocument.Refresh()
        CRVcutoff.ReportSource = crReportDocument

        frommonthf = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        frommonthf.Text = "'" & Request.QueryString("fromdate").Replace("'", "") & "'"

        If branchid <> "" Then
            branchnam = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
            branchname = branchname.Replace("'", "")
            If branchname = "" Then
                branchname = "ALL"
            End If
            branchnam.Text = "'" & branchname & "'"
        Else
            branchnam = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
            branchnam.Text = "'" & "ALL" & "'"
        End If

        If billtocustomerid <> "" Then
            billtocust = crReportDocument.DataDefinition.FormulaFields.Item("billtocustomer")
            billtocust.Text = "'" & billtocustomer.Replace("'", "") & "'"
        Else
            billtocust = crReportDocument.DataDefinition.FormulaFields.Item("billtocustomer")
            billtocust.Text = "'" & "ALL" & "'"
        End If

        If customerid = "A" Then

            branchnam = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
            branchnam.Text = "'" & branchname.Replace("'", "") & "'"
            customernam = crReportDocument.DataDefinition.FormulaFields.Item("customername")
            customernam.Text = "'" & "ALL" & "'"
        Else
            If customername <> "B" Then
                customernam = crReportDocument.DataDefinition.FormulaFields.Item("customername")
                customernam.Text = "'" & customername.Replace("'", "") & "'"
            Else
                customernam = crReportDocument.DataDefinition.FormulaFields.Item("customername")
                customernam.Text = "'" & "ALL" & "'"
            End If
        End If
        hrtime = crReportDocument.DataDefinition.FormulaFields.Item("hours")
        hrtime.Text = "'" & Request.QueryString("hours") & "'"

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
