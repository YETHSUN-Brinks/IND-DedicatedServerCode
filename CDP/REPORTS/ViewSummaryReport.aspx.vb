
Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager
Imports BASS.BrinksArya.BusinessLogicLayer

Partial Class REPORTS_ViewSummaryReport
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

            Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials

            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            Me.ReportViewer1.ServerReport.ReportPath = "/CITMISSummary"
            Me.ReportViewer1.ShowCredentialPrompts = True
            Me.ReportViewer1.ShowParameterPrompts = False
            Me.ReportViewer1.ShowPrintButton = True
            ReportViewer1.ShowToolBar = True
            reportParameterCollection(0) = New ReportParameter("Pickupdate", Request.QueryString("Pickupdate"))
            reportParameterCollection(1) = New ReportParameter("BranchId", Request.QueryString("BranchId"))
            reportParameterCollection(2) = New ReportParameter("Billtocustomerid", Request.QueryString("Billtocustomerid"))
            reportParameterCollection(3) = New ReportParameter("servicecustomercode", Request.QueryString("servicecustomercode"))

            Dim objData = New brbilltocust
            Dim Ds As New DataSet
            Dim Ds1 As New DataSet
         
           

            ReportViewer1.LocalReport.DataSources.Clear()

          
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()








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
