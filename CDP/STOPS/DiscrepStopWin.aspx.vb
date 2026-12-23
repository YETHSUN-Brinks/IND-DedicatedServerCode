

Partial Class STOPS_DiscrepStopWin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then

        End If
        Dim lblcdpid As String
        lblcdpid = Request.QueryString("id")
        discrepstopid.CpdId = lblcdpid
        'discrepstopid.IsEdit()

    End Sub

End Class
