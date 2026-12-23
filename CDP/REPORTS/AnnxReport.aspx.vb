
Imports Microsoft.Reporting.WebForms
Imports System.Net
Imports System.Data.SqlClient
Imports System.Reflection
Imports System.Net.NetworkCredential
Imports System.Collections.Specialized

Partial Class REPORTS_AnnxReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Page.IsPostBack = False) Then
                'If Request.QueryString("reportType") = "Detail" Then
                '    Call GenerateReport()
                'ElseIf Request.QueryString("reportType") = "Summary" Then

                'End If
                'Dim Query = Request.QueryString("Annx4").ToString()
                Dim Query = Session("QuertStr").ToString()
                Dim ReportName = Session("ReportName").ToString

                'Dim value As String = Query
                'Dim length As Integer = value.Length

                'Dim str As String = Query
                'str = str.Remove(0, length)


                If ReportName = "ICICIAnnx4" Or ReportName = "rdpCITModifiedReport" Then
                    Call GenerateReport(Query, ReportName)
                ElseIf ReportName = "ICICIAnnx7" Then
                    GenerateReportAnnx7(Query, ReportName)
                ElseIf ReportName = "ICICIAnnx9" Then
                    Call GenerateReportAnnx9(Query)
                ElseIf ReportName = "DiscrepancyReport" Then
                    Call GenerateReportDiscrepany(Query)
                ElseIf ReportName = "ICICIAnnx2" Then
                    GenerateReportAnnx2(Query, Session("fromdate").ToString(), Session("todate").ToString(), ReportName)
                ElseIf ReportName = "ICICIAnnx8" Then
                    Call GenerateReportAnnx8("Open", ReportName)
                Else
                    Call GenerateReport(Query, ReportName)
                End If
            ElseIf Request.QueryString("reportType") = "Summary" Then

                'End If

            End If
        Catch ex As Exception

        End Try

    End Sub

    Sub GenerateReport(ByVal WhereClause As String, ByVal strReportName As String)
        Try

            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            ''MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://10.195.20.249" & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            MyReportViewer.ServerReport.ReportPath = "/" & strReportName
            MyReportViewer.ShowCredentialPrompts = True
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
			
            Dim reportParameterCollection As ReportParameter() '= New ReportParameter(0) {}

            If Session("ReportName").ToString = "rdpCITModifiedReport" Then
                reportParameterCollection = New ReportParameter(1) {}
                reportParameterCollection(0) = New ReportParameter("fromdate", Session("fromdate").ToString())
                reportParameterCollection(1) = New ReportParameter("todate", Session("todate").ToString())
            Else
                reportParameterCollection = New ReportParameter(0) {}
                reportParameterCollection(0) = New ReportParameter("whereclause", WhereClause)
            End If
			
            MyReportViewer.ShowToolBar = True

            '  MyReportViewer.ShowParameterPrompts = False
            '  MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub
    Sub GenerateReportAnnx7(ByVal WhereClause As String, ByVal strReportName As String)
        Try

            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            ''MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://10.195.20.249" & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            MyReportViewer.ServerReport.ReportPath = "/" & strReportName
            MyReportViewer.ShowCredentialPrompts = True
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
            reportParameterCollection(0) = New ReportParameter("WhereClause", WhereClause)
            reportParameterCollection(1) = New ReportParameter("FromDate", Session("fromdate").ToString())
            reportParameterCollection(2) = New ReportParameter("ToDate", Session("todate").ToString())
            MyReportViewer.ShowToolBar = True

            '  MyReportViewer.ShowParameterPrompts = False
            '  MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub
    Sub GenerateReportAnnx8(ByVal statusid As String, ByVal strReportName As String)
        Try

            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            ''MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://10.195.20.249" & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            MyReportViewer.ServerReport.ReportPath = "/" & strReportName
            MyReportViewer.ShowCredentialPrompts = True
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
            reportParameterCollection(0) = New ReportParameter("statusid", statusid)
            reportParameterCollection(1) = New ReportParameter("fromdate", Session("fromdate").ToString())
            reportParameterCollection(2) = New ReportParameter("todate", Session("todate").ToString())
            MyReportViewer.ShowToolBar = True

            '  MyReportViewer.ShowParameterPrompts = False
            '  MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub
    Sub GenerateReportAnnx2(ByVal WhereClause As String, ByVal fromdate As String, ByVal todate As String, ByVal strReportName As String)
        Try

            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            'MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://10.195.20.249" & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            MyReportViewer.ServerReport.ReportPath = "/" & strReportName
            MyReportViewer.ShowCredentialPrompts = True
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
            reportParameterCollection(0) = New ReportParameter("whereclause", WhereClause)
            reportParameterCollection(1) = New ReportParameter("fromdate", fromdate)
            reportParameterCollection(2) = New ReportParameter("todate", todate)
            MyReportViewer.ShowToolBar = True

            '  MyReportViewer.ShowParameterPrompts = False
            '  MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub
    Sub GenerateReportAnnx9(ByVal WhereClause As String)
        Try

            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            MyReportViewer.ServerReport.ReportPath = "/ICICIAnnx9"
            MyReportViewer.ShowCredentialPrompts = True
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(0) {}
            reportParameterCollection(0) = New ReportParameter("whereclause", WhereClause)
            MyReportViewer.ShowToolBar = True

            '  MyReportViewer.ShowParameterPrompts = False
            '  MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub
Sub GenerateReportDiscrepany(ByVal WhereClause As String)
        Try

            MyReportViewer.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            MyReportViewer.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            MyReportViewer.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            MyReportViewer.ServerReport.ReportPath = "/DiscrepancyReport"
            MyReportViewer.ShowCredentialPrompts = True
            MyReportViewer.ShowParameterPrompts = False
            MyReportViewer.ShowPrintButton = True
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(0) {}
            reportParameterCollection(0) = New ReportParameter("whereclause", WhereClause)
            MyReportViewer.ShowToolBar = True

            '  MyReportViewer.ShowParameterPrompts = False
            '  MyReportViewer.ShowCredentialPrompts = False
            MyReportViewer.ServerReport.SetParameters(reportParameterCollection)
            MyReportViewer.ServerReport.Refresh()
        Catch ex As Exception

        End Try

    End Sub

End Class
