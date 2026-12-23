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
Partial Class Reports_ViewReport
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Dim crdoc As New CrystalDecisions.CrystalReports.Engine.ReportDocument

    Dim irno As Integer
    Dim destinationcityid As Integer
    Dim consolid As Integer
    Dim chaid As Integer
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim branchid As Integer
    Dim rundate As String
    Dim custid, atmid, status As Integer
    Dim brname As String
    Dim custname As String
    Dim ds As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        If Not Page.IsPostBack Then


            crReportDocument = New CrystalDecisions.CrystalReports.Engine.ReportDocument()
            crReportDocument.Load(Server.MapPath("..\Reports\cdp.rpt"), OpenReportMethod.OpenReportByTempCopy)
            showPDF()

        End If
       
    End Sub
    Private Sub showPDF()

        Dim oStream As New MemoryStream
        oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/pdf"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        crReportDocument.Close()
        crReportDocument.Dispose()
    End Sub
End Class
