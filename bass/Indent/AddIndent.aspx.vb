Imports System.Data.SqlClient
Imports BASS
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Xml.Linq

Partial Class Indent_AddIndent
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean = True
    Shared IndentID As Integer

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ''Put user code to initialize the page here
        Dim RetVal As Integer
        Master.Page.Title = "Add Indent Details"
        Try
            If Not Page.IsPostBack Then
                Dim BassMst As MPBASSMain = Me.Master
                lbltitle.Text = "You are adding new indent."
                RetVal = BassMst.GetPermission("IndentMainList.aspx")
                'Page.MaintainScrollPositionOnPostBack = True
                Me.txtIndentDate.Focus()
                RegistercloseScript()
                'GetValues()
                BindBillingCust()
                BindBranch()
                BindCustomer(0, 0)
                bindatm(0, 0)
                bindReplenishmentType()
                txtOrderNo.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt2000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt1000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt500.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt200.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt100.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt50.Attributes.Add("OnKeypress", ONLY_NUMBER)
                ViewFlag = True
                btnSaveNew.Visible = False
                btnOverwrite.Visible = False
            End If

        Catch ex As Exception
            Call TrapError(ex)
        Finally
            If ViewFlag = False Then Server.Transfer("../Blankpage.aspx")
        End Try

    End Sub

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Sub RegistercloseScript()
        btnclose.Attributes.Add("onclick", "cancelme('IndentMainList.aspx');")

    End Sub

    Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        SaveData(0, True, 0)
    End Sub
    Private Sub lbSubmitNExit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSubmitNExit.ServerClick
        SaveData(1, True, 0)
    End Sub

    Private Sub SaveData(ByVal _Close As Integer, ByVal _CheckDuplicate As Boolean, ByVal _OverwriteVal As Integer)
        Dim _IndentDenoData As New XElement("IndentDataDeno")
        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
        Dim cmd1 As New SqlCommand("SP_InsertIndentManual", con)

        Try

            Dim Indentdate As String = txtIndentDate.Text.Split("/")(1).ToString() + "/" + txtIndentDate.Text.Split("/")(0).ToString() + "/" + txtIndentDate.Text.Split("/")(2).ToString()
            Dim ReplDate As String = txtReplDate.Text.Split("/")(1).ToString() + "/" + txtReplDate.Text.Split("/")(0).ToString() + "/" + txtReplDate.Text.Split("/")(2).ToString()

            If Convert.ToDateTime(ReplDate) < DateTime.Now.Date Then
                lblmessage.Text = "Replenishment date cannot be back dated."
                lblmessage.ForeColor = Color.Red
                Exit Sub
            End If

            If ValidateDenomination() = False Then
                lblmessage.ForeColor = Color.Red
                Exit Sub
            End If

            If _CheckDuplicate = True Then
                If ValidateDuplicateEntry(ReplDate) = False Then
                    lblmessage.ForeColor = Color.Red
                    Exit Sub
                End If
            End If

            lblmessage.Text = ""

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999

            cmd1.Parameters.AddWithValue("@atmid", Convert.ToInt32(ddlAtm.SelectedValue))
            cmd1.Parameters.AddWithValue("@indentdate", Convert.ToString(Indentdate))
            cmd1.Parameters.AddWithValue("@replenishmentdate", Convert.ToString(ReplDate))
            cmd1.Parameters.AddWithValue("@requestedamount", Convert.ToString(txtAmount.Text))
            cmd1.Parameters.AddWithValue("@D2000", Convert.ToString(txt2000.Text))
            cmd1.Parameters.AddWithValue("@D1000", Convert.ToString(txt1000.Text))
            cmd1.Parameters.AddWithValue("@D500", Convert.ToString(txt500.Text))
            cmd1.Parameters.AddWithValue("@D200", Convert.ToString(txt200.Text))
            cmd1.Parameters.AddWithValue("@D100", Convert.ToString(txt100.Text))
            cmd1.Parameters.AddWithValue("@D50", Convert.ToString(txt50.Text))
            cmd1.Parameters.AddWithValue("@ReplenishmentType", Convert.ToString(ddlReplenishmentType.SelectedItem.Text))
            cmd1.Parameters.AddWithValue("@Addedby", Convert.ToString(Session("UserId")))
            cmd1.Parameters.AddWithValue("@Remarks", Convert.ToString(txtRemarks.Text))
            cmd1.Parameters.AddWithValue("@overwriteflag", _OverwriteVal)
            cmd1.Parameters.Add("@returnValue", SqlDbType.Int)
            cmd1.Parameters("@returnValue").Direction = ParameterDirection.ReturnValue

            Dim rdr = cmd1.ExecuteNonQuery()
            Dim retval As Integer = 0
            retval = Convert.ToInt32(cmd1.Parameters("@returnValue").Value)

            If retval = 1 Then
                lblmessage.Text = "Indent saved successfully."
                lblmessage.ForeColor = Color.Green
                ClearAll()
            Else
                lblmessage.Visible = True
                lblmessage.Text = "Error Occured while updating the indent. Please contact your administrator."
                lblmessage.ForeColor = Color.Red
            End If

        Catch ex As Exception
            TrapError(ex)

        Finally
            con.Dispose()
            cmd1.Dispose()
            _IndentDenoData = Nothing
            If _Close = 1 Then
                Response.Redirect("IndentMainList.aspx")
            End If
        End Try
    End Sub

    Function ValidateDuplicateEntry(repldate As String) As Boolean
        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
        Dim cmd1 As New SqlCommand("SP_ValidateIndentDuplicateEntry", con)
        cmd1.CommandType = CommandType.StoredProcedure
        cmd1.Parameters.AddWithValue("@atmid", Convert.ToInt32(ddlAtm.SelectedValue))
        cmd1.Parameters.AddWithValue("@replenishmentdate", Convert.ToDateTime(repldate))
        'cmd1.Parameters.AddWithValue("@requestedamount", txtAmount.Text)

        Dim dt As New DataTable
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(cmd1)
        da.Fill(dt)

        If dt.Rows.Count > 0 Then
            lbsubmit.Visible = False
            lbSubmitNExit.Visible = False
            btnSaveNew.Visible = True
            btnOverwrite.Visible = True

            If dt.Rows(0)("requestedamount") = 0 And dt.Rows(0)("Remarks") = "ZERO AMOUNT INDENT CREATED WHILE ROUTE GENERATION" Then
                Return True
            End If

            If dt.Rows(0)("requestedamount") = txtAmount.Text Then
                lblmessage.Text = "This indent already exist with same amount, please click on ""Save As New"" to add this indent as new fresh indent or click on ""Overwrite Existing"" to overwrite duplicate indent."
            Else
                lblmessage.Text = "This indent already exist with different amount, please click on ""Save As New"" to add this indent as new fresh indent or click on ""Overwrite Existing"" to overwrite duplicate indent."
            End If

            Return False
        End If

        Return True
    End Function

    Function ValidateDenomination() As Boolean
        If String.IsNullOrEmpty(txtAmount.Text) Then
            lblmessage.Text = "Please enter requested amount greater than 0."
            Return False
        ElseIf Convert.ToDecimal(txtAmount.Text) <= 0 Then
            lblmessage.Text = "Please enter requested amount greater than 0."
            Return False
        End If
        Dim reminder As Integer
        If Not String.IsNullOrEmpty(txt2000.Text) Then
            reminder = Convert.ToInt64(txt2000.Text) Mod 2000
            If reminder <> 0 Then
                lblmessage.Text = "Please enter proper amount for 2000 denomination."
                Return False
            End If
        End If
        If Not String.IsNullOrEmpty(txt1000.Text) Then
            reminder = Convert.ToInt64(txt1000.Text) Mod 1000
            If reminder <> 0 Then
                lblmessage.Text = "Please enter proper amount for 1000 denomination."
                Return False
            End If
        End If
        If Not String.IsNullOrEmpty(txt500.Text) Then
            reminder = Convert.ToInt64(txt500.Text) Mod 500
            If reminder <> 0 Then
                lblmessage.Text = "Please enter proper amount for 500 denomination."
                Return False
            End If
        End If
        If Not String.IsNullOrEmpty(txt200.Text) Then
            reminder = Convert.ToInt64(txt200.Text) Mod 200
            If reminder <> 0 Then
                lblmessage.Text = "Please enter proper amount for 200 denomination."
                Return False
            End If
        End If
        If Not String.IsNullOrEmpty(txt100.Text) Then
            reminder = Convert.ToInt64(txt100.Text) Mod 100
            If reminder <> 0 Then
                lblmessage.Text = "Please enter proper amount for 100 denomination."
                Return False
            End If
        End If
        If Not String.IsNullOrEmpty(txt50.Text) Then
            reminder = Convert.ToInt64(txt50.Text) Mod 50
            If reminder <> 0 Then
                lblmessage.Text = "Please enter proper amount for 50 denomination."
                Return False
            End If
        End If

        If String.IsNullOrEmpty(txt2000.Text) AndAlso String.IsNullOrEmpty(txt1000.Text) AndAlso String.IsNullOrEmpty(txt500.Text) AndAlso String.IsNullOrEmpty(txt200.Text) AndAlso String.IsNullOrEmpty(txt100.Text) AndAlso String.IsNullOrEmpty(txt50.Text) Then
            lblmessage.Text = "At least one denomination is required."
            Return False
        ElseIf Not (String.IsNullOrEmpty(txtAmount.Text)) Then
            If Not (Convert.ToInt64(txtAmount.Text) <= 0) Then
                If Not (Convert.ToInt64(IIf(String.IsNullOrEmpty(txt2000.Text), 0, txt2000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt1000.Text), 0, txt1000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt500.Text), 0, txt500.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt200.Text), 0, txt200.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt100.Text), 0, txt100.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt50.Text), 0, txt50.Text)) = Convert.ToInt64(txtAmount.Text)) Then
                    lblmessage.Text = "Replenishment Amount and Sum of denomination details should be same."
                    Return False
                End If
            End If
        End If

        Return True
    End Function

    Sub BindBranch()
        Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        objbranch.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = objbranch.Getbranch(True)
        ddlbranch.DataBind()
        objbranch.Dispose()
    End Sub

    Sub BindBillingCust()
        Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        'objbillingcust.WhereClause = " where branchid=" & branchid
        objbillingcust.OrderBy = " Order by billtocustomer"
        ddlBillCust.DataSource = objbillingcust.GetAtmBillToCustomer(True)
        ddlBillCust.DataBind()
        objbillingcust.Dispose()
    End Sub

    Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
        Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
        objcust.OrderBy = " Order by customername"
        objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid

        ddlServiceCust.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
        ddlServiceCust.DataBind()
        objcust.Dispose()
    End Sub

    Private Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer)

        ddlAtm.ClearSelection()
        Dim Objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
        Dim Query As String
        Query = "where statusid=2 and flmbranchid= " & branchid & " and stoptypeid not in (5,6) and customerid=" & customerid
        Try
            Objatm.WhereClause = Query
            Objatm.OrderBy = " Order by custatmnumber"

            ddlAtm.DataSource = Objatm.GetAtmView
            ddlAtm.DataBind()
            ddlAtm.Items.Insert(0, "--Select--")

            Objatm.Dispose()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub

    Private Sub bindReplenishmentType()
        ddlReplenishmentType.ClearSelection()
        Dim objServiceType As New servicetype
        Dim Query As String
        Query = " where servicesubgroupid=3 and iscbrrequired=1"
        Try
            objServiceType.WhereClause = Query
            objServiceType.OrderBy = " Order by serviceType"

            ddlReplenishmentType.DataSource = objServiceType.Getservices(True)
            ddlReplenishmentType.DataBind()
            objServiceType.Dispose()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub

    Private Sub ClearAll()
        ddlBillCust.SelectedIndex = 0
        ddlServiceCust.SelectedIndex = 0
        ddlbranch.SelectedIndex = 0
        ddlAtm.SelectedIndex = 0
        txtIndentDate.Text = ""
        txtReplDate.Text = ""
        txtOrderNo.Text = ""
        txtAmount.Text = ""
        txt2000.Text = ""
        txt1000.Text = ""
        txt500.Text = ""
        txt200.Text = ""
        txt100.Text = ""
        txt50.Text = ""
        ddlReplenishmentType.SelectedIndex = 0
        txtRemarks.Text = ""
        lbsubmit.Visible = True
        lbSubmitNExit.Visible = True
        btnSaveNew.Visible = False
        btnOverwrite.Visible = False
    End Sub

    Protected Sub ddlbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        BindCustomer(ddlbranch.SelectedValue, ddlBillCust.SelectedValue)
    End Sub

    Protected Sub ddlBillCust_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBillCust.SelectedIndexChanged
        BindCustomer(ddlbranch.SelectedValue, ddlBillCust.SelectedValue)
    End Sub

    Protected Sub ddlServiceCust_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlServiceCust.SelectedIndexChanged
        bindatm(ddlbranch.SelectedValue, ddlServiceCust.SelectedValue)
    End Sub

    Protected Sub btnSaveNew_Click(sender As Object, e As EventArgs)
        SaveData(0, False, 0)
    End Sub

    Protected Sub btnOverwrite_Click(sender As Object, e As EventArgs)
        SaveData(0, False, 1)
    End Sub

End Class
