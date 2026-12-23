Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized
Imports BASS.GlobalValues
Partial Class viewStopRoutePickupDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            reportdemo()
        End If

    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))


            ReportViewer1.ServerReport.ReportPath = "/rptStopRoutePickupDetail"


            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = True
            ReportViewer1.ShowPrintButton = True
            'Dim reportParameterCollection As ReportParameter() = New ReportParameter(0) {}

            'reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))



            ReportViewer1.ShowToolBar = True

            ReportViewer1.ShowParameterPrompts = True
            ReportViewer1.ShowCredentialPrompts = False
            'ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            'ReportViewer1.ServerReport.Refresh()



        Catch ex As Exception
            TrapError(ex)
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