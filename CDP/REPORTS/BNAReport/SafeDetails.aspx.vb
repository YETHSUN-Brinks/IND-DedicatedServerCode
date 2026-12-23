Imports Microsoft.Reporting.WebForms
Imports System.Data.SqlClient
Partial Class REPORTS_BNAReport_SafeDetails
    Inherits System.Web.UI.Page
    Dim con1 As New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("connectionStringcdm").ConnectionString)

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                lblsafeno.Text = Convert.ToString(Request.QueryString("safeno"))
                'lblbillcustomer.Text = Convert.ToString(Request.QueryString("Billtocustomer"))
                'lblservicecustomer.Text = Convert.ToString(Request.QueryString("customername"))
                lblDepartment.Text = Convert.ToString(Request.QueryString("userid"))
                lbldepositedate.Text = Convert.ToString(Request.QueryString("DepositDate"))
                lbltransid.Text = Convert.ToString(Request.QueryString("TransId"))
                findimpounddetails(lblsafeno.Text, lbltransid.Text)
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub findimpounddetails(p1 As String, p2 As String)
        Dim dt As New DataTable
        con1.Open()
        Using cmd = con1.CreateCommand()
            cmd.CommandType = CommandType.StoredProcedure
            cmd.CommandText = "sp_getimpoundnotedetails"
            cmd.Parameters.AddWithValue("@safe", p1)
            cmd.Parameters.AddWithValue("@transid", p2)
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Transactiondetailgrid.DataSource = dt
        Transactiondetailgrid.DataBind()
        con1.Close()
    End Sub

   
  
End Class
