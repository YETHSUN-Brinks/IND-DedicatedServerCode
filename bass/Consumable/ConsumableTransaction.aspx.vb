
Partial Class Consumable_ConsumableTransaction
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim branchIds = Convert.ToString(Session("branchids"))
        Dim chngedIds = branchIds.Replace(",", "#")
        Dim agencyids = Session("agencyids")
        Dim cagencyids = Nothing
        Dim pageid = 1
        Try
            cagencyids = agencyids.Replace(",", "#")
        Catch ex As Exception
            cagencyids = agencyids
        End Try

        Dim initParams = String.Format("branchAccessIDs={0},userId={1},userName={2},agencyids={3},pageids={4}", chngedIds, Convert.ToInt32(Session("UserId")), Session("Username"), cagencyids, pageid)
        SlHost.InitParameters = initParams
    End Sub

End Class
