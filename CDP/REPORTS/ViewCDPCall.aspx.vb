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

Partial Class ViewCDPCall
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
        Dim dsBranchWise As New DataSet
        Dim branchname, customername, fdt, counted, tdt As FormulaFieldDefinition
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        Dim branchid = Request.QueryString("branchid")
        Dim customerid = Trim(Request.QueryString("custid"))
        Dim count As String = Trim(Request.QueryString("count"))
        Dim branchname1 = Session("branchname")
        fromdate = Request.QueryString("month")
        todate = Request.QueryString("year")
        Dim configPath As String = "/CDP"
        Dim month, year As FormulaFieldDefinition
        crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
        crReportDocument.Load(Server.MapPath("..\Reports\Viewcallt.rpt"), OpenReportMethod.OpenReportByTempCopy)
        Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

        Dim mn As String = Session("Month")

        If branchid = "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDPCallReport.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_CDPCallReport.branchid} in [" & Session("branchids") & "]")
        ElseIf branchid > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDPCallReport.branchid} in [" & branchid & "]") Else QryBuilder.Append(" {V_CDPCallReport.branchid}in [" & branchid & "]")
        End If
      
        If customerid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDPCallReport.customerid} in[" & customerid & "]") Else QryBuilder.Append(" {V_CDPCallReport.customerid} in[" & customerid & "]")
        End If
        If fromdate <> 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and month({V_CDPCallReport.pickupdate})=" & fromdate) Else QryBuilder.Append(" month({V_CDPCallReport.pickupdate})=" & fromdate)
        End If
        If todate <> 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and year({V_CDPCallReport.pickupdate})=" & todate) Else QryBuilder.Append(" month({V_CDPCallReport.pickupdate})=" & todate)
        End If

        If count = "1,0" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDPCallReport.iscounted}in [true,false]") Else QryBuilder.Append(" {V_CDPCallReport.iscounted} in [true,false]")
        Else
            If count = "1" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDPCallReport.iscounted}=true") Else QryBuilder.Append(" {V_CDPCallReport.iscounted}=true")
            Else
                If count = "0" Then
                    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDPCallReport.iscounted}=false") Else QryBuilder.Append(" {V_CDPCallReport.iscounted}=false")
                End If
            End If
        End If


        Me.crviewer.SelectionFormula = QryBuilder.ToString
        crReportDocument.Refresh()
        Me.crviewer.ReportSource = crReportDocument


        month = crReportDocument.DataDefinition.FormulaFields.Item("Month")
        month.Text = "'" & mn & "'"

        year = crReportDocument.DataDefinition.FormulaFields.Item("Year")
        year.Text = "'" & todate & "'"

        If count = "1,0" Then
            counted = crReportDocument.DataDefinition.FormulaFields.Item("counted")
            counted.Text = "'" & "ALL" & "'"
        Else
            If count = "0" Then
                counted = crReportDocument.DataDefinition.FormulaFields.Item("counted")
                counted.Text = "'" & "No" & "'"
            Else
                If count = "1" Then
                    counted = crReportDocument.DataDefinition.FormulaFields.Item("counted")
                    counted.Text = "'" & "Yes" & "'"
                End If
            End If

        End If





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