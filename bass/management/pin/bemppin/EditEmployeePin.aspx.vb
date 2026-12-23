'*******************************************************************
'Created By     : VishalSingh
'Created On     : 10/25/2005
'Modified By    : VishalSingh
'Modified On    : 10/25/2005
'Path           : /masters/editemployeepin.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editemployeepin.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Namespace BASS
    Public Class Editemployeepin
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        Protected WithEvents rfvfnameaccess As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtmhPin As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtsngPin As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtmanualPin As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchpin As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtfnamepin As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtCountryname As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents btngeneratemhpin As System.Web.UI.WebControls.Button
        Protected WithEvents btngeneratesngpin As System.Web.UI.WebControls.Button
        Protected WithEvents btngeneratemanpin As System.Web.UI.WebControls.Button

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit Employee Pin Allocation"
            Try
                ddlBranch.Focus()

                Me.lbsubmit.Attributes.Add("onclick", "return pincheck();")
                Me.ddllock.Attributes.Add("onchange", "return mhcheck();")
                'Me.btngenerate.Attributes.Add("onclick", "return mhcheck();")
                Me.txtpin1.Attributes.Add("onkeypress", ONLY_INTEGER)
                Me.txtpin2.Attributes.Add("onkeypress", ONLY_INTEGER)
                Me.txtpin3.Attributes.Add("onkeypress", ONLY_INTEGER)
                Me.txtpin4.Attributes.Add("onkeypress", ONLY_INTEGER)
                Me.txtpin5.Attributes.Add("onkeypress", ONLY_INTEGER)

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then

                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("EmployeePin.aspx")
                    'txtpin5.Style.Add("display", "none")
                    'lblpin5.Style.Add("display", "none")

                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        ddlBranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlfname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Call bindbranch()
                        ddlBranch.ClearSelection()
                        ' ddlBranch.Items.FindByValue(Session("branchid")).Selected = True
                        If Not Me.ddlBranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlBranch.Items.FindByValue(Session("branchid")).Selected = True
                        End If
                        Call bindemployee()
                        Call BindLockType()
                        If Editflg = 1 Or Request.QueryString("flg") = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Employee Pin Information"
                                txtkeypad.Text = "0"
                                txtmodifiedby.Text = Session("UserName")
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Employee Pin Information"
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call GetValues()
                                Me.ddlBranch.Enabled = False
                                Me.ddllock.Enabled = False
                                Me.ddlfname.Enabled = False
                                Me.txtpin1.Enabled = False
                                Me.txtpin2.Enabled = False
                                Me.txtpin3.Enabled = False
                                Me.txtpin4.Enabled = False
                                Me.txtpin5.Enabled = False
                                Me.txtremarks.Enabled = False
                                txtkeypad.Enabled = False
                                Me.lbsubmit.Disabled = True
                                lbSave.Disabled = True

                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewflag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub BindLockType()
            Dim lock As New BrinksArya.BusinessLogicLayer.lock
            ddllock.DataSource = lock.GetT_LockType(True)
            ddllock.DataBind()
            lock.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('employeepin.aspx');")
            End If
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlBranch.DataSource = Objbranch.Getbranch(True)
            ddlBranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindemployee()

            Dim Objemployee As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim strQuery As New StringBuilder
            If Convert.ToInt32(ddlBranch.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlBranch.SelectedValue.ToString)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlBranch.SelectedValue.ToString))
            Else
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & -1) Else strQuery.Append(" and branchid =" & -1)
            End If
            Objemployee.WhereClause = strQuery.ToString
            ddlfname.ClearSelection()
            'ddlfname.DataSource = Objemployee.GetBranchEmpAtmOff(True)
            ddlfname.DataSource = Objemployee.GetBranchEmpAtmOffnew(True)
            ddlfname.DataBind()
            ddlfname.Dispose()
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.EmployeePin
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.EmployeePinCollection

            obj.WhereClause = " where pinid = " & Request.QueryString("id")
            itm = obj.GetEmployeePin(False)

            'txtfnamepin.Text = itm(0).fnamePin
            If ddlBranch.Items.Count > 1 Then ddlBranch.SelectedValue = itm(0).branchid
            bindemployee()
            If ddlfname.Items.Count > 1 Then ddlfname.SelectedValue = itm(0).employeeid

            'txtmhPin.Text = itm(0).mhpin
            'txtsngPin.Text = itm(0).sngpin
            'txtmanualPin.Text = itm(0).manualpin
            ddllock.Items.FindByValue(itm(0).LockId).Selected = True
            txtpin1.Text = itm(0).pin1
            txtpin2.Text = itm(0).pin2
            txtpin3.Text = itm(0).pin3
            txtpin4.Text = itm(0).pin4
            txtpin5.Text = itm(0).pin5
            txtkeypad.Text = itm(0).keypad
            txtremarks.Text = itm(0).remarks

            obj.Dispose()
            itm = Nothing
            
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objemployeepin As New BrinksArya.BusinessLogicLayer.EmployeePin

            Try
                If Page.IsValid = True Then
                    Objemployeepin.employeeid = ddlfname.SelectedValue.ToString
                    Objemployeepin.pinid = Request.QueryString("id")
                    Objemployeepin.LockId = ddllock.SelectedValue
                    Objemployeepin.Pin1 = txtpin1.Text
                    Objemployeepin.Pin2 = txtpin2.Text
                    Objemployeepin.Pin3 = txtpin3.Text

                    If ddllock.SelectedValue = 2 Then
                        Objemployeepin.Pin4 = 0
                    Else
                        Objemployeepin.Pin4 = txtpin4.Text
                    End If

                    If ddllock.SelectedValue = 4 Then
                        Objemployeepin.Pin5 = txtpin5.Text
                    Else
                        Objemployeepin.Pin5 = 0
                    End If

                    Objemployeepin.Keypad = txtkeypad.Text
                    Objemployeepin.remarks = txtremarks.Text
                    Objemployeepin.AddedBy = Session("UserId")
                    Objemployeepin.ModifiedBy = Session("UserId")

                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Objemployeepin.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objemployeepin.Edit()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        Objemployeepin.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("EmployeePin.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBranch.SelectedIndexChanged
            bindemployee()
        End Sub

        Private Sub btngeneratemanpin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btngeneratemanpin.Click

            Me.txtmanualPin.Text = Int(9 * Rnd()) & Int(2 * Rnd()) & Int(3 * Rnd()) & Int(4 * Rnd()) & Int(5 * Rnd()) & Int(6 * Rnd()) & Int(7 * Rnd()) & Int(8 * Rnd())
        End Sub

        Private Sub btngeneratesngpin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btngeneratesngpin.Click
            Me.txtsngPin.Text = Int(9 * Rnd()) & Int(2 * Rnd()) & Int(3 * Rnd()) & Int(4 * Rnd()) & Int(5 * Rnd()) & Int(6 * Rnd()) & Int(7 * Rnd()) & Int(8 * Rnd())
        End Sub


        Private Sub btngeneratemhpin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btngeneratemhpin.Click
            Me.txtmhPin.Text = Int(9 * Rnd()) & Int(4 * Rnd()) & Int(5 * Rnd()) & Int(6 * Rnd()) & Int(7 * Rnd()) & Int(8 * Rnd())
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
