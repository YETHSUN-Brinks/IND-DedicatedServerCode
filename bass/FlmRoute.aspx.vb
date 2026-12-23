
Partial Class FlmRoute
    Inherits System.Web.UI.Page
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim userid = Session("UserId")

        initParams.Attributes.Add("value", "Userid=" & Session("userid"))





    End Sub
End Class
