Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Imports BASS
Imports System.IO

Partial Class Burial_Burialbankstatementdetailsbydate
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Call BindBurialBankStatementdetailsbydate()
        End If
    End Sub

    Private Sub BindBurialBankStatementdetailsbydate()
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        If Request.QueryString("Depositedate") <> Nothing Then
            Dim strTransdatePick As String = Request.QueryString("Depositedate")
            Dim strTrans As String = Convert.ToDateTime(strTransdatePick).ToString("dd-MM-yyyy")
            Obj.TransactionDate = strTrans

            Dim ds As DataSet = Obj.BindBankStatementdetailsbydate()
            If ds.Tables(0).Rows.Count = 0 Then

                ds.Tables(0).Rows.Add(ds.Tables(0).NewRow())
                gvBurialbankstatementdetailsbydate.DataSource = ds
                gvBurialbankstatementdetailsbydate.DataBind()
                Dim columncount As Integer = gvBurialbankstatementdetailsbydate.Rows(0).Cells.Count
                gvBurialbankstatementdetailsbydate.Rows(0).Cells.Clear()
                gvBurialbankstatementdetailsbydate.Rows(0).Cells.Add(New TableCell())
                gvBurialbankstatementdetailsbydate.Rows(0).Cells(0).ColumnSpan = columncount
                gvBurialbankstatementdetailsbydate.Rows(0).Cells(0).Text = "No Records Found"
            Else
                Me.gvBurialbankstatementdetailsbydate.DataSource = ds
                Me.gvBurialbankstatementdetailsbydate.DataBind()
            End If
        End If
    End Sub
End Class

