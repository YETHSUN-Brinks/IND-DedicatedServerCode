Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.IO

Namespace BASS
    Partial Class BurialBankStatement
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            If Not Page.IsPostBack Then
                Dim objMaster As MPBASSMain = Me.Master
                RetValue = objMaster.GetPermission("BurialBankStatement.aspx")
                btnExcelUpload.Visible = Session("IsUpload")
                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then
                        Call BindBankStatementDetails()
                        Call bindBurialBank()
                        Call BindBindbrinksbranch()
                        Call BindBindAccountno()
                        Call BindBindBankbranch()
                    Else
                        ViewFlag = True
                    End If
                End If
            End If
        End Sub
        Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
            ' Verifies that the control is rendered

        End Sub

        Protected Sub btnExporttoexcel_OnClick(ByVal sender As Object, ByVal e As EventArgs)
If Convert.ToString(ViewState("dsBindbankstatementdetails")).Length > 0 Then
            Response.ClearContent()
            Response.Buffer = True
            Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "Burialbankstatementdetails.xls"))
            Response.ContentType = "application/ms-excel"
            Dim sw As New StringWriter()
            Dim htw As New HtmlTextWriter(sw)
            Dim gvDetails As New GridView()
            gvDetails.AllowPaging = False
            gvDetails.DataSource = ViewState("dsBindbankstatementdetails")

            gvDetails.DataBind()
            'gvDetails.Columns(0).Visible = False

            gvDetails.HeaderRow.Cells(0).Visible = False
            gvDetails.HeaderRow.Cells(1).Visible = False

            gvDetails.HeaderRow.Style.Add("background-color", "#FFFFFF")

            For i As Integer = 0 To gvDetails.HeaderRow.Cells.Count - 1
                gvDetails.HeaderRow.Cells(i).Style.Add("background-color", "#df5015")
            Next

            For Each row As GridViewRow In gvDetails.Rows
                row.Cells(0).Visible = False
                row.Cells(1).Visible = False
            Next

            gvDetails.RenderControl(htw)
            Response.Write(sw.ToString())
            Response.[End]()
 Else
                Call BindBankStatementDetails()
            End If
        End Sub

        Protected Sub ddlBankname_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Call BindBindAccountno()
            Call BindBindBankbranch()
        End Sub

        Protected Sub ddlBrinksbranch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            If ddlBrinksbranch.SelectedIndex > 0 And ddlBankname.SelectedIndex > 0 Then
                Call BindBindAccountno()
                Call BindBindBankbranch()
            Else
                Call BindBankStatementDetails()
            End If

        End Sub
        Protected Sub gvBankStatementdetails_OnRowDataBound(sender As Object, e As GridViewRowEventArgs)
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
                Dim Branchid = e.Row.Cells(8).Text
                Obj.BranchId = Branchid
                Dim IsEod = Obj.CheckEodbankstatement()
                Dim imgbtnEdit As ImageButton = DirectCast(e.Row.FindControl("imgbtnEdit"), ImageButton)
                Dim imgbtnDelete As ImageButton = DirectCast(e.Row.FindControl("imgbtnDelete"), ImageButton)
                If IsEod = 1 Then
                    imgbtnEdit.Visible = False
                    imgbtnDelete.Visible = False
                Else
                    imgbtnEdit.Visible = True
                    imgbtnDelete.Visible = True
                End If
                If e.Row.Cells(4).Text <> "&nbsp;" Then
                Dim slipamount As Decimal = e.Row.Cells(4).Text
                If slipamount <> Nothing Then
                    Dim depamount As Decimal = Convert.ToDecimal(slipamount)
                    e.Row.Cells(4).Text = Math.Round(depamount, 0)
                End If
            End If
            End If
            'If e.Row.RowType = DataControlRowType.Footer Then
            '    e.Row.Cells(0).Text = ((gvBankStatementdetails.PageIndex + 1)) & " " & gvBankStatementdetails.PageCount

            'End If

        End Sub
        Sub BindBindBankbranch()

            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.BurialBankId = ddlBankname.SelectedValue
            Obj.BranchId = ddlBrinksbranch.SelectedValue
            Me.ddlSoleid.DataSource = Obj.BindBankBranch()
            ddlSoleid.DataTextField = "location"
            ddlSoleid.DataValueField = "solid"
            Me.ddlSoleid.DataBind()
            ddlSoleid.Items.Insert(0, New ListItem("--Select--", 0))
        End Sub
        Sub BindBindbrinksbranch()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.WhereClause = Session("BRANCH_IDS")
            Me.ddlBrinksbranch.DataSource = Obj.BindBrinksbranch()
            ddlBrinksbranch.DataTextField = "branchname"
            ddlBrinksbranch.DataValueField = "branchid"
            Me.ddlBrinksbranch.DataBind()
            ddlBrinksbranch.Items.Insert(0, New ListItem("--Select--", 0))
        End Sub

        Sub BindBindAccountno()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.BurialBankId = ddlBankname.SelectedValue
            Me.ddlAccountno.DataSource = Obj.BindAccountid()
            ddlAccountno.DataTextField = "accountnumber"
            ddlAccountno.DataValueField = "burialaccountid"
            Me.ddlAccountno.DataBind()
            ddlAccountno.Items.Insert(0, New ListItem("--Select--", 0))
        End Sub
        Private Sub BindBankStatementDetails()
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If txtDepositdate.Text <> "" Then
                Obj.Depositedate = txtDepositdate.Text
            End If
            If txtAmt.Text <> "" Then
                Obj.Bankamount = txtAmt.Text
            End If
            If ddlBrinksbranch.SelectedIndex > 0 Then
                Obj.Brinksbranchid = ddlBrinksbranch.SelectedValue
            End If
            If ddlBankname.SelectedIndex > 0 Then
                Obj.BurialBankId = ddlBankname.SelectedValue
            End If
            If ddlSoleid.SelectedIndex > 0 Then
                Obj.Burialbranchid = ddlSoleid.SelectedValue
            End If
            If ddlAccountno.SelectedIndex > 0 Then
                Obj.AccountNumber = ddlAccountno.SelectedValue
            End If
            Dim ds As DataSet = Obj.BindBankStatementDetails()
            If ds.Tables(0).Rows.Count = 0 Then

                ds.Tables(0).Rows.Add(ds.Tables(0).NewRow())
                gvBankStatementdetails.DataSource = ds
                gvBankStatementdetails.DataBind()
                Dim columncount As Integer = gvBankStatementdetails.Rows(0).Cells.Count
                gvBankStatementdetails.Rows(0).Cells.Clear()
                gvBankStatementdetails.Rows(0).Cells.Add(New TableCell())
                gvBankStatementdetails.Rows(0).Cells(0).ColumnSpan = columncount
                gvBankStatementdetails.Rows(0).Cells(0).Text = "No Records Found"
                ViewState("dsBindbankstatementdetails") = ""
            Else
                ViewState("dsBindbankstatementdetails") = ds
                Me.gvBankStatementdetails.DataSource = ds
                Me.gvBankStatementdetails.DataBind()
            End If

        End Sub




        'Private Sub BindBankStatement()
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        '    'If (ddlBilltocustomer.SelectedIndex > 0 Or ddlBank.SelectedIndex > 0) Then
        '    '    Obj.Billtocustomer = ddlBilltocustomer.SelectedValue
        '    '    Obj.Burialaccountid = ddlBank.SelectedValue
        '    'Else
        '    '    Obj.Billtocustomer = ""
        '    'End If

        '    If txtDepositdate.Text <> Nothing Then
        '        Obj.TransactionDate = txtDepositdate.Text
        '    Else
        '        Obj.TransactionDate = ""
        '    End If
        '    If txtAmt.Text <> Nothing Then
        '        Obj.Amount = txtAmt.Text
        '    Else
        '        'Obj.Amount = ""
        '    End If
        '    Dim ds As DataSet = Obj.BindBankStatement()
        '    If ds.Tables(0).Rows.Count = 0 Then

        '        ds.Tables(0).Rows.Add(ds.Tables(0).NewRow())
        '        gvBankStatement.DataSource = ds
        '        gvBankStatement.DataBind()
        '        Dim columncount As Integer = gvBankStatement.Rows(0).Cells.Count
        '        gvBankStatement.Rows(0).Cells.Clear()
        '        gvBankStatement.Rows(0).Cells.Add(New TableCell())
        '        gvBankStatement.Rows(0).Cells(0).ColumnSpan = columncount
        '        gvBankStatement.Rows(0).Cells(0).Text = "No Records Found"
        '        ViewState("dsBindbankstatement") = ""
        '    Else
        '        ViewState("dsBindbankstatement") = ds
        '        Me.gvBankStatement.DataSource = ds
        '        Me.gvBankStatement.DataBind()
        '    End If
        'End Sub
        Protected Sub gvBankStatementdetails_OnSorting(sender As Object, e As GridViewSortEventArgs)

            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial

            Dim sortingDirection As String = String.Empty
            If direction = SortDirection.Ascending Then
                direction = SortDirection.Descending

                sortingDirection = "Desc"
            Else
                direction = SortDirection.Ascending

                sortingDirection = "Asc"
            End If
            If ViewState("dsBindbankstatementdetails").ToString() <> Nothing Then
                Dim ds As DataSet = ViewState("dsBindbankstatementdetails")
                Dim sortedView As New DataView(ds.Tables(0))
                sortedView.Sort = Convert.ToString(e.SortExpression) & " " & sortingDirection
                Session("SortedView") = sortedView
                gvBankStatementdetails.DataSource = sortedView
                gvBankStatementdetails.DataBind()
            Else
                Call BindBankStatementDetails()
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

        'Private Sub BindBurialSearch()
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        '    Obj.BankName = txtBank.Text
        '    Obj.AccountNumber = txtAccount.Text
        '    Dim ds As DataSet = Obj.SearchBurial()
        '    If ds.Tables(0).Rows.Count = 0 Then
        '        ds.Tables(0).Rows.Add(ds.Tables(0).NewRow())
        '        gvBurial.DataSource = ds
        '        gvBurial.DataBind()
        '        Dim columncount As Integer = gvBurial.Rows(0).Cells.Count
        '        gvBurial.Rows(0).Cells.Clear()
        '        gvBurial.Rows(0).Cells.Add(New TableCell())
        '        gvBurial.Rows(0).Cells(0).ColumnSpan = columncount
        '        gvBurial.Rows(0).Cells(0).Text = "No Records Found"
        '    Else
        '        Me.gvBurial.DataSource = ds
        '        Me.gvBurial.DataBind()
        '    End If
        'End Sub
        Protected Sub gvBankStatementdetails_OnPageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
            gvBankStatementdetails.PageIndex = e.NewPageIndex
            Call BindBankStatementDetails()

        End Sub
        Sub bindBurialBank()

            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Me.ddlBankname.DataSource = Obj.BindBurialBank()
            ddlBankname.DataTextField = "bankname"
            ddlBankname.DataValueField = "burialbankid"
            Me.ddlBankname.DataBind()
            ddlBankname.Items.Insert(0, New ListItem("--Select--", 0))

        End Sub



        Protected Sub gvBankStatementdetails_OnRowCommand(sender As Object, e As GridViewCommandEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            If e.CommandName = "Vw" Then
                hdnBankstatementid.Value = e.CommandArgument.ToString()
                Obj.BankStatementid = Convert.ToInt32(hdnBankstatementid.Value)
                Response.Redirect("~/BurialAccount/BurialbankstatementEnterdata.aspx?BurialbankstatementId=" & hdnBankstatementid.Value)
            End If
            If e.CommandName = "DEL" Then
                hdnBankstatementid.Value = e.CommandArgument.ToString()
                Obj.BankStatementid = Convert.ToInt32(hdnBankstatementid.Value)
                Obj.Userid = Session("UserId")
                Dim j As Integer = Obj.DeleteBankstatementdetails()
                If j > 0 Then
                    Call BindBankStatementDetails()
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Data deleted successfully');", True)
                End If
            End If
        End Sub



        'Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        '    Call BindBurialSearch()
        'End Sub

        Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
            Call BindBankStatementDetails()
        End Sub

        Protected Sub btnExcelUpload_Click(sender As Object, e As System.EventArgs) Handles btnExcelUpload.Click
            Response.Redirect("~/BurialAccount/Burialbankstatementdetailsaspx.aspx")
        End Sub



    End Class
End Namespace
