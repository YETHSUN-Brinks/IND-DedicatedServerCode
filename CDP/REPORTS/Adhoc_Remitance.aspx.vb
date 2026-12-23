Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager
Imports BASS.BrinksArya.BusinessLogicLayer

Partial Class REPORTS_Adhoc_Remitance
        Inherits System.Web.UI.Page



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                Call reportdemo()
            End If
        Catch ex As Exception


        End Try
    End Sub

    Sub reportdemo()
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            'added by priyanka on 21032024
            ReportViewer1.ServerReport.ReportPath = "/rptAdhocHB_Remitance_MIS"

            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = True
            ReportViewer1.ShowPrintButton = True
            Dim userId As Integer = Session("userid")
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(0) {}
            reportParameterCollection(0) = New ReportParameter("userid", userId, True)

            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = True
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

        Catch ex As Exception
        Finally
                objcommon.Dispose()
            End Try
        End Sub


    End Class


