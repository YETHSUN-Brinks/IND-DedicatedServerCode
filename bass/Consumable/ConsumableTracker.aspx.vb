
Partial Class Consumable_ConsumableTracker
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim branchIds = Convert.ToString(Session("branchids"))
        Dim chngedIds = branchIds.Replace(",", "#")
        Dim agencyids = Session("agencyids")
        Dim groupid = Session("GroupId")
        Dim cagencyids = Nothing
        Dim pageid = 1
        Dim hostedpath = "http://10.195.20.20/BASS/"
        Try
            cagencyids = agencyids.Replace(",", "#")
        Catch ex As Exception
            cagencyids = agencyids
        End Try

        Dim initParams = String.Format("branchAccessIDs={0},userId={1},userName={2},agencyids={3},pageids={4},hostedpath={5},groupid={6}", chngedIds, Convert.ToInt32(Session("UserId")), Session("Username"), cagencyids, pageid, hostedpath, groupid)
        SlHost.InitParameters = initParams
    End Sub

End Class
