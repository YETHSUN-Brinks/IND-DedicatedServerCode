Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized
Imports BASS.GlobalValues
Partial Class ViewCDPMIS
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        reportdemo()
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))

            If Request.QueryString("rname") = 1 Then
                  If (Request.QueryString("billtocustomerid") = 1028) Then
                    ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPICICI_SCB_NEW"

                ElseIf Request.QueryString("rpt") = 1 Then
                    ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPICICINEW"
                ElseIf Request.QueryString("rpt") = 2 Then
                    ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYICICINEW"
                ElseIf Request.QueryString("rpt") = 3 Then
                    ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPICICINEW"
                End If
            ElseIf Request.QueryString("rname") = 2 Then
                If Request.QueryString("rpt") = 1 Then
                    ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFCNEW"
                ElseIf Request.QueryString("rpt") = 2 Then
                    ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYHDFCNEW"
                ElseIf Request.QueryString("rpt") = 3 Then
                    ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFCNEW"
                End If
            ElseIf Request.QueryString("rname") = 3 Then
                ReportViewer1.ServerReport.ReportPath = "/Kotak_Standard_MIS_NEW"
            End If

            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True


            Dim reportParameterCollection As ReportParameter()

            If Request.QueryString("billtocustomerid") = "3" Then
                reportParameterCollection = New ReportParameter(6) {}

                reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billtocustid", Request.QueryString("billtocustomerid"))
                reportParameterCollection(2) = New ReportParameter("custid", Request.QueryString("custname"))
                reportParameterCollection(3) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
                reportParameterCollection(4) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))
                reportParameterCollection(5) = New ReportParameter("userid", Session("userid").ToString())
                reportParameterCollection(6) = New ReportParameter("burial_nonburial", Request.QueryString("burial_nonburial"))
            Else
                reportParameterCollection = New ReportParameter(5) {}

                reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billtocustid", Request.QueryString("billtocustomerid"))
                reportParameterCollection(2) = New ReportParameter("custid", Request.QueryString("custname"))
                reportParameterCollection(3) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
                reportParameterCollection(4) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))
                reportParameterCollection(5) = New ReportParameter("userid", Session("userid").ToString())
            End If



            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()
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