Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms

Partial Class REPORTS_ViewStopDetails
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                reportdemo()
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Private Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))

            Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(3) {}

            ReportViewer1.ServerReport.ReportPath = "/cdpStopDetails"
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            reportParameterCollection1(0) = New ReportParameter("branchids", Request.QueryString("branchids"))
            reportParameterCollection1(1) = New ReportParameter("billtocustomerid", Request.QueryString("billcustid"))
            reportParameterCollection1(2) = New ReportParameter("customerid", Request.QueryString("customerid"))
            reportParameterCollection1(3) = New ReportParameter("statusid", Request.QueryString("statusid"))

            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
            ReportViewer1.ServerReport.Refresh()

        Finally
            objcommon.Dispose()
        End Try
    End Sub

    'Protected Sub btnstopdetail_Click(sender As Object, e As System.EventArgs) Handles btnstopdetail.Click
    '    Response.Redirect("~/Reports/CdpStopDetails.aspx")
    'End Sub
End Class
