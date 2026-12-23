Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class FRMFix
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private billcustid As String
        Private custid As String
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer

            Try

                If Not Page.IsPostBack Then
                    Me.lblBCLCharges.Visible = False
                    Me.lblSPcharges.Visible = False
                    Call RegistercloseScript()
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("FRMLFixList.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else

                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '

                            If Request.QueryString("flg") = "1" Then
                                Master.Page.Title = "Addeding New Rule"
                                Me.lbltitle.Text = "Your are adding new rule."
                                BindCustomer(-1, "ADD")
                                BindBillCustomer()
                                BindBranch()
                                BindStops(-1, -1, -1, "ADD")
                                Me.txtKM.Text = "0"
                                Me.ddlBCLChargeType.Items.FindByText("Fixed").Selected = True
                                Me.ddlSPCharge.Items.FindByText("Fixed").Selected = True
                                Me.rdRound.Checked = True

                            ElseIf Request.QueryString("flg") = "2" Then
                                Master.Page.Title = "Modifying Rule"
                                Me.lbltitle.Text = "Your are editing rule."
                                Me.txtKM.Text = "0"
                                Me.chkChargesApp.Enabled = False
                                Me.chkMergApp.Enabled = False
                                Me.chkCountingApp.Enabled = False
                                Me.chkBCLApp.Enabled = False
                                Me.chkKMApp.Enabled = False
                                Me.chkSpecialApp.Enabled = False
                                'Me.rdRound.Checked = True
                                Call BindBillCustomer()
                                Call BindCustomer(Request.QueryString("billcustid"), "EDIT")
                                Call BindBranch()
                                Call BindStops(Request.QueryString("branchid"), Request.QueryString("billcustid"), Request.QueryString("custid"), "EDIT")
                                Call GetValue()
                            End If
                            'Me.btnSubmit.Attributes.Add("OnClick", "retrn CheckPercentages();")
                            Me.txtCharges.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtFrmAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtToAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarCh1.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarCh2.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarCh3.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarCh4.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarCh5.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarfrm1.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarfrm2.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarfrm3.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarfrm4.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarfrm5.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarTo1.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarTo2.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarTo3.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarTo4.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtVarTo5.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtmergingcharges.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtcountingcharges.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtKM.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtBClCharges.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtKmCharges.Attributes.Add("OnKeypress", ONLY_NUMBER)
                            Me.txtSpecialCharges.Attributes.Add("OnKeypress", ONLY_NUMBER)

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
        End Sub

        Private Sub GetValue()
            Dim obj As New BrinksArya.BusinessLogicLayer.FixVariableRule
            Dim ds As New DataSet
            obj.billtocustomerid = Request.QueryString("billcustid")
            obj.customerid = Request.QueryString("custid")
            obj.stopid = Request.QueryString("stopid")

            Me.ddlbilltocust.Items.FindByValue(Request.QueryString("billcustid")).Selected = True
            Me.ddlcustname.Items.FindByValue(Request.QueryString("custid")).Selected = True
            Me.ddlbranch.Items.FindByValue(Request.QueryString("branchid")).Selected = True
            Me.ddlstop.Items.FindByValue(Request.QueryString("stopid")).Selected = True

            Me.ddlbilltocust.Enabled = False
            Me.ddlcustname.Enabled = False
            Me.ddlbranch.Enabled = False
            Me.ddlstop.Enabled = False

            ds = obj.GetRuleDetail()

            For Each dr As DataRow In ds.Tables(0).Rows
                If dr.Item("chargetype") = "Fix" Then
                    Me.txtFrmAmt.Text = dr.Item("fromamount")
                    Me.txtToAmt.Text = dr.Item("toamount")
                    Me.txtCharges.Text = dr.Item("charges")
                ElseIf dr.Item("chargetype") = "Variable" Then
                    If dr.Item("srno") = 1 Then
                        Me.chkVar1.Checked = True
                        Me.txtVarfrm1.Text = dr.Item("fromamount")
                        Me.txtVarTo1.Text = dr.Item("toamount")
                        Me.txtVarCh1.Text = dr.Item("charges")
                        Me.txtVarfrm1.Enabled = True
                        Me.txtVarTo1.Enabled = True
                        Me.txtVarCh1.Enabled = True

                    ElseIf dr.Item("srno") = 2 Then
                        Me.chkVar2.Checked = True
                        Me.txtVarfrm2.Text = dr.Item("fromamount")
                        Me.txtVarTo2.Text = dr.Item("toamount")
                        Me.txtVarCh2.Text = dr.Item("charges")
                        Me.txtVarfrm2.Enabled = True
                        Me.txtVarTo2.Enabled = True
                        Me.txtVarCh2.Enabled = True
                    ElseIf dr.Item("srno") = 3 Then
                        Me.chkVar3.Checked = True
                        Me.txtVarfrm3.Text = dr.Item("fromamount")
                        Me.txtVarTo3.Text = dr.Item("toamount")
                        Me.txtVarCh3.Text = dr.Item("charges")
                        Me.txtVarfrm3.Enabled = True
                        Me.txtVarTo3.Enabled = True
                        Me.txtVarCh3.Enabled = True
                    ElseIf dr.Item("srno") = 4 Then
                        Me.chkVar4.Checked = True
                        Me.txtVarfrm4.Text = dr.Item("fromamount")
                        Me.txtVarTo4.Text = dr.Item("toamount")
                        Me.txtVarCh4.Text = dr.Item("charges")
                        Me.txtVarfrm4.Enabled = True
                        Me.txtVarTo4.Enabled = True
                        Me.txtVarCh4.Enabled = True
                    ElseIf dr.Item("srno") = 5 Then
                        Me.chkVar5.Checked = True
                        Me.txtVarfrm5.Text = dr.Item("fromamount")
                        Me.txtVarTo5.Text = dr.Item("toamount")
                        Me.txtVarCh5.Text = dr.Item("charges")
                        Me.txtVarfrm5.Enabled = True
                        Me.txtVarTo5.Enabled = True
                        Me.txtVarCh5.Enabled = True
                    End If
                ElseIf dr.Item("chargetype") = "Merging" Then
                    Me.chkmergingcharges.Checked = True
                    Me.txtmergingcharges.Enabled = True
                    Me.txtmergingcharges.Text = dr.Item("charges")
                ElseIf dr.Item("chargetype") = "Counting" Then
                    Me.chkcountingcharges.Checked = True
                    Me.txtcountingcharges.Enabled = True
                    Me.txtcountingcharges.Text = dr.Item("charges")
                ElseIf dr.Item("chargetype") = "BCL Fixed" Or dr.Item("chargetype") = "BCL Percentages" Then
                    Me.chkBclCharges.Checked = True
                    Me.txtKM.Text = dr.Item("fromamount")
                    Me.ddlBCLChargeType.Enabled = True
                    Me.ddlBCLChargeType.ClearSelection()
                    Me.ddlBCLChargeType.Items.FindByText(dr.Item("chargetype").ToString().Substring(4)).Selected = True
                    Me.txtBClCharges.Text = dr.Item("charges")
                    Me.txtKM.Enabled = True
                    Me.txtBClCharges.Enabled = True
                ElseIf dr.Item("chargetype") = "KM" Then
                    Me.chkKmCharges.Checked = True
                    Me.txtKmCharges.Text = dr.Item("charges")
                    If (dr.Item("fromamount") = 1) Then
                        Me.rdSingle.Checked = True
                    ElseIf (dr.Item("fromamount") = 2) Then
                        Me.rdRound.Checked = True
                    End If
                    Me.txtKmCharges.Enabled = True
                ElseIf dr.Item("chargetype") = "SPECIAL Fixed" Or dr.Item("chargetype") = "SPECIAL Percentages" Then
                    Me.chkSpecialCharges.Checked = True
                    Me.txtSpecialCharges.Text = dr.Item("charges")
                    Me.ddlSPCharge.Enabled = True
                    Me.ddlSPCharge.ClearSelection()
                    Me.ddlSPCharge.Items.FindByText(dr.Item("chargetype").ToString().Substring(8)).Selected = True
                    Me.txtSpecialCharges.Enabled = True
                End If
            Next

            'Call BindStops(-1, -1, -1, "ADD")

            obj.Dispose()
        End Sub
        Private Sub BindBillCustomer()
            'Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
            'O.OrderBy = "order by billtocustomer"
            'ddlbilltocust.DataSource = O.GetCitCustomer(True)
            'ddlbilltocust.DataBind()

            Dim O As New BrinksArya.BusinessLogicLayer.FixVariableRule
            ddlbilltocust.DataSource = O.GetBillToCustomer()
            ddlbilltocust.DataBind()
            ddlbilltocust.Items.Insert(0, New ListItem("--Select--", 0))
            O.Dispose()
        End Sub

        Private Sub BindBranch()
            Dim o As New BrinksArya.BusinessLogicLayer.Branch
            o.WhereClause = Session("BRANCH_IDS")
            Me.ddlbranch.DataSource = o.Getbranch(True)
            Me.ddlbranch.DataBind()
            o.Dispose()
        End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************
        Sub BindCustomer(ByVal billtocustomerid As Integer, ByVal Mode As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.FixVariableRule
            obj.billtocustomerid = billtocustomerid
            obj.Mode = Mode
            ddlcustname.DataSource = obj.GetCustomer()
            ddlcustname.DataBind()
            ddlcustname.Items.Insert(0, New ListItem("--Select--", 0))
            obj.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Sub SaveRecord()
            Dim obj As New BrinksArya.BusinessLogicLayer.FixVariableRule
            Dim objcoll As New Generic.List(Of BrinksArya.BusinessLogicLayer.FixVariableRule)
            Dim _retValList As New Generic.List(Of Integer)
            Dim retval As Integer


            Try

                custid = ddlcustname.SelectedItem.Value
                billcustid = ddlbilltocust.SelectedItem.Value

                obj.billtocustomerid = billcustid
                obj.customerid = custid
                obj.fromamount = Convert.ToDecimal(txtFrmAmt.Text)
                obj.toamount = Convert.ToDecimal(txtToAmt.Text)
                obj.addedby = Session("userid")
                obj.modifiedby = Session("userid")
                obj.chargetype = "fix"
                obj.branchid = Convert.ToInt32(ddlbranch.SelectedValue)
                obj.charges = Convert.ToDecimal(txtCharges.Text)
                obj.stopid = Me.ddlstop.SelectedItem.Value
                If Request.QueryString("flg") = "1" Then
                    If (Me.chkChargesApp.Checked = True) Then
                        obj.IsApplyToAll = True
                    ElseIf (Me.chkChargesApp.Checked = False) Then
                        obj.IsApplyToAll = False
                    End If
                End If

                ''create table
                Dim Table1 As DataTable

                'create a table named tmptbl
                Table1 = New DataTable("tmptbl")

                Dim Row1, Row2, Row3, Row4, Row5, row6, row7, Row8, Row9, Row10 As DataRow
                'declaring three rows for the table

                Dim FrmAmt As DataColumn = New DataColumn("fromamount")

                FrmAmt.DataType = System.Type.GetType("System.Decimal")
                'adding the column to table
                Table1.Columns.Add(FrmAmt)


                Dim ToAmt As DataColumn = New DataColumn("toamount")
                ToAmt.DataType = System.Type.GetType("System.Decimal")
                'adding the column to table
                Table1.Columns.Add(ToAmt)

                Dim Chg As DataColumn = New DataColumn("charges")
                Chg.DataType = System.Type.GetType("System.Decimal")
                'adding the column to table
                Table1.Columns.Add(Chg)

                Dim srn As DataColumn = New DataColumn("srno")
                Chg.DataType = System.Type.GetType("System.Int32")
                'adding the column to table
                Table1.Columns.Add(srn)

                Dim chargetype As DataColumn = New DataColumn("chargetype")
                chargetype.DataType = System.Type.GetType("System.String")
                'adding the column to table
                Table1.Columns.Add(chargetype)


                Dim isapplytoall As DataColumn = New DataColumn("isapplytoall")
                isapplytoall.DataType = System.Type.GetType("System.Boolean")
                'adding the column to table
                Table1.Columns.Add(isapplytoall)



                If (chkVar1.Checked) Then
                    Me.txtVarfrm1.Enabled = True
                    Me.txtVarTo1.Enabled = True
                    Me.txtVarCh1.Enabled = True
                    If String.IsNullOrEmpty(txtVarfrm1.Text) Then
                        lblmessage.Text = "Please enter From Pickup amount for Variable Rule 1"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo1.Text) Then
                        lblmessage.Text = "Please enter To Pickup amount for Variable Rule 1"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh1.Text) Then
                        lblmessage.Text = "Please enter Charges for Variable Rule 1"
                        Exit Sub
                    ElseIf txtVarfrm1.Text = "0" Then
                        lblmessage.Text = "Please enter from amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo1.Text) Then
                        lblmessage.Text = "Please enter to amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh1.Text) Then
                        lblmessage.Text = "Please enter charges greater than 0."
                        Exit Sub
                    Else
                        Row1 = Table1.NewRow()
                        Row1.Item("fromamount") = Convert.ToDecimal(txtVarfrm1.Text)
                        Row1.Item("toamount") = Convert.ToDecimal(txtVarTo1.Text)
                        Row1.Item("charges") = Convert.ToDecimal(txtVarCh1.Text)
                        Row1.Item("srno") = 1
                        Row1.Item("chargetype") = "Variable"
                        If (Me.chkChargesApp.Checked = True) Then
                            Row1.Item("isapplytoall") = True
                        ElseIf (Me.chkChargesApp.Checked = False) Then
                            Row1.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row1)
                    End If
                End If


                If (chkVar2.Checked) Then
                    Me.txtVarfrm2.Enabled = True
                    Me.txtVarTo2.Enabled = True
                    Me.txtVarCh2.Enabled = True
                    If String.IsNullOrEmpty(txtVarfrm2.Text) Then
                        lblmessage.Text = "Please enter From Pickup amount for Variable Rule 2"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo2.Text) Then
                        lblmessage.Text = "Please enter To Pickup amount for Variable Rule 2"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh2.Text) Then
                        lblmessage.Text = "Please enter Charges for Variable Rule 2"
                        Exit Sub
                    ElseIf txtVarfrm2.Text = "0" Then
                        lblmessage.Text = "Please enter from amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo2.Text) Then
                        lblmessage.Text = "Please enter to amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh2.Text) Then
                        lblmessage.Text = "Please enter charges greater than 0."
                        Exit Sub
                    Else
                        Row2 = Table1.NewRow()
                        Row2.Item("fromamount") = Convert.ToDecimal(txtVarfrm2.Text)
                        Row2.Item("toamount") = Convert.ToDecimal(txtVarTo2.Text)
                        Row2.Item("charges") = Convert.ToDecimal(txtVarCh2.Text)
                        Row2.Item("srno") = 2
                        Row2.Item("chargetype") = "Variable"
                        If (Me.chkChargesApp.Checked = True) Then
                            Row2.Item("isapplytoall") = True
                        ElseIf (Me.chkChargesApp.Checked = False) Then
                            Row2.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row2)
                    End If
                End If
                If (chkVar3.Checked) Then
                    Me.txtVarfrm3.Enabled = True
                    Me.txtVarTo3.Enabled = True
                    Me.txtVarCh3.Enabled = True
                    If String.IsNullOrEmpty(txtVarfrm3.Text) Then
                        lblmessage.Text = "Please enter From Pickup amount for Variable Rule 3"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo3.Text) Then
                        lblmessage.Text = "Please enter To Pickup amount for Variable Rule 3"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh3.Text) Then
                        lblmessage.Text = "Please enter Charges for Variable Rule 3"
                        Exit Sub
                    ElseIf txtVarfrm3.Text = "0" Then
                        lblmessage.Text = "Please enter from amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo3.Text) Then
                        lblmessage.Text = "Please enter to amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh3.Text) Then
                        lblmessage.Text = "Please enter charges greater than 0."
                        Exit Sub
                    Else
                        Row3 = Table1.NewRow()
                        Row3.Item("fromamount") = Convert.ToDecimal(txtVarfrm3.Text)
                        Row3.Item("toamount") = Convert.ToDecimal(txtVarTo3.Text)
                        Row3.Item("charges") = Convert.ToDecimal(txtVarCh3.Text)
                        Row3.Item("srno") = 3
                        Row3.Item("chargetype") = "Variable"
                        If (Me.chkChargesApp.Checked = True) Then
                            Row3.Item("isapplytoall") = True
                        ElseIf (Me.chkChargesApp.Checked = False) Then
                            Row3.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row3)
                    End If
                End If
                If (chkVar4.Checked) Then
                    Me.txtVarfrm4.Enabled = True
                    Me.txtVarTo4.Enabled = True
                    Me.txtVarCh4.Enabled = True
                    If String.IsNullOrEmpty(txtVarfrm4.Text) Then
                        lblmessage.Text = "Please enter From Pickup amount for Variable Rule 4"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo4.Text) Then
                        lblmessage.Text = "Please enter To Pickup amount for Variable Rule 4"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh4.Text) Then
                        lblmessage.Text = "Please enter Charges for Variable Rule 4"
                        Exit Sub
                    ElseIf txtVarfrm4.Text = "0" Then
                        lblmessage.Text = "Please enter from amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo4.Text) Then
                        lblmessage.Text = "Please enter to amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh4.Text) Then
                        lblmessage.Text = "Please enter charges greater than 0."
                        Exit Sub
                    Else
                        Row4 = Table1.NewRow()
                        Row4.Item("fromamount") = Convert.ToDecimal(txtVarfrm4.Text)
                        Row4.Item("toamount") = Convert.ToDecimal(txtVarTo4.Text)
                        Row4.Item("charges") = Convert.ToDecimal(txtVarCh4.Text)
                        Row4.Item("srno") = 4
                        Row4.Item("chargetype") = "Variable"
                        If (Me.chkChargesApp.Checked = True) Then
                            Row4.Item("isapplytoall") = True
                        ElseIf (Me.chkChargesApp.Checked = False) Then
                            Row4.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row4)
                    End If
                End If


                If (chkVar5.Checked) Then
                    Me.txtVarfrm5.Enabled = True
                    Me.txtVarTo5.Enabled = True
                    Me.txtVarCh5.Enabled = True
                    If String.IsNullOrEmpty(txtVarfrm5.Text) Then
                        lblmessage.Text = "Please enter From Pickup amount for Variable Rule 5"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo5.Text) Then
                        lblmessage.Text = "Please enter To Pickup amount for Variable Rule 5"
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh3.Text) Then
                        lblmessage.Text = "Please enter Charges for Variable Rule 5"
                        Exit Sub
                    ElseIf txtVarfrm5.Text = "0" Then
                        lblmessage.Text = "Please enter from amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarTo5.Text) Then
                        lblmessage.Text = "Please enter to amount greater than 0."
                        Exit Sub
                    ElseIf String.IsNullOrEmpty(txtVarCh5.Text) Then
                        lblmessage.Text = "Please enter charges greater than 0."
                        Exit Sub
                    Else
                        Row5 = Table1.NewRow()
                        Row5.Item("fromamount") = Convert.ToDecimal(txtVarfrm5.Text)
                        Row5.Item("toamount") = Convert.ToDecimal(txtVarTo5.Text)
                        Row5.Item("charges") = Convert.ToDecimal(Me.txtVarCh5.Text)
                        Row5.Item("srno") = 5
                        Row5.Item("chargetype") = "Variable"
                        If (Me.chkChargesApp.Checked = True) Then
                            Row5.Item("isapplytoall") = True
                        ElseIf (Me.chkChargesApp.Checked = False) Then
                            Row5.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row5)
                    End If

                End If

                If (Me.chkmergingcharges.Checked) Then
                    Me.txtmergingcharges.Enabled = True
                    If String.IsNullOrEmpty(Me.txtmergingcharges.Text) Then
                        lblmessage.Text = "Please enter per bundle charges."
                        Exit Sub
                    ElseIf Me.txtmergingcharges.Text = "0" Then
                        lblmessage.Text = "Please enter per bundle charges greater than 0."
                        Exit Sub
                    Else
                        row6 = Table1.NewRow()
                        row6.Item("fromamount") = Convert.ToDecimal(0)
                        row6.Item("toamount") = Convert.ToDecimal(0)
                        row6.Item("charges") = Convert.ToDecimal(Me.txtmergingcharges.Text)
                        row6.Item("srno") = 1
                        row6.Item("chargetype") = "Merging"
                        If (Me.chkMergApp.Checked = True) Then
                            row6.Item("isapplytoall") = True
                        ElseIf (Me.chkMergApp.Checked = False) Then
                            row6.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(row6)
                    End If
                End If

                If (Me.chkcountingcharges.Checked) Then
                    Me.txtcountingcharges.Enabled = True
                    If String.IsNullOrEmpty(Me.txtcountingcharges.Text) Then
                        lblmessage.Text = "Please enter counting charges."
                        Exit Sub
                    ElseIf Me.txtcountingcharges.Text = "0" Then
                        lblmessage.Text = "Please enter counting charges greater than 0."
                        Exit Sub
                    Else
                        row7 = Table1.NewRow()
                        row7.Item("fromamount") = Convert.ToDecimal(0)
                        row7.Item("toamount") = Convert.ToDecimal(0)
                        row7.Item("charges") = Convert.ToDecimal(Me.txtcountingcharges.Text)
                        row7.Item("srno") = 1
                        row7.Item("chargetype") = "Counting"
                        If (Me.chkCountingApp.Checked = True) Then
                            row7.Item("isapplytoall") = True
                        ElseIf (Me.chkCountingApp.Checked = False) Then
                            row7.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(row7)
                    End If
                End If

                If Me.chkBclCharges.Checked = True Then
                    Me.txtKM.Enabled = True
                    Me.ddlBCLChargeType.Enabled = True
                    Me.txtBClCharges.Enabled = True
                    If String.IsNullOrEmpty(Me.txtKM.Text) Then
                        lblmessage.Text = "Please enter KM."
                        Exit Sub
                        'ElseIf Me.txtKM.Text = "0" Then
                        '    lblmessage.Text = "Please enter KM greater than 0."
                        '    Exit Sub
                    ElseIf String.IsNullOrEmpty(Me.txtBClCharges.Text) Then
                        lblmessage.Text = "Please enter BCL Charges."
                        Exit Sub
                    ElseIf Me.txtBClCharges.Text = "0" Then
                        lblmessage.Text = "Please enter BCL Charges."
                        Exit Sub
                    ElseIf Me.ddlBCLChargeType.SelectedValue < 1 Then
                        lblmessage.Text = "Please select charge type."
                        Exit Sub
                    ElseIf Me.ddlBCLChargeType.SelectedValue = 2 And Convert.ToDecimal(Me.txtBClCharges.Text) > 100 Then
                        lblmessage.Text = "Please enter BCL charges percentage less than 100."
                        Exit Sub
                    Else
                        Row8 = Table1.NewRow()
                        Row8.Item("fromamount") = Convert.ToDecimal(Me.txtKM.Text)
                        Row8.Item("toamount") = Convert.ToDecimal(0)
                        Row8.Item("charges") = Convert.ToDecimal(Me.txtBClCharges.Text)
                        Row8.Item("srno") = 1
                        Row8.Item("chargetype") = "BCL " & ddlBCLChargeType.SelectedItem.Text
                        If (Me.chkBCLApp.Checked = True) Then
                            Row8.Item("isapplytoall") = True
                        ElseIf (Me.chkBCLApp.Checked = False) Then
                            Row8.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row8)
                    End If
                End If
                If Me.chkKmCharges.Checked = True Then
                    Me.txtKmCharges.Enabled = True
                    If String.IsNullOrEmpty(Me.txtKmCharges.Text) Then
                        lblmessage.Text = "Please enter per KM Charges."
                        Exit Sub
                    ElseIf Me.txtKmCharges.Text = "0" Then
                        lblmessage.Text = "Please enter per KM Charges greater than 0."
                        Exit Sub
                    Else
                        Row9 = Table1.NewRow()
                        Row9.Item("fromamount") = Convert.ToDecimal(IIf(Me.rdSingle.Checked = True, 1, 2))
                        Row9.Item("toamount") = Convert.ToDecimal(0)
                        Row9.Item("charges") = Convert.ToDecimal(Me.txtKmCharges.Text)
                        Row9.Item("srno") = 1
                        Row9.Item("chargetype") = "KM"
                        If (Me.chkKMApp.Checked = True) Then
                            Row9.Item("isapplytoall") = True
                        ElseIf (Me.chkKMApp.Checked = False) Then
                            Row9.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row9)
                    End If
                End If


                If Me.chkSpecialCharges.Checked = True Then
                    Me.ddlSPCharge.Enabled = True
                    Me.txtSpecialCharges.Enabled = True

                    If String.IsNullOrEmpty(Me.txtSpecialCharges.Text) Then
                        lblmessage.Text = "Please enter Special Charges."
                        Exit Sub
                    ElseIf Me.txtSpecialCharges.Text = "0" Then
                        lblmessage.Text = "Please enter Special Charges."
                        Exit Sub
                    ElseIf Me.ddlSPCharge.SelectedValue < 1 Then
                        lblmessage.Text = "Please select charge type."
                        Exit Sub
                    ElseIf Me.ddlSPCharge.SelectedValue = 2 And Convert.ToDecimal(Me.txtSpecialCharges.Text) > 100 Then
                        lblmessage.Text = "Please enter Special charges less than 100."
                        Exit Sub
                    Else
                        Row10 = Table1.NewRow()
                        Row10.Item("fromamount") = Convert.ToDecimal(0)
                        Row10.Item("toamount") = Convert.ToDecimal(0)
                        Row10.Item("charges") = Convert.ToDecimal(Me.txtSpecialCharges.Text)
                        Row10.Item("srno") = 1
                        Row10.Item("chargetype") = "SPECIAL " & Me.ddlSPCharge.SelectedItem.Text

                        If (Me.chkSpecialApp.Checked = True) Then
                            Row10.Item("isapplytoall") = True
                        ElseIf (Me.chkSpecialApp.Checked = False) Then
                            Row10.Item("isapplytoall") = False
                        End If
                        Table1.Rows.Add(Row10)
                    End If
                End If

                If ddlbilltocust.SelectedItem.Value <> 0 And ddlcustname.SelectedItem.Value <> 0 Then
                    If Request.QueryString("flg") = "1" Then
                        retval = obj.SaveRule(obj.customerid, obj.billtocustomerid, obj.branchid, obj.fromamount, obj.toamount, obj.charges, obj.stopid, obj.addedby, obj.IsApplyToAll, Table1)
                        If retval = 1 Then
                            lblmessage.Text = "Rule Saved Successfully........"
                        ElseIf retval = -2 Then
                            lblmessage.Text = "Rule allready exists........"
                        ElseIf retval = -1 Then
                            lblmessage.Text = "Contact Administrator...."
                        End If

                    ElseIf Request.QueryString("flg") = "2" Then
                        retval = obj.EditRule(obj.customerid, obj.billtocustomerid, obj.fromamount, obj.toamount, obj.charges, obj.stopid, obj.modifiedby, obj.IsApplyToAll, Table1)
                        If retval = 1 Then
                            lblmessage.Text = "Rule Modified Successfully........"
                        ElseIf retval = -2 Then
                            lblmessage.Text = "Rule allready exists........"
                        ElseIf retval = -1 Then
                            lblmessage.Text = "Contact Administrator...."
                        End If
                    End If

                    If Me.chkVar1.Checked = True Then
                        Me.txtVarCh1.Enabled = True
                        Me.txtVarfrm1.Enabled = True
                        Me.txtVarTo1.Enabled = True
                    ElseIf Me.chkVar2.Checked = True Then
                        Me.txtVarCh2.Enabled = True
                        Me.txtVarfrm2.Enabled = True
                        Me.txtVarTo2.Enabled = True
                    ElseIf Me.chkVar3.Checked = True Then
                        Me.txtVarCh3.Enabled = True
                        Me.txtVarfrm3.Enabled = True
                        Me.txtVarTo3.Enabled = True
                    ElseIf Me.chkVar4.Checked = True Then
                        Me.txtVarCh4.Enabled = True
                        Me.txtVarfrm4.Enabled = True
                        Me.txtVarTo4.Enabled = True
                    ElseIf Me.chkVar5.Checked = True Then
                        Me.txtVarCh5.Enabled = True
                        Me.txtVarfrm5.Enabled = True
                        Me.txtVarTo5.Enabled = True
                    ElseIf Me.chkmergingcharges.Checked = True Then
                        Me.txtmergingcharges.Enabled = True
                    ElseIf Me.chkcountingcharges.Checked = True Then
                        Me.txtcountingcharges.Enabled = True
                    ElseIf Me.chkBclCharges.Checked = True Then
                        Me.txtKM.Enabled = True
                        Me.ddlBCLChargeType.Enabled = True
                        Me.txtBClCharges.Enabled = True
                    ElseIf Me.chkKmCharges.Checked = True Then
                        Me.txtKmCharges.Enabled = True
                    ElseIf Me.chkSpecialCharges.Checked = True Then
                        Me.ddlSPCharge.Enabled = True
                        Me.txtSpecialCharges.Enabled = True
                    End If
                End If


            Catch er As Exception
                If er.Message.Substring(0, 23) = "Violation of UNIQUE KEY" Then
                    lblmessage.Text = "Record allready exits........"
                Else
                    Call TrapError(er)
                End If
            End Try
        End Sub

        'If Not (String.IsNullOrEmpty(txtFrmAmt.Text) And String.IsNullOrEmpty(txtToAmt.Text) And String.IsNullOrEmpty(txtCharges.Text)) Then
        '    objcoll.Add(New FixVariableRule(custid, billcustid, Convert.ToDecimal(txtFrmAmt.Text), Convert.ToDecimal(txtToAmt.Text), Convert.ToDecimal(txtCharges.Text), "Fix", Convert.ToInt32(Session("userid"))))
        'End If




        Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
            SaveRecord()
        End Sub



        Sub RegistercloseScript()

            btnclose.Attributes.Add("onclick", "cancelme('FRMLFixList.aspx');")

        End Sub

        Protected Sub ddlbilltocust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbilltocust.SelectedIndexChanged
            Call BindCustomer(Me.ddlbilltocust.SelectedItem.Value, IIf(Request.QueryString("flg") = 1, "ADD", "EDIT"))
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            If Request.QueryString("flg") = "1" Then
                Call BindStops(Me.ddlbranch.SelectedItem.Value, Me.ddlbilltocust.SelectedItem.Value, Me.ddlcustname.SelectedItem.Value, "ADD")
            ElseIf Request.QueryString("flg") = "2" Then
                Call BindStops(Me.ddlbranch.SelectedItem.Value, Me.ddlbilltocust.SelectedItem.Value, Me.ddlcustname.SelectedItem.Value, "EDIT")
            End If

        End Sub

        Private Sub BindStops(ByVal branchid As Integer, ByVal billtocustomerid As Integer, ByVal customerid As Integer, ByVal mode As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.FixVariableRule
            'obj.WhereClause = " where billtocustomerid = " & billtocustomerid & " and customerid=" & customerid & " and branchid=" & branchid
            'obj.OrderBy = " order by stopname"
            obj.billtocustomerid = billtocustomerid
            obj.customerid = customerid
            obj.branchid = branchid
            obj.Mode = mode
            Me.ddlstop.DataSource = obj.GetStop()
            Me.ddlstop.DataBind()
            Me.ddlstop.Items.Insert(0, New ListItem("--Select--", 0))
            obj.Dispose()
        End Sub
    End Class
End Namespace