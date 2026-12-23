Imports System.Data.SqlClient
Imports DocumentFormat.OpenXml.Drawing
Imports Microsoft.Reporting.WebForms

Partial Class ViewNKGSBMIS
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                lblusername.Text = " " & Session("UserName")
                athelp.HRef = "#"
                athelp.HRef = "#"
                Dim vaultDate As String = Request.QueryString("vaultDate")
                If Not String.IsNullOrEmpty(vaultDate) Then
                    reportdemo(vaultDate)
                End If
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub



    Private Sub reportdemo(ByVal vaultDate As String)
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))


            Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}


            ReportViewer1.ServerReport.ReportPath = "/rptNKSGBDailyMIS"
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            'reportParameterCollection1(0) = New ReportParameter("fromdate", Request.QueryString("date"))
            'reportParameterCollection1(1) = New ReportParameter("todate", Request.QueryString("date"))
            reportParameterCollection1(0) = New ReportParameter("fromdate", vaultDate)
            reportParameterCollection1(1) = New ReportParameter("todate", vaultDate)
            reportParameterCollection1(2) = New ReportParameter("customerids", " ")
            reportParameterCollection1(3) = New ReportParameter("billtocustomerid", 71.ToString())
            reportParameterCollection1(4) = New ReportParameter("branchid", Request.QueryString("branchid"))

            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
            ReportViewer1.ServerReport.Refresh()

        Catch ex As Exception

        Finally
            objcommon.Dispose()
        End Try
    End Sub

    Protected Sub redirectToEntry(ByVal sender As Object, ByVal e As EventArgs)
        Response.Redirect("~/Vaultbalance/FrmVaultEntry.aspx")
    End Sub


    'Protected Sub btnstopdetail_Click(sender As Object, e As System.EventArgs) Handles btnstopdetail.Click
    '    Response.Redirect("~/Reports/CdpStopDetails.aspx")
    'End Sub
End Class
