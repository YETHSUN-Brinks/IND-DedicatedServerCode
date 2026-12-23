Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Namespace BASS
    Partial Class management_UserStatus_editbranchemp
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dval As Integer

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            '"Edit RSP/NickName Allocation"
            Dim objauthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Try


                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                'Editflg = 1
                If Not Page.IsPostBack Then
                 
                    objauthorize.PageName = "branchemprsp.aspx"
                    objauthorize.UserName = Session("UserName")
                    objauthorize.GroupId = Session("GroupId")
                    RetValue = objauthorize.GetPermission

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
                                    'lbltitle.Text = "You are adding Branch Employee Detail"
                                    'Me.ddlemp.AutoPostBack = False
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

                'If viewflag = False Then Server.Transfer("../../Blankpage.aspx")

            End Try
        End Sub
        Public Sub BindEmp(ByVal branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            If Request.QueryString("flg") = 1 Then
                objemp.WhereClause = " where branchid=" & branchid & " and employeeid not in (select distinct employeeid from t_empdetail)"
            ElseIf Request.QueryString("flg") = 2 Then
                objemp.WhereClause = " where branchid=" & branchid & " and employeeid in (select distinct employeeid from t_empdetail)"
            End If

            ddlemp.DataSource = objemp.Getbranchemployees(True)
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


            itm = obj.GetV_EmpDetail(False)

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
                txttkidmh.Visible = True
                Me.lbltkmh.Visible = True
                txtrsp1.Text = itm(0).rsp1
                txttkidmh.Text = itm(0).tkidmh
            Else
                cbmhlock.Checked = False
                txtrsp1.Visible = False
                txttkidmh.Visible = False
                Me.lbltkmh.Visible = False
            End If

            If itm(0).issnglock = True Then
                cbsnglock.Checked = True
                txtsnglock.Visible = True
                txttouchkey.Visible = True
                lbltouchkey.Visible = True
                txtsnglock.Text = itm(0).snglockno
                txttouchkey.Text = itm(0).tkid

            Else
                cbsnglock.Checked = False
                txtsnglock.Visible = False
                txttouchkey.Visible = False
            End If

            If itm(0).manual = True Then
                Me.cbfixedCheckbox2.Checked = True
                txtmanuallock.Text = itm(0).manuallockno
            Else
                Me.cbfixedCheckbox2.Checked = False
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
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub
        'Public Sub bindcombo()

        '    Dim Objcombo As New BASS.BrinksArya.BusinessLogicLayer.comboaaccess
        '    ddlcombo.DataSource = Objcombo.Getcombo(True)
        '    ddlcombo.DataBind()
        '    Objcombo.Dispose()

        'End Sub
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
            ' Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        'Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
        '    Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
        '    Server.Transfer(ERROR_PAGE)
        'End Sub 'TrapError

        ''*****************************************************************************
        ''rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        ''*****************************************************************************
        'Private Sub TrapError(ByVal ErrorMessage As String)
        '    Session("Message") = ErrorMessage
        '    Server.Transfer(ERROR_PAGE)
        'End Sub 'TrapError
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
                    objemprsp.rsp1 = txtrsp1.Text
                    objemprsp.tkidmh = txttkidmh.Text
                Else
                    rqvrsp1.Enabled = False
                    txttkidmh.Enabled = False
                    objemprsp.ismhlock = "0"

                End If


                If cbsnglock.Checked = True Then
                    objemprsp.issnglock = "1"
                    objemprsp.snglockno = txtsnglock.Text
                    objemprsp.tkid = txttouchkey.Text

                Else
                    rfvsng.Enabled = False
                    txttkidmh.Enabled = False
                    objemprsp.issnglock = "0"
                End If


                If cbfixedCheckbox2.Checked = True Then
                    objemprsp.manual = "1"
                    objemprsp.manuallockno = txtmanuallock.Text
                Else
                    rfvmanual.Enabled = False
                    objemprsp.manual = "0"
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
                    Me.txtrsp1.Visible = True
                    Me.txttkidmh.Visible = True
                    Me.lbltkmh.Visible = True
                Else
                    Me.txtrsp1.Visible = False
                    Me.txttkidmh.Visible = False
                    Me.lbltkmh.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub cbsnglock_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbsnglock.CheckedChanged
            Try
                If cbsnglock.Checked = True Then
                    Me.txtsnglock.Visible = True
                    Me.txttouchkey.Visible = True
                    Me.lbltouchkey.Visible = True
                Else
                    Me.txtsnglock.Visible = False
                    Me.txttouchkey.Visible = False
                    Me.lbltouchkey.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub cbfixedCheckbox2_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbfixedCheckbox2.CheckedChanged
            Try
                If cbfixedCheckbox2.Checked = True Then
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
            Me.txtrsp1.Visible = False
            Me.txttkidmh.Visible = False
            Me.txtsnglock.Visible = False
            Me.txttouchkey.Visible = False
            Me.txtmanuallock.Visible = False
            Me.lbltouchkey.Visible = False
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
            txtsnglock.Visible = True
            txtsnglock.Text = ""
            txttouchkey.Visible = True
            txttouchkey.Text = ""
            lbltouchkey.Visible = True
            txtsnglock.Text = ""
            txttouchkey.Text = ""
            Me.cbfixedCheckbox2.Checked = False
            txtmanuallock.Text = ""
            txtquestion.Text = ""
            txtanswer.Text = ""
            txtremarks.Text = ""
            Me.txtnick.Text = ""
        End Sub
    End Class


End Namespace
