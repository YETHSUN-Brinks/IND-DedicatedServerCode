Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class BurialAccountMaster
        Inherits System.Web.UI.Page
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                Call BindBurialDetails()
            End If
        End Sub

        Private Sub BindBurialDetails()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Dim dsBurialDetails As DataSet = Obj.BindBurialDetails()
            If dsBurialDetails.Tables(0).Rows.Count = 0 Then
                dsBurialDetails.Tables(0).Rows.Add(dsBurialDetails.Tables(0).NewRow())
                gvBurial.DataSource = dsBurialDetails
                gvBurial.DataBind()
                Dim columncount As Integer = gvBurial.Rows(0).Cells.Count
                gvBurial.Rows(0).Cells.Clear()
                gvBurial.Rows(0).Cells.Add(New TableCell())
                gvBurial.Rows(0).Cells(0).ColumnSpan = columncount
                gvBurial.Rows(0).Cells(0).Text = "No Records Found"
            Else
                Me.gvBurial.DataSource = dsBurialDetails
                Me.gvBurial.DataBind()
            End If
        End Sub
        Protected Sub gvBurial_OnSorting(sender As Object, e As GridViewSortEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Dim sortingDirection As String = String.Empty
            If direction = SortDirection.Ascending Then
                direction = SortDirection.Descending

                sortingDirection = "Desc"
            Else
                direction = SortDirection.Ascending

                sortingDirection = "Asc"
            End If
            Dim sortedView As New DataView(Obj.BindBurialDetails().Tables(0))
            sortedView.Sort = Convert.ToString(e.SortExpression) & " " & sortingDirection
            Session("SortedView") = sortedView
            gvBurial.DataSource = sortedView
            gvBurial.DataBind()
        End Sub
        Public Property direction() As SortDirection
            Get
                If ViewState("directionState") Is Nothing Then
                    ViewState("directionState") = SortDirection.Ascending
                End If
                Return DirectCast(ViewState("directionState"), SortDirection)
            End Get
            Set(value As SortDirection)
                ViewState("directionState") = value
            End Set
        End Property

        Private Sub BindBurialSearch()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.BankName = txtBank.Text
            Obj.AccountNumber = txtAccount.Text
            Dim ds As DataSet = Obj.SearchBurial()
            If ds.Tables(0).Rows.Count = 0 Then
                ds.Tables(0).Rows.Add(ds.Tables(0).NewRow())
                gvBurial.DataSource = ds
                gvBurial.DataBind()
                Dim columncount As Integer = gvBurial.Rows(0).Cells.Count
                gvBurial.Rows(0).Cells.Clear()
                gvBurial.Rows(0).Cells.Add(New TableCell())
                gvBurial.Rows(0).Cells(0).ColumnSpan = columncount
                gvBurial.Rows(0).Cells(0).Text = "No Records Found"
            Else
                Me.gvBurial.DataSource = ds
                Me.gvBurial.DataBind()
            End If
        End Sub
        Protected Sub gvBurial_OnPageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
            gvBurial.PageIndex = e.NewPageIndex
            Call BindBurialDetails()
        End Sub

        Protected Sub btnSubmit_Click(sender As Object, e As System.EventArgs) Handles btnSubmit.Click
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.BuraialID = hdnBurialid.Value
            Obj.Userid = Session("UserId")
            Obj.BankName = txtBankName.Text
            Obj.AccountNumber = txtAccountNumber.Text
            Obj.Remarks = txtRemarks.Text
            Dim i As Integer = Obj.SaveBurial()

            If i > 0 Then
                lblMsg.Text = "Data submitted successfully"
                Call BindBurialDetails()
            Else
                lblMsg.Text = "Record already exist"
            End If
        End Sub

        Protected Sub gvBurial_OnRowCommand(sender As Object, e As GridViewCommandEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If e.CommandName = "VW" Then
                lblMsg.Text = String.Empty
                hdnBurialid.Value = e.CommandArgument.ToString()
                Obj.BuraialID = Convert.ToInt32(hdnBurialid.Value)
                Dim dsBurial As DataSet = Obj.GetBurial()
                txtBankName.Text = dsBurial.Tables(0).Rows(0)("bankname").ToString()
                txtAccountNumber.Text = dsBurial.Tables(0).Rows(0)("accountnumber").ToString()
                txtRemarks.Text = dsBurial.Tables(0).Rows(0)("remarks").ToString()
            End If
            If e.CommandName = "DEL" Then
                lblMsg.Text = String.Empty
                hdnBurialid.Value = e.CommandArgument.ToString()
                Obj.BuraialID = Convert.ToInt32(hdnBurialid.Value)
                Obj.Userid = Session("UserId")
                Dim j As Integer = Obj.DeleteBurial()
                If j > 0 Then
                    Call BindBurialDetails()
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Data deleted successfully');", True)
                End If
            End If
        End Sub

        Protected Sub btnCancel_Click(sender As Object, e As System.EventArgs) Handles btnCancel.Click
            Response.Redirect("~/default.aspx")
        End Sub

        Protected Sub btnNew_Click(sender As Object, e As System.EventArgs) Handles btnNew.Click
            Response.Redirect("~/BurialAccount/BurialAccountMaster.aspx")
        End Sub

        Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
            Call BindBurialSearch()
        End Sub
    End Class
End Namespace
