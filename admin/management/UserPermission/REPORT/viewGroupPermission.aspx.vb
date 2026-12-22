Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.GlobalValues
Imports Admin.BrinksArya
Imports Admin.BrinksArya.BusinessLogicLayer
Imports CrystalDecisions.Shared
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine

Partial Class management_UserPermission_REPORT_viewGroupPermission
    Inherits System.Web.UI.Page
    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Dim QryBuilder As New StringBuilder

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                Call ShowReport()
                'Call showEXL()
                Call showPDF()
            End If
        Catch ex As Exception


        End Try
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


            Dim interfacename As FormulaFieldDefinition
            Dim ds As New DataSet
            ds = GetGrouppermission()
            crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
            crReportDocument.Load(Server.MapPath("rptgrouppage.rpt"), OpenReportMethod.OpenReportByTempCopy)
            crReportDocument.SetDataSource(ds.Tables(0))
            crReportDocument.Refresh()
            CRV.ReportSource = crReportDocument
            interfacename = crReportDocument.DataDefinition.FormulaFields.Item("interfacename")
            interfacename.Text = "'" & Request.QueryString("interfacename") & "'"

            ds.Dispose()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub


    Private Function GetGrouppermission() As DataSet
        Dim ds As New DataSet
        Dim sqlparams(1) As SqlParameter

        sqlparams(0) = New SqlParameter("@interfaceid", Request.QueryString("interfaceid"))

        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_GroupPermision", sqlparams)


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

    '*****************************************************************************
    'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub

    '*****************************************************************************
    'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Overloads Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
        Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
        Response.Redirect(ERROR_PAGE)
    End Sub 'TrapError



End Class
