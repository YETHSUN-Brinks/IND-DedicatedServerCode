
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Net.Mail
Imports System.Configuration.ConfigurationManager
Imports BASS

Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.Configuration



Namespace BASS
    Public Class editbranchemployees1
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dVal As Integer
        Private dVal2 As String
        Private AtmOfficer As Integer = 2
        Private Gunman As Integer = 15
        Private Driver As Integer = 14
        Private Loader As Integer = 16
        Private NA As Integer = 0

        Private Shared ajaxbrnchid As String
        Private Shared ajaxempcode As String
        Private Shared ajaxempid As String
        Private Shared ajaxflag As String
        Private Shared ajaxfname As String
        Private Shared ajaxdateofjoin As String
        Private Shared ajaxdateofbirth As String


#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents lbreject As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rbyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbno As System.Web.UI.WebControls.RadioButton
        Protected WithEvents ddlcombo As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtemployeelname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtemployeefname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbverbal As System.Web.UI.WebControls.RadioButtonList
        Protected WithEvents Rngddlcombo As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents cbmhlock As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtrsp1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtrsp2 As System.Web.UI.WebControls.TextBox
        Protected WithEvents cbsnglock As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtsnglock As System.Web.UI.WebControls.TextBox
        Protected WithEvents cbfixedCheckbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtquestion As System.Web.UI.WebControls.TextBox
        Protected WithEvents dvTab0 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents dvTab1 As System.Web.UI.HtmlControls.HtmlGenericControl


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Dim retval As Int64
            Master.Page.Title = "Edit Employee Details"
            Try
                'ddlbranch.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                'Response.Write(Page.Request.UrlReferrer)
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("branchemployees.aspx")
                    txtdateofbirth.Attributes.Add("onBlur", "return getdateValidationGT" + "('txtdateofbirth',' Birth ');")
                    txtdateofjoin.Attributes.Add("onBlur", "return getdateValidationGT" + "('txtdateofjoin',' Join ');")
                    'Me.lbsubmit.Attributes.Add("onclick", "ToggleState();")

                    ' Adding new record

                    ajaxflag = Request.QueryString("flg") ' Addedon 23-10-2018

                    ddlEmployeeCode.Items.Insert(0, "--Select--")
                    ddlEmployeeCode.SelectedIndex = 0

                    If Session("IsApproveAllowed") Then
                        lbapprove.Visible = True
                        lbapprovee.Visible = True
                    Else
                        lbapprove.Visible = False
                        lbapprovee.Visible = False

                    End If
                    If Session("IsRejectAllowed") Then
                        btnreject.Visible = True
                    Else
                        btnreject.Visible = False

                    End If
                    If Convert.ToInt32(Session("IsOnRoll")) = 1 And Convert.ToInt32(Session("IsOffRoll")) = 1 Then
                        RdoOnRole.Visible = True
						BindddlEmployeeCode("")
                        'BindEmployeeName()
                        GetEmployeeDetails()
                        ddlEmployeename.Visible = False
                        TrFirstname.Visible = True
                        TrMiddleName.Visible = True
                        TrLastName.Visible = True
                    Else
                        If Session("IsOnRoll") Then
                            RdoOnRole.Visible = True
                            RdoOnRole.Checked = True
							BindddlEmployeeCode("")
                            'BindEmployeeName()
                            GetEmployeeDetails()
                            ddlEmployeename.Visible = False
                            spanEmpname.Visible = False
                            TrFirstname.Visible = True
                            TrMiddleName.Visible = True
                            TrLastName.Visible = True

                            lbsubmit.Visible = True
                            lbSave.Visible = True
                            btnreject.Visible = False
                            lbapprove.Visible = False
                            lbapprovee.Visible = False
                            TrAegency.Visible = False
                            TrEmpCode.Visible = True

                            TrDesg.Visible = True
                            TrSubDesg.Visible = True
                            rvhu.Visible = True
                            rvhu.Enabled = True
                            Rangevalidator1.Visible = True
                            Rangevalidator1.Visible = True
                            tdBranch.Attributes.Add("style", "background-color: #eeeeee;")
                            tdEmpCode.Attributes.Add("style", "background-color: white;")
                        Else
                            RdoOnRole.Visible = False
                            RdoOnRole.Checked = False
                            ddlEmployeename.Visible = False
                            spanEmpname.Visible = False
                            TrFirstname.Visible = True
                            TrMiddleName.Visible = True
                            TrLastName.Visible = True
                            lbsubmit.Visible = True
                            lbSave.Visible = True
                            btnreject.Visible = False
                            lbapprove.Visible = False
                            lbapprovee.Visible = False
                            TrAegency.Visible = True
                            TrEmpCode.Visible = False
                            TrDesg.Visible = False
                            TrSubDesg.Visible = False
                            rvhu.Visible = False
                            rvhu.Enabled = False
                            Rangevalidator1.Visible = False
                            Rangevalidator1.Visible = False
                        End If

                        If Session("IsOffRoll") Then
                            RdoOffRole.Visible = True
                            RdoOffRole.Checked = True
                            ddlEmployeename.Visible = False
                            spanEmpname.Visible = False
                            TrFirstname.Visible = True
                            TrMiddleName.Visible = True
                            TrLastName.Visible = True
                            lbsubmit.Visible = True
                            lbSave.Visible = True
                            btnreject.Visible = False
                            lbapprove.Visible = False
                            lbapprovee.Visible = False
                            TrAegency.Visible = True
                            TrEmpCode.Visible = False
                            TrDesg.Visible = False
                            TrSubDesg.Visible = False
                            rvhu.Visible = False
                            rvhu.Enabled = False
                            Rangevalidator1.Visible = False
                            Rangevalidator1.Visible = False
                        Else
                            tdBranch.Attributes.Add("style", "background-color: #eeeeee;")
                            tdEmpCode.Attributes.Add("style", "background-color: white;")
                            RdoOffRole.Visible = False
                            RdoOffRole.Checked = False
							BindddlEmployeeCode("")
                            'BindEmployeeName()
                            GetEmployeeDetails()
                            ddlEmployeename.Visible = False
                            spanEmpname.Visible = False
                            TrFirstname.Visible = True
                            TrMiddleName.Visible = True
                            TrLastName.Visible = True
                            lbsubmit.Visible = True
                            lbSave.Visible = True
                            btnreject.Visible = False
                            lbapprove.Visible = False
                            lbapprovee.Visible = False
                            TrAegency.Visible = False
                            TrEmpCode.Visible = True
                            TrDesg.Visible = True
                            TrSubDesg.Visible = True
                            rvhu.Visible = True
                            rvhu.Enabled = True
                            Rangevalidator1.Visible = True
                            Rangevalidator1.Visible = True
                        End If
                    End If

                    If Session("Username") <> "pandeys" Then
                        If Convert.ToInt32(Session("IsOnRoll")) & Convert.ToInt32(Session("IsOffRoll")) Then

                            TrOnOffRole.Visible = True
                        Else

                            TrOnOffRole.Visible = False
                            viewFlag = False
                            Return
                        End If
                    End If


                    'If Session("ISAssignApacAccount") Then
                    '    TrApacUserId.Visible = True
                    'Else
                    '    TrApacUserId.Visible = False
                    'End If

                    'If Request.QueryString("flg") = 3 Then
                    '    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                    '    str1 = str.Substring(3)
                    'End If
                    RegisterCloseScript()

                    If retval > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddldesig.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.lbsubmit.Attributes.Add("OnClick", "return GetValidDate(" & txtdateofbirth.ClientID & "," & txtdateofjoin.ClientID & ");")
                        Me.lbSave.Attributes.Add("OnClick", "return GetValidDate(" & txtdateofbirth.ClientID & "," & txtdateofjoin.ClientID & ");")
                        Me.lbapprove.Attributes.Add("OnClick", "return GetValidDate(" & txtdateofbirth.ClientID & "," & txtdateofjoin.ClientID & ");")
                        Me.lbapprovee.Attributes.Add("OnClick", "return GetValidDate(" & txtdateofbirth.ClientID & "," & txtdateofjoin.ClientID & ");")
                        Me.chkna.Attributes.Add("OnClick", "return GetNARole();")
                        Me.chkloader.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkgunman.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkdriver.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkSorter.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkMIS.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkOthers.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkatmo.Attributes.Add("OnClick", "return GetOtherRole();")

                        Me.chkUnArmedGuard.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkAuditor.Attributes.Add("OnClick", "return GetOtherRole();")
                        ''--- Added on 23 dec 21
                        Me.chkVaultOfficer.Attributes.Add("OnClick", "return GetOtherRole();")
                        Me.chkCashier.Attributes.Add("OnClick", "return GetOtherRole();")

                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                If RdoOffRole.Checked = True Then
                                    lbapprove.Visible = False
                                    lbapprovee.Visible = False
                                End If

                                lbltitle.Text = "You are adding Branch Employees Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindstatus()
                                ddlstatus.ClearSelection()
                                ddlstatus.Items.FindByValue(ConfigurationManager.AppSettings("EmpActive")).Selected = True

                                Call bindagency()
                                ddlagency.ClearSelection()
                                Call bindbranch()
                                ddlbranch.ClearSelection()
                                ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If

                                Call binddesignation()
                                Call binddes(-1)
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                btnreject.Visible = False
                                'ddlstatus.Items.FindByText("Active").Selected = True
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(202, Session("GroupId"))
                                If Session("IsOnRoll") Then
                                    tdBranch.Attributes.Add("style", "background-color: #eeeeee;")
                                    tdEmpCode.Attributes.Add("style", "background-color: white;")
                                End If
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            ' Call bindcombo()

                            'TrGadRqrd.Visible = False
                            ' TrApacUserId.Visible = False
                            TrAegency.Visible = False
                        ElseIf Editflg = "2" Or Editflg = "4" Or Editflg = "5" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying Branch Employees Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME

                                'ddlEmployeename.Visible = True
                                'spanEmpname.Visible = False
                                'RangeValidator3.Visible = False
                                'RangeValidator3.Enabled = False
                                Call bindstatus()
                                Call bindagency()
                                ddlbranch.ClearSelection()
                                Call bindbranch()
                                ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                Call binddesignation()

                                Call GetValues()

                                If Editflg = "5" Then
                                    lbsubmit.Visible = True
                                    lbSave.Visible = True
                                    btnreject.Visible = False
                                Else
                                    lbsubmit.Visible = False
                                    lbSave.Visible = False
                                End If

                                If Editflg = "2" Then
                                    lbsubmit.Visible = True
                                    lbSave.Visible = True
                                    btnreject.Visible = False
                                End If

                                If Session("ISAssignApacAccount") Then
                                    If RdoOnRole.Checked = True Then
                                        'EnableApacUserControl()
                                        '  TrApacUserId.Visible = False
                                    Else
                                        ' TrApacUserId.Visible = True
                                        '  DisableApacUserControl()
                                    End If
                                Else
                                    ' TrApacUserId.Visible = False
                                    '  EnableApacUserControl()
                                End If

                                lblhotkey.Text = GlobelFunction.HotkeylistAll(401, Session("GroupId"))
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Public Sub bindstatus()
            Dim Objstatus As New BASS.BrinksArya.BusinessLogicLayer.status
            Objstatus.OrderBy = " Order by statusname"
            ddlstatus.DataSource = Objstatus.GetEmpStatus(True)
            ddlstatus.DataBind()
            Objstatus.Dispose()
        End Sub

        Public Sub binddes(ByVal employeetypeid As Integer)
            Try
                Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
                Obj.WhereClause = "where parentid=" & employeetypeid
                Obj.OrderBy = " Order by employeetype"
                Me.ddldesig.DataSource = Obj.Getdesignation(True)
                Me.ddldesig.DataBind()
                Obj.Dispose()
            Catch
            Finally
            End Try
        End Sub

        Public Sub BindddlEmployeeCode(ByVal branchID As String)  ' Added on 11-10-2018 Mrunmay
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees

            ddlEmployeeCode.Items.Clear()
            ' Me.ddlEmployeeCode.DataSource = Obj.BindddlEmployeeCode(Session("branchids"))

            Me.ddlEmployeeCode.DataSource = Obj.BindddlEmployeeCode(branchID)

            'Me.ddlEmployeename.DataTextField = "Employee Code With Name"
            ' Me.ddlEmployeename.DataValueField = "employeecode"
            Me.ddlEmployeeCode.DataBind()
            ddlEmployeeCode.Items.Insert(0, "--Select--")
            Obj.Dispose()
        End Sub

        Public Sub binddesignation()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Obj.WhereClause = "where parentid=0"
            Obj.OrderBy = " Order by employeetype"
            Me.ddldes.DataSource = Obj.Getdesignation(True)
            Me.ddldes.DataBind()
            Obj.Dispose()
        End Sub

        Public Sub BindEmployeeName()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Me.ddlEmployeename.DataSource = Obj.BindEmployee()
            'Me.ddlEmployeename.DataTextField = "Employee Code With Name"
            ' Me.ddlEmployeename.DataValueField = "employeecode"
            Me.ddlEmployeename.DataBind()
            ddlEmployeename.Items.Insert(0, New Infragistics.Web.UI.ListControls.DropDownItem("--Select--"))
            Obj.Dispose()
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim objdsg As New BrinksArya.BusinessLogicLayer.Designation
            Dim itmdesg As New BrinksArya.BusinessLogicLayer.Collections.dsgnCollection
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Try
                obj.WhereClause = " where employeeid = " & Request.QueryString("id")
                If Request.QueryString("flg") = 5 Then
                    itm = obj.GetEmpRejected()
                Else
                    itm = obj.Getbranchemployees()
                End If

                Dim strQuery As String = ""
                Dim dt1 As New DataTable
                strQuery = "Select Isnull(IsUnArmedRole,0),Isnull(isAuditorrole,0) from T_Employee where employeeid=" & Request.QueryString("id")
                dt1 = GetDatatable(strQuery)
                If dt1.Rows.Count > 0 Then
                    If dt1.Rows(0)(0) = True Then
                        chkUnArmedGuard.Checked = True
                    Else
                        chkUnArmedGuard.Checked = False
                    End If
		   If dt1.Rows(0)(1) = True Then
                        chkAuditor.Checked = True    
                    Else
                        chkAuditor.Checked = False
                    End If
                End If


                'If (Convert.ToString(itm(0).EmployeeRollType) = "Off Role") Then
                '   
                'Else
                '    RdoOnRole.Checked = False
                'End If
                Dim RoleType As String
                RoleType = Convert.ToString(itm(0).EmployeeRollType)

                If RoleType = "Off Roll" Then
                    RdoOffRole.Checked = True
                    RdoOnRole.Checked = False
                    TrEmpCode.Visible = False
                    'TrGadRqrd.Visible = True
                    RdoOnRole.Enabled = False
                    RdoOffRole.Enabled = True
                    spanEmpname.Visible = False
                    ddlEmployeename.Visible = False
                    TrFirstname.Visible = True
                    TrMiddleName.Visible = True
                    TrLastName.Visible = True
                    ' TrApacUserId.Visible = True
                    'RangeValidator3.Visible = False
                    'RangeValidator3.Enabled = False

                    lbsubmit.Visible = True
                    lbSave.Visible = True
                    btnreject.Visible = False
                    lbapprove.Visible = False
                    lbapprovee.Visible = False

                    TrAegency.Visible = True
                    TrEmpCode.Visible = False

                    TrDesg.Visible = False
                    TrSubDesg.Visible = False
                    rvhu.Visible = False
                    rvhu.Enabled = False
                    Rangevalidator1.Visible = False
                    Rangevalidator1.Visible = False
                Else
                    tdBranch.Attributes.Add("style", "background-color: #eeeeee;")
                    tdEmpCode.Attributes.Add("style", "background-color: white;")
                    RdoOffRole.Checked = False
                    RdoOnRole.Checked = True
                    TrEmpCode.Visible = True
                    TrFirstname.Visible = True
                    TrMiddleName.Visible = True
                    TrLastName.Visible = True
                    ddlEmployeename.Visible = False
                    spanEmpname.Visible = False
                    TrAegency.Visible = False
                    RdoOnRole.Enabled = True
                    RdoOffRole.Enabled = False
                    'RangeValidator3.Visible = False
                    'RangeValidator3.Enabled = False
                    lbsubmit.Visible = True
                    lbSave.Visible = True
                    If Convert.ToInt32(Session("IsOnRoll")) = 1 And Convert.ToInt32(Session("IsApproveAllowed")) = 1 Then
                        lbapprove.Visible = True
                        lbapprovee.Visible = True
                    Else
                        lbapprove.Visible = False
                        lbapprovee.Visible = False
                    End If

                    If Convert.ToInt32(Session("IsOnRoll")) = 1 And Convert.ToInt32(Session("IsRejectAllowed")) = 1 Then
                        btnreject.Visible = True
                    Else
                        btnreject.Visible = False
                    End If

                    ' TrApacUserId.Visible = False
                    TrDesg.Visible = True
                    TrSubDesg.Visible = True
                    rvhu.Visible = True
                    rvhu.Enabled = True
                    Rangevalidator1.Visible = True
                    Rangevalidator1.Visible = True

                End If

                Dim GADReqd As Integer
                GADReqd = Convert.ToInt32(itm(0).ISGADRequired)
                If GADReqd = 0 Then
                    ChkGADRequired.Checked = False
                    ChkGADRequired.Enabled = True
                Else
                    ChkGADRequired.Checked = True
                    ChkGADRequired.Enabled = False

                End If

                TxtApacUserID.Text = Convert.ToString(itm(0).APACUSerAccountId)

                If Not ddlagency.Items.FindByValue(itm(0).agencyid) Is Nothing Then
                    Me.ddlagency.SelectedValue = Convert.ToInt32(itm(0).agencyid)
                End If

                If Not ddlstatus.Items.FindByValue(itm(0).statusid) Is Nothing Then
                    ddlstatus.Items.FindByValue(itm(0).statusid).Selected = True
                End If
                bindbranch()
                ddlbranch.ClearSelection()
                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If


                If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 4 Or Request.QueryString("flg") = 5 Then   ' Added on 12-10-2018 Mrunmay

                    If RoleType = "On Roll" Then

                        BindddlEmployeeCodeforEdit(Request.QueryString("id"), ddlbranch.SelectedValue, itm(0).employeecode)
                        ajaxbrnchid = ddlbranch.SelectedValue
                        ajaxempcode = itm(0).employeecode
                        ajaxempid = Request.QueryString("id")

                        bindEmployeeCodeAjaxforEdit("EDIT", ajaxbrnchid, ajaxempcode, ajaxempid, "")

                    End If

                End If

                If Not ddldes.Items.FindByValue(itm(0).parentid) Is Nothing Then
                    ddldes.Items.FindByValue(IIf(itm(0).parentid = 0, itm(0).employeetypeid, itm(0).parentid)).Selected = True
                End If

                Call binddes(IIf(itm(0).parentid = 0, itm(0).employeetypeid, itm(0).parentid))
                'objdsg.WhereClause = "where parentid =" & itm(0).parentid & " and employeetypeid = " & itm(0).employeetypeid
                ' itmdesg = objdsg.Getdesignation()

                If Not ddldesig.Items.FindByValue(itm(0).employeetypeid) Is Nothing Then
                    ddldesig.Items.FindByValue(itm(0).employeetypeid).Selected = True
                End If
                If Not Me.ddlEmployeename.Items.FindItemByValue(itm(0).employeecode) Is Nothing Then
                    Me.ddlEmployeename.SelectedValue = itm(0).employeecode
                End If

                If Request.QueryString("flg") <> 5 Then
                    If itm(0).isnarole = False Then
                        If itm(0).isatmorole = True Then SetRole(Me.chkatmo)
                        If itm(0).isgunmanrole = True Then SetRole(Me.chkgunman)
                        If itm(0).isloaderrole = True Then SetRole(Me.chkloader)
                        If itm(0).isdriverrole = True Then SetRole(Me.chkdriver)
                        If itm(0).isSorterrole = True Then SetRole(Me.chkSorter)
                        If itm(0).isMISrole = True Then SetRole(Me.chkMIS)
                        If itm(0).isOthersrole = True Then SetRole(Me.chkOthers)
                        If itm(0).isAuditorrole = True Then SetRole(Me.chkAuditor)
                        ''--- Added on 23 dec 21
                        If itm(0).isVaultOfficer = True Then SetRole(Me.chkVaultOfficer)
                        If itm(0).isCashier = True Then SetRole(Me.chkCashier)
                    Else
                        SetRole(Me.chkna)
                    End If
                End If

                ' txtemployeecode.Text = itm(0).employeecode


                If Not ddlEmployeeCode.Items.FindByValue(itm(0).employeecode) Is Nothing Then
                    ddlEmployeeCode.Items.FindByValue(IIf(itm(0).employeecode = 0, itm(0).employeecode, itm(0).employeecode)).Selected = True     'Added on 12-10-2018 Mrunmay
                End If



                If Request.QueryString("flg") = 5 Then
                    txtfname.Text = itm(0).fname
                Else
                    txtfname.Text = itm(0).firstname
                End If
                txtlname.Text = itm(0).lname
                txtmname.Text = itm(0).mname
                txtpersonalno.Text = itm(0).personalno
                txtremarks.Text = itm(0).remarks
                txtdateofbirth.Text = objc.getBritishFormatDate(itm(0).dateofbirth)
                txtdateofjoin.Text = objc.getBritishFormatDate(itm(0).dateofjoin)

                If Request.QueryString("flg") = 4 Then
                    ddlagency.Enabled = False
                    ddlbranch.Enabled = False
                    ddldesig.Enabled = False

                    'txtemployeecode.Enabled = False

                    ddlEmployeeCode.Enabled = False 'Added on 12-10-2018 Mrunmay

                    txtfname.Enabled = False
                    txtmname.Enabled = False
                    txtlname.Enabled = False
                    txtpersonalno.Enabled = False
                    txtdateofbirth.Enabled = False
                    txtdateofjoin.Enabled = False
                    'Me.chkna.Enabled = False
                    'Me.chkloader.Enabled = False
                    'Me.chkgunman.Enabled = False
                    'Me.chkdriver.Enabled = False
                    'Me.chkatmo.Enabled = False
                    Me.pnlrole.Enabled = False
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                itm = Nothing
            End Try
        End Sub

        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.OrderBy = " order by branchname "
            If ddlagency.SelectedItem.Value = 1 Or ddlagency.SelectedItem.Value = 0 Then
                Objbranch.WhereClause = Session("BRANCH_IDS")
            Else
                Objbranch.WhereClause = Session("BRANCH_IDS") '& " and agencyid=" & ddlagency.SelectedItem.Value
                ddlbranch.DataSource = Objbranch.GetbranchAgency(True)
                ddlbranch.DataBind()
                Objbranch.Dispose()
                Return
            End If
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Public Sub bindagency()
            Dim Objagency As New BASS.BrinksArya.BusinessLogicLayer.Agency
            If RdoOffRole.Checked = True Then
                Objagency.WhereClause = " WHERE isdeleted = 0 and agencyid<>1"
            Else
                Objagency.WhereClause = " WHERE isdeleted = 0 "
            End If
            ddlagency.DataValueField = "agencyid"
            ddlagency.DataTextField = "agencyname"
            ddlagency.DataSource = Objagency.GetAgency()
            ddlagency.DataBind()
            ddlagency.Items.Insert(0, New ListItem("--Select--", 0))
            ddlagency.Dispose()
        End Sub


        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            dVal = -4
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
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
            dVal = -4
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../../ErrMessage.aspx")
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer("../../../ErrMessage.aspx")
        End Sub 'TrapError

        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            If RdoOffRole.Checked = True Then
                SubmitValue(True, 1)
            Else
                SubmitValue(True, 0)
            End If


        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approve_flg As Integer)
            If Page.IsValid = True Then
                Dim objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Page.IsValid = True Then
                        '' Changes Made By Santosh R Dube (Start)
                        '                        objbranchemployees.employeeid = Request.QueryString("id")
                        '' Changes Made By Santosh R Dube (End)

                        If RdoOffRole.Checked = True Then
                            objbranchemployees.employeecode = ""
                        Else
                            ' objbranchemployees.employeecode = txtemployeecode.Text          'Commented on 12-10-2018 Mrunmay

                            objbranchemployees.employeecode = ddlEmployeeCode.SelectedValue   ' 'Added on 12-10-2018 Mrunmay

                        End If

                        'objbranchemployees.employeecode = txtemployeecode.Text
                        objbranchemployees.firstname = txtfname.Text
                        objbranchemployees.lname = txtlname.Text()

                        If approve_flg = 1 Then
                            objbranchemployees.statusid = ConfigurationManager.AppSettings("EmpActive")
                        Else
                            objbranchemployees.statusid = ConfigurationManager.AppSettings("EmpNotActive")
                        End If

                        objbranchemployees.branchid = ddlbranch.SelectedItem.Value


                        objbranchemployees.employeetypeid = ddldesig.SelectedItem.Value
                        ' objbranchemployees.employeetypeid = ddldesig.SelectedItem.Value

                        objbranchemployees.personalno = txtpersonalno.Text
                        objbranchemployees.mname = txtmname.Text
                        objbranchemployees.dateofbirth = objcommon.GetUSFormatDate(txtdateofbirth.Text.Trim)
                        objbranchemployees.dateofjoin = objcommon.GetUSFormatDate(txtdateofjoin.Text.Trim)

                        objbranchemployees.Remarks = txtremarks.Text
                        objbranchemployees.AddedBy = Session("UserId")
                        objbranchemployees.ModifiedBy = Session("UserId")
                        objbranchemployees.approvedby = Session("UserId")
                        objbranchemployees.isapproved = approve_flg
                        objbranchemployees.employeeid = Request.QueryString("id")
                        If RdoOffRole.Checked = True Then
                            objbranchemployees.Agencyid = ddlagency.SelectedItem.Value
                        Else
                            objbranchemployees.Agencyid = 1
                        End If


                        If RdoOffRole.Checked = True Then
                            'objbranchemployees.EmployeeRollType = RdoOffRole.Text.Trim()
                            objbranchemployees.EmployeeRollType = "Off Role"
                        Else
                            'objbranchemployees.EmployeeRollType = RdoOnRole.Text.Trim()
                            objbranchemployees.EmployeeRollType = "On Role"
                        End If

                        If ChkGADRequired.Checked = True Then
                            objbranchemployees.IsGADRequired = 1
                        Else
                            objbranchemployees.IsGADRequired = 0
                        End If


                        If Editflg <> "1" And Editflg <> "3" Then

                            If Session("ISAssignApacAccount") Then

                                'If RdoOffRole.Checked = True Then



                                '    If TxtApacUserID.Text.Trim = "" Then
                                '        ScriptManager.RegisterClientScriptBlock(Me, Me.[GetType](), "alertMessage", "alert('Please enter the APAC Account User ID');", True)
                                '        Return
                                '    Else
                                '        objbranchemployees.APACUSerAccountId = TxtApacUserID.Text.Trim()
                                '    End If
                                'End If
                            Else
                                '  objbranchemployees.APACUSerAccountId = ""

                            End If
                        Else
                            'objbranchemployees.APACUSerAccountId = ""
                        End If

                        If Me.chkna.Checked = True Then
                            objbranchemployees.IsAtmORole = False
                            objbranchemployees.IsGunmanRole = False
                            objbranchemployees.IsLoaderRole = False
                            objbranchemployees.IsDriverRole = False
                            objbranchemployees.IsSorterrole = False
                            objbranchemployees.IsMISrole = False
                            objbranchemployees.IsOthersrole = False
                            objbranchemployees.IsNARole = True
                            objbranchemployees.IsUnArmedRole = False
                            objbranchemployees.IsAuditorRole = False
                            ''--- Added on 23 dec 21
                            objbranchemployees.IsVaultOfficer = False
                            objbranchemployees.IsCashier = False
                        Else
                            objbranchemployees.IsAtmORole = GetRole(Me.chkatmo)
                            objbranchemployees.IsGunmanRole = GetRole(Me.chkgunman)
                            objbranchemployees.IsLoaderRole = GetRole(Me.chkloader)
                            objbranchemployees.IsDriverRole = GetRole(Me.chkdriver)
                            objbranchemployees.IsSorterrole = GetRole(Me.chkSorter)
                            objbranchemployees.IsMISrole = GetRole(Me.chkMIS)
                            objbranchemployees.IsOthersrole = GetRole(Me.chkOthers)
                            objbranchemployees.IsNARole = GetRole(Me.chkna)
                            objbranchemployees.IsUnArmedRole = GetRole(Me.chkUnArmedGuard)
                            objbranchemployees.IsAuditorRole = GetRole(Me.chkAuditor)
                            ''--- Added on 23 dec 21
                            objbranchemployees.IsVaultOfficer = GetRole(Me.chkVaultOfficer)
                            objbranchemployees.IsCashier = GetRole(Me.chkCashier)

                        End If

                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then

                            If RdoOnRole.Checked = True Then

                                dVal = objbranchemployees.Save()
                                'dVal = 0
                                If dVal >= 0 Then
                                    lblmessage.Text = REC_ADDED

                                    Clearfield()
                                    BindddlEmployeeCode(ddlbranch.SelectedValue)

                                ElseIf dVal = -1 Then
                                    lblmessage.Text = REC_EXISTS
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            ElseIf RdoOffRole.Checked = True Then
                                dVal2 = objbranchemployees.SaveOffRole()
                                'dVal = 0
                                If dVal2 <> "" Then

                                    If dVal2 <> "-1" Then
                                        lblmessage.Text = "Record Saved Successfully ,Off Role employee code is " + dVal2
                                        If ChkGADRequired.Checked = True Then
                                            SendEmail()
                                        End If
                                    ElseIf dVal2 = -1 Then
                                        lblmessage.Text = REC_EXISTS
                                    End If
                                    ' REC_ADDED += "Employee code is " + dVal2


                                ElseIf dVal2 = -1 Then
                                    lblmessage.Text = REC_EXISTS
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            End If

                        ElseIf Request.QueryString("flg") = 4 Then  'Request.QueryString("flg") = 2 Or
                            dVal = objbranchemployees.Approve()
                            If dVal >= 0 Then
                                lblmessage.Text = APPROVE_RECORD
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 5 Then

                            If RdoOffRole.Checked = True Then

                                dVal = objbranchemployees.EditOffRole()
                            Else
                                dVal = objbranchemployees.Edit()
                            End If


                            If dVal >= 0 Then
                                lblmessage.Text = REC_ADDED
                            ElseIf dVal = -2 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then

                            If RdoOffRole.Checked = True Then

                                dVal = objbranchemployees.EditOffRole()
                            Else
                                dVal = objbranchemployees.Edit()
                            End If
                            If dVal >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                            ElseIf dVal = -2 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If

                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    objcommon.UpdateEMPXml()
                    objcommon.UpdateEMPApproveXml()
                    objcommon.UpdateXml("BaXml/TerminateEmpApprove.xml", "V_EmpTerminateApproveStatus")

                    If dVal >= 0 Then
                        If VReturn = True Then
                            objbranchemployees.Dispose()
                            objcommon.Dispose()
                            If Request.QueryString("flg") = 3 Then
                                Server.Transfer(str1)
                            ElseIf Request.QueryString("flg") = 5 Then
                                Server.Transfer("emprejected.aspx")
                            Else
                                Server.Transfer("branchemployees.aspx")
                            End If
                        End If
                    End If
                    objcommon.Dispose()
                    objbranchemployees.Dispose()
                End Try
            End If
        End Sub

        Private Sub SetRole(ByVal checkboxname As CheckBox)
            checkboxname.Checked = True
        End Sub

        Private Function GetRole(ByVal checkboxname As CheckBox) As Boolean
            Dim retval As Boolean = False
            If checkboxname.Checked = True Then retval = True
            Return retval
        End Function

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick


            If RdoOffRole.Checked = True Then
                SubmitValue(False, 1)
            Else
                SubmitValue(False, 0)
            End If

        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            ElseIf Request.QueryString("flg") = 5 Then
                btnclose.Attributes.Add("onclick", "cancelme('emprejected.aspx');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('branchemployees.aspx');")
            End If
        End Sub

        'Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.ServerClick
        '    SubmitValue(False, 1)
        'End Sub

        Private Sub lbapprovee_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprovee.Click
            SubmitValue(True, 1)
        End Sub

        Private Sub btnreject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnreject.Click
            Server.Transfer("rejectemp.aspx?flg=1&id=" & Request.QueryString("id") & "&empname=" & txtfname.Text)
        End Sub

        Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.Click
            SubmitValue(False, 1)
        End Sub

        Protected Sub ddlEmployeename_SelectedIndexChanged(sender As Object, e As Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs) Handles ddlEmployeename.SelectionChanged
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Obj.employeecode = ddlEmployeename.SelectedValue
            Dim ds As New DataSet
            ds = Obj.GetEmployeeDetail()
            If ds.Tables(0).Rows.Count > 0 Then

                'txtemployeecode.Text = ds.Tables(0).Rows(0)("employeecode").ToString()   'Commented on 12-10-2018  Mrunmay

                ddlEmployeeCode.SelectedValue = ds.Tables(0).Rows(0)("employeecode").ToString() ' Added on 12-10-2018 Mrunmay

                Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("do_birth").ToString())
                txtdateofbirth.Text = dtDateofbirth.ToString("dd/MM/yyyy")
                Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("do_join").ToString())
                txtdateofjoin.Text = dtDateofjoin.ToString("dd/MM/yyyy")
                txtfname.Text = ds.Tables(0).Rows(0)("emp_name").ToString()

                'txtemployeecode.Enabled = False
                ddlEmployeeCode.Enabled = False      ' Added on 12-10-2018 Mrunmay 

                txtdateofbirth.Enabled = False
                txtdateofjoin.Enabled = False
            Else

                txtdateofbirth.Text = ""
                txtdateofjoin.Text = ""
                'txtemployeecode.Text = ""

                ddlEmployeeCode.SelectedIndex = 0     ' Added on 12-10-2018 Mrunmay

            End If

        End Sub

        Private Sub GetEmployeeDetails()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Obj.employeecode = ddlEmployeename.SelectedValue
            Dim ds As New DataSet
            ds = Obj.GetEmployeeDetail()
            If ds.Tables(0).Rows.Count > 0 Then
                ' txtemployeecode.Text = ds.Tables(0).Rows(0)("employeecode").ToString()             'Commented on 12-10-2018
                '  ddlEmployeeCode.SelectedValue = ds.Tables(0).Rows(0)("employeecode").ToString() ' Added on 12-10-2018 Mrunmay
                Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("do_birth").ToString())
                txtdateofbirth.Text = dtDateofbirth.ToString("dd/MM/yyyy")
                Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("do_join").ToString())
                txtdateofjoin.Text = dtDateofjoin.ToString("dd/MM/yyyy")
                txtfname.Text = ds.Tables(0).Rows(0)("emp_name").ToString()
            Else

                txtdateofbirth.Text = ""
                txtdateofjoin.Text = ""
                'txtemployeecode.Text = ""

            End If
        End Sub

        Protected Sub ddldes_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddldes.SelectedIndexChanged
            Call binddes(ddldes.SelectedValue)
        End Sub

        Protected Sub ddlagency_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlagency.SelectedIndexChanged
            If Not Editflg = "2" Or Editflg = "4" Or Editflg = "5" Then
                ' Call bindbranch()
            End If
        End Sub

        Protected Sub RdoOnRole_CheckedChanged(sender As Object, e As System.EventArgs) Handles RdoOnRole.CheckedChanged

            If RdoOnRole.Checked = True Then
                TrDesg.Visible = True
                TrSubDesg.Visible = True
                rvhu.Visible = True
                rvhu.Enabled = True
                Rangevalidator1.Visible = True
                Rangevalidator1.Visible = True
                TrEmpCode.Visible = True
                'TrGadRqrd.Visible = False
                TrAegency.Visible = False
                spanEmpname.Visible = False
                ddlEmployeename.Visible = False
				BindddlEmployeeCode("")
                'BindEmployeeName()
                TrFirstname.Visible = True
                TrMiddleName.Visible = True
                TrLastName.Visible = True

                'RangeValidator3.Visible = False
                'RangeValidator3.Enabled = False
                lbsubmit.Visible = True
                lbSave.Visible = True
                If Convert.ToInt32(Session("IsOnRoll")) = 1 And Convert.ToInt32(Session("IsApproveAllowed")) = 1 Then
                    lbapprove.Visible = True
                    lbapprovee.Visible = True
                Else
                    lbapprove.Visible = False
                    lbapprovee.Visible = False
                End If

                If Request.QueryString("flg") = 2 Then

                    If Convert.ToInt32(Session("IsOnRoll")) = 1 And Convert.ToInt32(Session("IsRejectAllowed")) = 1 Then   ' Cmmented on 19-10-2018
                        btnreject.Visible = True
                    Else
                        btnreject.Visible = False
                    End If

                End If

            End If
            tdBranch.Attributes.Add("style", "background-color: #eeeeee;")
            tdEmpCode.Attributes.Add("style", "background-color: white;")

        End Sub

        Protected Sub RdoOffRole_CheckedChanged(sender As Object, e As System.EventArgs) Handles RdoOffRole.CheckedChanged

            If RdoOffRole.Checked = True Then
                TrDesg.Visible = False
                TrSubDesg.Visible = False
                rvhu.Visible = False
                rvhu.Enabled = False
                Rangevalidator1.Visible = False
                Rangevalidator1.Visible = False
                TrEmpCode.Visible = False
                ' TrGadRqrd.Visible = True
                ChkGADRequired.Enabled = True
                TrAegency.Visible = True
                spanEmpname.Visible = False
                ddlEmployeename.Visible = False
                TrFirstname.Visible = True
                TrMiddleName.Visible = True
                TrLastName.Visible = True

                'RangeValidator3.Enabled = False
                'RangeValidator3.Visible = False
                'txtemployeecode.Text = ""

                txtdateofbirth.Text = ""
                txtdateofjoin.Text = ""
                lbsubmit.Visible = True
                lbSave.Visible = True

                bindagency()
                If Convert.ToInt32(Session("IsOffRoll")) = 1 And Convert.ToInt32(Session("IsApproveAllowed")) = 1 Then
                    lbapprove.Visible = True
                    lbapprovee.Visible = True
                Else
                    lbapprove.Visible = False
                    lbapprovee.Visible = False
                End If


                If Request.QueryString("flg") = 2 Then

                    If Convert.ToInt32(Session("IsOffRoll")) = 1 And Convert.ToInt32(Session("IsRejectAllowed")) = 1 Then
                        btnreject.Visible = True
                    Else
                        btnreject.Visible = False
                    End If

                End If

                lbapprove.Visible = False
                lbapprovee.Visible = False
            End If
            tdBranch.Attributes.Add("style", "background-color: white;")
            tdEmpCode.Attributes.Add("style", "background-color: white;")

        End Sub

        Public Sub SendEmail()
            Try
                Dim SmtpServer As New SmtpClient()
                Dim mail As New MailMessage()

                Dim EmailFrom As String
                Dim host As String
                Dim UserName As String
                Dim Password As String

                host = ConfigurationManager.AppSettings("emailhost")
                EmailFrom = ConfigurationManager.AppSettings("FromEmail")
                UserName = ConfigurationManager.AppSettings("emailusername")
                Password = ConfigurationManager.AppSettings("pwd")

                SmtpServer.Credentials = New  _
                Net.NetworkCredential(UserName, Password)
                ' SmtpServer.Port = 587
                SmtpServer.Host = host
                mail = New MailMessage()
                mail.From = New MailAddress(EmailFrom)
                mail.To.Add("vinayak.patil@brinksglobal.com")
                mail.Subject = "GAD Request"
                mail.Body = "Hi Vinayak </br> New outsourced employee " + txtfname.Text + "-" + txtfname.Text + "required GAD access,Kindly do the needful. </br></br> Regards,</br> IT Team."
                SmtpServer.Send(mail)
                '  MsgBox("mail send")
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try

        End Sub

        Public Sub DisableApacUserControl()
            RdoOffRole.Enabled = False
            RdoOnRole.Enabled = False
            txtfname.ReadOnly = True
            txtmname.ReadOnly = True
            txtlname.ReadOnly = True
            ddlagency.Enabled = False
            ddlbranch.Enabled = False
            ddldes.Enabled = False
            ddldesig.Enabled = False

            'txtemployeecode.ReadOnly = True
            ddlEmployeeCode.Enabled = False            'Added on 12-10-2018

            txtpersonalno.ReadOnly = True
            txtdateofbirth.ReadOnly = True
            txtdateofjoin.ReadOnly = True
            ChkGADRequired.Enabled = False
            txtremarks.ReadOnly = True
            txtmodifiedby.ReadOnly = True
            txtmodifiedon.ReadOnly = True
            lbapprove.Visible = False
            lbapprovee.Visible = False
            btnreject.Visible = False
            chkna.Enabled = False
            chkatmo.Enabled = False
            chkloader.Enabled = False
            chkgunman.Enabled = False
            chkdriver.Enabled = False
            chkSorter.Enabled = False
            chkMIS.Enabled = False
            chkOthers.Enabled = False
            ''--- Added on 23 dec 21
            chkVaultOfficer.Enabled = False
            chkCashier.Enabled = False
        End Sub

        Public Sub EnableApacUserControl()
            RdoOffRole.Enabled = True
            RdoOnRole.Enabled = True
            txtfname.ReadOnly = False
            txtmname.ReadOnly = False
            txtlname.ReadOnly = False
            ddlagency.Enabled = True
            ddlbranch.Enabled = True
            ddldes.Enabled = True
            ddldesig.Enabled = True

            'txtemployeecode.ReadOnly = False
            ddlEmployeeCode.Enabled = False            'Added on 12-10-2018

            txtpersonalno.ReadOnly = False
            txtdateofbirth.ReadOnly = False
            txtdateofjoin.ReadOnly = False
            ChkGADRequired.Enabled = True
            txtremarks.ReadOnly = False
            txtmodifiedby.ReadOnly = False
            txtmodifiedon.ReadOnly = False
            lbapprove.Visible = True
            lbapprovee.Visible = True
            btnreject.Visible = True

            chkna.Enabled = True
            chkatmo.Enabled = True
            chkloader.Enabled = True
            chkgunman.Enabled = True
            chkdriver.Enabled = True
            chkSorter.Enabled = True
            chkMIS.Enabled = False
            chkOthers.Enabled = False
            ''--- Added on 23 dec 21
            chkVaultOfficer.Enabled = True
            chkCashier.Enabled = True
        End Sub

        Public Function GetDatatable(ByVal strQuery As String) As DataTable

            Dim dt As New DataTable
            Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            'Dim connStr As String = ConfigurationManager.AppSettings("connectionString")

            Dim con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand(strQuery, con)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)

            Return dt
        End Function

        Protected Sub ddlEmployeeCode_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlEmployeeCode.SelectedIndexChanged          'Added on 12-10-2018

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Obj.employeecode = ddlEmployeeCode.SelectedValue
            Dim ds As New DataSet

            If (ddlEmployeeCode.SelectedIndex > 0) Then

                If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 4 Or Request.QueryString("flg") = 5 Then   ' Added on 12-10-2018 Mrunmay

                    BindddlEmployeeCodeforEdit(Request.QueryString("id"), ddlbranch.SelectedValue, ddlEmployeeCode.SelectedValue)

                Else

                    ds = Obj.GetEmployeefromEMPCodeDetail(ddlEmployeeCode.SelectedValue)

                    If ds.Tables(0).Rows.Count > 0 Then

                        'txtemployeecode.Text = ds.Tables(0).Rows(0)("employeecode").ToString()   'Commented on 12-10-2018

                        Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofBirth").ToString())
                        txtdateofbirth.Text = dtDateofbirth.ToString("dd/MM/yyyy")
                        Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofJoin").ToString())
                        txtdateofjoin.Text = dtDateofjoin.ToString("dd/MM/yyyy")
                        txtfname.Text = ds.Tables(0).Rows(0)("EmployeeName").ToString()

                        ' txtemployeecode.Enabled = False    'Commented on 12-10-2018

                        txtdateofbirth.Enabled = False
                        txtdateofjoin.Enabled = False
                        txtfname.Enabled = False
                        txtmname.Enabled = False
                        txtlname.Enabled = False

                        txtdateofbirth.BackColor = Color.WhiteSmoke
                        txtdateofjoin.BackColor = Color.WhiteSmoke
                        txtfname.BackColor = Color.WhiteSmoke
                        txtmname.BackColor = Color.WhiteSmoke
                        txtlname.BackColor = Color.WhiteSmoke

                        Rftxtlname.Enabled = False

                    Else

                        txtdateofbirth.Text = ""
                        txtdateofjoin.Text = ""
                        txtfname.Text = ""

                        txtdateofbirth.Enabled = True
                        txtdateofjoin.Enabled = True
                        txtfname.Enabled = True
                        txtmname.Enabled = True
                        txtlname.Enabled = True

                        Rftxtlname.Enabled = False

                        ddlEmployeeCode.Enabled = True
                        ddlbranch.Enabled = True
                        txtdateofbirth.Enabled = True
                        txtdateofjoin.Enabled = True
                        txtfname.Enabled = True
                        txtlname.Enabled = True
                        txtmname.Enabled = True

                        refddlemployeeCode.Enabled = True

                    End If
                End If

            Else

                txtdateofbirth.Text = ""
                txtdateofjoin.Text = ""
                txtfname.Text = ""

                txtdateofbirth.Enabled = True
                txtdateofjoin.Enabled = True
                txtfname.Enabled = True
                txtmname.Enabled = True
                txtlname.Enabled = True

                Rftxtlname.Enabled = False

                ddlEmployeeCode.Enabled = True
                ddlbranch.Enabled = True
                txtdateofbirth.Enabled = True
                txtdateofjoin.Enabled = True
                txtfname.Enabled = True
                txtlname.Enabled = True
                txtmname.Enabled = True

                refddlemployeeCode.Enabled = True

                txtdateofbirth.BackColor = Color.White
                txtdateofjoin.BackColor = Color.White
                txtfname.BackColor = Color.White
                txtmname.BackColor = Color.White
                txtlname.BackColor = Color.White

            End If

        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged          'Added on 12-10-2018

            If (ddlbranch.SelectedIndex > 0) Then

                ajaxbrnchid = ddlbranch.SelectedValue
								
                If RdoOnRole.Checked = True Then

                    BindddlEmployeeCode(ddlbranch.SelectedValue)

                End If

            End If

        End Sub

        Private Sub BindddlEmployeeCodeforEdit(EmployeeID As String, BranchID As String, EMPCode As String)    ' Added on 12-10-2018 Mrunmay

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Obj.employeecode = ddlEmployeename.SelectedValue
            Dim ds As New DataSet

            ddlEmployeeCode.Items.Clear()

            ds = Obj.BindddlEmployeeCodeforEdit(EmployeeID, BranchID, EMPCode)

            ddlEmployeeCode.DataSource = ds.Tables(0)
            ddlEmployeeCode.DataBind()
            ddlEmployeeCode.Items.Insert(0, "--Select--")


            If ds.Tables(0).Rows.Count > 0 Then

                Dim isapprove As String = ds.Tables(0).Rows(0)("isapproved").ToString()

                If isapprove = "True" Then

                    ddlEmployeeCode.SelectedValue = ds.Tables(0).Rows(0)("employeecode").ToString() ' Added on 12-10-2018 Mrunmay

                    'txtemployeecode.Text = ds.Tables(0).Rows(0)("employeecode").ToString()   'Commented on 12-10-2018

                    txtmname.Text = ""
                    txtlname.Text = ""


                    Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofBirth").ToString())
                    txtdateofbirth.Text = dtDateofbirth.ToString("dd/MM/yyyy")
                    Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofJoin").ToString())
                    txtdateofjoin.Text = dtDateofjoin.ToString("dd/MM/yyyy")
                    txtfname.Text = ds.Tables(0).Rows(0)("EmployeeName").ToString()

                    ' txtemployeecode.Enabled = False    'Commented on 12-10-2018

                    txtdateofbirth.Enabled = False
                    txtdateofjoin.Enabled = False
                    txtfname.Enabled = False
                    txtmname.Enabled = False
                    txtlname.Enabled = False

                    Rftxtlname.Enabled = False

                    ddlEmployeeCode.Enabled = False
                    ddlbranch.Enabled = False
                    txtdateofbirth.Enabled = False
                    txtdateofjoin.Enabled = False
                    txtfname.Enabled = False
                    txtlname.Enabled = False
                    txtmname.Enabled = False

                    txtdateofbirth.BackColor = Color.WhiteSmoke
                    txtdateofjoin.BackColor = Color.WhiteSmoke
                    txtfname.BackColor = Color.WhiteSmoke
                    txtmname.BackColor = Color.WhiteSmoke
                    txtlname.BackColor = Color.WhiteSmoke

                    refddlemployeeCode.Enabled = False

                Else


                    If ds.Tables(1).Rows.Count > 0 Then

                        txtmname.Text = ""
                        txtlname.Text = ""

                        ' ddlEmployeeCode.SelectedValue = EMPCode ' Added on 12-10-2018 Mrunmay

                        ddlEmployeeCode.SelectedValue = ds.Tables(1).Rows(0)("employeecode").ToString() ' Added on 12-10-2018 Mrunmay
                        Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(1).Rows(0)("dateofBirth").ToString())
                        txtdateofbirth.Text = dtDateofbirth.ToString("dd/MM/yyyy")
                        Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(1).Rows(0)("dateofJoin").ToString())
                        txtdateofjoin.Text = dtDateofjoin.ToString("dd/MM/yyyy")
                        txtfname.Text = ds.Tables(1).Rows(0)("EmployeeName").ToString()

                        txtdateofbirth.Enabled = False
                        txtdateofjoin.Enabled = False
                        txtfname.Enabled = False
                        txtmname.Enabled = False
                        txtlname.Enabled = False


                        txtdateofbirth.BackColor = Color.WhiteSmoke
                        txtdateofjoin.BackColor = Color.WhiteSmoke
                        txtfname.BackColor = Color.WhiteSmoke
                        txtmname.BackColor = Color.WhiteSmoke
                        txtlname.BackColor = Color.WhiteSmoke

                        Rftxtlname.Enabled = False
                        refddlemployeeCode.Enabled = False

                    End If

                End If
            Else

                ddlEmployeeCode.SelectedIndex = 0

            End If



        End Sub

        Private Sub Clearfield()

            txtfname.Text = ""
            txtmname.Text = ""
            txtlname.Text = ""
            ddldesig.SelectedIndex = 0
            ddldes.SelectedIndex = 0
            txtpersonalno.Text = ""
            txtremarks.Text = ""
            txtdateofbirth.Text = ""
            txtdateofjoin.Text = ""

            chkna.Checked = False
            chkatmo.Checked = False
            chkloader.Checked = False
            chkgunman.Checked = False
            chkdriver.Checked = False
            chkSorter.Checked = False
            chkMIS.Checked = False
            chkUnArmedGuard.Checked = False
            chkOthers.Checked = False
            ''--- Added on 23 dec 21
            chkVaultOfficer.Enabled = False
            chkCashier.Enabled = False

            txtdateofbirth.BackColor = Color.White
            txtdateofjoin.BackColor = Color.White
            txtfname.BackColor = Color.White
            txtmname.BackColor = Color.White
            txtlname.BackColor = Color.White



        End Sub

        <WebMethod()>
        Public Shared Function GetemployeeCode(ByVal prefixText As String) As List(Of String)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim ds As New DataSet
            Dim flag As String

            If ajaxflag = 1 Then
                flag = "ADD"
            ElseIf ajaxflag = 2 Then
                flag = "EDIT"
            ElseIf ajaxflag = 4 Then
                flag = "EDIT"
            ElseIf ajaxflag = 5 Then
                flag = "EDIT"
            End If

            ds = Obj.GetEmployeeCodeAjax(flag, ajaxbrnchid, ajaxempid, ajaxempcode, prefixText)

            Dim EmployeeCodeDetail As List(Of String) = New List(Of String)()
            If ds.Tables(0).Rows.Count > 0 Then

                For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                    EmployeeCodeDetail.Add(ds.Tables(0).Rows(i)("EmployeeCodeWithName").ToString())
                    ' EmployeeCodeDetail.Add(String.Format("{0}-{1}", ds.Tables(0).Rows(i)("EmployeeCodeWithName"), ds.Tables(0).Rows(i)("employeecode")))
                Next

            End If

            Return EmployeeCodeDetail

            ' End Using
        End Function

        'Protected Sub IsEmpCode_CheckedChanged(sender As Object, e As EventArgs)
        '    If IsEmpCode.Checked Then
        '        txtemployeecode.Text = "T123"
        '        txtemployeecode.Enabled = False
        '    Else
        '        txtemployeecode.Text = ""
        '        txtemployeecode.Enabled = True
        '    End If
        'End Sub

        Private Sub bindEmployeeCodeAjaxforEdit(flag As String, branchid As String, empcode As String, empid As String, prefixText As String) ' Added on 23-10-2018 Mrunmay

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim ds As New DataSet

            ds = Obj.GetEmployeeCodeAjax(flag, ajaxbrnchid, ajaxempid, ajaxempcode, prefixText)

            If ds.Tables(0).Rows.Count > 0 Then

                Dim isapprove As String = ds.Tables(0).Rows(0)("isapproved").ToString()

                If isapprove = "True" Then

                    txtEmployeeCode.Text = ds.Tables(0).Rows(0)("EmployeeCodeWithName").ToString()
                    Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofBirth").ToString())
                    txtdateofbirth.Text = dtDateofbirth.ToString("dd/MM/yyyy")
                    Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofJoin").ToString())
                    txtdateofjoin.Text = dtDateofjoin.ToString("dd/MM/yyyy")
                    txtfname.Text = ds.Tables(0).Rows(0)("EmployeeName").ToString()


                    txtdateofbirth.Enabled = False
                    txtdateofjoin.Enabled = False
                    txtfname.Enabled = False
                    txtmname.Enabled = False
                    txtlname.Enabled = False

                    Rftxtlname.Enabled = False

                    txtEmployeeCode.Enabled = False
                    ddlbranch.Enabled = False
                    txtdateofbirth.Enabled = False
                    txtdateofjoin.Enabled = False
                    txtfname.Enabled = False
                    txtlname.Enabled = False
                    txtmname.Enabled = False

                    txtEmployeeCode.BackColor = Color.WhiteSmoke
                    txtdateofbirth.BackColor = Color.WhiteSmoke
                    txtdateofjoin.BackColor = Color.WhiteSmoke
                    txtfname.BackColor = Color.WhiteSmoke
                    txtmname.BackColor = Color.WhiteSmoke
                    txtlname.BackColor = Color.WhiteSmoke

                    refddlemployeeCode.Enabled = False

                Else

                    txtEmployeeCode.Text = ds.Tables(0).Rows(0)("EmployeeCodeWithName").ToString()
                    Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(1).Rows(0)("dateofBirth").ToString())
                    txtdateofbirth.Text = dtDateofbirth.ToString("dd/MM/yyyy")
                    Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(1).Rows(0)("dateofJoin").ToString())
                    txtdateofjoin.Text = dtDateofjoin.ToString("dd/MM/yyyy")
                    txtfname.Text = ds.Tables(1).Rows(0)("EmployeeName").ToString()

                    txtdateofbirth.Enabled = False
                    txtdateofjoin.Enabled = False
                    txtfname.Enabled = False
                    txtmname.Enabled = False
                    txtlname.Enabled = False

                    txtdateofbirth.BackColor = Color.WhiteSmoke
                    txtdateofjoin.BackColor = Color.WhiteSmoke
                    txtfname.BackColor = Color.WhiteSmoke
                    txtmname.BackColor = Color.WhiteSmoke
                    txtlname.BackColor = Color.WhiteSmoke

                    Rftxtlname.Enabled = False
                    refddlemployeeCode.Enabled = False

                End If

            End If

        End Sub

        <WebMethod()>
        Public Shared Function GetemployeedetailsfromEmployeecode(ByVal EMPcode As String) As List(Of String)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim ds As New DataSet
            Dim flag As String

            If ajaxflag = 1 Then
                flag = "ADD"
            ElseIf ajaxflag = 2 Then
                flag = "EDIT"
            ElseIf ajaxflag = 4 Then
                flag = "EDIT"
            ElseIf ajaxflag = 5 Then
                flag = "EDIT"
            End If

            'ds = Obj.GetEmployeeCodeAjax(flag, ajaxbrnchid, ajaxempid, ajaxempcode, prefixText)

            ds = Obj.GetEmployeefromEMPCodeDetail(EMPcode)

            Dim EmployeeCodeDetail As List(Of String) = New List(Of String)()

            If ds.Tables(0).Rows.Count > 0 Then

                ajaxfname = ds.Tables(0).Rows(0)("EmployeeName")
                ajaxdateofbirth = ds.Tables(0).Rows(0)("dateofBirth")
                ajaxdateofjoin = ds.Tables(0).Rows(0)("dateofJoin")

                Dim dtDateofbirth As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofBirth").ToString())
                ajaxdateofbirth = dtDateofbirth.ToString("dd/MM/yyyy")
                Dim dtDateofjoin As DateTime = Convert.ToDateTime(ds.Tables(0).Rows(0)("dateofJoin").ToString())
                ajaxdateofjoin = dtDateofjoin.ToString("dd/MM/yyyy")


                For i As Integer = 0 To ds.Tables(0).Rows.Count - 1

                    ' EmployeeCodeDetail.Add(ds.Tables(0).Rows(i)("EmployeeName").ToString())
                    EmployeeCodeDetail.Add(String.Format("{0}-{1}-{2}", ds.Tables(0).Rows(i)("EmployeeName"), ajaxdateofbirth, ajaxdateofjoin))
                Next

            End If

            Return EmployeeCodeDetail

        End Function


    End Class

End Namespace
