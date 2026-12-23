Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient

Partial Class Default2
    Inherits System.Web.UI.Page
    Dim con As New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("connectionString").ConnectionString)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                'reportdemo()
                bindbranch()
                txtfromdate.Text = DateTime.Now.ToString("yyyy-MM-dd")
                txttodate.Text = DateTime.Now.ToString("yyyy-MM-dd")
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    Private Sub reportdemo()
        'Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Try
            'rptsum.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Remote
            rptsum.ProcessingMode = ProcessingMode.Remote
            rptsum.ServerReport.ReportServerCredentials = New ReportServerNetworkCredentials
            rptsum.ServerReport.ReportServerUrl = New Uri("http://" & ConfigurationManager.AppSettings("localIP") & "/" & ConfigurationManager.AppSettings("ReportServerName"))

            Dim reportParameterCollection1 As ReportParameter() = New ReportParameter(6) {}

            rptsum.ServerReport.ReportPath = "/PickupDepositsummary"
            rptsum.ShowCredentialPrompts = False
            rptsum.ShowParameterPrompts = False
            rptsum.ShowPrintButton = True
            reportParameterCollection1(0) = New ReportParameter("safe", txtsafe.Text)
            reportParameterCollection1(1) = New ReportParameter("fromdatetime", txtfromdate.Text)
            reportParameterCollection1(2) = New ReportParameter("Todatetime", txttodate.Text)
            reportParameterCollection1(3) = New ReportParameter("fromdate", txtfromtime.Text)
            reportParameterCollection1(4) = New ReportParameter("totime", txttotime.Text)
            reportParameterCollection1(5) = New ReportParameter("transid", txtactivityby.Text)
            reportParameterCollection1(6) = New ReportParameter("branchid", ddlbranch.SelectedValue)


            rptsum.ShowToolBar = True
            rptsum.ShowParameterPrompts = False
            rptsum.ShowCredentialPrompts = False

            rptsum.ServerReport.SetParameters(reportParameterCollection1)
            rptsum.ServerReport.Refresh()

        Finally
            'objcommon.Dispose()
        End Try
    End Sub
    Public Sub bindbranch()
        Dim dt As New DataTable


        con.Open()
        Using cmd = con.CreateCommand()
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "sp_getbranchname"
            'cmd.Parameters.AddWithValue("@MyInputParam", 123)
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using

        ddlbranch.DataSource = dt
        ddlbranch.DataTextField = "branchname"
        ddlbranch.DataValueField = "branchid"
        ddlbranch.DataBind()
        con.Close()
    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        reportdemo()
    End Sub
End Class
