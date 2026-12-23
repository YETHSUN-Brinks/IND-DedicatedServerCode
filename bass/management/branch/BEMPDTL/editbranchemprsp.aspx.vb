Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editbranchemprsp
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtfname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtemployeecode As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbno As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcombo As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtemployeelname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtemployeefname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbverbal As System.Web.UI.WebControls.RadioButtonList
        Protected WithEvents rfvfname As System.Web.UI.WebControls.RequiredFieldValidator

        Protected WithEvents Rngddlcombo As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rngddlstatus As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents txtpersonalno As System.Web.UI.WebControls.TextBox
        Protected WithEvents dvTab0 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents dvTab1 As System.Web.UI.HtmlControls.HtmlGenericControl


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region


        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Master.Page.Title = "Edit RSP/NickName Allocation"

            Try

                ddlbranch.Focus()
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                'Editflg = 1
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("branchemprsp.aspx")

                    If RetValue <= 0 Then
                        viewflag = False

                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'If Editflg = 1 Or Editflg = 3 Then
                            If (RetValue And 2) / 2 Then
                                ' Adding new record
                                lbSave.Attributes.Add("onclick", "return checkalllock();")
                                lbsubmit.Attributes.Add("onclick", "return checkalllock();")
                                If Request.QueryString("flg") = 3 Then
                                    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                                    str1 = str.Substring(3)
                                End If
                                RegisterCloseScript()
                                If Editflg = "1" Or Editflg = "3" Then
                                    lbltitle.Text = "You are adding Branch Employee Detail"
                                    Me.ddlemp.AutoPostBack = False
                                    Call bindbranch()
                                    ddlbranch.ClearSelection()
                                    'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                    If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                        ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                    End If
                                    Call BindEmp(ddlbranch.SelectedItem.Value)

                                    Me.txtrsp1.Visible = False
                                    Me.txttkidmh.Visible = False
                                    Me.txtsnglock.Visible = False
                                    Me.txttouchkey.Visible = False
                                    Me.txtmanuallock.Visible = False
                                    Me.txtpertolock.Visible = False
                                    Me.lblemployeepin.Visible = False

                                    'cbmhlock.Attributes.Add("onClick", "getCheckValue();")
                                    ' Call bindcombo()
                                ElseIf Editflg = "2" Then

                                    lbltitle.Text = "You are modifying Branch Employee Detail "
                                    txtmodifiedby.Text = Session("UserName")
                                    txtmodifiedon.Text = CREATED_DATETIME
                                    Call bindbranch()
                                    ddlbranch.ClearSelection()


                                    ddlbranch.Items.FindByValue(Request.QueryString("branchid")).Selected = True
                                    Call BindEmp(ddlbranch.SelectedItem.Value)
                                    Call GetValues(Nothing)
                                    viewflag = True
                                Else
                                    viewflag = False
                                End If
                            Else
                                viewflag = True
                            End If

                        End If
                        txtmodifiedon.Text = Now
                    End If

                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewflag = False Then Server.Transfer("../../../Blankpage.aspx")

            End Try
        End Sub
        Public Sub BindEmp(ByVal branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.OrderBy = " order by fname" ' added by vijay on 27-sep-10
            If Request.QueryString("flg") = 1 Then
                objemp.WhereClause = " where branchid=" & branchid & " and employeeid not in (select distinct employeeid from t_empdetail)"
            ElseIf Request.QueryString("flg") = 2 Then
                objemp.WhereClause = " where branchid=" & branchid & " and employeeid in (select distinct employeeid from t_empdetail)"
            End If

            ddlemp.DataSource = objemp.GetBranchEmpAtmOff(True)
            ddlemp.DataBind()

            objemp.Dispose()

        End Sub
        Private Sub GetValues(ByVal EmpId As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.EmpDtl
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.EmpDetailcollection

            'obj.WhereClause = " where empdetlid = " & Request.QueryString("id")

            'Modified By Chetan 08-May-2007
            If EmpId = Nothing Then
                obj.WhereClause = " where empdetlid = " & Request.QueryString("id")
            Else
                obj.WhereClause = " where employeeid = " & EmpId
            End If
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


            'itm = obj.GetV_EmpDetail(False)
            itm = obj.GetV_EmpDetailnew(False)

            If Not ddlemp.Items.FindByValue(itm(0).employeeid) Is Nothing Then
                ddlemp.Items.FindByValue(itm(0).employeeid).Selected = True
            End If
            ddlbranch.ClearSelection()
            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If

            txtnick.Text = itm(0).nickname

            If itm(0).ismhlock = True Then
                cbmhlock.Checked = True
                txtrsp1.Visible = True
                txtrsp1.Text = itm(0).rsp1


                If itm(0).istkidmh = True Then
                    cbmhtouchkey.Visible = True
                    cbmhtouchkey.Checked = True
                    txttkidmh.Visible = True
                    Me.lbltkmh.Visible = True
                    txttkidmh.Enabled = True
                    txttkidmh.Text = itm(0).tkidmh
                Else
                    cbmhtouchkey.Visible = True
                    txttkidmh.Visible = True
                    Me.lbltkmh.Visible = True
                    txttkidmh.Enabled = False
                End If
            Else
                cbmhlock.Checked = False
                txtrsp1.Visible = False
                cbmhtouchkey.Checked = False
                txttkidmh.Visible = False
            End If


            If itm(0).issnglock = True Then
                cbsnglock.Checked = True
                txtsnglock.Visible = True
                txtsnglock.Text = itm(0).snglockno

                If itm(0).istkidsng = True Then
                    cbsngtouchkey.Visible = True
                    cbsngtouchkey.Checked = True
                    txttouchkey.Visible = True
                    lbltouchkey.Visible = True
                    txttouchkey.Enabled = True
                    txttouchkey.Text = itm(0).tkid

                    cbsngemppin.Visible = True
                    cbsngemppin.Checked = True
                    txtsngemployeepin.Visible = True
                    lblsngemployeepin.Visible = True
                    txtsngemployeepin.Enabled = True
                    txtsngemployeepin.Text = itm(0).sng_emp_pin
                    'cbsngemppin.Visible = True
                    'cbsngemppin.Checked = True
                    'txtsngemployeepin.Visible = True
                    'lblsngemployeepin.Visible = True
                    'txtsngemployeepin.Enabled = True
                    'txtsngemployeepin.Text = itm(0).sng_emp_pin
                Else
                    cbsngtouchkey.Visible = True
                    txttouchkey.Visible = True
                    lbltouchkey.Visible = True
                    txttouchkey.Enabled = True

                    cbsngemppin.Visible = True
                    cbsngemppin.Visible = False
                    txtsngemployeepin.Visible = True
                    txtsngemployeepin.Enabled = True

                    'cbsngemppin.Visible = True
                    'cbsngemppin.Checked = False
                    'txtsngemployeepin.Visible = True
                    'lblsngemployeepin.Visible = True
                End If


                'If itm(0).isemplyeepinsng = True Then

                '    cbsngemppin.Visible = True
                '    cbsngemppin.Checked = True
                '    txtsngemployeepin.Visible = True
                '    lblsngemployeepin.Visible = True
                '    txtsngemployeepin.Enabled = True
                '    txtsngemployeepin.Text = itm(0).sng_emp_pin
                'Else

                '    cbsngemppin.Visible = True
                '    cbsngemppin.Visible = False
                '    txtsngemployeepin.Visible = True
                '    txtsngemployeepin.Enabled = False

                'End If

            Else
                cbsnglock.Checked = False
                txtsnglock.Visible = False
                cbsngtouchkey.Visible = False
                lbltouchkey.Visible = False
                txttouchkey.Visible = False
                txtsngemployeepin.Visible = False
                lblsngemployeepin.Visible = False

            End If

              If itm(0).ispertolock = True Then
                chkpertolock.Checked = True
                txtpertolock.Visible = True
                txtpertolock.Text = itm(0).pertolock


                cbpertochkey.Visible = True
                cbpertochkey.Checked = True
                    cbpertochkey.Enabled = True
                    txtpertotouchkey.Visible = True
                    lbltouchkeyperto.Visible = True
                    lblemployeepin.Visible = True
                    txtpertoempyeepin.Visible = True
                    txtpertotouchkey.Enabled = True
                    txtpertotouchkey.Text = itm(0).tkidperto
                    cbempin.Visible = True
                    txtpertoempyeepin.Enabled = True
                    txtpertoempyeepin.Text = itm(0).perto_emp_pin
                    cbempin.Visible = True
                    cbempin.Checked = True
                    lblemployeepin.Visible = True
                    txtpertoempyeepin.Visible = True
                    txtpertoempyeepin.Enabled = True
                    txtpertoempyeepin.Text = itm(0).perto_emp_pin

            Else
                txtpertolock.Visible = False
                cbpertochkey.Checked = False
                txtpertotouchkey.Visible = False
                cbpertochkey.Visible = False
                cbempin.Visible = False
                lbltouchkeyperto.Visible = False
                lblemployeepin.Visible = False
                txtpertoempyeepin.Visible = False
                txtpertolock.Visible = False
            End If



            If itm(0).manual = True Then
                cbfixedCheckbox2.Visible = True
                Me.cbfixedCheckbox2.Checked = True
                txtmanuallock.Visible = True
                txtmanuallock.Text = itm(0).manuallockno
            Else
                Me.cbfixedCheckbox2.Checked = False
                txtmanuallock.Visible = False
            End If

            If itm(0).isbackupkey = True Then
                Me.cbisbackup.Checked = True
            Else
                Me.cbisbackup.Checked = False
            End If
            txtquestion.Text = itm(0).question
            txtanswer.Text = itm(0).answer
            txtremarks.Text = itm(0).remarks

            obj.Dispose()
            itm = Nothing

        End Sub
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub
        Public Sub bindcombo()

            Dim Objcombo As New BASS.BrinksArya.BusinessLogicLayer.comboaaccess
            ddlcombo.DataSource = Objcombo.Getcombo(True)
            ddlcombo.DataBind()
            Objcombo.Dispose()

        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            dval = -1
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer(ERROR_PAGE)
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer(ERROR_PAGE)
        End Sub 'TrapError
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)

            Dim objemprsp As New BrinksArya.BusinessLogicLayer.EmpDtl
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
               
                objemprsp.empdetlid = Request.QueryString("id")

                objemprsp.employeeid = ddlemp.SelectedItem.Value
                objemprsp.nickname = txtnick.Text

                If cbmhlock.Checked = True Then
                    objemprsp.ismhlock = "1"

                    If txtrsp1.Text.Trim().Length > 0 Then
                        objemprsp.rsp1 = txtrsp1.Text
                    Else
                        Dim jscript As String = ""
                        jscript = "<script language=JavaScript>alert('Please Enter MH LOCK RSP For Employee')</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If


                    If cbmhtouchkey.Checked = True Then
                        objemprsp.istkidmh = "1"
                        If txttkidmh.Text.Trim().Length > 0 Then
                            objemprsp.tkidmh = txttkidmh.Text
                        Else
                            'rfvtouchkey.Enabled=True
                            Dim jscript As String = ""
                            jscript = "<script language=JavaScript>alert('Please Enter MH touch key ID')</script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        End If
                    Else
                        objemprsp.istkidmh = "0"
                        objemprsp.tkidmh = ""
                    End If
                Else
                    ' rqvrsp1.Enabled = False changes done by kiran 28/05/2018
                    txttkidmh.Enabled = False
                    objemprsp.ismhlock = "0"
                    txtrsp1.Text = ""
                    objemprsp.istkidmh = "0"
                    txttkidmh.Text = ""
                End If


                If cbsnglock.Checked = True Then
                    objemprsp.issnglock = "1"


                    If txtsnglock.Text.Trim().Length > 0 Then
                        objemprsp.snglockno = txtsnglock.Text
                    Else
                        Dim jscript As String = ""
                        jscript = "<script language=JavaScript>alert('Please Enter SNG LOCK RSP For Employee')</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If
                    If cbsngtouchkey.Checked = True Then
                        objemprsp.istkidsng = "1"
                        If txttouchkey.Text.Trim().Length > 0 Then
                            objemprsp.tkid = txttouchkey.Text
                        Else
                            ' rfvtouchkey.Enabled = True
                            Dim jscript As String = ""
                            jscript = "<script language=JavaScript>alert('Please Enter SNG touch key ID')</script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        End If
                    Else
                        objemprsp.istkidsng = "0"
                        objemprsp.tkid = ""
                    End If
                    If cbsngemppin.Checked = True Then
                        objemprsp.isemplyeepinsng = "1"
                        If txtsngemployeepin.Text.Trim().Length > 0 Then
                            objemprsp.sng_emp_pin = txtsngemployeepin.Text
                        Else
                            ' rfvtouchkey.Enabled = True
                            Dim jscript As String = ""
                            jscript = "<script language=JavaScript>alert('Please Enter SNG Employee PIN NO')</script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        End If
                    Else
                        objemprsp.isemplyeepinsng = "0"
                        objemprsp.sng_emp_pin = ""
                    End If
                Else
                    ' rfvsng.Enabled = False changes done by kiran
                    ' rfvtouchkey.Enabled = False    'changes done by kiran
                    txttkidmh.Enabled = False
                    objemprsp.issnglock = "0"
                    objemprsp.tkid = ""
                    objemprsp.tkidmh = ""

                    txtsnglock.Text = ""
                    objemprsp.istkidsng = "0"
                    txttouchkey.Text = ""
                    objemprsp.isemplyeepin = "0"
                    objemprsp.isemplyeepinsng = "0"
                    txttouchkey.Text = ""
                    txtsngemployeepin.Text = ""

                End If


                If chkpertolock.Checked = True Then  'javed
                    objemprsp.ispertolock = "1"

                    If txtpertolock.Text.Trim().Length > 0 Then
                        objemprsp.pertolock = txtpertolock.Text
                    Else
                        Dim jscript As String = ""
                        jscript = "<script language=JavaScript>alert('Please Enter PERTO LOCK RSP For Employee')</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If
                    If cbpertochkey.Checked = True Then
                        objemprsp.istkidperto = "1"
                        If txtpertotouchkey.Text.Trim().Length > 0 Then
                            objemprsp.tkidperto = txtpertotouchkey.Text
                        Else
                            ' rfvtouchkey.Enabled = True
                            Dim jscript As String = ""
                            jscript = "<script language=JavaScript>alert('Please Enter PERTO touch key ID')</script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        End If
                    Else
                        objemprsp.istkidperto = "0"
                        objemprsp.tkidperto = ""
                    End If
                    If cbempin.Checked = True Then
                        objemprsp.isemplyeepin = "1"
                        If txtpertoempyeepin.Text.Trim().Length > 0 Then
                            objemprsp.perto_emp_pin = txtpertoempyeepin.Text
                        Else
                            ' rfvtouchkey.Enabled = True
                            Dim jscript As String = ""
                            jscript = "<script language=JavaScript>alert('Please Enter PERTO Employee Pin No.')</script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        End If
                    Else
                        objemprsp.isemplyeepin = "0"
                        objemprsp.perto_emp_pin = ""
                    End If
                Else
                    ' rfvsng.Enabled = False changes done by kiran
                    ' rfvtouchkey.Enabled = False    'changes done by kiran
                    txttkidmh.Enabled = False
                    objemprsp.ispertolock = "0"
                    txtpertolock.Text = ""
                    objemprsp.istkidperto = "0"
                    txtpertotouchkey.Text = ""
                    objemprsp.isemplyeepin = "0"
                    txtpertoempyeepin.Text = ""
                End If

                If cbfixedCheckbox2.Checked = True Then
                    objemprsp.manual = "1"

                    If txtmanuallock.Text.Trim().Length > 0 Then
                        objemprsp.manuallockno = txtmanuallock.Text
                    Else
                        Dim jscript As String = ""
                        jscript = "<script language=JavaScript>alert('Please Enter the Manual lock RSP For Employee')</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If


                Else
                    'rfvmanual.Enabled = False changes done by kiran 28/05/2018
                    objemprsp.manual = "0"
                    txtmanuallock.Text = ""
                End If

                If cbisbackup.Checked = True Then
                    objemprsp.IsBackUpKey = "1"
                Else
                    objemprsp.IsBackUpKey = "0"
                End If

                objemprsp.question = txtquestion.Text
                objemprsp.answer = txtanswer.Text
                objemprsp.remarks = txtremarks.Text
                objemprsp.addedby = Session("UserID")
                If objcommon.ValidateControl(Page.Validators) = True Then
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = objemprsp.Save
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            'If VReturn = True Then
                            '    Server.Transfer("branchemprsp.aspx")
                            'End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = objemprsp.Edit
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("branchemprsp.aspx")
                            'End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(Request.QueryString("su"))
                        Else
                            Server.Transfer("branchemprsp.aspx")
                        End If
                    End If
                End If
                objemprsp.Dispose()
                objcommon.Dispose()
            End Try

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub cbmhlock_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbmhlock.CheckedChanged
            Try
                If cbmhlock.Checked = True Then
                    Me.txtrsp1.Focus()
                    Me.txtrsp1.Visible = True
                    Me.txttkidmh.Visible = True
                    Me.lbltkmh.Visible = True
                    Me.cbmhtouchkey.Visible = True
                Else
                    Me.txtrsp1.Visible = False
                    Me.txttkidmh.Visible = False
                    Me.lbltkmh.Visible = False
                    Me.cbmhtouchkey.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub cbsnglock_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbsnglock.CheckedChanged
            Try
                If cbsnglock.Checked = True Then
                    Me.txttouchkey.Focus()
                    Me.txtsnglock.Visible = True
                    Me.txttouchkey.Visible = True
                    Me.lbltouchkey.Visible = True
                    Me.cbsngtouchkey.Visible = True
                    Me.cbsngtouchkey.Visible = True
                    Me.txtsngemployeepin.Visible = True
                    Me.txtsngemployeepin.Enabled = True
                    Me.lblsngemployeepin.Visible = True
                    Me.cbsngemppin.Visible = True

                Else
                    Me.txtsnglock.Visible = False
                    Me.txttouchkey.Visible = False
                    Me.lbltouchkey.Visible = False
                    Me.cbsngtouchkey.Visible = False
                    Me.cbsngtouchkey.Visible = False
                    Me.lblemployeepin.Visible = False
                    Me.txtsngemployeepin.Visible = False
                    Me.txtsngemployeepin.Enabled = False
                    Me.cbsngemppin.Visible = False
                    Me.lblsngemployeepin.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub chkpertolock_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkpertolock.CheckedChanged
            Try
                If chkpertolock.Checked = True Then
                    Me.txtpertotouchkey.Focus()
                    Me.txtpertolock.Visible = True
                    Me.txtpertotouchkey.Visible = True
                    Me.lbltouchkeyperto.Visible = True
                    Me.cbpertochkey.Visible = True
                    Me.cbempin.Visible = True
                    Me.lblemployeepin.Visible = True
                    Me.txtpertoempyeepin.Visible = True
                    Me.txtpertoempyeepin.Enabled = True
                    Me.txtpertotouchkey.Enabled = True
                    Me.lbltouchkeyperto.Visible = True

                Else
                    Me.txtpertolock.Visible = False
                    Me.txtpertotouchkey.Visible = False
                    Me.lbltouchkeyperto.Visible = False
                    Me.cbpertochkey.Visible = False
                    Me.cbempin.Visible = False
                    Me.lblemployeepin.Visible = False
                    Me.txtpertoempyeepin.Visible = False
                    Me.txtpertoempyeepin.Enabled = False
                    Me.txtpertotouchkey.Enabled = False
                    Me.lblemployeepin.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Protected Sub cbmhtouchkey_CheckedChanged(sender As Object, e As EventArgs) Handles cbmhtouchkey.CheckedChanged
            Try

                If cbmhtouchkey.Checked = True Then
                    Me.txttkidmh.Focus()
                    Me.txttkidmh.Enabled = True
                Else
                    Me.txttkidmh.Enabled = False
                    Me.txttkidmh.Text = ""
                End If

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Protected Sub cbsngtouchkey_CheckedChanged(sender As Object, e As EventArgs) Handles cbsngtouchkey.CheckedChanged
            Try
                If cbsngtouchkey.Checked = True Then
                    Me.txttouchkey.Focus()
                    Me.txttouchkey.Enabled = True
                Else
                    Me.txttouchkey.Enabled = False
                    Me.txttouchkey.Text = ""
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub














        Private Sub cbfixedCheckbox2_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbfixedCheckbox2.CheckedChanged
            Try
                If cbfixedCheckbox2.Checked = True Then
                    Me.txtmanuallock.Focus()
                    txtmanuallock.Visible = True
                Else
                    txtmanuallock.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Sub RegisterCloseScript()

            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('branchemprsp.aspx');")
            End If
        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e)
            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub
        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call ClearValue()
            'Me.txtrsp1.Visible = False
            'Me.txttkidmh.Visible = False
            'Me.txtsnglock.Visible = False
            'Me.txttouchkey.Visible = False
            'Me.txtmanuallock.Visible = False
            'Me.lbltouchkey.Visible = False
            Call BindEmp(ddlbranch.SelectedItem.Value)
        End Sub
        Protected Sub ddlemp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlemp.SelectedIndexChanged
            If Request.QueryString("flg") = 2 Then
                If Me.ddlemp.SelectedItem.Value <> 0 Then
                    Call GetValues(Me.ddlemp.SelectedItem.Value)
                Else
                    Call ClearValue()
                End If
            End If
        End Sub
        Sub ClearValue()
            cbmhlock.Checked = False
            txtrsp1.Visible = True
            txttkidmh.Visible = True
            txtrsp1.Text = ""
            txttkidmh.Text = ""
            cbsnglock.Checked = False
            txtsnglock.Visible = False
            txtsnglock.Text = ""
            txttouchkey.Visible = False
            txttouchkey.Text = ""
            lbltouchkey.Visible = False
            txtsnglock.Text = ""
            txttouchkey.Text = ""
            Me.cbfixedCheckbox2.Checked = False
            txtmanuallock.Text = ""
            txtquestion.Text = ""
            txtanswer.Text = ""
            txtremarks.Text = ""
            Me.txtnick.Text = ""
            cbmhtouchkey.Visible = False
            lbltkmh.Visible = False

        End Sub

    End Class

End Namespace
