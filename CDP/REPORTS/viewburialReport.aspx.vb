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

Partial Class REPORTS_viewburialReport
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
         'Dim rblShowReport = Request.QueryString("rblShowReport")
         Dim billtocustid = Request.QueryString("billcustid")
         Dim rptname = Request.QueryString("rptname")
         Dim StrSql As String
         Dim dsReport As New DataSet


         Dim result As SqlDataReader = objcommon.GetReportName(billtocustid)

         StrSql = "select reportname from T_Burial_ReportName where billtocustomerid = " & Val(billtocustid)

         dsReport = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, StrSql)


       '  Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(7) {}

         'ReportViewer1.ServerReport.ReportPath = "/Burial_Yes_Rpt"

         If dsReport.Tables(0).Rows.Count > 0 Then
             If dsReport.Tables(0).Rows(0).Item("reportname") <> "" Then
                 ReportViewer1.ServerReport.ReportPath = "/" & dsReport.Tables(0).Rows(0).Item("reportname")
            
             End If
         End If

         If Request.QueryString("rptname") = "CDP_CustomerMIS_IDFC" Then
             ReportViewer1.ServerReport.ReportPath = "/CDP_CustomerMIS_IDFC_New"
         Else
             ReportViewer1.ServerReport.ReportPath = "/" & rptname
         End If


         ReportViewer1.ShowCredentialPrompts = False
         ReportViewer1.ShowParameterPrompts = False
         ReportViewer1.ShowPrintButton = True



         If Request.QueryString("rptname") = "CDP_CustomerMIS_IDFC" Then

             Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
             reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
             reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
             reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
             reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

             ReportViewer1.ShowToolBar = True
             ReportViewer1.ShowParameterPrompts = False
             ReportViewer1.ShowCredentialPrompts = False
             ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
             ReportViewer1.ServerReport.Refresh()

         ElseIf Request.QueryString("rptname") = "CDP_CustomerMIS_Deutsche_Bank" Then

             Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(3) {}
             reportParameterCollection2(0) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
             reportParameterCollection2(1) = New ReportParameter("todate", Request.QueryString("todate"))
             reportParameterCollection2(2) = New ReportParameter("branchids", Request.QueryString("brinchids"))
             reportParameterCollection2(3) = New ReportParameter("customerids", Request.QueryString("custmerid"))

             ReportViewer1.ShowToolBar = True
             ReportViewer1.ShowParameterPrompts = False
             ReportViewer1.ShowCredentialPrompts = False
             ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
             ReportViewer1.ServerReport.Refresh()

         ElseIf Request.QueryString("rptname") = "EZCASH_MIS_FORMAT" Then

             Dim reportParameterCollection2 As ReportParameter() = New ReportParameter(5) {}
             reportParameterCollection2(0) = New ReportParameter("branchids", Request.QueryString("brinchids"))
             reportParameterCollection2(1) = New ReportParameter("billtocustomerid", Request.QueryString("billcustid"))
             reportParameterCollection2(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
             reportParameterCollection2(3) = New ReportParameter("userid", Request.QueryString("userid"))
             reportParameterCollection2(4) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
             reportParameterCollection2(5) = New ReportParameter("todate", Request.QueryString("todate"))

             ReportViewer1.ShowToolBar = True
             ReportViewer1.ShowParameterPrompts = False
             ReportViewer1.ShowCredentialPrompts = False
             ReportViewer1.ServerReport.SetParameters(reportParameterCollection2)
             ReportViewer1.ServerReport.Refresh()

         Else

             Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(7) {}
             reportParameterCollection1(0) = New ReportParameter("branchids", Request.QueryString("brinchids"))
             reportParameterCollection1(1) = New ReportParameter("billtocustomerid", Request.QueryString("billcustid"))
             reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
             reportParameterCollection1(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
             reportParameterCollection1(4) = New ReportParameter("todate", Request.QueryString("todate"))
             reportParameterCollection1(5) = New ReportParameter("BranchName", Request.QueryString("BranchName"))
             reportParameterCollection1(6) = New ReportParameter("CustomerName", Request.QueryString("CustomerName"))
             reportParameterCollection1(7) = New ReportParameter("billtocustomer", Request.QueryString("billtocustomer"))


             ReportViewer1.ShowToolBar = True
             ReportViewer1.ShowParameterPrompts = False
             ReportViewer1.ShowCredentialPrompts = False
             ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
             ReportViewer1.ServerReport.Refresh()

         End If


         ' reportParameterCollection1(0) = New ReportParameter("branchids", Request.QueryString("brinchids"))
         ' reportParameterCollection1(1) = New ReportParameter("billtocustomerid", Request.QueryString("billcustid"))
         ' reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custmerid"))
         ' reportParameterCollection1(3) = New ReportParameter("fromdate", Request.QueryString("fromdate"))
         ' reportParameterCollection1(4) = New ReportParameter("todate", Request.QueryString("todate"))

         ' reportParameterCollection1(5) = New ReportParameter("BranchName", Request.QueryString("BranchName"))
         ' reportParameterCollection1(6) = New ReportParameter("CustomerName", Request.QueryString("CustomerName"))
         ' reportParameterCollection1(7) = New ReportParameter("billtocustomer", Request.QueryString("billtocustomer"))


         ' ReportViewer1.ShowToolBar = True
         ' ReportViewer1.ShowParameterPrompts = False
         ' ReportViewer1.ShowCredentialPrompts = False
         ' ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
         ' ReportViewer1.ServerReport.Refresh()


     
        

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
