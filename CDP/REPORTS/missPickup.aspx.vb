Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager
Imports BASS.BrinksArya.BusinessLogicLayer


Partial Class missPickup
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    'Dim crTableLogOnInfo As New TableLogOnInfo
    'Dim crConnectionInfo As New ConnectionInfo
    'Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    'Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    'Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    'Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Dim irno As Integer
    Dim destinationcityid As Integer
    Dim consolid As Integer
    Dim chaid As Integer
    Dim hours As String
    Dim minutes As Integer
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim billtocustomerid As String
    Dim branchid, branchname, customername, billtocustomer As String
    Dim rundate, runno As String
    Dim brname As String
    Dim custname As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                Call reportdemo()
            End If
        Catch ex As Exception


        End Try
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))



            ReportViewer1.ServerReport.ReportPath = "/missPickup"


            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = True
            ReportViewer1.ShowPrintButton = True
            'Dim reportParameterCollection As ReportParameter() = New ReportParameter(1) {}
            'reportParameterCollection(0) = New ReportParameter("username", "vaghelacn", False)
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = True
            ReportViewer1.ShowCredentialPrompts = False
            'ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

            'ReportViewer1.ShowCredentialPrompts = False
            'ReportViewer1.ShowParameterPrompts = True
            'ReportViewer1.ShowPrintButton = True
            'Dim rptParams As List(Of ReportParameter) = New List(Of ReportParameter)()
            'Dim param As ReportParameter = New ReportParameter("branch")
            'Dim values As String() = New String() {"P1", "P2"}
            'param.Values.AddRange(values)
            'rptParams.Add(param)
            'Me.ReportViewer1.ServerReport.SetParameters(rptParams)

            'ReportViewer1.ShowToolBar = True
            'ReportViewer1.ShowParameterPrompts = True
            'ReportViewer1.ShowCredentialPrompts = False
            'ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            'ReportViewer1.ServerReport.Refresh()

        Finally
            objcommon.Dispose()
        End Try
    End Sub





#Region "ERROR"
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Response.Redirect("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub
#End Region

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        'crReportDocument.Close()
        'crReportDocument.Dispose()
    End Sub
End Class
