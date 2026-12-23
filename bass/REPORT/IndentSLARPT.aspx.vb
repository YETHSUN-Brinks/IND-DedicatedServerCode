
Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager
Partial Class REPORT_IndentSLARPT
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

        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try

            Dim Zone As String = Request.QueryString("Zone")
            Dim branch As String = Request.QueryString("branch")
            Dim billToCust As String = Request.QueryString("billToCust")
            Dim ServiceCust As String = Request.QueryString("ServiceCust")
            Dim ReplenishmentDate As DateTime = objcommon.GetUSFormatDate(Request.QueryString("ReplenishmentDate"))
            Dim routeids As String = Request.QueryString("routeids")
            Dim Type As Integer = Convert.ToInt32(Request.QueryString("Type"))
            'Dim _routeids As String = IIf(String.IsNullOrEmpty((Request.QueryString("routeids").ToString)), "", Request.QueryString("routeids"))

            Dim reportParameterCollection As ReportParameter() = New ReportParameter(5) {}
            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))

            'If (_type = 0) Then
            Me.ReportViewer1.ServerReport.ReportPath = "/IndentMis_report"
            'ElseIf _type = 1 Then
            'Me.ReportViewer1.ServerReport.ReportPath = "/RegisterIndent"
            'ElseIf _type = 2 Then
            'Me.ReportViewer1.ServerReport.ReportPath = "/SummaryIndentrpt"
            'End If

            Me.ReportViewer1.ShowCredentialPrompts = False
            Me.ReportViewer1.ShowParameterPrompts = False
            Me.ReportViewer1.ShowPrintButton = True



            reportParameterCollection(0) = New ReportParameter("zoneids", Zone)
            reportParameterCollection(1) = New ReportParameter("branchids", branch)
            reportParameterCollection(2) = New ReportParameter("billtocustomerids", billToCust)
            reportParameterCollection(3) = New ReportParameter("customerids", ServiceCust)
            reportParameterCollection(4) = New ReportParameter("rundate", ReplenishmentDate)
            reportParameterCollection(5) = New ReportParameter("routeids", routeids)
            Me.ReportViewer1.ShowToolBar = True

            Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            Me.ReportViewer1.ServerReport.Refresh()

        Catch er As Exception
            TrapError(er)
        Finally
            objcommon.Dispose()
        End Try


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

End Class
