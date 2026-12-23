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
Imports ClosedXML.Excel


Partial Class REPORTS_ViewDiscReport

    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                Call reportdemo()
            End If
        Catch ex As Exception
            TrapError(ex)
        End Try
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            Dim rblShowReport = 0


            If rblShowReport = "0" Then

                Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(6) {}

                ReportViewer1.ServerReport.ReportPath = "/rptCITDisc"
                ReportViewer1.ShowPrintButton = True
                reportParameterCollection1(0) = New ReportParameter("branchids", Request.QueryString("branchids"))
                reportParameterCollection1(1) = New ReportParameter("billtocustomerid", Request.QueryString("billtocustomerid"))
                reportParameterCollection1(2) = New ReportParameter("customerid", Request.QueryString("customerid"))
                reportParameterCollection1(3) = New ReportParameter("ccv_nonccv", Request.QueryString("CVV_NONCCV"))
                reportParameterCollection1(4) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                reportParameterCollection1(5) = New ReportParameter("todate", Request.QueryString("todate"))
                reportParameterCollection1(6) = New ReportParameter("userid", Request.QueryString("UserId"))

                ReportViewer1.ShowToolBar = True
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
                ReportViewer1.ServerReport.Refresh()

            Else
                Dim jscript As String
                jscript = "<script language=JavaScript>alert('Report Not Found')<" & "/" & "script>"
                Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If

        Catch ex As Exception
            TrapError(ex)

        Finally
            objcommon.Dispose()
        End Try
    End Sub


    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub

    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub


End Class
