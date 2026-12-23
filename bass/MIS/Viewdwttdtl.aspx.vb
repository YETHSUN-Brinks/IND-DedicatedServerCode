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

Partial Class Viewdwttdtl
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
    Dim Branchid As String
    Dim fromtraveltime As Integer
    Dim totraveltime As Integer
    Dim fromkmrun As Integer
    Dim tokmrun As Integer
    Dim report As Integer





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

        With Request
            Branchid = .QueryString("bid")
            fromdate = ObjCommon.GetUSFormatDate(.QueryString("fdt"))
            todate = ObjCommon.GetUSFormatDate(.QueryString("tdt"))
            fromtraveltime = Convert.ToInt16(.QueryString("ftt"))
            totraveltime = Convert.ToInt16(.QueryString("ttt"))
            fromkmrun = Convert.ToInt16(.QueryString("fkm"))
            tokmrun = Convert.ToInt16(.QueryString("tkm"))
            report = Convert.ToInt16(.QueryString("rt"))
        End With

        Dim frommonthf, tomonthf As FormulaFieldDefinition
        Dim configPath As String = "/BASS"
        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
        crReportDocument.Load(Server.MapPath("..\MIS\rptdwttd.rpt"), OpenReportMethod.OpenReportByTempCopy)
        Me.crReportDocument.SetDatabaseLogon(appStgs("user"), appStgs("Password"), appStgs("servername"), appStgs("databasename"))

        If Branchid = "0" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_daywisesitetd.branchid} in [" & Session("branchids") & "]") Else QryBuilder.Append(" {V_daywisesitetd.branchid} in [" & Session("branchids") & "]")
        ElseIf Branchid <> "0" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_daywisesitetd.branchid} in [" & Branchid & "]") Else QryBuilder.Append(" {V_daywisesitetd.branchid} in [" & Branchid & "]")
        End If

        If Trim(fromdate) <> "" And Trim(todate) <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_daywisesitetd.rundate} in Date('" & fromdate & "') to Date('" & todate & "')") Else QryBuilder.Append(" {V_daywisesitetd.rundate} in Date('" & fromdate & "') to Date('" & todate & "')")
        End If
        If fromtraveltime > 0 And totraveltime > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_daywisesitetd.rtime} in " & fromtraveltime & " to " & totraveltime) Else QryBuilder.Append(" {V_daywisesitetd.rtime} in " & fromtraveltime & " to " & totraveltime)
        End If

        If fromkmrun > 0 And tokmrun > 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_daywisesitetd.routekm} in " & fromkmrun & " to " & tokmrun) Else QryBuilder.Append(" {V_daywisesitetd.routekm} in " & fromkmrun & " to " & tokmrun)
        End If
        'Response.Write(QryBuilder.ToString)

        Me.crviewer.SelectionFormula = QryBuilder.ToString
        crReportDocument.Refresh()
        Me.crviewer.ReportSource = crReportDocument

        frommonthf = crReportDocument.DataDefinition.FormulaFields.Item("Fromdate")
        frommonthf.Text = "'" & Request.QueryString("fdt") & "'"

        tomonthf = crReportDocument.DataDefinition.FormulaFields.Item("Todate")
        tomonthf.Text = "'" & Request.QueryString("tdt") & "'"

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