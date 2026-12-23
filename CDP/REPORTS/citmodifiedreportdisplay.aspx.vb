
Imports BASS
Imports Microsoft.Reporting.WebForms


Partial Class REPORTS_citmodifiedreportdisplay
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                Call ShowReport()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ShowReport()

        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Try

            Dim reportParameterCollection As ReportParameter() = New ReportParameter(5) {}
            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials()
            'ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            Me.ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            Me.ReportViewer1.ServerReport.ReportPath = "/CITModified"
            Me.ReportViewer1.ShowCredentialPrompts = False
            Me.ReportViewer1.ShowParameterPrompts = False
            Me.ReportViewer1.ShowPrintButton = True
            reportParameterCollection(0) = New ReportParameter("branchcode", Request.QueryString("branchcode"))
            reportParameterCollection(1) = New ReportParameter("billtocustomtercode", Request.QueryString("billtocustomtercode"))
            reportParameterCollection(2) = New ReportParameter("servicecustomercode", Request.QueryString("servicecustomercode"))
            reportParameterCollection(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
            reportParameterCollection(4) = New ReportParameter("todate", Request.QueryString("todate"))
            reportParameterCollection(5) = New ReportParameter("stoptypecode", Request.QueryString("stoptypecode"))

            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

        Catch er As Exception
            TrapError(er)
        Finally
            objcommon.Dispose()
        End Try


    End Sub

    Private Sub TrapError(ByVal ErrException As Exception)
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        ObjCommon.RegisterError(ErrException, Request.Path)
        Dim ErrNo As Integer = Err.Number
        Dim ErrSource As String = ErrException.Source
        Dim ErrMessage As String = ErrException.Message
        Call TrapError(ErrNo, ErrMessage, ErrSource)
        ObjCommon.Dispose()
    End Sub 'TrapError
    '*****************************************************************************
    'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
        Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
        Response.Redirect(ERROR_PAGE)
    End Sub 'TrapError
    '*****************************************************************************
    'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Sub TrapError(ByVal ErrorMessage As String)
        Session("Message") = ErrorMessage
        Response.Redirect(ERROR_PAGE)
    End Sub 'TrapError

End Class


