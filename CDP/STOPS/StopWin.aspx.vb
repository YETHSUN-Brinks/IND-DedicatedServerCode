
Partial Class STOPS_StopWin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim lblcdpid As String
            lblcdpid = Request.QueryString("id")
            bastopid.CpdId = lblcdpid
            If Request.QueryString("flg") = 2 Then
                Me.bastopid.Visible = True
                bastopid.IsEdit = "2"
            ElseIf Request.QueryString("flg") = 3 Then
                Me.bastopid.Visible = True
                bastopid.Branchid = Request.QueryString("branchid")
                bastopid.CustomerID = Request.QueryString("customerid")
                bastopid.PickupDate = Request.QueryString("date")
                bastopid.StopId = Request.QueryString("stopid")
                bastopid.BillCustid = Request.QueryString("billtocustid")
                bastopid.IsEdit = "3"
            ElseIf Request.QueryString("flg") = 4 Then
                bastopid.IsEdit = "4"
            Else
                bastopid.IsEdit = "1"
            End If
        End If
    End Sub
End Class
