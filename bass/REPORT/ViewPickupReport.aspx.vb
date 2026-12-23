
Imports BASS.GlobalValues
Imports Microsoft.Reporting.WebForms
Imports System.Configuration.ConfigurationManager

Partial Class REPORT_ViewPickupReport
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
        Dim dsReport As New DataSet
        Dim StrSql As String

        Try

            Dim zoneids As String = Request.QueryString("regionid")
            Dim branchids As String = Request.QueryString("branchid")
            Dim billid As Integer = Request.QueryString("billtocustid")
            Dim custid As Integer = Request.QueryString("customerids")

            Dim fromdate As String = Request.QueryString("FromDtTm")
            Dim todate As String = Request.QueryString("ToDtTm")



            Dim reportParameterCollection As ReportParameter() = New ReportParameter(5) {}
            Me.ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            Me.ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials(145)
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS1_ServerName"))

            'Me.ReportViewer1.ServerReport.ReportPath = "/SSRSReport/DBPIndusIndReport"

            StrSql = "select reportname from T_DBPCustomerWiseReport where billtocustomerid = " & Val(billid) & " and customerid = " & Val(custid)
            dsReport = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, StrSql)

            If dsReport.Tables(0).Rows.Count > 0 Then
                If dsReport.Tables(0).Rows(0).Item("reportName") <> "" Then
                    Me.ReportViewer1.ServerReport.ReportPath = "/SSRSReport/" & dsReport.Tables(0).Rows(0).Item("ReportName")
                Else
                    Exit Sub
                End If
            Else
                Exit Sub
            End If


            
            Me.ReportViewer1.ShowCredentialPrompts = False
            Me.ReportViewer1.ShowParameterPrompts = False
            Me.ReportViewer1.ShowPrintButton = True

            reportParameterCollection(0) = New ReportParameter("zoneids", zoneids)
            reportParameterCollection(1) = New ReportParameter("branchids", branchids)
            reportParameterCollection(2) = New ReportParameter("BillCustid", billid)
            reportParameterCollection(3) = New ReportParameter("Customerid", custid)
            reportParameterCollection(4) = New ReportParameter("fromdate", fromdate)
            reportParameterCollection(5) = New ReportParameter("todate", todate)
            Me.ReportViewer1.ShowToolBar = True

            Me.ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            Me.ReportViewer1.ServerReport.Refresh()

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
