

Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager
Partial Class REPORT_IndentUploadedRPT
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

        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try

            Dim whereClause As String = Request.QueryString("whereclause")
            Dim atmoid As String = Request.QueryString("atmoid")
            Dim _type As String = Request.QueryString("type")
            Dim _routeids As String = IIf(String.IsNullOrEmpty((Request.QueryString("routeids").ToString)), "0", Request.QueryString("routeids"))


            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))


          
            If _type = 0 Then
                'Me.ReportViewer1.ServerReport.ReportPath = "/Indent"
                 Me.ReportViewer1.ServerReport.ReportPath = "/Indentnew2"
            End If

                If _type <> 0 Then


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
                Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
                    Me.ReportViewer1.ShowCredentialPrompts = False
                    Me.ReportViewer1.ShowParameterPrompts = False
                    Me.ReportViewer1.ShowPrintButton = True

                reportParameterCollection(0) = New ReportParameter("branchid", Request.QueryString("branchid"))
                reportParameterCollection(1) = New ReportParameter("billTocustids", Request.QueryString("billtocustids"))
                reportParameterCollection(2) = New ReportParameter("servcustids", Request.QueryString("custids"))
                reportParameterCollection(3) = New ReportParameter("repldate", Request.QueryString("repldt"))
                'reportParameterCollection(4) = New ReportParameter("branchname", Request.QueryString("branchname"))
                ' reportParameterCollection(4) = New ReportParameter("billtocustomername", Request.QueryString("billtocustomername"))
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
