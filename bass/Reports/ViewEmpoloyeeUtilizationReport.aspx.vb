Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Web.Mail
Imports CrystalDecisions.Web
Imports System
Imports System.Data
Imports System.Text
Imports System.IO
Imports BASS.GlobalValues
Imports System.Web.Configuration
Imports System.Configuration
Imports System.Collections.Generic
Imports System.Data.SqlClient
Imports Microsoft.Reporting.WebForms
Imports System.Net.NetworkCredential
Imports System.Net
Imports System.Collections.Specialized

Partial Class REPORTS_ViewActiveATM
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
  

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                Dim ReportType As String = Request.QueryString("reportType")

                If ReportType = "Employee" Then

                    Call reportEmployee()

                ElseIf ReportType = "Vehicle" Then

                    Call reportVehicle()

                End If


            End If
        Catch ex As Exception


        End Try
    End Sub

    Sub reportEmployee()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            ReportViewer1.ServerReport.ReportPath = "/RPT_EmpolyeeWiseUtilization_Percent"

            Dim whereclause = Request.QueryString("whereclause")
            Dim month As String = Request.QueryString("month")
            Dim year As String = Request.QueryString("year")

            reportParameterCollection(0) = New ReportParameter("ATMwhereclause", whereclause)
            reportParameterCollection(1) = New ReportParameter("STOPwhereclause", whereclause)
            reportParameterCollection(2) = New ReportParameter("month", month)
            reportParameterCollection(3) = New ReportParameter("year", year)

            ReportViewer1.ShowPrintButton = True
            ReportViewer1.ShowToolBar = True

            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

        Finally
            objcommon.Dispose()
        End Try
    End Sub

    Sub reportVehicle()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            ReportViewer1.ServerReport.ReportPath = "/RPT_VehicleUtilization_New_test"

            Dim branchids As String = Request.QueryString("branchid")
            Dim fromdate As String = Request.QueryString("fromdate")
            Dim todate As String = Request.QueryString("todate")
            Dim year As String = Request.QueryString("year")

            If String.IsNullOrEmpty(fromdate) Then fromdate = Nothing
            If String.IsNullOrEmpty(todate) Then todate = Nothing

            reportParameterCollection(0) = New ReportParameter("year", year)
            reportParameterCollection(1) = New ReportParameter("branchid", branchids)
            reportParameterCollection(2) = New ReportParameter("fromdate", fromdate)
            reportParameterCollection(3) = New ReportParameter("todate", todate)


            ReportViewer1.ShowPrintButton = True
            ReportViewer1.ShowToolBar = True

            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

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

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As System.EventArgs) Handles btnBack.Click

        Server.Transfer("EmployeeUtilizationReport.aspx")

    End Sub

End Class
