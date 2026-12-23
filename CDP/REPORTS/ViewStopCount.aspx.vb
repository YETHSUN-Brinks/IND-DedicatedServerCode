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

Partial Class ViewStopCount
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
    Dim branchid, branchname As String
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
            ' Call TrapError(ex)

        End Try
    End Sub
    Private Sub showPDF()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/pdf"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Private Sub showEXL()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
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
        Dim dsBranchWise As New DataSet
        Dim ds As New DataSet
        Dim fdt, tdt As FormulaFieldDefinition
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        Dim branchid = Request.QueryString("branchid")
        Dim customerid = Session("customerid")
        'Dim count As String = Trim(Request.QueryString("count"))
        Dim branchname1 = Session("branchname")
        fromdate = Request.QueryString("fromdate")
        todate = Request.QueryString("todate")
        Dim configPath As String = "/CDP"




        If branchid = "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in(" & Session("branchids") & ")") Else QryBuilder.Append(" WHERE branchid in (" & Session("branchids") & ")")
        ElseIf branchid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in (" & branchid & ")") Else QryBuilder.Append(" WHERE branchid in (" & branchid & ")")
        End If
        If customerid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and customerid in (" & customerid & ")") Else QryBuilder.Append(" WHERE customerid  in (" & customerid & ")")
        End If


        Dim sqlParams(2) As SqlParameter
        sqlParams(0) = New SqlParameter("@WHERECLAUS", QryBuilder.ToString)
        sqlParams(1) = New SqlParameter("@fromdate", fromdate)
        sqlParams(2) = New SqlParameter("@todate", todate)

        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GET_CDP_STATUS", sqlParams)

        crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
        crReportDocument.Load(Server.MapPath("..\Reports\rptcount.rpt"), OpenReportMethod.OpenReportByTempCopy)
        Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
        crReportDocument.SetDataSource(ds.Tables(0))

        fdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        fdt.Text = "'" & GetDateTime(fromdate) & "'"

        tdt = crReportDocument.DataDefinition.FormulaFields.Item("todate")
        tdt.Text = "'" & GetDateTime(todate) & "'"

        'crReportDocument.Load(Server.MapPath("..\Reports\rptcount.rpt"), OpenReportMethod.OpenReportByTempCopy)

        'Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

        'If branchid = "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_Test.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_Test.branchid} in [" & Session("branchids") & "]")
        'ElseIf branchid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_Test.branchid} =" & branchid) Else QryBuilder.Append(" {V_Test.branchid} =" & branchid)
        'End If

        'If Trim(fromdate) <> "" And Trim(todate) <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_Test.pickupdate} in Date('" & fromdate & "') to Date('" & todate & "')") Else QryBuilder.Append(" {V_Test.pickupdate} in Date('" & fromdate & "') to Date('" & todate & "')")
        'End If
        'Me.crviewer.SelectionFormula = QryBuilder.ToString
        'crReportDocument.Refresh()
        'Me.crviewer.ReportSource = crReportDocument


    End Sub
    Public Function GetDateTime(ByVal Date1 As DateTime) As String
        Return Format(Date1, "d MMM  yyyy")
    End Function
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        crReportDocument.Close()
        crReportDocument.Dispose()
    End Sub
End Class