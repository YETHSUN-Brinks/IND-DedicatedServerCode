Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Partial Class BurialDayEndProcess
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then

             
                Call BindBurialDayendprocess()
                'Call bindBillTocustomer()
                Call BindBurialBranchwise()
                Call BindBurialcashdeposit()

            End If
        End Sub

        Protected Sub gvBurialdayendprocess_OnSorting(sender As Object, e As GridViewSortEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            hdnIsvisiblebtnadd.Value = 0
            'Obj.TransactionDate = txtTransactionDate.Text
            'If ddlFlag.SelectedItem.Text = "Day End Process Pending" Then
            '    Obj.Flag = ddlFlag.SelectedValue
            '    Obj.Isapproved = 1
            'ElseIf ddlFlag.SelectedItem.Text = "Day End Process Complete without Approved" Then
            '    Obj.Flag = ddlFlag.SelectedValue
            '    Obj.Isapproved = 0
            'ElseIf ddlFlag.SelectedItem.Text = "Day End Process Complete with Approved" Then
            '    Obj.Flag = ddlFlag.SelectedValue
            '    Obj.Isapproved = 1
            'End If

            'If ddlBilltocustomer.SelectedIndex > 0 Then
            '    Obj.Billtocustomer = ddlBilltocustomer.SelectedValue
            'Else
            '    Obj.Billtocustomer = ""
            'End If


            Dim sortingDirection As String = String.Empty
            If direction = SortDirection.Ascending Then
                direction = SortDirection.Descending

                sortingDirection = "Desc"
            Else
                direction = SortDirection.Ascending

                sortingDirection = "Asc"
            End If
            Dim ds As DataSet
            If ViewState("dsBurialdayend").ToString() <> "" And ViewState("dsBurialdayend").ToString() <> "" Then
                ds = ViewState("dsBurialdayend")
                Dim sortedView As New DataView(ds.Tables(0))
                sortedView.Sort = Convert.ToString(e.SortExpression) & " " & sortingDirection
                Session("SortedView") = sortedView
                gvBurialdayendprocess.DataSource = sortedView
                gvBurialdayendprocess.DataBind()
                ViewState("dsBurialdayend1") = sortedView.ToTable
            Else

                Obj.TransactionDate = txtTransactionDate.Text
                If ddlFlag.SelectedItem.Text = "Day End Process Pending" Then
                    Obj.Flag = ddlFlag.SelectedValue
                    Obj.Isapproved = 1
                ElseIf ddlFlag.SelectedItem.Text = "Day End Process Complete without Approved" Then
                    Obj.Flag = ddlFlag.SelectedValue
                    Obj.Isapproved = 0
                ElseIf ddlFlag.SelectedItem.Text = "Day End Process Complete with Approved" Then
                    Obj.Flag = ddlFlag.SelectedValue
                    Obj.Isapproved = 1
                End If
                ds = Obj.GetBurialDayendprocess()
                If ds.Tables(0).Rows.Count = 0 Then
                    ds.Tables(0).Rows.Add(ds.Tables(0).NewRow())
                    gvBurialdayendprocess.DataSource = ds
                    gvBurialdayendprocess.DataBind()
                    Dim columncount As Integer = gvBurialdayendprocess.Rows(0).Cells.Count
                    gvBurialdayendprocess.Rows(0).Cells.Clear()
                    gvBurialdayendprocess.Rows(0).Cells.Add(New TableCell())
                    gvBurialdayendprocess.Rows(0).Cells(0).ColumnSpan = columncount
                    gvBurialdayendprocess.Rows(0).Cells(0).Text = "No Records Found"
                End If

            End If


           

            'If ds.Tables(0).Rows.Count = 0 Then

            'Else
            '    gvBurialdayendprocess.DataSource = sortedView
            '    gvBurialdayendprocess.DataBind()
            '    ViewState("dsBurialdayend1") = sortedView.ToTable
            'End If

            Call BindBurialBranchwise()





            'Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            'Dim strSort As String = e.SortExpression
            'ViewState("SortBy") = strSort
            'If ViewState("SortOn").ToString() = "Asc" Then
            '    ViewState("SortOn") = "Desc"
            'Else
            '    ViewState("SortOn") = "Asc"
            'End If
            'Obj.SortOn = ViewState("SortOn") + ""
            ''Obj.branchid = ddlbranch.SelectedItem.Value
            'Obj.TransactionDate = ""
            'Obj.Billtocustomer = ""
            ''Convert.ToDateTime(txttransactiondate.Text);
            'Obj.Flag = ""
            '' objBurial.IsApproved = 0;
            ''  objBurial.BillToCustomer = 14;

            'Obj.OrderBy = strSort
            'gvBurialdayendprocess.DataSource = Obj.GetBurialDayendprocess()
            'gvBurialdayendprocess.DataBind()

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

        Protected Sub gvBranchDetails_OnSorting(sender As Object, e As GridViewSortEventArgs)

            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If hdnTransdate.Value > "0" Then
                Obj.TransactionDate = hdnTransdate.Value
            End If

            Dim sortingDirection As String = String.Empty
            If direction = SortDirection.Ascending Then
                direction = SortDirection.Descending

                sortingDirection = "Desc"
            Else
                direction = SortDirection.Ascending

                sortingDirection = "Asc"
            End If
            Dim sortedView As New DataView(Obj.GetBurialBranchwisedetails.Tables(0))
            sortedView.Sort = Convert.ToString(e.SortExpression) & " " & sortingDirection
            Session("SortedView") = sortedView
            If sortedView.Count > 0 Then
                gvBranchDetails.DataSource = sortedView
                gvBranchDetails.DataBind()
            Else
                Call BindBurialBranchwise()
                Call BindBurialDayendprocess()
            End If


            'Dim strSort As String = e.SortExpression
            'ViewState("SortByBranch") = strSort
            'If ViewState("SortOn").ToString() = "Asc" Then
            '    ViewState("SortOn") = "Desc"
            'Else
            '    ViewState("SortOn") = "Asc"
            'End If
            'Obj.SortOn = ViewState("SortOn") + ""
            ''Obj.branchid = ddlbranch.SelectedItem.Value
            'Obj.TransactionDate = hdnTransdate.Value
            'Obj.Billtocustomer = ""
            ''Convert.ToDateTime(txttransactiondate.Text);
            'Obj.Flag = ""
            '' objBurial.IsApproved = 0;
            ''  objBurial.BillToCustomer = 14;

            'Obj.OrderByBranch = strSort
            'Obj.SortOn = ""
            'gvBranchDetails.DataSource = Obj.GetBurialBranchwisedetails()
            'gvBranchDetails.DataBind()

        End Sub

        Protected Overrides Sub OnPreRender(e As System.EventArgs)
            MyBase.OnPreRender(e)
            If hdnVisibleDiv.Value = "1" Then
                ScriptManager.RegisterStartupScript(Me, [GetType](), "show", "divexpandcollapse('" + hdnDivcallid.Value + "');", True)
            End If
        End Sub
        'Sub bindBillTocustomer()
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        '    Me.ddlBilltocustomer.DataSource = Obj.BindBilltocustomer()
        '    ddlBilltocustomer.DataTextField = "billtocustomer"
        '    ddlBilltocustomer.DataValueField = "billtocustomerid"
        '    Me.ddlBilltocustomer.DataBind()
        '    ddlBilltocustomer.Items.Insert(0, New ListItem("--Select--", 0))
        'End Sub
        Private Sub BindBurialDayendprocess()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.TransactionDate = txtTransactionDate.Text
            If ddlFlag.SelectedItem.Text = "Day End Process Pending" Then
                Obj.Flag = ddlFlag.SelectedValue
                Obj.Isapproved = 1
            ElseIf ddlFlag.SelectedItem.Text = "Day End Process Complete without Approved" Then
                Obj.Flag = ddlFlag.SelectedValue
                Obj.Isapproved = 0
            ElseIf ddlFlag.SelectedItem.Text = "Day End Process Complete with Approved" Then
                Obj.Flag = ddlFlag.SelectedValue
                Obj.Isapproved = 1
            End If
            'Obj.OrderBy = ViewState("Sort")
            'If ddlBilltocustomer.SelectedIndex > 0 Then
            '    Obj.Billtocustomer = ddlBilltocustomer.SelectedValue
            'Else
            '    Obj.Billtocustomer = ""
            'End If
            Dim dsBurialdayend As DataSet = Obj.GetBurialDayendprocess()
            If dsBurialdayend.Tables(0).Rows.Count = 0 Then
                dsBurialdayend.Tables(0).Rows.Add(dsBurialdayend.Tables(0).NewRow())
                gvBurialdayendprocess.DataSource = dsBurialdayend
                gvBurialdayendprocess.DataBind()
                Dim columncount As Integer = gvBurialdayendprocess.Rows(0).Cells.Count
                gvBurialdayendprocess.Rows(0).Cells.Clear()
                gvBurialdayendprocess.Rows(0).Cells.Add(New TableCell())
                gvBurialdayendprocess.Rows(0).Cells(0).ColumnSpan = columncount
                gvBurialdayendprocess.Rows(0).Cells(0).Text = "No Records Found"
                ViewState("dsBurialdayend") = ""
            Else
                ViewState("dsBurialdayend") = dsBurialdayend
                'Dim foundRows As DataRow() = dsBurialdayend.Tables(0).[Select]("isAllowToDayEnd = 1", " transdate asc", DataViewRowState.CurrentRows)
                If txtTransactionDate.Text = "" Then
                    Dim foundRows As DataRow() = dsBurialdayend.Tables(0).[Select]("", " transdate asc", DataViewRowState.CurrentRows)
                    If foundRows.Length > 0 Then
                        Dim Transdate As String = Convert.ToDateTime(foundRows(0)("transdate")).ToString("dd/MM/yyyy")
                        hdnTransdatebtnadd.Value = Transdate
                    End If
                End If
                If ddlFlag.SelectedItem.Text = "Day End Process Complete with Approved" Then
                    Dim foundRowsRollback As DataRow() = dsBurialdayend.Tables(0).[Select]("isApproved = 1", " transdate desc", DataViewRowState.CurrentRows)
                    If foundRowsRollback.Length > 0 Then
                        Dim Transdate As String = Convert.ToDateTime(foundRowsRollback(0)("transdate")).ToString("dd/MM/yyyy")
                        hdnTransdaterollback.Value = Transdate
                    End If
                    hdnIsvisiblerollback.Value = 1
                End If
                Me.gvBurialdayendprocess.DataSource = dsBurialdayend
                Me.gvBurialdayendprocess.DataBind()
              
            End If
        End Sub
        Private Sub BindBurialBranchwise()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If hdnTransdate.Value > "0" Then
                Obj.TransactionDate = hdnTransdate.Value
            End If

            'Obj.OrderByBranch = ViewState("SortByBranch")
            Dim dsBurialBranchBillcustomer As DataSet = Obj.GetBurialBranchwisedetails()
            If dsBurialBranchBillcustomer.Tables(0).Rows.Count = 0 Then
                dsBurialBranchBillcustomer.Tables(0).Rows.Add(dsBurialBranchBillcustomer.Tables(0).NewRow())
                gvBranchDetails.DataSource = dsBurialBranchBillcustomer
                gvBranchDetails.DataBind()
                Dim columncount As Integer = gvBranchDetails.Rows(0).Cells.Count
                gvBranchDetails.Rows(0).Cells.Clear()
                gvBranchDetails.Rows(0).Cells.Add(New TableCell())
                gvBranchDetails.Rows(0).Cells(0).ColumnSpan = columncount
                gvBranchDetails.Rows(0).Cells(0).Text = "No Records Found"
            Else
                Me.gvBranchDetails.DataSource = dsBurialBranchBillcustomer
                Me.gvBranchDetails.DataBind()
            End If
        End Sub

        Private Sub BindBurialBranchbillcustomerwise()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If hdnTransdate.Value > "0" Or hdnBilltocustomerid.Value > "0" Then
                Obj.TransactionDate = hdnTransdate.Value
                If hdnBilltocustomerid.Value = "0" Then
                    Obj.Billtocustomer = ""
                Else
                    Obj.Billtocustomer = hdnBilltocustomerid.Value
                End If
                'Obj.OrderByBranch = ViewState("SortByBranch")
                'Obj.SortOn = ""
            Else
                'Obj.OrderByBranch = ""
                'Obj.SortOn = ""
            End If
            Dim dsBurialBranch As DataSet = Obj.GetBurialBranchwiseBilltocustomerdetails()
            If dsBurialBranch.Tables(0).Rows.Count = 0 Then
                dsBurialBranch.Tables(0).Rows.Add(dsBurialBranch.Tables(0).NewRow())
                gvBranchDetails.DataSource = dsBurialBranch
                gvBranchDetails.DataBind()
                Dim columncount As Integer = gvBranchDetails.Rows(0).Cells.Count
                gvBranchDetails.Rows(0).Cells.Clear()
                gvBranchDetails.Rows(0).Cells.Add(New TableCell())
                gvBranchDetails.Rows(0).Cells(0).ColumnSpan = columncount
                gvBranchDetails.Rows(0).Cells(0).Text = "No Records Found"
            Else
                Me.gvBranchDetails.DataSource = dsBurialBranch
                Me.gvBranchDetails.DataBind()
            End If
        End Sub

        Private Sub BindBurialcashdeposit()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If hdnBilltocustomerid.Value > "0" Or hdnTransdate.Value > "0" Then
                If hdnBilltocustomerid.Value = "0" Then
                    Obj.Billtocustomer = ""
                Else
                    Obj.Billtocustomer = hdnBilltocustomerid.Value
                End If
                If hdnTransdate.Value = "0" Then
                    Obj.Depositedate = ""
                Else
                    Obj.Depositedate = hdnTransdate.Value
                End If
            End If
            Dim dsBurialcashdeposit As DataSet = Obj.GetBurialcashbankdeposit()
            If dsBurialcashdeposit.Tables(0).Rows.Count = 0 Then
                dsBurialcashdeposit.Tables(0).Rows.Add(dsBurialcashdeposit.Tables(0).NewRow())
                gvBurialcashdeposit.DataSource = dsBurialcashdeposit
                gvBurialcashdeposit.DataBind()
                Dim columncount As Integer = gvBurialcashdeposit.Rows(0).Cells.Count
                gvBurialcashdeposit.Rows(0).Cells.Clear()
                gvBurialcashdeposit.Rows(0).Cells.Add(New TableCell())
                gvBurialcashdeposit.Rows(0).Cells(0).ColumnSpan = columncount
                gvBurialcashdeposit.Rows(0).Cells(0).Text = "No Deposit"
            Else
                Me.gvBurialcashdeposit.DataSource = dsBurialcashdeposit
                Me.gvBurialcashdeposit.DataBind()
            End If
        End Sub

        Protected Sub gvBurialdayendprocess_OnRowCreated(sender As Object, e As GridViewRowEventArgs)
            Dim gvRow_1 As GridViewRow = e.Row
            If gvRow_1.RowType = DataControlRowType.Header Then
                Dim gvrow_2 As New GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert)
                Dim cell0 As New TableCell()
                cell0.Text = ""
                cell0.HorizontalAlign = HorizontalAlign.Center
                cell0.ColumnSpan = 1
                cell0.BorderColor = Color.Black

                Dim cell1 As New TableCell()
                cell1.Text = ""
                cell1.HorizontalAlign = HorizontalAlign.Center
                cell1.ColumnSpan = 1
                cell1.BorderColor = Color.Black

                Dim cell2 As New TableCell()
                cell2.Text = ""
                cell2.HorizontalAlign = HorizontalAlign.Center
                cell2.ColumnSpan = 1
                cell2.BorderColor = Color.Black

                Dim cell3 As New TableCell()
                cell3.Text = ""
                cell3.HorizontalAlign = HorizontalAlign.Center
                cell3.ColumnSpan = 1
                cell3.BorderColor = Color.Black

                Dim cell4 As New TableCell()
                cell4.Text = ""
                cell4.HorizontalAlign = HorizontalAlign.Center
                cell4.ColumnSpan = 1
                cell4.BorderColor = Color.Black

                Dim cell5 As New TableCell()
                cell5.Text = ""
                cell5.HorizontalAlign = HorizontalAlign.Center
                cell5.ColumnSpan = 1
                cell5.BorderWidth = "1"
                cell5.BorderColor = Color.Black


                Dim cell6 As New TableCell()
                cell6.Text = "Pickup"
                cell6.HorizontalAlign = HorizontalAlign.Center
                cell6.ColumnSpan = 4
                cell6.BorderWidth = "1"
                cell6.BorderColor = Color.Black
                Dim cell7 As New TableCell()
                cell7.Text = "Deposit"
                cell7.HorizontalAlign = HorizontalAlign.Center
                cell7.ColumnSpan = 4
                cell7.BorderWidth = "1"
                cell7.BorderColor = Color.Black
                Dim cell8 As New TableCell()
                cell8.Text = "Discripancy"
                cell8.HorizontalAlign = HorizontalAlign.Center
                cell8.ColumnSpan = 2
                cell8.BorderWidth = "1"
                cell8.BorderColor = Color.Black
                Dim cell9 As New TableCell()
                cell9.Text = ""
                cell9.HorizontalAlign = HorizontalAlign.Center
                cell9.ColumnSpan = 2
                cell9.BorderWidth = "1"
                cell9.BorderColor = Color.Black
                gvrow_2.Cells.Add(cell0)
                gvrow_2.Cells.Add(cell1)
                gvrow_2.Cells.Add(cell2)
                gvrow_2.Cells.Add(cell3)
                gvrow_2.Cells.Add(cell4)
                gvrow_2.Cells.Add(cell5)
                gvrow_2.Cells.Add(cell6)
                gvrow_2.Cells.Add(cell7)
                gvrow_2.Cells.Add(cell8)
                gvrow_2.Cells.Add(cell9)
                gvBurialdayendprocess.Controls(0).Controls.AddAt(0, gvrow_2)
            End If
        End Sub

        Protected Sub gvBurialdayendprocess_OnRowDataBound(sender As Object, e As GridViewRowEventArgs)

            

            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim lblPhypickupdiscramountentered As Label = DirectCast(e.Row.FindControl("lblPhypickupdiscramountentered"), Label)
                If lblPhypickupdiscramountentered.Text <> Nothing Then
                    Dim Phypickupdiscramountentered As Decimal = Convert.ToDecimal(lblPhypickupdiscramountentered.Text)
                    lblPhypickupdiscramountentered.Text = Math.Round(Phypickupdiscramountentered, 0)

                End If
                Dim lblTransdate As LinkButton = DirectCast(e.Row.FindControl("lbtransdate"), LinkButton)
                Dim objj As New BrinksArya.BusinessLogicLayer.Common
                If lblTransdate.Text <> Nothing Then
                    Dim Transdate As String = Convert.ToDateTime(lblTransdate.Text).ToString("dd/MM/yyyy")
                    lblTransdate.Text = Transdate
                End If

                Dim IsAddbtnvisible As Integer = 0
                Dim btnAdd As ImageButton = DirectCast(e.Row.FindControl("cmdAdd"), ImageButton)
                Dim imgbtnRollback As ImageButton = DirectCast(e.Row.FindControl("imgbtnRollback"), ImageButton)
                Dim lblIsdayendprocess As Label = DirectCast(e.Row.FindControl("lblisAllowToDayEnd"), Label)

                If hdnIsvisiblerollback.Value = 1 And ddlFlag.SelectedItem.Text = "Day End Process Complete with Approved" Then
                    If hdnTransdaterollback.Value = lblTransdate.Text Then
                        imgbtnRollback.Visible = True
                    Else
                        imgbtnRollback.Visible = False
                    End If

                Else
                    imgbtnRollback.Visible = False
                End If

                If lblIsdayendprocess.Text <> " " Then
                    If lblIsdayendprocess.Text = "1" Then
                        If hdnTransdatebtnadd.Value = lblTransdate.Text Then
                            btnAdd.Visible = True
                            e.Row.ForeColor = Color.Black
                            IsAddbtnvisible = 1
                            'hdnIsvisiblebtnadd.Value = IsAddbtnvisible
                        Else
                            btnAdd.Visible = False
                        End If

                    Else
                        btnAdd.Visible = False
                        e.Row.ForeColor = Color.Red
                    End If
                End If


                Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
                Dim gv As GridView = DirectCast(e.Row.FindControl("gvChildGrid"), GridView)

                Dim lblIsdayendtransdate As LinkButton = DirectCast(e.Row.FindControl("lbtransdate"), LinkButton)
                'Dim strdate As DateTime = lblIsdayendtransdate.Text
                'Dim strdate1 As String = strdate.ToString("dd/MM/yyyy")
                Obj.TransactionDate = lblIsdayendtransdate.Text
                Obj.Flag = ddlFlag.SelectedValue
                Dim ds As DataSet = Obj.GetBurialDayendprocessChild()
                gv.DataSource = ds
                gv.DataBind()
            End If
        End Sub

        Protected Sub gvBranchDetails_OnRowDataBound(sender As Object, e As GridViewRowEventArgs)
            Dim gvRow_1 As GridViewRow = e.Row
            If gvRow_1.RowType = DataControlRowType.Header Then
                Dim gvrow_2 As New GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert)
                Dim cell0 As New TableCell()
                cell0.Text = ""
                cell0.HorizontalAlign = HorizontalAlign.Center
                cell0.ColumnSpan = 1

                Dim cell1 As New TableCell()
                cell1.Text = ""
                cell1.HorizontalAlign = HorizontalAlign.Center
                cell1.ColumnSpan = 1
                cell1.BorderWidth = "1"
                cell1.BorderColor = Color.Black
                Dim cell2 As New TableCell()
                cell2.Text = "Pickup"
                cell2.HorizontalAlign = HorizontalAlign.Center
                cell2.ColumnSpan = 4
                cell2.BorderWidth = "1"
                cell2.BorderColor = Color.Black
                Dim cell3 As New TableCell()
                cell3.Text = "Deposit"
                cell3.HorizontalAlign = HorizontalAlign.Center
                cell3.ColumnSpan = 4
                cell3.BorderWidth = "1"
                cell3.BorderColor = Color.Black
                Dim cell4 As New TableCell()
                cell4.Text = "Discripancy"
                cell4.HorizontalAlign = HorizontalAlign.Center
                cell4.ColumnSpan = 2
                cell4.BorderWidth = "1"
                cell4.BorderColor = Color.Black
                Dim cell5 As New TableCell()
                cell5.Text = ""
                cell5.HorizontalAlign = HorizontalAlign.Center
                cell5.ColumnSpan = 2
                cell5.BorderWidth = "1"
                cell5.BorderColor = Color.Black
                gvrow_2.Cells.Add(cell0)
                gvrow_2.Cells.Add(cell1)
                gvrow_2.Cells.Add(cell2)
                gvrow_2.Cells.Add(cell3)
                gvrow_2.Cells.Add(cell4)
                gvrow_2.Cells.Add(cell5)
                gvBranchDetails.Controls(0).Controls.AddAt(0, gvrow_2)


            End If
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim lblPickupamt As Label = DirectCast(e.Row.FindControl("lblpickupamount"), Label)
                Dim lblDepositupamt As Label = DirectCast(e.Row.FindControl("lbldepositamount"), Label)

                Dim lblPhypickupdiscramountEntered As Label = DirectCast(e.Row.FindControl("lblPhypickupdiscramount"), Label)

                Dim lblPhypickupdiscramount As Label = DirectCast(e.Row.FindControl("lblDiscr"), Label)
                Dim lblDepositdiscramount As Label = DirectCast(e.Row.FindControl("lblDepositdiscrepancyamount"), Label)
                Dim lblconsolidatedDiscrepancy As Label = DirectCast(e.Row.FindControl("lblconsolidatedDiscrepancy"), Label)
                Dim lblTotaldiscramount As Label = DirectCast(e.Row.FindControl("lblTotaldiscramount"), Label)
                Dim lblPendingdiscramount As Label = DirectCast(e.Row.FindControl("lblPendingdiscramount"), Label)

                Dim lblDepositdiscramountEntered As Label = DirectCast(e.Row.FindControl("lblDepositdiscramountEntered"), Label)
                If lblPhypickupdiscramount.Text <> Nothing Then
                    If Convert.ToDecimal(lblPhypickupdiscramount.Text) <> 0 Then
                        e.Row.Cells(4).ForeColor = Color.Red
                    End If
                End If
                If lblPhypickupdiscramountEntered.Text <> Nothing Then
                    If Convert.ToDecimal(lblPhypickupdiscramountEntered.Text) <> 0 Then
                        e.Row.Cells(5).ForeColor = Color.Red
                    End If
                End If
                If lblDepositdiscramount.Text <> Nothing Then
                    If Convert.ToDecimal(lblDepositdiscramount.Text) <> 0 Then
                        e.Row.Cells(8).ForeColor = Color.Red
                    End If
                End If
                If lblconsolidatedDiscrepancy.Text <> Nothing Then
                    If Convert.ToDecimal(lblconsolidatedDiscrepancy.Text) <> 0 Then
                        e.Row.Cells(10).ForeColor = Color.Red
                    End If
                End If
                If lblDepositdiscramountEntered.Text <> Nothing Then
                    If Convert.ToDecimal(lblDepositdiscramountEntered.Text) <> 0 Then
                        e.Row.Cells(9).ForeColor = Color.Red
                    End If
                End If
                If lblPendingdiscramount.Text <> Nothing Then
                    If Convert.ToDecimal(lblPendingdiscramount.Text) <> 0 Then
                        e.Row.Cells(11).ForeColor = Color.Red
                    End If
                End If
                If lblTotaldiscramount.Text <> Nothing Then
                    If Convert.ToDecimal(lblTotaldiscramount.Text) <> 0 Then
                        e.Row.Cells(12).ForeColor = Color.Red
                    End If
                End If
                If lblPickupamt.Text <> Nothing Then
                    Dim pickamt As Decimal = Convert.ToDecimal(lblPickupamt.Text)
                    lblPickupamt.Text = Math.Round(pickamt, 2)

                End If
                If lblDepositupamt.Text <> Nothing Then
                    Dim depoamt As Decimal = Convert.ToDecimal(lblDepositupamt.Text)
                    lblDepositupamt.Text = Math.Round(depoamt, 2)

                End If
                Dim lblremarks As Label = DirectCast(e.Row.FindControl("lblremarks"), Label)
                If lblremarks.Text = "OK" Then
                    e.Row.ForeColor = Color.Black

                Else
                    e.Row.ForeColor = Color.Red

                End If
            End If
        End Sub

        Protected Sub gvBurialcashdeposit_OnRowDataBound(sender As Object, e As GridViewRowEventArgs)
            If e.Row.RowType = DataControlRowType.DataRow Then
                
                Dim lblremarks As Label = DirectCast(e.Row.FindControl("lblremarks"), Label)
                If lblremarks.Text <> Nothing Then
                    If lblremarks.Text = "OK" Then
                        e.Row.ForeColor = Color.Black
                    Else
                        e.Row.ForeColor = Color.Red
                    End If
                End If
                
            End If
        End Sub




        'Protected Sub LinkButtonClick(sender As Object, e As EventArgs)
        '    Dim btn As LinkButton = DirectCast(sender, LinkButton)
        '    Dim gvr As GridViewRow = DirectCast(btn.NamingContainer, GridViewRow)
        '    Dim rowindex As Integer = gvr.RowIndex
        '    gvBurialdayendprocess.Rows(rowindex).Attributes.Add("onclick", "ChangeRowColor('" & gvBurialdayendprocess.Rows(rowindex).ClientID & "')")
        'End Sub

        Private Sub GetBilltocustomerid()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.Billtocustomername = hdnBilltocustomername.Value
            hdnBilltocustomerid.Value = Obj.GetBilltocustomerid.Tables(0).Rows(0)("billtocustomerid").ToString()
        End Sub
        Protected Sub gvChildGrid_OnRowCommand(sender As Object, e As GridViewCommandEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If e.CommandName = "billtocustomer" Then
                hdnBilltocustomername.Value = e.CommandArgument().ToString()
                Call GetBilltocustomerid()
                Dim row As GridViewRow = DirectCast(DirectCast(e.CommandSource, Control).NamingContainer, GridViewRow)
                Dim lblTransdate As Label = TryCast(row.FindControl("lbltransdate"), Label)
                Dim Transdate As String = Convert.ToDateTime(lblTransdate.Text).ToString("dd/MM/yyyy")
                hdnTransdate.Value = Transdate
                'Call BindBurialBranchwise()
                Call BindBurialBranchbillcustomerwise()
                Call BindBurialcashdeposit()

                'If Not (ViewState("dsBurialdayend1") Is Nothing) Then
                '    Dim ds4 As DataTable = ViewState("dsBurialdayend1")
                '    gvBurialdayendprocess.DataSource = ViewState("dsBurialdayend1")
                'Else
                '    gvBurialdayendprocess.DataSource = ViewState("dsBurialdayend")
                'End If

                'gvBurialdayendprocess.DataBind()
            End If
        End Sub

        Protected Sub gvBurialdayendprocess_OnRowCommand(sender As Object, e As GridViewCommandEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If e.CommandName = "Rollback" Then
                Dim j As String = e.CommandArgument.ToString()
                Dim row As GridViewRow = DirectCast(DirectCast(e.CommandSource, Control).NamingContainer, GridViewRow)
                Dim lblTransdate As LinkButton = TryCast(row.FindControl("lbtransdate"), LinkButton)
                'Dim Transdate As String = Convert.ToDateTime(lblTransdate.Text).ToString("dd/MM/yyyy")
                Obj.TransactionDate = lblTransdate.Text
                Dim i As Integer = Obj.Rollbackburialdayend()
                If i > 0 Then

                    Call BindBurialDayendprocess()
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ROLLBACK BURIAL DAY END DATA SUCCESSFULLY');", True)
                End If
                Call BindBurialBranchwise()
            End If
            If e.CommandName = "transdate" Then

                'HttpContext.Current.Request("myGVPageId")
                'Dim gvr As GridViewRow = DirectCast(DirectCast(e.CommandSource, Control).NamingContainer, GridViewRow)
                'Dim rowIndex As Integer = gvr.RowIndex
                'ViewState("rowIndex") = rowIndex

                Dim row As GridViewRow = DirectCast(DirectCast(e.CommandSource, Control).NamingContainer, GridViewRow)
                Dim lblTransdate As LinkButton = TryCast(row.FindControl("lbtransdate"), LinkButton)
                Dim transdate As String = e.CommandArgument.ToString()
               
                'Dim lblTransdate As LinkButton = e.CommandArgument
                'Dim strdate As DateTime = lblTransdate.Text
                'Dim strdate1 As String = strdate.ToString("dd/MM/yyyy")
                hdnTransdate.Value = lblTransdate.Text
                hdnBilltocustomerid.Value = "0"

                'Dim rowIndex As Integer = row.RowIndex
                'ViewState("rowIndex") = rowIndex

                Call BindBurialBranchwise()
                Call BindBurialcashdeposit()
                'Call BindBurialDayendprocess()
                If Not (ViewState("dsBurialdayend1") Is Nothing) Then
                    Dim ds4 As DataTable = ViewState("dsBurialdayend1")
                    gvBurialdayendprocess.DataSource = ViewState("dsBurialdayend1")
                Else
                    gvBurialdayendprocess.DataSource = ViewState("dsBurialdayend")
                End If

                'gvBurialdayendprocess.DataBind()
                Dim gvr As GridViewRow = DirectCast(DirectCast(e.CommandSource, LinkButton).NamingContainer, GridViewRow)

                Dim RowIndex As Integer = gvr.RowIndex
                For Each row1 As GridViewRow In gvBurialdayendprocess.Rows

                    row1.BackColor = If(row1.RowIndex.Equals(gvr.RowIndex), System.Drawing.Color.Yellow, System.Drawing.Color.White)

                Next



            End If
            If e.CommandName = "Add" Then
                'hdnTransdatebtnadd.Value = 0
                Dim row As GridViewRow = DirectCast(DirectCast(e.CommandSource, Control).NamingContainer, GridViewRow)
                'Dim lblBilltocustomername As LinkButton = TryCast(row.FindControl("lbbilltocustomer"), LinkButton)
                Dim lblTransdate As LinkButton = TryCast(row.FindControl("lbtransdate"), LinkButton)
                Dim lblPickupamount As Label = TryCast(row.FindControl("lblpickupamount"), Label)

                Dim lblPhyPickupamount As Label = TryCast(row.FindControl("lblPhypickupamount"), Label)
                Dim lblPickDiscrupamount As Label = TryCast(row.FindControl("lblPhypickupdiscramount"), Label)
                Dim lblTotalDiscramount As Label = TryCast(row.FindControl("lblTotaldiscrepancyamount"), Label)

                Dim lblconsolidatedDiscrepancy As Label = TryCast(row.FindControl("lblconsolidatedDiscrepancy"), Label)

                Dim lblDepsoitamount As Label = TryCast(row.FindControl("lbldepositamount"), Label)
                Dim lblDepositDiscramount As Label = TryCast(row.FindControl("lblDepositdiscrepancyamount"), Label)
                Dim lblStatementamount As Label = TryCast(row.FindControl("lblstatementamount"), Label)

                Dim lblPhypickupdiscramountentered As Label = TryCast(row.FindControl("lblPhypickupdiscramountentered"), Label)
                Dim lblActualdepositamt As Label = TryCast(row.FindControl("lblActualdepositamt"), Label)
                Dim lblPendingdiscrepancyamount As Label = TryCast(row.FindControl("lblPendingdiscrepancyamount"), Label)

                Dim lblDepositdiscrepancyamountEntered As Label = TryCast(row.FindControl("lblDepositdiscrepancyamountEntered"), Label)

                'hdnBilltocustomername.Value = lblBilltocustomername.Text
                'Call GetBilltocustomerid()
                'Obj.Billtocustomer = hdnBilltocustomerid.Value
                Obj.Depositdiscrenteredamt = lblDepositdiscrepancyamountEntered.Text
                Obj.ConsolidatedDiscr = lblconsolidatedDiscrepancy.Text
                Obj.TransactionDate = lblTransdate.Text
                Obj.Pickupamount = lblPickupamount.Text
                Obj.PhyPickamount = lblPhyPickupamount.Text
                Obj.Pickupdiscramount = lblPickDiscrupamount.Text
                Obj.Depositeamount = lblDepsoitamount.Text
                Obj.DepositDiscrepancyamount = lblDepositDiscramount.Text
                Obj.Totaldiscramount = lblTotalDiscramount.Text
                Obj.Bankstatementamount = lblStatementamount.Text
                Obj.Userid = Session("UserId").ToString()
                Obj.PhyPickupdiscramountentered = lblPhypickupdiscramountentered.Text
                Obj.Actualdepositamount = lblActualdepositamt.Text
                Obj.Pendingdiscramount = lblPendingdiscrepancyamount.Text
                Obj.Isapproved = 1

                Dim i As Integer = Obj.SaveBurialDayendprocess()
                If i = 0 Then
                    Call BindBurialDayendprocess()
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('DAY END SUCCESSFULLY');", True)
                ElseIf i = -1 Then
                    Call BindBurialDayendprocess()
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('DAY END PROCESS ALREADY COMPLETED');", True)
                ElseIf i = -2 Then
                    Call BindBurialDayendprocess()
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('CONTACT ADMIN ');", True)
                End If
                Call BindBurialBranchwise()
            End If
        End Sub
       

        Protected Sub gvBurialdayendprocess_OnPageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
            gvBurialdayendprocess.PageIndex = e.NewPageIndex
            'Call BindBurialDayendprocess()
            'hdnTransdatebtnadd.Value = 0
            If Not (ViewState("dsBurialdayend1") Is Nothing) Then
                Dim ds4 As DataTable = ViewState("dsBurialdayend1")
                gvBurialdayendprocess.DataSource = ViewState("dsBurialdayend1")
            Else
                gvBurialdayendprocess.DataSource = ViewState("dsBurialdayend")
            End If
            gvBurialdayendprocess.DataBind()
            Call BindBurialBranchwise()
        End Sub

        Protected Sub gvBranchDetails_OnPageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
            gvBranchDetails.PageIndex = e.NewPageIndex
            Call BindBurialBranchwise()
            Call BindBurialDayendprocess()
        End Sub
        Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
            Call BindBurialDayendprocess()
            hdnTransdate.Value = ""
            hdnBilltocustomerid.Value = "0"
            Call BindBurialBranchwise()
            Call BindBurialcashdeposit()
        End Sub
    End Class
End Namespace
