Imports System.Data.SqlClient
Imports CrystalDecisions.Shared
Imports System.IO
Imports BASS.GlobalValues

Partial Class REPORT_Permission_ViewReport
    Inherits System.Web.UI.Page
    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table

    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Dim QryBuilder As New StringBuilder

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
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
    End Sub

    Private Sub showPDF()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        Response.Clear()
        Response.Buffer = False
        Page.Response.ContentType = "application/pdf"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Private Sub showEXL()

        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
        Response.Clear()
        Response.Buffer = False
        Page.Response.ContentType = "application/vnd.ms-excel"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub


    Private Sub ShowReport()
        Try

            Dim ds As New DataSet
            Dim branchid = Request.QueryString("branchid")
            Dim radio = Request.QueryString("radio")
            Dim GroupId = Request.QueryString("GroupId")

            If radio <> 0 Then
                If branchid = "" Then
                    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" WHERE branchid in (" & Session("branchids") & ")")
                ElseIf branchid <> "" Then
                    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and branchid in (" & branchid & ")") Else QryBuilder.Append(" WHERE branchid in (" & branchid & ")")
                End If
            End If

            If GroupId <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and GroupId in (" & GroupId & ")") Else QryBuilder.Append(" WHERE GroupId in (" & GroupId & ")")
            End If


            If radio = "0" Then ''Group Report ''GetGroupData
                Me.Title = "Response Per Call Analysis"
                ds = GetGroupData(QryBuilder.ToString)
                crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
                crReportDocument.Load(Server.MapPath("~/REPORT/Permission/GroupPermissionReport.rpt"), OpenReportMethod.OpenReportByTempCopy)
            ElseIf radio = "1" Then '' Group User Report (Branch, Group)
                Me.Title = "Group User Report"
                ds = GetGroupUserData(QryBuilder.ToString)
                crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
                crReportDocument.Load(Server.MapPath("~/REPORT/Permission/GroupUserReport_Branch_Group.rpt"), OpenReportMethod.OpenReportByTempCopy)
            ElseIf radio = "2" Then '' Group User Report (Group, Branch)
                Me.Title = "Group User Report"
                ds = GetGroupUserData(QryBuilder.ToString)
                crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
                crReportDocument.Load(Server.MapPath("~/REPORT/Permission/GroupUserReport_Group_Branch.rpt"), OpenReportMethod.OpenReportByTempCopy)
            End If


            crReportDocument.SetDataSource(ds.Tables(0))
            crReportDocument.Refresh()
            CRV.ReportSource = crReportDocument
            ds.Dispose()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub
    

    Private Function GetGroupData(ByVal StrQuery As String) As DataSet
        Dim ds As New DataSet
        Dim qry = "select groupname, heading, accessname, UserRights, pagedesc from V_GroupPermiNReport " & StrQuery
        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, qry)
        Return ds
    End Function

    Private Function GetGroupUserData(ByVal StrQuery As String) As DataSet
        Dim ds As New DataSet
        Dim qry = "select groupname, branchname, fname, username , addedon from v_user " & StrQuery
        ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, qry)
        Return ds
    End Function

    Private Function DataSetConncetionTimeChange(ByVal StrQuery As String) As DataSet
        Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
        con.Open()
        Dim clsCommand As New SqlCommand()
        Dim clsDataAdapter As New SqlDataAdapter
        clsCommand.CommandText = StrQuery
        clsCommand.CommandTimeout = 1000 '8 minute
        clsCommand.CommandType = CommandType.Text
        clsCommand.Connection = con ' Your connection objectqq
        clsDataAdapter.SelectCommand = clsCommand
        Dim clsDataSet = New DataSet()
        clsDataAdapter.Fill(clsDataSet)
        clsDataAdapter.Dispose()
        clsCommand.Dispose()
        con.Close()
        Return clsDataSet
    End Function

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub

End Class
