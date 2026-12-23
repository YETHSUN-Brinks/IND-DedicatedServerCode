Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized
Imports BASS.GlobalValues
Partial Class ViewCDPAnalysis
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        reportdemo()
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            Dim billtocust As String
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            If (Request.QueryString("rpttype") = 1) Then
                'If Request.QueryString("rname") = 1 Then
                '    If Request.QueryString("rpt") = 1 Then
                ReportViewer1.ServerReport.ReportPath = "/CDPAnalysisRouteRpt"
                '    ElseIf Request.QueryString("rpt") = 2 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYICICI"
                '    ElseIf Request.QueryString("rpt") = 3 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPICICI"
                '    End If
                'ElseIf Request.QueryString("rname") = 2 Then
                '    If Request.QueryString("rpt") = 1 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFC"
                '    ElseIf Request.QueryString("rpt") = 2 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYHDFC"
                '    ElseIf Request.QueryString("rpt") = 3 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFC"
                '    End If
                'End If

                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowPrintButton = True
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustid"))
                reportParameterCollection(2) = New ReportParameter("pickupdate", Request.QueryString("pickupdate"))
                ''reportParameterCollection(0) = New ReportParameter("FromDate", Request.QueryString("FromDate"))
                'reportParameterCollection(1) = New ReportParameter("ToDate", Request.QueryString("ToDate"))
                'reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
                'reportParameterCollection(1) = New ReportParameter("billtocustid", Request.QueryString("billtocustomerid"))
                'reportParameterCollection(2) = New ReportParameter("custid", Request.QueryString("custname"))
                'reportParameterCollection(3) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
                'reportParameterCollection(4) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))


                ReportViewer1.ShowToolBar = True

                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                ReportViewer1.ServerReport.Refresh()

            End If
            If (Request.QueryString("rpttype") = 2) Then
                'If Request.QueryString("rname") = 1 Then
                '    If Request.QueryString("rpt") = 1 Then
                ReportViewer1.ServerReport.ReportPath = "/CDPAnalysisRptBilltocust"
                '    ElseIf Request.QueryString("rpt") = 2 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYICICI"
                '    ElseIf Request.QueryString("rpt") = 3 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPICICI"
                '    End If
                'ElseIf Request.QueryString("rname") = 2 Then
                '    If Request.QueryString("rpt") = 1 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFC"
                '    ElseIf Request.QueryString("rpt") = 2 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYHDFC"
                '    ElseIf Request.QueryString("rpt") = 3 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFC"
                '    End If
                'End If
                'reportParameterCollection=new ReportParameter("param2", new string[] { null }, false);
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowPrintButton = True
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                'If (Request.QueryString("billtocustid") = "") Then
                '    billtocust = Nothing
                '    reportParameterCollection(0) = New ReportParameter("branchids", billtocust)
                'Else
                '    reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                'End If
                ''reportParameterCollection(0) = New ReportParameter("FromDate", Request.QueryString("FromDate"))
                reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustid"))
                reportParameterCollection(2) = New ReportParameter("pickupdate", Request.QueryString("pickupdate"))
                'reportParameterCollection(2) = New ReportParameter("custid", Request.QueryString("custname"))
                'reportParameterCollection(3) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
                'reportParameterCollection(4) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))


                ReportViewer1.ShowToolBar = True

                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                ReportViewer1.ServerReport.Refresh()
            End If
            If (Request.QueryString("rpttype") = 3) Then
                'If Request.QueryString("rname") = 1 Then
                '    If Request.QueryString("rpt") = 1 Then
                ReportViewer1.ServerReport.ReportPath = "/rptCdpMergingNonMergingAnalysis"
                '    ElseIf Request.QueryString("rpt") = 2 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYICICI"
                '    ElseIf Request.QueryString("rpt") = 3 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPICICI"
                '    End If
                'ElseIf Request.QueryString("rname") = 2 Then
                '    If Request.QueryString("rpt") = 1 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFC"
                '    ElseIf Request.QueryString("rpt") = 2 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTPHYHDFC"
                '    ElseIf Request.QueryString("rpt") = 3 Then
                '        ReportViewer1.ServerReport.ReportPath = "/CDPCUSTDEPSLIPHDFC"
                '    End If
                'End If
                'reportParameterCollection=new ReportParameter("param2", new string[] { null }, false);
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowPrintButton = True
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                'If (Request.QueryString("billtocustid") = "") Then
                '    billtocust = Nothing
                '    reportParameterCollection(0) = New ReportParameter("branchids", billtocust)
                'Else
                '    reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                'End If
                ''reportParameterCollection(0) = New ReportParameter("FromDate", Request.QueryString("FromDate"))
                reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("fromdate", Request.QueryString("pickupdate"))
                reportParameterCollection(2) = New ReportParameter("todate", Request.QueryString("pickupdate"))
                'reportParameterCollection(2) = New ReportParameter("custid", Request.QueryString("custname"))
                'reportParameterCollection(3) = New ReportParameter("fromdate", objcommon.GetUSFormatDate(Request.QueryString("fromdate")))
                'reportParameterCollection(4) = New ReportParameter("todate", objcommon.GetUSFormatDate(Request.QueryString("todate")))


                ReportViewer1.ShowToolBar = True

                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                ReportViewer1.ServerReport.Refresh()
            End If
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