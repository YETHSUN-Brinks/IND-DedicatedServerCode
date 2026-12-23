
Partial Class rsFourWheelerCVLLimitCheck
    Inherits System.Web.UI.Page

    Public dsCVLLimit As DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        lbltitle.Text = Session("Messaage")
        BindGrid()
    End Sub

    Protected Sub btnRefresh_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRefresh.Click
        BindGrid()
    End Sub



    Private Sub BindGrid()

        dsCVLLimit = Session("dsCVL")
        gvCVLLimitStop.DataSource = dsCVLLimit
        gvCVLLimitStop.DataBind()

    End Sub

    Private Sub gvCVLLimitStop_ItemDataBound(sender As Object, e As DataGridItemEventArgs) Handles gvCVLLimitStop.ItemDataBound
        Dim hdnisCVLLimitExceed As HiddenField

        Select Case e.Item.ItemType
            Case ListItemType.Header
            Case ListItemType.Item

                hdnisCVLLimitExceed = CType(e.Item.FindControl("hdnisCVLLimitExceed"), HiddenField)
                If hdnisCVLLimitExceed.Value = "YES" Then
                    e.Item.ForeColor = System.Drawing.Color.Red
                Else
                    e.Item.ForeColor = System.Drawing.Color.Black
                End If
            Case (ListItemType.AlternatingItem)
                hdnisCVLLimitExceed = CType(e.Item.FindControl("hdnisCVLLimitExceed"), HiddenField)
                If hdnisCVLLimitExceed.Value = "YES" Then
                    e.Item.ForeColor = System.Drawing.Color.Red
                Else
                    e.Item.ForeColor = System.Drawing.Color.Black
                End If
        End Select


    End Sub
End Class
