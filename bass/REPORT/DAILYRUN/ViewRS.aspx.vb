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
Imports Microsoft.Reporting.WebForms



Partial Class ViewVehicleUL
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    Dim irno As Integer
    Dim destinationcityid As Integer
    Dim consolid As Integer
    Dim chaid As Integer
    Dim fromdate As String
    Dim todate As String
    Dim vehicleid As String
    Dim branchid, branchname, billcustomerid As String
    Dim rundate, vno, runtodate As String
    Dim brname As String
    Dim custname As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Try

        If Not Page.IsPostBack Then

                If Request.QueryString("style").Equals("HTML") Then
                    ShowReport()
                ElseIf Request.QueryString("style").Equals("PDF") Then
                    ShowReport()
                ElseIf Request.QueryString("style").Equals("EXCEL") Then
                    ShowReport()
                End If
            End If
        'Catch ex As Exception


        'End Try
    End Sub
    Private Function GetConnectionString(ByVal Year As String) As String

        Return ConfigurationManager.ConnectionStrings(Year.ToString() & "_Report").ConnectionString.ToString()

    End Function


    Private Sub ShowReport()
        Dim report As String = Request.QueryString("reporttype")
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim zoneids As String, branchids As String, vehicletypeids As String, vehicleids As String

        If report = "inout" Then

            branchid = Request.QueryString("branchid")

            'rundate = ObjCommon.GetUSFormatDate(Request.QueryString("rundate"))
            'runtodate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))

            rundate = Request.QueryString("rundate")
            runtodate = Request.QueryString("todate")

            'zoneids = Request.QueryString("zoneids")
            zoneids = Request.QueryString("zoneids")
            'vehicletypeids = Request.QueryString("vehicletypeids")
            vehicletypeids = Request.QueryString("vtypeid")
            vehicleids = Request.QueryString("vehicleids")

            If branchid = "" Then
                branchids = Session("branchids")
            Else
                branchids = branchid
            End If

            'lblmessage.Text = branchids

            rundate = Request.QueryString("rundate")
            runtodate = Request.QueryString("todate")
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(6) {}
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            ReportViewer1.ServerReport.ReportPath = "/rptVehicleInAndOutRegister"
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            reportParameterCollection(0) = New ReportParameter("zoneids", zoneids)
            reportParameterCollection(1) = New ReportParameter("branchids", branchids)
            reportParameterCollection(2) = New ReportParameter("vehicletypeids", vehicletypeids)
            reportParameterCollection(3) = New ReportParameter("vehicleids", Session("vid").ToString())
            reportParameterCollection(4) = New ReportParameter("fromdate", rundate)
            reportParameterCollection(5) = New ReportParameter("todate", runtodate)
            reportParameterCollection(6) = New ReportParameter("ConnectionString", GetConnectionString(Request.QueryString("yr")))


            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

        Else
            rundate = ObjCommon.GetUSFormatDate(Request.QueryString("rundate"))
            runtodate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
            Dim reportParameterCollection As ReportParameter() = New ReportParameter(3) {}
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri(ConfigurationManager.AppSettings("SSRS_ServerName"))
            ReportViewer1.ServerReport.ReportPath = "/HiredVahicleInvoiceValidation"
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowPrintButton = True
            reportParameterCollection(0) = New ReportParameter("fromdate", rundate)
            reportParameterCollection(1) = New ReportParameter("todate", runtodate)
            reportParameterCollection(2) = New ReportParameter("branchids", Request.QueryString("branchid"))
            reportParameterCollection(3) = New ReportParameter("vehicleids", Session("vid").ToString())
            ReportViewer1.ShowToolBar = True
            ReportViewer1.ShowParameterPrompts = False
            ReportViewer1.ShowCredentialPrompts = False
            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
            ReportViewer1.ServerReport.Refresh()

        End If
        ObjCommon.Dispose()
        ' Call TrapError(er)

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