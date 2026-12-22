Imports Admin.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager
Partial Class management_UserPermission_REPORT_ViewDormantAccount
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

        Dim objcommon As New Admin.BrinksArya.BusinessLogicLayer.Common
        Try

            Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))

            Me.ReportViewer1.ServerReport.ReportPath = "/DormantAccountReport"
            Me.ReportViewer1.ShowCredentialPrompts = False
            Me.ReportViewer1.ShowParameterPrompts = False

            reportParameterCollection(0) = New ReportParameter("interfaceid", Request.QueryString("interfaceid"))
            reportParameterCollection(1) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
            reportParameterCollection(2) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))
            reportParameterCollection(3) = New ReportParameter("day", Request.QueryString("day"))
            reportParameterCollection(4) = New ReportParameter("interfacename", Request.QueryString("interfacename"))

           
            Me.ReportViewer1.ShowPrintButton = True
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
