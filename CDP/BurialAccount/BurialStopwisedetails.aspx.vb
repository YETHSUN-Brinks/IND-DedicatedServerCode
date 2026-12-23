Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Imports BASS
Imports System.IO

Partial Class Burial_BurialStopwisedetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Call BindBurialStopwise()
            Call bindBillTocustomer()
            Call BindBranch()
            Call bindCustomer()
            Call bindStop()
            'If Request.QueryString("TransdatePickup") <> Nothing OrElse Request.QueryString("TransdateDeposit") <> Nothing OrElse Request.QueryString("BranchnamePick") <> Nothing OrElse Request.QueryString("TransdateBranchpick") <> Nothing OrElse Request.QueryString("BranchnameDeposit") <> Nothing OrElse Request.QueryString("TransdateBranchdeposit") <> Nothing Then
            '    lblHeadingbranchdetails.Text = "Stop wise pickup,deposit & discrepancy amount details on"
            'End If
        End If
    End Sub

    Protected Sub gvStopwiseDetails_OnSorting(sender As Object, e As GridViewSortEventArgs)
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial

        Dim sortingDirection As String = String.Empty
        If direction = SortDirection.Ascending Then
            direction = SortDirection.Descending

            sortingDirection = "Desc"
        Else
            direction = SortDirection.Ascending

            sortingDirection = "Asc"
        End If
        If ViewState("dsBurialStop").ToString() <> Nothing Then


            Dim dsStop As DataSet = ViewState("dsBurialStop")
            Dim sortedView As New DataView(dsStop.Tables(0))
            sortedView.Sort = Convert.ToString(e.SortExpression) & " " & sortingDirection
            Session("SortedView") = sortedView
            gvStopwiseDetails.DataSource = sortedView
            gvStopwiseDetails.DataBind()
        Else
            Call BindBurialStopwise()
        End If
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


    Sub bindBillTocustomer()
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        Me.ddlBilltocustomer.DataSource = Obj.BindBilltocustomer()
        ddlBilltocustomer.DataTextField = "billtocustomer"
        ddlBilltocustomer.DataValueField = "billtocustomerid"
        Me.ddlBilltocustomer.DataBind()
        ddlBilltocustomer.Items.Insert(0, New ListItem("--Select--", 0))
    End Sub

    'Sub bindCustomer()
    '    Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
    '    Me.ddlCustomerName.DataSource = Obj.BindCustomer()
    '    ddlCustomerName.DataTextField = "customername"
    '    ddlCustomerName.DataValueField = "customerid"
    '    Me.ddlCustomerName.DataBind()
    '    ddlCustomerName.Items.Insert(0, New ListItem("--Select--", 0))
    'End Sub

    Sub bindCustomer()
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        Obj.WhereClause = " " & Session("BRANCH_IDS")
        Me.ddlCustomerName.DataSource = Obj.BindCustomer()
        ddlCustomerName.DataTextField = "customername"
        ddlCustomerName.DataValueField = "customerid"
        Me.ddlCustomerName.DataBind()
        ddlCustomerName.Items.Insert(0, New ListItem("--Select--", 0))
    End Sub

    Sub bindStop()
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        Me.ddlStopName.DataSource = Obj.BindStop()
        ddlStopName.DataTextField = "stopname"
        ddlStopName.DataValueField = "stopid"
        Me.ddlStopName.DataBind()
        ddlStopName.Items.Insert(0, New ListItem("--Select--", 0))

    End Sub

    Sub bindBranch()
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        Obj.WhereClause = Session("BRANCH_IDS")
        Me.ddlBranchName.DataSource = Obj.BindBranch()
        ddlBranchName.DataTextField = "branchname"
        ddlBranchName.DataValueField = "branchid"
        Me.ddlBranchName.DataBind()
        ddlBranchName.Items.Insert(0, New ListItem("--Select--", 0))

    End Sub
    Private Sub BindBurialStopwise()
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        If ddlStopName.SelectedIndex > 0 Then
            Obj.StopID = ddlStopName.SelectedValue
        Else
            Obj.StopID = ""
        End If
        If ddlCustomerName.SelectedIndex > 0 Then
            Obj.CustomerId = ddlCustomerName.SelectedValue
        Else
            Obj.CustomerId = ""
        End If
        If ddlBranchName.SelectedIndex > 0 Then
            Obj.BranchId = ddlBranchName.SelectedValue
        Else
            Obj.BranchId = ""
        End If
        If ddlBilltocustomer.SelectedIndex > 0 Then
            Obj.Billtocustomer = ddlBilltocustomer.SelectedValue
        Else
            Obj.Billtocustomer = ""
        End If

        If Request.QueryString("TransdatePickup") <> Nothing Then
            Dim strTransdatePick As String = Request.QueryString("TransdatePickup").ToString()
            Dim strTrans As String = Convert.ToDateTime(strTransdatePick).ToString("dd/MM/yyyy")
            Obj.TransactionDate = strTrans
            lblHeadingbranchdetails.Text = "Stop wise pickup,deposit & discrepancy amount details on " + strTrans + " "
        Else
        End If

        If Request.QueryString("TransdateDeposit") <> Nothing Then
            Dim strTransdateDepo As String = Request.QueryString("TransdateDeposit").ToString()
            Dim strTrans As String = Convert.ToDateTime(strTransdateDepo).ToString("dd/MM/yyyy")
            Obj.TransactionDate = strTrans
            lblHeadingbranchdetails.Text = "Stop wise pickup,deposit & discrepancy amount details on " + strTrans + " "
        Else
        End If

        If Request.QueryString("BranchnamePick") <> Nothing Then
            Dim strBranchname As String = Request.QueryString("BranchnamePick").ToString()
            Obj.BranchId = strBranchname

        End If

        If Request.QueryString("TransdateBranchpick") <> Nothing Then
            Dim strTransdate As String = Request.QueryString("TransdateBranchpick").ToString()
            Dim strTrans As String = Convert.ToDateTime(strTransdate).ToString("dd/MM/yyyy")
            Obj.TransactionDate = strTrans

        End If

        If Request.QueryString("BranchnameDeposit") <> Nothing Then
            Dim strBranchname As String = Request.QueryString("BranchnameDeposit").ToString()
            Obj.BranchId = strBranchname

        End If

        If Request.QueryString("TransdateBranchdeposit") <> Nothing Then
            Dim strTransdate As String = Request.QueryString("TransdateBranchdeposit").ToString()
            Dim strTrans As String = Convert.ToDateTime(strTransdate).ToString("dd/MM/yyyy")
            Obj.TransactionDate = strTrans

        End If

        Dim dsBurialStop As DataSet = Obj.GetStopwiseBurial()

        If dsBurialStop.Tables(0).Rows.Count = 0 Then
            dsBurialStop.Tables(0).Rows.Add(dsBurialStop.Tables(0).NewRow())
            gvStopwiseDetails.DataSource = dsBurialStop
            gvStopwiseDetails.DataBind()
            Dim columncount As Integer = gvStopwiseDetails.Rows(0).Cells.Count
            gvStopwiseDetails.Rows(0).Cells.Clear()
            gvStopwiseDetails.Rows(0).Cells.Add(New TableCell())
            gvStopwiseDetails.Rows(0).Cells(0).ColumnSpan = columncount
            gvStopwiseDetails.Rows(0).Cells(0).Text = "No Records Found"
            ViewState("dsBurialStop") = ""
        Else
            ViewState("dsBurialStop") = dsBurialStop
            Me.gvStopwiseDetails.DataSource = dsBurialStop
            Me.gvStopwiseDetails.DataBind()
        End If


    End Sub

    Protected Sub gvStopwiseDetails_OnRowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim lblPickupdate As Label = DirectCast(e.Row.FindControl("lblPickupdate"), Label)
            Dim strTrans As String = ""
            If lblPickupdate.Text <> Nothing Then
                strTrans = Convert.ToDateTime(lblPickupdate.Text).ToString("dd/MM/yyyy")
            End If

            If Request.QueryString("BranchnamePick") <> Nothing OrElse Request.QueryString("BranchnameDeposit") <> Nothing Then
                Dim lblBranchName As Label = DirectCast(e.Row.FindControl("lblBranchName"), Label)

                lblHeadingbranchdetails.Text = "Stop wise pickup,deposit & discrepancy amount details on " + strTrans + " and branch name " + lblBranchName.Text + " "
                lblBranchName.Visible = False

            End If

            If lblPickupdate.Text <> Nothing Then
                Dim Transdate As String = Convert.ToDateTime(lblPickupdate.Text).ToString("dd/MM/yyyy")
                lblPickupdate.Text = Transdate
            End If

            If Request.QueryString("TransdateDeposit") <> Nothing Then
                Dim lblPickup As Label = DirectCast(e.Row.FindControl("lblPickup"), Label)
                Dim lblPhyPickup As Label = DirectCast(e.Row.FindControl("lblPhyPickup"), Label)
                'Dim lblDiscamt As Label = DirectCast(e.Row.FindControl("lblDiscramt"), Label)
                lblPhyPickup.Visible = False
                lblPickup.Visible = False

            Else
            End If
            If Request.QueryString("BranchnameDeposit") <> Nothing & Request.QueryString("TransdateBranchdeposit") <> Nothing Then
                Dim lblPickup As Label = DirectCast(e.Row.FindControl("lblPickup"), Label)
                Dim lblPhyPickup As Label = DirectCast(e.Row.FindControl("lblPhyPickup"), Label)
                'Dim lblDiscamt As Label = DirectCast(e.Row.FindControl("lblDiscramt"), Label)
                lblPhyPickup.Visible = False
                lblPickup.Visible = False

            Else
            End If
        End If
        If Request.QueryString("TransdateDeposit") <> Nothing Then
            If gvStopwiseDetails.HeaderRow IsNot Nothing Then
                Dim lblPickHeader As Label = DirectCast(gvStopwiseDetails.HeaderRow.FindControl("lblpick"), Label)
                Dim lblPhyHeader As Label = DirectCast(gvStopwiseDetails.HeaderRow.FindControl("lblphy"), Label)
                lblPhyHeader.Visible = False
                lblPickHeader.Visible = False


            End If
        End If

        If Request.QueryString("BranchnameDeposit") <> Nothing & Request.QueryString("TransdateBranchdeposit") <> Nothing Then
            If gvStopwiseDetails.HeaderRow IsNot Nothing Then
                Dim lblPickHeader As Label = DirectCast(gvStopwiseDetails.HeaderRow.FindControl("lblpick"), Label)
                Dim lblPhyHeader As Label = DirectCast(gvStopwiseDetails.HeaderRow.FindControl("lblphy"), Label)
                Dim lblbranchHeader As Label = DirectCast(gvStopwiseDetails.HeaderRow.FindControl("lblbranch"), Label)
                lblPhyHeader.Visible = False
                lblPickHeader.Visible = False
                lblbranchHeader.Visible = False

            End If
        End If

        If Request.QueryString("BranchnamePick") <> Nothing & Request.QueryString("TransdateBranchpick") <> Nothing Then
            If gvStopwiseDetails.HeaderRow IsNot Nothing Then
              
                Dim lblbranchHeader As Label = DirectCast(gvStopwiseDetails.HeaderRow.FindControl("lblbranch"), Label)
                
                lblbranchHeader.Visible = False

            End If
        End If

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        Call BindBurialStopwise()
    End Sub
End Class
