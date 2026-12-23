Imports Microsoft.Reporting.WebForms

Partial Class REPORT_ViewEODReplPendingReport
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                Call reportdemo()
                'If Request.QueryString("style").Equals("HTML") Then
                '    ShowReport()
                'ElseIf Request.QueryString("style").Equals("PDF") Then
                '    ShowReport()
                '    showPDF()
                'ElseIf Request.QueryString("style").Equals("Excel") Then
                '    ShowReport()
                '    showEXL()
                'End Iftdemo()
            End If
        Catch ex As Exception


        End Try
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(8) {}
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))

            Dim FromDtTm = Request.QueryString("fromdate")
            Dim ToDtTm = Request.QueryString("todate")
            Dim Regionids = Request.QueryString("zoneid")
            Dim Branchids = Request.QueryString("branchid")
            Dim Billtocustomer = Request.QueryString("billtocustomerid")
            Dim Customerids = Request.QueryString("customerid")
            Dim servicetypeid = Request.QueryString("servicetypeid")
            Dim atmreasonid = Request.QueryString("atmreasonid")
            Dim atmofficerid = Request.QueryString("atmofficerid")

            ReportViewer1.ServerReport.ReportPath = "/EODReplPending"

            'Loop
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True

            reportParameterCollection(0) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
            reportParameterCollection(1) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))
            reportParameterCollection(2) = New ReportParameter("zoneid", Request.QueryString("zoneid"))
            reportParameterCollection(3) = New ReportParameter("branchid", Request.QueryString("branchid"))
            reportParameterCollection(4) = New ReportParameter("billingcustomer", Request.QueryString("billtocustomerid"))
            reportParameterCollection(5) = New ReportParameter("customer", Request.QueryString("customerid"))
            reportParameterCollection(6) = New ReportParameter("serviceType", Request.QueryString("servicetypeid"))
            reportParameterCollection(7) = New ReportParameter("atmreasonid", Request.QueryString("atmreasonid"))
            reportParameterCollection(8) = New ReportParameter("atmofficer1", Request.QueryString("atmofficerid"))
            ReportViewer1.ShowToolBar = True

            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

        Finally
            objcommon.Dispose()
        End Try
    End Sub
End Class
