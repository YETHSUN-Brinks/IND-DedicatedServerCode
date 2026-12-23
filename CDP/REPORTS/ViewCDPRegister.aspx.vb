
Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager
Imports BASS.BrinksArya.BusinessLogicLayer
Partial Class REPORTS_ViewCDPRegister
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                Call ShowReport()
            End If
        Catch ex As Exception


        End Try
    End Sub
    'Private Sub ShowReport()
    '    Dim strReportName As String
    '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    Try


    '        strReportName = "cdpRegisterreport"
    '        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
    '        Me.ReportViewer1.ServerReport.ReportPath = "/cdpRegisterreport"
    '        Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials()
    '        ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://10.195.20.185/ReportServer")
    '        Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
    '        reportParameterCollection(0) = New ReportParameter("pickupdate", Request.QueryString("pickupdate"))
    '        reportParameterCollection(1) = New ReportParameter("BranchId", Request.QueryString("BranchId"))
    '        reportParameterCollection(2) = New ReportParameter("Billtocustomerid", Request.QueryString("Billtocustomerid"))
    '        reportParameterCollection(3) = New ReportParameter("servicecustomercode", Request.QueryString("servicecustomercode")) 'servicecustomercode' 
    '        reportParameterCollection(4) = New ReportParameter("Todate", Request.QueryString("Todate"))

    '        ReportViewer1.ShowToolBar = True
    '        ReportViewer1.ShowParameterPrompts = False
    '        ReportViewer1.ShowCredentialPrompts = False
    '        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
    '        ReportViewer1.ServerReport.Refresh()


    '    Catch er As Exception
    '        TrapError(er)


    '    Finally
    '        objcommon.Dispose()
    '    End Try


    'End Sub



    Private Sub ShowReport()
        Dim strReportName As String
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try

            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials

            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            strReportName = "cdpRegisterreport"
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportPath = "/cdpRegisterreport"
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
            reportParameterCollection(0) = New ReportParameter("pickupdate", Request.QueryString("pickupdate"))
            reportParameterCollection(1) = New ReportParameter("BranchId", Request.QueryString("BranchId"))
            reportParameterCollection(2) = New ReportParameter("Billtocustomerid", Request.QueryString("Billtocustomerid"))
            reportParameterCollection(3) = New ReportParameter("servicecustomercode", Request.QueryString("servicecustomercode")) 'servicecustomercode' 
            reportParameterCollection(4) = New ReportParameter("Todate", Request.QueryString("Todate"))

            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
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

