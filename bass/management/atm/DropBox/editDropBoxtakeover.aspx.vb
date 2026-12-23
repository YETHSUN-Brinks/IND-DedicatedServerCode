Imports System.Text
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class editDropBoxtakeover
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private countflg As String
        Private dVal As Integer


#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtaddress As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlatm As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Master.Page.Title = "Edit Hand Over Approval"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                RegisterCloseScript()

                If Not Page.IsPostBack Then

                    ddlbranch.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    'retval = BassMst.GetPermission("atmhandedover.aspx")
                    RetValue = BassMst.GetPermission("DropBoxtakeover.aspx")
                    SetPermission(RetValue)

                    txttakeoverdate.Attributes.Add("readonly", "readonly")
                    txtkeyrecdate.Attributes.Add("readonly", "readonly")
                    txthandoverdate.Attributes.Add("readonly", "readonly")

                    Dim action As String = IIf(Request.QueryString("action") Is Nothing, "", Request.QueryString("action"))

                    If RetValue > 0 Then

                        bindbranch()
                        BindATMBillToCustomer()
                        bindcustomer(0, 0)
                        bindatm(0, 0)
                        bindatmreason()
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = Now

                        If Editflg = 1 Or action = "edit" Then
                            astrikHandover.Visible = False
                            astrikAtmReason.Visible = False

                            txthandoverdate.Enabled = False
                            txthandoverdate.BackColor = Color.Gray
                            Requiredfieldvalidator26.Enabled = False
                            rgtxthandoverdate.Enabled = False

                            ddlatmreason.Enabled = False
                            ddlatmreason.BackColor = Color.Gray
                            rangeatmreason.Enabled = False

                        End If

                        If Editflg = 1 Then
                            lbsubmit.Visible = True
                            lbSave.Visible = True
                            lbapex.Visible = True
                            lbreject.Visible = False

                            lbltitle.Text = "You are adding ATM Dropbox take over information"

                            If ViewState("isTakeOverApproveAllowed") = 0 Then
                                lbapex.Visible = False
                            End If

                        ElseIf Editflg = 2 Then

                            If action = "handover" Then
                                lbsubmit.Visible = True
                                lbSave.Visible = True
                                lbapex.Visible = True
                                lbreject.Visible = False

                                lbltitle.Text = "You are adding ATM Dropbox hand over information"

                                If ViewState("isHandOverApproveAllowed") = 0 Then
                                    lbapex.Visible = False
                                End If

                                Call GetValuesInLabels()

                            ElseIf action = "approve" Then

                                lbsubmit.Visible = False
                                lbSave.Visible = False
                                lbapex.Visible = True
                                lbreject.Visible = False

                                lbltitle.Text = "You are approving ATM Dropbox request"

                                Call GetValuesInLabels()

                            ElseIf action = "reject" Then

                                lbsubmit.Visible = False
                                lbSave.Visible = False
                                lbapex.Visible = False
                                lbreject.Visible = True

                                lbltitle.Text = "You are rejecting ATM Dropbox request"

                                Call GetValuesInLabels()

                            Else
                                lbsubmit.Visible = True
                                lbSave.Visible = True
                                lbapex.Visible = False
                                lbreject.Visible = False

                                lbltitle.Text = "You are editing ATM Dropbox information"

                                Call GetValuesInLabels()
                                'Call GetValues()

                            End If
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If (viewflag = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try

        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('DropBoxTakeover.aspx');")
            End If
        End Sub

        Private Sub GetValues() 'This Function Binds Dropdownlist'
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmDropBox
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                Dim atmdbid As String = 0

                If String.IsNullOrEmpty(Request.QueryString("id")) = False Then
                    atmdbid = Request.QueryString("id")
                End If

                obj.atmdbid = atmdbid
                Dim ds As DataSet = obj.GetATMDropBoxDetails()
                Dim row As DataRow

                If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

                    row = ds.Tables(0).Rows(0)

                    If Not ddlbranch.Items.FindByValue(row("branchid")) Is Nothing Then
                        ddlbranch.ClearSelection()
                        ddlbranch.Items.FindByValue(row("branchid")).Selected = True
                        ddlbranch_SelectedIndexChanged(Nothing, Nothing)
                    End If

                    If Not ddlBillingCustomer.Items.FindByValue(row("billtocustomerid")) Is Nothing Then
                        ddlBillingCustomer.ClearSelection()
                        ddlBillingCustomer.Items.FindByValue(row("billtocustomerid")).Selected = True
                        ddlBillingCustomer_SelectedIndexChanged(Nothing, Nothing)
                    End If

                    'bindcustomer(row("branchid"), row("billtocustomerid"))
                    If Not ddlbank.Items.FindByValue(row("customerid")) Is Nothing Then
                        ddlbank.ClearSelection()
                        ddlbank.Items.FindByValue(row("customerid")).Selected = True
                        'ddlbank.SelectedItem.Value = row("customerid")
                        'ddlbank.SelectedValue = row("customerid")
                        ddlbank_SelectedIndexChanged(Nothing, Nothing)
                    End If

                    'bindatm(row("branchid"), row("customerid"))
                    ddlatmnumber.ClearSelection()
                    If Not ddlatmnumber.Items.FindByValue(row("atmid")) Is Nothing Then
                        ddlatmnumber.Items.FindByValue(row("atmid")).Selected = True
                    End If

                    bindatmreason()
                    If Not ddlatmreason.Items.FindByValue(row("atmreasonid")) Is Nothing Then
                        ddlatmreason.ClearSelection()
                        ddlatmreason.Items.FindByValue(row("atmreasonid")).Selected = True
                    End If

                    txttakeoverdate.Text = getdateBritish(row("takeoverdate"))
                    txtkeyrecdate.Text = getdateBritish(row("keyRecieveDate"))
                    txthandoverdate.Text = getdateBritish(row("handoverdate"))
                    txtremarks.Text = row("remarks")


                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub

        Private Sub GetValuesInLabels() 'This function binds only label not dropdownlist'
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmDropBox
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                Dim atmdbid As String = 0

                If String.IsNullOrEmpty(Request.QueryString("id")) = False Then
                    atmdbid = Request.QueryString("id")
                End If

                obj.atmdbid = atmdbid
                Dim ds As DataSet = obj.GetATMDropBoxDetails()

                If ds.Tables.Count > 0 Then
                    Dim row As DataRow = ds.Tables(0).Rows(0)

                    lblbranch.Text = row("branchname")
                    lblbilltoCustomer.Text = row("billtocustomer")
                    lblcustname.Text = row("customername")
                    lblatm.Text = row("atmnumber")
                    'Me.lblatmreason.Text = itm(0).reason
                    Me.lblatmno.Text = row("atmid")
                    Me.lblreasonid.Text = row("atmreasonid")
                    acatm.Attributes.Add("href", "javascript:viewLbl(" & lblatmno.Text & ");")
                    lbltakeoverdate.Text = getdateBritish(row("takeoverdate"))
                    lblkeyrecdate.Text = getdateBritish(row("keyRecieveDate"))
                    lblhandoverdate.Text = getdateBritish(row("handoverdate"))
                    lblRemarks.Text = Convert.ToString(row("remarks"))

                    txttakeoverdate.Text = getdateBritish(row("takeoverdate"))
                    txtkeyrecdate.Text = getdateBritish(row("keyRecieveDate"))
                    txtremarks.Text = Convert.ToString(row("remarks"))

                    lbllastrundate.Text = getdateBritish(row("lastrundate"))
                    ViewState("statusid") = row("statusid")

                    Call HideEditableControls()
                    Call ShowReadOnlyData()
                    'If Not ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                    '    ddlatmreason.ClearSelection()
                    '    ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
                    'End If

                    'lblhandoverdate.Text = objcommon.getBritishFormatDate(row("handoverdate"))
                    txtremarks.Text = Convert.ToString(row("remarks"))
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        Sub HideEditableControls()
            ddlbank.Visible = False
            ddlBillingCustomer.Visible = False
            ddlbranch.Visible = False
            ddlatmnumber.Visible = False
            txttakeoverdate.Visible = False
            txtkeyrecdate.Visible = False

            imgatm.Visible = False
            imgcustomer.Visible = False
            imgbranch.Visible = False

            Rangeddlatmnumber.Enabled = False
            rangeddlbranch.Enabled = False
            RangeBillingCustomer.Enabled = False
            Rangeddlbank.Enabled = False
            Requiredfieldvalidator1.Enabled = False
            RegularExpressionValidator2.Enabled = False
            RegularExpressionValidator1.Enabled = False

            lblkeyrecdateformat.Visible = False


            Dim action As String = IIf(Request.QueryString("action") Is Nothing, "", Request.QueryString("action"))
            If action = "edit" Then
                If ViewState("statusid") = 2 Then
                    lbltakeoverdate.Visible = True
                Else
                    lbltakeoverdate.Visible = False
                    txttakeoverdate.Visible = True
                End If

                txtkeyrecdate.Visible = True
                lblkeyrecdateformat.Visible = True
                txthandoverdate.Visible = False
                lblhandoverdateformat.Visible = False
                lblhandoverdate.Text = "N/A"
                lblhandoverdate.Visible = True
                lblatmreason.Text = "N/A"
                ddlatmreason.Visible = False
                rangeatmreason.Enabled = False

                Requiredfieldvalidator1.Enabled = True
                RegularExpressionValidator2.Enabled = True


            ElseIf action <> "handover" Then
                txthandoverdate.Visible = False
                lblhandoverdateformat.Visible = False
                Requiredfieldvalidator26.Enabled = False
                rgtxthandoverdate.Enabled = False
                lblatmreason.Text = "N/A"
                ddlatmreason.Visible = False
                rangeatmreason.Enabled = False
            End If

            If action = "reject" Then
                If ViewState("statusid") = 3 Then 'take over request
                    If ViewState("isTakeOverRejectAllowed") = 0 Then
                        lbreject.Visible = False
                    End If
                ElseIf ViewState("statusid") = 4 Then  'hand over request
                    If ViewState("isHandOverRejectAllowed") = 0 Then
                        lbreject.Visible = False
                    End If
                End If
            End If

        End Sub

        Sub ShowReadOnlyData()

            lbltakeoverdate.Visible = True
            lblkeyrecdate.Visible = True

            Dim action As String = IIf(Request.QueryString("action") Is Nothing, "", Request.QueryString("action"))
            If action = "edit" Then
                'lbltakeoverdate.Visible = False
                lblkeyrecdate.Visible = False
            ElseIf action = "handover" Then
                If lbllastrundate.Text.Trim = "" Then
                    lbllastrundateStatement.Text = "Last run date data is not available" + lbllastrundate.Text
                Else
                    lbllastrundateStatement.Text = "Last run date is " + lbllastrundate.Text
                End If

            ElseIf action <> "handover" Then
                lblhandoverdate.Visible = True
            End If
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)
            'lbapex.Visible = True
            'lbreject.Visible = False
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, 0)
            'lbapex.Visible = True
        End Sub
        Private Sub lbapex_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapex.ServerClick
            SubmitValue(True, 1)
        End Sub
        Private Sub lbreject_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbreject.ServerClick
            SubmitValue(False, 0)
        End Sub



        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approveid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmDropBox
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then

                    If CheckKeyRecDateValidation() = False Then
                        Exit Sub
                    End If

                    If CheckHandOverDateValidation() = False Then
                        Exit Sub
                    End If

                    obj.atmdbid = Request.QueryString("id")
                    obj.Remarks = txtremarks.Text
                    obj.approve = approveid
                    lblmessage.Text = ""
                    obj.addedby_HO = Session("UserId")
                    obj.addedon_HO = Convert.ToDateTime(txtmodifiedon.Text).ToString("yyyy-MM-dd hh:mm:ss")
                    obj.addedby_TO = Session("UserId")
                    obj.addedon_TO = Convert.ToDateTime(txtmodifiedon.Text).ToString("yyyy-MM-dd hh:mm:ss")

                    Dim action As String = IIf(Request.QueryString("action") Is Nothing, "", Request.QueryString("action"))

                    If Request.QueryString("flg") = 1 Then

                        obj.atmid = ddlatmnumber.SelectedItem.Value
                        obj.takeoverdate = IIf(txttakeoverdate.Text <> "", getdateUS(txttakeoverdate.Text), "")
                        obj.keyrecievedate = IIf(txtkeyrecdate.Text <> "", getdateUS(txtkeyrecdate.Text), "")
                        obj.atmreasonid = ddlatmreason.SelectedValue.ToString

                    ElseIf action = "edit" Then

                        obj.takeoverdate = IIf(txttakeoverdate.Text <> "", getdateUS(txttakeoverdate.Text), "")
                        obj.keyrecievedate = IIf(txtkeyrecdate.Text <> "", getdateUS(txtkeyrecdate.Text), "")

                    ElseIf action = "handover" Then

                        obj.atmid = lblatmno.Text
                        obj.handoverdate = IIf(txthandoverdate.Text <> "", getdateUS(txthandoverdate.Text), "")
                        obj.atmreasonid = ddlatmreason.SelectedValue.ToString
                    Else
                        obj.handoverdate = IIf(lblhandoverdate.Text <> "", getdateUS(lblhandoverdate.Text), "")
                        obj.atmid = lblatmno.Text
                        obj.takeoverdate = IIf(lbltakeoverdate.Text <> "", getdateUS(lbltakeoverdate.Text), "")
                        obj.keyrecievedate = IIf(lblkeyrecdate.Text <> "", getdateUS(lblkeyrecdate.Text), "")
                        obj.atmreasonid = lblreasonid.Text
                    End If

                    Dim ds As DataSet

                    If Request.QueryString("flg") = 1 Then

                        ds = obj.InsertAtmDropBox()
                        dVal = ds.Tables(0).Rows(0)(0)

                    ElseIf Request.QueryString("flg") = 2 Then

                        If action = "handover" Then
                            dVal = obj.UpdateATMDropBoxHandOver

                        ElseIf action = "edit" Then
                            ds = obj.UpdateATMDropBoxTakeOver
                            dVal = ds.Tables(0).Rows(0)(0)

                        ElseIf action = "approve" Then
                            dVal = obj.ApproveATMDropBoxRequest

                        ElseIf action = "reject" Then
                            dVal = obj.RejectATMDropBoxRequest
                        End If

                    End If

                    If Request.QueryString("flg") = 1 Then

                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED

                        Else
                            lblmessage.ForeColor = Color.Red
                            lblmessage.Font.Bold = True
                            lblmessage.Font.Size = FontSize.Large

                            If dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            ElseIf dVal = -2 Then
                                lblmessage.Text = "Given take over date is less then the previous handed over date, Please try with greater take over date."
                            Else
                                lblmessage.Text = "Request Failed."
                            End If
                        End If

                    ElseIf Request.QueryString("flg") = 2 Then

                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED

                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If

                If VReturn = True And dVal >= 0 Then
                    Response.Redirect("DropBoxtakeover.aspx")
                End If

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub MessageBox(ByVal strMsg As String)
            Dim lbl As New Label
            lbl.Text = "<script language='javascript'>" & Environment.NewLine _
            & "window.alert(" & "'" & strMsg & "'" & ")</script>"
            ' add the label to the page to display the alert
            Page.Controls.Add(lbl)
        End Sub
        Private Sub MoveDive(ByVal strMsg As String)
            Dim lbl As New Label
            lbl.Text = "<script language='javascript'>" & Environment.NewLine _
            & "move(2940) </script>"
            Page.Controls.Add(lbl)
        End Sub
        Sub BindBillingCust()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'objbillingcust.WhereClause = " where branchid=" & branchid
            objbillingcust.OrderBy = " Order by billtocustomer"
            ddlBillingCustomer.DataSource = objbillingcust.GetCitCustomer(True)
            ddlBillingCustomer.DataBind()
            ddlBillingCustomer.Dispose()
        End Sub

        Sub BindATMBillToCustomer()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'objbillingcust.WhereClause = " where branchid=" & branchid
            objbillingcust.OrderBy = " Order by billtocustomer"
            ddlBillingCustomer.DataSource = objbillingcust.GetAtmBillToCustomer(True)
            ddlBillingCustomer.DataBind()
            ddlBillingCustomer.Dispose()
        End Sub
        Sub bindcustomer(ByVal branchid As Integer)
            Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objbank.OrderBy = " Order by customername"
            Objbank.WhereClause = " where branchid=" & branchid
            ddlbank.DataSource = Objbank.GetBranchCustomer(True)
            ddlbank.DataBind()
            Objbank.Dispose()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objcust.OrderBy = " Order by customername"
            objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid

            ddlbank.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
            ddlbank.DataBind()
            objcust.Dispose()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Private Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer, Optional ByVal showHandedOver As Integer = 0)

            ddlatmnumber.ClearSelection()
            Dim Objatm As New BASS.BrinksArya.BusinessLogicLayer.AtmDropBox
            Dim Query As String

            If showHandedOver = 0 Then
                'Query = "where statusid=2 and flmbranchid= " & branchid & " and bankid=" & customerid & " and DBCheque=1 AND atmid not in (select atmid from T_ATMDropBox where statusid=3)"
                Query = "where statusid=2 and flmbranchid= " & branchid & " and bankid=" & customerid & " AND atmid not in (select atmid from T_ATMDropBox where statusid<>2 and statusid<>3)"
            Else
                'Query = "where statusid=2 and flmbranchid= " & branchid & " and bankid=" & customerid & " and DBCheque=0 AND atmid not in (select atmid from T_ATMDropBox where statusid=3)"
                Query = "where statusid=2 and flmbranchid= " & branchid & " and bankid=" & customerid & " AND atmid not in (select atmid from T_ATMDropBox where statusid<>10 and statusid<>4)"
            End If
            Try
                Objatm.WhereClause = Query
                Objatm.OrderBy = " Order by atmnumber"

                ddlatmnumber.DataSource = Objatm.GetAtmView()

                ddlatmnumber.DataBind()
                ddlatmnumber.Items.Insert(0, "--Select--")

                Objatm.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub bindatmreason()
            ddlatmreason.ClearSelection()
            Try
                Dim strQuery As New StringBuilder
                Dim Objatmreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
                Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

                Objatmreason.OrderBy = " Order by rejectedreason"
                Objatmreason.WhereClause = " where parentid in (select rejectedreasonid from T_RejectedReason where rejectedreason='Drop Box Reasons') "
                ddlatmreason.DataSource = Objatmreason.Get_atmrejectedreason(True)
                ddlatmreason.DataBind()
                Objatmreason.Dispose()
                ObjCommon.Dispose()

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Protected Sub ddlBillingCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBillingCustomer.SelectedIndexChanged
            bindcustomer(ddlbranch.SelectedItem.Value, ddlBillingCustomer.SelectedItem.Value)
            'bindatm(-1, -1)
            bindatmreason()

        End Sub

        Private Sub ddlbank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbank.SelectedIndexChanged
            Dim action As String = IIf(Request.QueryString("action") Is Nothing, "", Request.QueryString("action"))

            If action Is Nothing Then
                bindatm(ddlbranch.SelectedItem.Value, ddlbank.SelectedItem.Value, 0)
            Else
                bindatm(ddlbranch.SelectedItem.Value, ddlbank.SelectedItem.Value, 1)
            End If


        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            'bindcustomer(ddlbranch.SelectedItem.Value, ddlBillingCustomer.SelectedItem.Value)
            bindcustomer(ddlbranch.SelectedItem.Value, ddlBillingCustomer.SelectedItem.Value)
            'bindcustomer(ddlbranch.SelectedItem.Value)
            'bindatm(-1, -1)
            'bindatmreason()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            'Server.Transfer(ERROR_PAGE)
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            'Server.Transfer(ERROR_PAGE)
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub

        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function

        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Public Function GetLock(ByVal lock As Boolean) As String
            If lock = True Then
                Return "Yes"
            Else
                Return "No"
            End If
        End Function


        Public Function getdateBritish(ByVal ddt As Date) As String
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If ddt.Year = 1900 Then
                Return ""
            Else
                Return objcommon.getBritishFormatDate(ddt)
            End If
        End Function

        Public Function getdateUS(ByVal ddt As String) As Object
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If ddt = "" Then
                Return ""
            Else
                Return objcommon.GetUSFormatDate(ddt)
            End If

        End Function

        Public Function CheckKeyRecDateValidation() As Boolean
            If txttakeoverdate.Text <> "" And txtkeyrecdate.Text <> "" Then
                If DateTime.ParseExact(txttakeoverdate.Text, "dd/MM/yyyy", Nothing) > DateTime.ParseExact(txtkeyrecdate.Text, "dd/MM/yyyy", Nothing) Then
                    ClientScript.RegisterStartupScript(Me.GetType(), "keyrecdate", "alert('Key recieve date should be greater then take over date');", True)
                    Return False
                End If
                Return True
            End If
            Return True
        End Function

        Public Function CheckHandOverDateValidation() As Boolean
            If lbltakeoverdate.Text <> "" And txthandoverdate.Text <> "" Then
                If DateTime.ParseExact(lbltakeoverdate.Text, "dd/MM/yyyy", Nothing) > DateTime.ParseExact(txthandoverdate.Text, "dd/MM/yyyy", Nothing) Then
                    ClientScript.RegisterStartupScript(Me.GetType(), "handoverdate", "alert('Hand over date should be greater then take over date');", True)
                    Return False
                ElseIf lblkeyrecdate.Text <> "" Then
                    If DateTime.ParseExact(lblkeyrecdate.Text, "dd/MM/yyyy", Nothing) > DateTime.ParseExact(txthandoverdate.Text, "dd/MM/yyyy", Nothing) Then
                        ClientScript.RegisterStartupScript(Me.GetType(), "keyrecdate2", "alert('Hand over date should be greater then key recieve date');", True)
                        Return False
                    End If
                ElseIf lbllastrundate.Text <> "" Then
                    If DateTime.ParseExact(lbllastrundate.Text, "dd/MM/yyyy", Nothing) > DateTime.ParseExact(txthandoverdate.Text, "dd/MM/yyyy", Nothing) Then
                        ClientScript.RegisterStartupScript(Me.GetType(), "lastrundate", "alert('Hand over date should be greater then last run date');", True)
                        Return False
                    ElseIf DateTime.ParseExact(lbllastrundate.Text, "dd/MM/yyyy", Nothing).AddDays(30) < DateTime.ParseExact(txthandoverdate.Text, "dd/MM/yyyy", Nothing) Then
                        ClientScript.RegisterStartupScript(Me.GetType(), "lastrundate30", "alert('Hand over date should be under 30 days since the last run date');", True)
                        Return False
                    End If
                End If

                Return True
            End If
            Return True
        End Function

        Protected Sub ddlatmnumber_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlatmnumber.SelectedIndexChanged
            If ddlatmnumber.SelectedItem.Value <> "--Select--" Then
                acatm.Attributes.Add("href", "javascript:viewLbl(" & ddlatmnumber.SelectedItem.Value & ");")
            Else
                acatm.Attributes.Add("href", "javascript:alert('Please select ATM');")
            End If

        End Sub

        Private Sub SetPermission(ByVal RetVal As Integer)
            If RetVal > 0 Then
                ViewState("isTakeOverApproveAllowed") = (RetVal And 8388608) / 8388608
                ViewState("isHandOverApproveAllowed") = (RetVal And 16777216) / 16777216
                ViewState("isTakeOverRejectAllowed") = (RetVal And 33554432) / 33554432
                ViewState("isHandOverRejectAllowed") = (RetVal And 67108864) / 67108864
            End If
        End Sub

    End Class

End Namespace
