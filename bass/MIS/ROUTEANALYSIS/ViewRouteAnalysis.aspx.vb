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

Partial Class ViewRouteAnalysis
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument

    Dim ds As DataSet
    Dim ds1 As DataSet
    Dim ds2 As DataSet
    Dim ds3 As DataSet
    Dim ds4 As DataSet

    Protected Sub Page_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

    End Sub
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
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        'Dim oStream As New MemoryStream
        'oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        'Response.Clear()
        'Response.Buffer = True
        'Page.Response.ContentType = "application/pdf"
        'Response.BinaryWrite(oStream.ToArray())
        'Response.End()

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
        'Dim oStream As New MemoryStream
        'oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
        'Response.Clear()
        'Response.Buffer = True
        'Page.Response.ContentType = "application/vnd.ms-excel"
        'Response.BinaryWrite(oStream.ToArray())
        'Response.End()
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
        Dim firstdateffd, secondateffd, branchnameffd, routenoffd, periodffd As FormulaFieldDefinition
        Dim branchid As Integer
        Dim routeno As String
        Dim firstdate As String
        Dim seconddate As String

        branchid = Convert.ToInt32(Request.QueryString("branchid"))
        routeno = Request.QueryString("routeno")
        firstdate = Request.QueryString("firstdate")
        seconddate = Request.QueryString("seconddate")


        Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings

        If branchid = 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in(" & Session("branchids") & ")") Else QryBuilder.Append(" WHERE branchid in (" & Session("branchids") & ")")
        ElseIf branchid <> 0 Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in (" & branchid & ")") Else QryBuilder.Append(" WHERE branchid in (" & branchid & ")")
        End If

        If routeno <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and routeno  in  (" & routeno & ")") Else QryBuilder.Append("where roueno  in  (" & routeno & ")")
        End If

        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and rundate  between '" & ObjCommon.GetUSFormatDate(firstdate) & "' and '" & ObjCommon.GetUSFormatDate(seconddate) & "'") Else QryBuilder.Append("where rundate  between '" & ObjCommon.GetUSFormatDate(firstdate) & "' and '" & ObjCommon.GetUSFormatDate(seconddate) & "'")

        'If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and {V_AtmBillCheck.rundate} in date('" & ObjCommon.GetUSFormatDate(firstdate) & "') to date('" & ObjCommon.GetUSFormatDate(seconddate) & "')") Else QryBuilder.Append(" {V_AtmBillCheck.rundate} in date('" & ObjCommon.GetUSFormatDate(firstdate) & "') to date('" & ObjCommon.GetUSFormatDate(seconddate) & "')")


        Dim SqlQuery As String = "Select distinct stopno,routeno from V_Dra1 " & QryBuilder.ToString
        'Dim SqlQuery1 As String = "Select * from V_Dra " & QryBuilder.ToString
        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        'ds1 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery1)
        'ds2 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery1)
        'ds3 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery1)
        'ds4 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery1)


        'crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
        crReportDocument.Load(Server.MapPath("\bass\mis\routeanalysis\rpt\rptRouteAnalysis2.rpt"), OpenReportMethod.OpenReportByTempCopy)
        'crReportDocument.Load("C:\Inetpub\wwwroot\bass\mis\routeanalysis\rpt\rptRouteAnalysis2.rpt", OpenReportMethod.OpenReportByTempCopy)

        crConnectionInfo.ServerName = appStgs("servername")
        crConnectionInfo.DatabaseName = appStgs("databasename")
        crConnectionInfo.UserID = appStgs("user")
        crConnectionInfo.Password = appStgs("Password")

        crDatabase = crReportDocument.Database
        crTables = crDatabase.Tables

        For Each crTable In crTables
            crTableLogOnInfo = crTable.LogOnInfo
            crTableLogOnInfo.ConnectionInfo = crConnectionInfo
            crTable.ApplyLogOnInfo(crTableLogOnInfo)
        Next

        crReportDocument.SetDataSource(ds.Tables(0))
        'For Each section As CrystalDecisions.CrystalReports.Engine.Section In crReportDocument.ReportDefinition.Sections
        '    'foreach (CrystalDecisions.CrystalReports.Engine.ReportObject reportObject in section.ReportObjects)
        '    For Each reportObject As CrystalDecisions.CrystalReports.Engine.ReportObject In section.ReportObjects
        '        If reportObject.Kind = ReportObjectKind.SubreportObject Then
        '            Dim subReport As SubreportObject = reportObject
        '            'subReport = reportObject
        '            Dim subDocument As ReportDocument = subReport.OpenSubreport("first.rpt")
        '            subDocument.SetDataSource(ds1.Tables(0))
        '            Dim subDocument1 As ReportDocument = subReport.OpenSubreport("second.rpt")
        '            subDocument1.SetDataSource(ds2.Tables(0))
        '            Dim subDocument2 As ReportDocument = subReport.OpenSubreport("total.rpt")
        '            subDocument1.SetDataSource(ds2.Tables(0))
        '            Dim subDocument3 As ReportDocument = subReport.OpenSubreport("secondtotal.rpt")
        '            subDocument1.SetDataSource(ds2.Tables(0))
        '        End If
        '    Next
        'Next
        crReportDocument.Refresh()
        Me.crviewer.ReportSource = crReportDocument



        firstdateffd = crReportDocument.DataDefinition.FormulaFields.Item("firstdate")
        firstdateffd.Text = "#" & ObjCommon.GetUSFormatDate(firstdate) & "#"

        secondateffd = crReportDocument.DataDefinition.FormulaFields.Item("seconddate")
        secondateffd.Text = "#" & ObjCommon.GetUSFormatDate(seconddate) & "#"

        branchnameffd = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
        branchnameffd.Text = "'" & Request.QueryString("branchname") & "'"

        routenoffd = crReportDocument.DataDefinition.FormulaFields.Item("routeno")
        routenoffd.Text = "'" & Request.QueryString("routeno") & "'"

        periodffd = crReportDocument.DataDefinition.FormulaFields.Item("period")
        periodffd.Text = "'" & firstdate & " To " & seconddate & "'"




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