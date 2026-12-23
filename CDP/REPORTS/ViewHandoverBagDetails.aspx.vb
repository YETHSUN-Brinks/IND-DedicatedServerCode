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
Partial Class REPORTS_ViewHandoverBagDetails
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

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                Call reportdemo()
            End If
        Catch ex As Exception


        End Try
    End Sub
    Sub reportdemo()
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
        ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
        ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
        Dim rblShowReport = Request.QueryString("rblShowReport")
        If rblShowReport = "1" Then

            'added on 25/11/2022
            Dim constr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Dim con As SqlConnection = New SqlConnection(constr)
            con.Open()
            Dim Branch = Request.QueryString("brinchids")
            Dim cmd As SqlCommand = New SqlCommand("GETBrabch_CDP", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@branchid", Branch)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            Dim sda As New SqlDataAdapter(cmd)
            con.Close()
            Dim dt As New DataTable
            sda.Fill(dt)

            If (dt.Rows.Count > 0) Then
                ' If (Request.QueryString("brinchids") = "6" Or Request.QueryString("brinchids") = "7" Or Request.QueryString("brinchids") = "43" Or Request.QueryString("brinchids") = "1" Or Request.QueryString("brinchids") = "32" Or Request.QueryString("brinchids") = "57" Or Request.QueryString("brinchids") = "3" Or Request.QueryString("brinchids") = "72" Or Request.QueryString("brinchids") = "2218" Or Request.QueryString("brinchids") = "2219" Or Request.QueryString("brinchids") = "2220" Or Request.QueryString("brinchids") = "2221" Or Request.QueryString("brinchids") = "2222" Or Request.QueryString("brinchids") = "2274") Then
                Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}
                ReportViewer1.ServerReport.ReportPath = "/HandoverandAcceptedBagrouterpt_BagStatus"
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowPrintButton = True
                reportParameterCollection1(0) = New ReportParameter("branchid", Request.QueryString("brinchids"))
                reportParameterCollection1(1) = New ReportParameter("billtocusid", Request.QueryString("billcustid"))
                reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                reportParameterCollection1(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                reportParameterCollection1(4) = New ReportParameter("routeids", Request.QueryString("routeid"))
                ReportViewer1.ShowToolBar = True
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
                ReportViewer1.ServerReport.Refresh()
            Else
                Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}
                ReportViewer1.ServerReport.ReportPath = "/HandoverandAcceptedBagrouterpt"
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowPrintButton = True
                reportParameterCollection1(0) = New ReportParameter("branchid", Request.QueryString("brinchids"))
                reportParameterCollection1(1) = New ReportParameter("billtocusid", Request.QueryString("billcustid"))
                reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
                reportParameterCollection1(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
                reportParameterCollection1(4) = New ReportParameter("routeids", Request.QueryString("routeid"))
                ReportViewer1.ShowToolBar = True
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
                ReportViewer1.ServerReport.Refresh()
            End If

        End If
        If rblShowReport = "2" Then
If (Request.QueryString("brinchids") = "6" or Request.QueryString("brinchids") = "7" or Request.QueryString("brinchids") = "43" or Request.QueryString("brinchids") = "1" or Request.QueryString("brinchids") = "32" or Request.QueryString("brinchids") = "57") Then
            Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}
            ReportViewer1.ServerReport.ReportPath = "/HandoverandAcceptedBagbilingcust_BagStatus"
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            reportParameterCollection1(0) = New ReportParameter("branchid", Request.QueryString("brinchids"))
            reportParameterCollection1(1) = New ReportParameter("billtocusid", Request.QueryString("billcustid"))
            reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
            reportParameterCollection1(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
            reportParameterCollection1(4) = New ReportParameter("routeids", Request.QueryString("routeid"))
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
            ReportViewer1.ServerReport.Refresh()
 Else	
            Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}
            ReportViewer1.ServerReport.ReportPath = "/HandoverandAcceptedBagbilingcust"
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            reportParameterCollection1(0) = New ReportParameter("branchid", Request.QueryString("brinchids"))
            reportParameterCollection1(1) = New ReportParameter("billtocusid", Request.QueryString("billcustid"))
            reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
            reportParameterCollection1(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
            reportParameterCollection1(4) = New ReportParameter("routeids", Request.QueryString("routeid"))
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
            ReportViewer1.ServerReport.Refresh()
			End If

        End If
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
