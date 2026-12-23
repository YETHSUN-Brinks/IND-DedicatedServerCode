Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS
Imports System.Globalization

Partial Class BurialAccount_BurialbankstatementEnterdata
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            'Call BindBankStatement()

            Call BindBindbrinksbranch()
            Call bindBurialBank()
            hdnBurialbankstatementId.Value = Request.QueryString("BurialbankstatementId")
            If hdnBurialbankstatementId.Value <> "0" Then
                Call BindbankstatementViewdata()
            End If
        End If
    End Sub
   
    Sub BindbankstatementViewdata()

        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        If hdnBurialbankstatementId.Value <> "" Then
            Obj.BurialbankstatementId = Convert.ToInt32(hdnBurialbankstatementId.Value)
        Else
            hdnBurialbankstatementId.Value = 0
        End If

        Dim dsBurialbankstatementView = Obj.Viewbankstatementsdetails()
        If dsBurialbankstatementView.Tables(0).Rows.Count > 0 Then
            ddlBrinksbranch.SelectedValue = dsBurialbankstatementView.Tables(0).Rows(0)("branchid")
            ddlBankname.SelectedValue = dsBurialbankstatementView.Tables(0).Rows(0)("burialbankid")
            Call BindBindAccountno()
            Call BindBindBankbranch()
            ddlAccountNo.SelectedValue = dsBurialbankstatementView.Tables(0).Rows(0)("burialaccountid")
            ddlBankbranch.SelectedValue = dsBurialbankstatementView.Tables(0).Rows(0)("Depost_Branch")
            Dim amount As Double = dsBurialbankstatementView.Tables(0).Rows(0)("SLIP_AMOUNT")
            txtAmount.Text = Math.Round(amount, 0)
            Dim dtDepositedate As Date = Convert.ToDateTime(dsBurialbankstatementView.Tables(0).Rows(0)("Dep_date"))
            Dim strDate As String = dtDepositedate.ToString("MM/dd/yyyy")
            txtDepositeDate.Text = DateTime.ParseExact(strDate, "MM/dd/yyyy", Nothing).ToString("dd/MM/yyyy")
            txtRemarks.Text = dsBurialbankstatementView.Tables(0).Rows(0)("REMARKS_1")
        End If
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
        Me.ddlAccountNo.DataSource = Obj.BindAccountid()
        ddlAccountNo.DataTextField = "accountnumber"
        ddlAccountNo.DataValueField = "burialaccountid"
        Me.ddlAccountNo.DataBind()
        ddlAccountNo.Items.Insert(0, New ListItem("--Select--", 0))
    End Sub

    Sub BindBindBankbranch()

        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        Obj.BurialBankId = ddlBankname.SelectedValue
        Obj.BranchId = ddlBrinksbranch.SelectedValue
        Me.ddlBankbranch.DataSource = Obj.BindBankBranch()
        ddlBankbranch.DataTextField = "location"
        ddlBankbranch.DataValueField = "solid"
        Me.ddlBankbranch.DataBind()
        ddlBankbranch.Items.Insert(0, New ListItem("--Select--", 0))
    End Sub
    Protected Sub ddlBankname_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Call BindBindAccountno()
        Call BindBindBankbranch()
    End Sub

    Protected Sub ddlBrinksbranch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If ddlBrinksbranch.SelectedIndex > 0 And ddlBankname.SelectedIndex > 0 Then
            Call BindBindAccountno()
            Call BindBindBankbranch()
        End If

    End Sub

    Sub bindBurialBank()

        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        Me.ddlBankname.DataSource = Obj.BindBurialBank()
        ddlBankname.DataTextField = "bankname"
        ddlBankname.DataValueField = "burialbankid"
        Me.ddlBankname.DataBind()
        ddlBankname.Items.Insert(0, New ListItem("--Select--", 0))

    End Sub
    Protected Sub btnSubmit_Click(sender As Object, e As System.EventArgs) Handles btnSubmit.Click
        If Page.IsValid = True Then


            Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
            Obj.BurialbankstatementId = hdnBurialbankstatementId.Value
            Obj.Userid = Session("UserId")
            Obj.Brinksbranchid = ddlBrinksbranch.SelectedValue
            Obj.BurialBankId = ddlBankname.SelectedValue
            Obj.Burialaccountid = ddlAccountNo.SelectedValue
            Obj.Burialbranchid = ddlBankbranch.SelectedValue
            Obj.BankName = ddlBankbranch.SelectedItem.Text
            Obj.Amount = txtAmount.Text
            Obj.Depositedate = txtDepositeDate.Text
            Obj.Remarks = txtRemarks.Text
            If (txtDepositeDate.Text <> "" And txtAmount.Text <> "") And (txtDepositeDate.Text <> Nothing And txtAmount.Text <> Nothing) Then
                lblMsg.Text = String.Empty
                Dim Check = Obj.CheckAmountBurialbankstatementdetails()
                If Check = 0 Then
                    Dim i As Integer = Obj.BurialbankstatementdetailsInsert()
                    If i > 0 Then
                        lblMsg.Text = "Data submitted successfully"
                    End If
                Else
                    'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "Confirm();", True)
                    'Dim confirmValue As String = Request.Form("hdnCheck")
                    'Dim strCheck As String = hdnCheck.Value
                    'If strCheck = "Yes" Then
                    '    ClientScript.RegisterStartupScript(Me.[GetType](), "alert", "alert('You clicked YES!')", True)
                    '    Dim i As Integer = Obj.BurialbankstatementdetailsInsert()
                    '    If i > 0 Then
                    '        lblMsg.Text = "Data submitted successfully"
                    '    End If
                    '    strCheck = hdnCheck.Value
                    'Else
                    '    strCheck = hdnCheck.Value
                    '    ClientScript.RegisterStartupScript(Me.[GetType](), "alert", "alert('You clicked NO!')", True)
                    'End If
                    hdnCheck.Value = "1"
                    lblMsg.Text = "Deposit amount is same on this date. Are you sure to submit this data then click on Confirm Button"
                    If hdnCheck.Value = "1" Then
                        btnConfirm.Visible = True
                        btnSubmit.Visible = False
                    End If

                End If
            Else
                lblMsg.Text = "Please enter details"
                lblMsg.ForeColor = Color.Red
            End If
        End If
    End Sub
    Protected Sub btnCancel_Click(sender As Object, e As System.EventArgs) Handles btnCancel.Click
        Response.Redirect("~/BurialAccount/Burialbankstatement.aspx")
    End Sub

    Protected Sub btnNew_Click(sender As Object, e As System.EventArgs) Handles btnNew.Click
        ddlBrinksbranch.SelectedIndex = -1
        ddlBankname.SelectedIndex = -1
        ddlAccountNo.SelectedIndex = -1
        ddlBankbranch.SelectedIndex = -1
        txtDepositeDate.Text = String.Empty
        txtAmount.Text = String.Empty
        txtRemarks.Text = String.Empty
        'Response.Redirect("~/BurialAccount/BurialBankStatement.aspx")
    End Sub

   
    Protected Sub btnConfirm_Click(sender As Object, e As System.EventArgs) Handles btnConfirm.Click
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial
        Obj.BurialbankstatementId = hdnBurialbankstatementId.Value
        Obj.Userid = Session("UserId")
        Obj.Brinksbranchid = ddlBrinksbranch.SelectedValue
        Obj.BurialBankId = ddlBankname.SelectedValue
        Obj.Burialaccountid = ddlAccountNo.SelectedValue
        Obj.Burialbranchid = ddlBankbranch.SelectedValue
        Obj.BankName = ddlBankbranch.SelectedItem.Text
        Obj.Amount = txtAmount.Text
        Obj.Depositedate = txtDepositeDate.Text
        Obj.Remarks = txtRemarks.Text
        Dim i As Integer = Obj.BurialbankstatementdetailsInsert()
        If i > 0 Then
            lblMsg.Text = "Data submitted successfully"
            ddlBrinksbranch.SelectedIndex = -1
            ddlBankname.SelectedIndex = -1
            ddlAccountNo.SelectedIndex = -1
            ddlBankbranch.SelectedIndex = -1
            txtDepositeDate.Text = String.Empty
            txtAmount.Text = String.Empty
            txtRemarks.Text = String.Empty
            btnSubmit.Visible = True
            btnConfirm.Visible = False
        End If
    End Sub
End Class
