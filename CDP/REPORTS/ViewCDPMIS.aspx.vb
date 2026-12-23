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

Partial Class REPORTS_ViewCDPMIS
    Inherits System.Web.UI.Page
    'Dim QryBuilder As New StringBuilder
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
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim branchid, branchname As String
    Dim rundate, runno As String
    Dim brname As String
    Dim custname As String
    Dim billtocustid As String
    Dim custid As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                If Request.QueryString("style").Equals("HTML") Then
                    ShowReport()
                ElseIf Request.QueryString("style").Equals("PDF") Then
                    ShowReport()
                    'showPDF()
                ElseIf Request.QueryString("style").Equals("Excel") Then
                    ShowReport()
                    'showEXL()
                End If
            End If
        Catch ex As Exception


        End Try
    End Sub
    'Private Sub showPDF()
    '    crReportDocument.RecordSelectionFormula = QryBuilder.ToString
    '    Dim oStream As New MemoryStream
    '    oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
    '    Response.Clear()
    '    Response.Buffer = True
    '    Page.Response.ContentType = "application/pdf"
    '    Response.BinaryWrite(oStream.ToArray())
    '    Response.End()
    'End Sub
    'Private Sub showEXL()
    '    crReportDocument.RecordSelectionFormula = QryBuilder.ToString
    '    Dim oStream As New MemoryStream
    '    oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
    '    Response.Clear()
    '    Response.Buffer = True
    '    Page.Response.ContentType = "application/vnd.ms-excel"
    '    Response.BinaryWrite(oStream.ToArray())
    '    Response.End()
    'End Sub
    'Private Function DataSetConncetionSummary(ByVal StrQuery As String) As DataSet
    '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, StrQuery)
    'End Function
    'Private Sub ShowReport()
    '    Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    branchid = Convert.ToInt32(Request.QueryString("branchid"))
    '    branchname = Request.QueryString("brname")
    '    customerid = Convert.ToInt32(Request.QueryString("custid"))
    '    fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
    '    todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
    '    Dim frommonthf, tomonthf, branch As FormulaFieldDefinition
    '    Dim configPath As String = "/CDP"
    '    Dim appStgs As NameValueCollection = ConfigurationManager.AppSettings
    '    Dim ds As New DataSet

    '    If branchid = 0 Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_CDP_MIS_DS.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" WHERE V_CDP_MIS_DS.branchid in (" & Session("branchids") & ")")
    '    ElseIf branchid > 0 Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_CDP_MIS_DS.branchid = " & branchid) Else QryBuilder.Append(" WHERE V_CDP_MIS_DS.branchid = " & branchid)
    '    End If

    '    If customerid <> 0 Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_CDP_MIS_DS.customerid  in  (" & customerid & ")") Else QryBuilder.Append(" WHERE V_CDP_MIS_DS.customerid   in  (" & customerid & ")")
    '    End If
    '    If Trim(fromdate) <> "" And Trim(todate) <> "" Then
    '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_CDP_MIS_DS.pickupdate between '" & fromdate & "' and '" & todate & "'") Else QryBuilder.Append(" WHERE V_CDP_MIS_DS.pickupdate between '" & fromdate & "' and '" & todate & "'")
    '    End If

    '    ds = DataSetConncetionSummary("select pickupdate,depslipno,sealno,stopid,stopdesc,customername,HirarchyCode,n1000,n500,n100,n50,n20,n10,n5,n2,n1,TotalCoinAmt,TotalAmt,branchid,customerid,branchname,accountno,hierarchycode,ismailsend,c5,c2,c1,c50p,c25p,billtocustomerid,custsubcode,scratchcardno,cityname,zonename,dsc010,pcc010,dsc05,pcc05,dsc01,pcc01,dealercode,rejectedreason from V_CDP_MIS_DS " & QryBuilder.ToString)

    '    crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()

    '    If Request.QueryString("rpt") = 1 Then

    '        'crReportDocument.Load(Server.MapPath("ViewDS.rpt"), OpenReportMethod.OpenReportByTempCopy)
    '        crReportDocument.Load("F:\CDP\REPORTS\ViewDS.rpt", OpenReportMethod.OpenReportByTempCopy)

    '        crReportDocument.SetDataSource(ds.Tables(0))

    '        crReportDocument.Refresh()

    '        Me.crviewer.ReportSource = crReportDocument


    '    ElseIf Request.QueryString("rpt") = 3 Then
    '        crReportDocument.Load(Server.MapPath("..\Reports\ViewDiff.rpt"), OpenReportMethod.OpenReportByTempCopy)

    '        crReportDocument.SetDataSource(ds.Tables(0))

    '        crReportDocument.Refresh()



    '    ElseIf Request.QueryString("rpt") = 2 Then
    '        crReportDocument.Load(Server.MapPath("..\Reports\ViewPhy.rpt"), OpenReportMethod.OpenReportByTempCopy)

    '        crReportDocument.SetDataSource(ds.Tables(0))

    '        crReportDocument.Refresh()


    '    End If






    '    frommonthf = crReportDocument.DataDefinition.FormulaFields.Item("Fromdate")
    '    frommonthf.Text = "'" & Request.QueryString("fromdate") & "'"

    '    tomonthf = crReportDocument.DataDefinition.FormulaFields.Item("Todate")
    '    tomonthf.Text = "'" & Request.QueryString("todate") & "'"

    '    branch = crReportDocument.DataDefinition.FormulaFields.Item("branchname")
    '    branch.Text = "'" & branchname & "'"

    '    ' Call TrapError(er)

    'End Sub

    Private Sub ShowReport()
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            billtocustid = Request.QueryString("billcustid")
            custid = Request.QueryString("custid")

            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            ReportViewer1.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            ReportViewer1.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))
            Dim result As SqlDataReader = ObjCommon.GetReportNameintername(billtocustid)
            If result.HasRows Then
                If result.Read Then

                    If result("internalmisreport") = "" Then

                        branchid = Request.QueryString("branchid")
                        branchname = Request.QueryString("brname")
                        customerid = Request.QueryString("custid")
                        fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
                        todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))                        
                        Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}                       
                        ReportViewer1.ServerReport.ReportPath = "/ViewDS"
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowPrintButton = True
                        reportParameterCollection1(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                        reportParameterCollection1(1) = New ReportParameter("billtocustomerid", Request.QueryString("billcustid"))
                        reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custid"))
                        reportParameterCollection1(3) = New ReportParameter("fromdate", fromdate)
                        reportParameterCollection1(4) = New ReportParameter("todate", todate)

                        ReportViewer1.ShowToolBar = True
                        ReportViewer1.ShowParameterPrompts = False
                        ReportViewer1.ShowCredentialPrompts = False
                        ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
                        ReportViewer1.ServerReport.Refresh()

                    ElseIf result("internalmisreport") = "rptCDPMISDeutsche_New" Then

                        If billtocustid = 738 And custid = 5465 Then

                            ReportViewer1.ServerReport.ReportPath = "/rptCDPMISDeutsche_Amezon"
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowPrintButton = True
                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                            reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
                            reportParameterCollection(1) = New ReportParameter("pickupdate", ObjCommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                            reportParameterCollection(2) = New ReportParameter("todate", ObjCommon.GetUSFormatDate(Request.QueryString("todate")))
                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()

                        Else

                            ReportViewer1.ServerReport.ReportPath = "/rptCDPMISDeutsche_New"
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowPrintButton = True
                            Dim reportParameterCollection As ReportParameter() = New ReportParameter(2) {}
                            reportParameterCollection(0) = New ReportParameter("whereclause", Request.QueryString("whereclause"))
                            reportParameterCollection(1) = New ReportParameter("pickupdate", ObjCommon.GetUSFormatDate(Request.QueryString("pickupdate")))
                            reportParameterCollection(2) = New ReportParameter("todate", ObjCommon.GetUSFormatDate(Request.QueryString("todate")))
                            ReportViewer1.ShowToolBar = True
                            ReportViewer1.ShowParameterPrompts = False
                            ReportViewer1.ShowCredentialPrompts = False
                            ReportViewer1.ServerReport.SetParameters(reportParameterCollection)
                            ReportViewer1.ServerReport.Refresh()

                        End If
                    End If
                End If
            Else

                branchid = Request.QueryString("branchid")
                branchname = Request.QueryString("brname")
                customerid = Request.QueryString("custid")
                fromdate = ObjCommon.GetUSFormatDate(Request.QueryString("fromdate"))
                todate = ObjCommon.GetUSFormatDate(Request.QueryString("todate"))
                Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(4) {}
                ReportViewer1.ServerReport.ReportPath = "/ViewDS"
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowPrintButton = True
                reportParameterCollection1(0) = New ReportParameter("branchids", Request.QueryString("branchid"))
                reportParameterCollection1(1) = New ReportParameter("billtocustomerid", Request.QueryString("billcustid"))
                reportParameterCollection1(2) = New ReportParameter("customerids", Request.QueryString("custid"))
                reportParameterCollection1(3) = New ReportParameter("fromdate", fromdate)
                reportParameterCollection1(4) = New ReportParameter("todate", todate)

                ReportViewer1.ShowToolBar = True
                ReportViewer1.ShowParameterPrompts = False
                ReportViewer1.ShowCredentialPrompts = False
                ReportViewer1.ServerReport.SetParameters(reportParameterCollection1)
                ReportViewer1.ServerReport.Refresh()

            End If

        Catch ex As Exception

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
        'crReportDocument.Close()
        'crReportDocument.Dispose()
    End Sub
End Class