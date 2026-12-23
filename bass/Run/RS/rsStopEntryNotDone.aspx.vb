
Partial Class Run_RS_rsStopEntryNotDone
    Inherits System.Web.UI.Page

    Public dsStops_HavingNoPickup As DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        BindGrid()
    End Sub

    Protected Sub btnRefresh_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        BindGrid()
    End Sub



    Private Sub BindGrid()
        If Session("Dataset_StopsHavingNoPickup") IsNot Nothing Then
            dsStops_HavingNoPickup = Session("Dataset_StopsHavingNoPickup")
            gvStopsNotUpdated.DataSource = dsStops_HavingNoPickup
            gvStopsNotUpdated.DataBind()
        End If
    End Sub
End Class
