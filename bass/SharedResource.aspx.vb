
Partial Class SharedResoruce
    Inherits System.Web.UI.Page
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim Branchids As String = Session("branchids")
        Dim bids = Branchids.Replace(",", "#")


        initParams.Attributes.Add("value", "bid=" & bids)

    End Sub
End Class
