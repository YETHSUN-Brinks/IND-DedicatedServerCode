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


Partial Class REPORTS_viewcustdetail
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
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
    Dim custid As String
    Dim custid1 As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                'If Request.QueryString("style").Equals("HTML") Then
                '    ShowReport()
                'ElseIf Request.QueryString("style").Equals("PDF") Then
                '    ShowReport()
                '    showPDF()
                'ElseIf Request.QueryString("style").Equals("Excel") Then
                '    ShowReport()
                '    showEXL()
                'End If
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
            Dim rblShowReport = Request.QueryString("rblShowReport")
            Dim billtocustid = Request.QueryString("billcustid")
            Dim customerid = Request.QueryString("custmerid")
            Dim rtype = Request.QueryString("rtype")
            Dim DSB = Request.QueryString("DSB")
            Dim RepType = Request.QueryString("RepType")

            ' Dim result As SqlDataReader = objcommon.GetReportName(billtocustid)
            Dim result As SqlDataReader = objcommon.GetReportName1(billtocustid, customerid, rtype)
            If result.HasRows Then
                If result.Read Then
                    If rtype = "ByBill" Then
                        'aaded by priyanka on 09052025
                        If RepType = "Cooperate" Then
                            ReportViewer1.ServerReport.ReportPath = "/" & result("reportname")
                        ElseIf RepType = "Retail" Then
                            Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(3) {}
                            ReportViewer1.ServerReport.ReportPath = "/RetailReport_HDFC_New"
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowPrintButton = True
                            reportParameterCollection1(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection1(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            reportParameterCollection1(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                            reportParameterCollection1(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
                            ReportViewer1.ServerReport.Refresh()
                            Return
                        End If
                    Else
                        custid = result.GetValue(1)
                        ReportViewer1.ServerReport.ReportPath = "/" & result("reportname")
                    End If

                End If
            End If

            If rblShowReport = "4" Then

                Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}
                'Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
                'Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
                'ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
                'ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
                ReportViewer1.ServerReport.ReportPath = "/cdp_phy_dep_discrepancy"
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowPrintButton = True
                reportParameterCollection1(0) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                reportParameterCollection1(1) = New ReportParameter("billcustomer", Request.QueryString("billcustid"))
                reportParameterCollection1(2) = New ReportParameter("servicecustomer", Request.QueryString("custmerid"))
                reportParameterCollection1(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                reportParameterCollection1(4) = New ReportParameter("todate", Request.QueryString("todate"))

                ReportViewer1.ShowToolBar = True
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
                ReportViewer1.ServerReport.Refresh()

            End If

            If (result.HasRows) Then
                If rblShowReport = "1" Then
                    ReportViewer1.ShowCredentialPrompts = False
                    ReportViewer1.ShowParameterPrompts = False
                    ReportViewer1.ShowPrintButton = True
                    If billtocustid = "4" Or billtocustid = "9" Then
                        'If customerid = "" Then
                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        'reportParameterCollection2(0) = New ReportParameter("fromdate", Convert.ToDateTime("02/02/2014"))
                        'reportParameterCollection2(1) = New ReportParameter("todate", Convert.ToDateTime("25/02/2014"))
                        reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                        reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()
                        '  End If
                    ElseIf billtocustid = "23" Then ' changes done on date 22092016 because of brinksportal changes (all,burial,nonburial)
                        If customerid = custid Then
                            Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                            reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            'reportParameterCollection2(0) = New ReportParameter("fromdate", Convert.ToDateTime("02/02/2014"))
                            'reportParameterCollection2(1) = New ReportParameter("todate", Convert.ToDateTime("25/02/2014"))
                            reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                            reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                            ReportViewer1.ServerReport.Refresh()

                        Else


                            Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}
                            reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            'reportParameterCollection2(0) = New ReportParameter("fromdate", Convert.ToDateTime("02/02/2014"))
                            'reportParameterCollection2(1) = New ReportParameter("todate", Convert.ToDateTime("25/02/2014"))
                            reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                            reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                            reportParameterCollection2(4) = New ReportParameter("type", "")
                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                            ReportViewer1.ServerReport.Refresh()
                        End If
						ElseIf billtocustid = "308" And customerid = "8355" And rtype = "ByCust" Then 'added by priyanka on 27042026 for SBI MUMBACASH
							Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(1) {}

							reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
							reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))

							ReportViewer1.ShowToolBar = True
							ReportViewer1.ShowParameterPrompts = False
							ReportViewer1.ShowCredentialPrompts = False
							ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
							ReportViewer1.ServerReport.Refresh()


                    ElseIf billtocustid = "16" Then
                        If customerid = custid Then
                            Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                            reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            'reportParameterCollection2(0) = New ReportParameter("fromdate", Convert.ToDateTime("02/02/2014"))
                            'reportParameterCollection2(1) = New ReportParameter("todate", Convert.ToDateTime("25/02/2014"))
                            reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                            reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                            ReportViewer1.ServerReport.Refresh()
                        Else
                            Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                            reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            'reportParameterCollection2(0) = New ReportParameter("fromdate", Convert.ToDateTime("02/02/2014"))
                            'reportParameterCollection2(1) = New ReportParameter("todate", Convert.ToDateTime("25/02/2014"))
                            reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                            reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                            ReportViewer1.ServerReport.Refresh()
                        End If
                    ElseIf billtocustid = "184" And DSB = "DSB" Then
                        Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                        ReportViewer1.ServerReport.ReportPath = "/RatnakarBanklRpt_DSB_New"
                        reportParameterCollection(0) = New ReportParameter("WhereClause", Request.QueryString("whereclause"))
                        reportParameterCollection(1) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection(2) = New ReportParameter("todate", Request.QueryString("todate"))
                        'reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                        ReportViewer1.ShowToolBar = True

                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                        ReportViewer1.ServerReport.Refresh()
                    ElseIf billtocustid = "184" Then
                        Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                        'ReportViewer1.ServerReport.ReportPath = "/cdp_deutsche_capitalfirst_rpt"
                        reportParameterCollection(0) = New ReportParameter("WhereClause", Request.QueryString("whereclause"))
                        reportParameterCollection(1) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection(2) = New ReportParameter("todate", Request.QueryString("todate"))
                        'reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                        ReportViewer1.ShowToolBar = True

                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                        ReportViewer1.ServerReport.Refresh()
                    ElseIf billtocustid = "3" Then

                        If customerid = custid Then
                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                            'ReportViewer1.ServerReport.ReportPath = "/cdp_deutsche_capitalfirst_rpt"
                            reportParameterCollection(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            reportParameterCollection(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                            reportParameterCollection(3) = New ReportParameter("billtocusid", billtocustid)
                            reportParameterCollection(4) = New ReportParameter("branchid", Request.QueryString("brinchids"))
                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()
                        Else
                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                            reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
                            reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                            reportParameterCollection(2) = New ReportParameter("todate", Request.QueryString("todate"))
                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()

                        End If

                    ElseIf billtocustid = "738" Then
                        ' added by priyanka 05092023
                        If customerid = "3330" Or customerid = "3209" Then
                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
                            ReportViewer1.ServerReport.ReportPath = "/cdp_LibertyVideocon_MIS_rpt"
                            reportParameterCollection(0) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                            reportParameterCollection(1) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                            reportParameterCollection(2) = New ReportParameter("pickupdate", Request.QueryString("fromdate"))
                            reportParameterCollection(3) = New ReportParameter("todate", Request.QueryString("todate"))
                            ReportViewer1.ShowToolBar = True

                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()
                            'end

                        ElseIf customerid = custid Then
                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(5) {}
                            'ReportViewer1.ServerReport.ReportPath = "/cdp_deutsche_capitalfirst_rpt"
                            reportParameterCollection(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            reportParameterCollection(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                            reportParameterCollection(3) = New ReportParameter("billtocusid", billtocustid)
                            reportParameterCollection(4) = New ReportParameter("branchid", Request.QueryString("brinchids"))
                            reportParameterCollection(5) = New ReportParameter("Cityid", "")

                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()

                        ElseIf customerid = "1572" Then

                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(5) {}
                            ReportViewer1.ServerReport.ReportPath = "/cdp_Idea_Cellular_MIS_rpt_New"
                            reportParameterCollection(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                            reportParameterCollection(1) = New ReportParameter("todate", Request.QueryString("todate"))
                            reportParameterCollection(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                            reportParameterCollection(3) = New ReportParameter("billtocusid", billtocustid)
                            reportParameterCollection(4) = New ReportParameter("branchid", Request.QueryString("brinchids"))
                            reportParameterCollection(5) = New ReportParameter("Cityid", "")
                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()

                        Else

                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                            ' ReportViewer1.ServerReport.ReportPath = "/rptCDPMISDeutsche_New"
                            reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
                            reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                            reportParameterCollection(2) = New ReportParameter("todate", Request.QueryString("todate"))
                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()
                        End If
                        'ElseIf billtocustid = "608" Or billtocustid = "381" Then
                        '    Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                        '    reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        '    reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        '    reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        '    reportParameterCollection2(3) = New ReportParameter("billtocustomerid", billtocustid)

                        '    ReportViewer1.ShowToolBar = True
                        '    ReportViewer1.ShowParameterPrompts = False
                        '    ReportViewer1.ShowCredentialPrompts = False
                        '    ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        '    ReportViewer1.ServerReport.Refresh()
                    ElseIf billtocustid = "608" Then
                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}
                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocustomerid", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("branchid", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()

                        ' ElseIf billtocustid = "858" Then

                        ' Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                        ' reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        ' reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        ' reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
                        ' reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

                        ' ReportViewer1.ShowToolBar = True
                        ' ReportViewer1.ShowParameterPrompts = False
                        ' ReportViewer1.ShowCredentialPrompts = False
                        ' ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ' ReportViewer1.ServerReport.Refresh()


                    ElseIf billtocustid = "381" Then
                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocustomerid", billtocustid)

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()




                    ElseIf billtocustid = "11" And customerid = "6966" Then
                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}
                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocusids", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("branchid", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()


                    ElseIf billtocustid = "1065" And customerid = "451" Then
                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}
                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocusid", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("cityids", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()



                    ElseIf billtocustid = "185" Or billtocustid = "520" Then
                        '185 - The Shamrao Vithal Co-operative Bank Ltd
                        '520 - Citizen Credit Bank
                        Dim reportParameterCollection As ReportParameter() = New ReportParameter(1) {}
                        reportParameterCollection(0) = New ReportParameter("billtocustomerid", billtocustid)
                        reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                        ReportViewer1.ShowToolBar = True

                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                        ReportViewer1.ServerReport.Refresh()

                    ElseIf billtocustid = "748" And customerid = "126" Then

                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocusids", billtocustid)

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()

                    ElseIf billtocustid = "76" And customerid = "9239" Then

                        Dim reportParameterCollection As ReportParameter() = New ReportParameter(1) {}
                        reportParameterCollection(0) = New ReportParameter("WhereClause", Request.QueryString("whereclause"))
                        reportParameterCollection(1) = New ReportParameter("date", Request.QueryString("fromdate"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                        ReportViewer1.ServerReport.Refresh()


                    ElseIf billtocustid = "76" And customerid <> "270" Then

                        Dim dt As New DataTable()
                        Dim cmd As SqlCommand = New SqlCommand("uspBOB_CDP_Report", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
                        cmd.CommandType = CommandType.StoredProcedure
						cmd.CommandTimeout = 180
                        cmd.Parameters.AddWithValue("@branchids", Request.QueryString("brinchids"))
                        cmd.Parameters.AddWithValue("@billtocustomerid", billtocustid)
                        cmd.Parameters.AddWithValue("@customerids", Request.QueryString("custmerid"))
                        cmd.Parameters.AddWithValue("@fromdate", Request.QueryString("fromdate"))
                        cmd.Parameters.AddWithValue("@todate", Request.QueryString("todate"))

                        Dim adr As New SqlDataAdapter(cmd)
                        adr.Fill(dt)

                        If dt.Rows.Count > 0 Then

                            Using wb As XLWorkbook = New XLWorkbook()

                                Dim ws = wb.Worksheets.Add(dt, "Sheet1")
                                wb.Worksheet("Sheet1").Row(1).InsertRowsAbove(1)
                                wb.Worksheet("Sheet1").Row(1).InsertRowsAbove(1)
                                wb.Worksheet("Sheet1").Row(1).InsertRowsAbove(1)
                                wb.Worksheet("Sheet1").Row(1).Cell(1).Value = "Brinks India Pvt Ltd."
                                wb.Worksheet("Sheet1").Row(2).Cell(1).Value = "Client Name"
                                wb.Worksheet("Sheet1").Row(2).Cell(2).Value = "BANK OF BARODA"
                                wb.Worksheet("Sheet1").Row(3).Cell(1).Value = "Pick up Date"
                                wb.Worksheet("Sheet1").Row(3).Cell(2).Value = Request.QueryString("fromdate")

                                Response.Clear()
                                Response.Buffer = True
                                Response.AddHeader("content-disposition", "attachment;filename=ExportBankOfBaroda.xls")
                                Response.Charset = ""
                                Response.ContentType = "application/vnd.ms-excel"

                                Using MyMemoryStream As New MemoryStream()
                                    wb.SaveAs(MyMemoryStream)

                                    MyMemoryStream.WriteTo(Response.OutputStream)
                                    Response.Flush()
                                    Response.End()
                                End Using

                            End Using
                        Else
                            Dim jscript As String
                            jscript = "<script language=JavaScript>alert('Record Not Found')<" & "/" & "script>"
                            Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        End If
                    ElseIf billtocustid = "76" And customerid = "270" Then

                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}

                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocusids", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("branchids", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()

                        'Added by Priyanka by KVB 
                    ElseIf billtocustid = "10" Then

                        Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                        ReportViewer1.ServerReport.ReportPath = "/cdpRegisterreport_KVB"
                        reportParameterCollection(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection(1) = New ReportParameter("Todate", Request.QueryString("todate"))
                        reportParameterCollection(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection(3) = New ReportParameter("billtocusid", billtocustid)
                        reportParameterCollection(4) = New ReportParameter("BranchId", Request.QueryString("brinchids"))
                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                        ReportViewer1.ServerReport.Refresh()

                    ElseIf billtocustid = "858" And DSB = "DSB" And rtype = "ByBill" Then

                        Dim dt As New DataTable()
                        Dim cmd As SqlCommand = New SqlCommand("usp_IDFCCustomerMISForDSB", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@branchids", Request.QueryString("brinchids"))
                        cmd.Parameters.AddWithValue("@billtocustomerid", billtocustid)
                        cmd.Parameters.AddWithValue("@customerids", Request.QueryString("custmerid"))
                        cmd.Parameters.AddWithValue("@fromdate", Request.QueryString("fromdate"))
                        cmd.Parameters.AddWithValue("@todate", Request.QueryString("todate"))

                        Dim adr As New SqlDataAdapter(cmd)
                        adr.Fill(dt)

                        If dt.Rows.Count > 0 Then

                            Using wb As XLWorkbook = New XLWorkbook()

                                Dim ws = wb.Worksheets.Add(dt, "Sheet1")
                                'ws.Worksheet.ShowRowColHeaders = False
                                'wb.Worksheet("Sheet1").Row(1).InsertRowsAbove(1)
                                'wb.Worksheet("Sheet1").Row(1).InsertRowsAbove(1)
                                'wb.Worksheet("Sheet1").Row(1).InsertRowsAbove(1)
                                'wb.Worksheet("Sheet1").Row(1).Cell(1).Value = "Brinks India Pvt Ltd."
                                'wb.Worksheet("Sheet1").Row(2).Cell(1).Value = "Client Name"
                                'wb.Worksheet("Sheet1").Row(2).Cell(2).Value = "IDFC"
                                'wb.Worksheet("Sheet1").Row(3).Cell(1).Value = "Pick up Date"
                                'wb.Worksheet("Sheet1").Row(3).Cell(2).Value = Request.QueryString("fromdate")

                                Response.Clear()
                                Response.Buffer = True
                                Response.AddHeader("content-disposition", "attachment;filename= " + "V009421" + "_" + ((Request.QueryString("pickupdate")).Replace("/", "")) + "_" + DateTime.Now.ToString("HHmmss") + "_" + "CSH" + ".csv")

                                Response.Charset = ""
                                Response.ContentType = "application/octet-stream"

                                Using MyMemoryStream As New MemoryStream()
                                    wb.SaveAs(MyMemoryStream)

                                    MyMemoryStream.WriteTo(Response.OutputStream)
                                    Response.Flush()
                                    Response.End()
                                End Using

                            End Using
                        Else
                            Dim jscript As String
                            jscript = "<script language=JavaScript>alert('Record Not Found')<" & "/" & "script>"
                            Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        End If

                    ElseIf billtocustid = "858" And customerid = "6804" And rtype = "ByCust" Then

                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}

                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocusid", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("cityids", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()
                    ElseIf billtocustid = "13" And rtype = "ByBill" Then

                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}

                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocusid", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("cityids", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()
                    ElseIf billtocustid = "20" And rtype = "ByBill" Then

                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}

                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocusid", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("cityids", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()
                    ElseIf billtocustid = "1353" And rtype = "ByBill" Then

                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}

                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocustomerid", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("branchid", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()

                        'Added by Priyanka for NKGSB  
                    ElseIf billtocustid = "71" And rtype = "ByBill" Then

                        Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(4) {}

                        reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection2(3) = New ReportParameter("billtocustomerid", billtocustid)
                        reportParameterCollection2(4) = New ReportParameter("branchid", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
                        ReportViewer1.ServerReport.Refresh()

                    Else
                        Dim reportParameterCollection As ReportParameter() = New ReportParameter(4) {}
                        'reportParameterCollection(0) = New ReportParameter("WhereClause", Request.QueryString("whereclause"))

                        'reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                        If customerid = "6776" And billtocustid = "981" Then

                            ReportViewer1.ServerReport.ReportPath = "/CDPCashpickupCatholicBankrpt"
                        ElseIf billtocustid = "1028" Then
                            ReportViewer1.ServerReport.ReportPath = "/CDPCashpickupALLBankrptForSCB"

                        Else

                            ReportViewer1.ServerReport.ReportPath = "/CDPCashpickupALLBankrpt"

                        End If
                        reportParameterCollection(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                        reportParameterCollection(1) = New ReportParameter("todate", Request.QueryString("todate"))
                        reportParameterCollection(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                        reportParameterCollection(3) = New ReportParameter("billtocusid", billtocustid)
                        reportParameterCollection(4) = New ReportParameter("cityids", Request.QueryString("brinchids"))

                        ReportViewer1.ShowToolBar = True

                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                        ReportViewer1.ServerReport.Refresh()
                    End If

                Else
                    If rblShowReport <> "4" Then
                        If rblShowReport = "1" Then
                            ReportViewer1.ServerReport.ReportPath = "/rptCDPMISNEW"
                        ElseIf rblShowReport = "2" Then
                            ReportViewer1.ServerReport.ReportPath = "/rptCDPCustomerMISNEW"
                        ElseIf rblShowReport = "3" Then
                            ReportViewer1.ServerReport.ReportPath = "/rptCDPGBOCustomerMISNEW"
                        End If
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowPrintButton = True
                        'Dim reportParameterCollection As ReportParameter() = New ReportParameter(1) {}
                        'reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
                        'reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                        Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                        reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
                        reportParameterCollection(1) = New ReportParameter("pickupdate", objcommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                        reportParameterCollection(2) = New ReportParameter("todate", Request.QueryString("todate"))
                        ReportViewer1.ShowToolBar = True

                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                        ReportViewer1.ServerReport.Refresh()
                    End If
                End If
            Else
                Dim jscript As String
                jscript = "<script language=JavaScript>alert('Report Not Found')<" & "/" & "script>"
                Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If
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
