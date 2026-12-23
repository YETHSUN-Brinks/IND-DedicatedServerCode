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



Partial Class REPORTS_cdpemailview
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
    Dim branchid, branchname, customername As String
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
        branchid = Request.QueryString("branchid")
        'billcustomerid = Request.QueryString("billcustomerid")
        branchname = Session("branchname")
        customerid = Session("customerid")
        customername = Session("customername")
        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
        'todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))

        Dim frommonthf, tomonthf, branch, branchnam, customernam As FormulaFieldDefinition
        Dim configPath As String = "/CDP"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings

        Dim rps = Request.QueryString("rps")

        'crReportDocument.Load(Server.MapPath("..\Reports\cdpemailreport.rpt"), OpenReportMethod.OpenReportByTempCopy)

        'Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

        If branchid = "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CdpEmailSentCF.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_CdpEmailSentCF.branchid} in [" & Session("branchids") & "]")
        ElseIf branchid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CdpEmailSentCF.branchid} in [" & branchid & "]") Else QryBuilder.Append(" {V_CdpEmailSentCF.branchid} in [" & branchid & "]")
        End If

        If customerid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CdpEmailSentCF.customerid}  in  [" & customerid & "]") Else QryBuilder.Append("{V_CdpEmailSentCF.customerid}   in  [" & customerid & "]")
        End If
        'If billcustomerid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CDPStopTakeover.billtocustomerid}  in  [" & billcustomerid & "]") Else QryBuilder.Append("{V_CDPStopTakeover.billtocustomerid}   in  [" & billcustomerid & "]")
        'End If
        If Trim(fromdate) <> "" Then
            'If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CdpEmailSentCF.Pickup Date} in Date('" & fromdate & "') to Date('" & todate & "')") Else QryBuilder.Append(" {V_CdpEmailSentCF.Pickup Date} in Date('" & fromdate & "') to Date('" & todate & "')")
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_CdpEmailSentCF.rptdate} = Date('" & fromdate & "')") Else QryBuilder.Append(" {V_CdpEmailSentCF.rptdate} = Date('" & fromdate & "')")
        End If
        'Me.crReportDocument.SetDatabaseLogon("ebass", "ebass!@#4", "10.195.20.10", "ebass")
        If Request.QueryString("rps") = "1" Then
            crReportDocument.Load(Server.MapPath("..\Reports\cdpemailreport.rpt"), OpenReportMethod.OpenReportByTempCopy)
            Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
            'ElseIf Request.QueryString("rps") = "2" Then
            '    crReportDocument.Load(Server.MapPath("..\Reports\cdpbrdt.rpt"), OpenReportMethod.OpenReportByTempCopy)
            '    Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
            'ElseIf Request.QueryString("rps") = "3" Then
            '    crReportDocument.Load(Server.MapPath("..\Reports\cdpsercustsum.rpt"), OpenReportMethod.OpenReportByTempCopy)
            '    Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
            'ElseIf Request.QueryString("rps") = "4" Then
            '    crReportDocument.Load(Server.MapPath("..\Reports\cdpsercustddetail.rpt"), OpenReportMethod.OpenReportByTempCopy)
            '    Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))
        End If





        '    If branchname <> "" Then
        '        branchstr = crReportDocument.DataDefinition.FormulaFields.Item("branch")
        '        branchstr.Text = "'" & branchname & "'"
        '    Else
        '        branchstr = crReportDocument.DataDefinition.FormulaFields.Item("branch")
        '        branchstr.Text = "'" & "ALL" & "'"
        '    End If
        '    If mnth <> 0 Then
        '        fdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        '        fdt.Text = "'" & Request.QueryString("mnname") & "'"
        '    Else
        '        fdt = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        '        fdt.Text = "'" & "ALL" & "'"
        '    End If

        '    If yr <> 0 Then
        '        tdt = crReportDocument.DataDefinition.FormulaFields.Item("todate")
        '        tdt.Text = "'" & yr & "'"
        '    Else
        '        tdt = crReportDocument.DataDefinition.FormulaFields.Item("todate")
        '        tdt.Text = "'" & "ALL" & "'"
        '    End If



        Me.CRVbrsum.SelectionFormula = QryBuilder.ToString
        crReportDocument.Refresh()
        Me.CRVbrsum.ReportSource = crReportDocument

        frommonthf = crReportDocument.DataDefinition.FormulaFields.Item("fromdate")
        frommonthf.Text = "'" & Request.QueryString("fromdate").Replace("'", "") & "'"

        'tomonthf = crReportDocument.DataDefinition.FormulaFields.Item("todate")
        'tomonthf.Text = "'" & Request.QueryString("todate").Replace("'", "") & "'"

        If branchid <> "" Then
            branchnam = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
            branchnam.Text = "'" & branchname.Replace("'", "") & "'"
        Else
            branchnam = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
            branchnam.Text = "'" & "ALL" & "'"
        End If
        If customerid <> "" Then
            customernam = crReportDocument.DataDefinition.FormulaFields.Item("customername")
            customernam.Text = "'" & customername.Replace("'", "") & "'"
        Else
            customernam = crReportDocument.DataDefinition.FormulaFields.Item("customername")
            customernam.Text = "'" & "ALL" & "'"
        End If


        'branch = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
        'branch.Text = "'" & branchname & "'"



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
