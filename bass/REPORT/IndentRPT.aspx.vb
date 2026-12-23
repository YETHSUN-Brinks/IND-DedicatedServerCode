

Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager


Partial Class REPORT_IndentRPT
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                Dim _PDA As String = Request.QueryString("type")
                If _PDA = "PDA" Then
                    Call ShowReportPDA()
                Else
                    Call ShowReport()
                End If
            End If
        Catch ex As Exception


        End Try
    End Sub
    Private Sub ShowReport()

        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try

            Dim whereClause As String = Request.QueryString("whereclause")
            Dim atmoid As String = Request.QueryString("atmoid")
            Dim _type As String = Request.QueryString("type")
            Dim _routeids As String = IIf(String.IsNullOrEmpty((Request.QueryString("routeids").ToString)), "0", Request.QueryString("routeids"))


            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))

            'If (_type = 0) Then
            'Me.ReportViewer1.ServerReport.ReportPath = "/IndentAtmofficer"
            'ElseIf _type = 1 Then
            'Me.ReportViewer1.ServerReport.ReportPath = "/RegisterIndent"
            'ElseIf _type = 2 Then
            'Me.ReportViewer1.ServerReport.ReportPath = "/SummaryIndentrpt"           
            'ElseIf _type = 3 Then
            'Me.ReportViewer1.ServerReport.ReportPath = "/IndentVsReplDetail_rpt"
            'End If



            If (_type = 3) Then
                Me.ReportViewer1.ServerReport.ReportPath = "/IndentAtmofficer"
            ElseIf _type = 2 Then
                'Me.ReportViewer1.ServerReport.ReportPath = "/RegisterIndentWithoutATM"
                Me.ReportViewer1.ServerReport.ReportPath = "/RegisterIndentWithoutATMnew1"
            ElseIf _type = 1 Then
                ' Me.ReportViewer1.ServerReport.ReportPath = "/SummaryIndentrpt"
                Me.ReportViewer1.ServerReport.ReportPath = "/SummaryIndentrptnew1"
            ElseIf _type = 0 Then
                'Me.ReportViewer1.ServerReport.ReportPath = "/IndentVsReplDetail_rpt"
                Me.ReportViewer1.ServerReport.ReportPath = "/IndentVsReplDetail_rptnew1"
            ElseIf _type = 4 Then
                Me.ReportViewer1.ServerReport.ReportPath = "/RegisterIndent"
            ElseIf _type = 5 Then
                Me.ReportViewer1.ServerReport.ReportPath = "/Indentnew2"
            ElseIf _type = 6 Then
                Me.ReportViewer1.ServerReport.ReportPath = "/RegisterIndentWithoutATMroutewise"
            ElseIf _type = 7 Then
                Me.ReportViewer1.ServerReport.ReportPath = "/Indentnew3"
            End If


            If _type <> 0 And _type <> 5 And _type <> 7 Then
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                Me.ReportViewer1.ShowCredentialPrompts = False
                Me.ReportViewer1.ShowParameterPrompts = False
                Me.ReportViewer1.ShowPrintButton = True

                reportParameterCollection(0) = New ReportParameter("WhereClauseATM", whereClause)
                reportParameterCollection(1) = New ReportParameter("atmofficerid", atmoid)
                reportParameterCollection(2) = New ReportParameter("routeid", _routeids)
                Me.ReportViewer1.ShowToolBar = True

                Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                Me.ReportViewer1.ServerReport.Refresh()
            ElseIf _type = 0 Then
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                Me.ReportViewer1.ShowCredentialPrompts = False
                Me.ReportViewer1.ShowParameterPrompts = False
                Me.ReportViewer1.ShowPrintButton = True

                reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billTocustids", Request.QueryString("billtocustids"))
                reportParameterCollection(2) = New ReportParameter("servcustids", Request.QueryString("custids"))
                reportParameterCollection(3) = New ReportParameter("repldate", Request.QueryString("repldt"))
                reportParameterCollection(4) = New ReportParameter("routeids", Request.QueryString("drids"))
                Me.ReportViewer1.ShowToolBar = True

                Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                Me.ReportViewer1.ServerReport.Refresh()

            ElseIf _type = 5 Then
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                Me.ReportViewer1.ShowCredentialPrompts = False
                Me.ReportViewer1.ShowParameterPrompts = False
                Me.ReportViewer1.ShowPrintButton = True

                reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billTocustids", Request.QueryString("billtocustids"))
                reportParameterCollection(2) = New ReportParameter("servcustids", Request.QueryString("custids"))
                reportParameterCollection(3) = New ReportParameter("repldate", Request.QueryString("repldt"))
                reportParameterCollection(4) = New ReportParameter("routeids", Request.QueryString("drids"))
                Me.ReportViewer1.ShowToolBar = True

                Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                Me.ReportViewer1.ServerReport.Refresh()

            ElseIf _type = 7 Then
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                Me.ReportViewer1.ShowCredentialPrompts = False
                Me.ReportViewer1.ShowParameterPrompts = False
                Me.ReportViewer1.ShowPrintButton = True

                reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billTocustids", Request.QueryString("billtocustids"))
                reportParameterCollection(2) = New ReportParameter("servcustids", Request.QueryString("custids"))
                reportParameterCollection(3) = New ReportParameter("repldate", Request.QueryString("repldt"))
                reportParameterCollection(4) = New ReportParameter("routeids", Request.QueryString("drids"))
                Me.ReportViewer1.ShowToolBar = True

                Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                Me.ReportViewer1.ServerReport.Refresh()


            End If

        Catch er As Exception
            TrapError(er)
        Finally
            objcommon.Dispose()
        End Try


    End Sub

    Private Sub ShowReportPDA()

        Dim _Report As String = Request.QueryString("Report")

        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote

            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))

            Me.ReportViewer1.ServerReport.ReportPath = "/PDA_UTILIZATION_REPORT"

            Dim reportParameterCollection As ReportParameter() = New ReportParameter(1) {}
            Me.ReportViewer1.ShowCredentialPrompts = False
            Me.ReportViewer1.ShowParameterPrompts = False
            Me.ReportViewer1.ShowPrintButton = True


            reportParameterCollection(0) = New ReportParameter("branchids", Session("branchids").ToString())
            reportParameterCollection(1) = New ReportParameter("reporttype", _Report)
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
