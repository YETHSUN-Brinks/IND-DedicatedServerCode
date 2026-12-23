
Imports Microsoft.Reporting.WebForms
Imports System.Net
Imports System.Data.SqlClient
Imports System.Reflection
Imports System.Net.NetworkCredential
Imports System.Collections.Specialized

Partial Class REPORTS_ViewKotakCDPMIS
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Page.IsPostBack = False) Then
                Call GenerateReport("", "Kotak_Standard_MIS")
            End If
        Catch ex As Exception
        End Try
    End Sub

    Sub GenerateReport(ByVal WhereClause As String, ByVal strReportName As String)
        Try
            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            MyReportViewer.ServerReport.ReportPath = "/" & strReportName
            MyReportViewer.ShowCredentialPrompts = True
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            MyReportViewer.ShowToolBar = True
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception
        End Try
    End Sub

End Class
