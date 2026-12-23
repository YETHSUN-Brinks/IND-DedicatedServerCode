Namespace BASS

    Public Class editmr
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Protected WithEvents cvetime As System.Web.UI.WebControls.CompareValidator
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtemployeecode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtemployeename As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbverbal1 As System.Web.UI.WebControls.RadioButtonList
        Protected WithEvents ddlstatus As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlcomboaccess As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtmasterrunid As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlrun As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator4 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlotheremp As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcommout As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator10 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcommin As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Radiobutton12 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton13 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Dropdownlist1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Submit2 As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents Rangevalidator5 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Rangevalidator6 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Rangevalidator8 As System.Web.UI.WebControls.RangeValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Master.Page.Title = "Edit Master Run Creation"
            Dim retval As Integer
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))

                'Response.Write(Page.Request.UrlReferrer)
                If Not Page.IsPostBack Then

                    ddlbranch.Focus()
                    ddlday.Attributes.Add("onchange", "getrunno();")
                    ddlshift.Attributes.Add("onchange", "getrunno();")
                    ddlroute.Attributes.Add("onchange", "getrunno();")



                    'txtstoptime.Attributes.Add("OnBlur", "return gettime();")
                    'Me.lbsubmit.Attributes.Add("OnClick", "return CheckOff();")
                    ' Adding new record
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    ' RegisterCloseScript()

                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("mr.aspx")

                    'Session("IsAddAllowed") = (retval And 2) / 2
                    'Session("IsEditAllowed") = (retval And 4) / 4
                    'Session("IsDeleteAllowed") = (retval And 8) / 8
                    'Session("IsAddAtmAllowed") = (retval And 32768) / 32768
                    'Session("IsAddStopAllowed") = (retval And 65536) / 65536
                    'Session("IsCopyAllowed") = (retval And 64) / 64
                    'Session("IsCompleteAllowed") = (retval And 131072) / 131072

                    If Session("IsAddStopAllowed") = 0 Then
                        Submit3.Visible = False
                    End If
                    If Session("IsAddAtmAllowed") = 0 Then
                        Submit1.Visible = False
                    End If
                    If retval > 0 Then
                        ' txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlatmoff1.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlatmoff2.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding Master Run Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Me.lblmodifiedby.Text = "Added by"
                                bindbranch()
                                bindruntype()
                                bindtimezone()
                                bindshift(-1)
                                bindroute(-1)
                                bindeg(-1)
                                bindvehicle(-1)
                                bindatmo(-1)
                                rowHatchHide.Visible = False
                                viewFlag = True
                                ddltimezone.Items.FindByValue(ConfigurationManager.AppSettings("TZ")).Selected = True
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                rowHatchHide.Visible = False
                                lbltitle.Text = "You are modifying Master Run Information"
                                Me.lblmodifiedby.Text = "Modified by"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME

                                bindbranch()
                                bindruntype()
                                bindtimezone()
                                GetValues()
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

        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindshift(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.BranchShift
            Obj.WhereClause = "where branchid=" & branchid
            Obj.OrderBy = " order by shiftname"
            ddlshift.DataSource = Obj.GetBranchShift(True)
            ddlshift.DataBind()
            Obj.Dispose()
        End Sub
        Public Sub bindruntype()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Dim Branchid As String
            'Branchid = Session("BRANCH_ID")
            Branchid = Session("branchid")


            If Branchid = "0" Then

                Objbranch.WhereClause = "where runtypeid in (2,4,6,7)"
                HolidayRunRow.Style("display") = "table-row"


            ElseIf Branchid <> "1" Then

                Objbranch.WhereClause = "where runtypeid=6"
            Else
                HolidayRunRow.Style("display") = "table-row"


            End If

            ddlruntype.DataSource = Objbranch.GetRunType(True)
            ddlruntype.DataBind()
            ddlruntype.Items.Insert(0, New ListItem("--Select--", "0"))
            Objbranch.Dispose()

        End Sub
            Public Sub bindruntypeNew()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by shiftname"
            ddlruntype.DataSource = Obj.GetRuntypeWithoutHolidayRun()
            ddlruntype.DataBind()
            Obj.Dispose()
        End Sub
	 Public Function HolidayrunByBRanchId(ByVal Branch As Integer, ByVal Modify As Date)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            Dim dsholiday As DataSet


            obj.branchid = Branch
            obj.ModifiOn = Modify

            'ATMOffva = ATMOffNo
            'dsholiday = obj.BindHolidayRun()
            dsholiday = obj.BindHolidayRun()
            If (dsholiday.Tables(0).Rows.Count > 0) Then
                bindruntype()
                'If (dsholiday.Tables(0).Rows.Count >= 1) Then
                '    bindruntype()
                '    Dim activityGuids As New List(Of String)()
                '    For Each row As DataRow In dsholiday.Tables(0).Rows

                '        activityGuids.Add(Convert.ToString(row.Item("HolidayDate")))

                '    Next
                '    Dim strholiday As String = [String].Join(",", activityGuids.ToArray())

                '    Return strholiday
                ' End If
            ElseIf (dsholiday.Tables(0).Rows.Count = 0) Then

                bindruntypeNew()

            End If
        End Function

        Protected Sub ddlruntype_OnSelectedIndexChanged(sender As Object, e As EventArgs)
            Dim runtypeId As Integer = ddlruntype.SelectedItem.Value
            If runtypeId = 2 Or runtypeId = 4 Or runtypeId = 7 Then
                tratmoff1.Visible = True
                tratmoff2.Visible = True
                Submit3.Visible = True
                btnadhoatm.Visible = True
                citRouteRow.Style("display") = "none"
                txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(IIf(ddlroute.SelectedItem.Value.Trim = 0, 0, ddlroute.SelectedItem.Text.Trim)) & "/" & addzero(IIf(ddlshift.SelectedItem.Value.Trim = "", 0, ddlshift.SelectedItem.Value))

            ElseIf runtypeId = 6 Then

                Dim branchId As String = Session("BGVBranchID")
                If branchId = 1 Then
                    citRouteRow.Style("display") = "table-row"
                    CITRouteCheckbox.Checked = False
                Else
                    citRouteRow.Style("display") = "none"
                End If


                'Dim branchIds As String = Session("branchids")
                'If branchIds.Contains("6") Then
                '    citRouteRow.Style("display") = "table-row"
                'Else
                '    citRouteRow.Style("display") = "none"
                'End If

                tratmoff1.Visible = False
                tratmoff2.Visible = False
                Submit3.Visible = False
                btnadhoatm.Visible = False

                'ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('" & ConfigurationManager.AppSettings("HrNaEmpId") & "');", True)
                txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(IIf(ddlroute.SelectedItem.Value.Trim = 0, 0, ddlroute.SelectedItem.Text.Trim)) & "/" & addzero(IIf(ddlshift.SelectedItem.Value.Trim = "", 0, ddlshift.SelectedItem.Value))
            End If
        End Sub

        Protected Sub CITRouteCheckbox_CheckedChanged(sender As Object, e As EventArgs)
            Dim runtypeId As Integer = ddlruntype.SelectedItem.Value

            If CITRouteCheckbox.Checked AndAlso runtypeId = 6 Then
                tratmoff1.Visible = True
                tratmoff2.Visible = True
                Submit3.Visible = True
                btnadhoatm.Visible = True
            Else
                tratmoff1.Visible = False
                tratmoff2.Visible = False
                Submit3.Visible = False
                btnadhoatm.Visible = False
            End If

            txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(IIf(ddlroute.SelectedItem.Value.Trim = 0, 0, ddlroute.SelectedItem.Text.Trim)) & "/" & addzero(IIf(ddlshift.SelectedItem.Value.Trim = "", 0, ddlshift.SelectedItem.Value))
        End Sub


        Public Sub bindroute(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Obj.WhereClause = "where branchid=" & branchid
            Obj.OrderBy = " order by routeno "
            ddlroute.DataSource = Obj.Get_BranchRoute(True)
            ddlroute.DataBind()
            Obj.Dispose()
        End Sub
        Public Sub bindtimezone()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.timezone
            ddltimezone.DataSource = Obj.Gettimezone(True)
            ddltimezone.DataBind()
            Obj.Dispose()
        End Sub
        Public Sub bindeg(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.escalation
            Obj.WhereClause = "where branchid=" & branchid
            Obj.OrderBy = " order by escalationno"
            ddlescalationgroup.DataSource = Obj.Getescalation(True)
            ddlescalationgroup.DataBind()
            Obj.Dispose()
        End Sub
        Public Sub bindrunno(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
        End Sub
        Public Sub bindvehicle(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by vehicleno"
            'ddlvehicle.DataSource = Obj.Getvehicle(True)
            'ddlvehicle.DataBind()

            If Editflg <> "2" Then
                objsharedresources.WhereClause = " where t_sharedresources.branchid = " & branchid
                ds = objsharedresources.GetSharedBranch(False)
                ds.Tables(0).DefaultView.RowFilter = " issecvehiclesharing = 1 or ishirvehiclesharing = 1 or ispubvehiclesharing = 1"
                Me.ddlvehiclebranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlvehiclebranch.DataBind()
                If branchid > 0 Then
                    Me.ddlvehiclebranch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
                Else

                    Me.ddlvehiclebranch.Items.Insert(0, New ListItem("--Select--", 0))
                End If

                If ddlbranch.SelectedItem.Text <> "" Then
                    Me.ddlvehiclebranch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                    Call BindVehicle_Sharing(ddlbranch.SelectedValue)
                End If
                Obj.Dispose()
            Else
                Call BindVehicle_Sharing(ddlvehiclebranch.SelectedValue)
            End If
            Obj.Dispose()
        End Sub
        Public Sub bindatmo(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources

            'Obj.WhereClause = "where branchid=" & branchid
            'Dim ato As ArrayList
            'ato = Obj.GetEmpforMRun(True)
            'ddlatmoff1.DataSource = ato
            'ddlatmoff1.DataBind()
            'ddlatmoff2.DataSource = ato
            'ddlatmoff2.DataBind()
            If Editflg <> "2" Then
                Dim ds As New DataSet
                objsharedresources.WhereClause = " where t_sharedresources.branchid = " & branchid
                ds = objsharedresources.GetSharedBranch(False)

                ds.Tables(0).DefaultView.RowFilter = " isatmosharing = 1"
                Me.ddlatmo2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlatmo2branch.DataBind()

                Me.ddlatmo1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlatmo1branch.DataBind()

                If branchid > 0 Then
                    Me.ddlatmo2branch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
                    Me.ddlatmo1branch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
                Else
                    Me.ddlatmo2branch.Items.Insert(0, New ListItem("--Select--", 0))
                    Me.ddlatmo1branch.Items.Insert(0, New ListItem("--Select--", 0))

                End If

                If ddlbranch.SelectedItem.Text <> "" Then
                    Me.ddlatmo1branch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                    Me.ddlatmo2branch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                    Call bindAtmofficer2_Sharing(ddlbranch.SelectedValue)
                    Call bindAtmofficer1_Sharing(ddlbranch.SelectedValue)

                End If
                Obj.Dispose()

            Else
                Call bindAtmofficer2_Sharing(ddlatmo2branch.SelectedValue)
                Call bindAtmofficer1_Sharing(ddlatmo1branch.SelectedValue)

            End If
            Obj.Dispose()
        End Sub
        Function addzero(ByVal no As Integer) As String
            Dim i As String

            If no <= 9 Then
                i = "0" & no
            Else
                i = no
            End If
            Return i
        End Function
        Private Sub ddlshift_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlshift.SelectedIndexChanged
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Shift
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.shiftCollection
            Obj.WhereClause = "where shiftid=" & IIf(ddlshift.SelectedItem.Value.Trim = "", 0, ddlshift.SelectedItem.Value.Trim)
            If Not ddlshift.SelectedItem.Value = "" Then
                itm = Obj.Getshift()
                Me.txtstarttime.Text = itm(0).starttime
                Me.txtstoptime.Text = itm(0).endtime
            End If
            itm = Nothing
            txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(IIf(ddlroute.SelectedItem.Value.Trim = 0, 0, ddlroute.SelectedItem.Text.Trim)) & "/" & addzero(IIf(ddlshift.SelectedItem.Value.Trim = "", 0, ddlshift.SelectedItem.Value))
            If ddlday.SelectedIndex = 0 Then
                ValidateMasterRoute()
            End If
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Editflg = ""
            Dim HDate As DateTime
            HDate = txtmodifiedon.Text
            txtmodifiedon.Text = HDate.ToString("MM/dd/yyyy")
            'HolidayrunByBRanchId(ddlbranch.SelectedValue, txtmodifiedon.Text)
	    'HolidayrunByBRanchId(ddlbranch.SelectedValue, txtmodifiedon.Text)

            bindshift(ddlbranch.SelectedValue)
            bindroute(ddlbranch.SelectedValue)
            bindeg(ddlbranch.SelectedValue)
            bindvehicle(ddlbranch.SelectedValue)
            bindatmo(ddlbranch.SelectedValue)
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('masterrun.aspx');")
            End If
        End Sub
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
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet

            obj.WhereClause = " where masterrunid = " & Request.QueryString("id")
            itm = obj.GetMasterRun()

            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If


            objsharedresources.WhereClause = " where t_sharedresources.branchid = " & itm(0).branchid
            ds = objsharedresources.GetSharedBranch(False)

            ds.Tables(0).DefaultView.RowFilter = " isatmosharing = 1"
            Me.ddlatmo2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlatmo2branch.DataBind()
            Me.ddlatmo2branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))
            Me.ddlatmo1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlatmo1branch.DataBind()
            Me.ddlatmo1branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).AtmOfficer1_Branch <> "" Then

                If Not Me.ddlatmo1branch.Items.FindByValue(itm(0).AtmOfficer1_Branch) Is Nothing Then
                    Me.ddlatmo1branch.Items.FindByValue(itm(0).AtmOfficer1_Branch).Selected = True
                Else
                    Me.ddlatmo1branch.Items.FindByText(itm(0).branchname).Selected = True
                End If
            End If
            If itm(0).AtmOfficer2_Branch <> "" Then

                If Not Me.ddlatmo2branch.Items.FindByValue(itm(0).AtmOfficer2_Branch) Is Nothing Then
                    Me.ddlatmo2branch.Items.FindByValue(itm(0).AtmOfficer2_Branch).Selected = True
                Else
                    Me.ddlatmo2branch.Items.FindByText(itm(0).branchname).Selected = True
                End If
            End If
            ds.Tables(0).DefaultView.RowFilter = " issecvehiclesharing = 1 or ishirvehiclesharing = 1 or ispubvehiclesharing = 1"
            Me.ddlvehiclebranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlvehiclebranch.DataBind()
            Me.ddlvehiclebranch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).vehicle_branch <> "" Then
                If Not Me.ddlvehiclebranch.Items.FindByValue(itm(0).vehicle_branch) Is Nothing Then
                    Me.ddlvehiclebranch.Items.FindByValue(itm(0).vehicle_branch).Selected = True
                Else
                    Me.ddlvehiclebranch.Items.FindByText(itm(0).branchname).Selected = True
                End If
            End If


            bindvehicle(ddlbranch.SelectedValue)
            bindroute(ddlbranch.SelectedValue)
            bindatmo(ddlbranch.SelectedValue)
            bindshift(ddlbranch.SelectedValue)
            bindeg(ddlbranch.SelectedValue)

            If Not ddltimezone.Items.FindByValue(itm(0).timezoneid) Is Nothing Then
                ddltimezone.Items.FindByValue(itm(0).timezoneid).Selected = True
            End If
            If Not ddlroute.Items.FindByValue(itm(0).routeid) Is Nothing Then
                ddlroute.Items.FindByValue(itm(0).routeid).Selected = True
            End If
            ddlroute.Enabled = False

            If Not ddlday.Items.FindByValue(itm(0).dayno) Is Nothing Then
                ddlday.Items.FindByValue(itm(0).dayno).Selected = True
            End If

            If Not ddlruntype.Items.FindByValue(itm(0).runtypeid) Is Nothing Then
                ddlruntype.Items.FindByValue(itm(0).runtypeid).Selected = True
            End If
	   ddlruntype.Enabled = False

           
            Dim runtypeid As Integer = itm(0).runtypeid
            Dim HatchType1 As String
            HatchType1 = itm(0).HatchType
            If runtypeid = 4 Then
                rowHatchHide.Visible = True
                If HatchType1 = "Top Hatch" Then
                    rdbtnTophatch1.Checked = True
                     bindAtmofficer1_Sharing(Me.ddlatmo1branch.SelectedItem.Value)
                ElseIf HatchType1 = "Bottom Hatch" Then
                    rdbtnBottomhatch2.Checked = True
                    Call bindAtmofficer1_bottomhtype(Me.ddlatmo1branch.SelectedItem.Value)
                ElseIf HatchType1 = "Both" Then
                    rdbtnBothhatch.Checked = True
                    Call bindAtmofficer1_bothtype(Me.ddlatmo1branch.SelectedItem.Value)
                End If
            Else
                ' ddlruntype.Items.FindByValue(itm(0).runtypeid).Selected = True
                rowHatchHide.Visible = False
            End If

            If runtypeid = 2 Or runtypeid = 4 Or runtypeid = 7 Then
                tratmoff1.Visible = True
                tratmoff2.Visible = True
                Submit3.Visible = True
                btnadhoatm.Visible = True
            ElseIf runtypeid = 6 Then

                Dim branchId As String = Session("BGVBranchID")
                If itm(0).iscitroute = 1 Then
                    If branchId = 1 Then
                        citRouteRow.Style("display") = "table-row"
                        Me.CITRouteCheckbox.Checked = True
                        tratmoff1.Visible = True
                        tratmoff2.Visible = True
                        Submit3.Visible = True
                        btnadhoatm.Visible = True
                    Else
                        citRouteRow.Style("display") = "none"
                        tratmoff1.Visible = False
                        tratmoff2.Visible = False
                        Submit3.Visible = False
                        btnadhoatm.Visible = False
                    End If
                End If

                If itm(0).isHolidayRun = 1 Then
                    Me.HolidayRunCheckbox.Checked = True

                Else
                    Me.HolidayRunCheckbox.Checked = False
                End If



                ''ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('" & ConfigurationManager.AppSettings("HrNaEmpId") & "');", True)
                'tratmoff1.Visible = False
                'tratmoff2.Visible = False
                'Submit3.Visible = False
                'btnadhoatm.Visible = False
            End If

                If Not ddlshift.Items.FindByValue(itm(0).shiftid) Is Nothing Then
                ddlshift.Items.FindByValue(itm(0).shiftid).Selected = True
            End If
            Me.txtstarttime.Text = itm(0).starttime
            Me.txtstoptime.Text = itm(0).endtime
            Me.txtrunno.Text = itm(0).runno

            If Not ddlescalationgroup.Items.FindByValue(itm(0).branchescalationid) Is Nothing Then
                ddlescalationgroup.Items.FindByValue(itm(0).branchescalationid).Selected = True
            End If
            If Not ddlvehicle.Items.FindByValue(itm(0).vehicleid) Is Nothing Then
                ddlvehicle.Items.FindByValue(itm(0).vehicleid).Selected = True
            End If
            If Not ddlatmoff1.Items.FindByValue(itm(0).atmofficer1empid) Is Nothing Then
                ddlatmoff1.Items.FindByValue(itm(0).atmofficer1empid).Selected = True
            End If

            If Not ddlatmoff2.Items.FindByValue(itm(0).atmofficer2empid) Is Nothing Then
                ddlatmoff2.Items.FindByValue(itm(0).atmofficer2empid).Selected = True
            End If
            txtremarks.Text = itm(0).remarks

            If runtypeid = 2 Then
                Me.RadioBtnlistdcv.Enabled = True

                lblAtmo1Star.Visible = False
                Rangevalidator7.Visible = False
                cvatmoff.Visible = False
                btnadhoatm.Visible = False
                Submit1.Visible = False

                If itm(0).isdcvroute = 1 Then
                    Me.RadioBtnlistdcv.Items.FindByText("Yes").Selected = True
                Else
                    Me.RadioBtnlistdcv.Items.FindByText("No").Selected = True
                End If
            Else
                lblAtmo1Star.Visible = True
                Rangevalidator7.Visible = True
                cvatmoff.Visible = True
                btnadhoatm.Visible = True
                Submit1.Visible = True

                Me.RadioBtnlistdcv.Enabled = False
                Me.RadioBtnlistdcv.Items.FindByText("No").Selected = True
            End If

            obj.Dispose()
            itm = Nothing
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal Vatm As Boolean, ByVal Satm As Boolean, ByVal adhocatm As Boolean)
            Dim objmr As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            ' Try
            If Page.IsValid = True Then
                If Not Me.RadioBtnlistdcv.SelectedItem Is Nothing Then


                    objmr.masterrunid = Request.QueryString("id")
                    objmr.branchid = ddlbranch.SelectedItem.Value
                    objmr.routeid = ddlroute.SelectedItem.Value
                    objmr.dayno = ddlday.SelectedItem.Value
                    objmr.timezoneid = ddltimezone.SelectedItem.Value
                    txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(IIf(ddlroute.SelectedItem.Value.Trim = 0, 0, ddlroute.SelectedItem.Text.Trim)) & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
                    objmr.runno = txtrunno.Text
                    objmr.shiftid = ddlshift.SelectedItem.Value
                    objmr.starttime = txtstarttime.Text.Trim
                    objmr.endtime = txtstoptime.Text.Trim
                    objmr.branchescalationid = ddlescalationgroup.SelectedItem.Value
                    objmr.vehicleid = ddlvehicle.SelectedItem.Value
                    objmr.isCITRoute = If(CITRouteCheckbox.Checked, 1, 0)
                    objmr.isHolidayRun = If(HolidayRunCheckbox.Checked, 1, 0)
                    If ddlruntype.SelectedValue = 2 Or ddlruntype.SelectedValue = 4 Or ddlruntype.SelectedValue = 7 Then
                        objmr.atmofficer1empid = ddlatmoff1.SelectedItem.Value
                        objmr.atmofficer2empid = ddlatmoff2.SelectedItem.Value
                    ElseIf ddlruntype.SelectedValue = 6 Then
                        If CITRouteCheckbox.Checked Then
                            objmr.atmofficer1empid = ddlatmoff1.SelectedItem.Value
                            objmr.atmofficer2empid = ddlatmoff2.SelectedItem.Value
                        Else

                            objmr.atmofficer1empid = Nothing
                            objmr.atmofficer2empid = Nothing
                        End If
                    End If
                    'objmr.atmofficer1empid = ddlatmoff1.SelectedItem.Value
                    'objmr.atmofficer2empid = ddlatmoff2.SelectedItem.Value
                    objmr.AtmOfficer1_Branch = ddlatmo1branch.SelectedItem.Value
                    objmr.AtmOfficer2_Branch = ddlatmo2branch.SelectedItem.Value
                    objmr.Vehicle_Branch = ddlvehiclebranch.SelectedItem.Value
                    objmr.runtypeid = ddlruntype.SelectedValue

                    objmr.remarks = txtremarks.Text
                    objmr.AddedBy = Session("UserId")
                    objmr.ModifiedBy = Session("UserId")
                    If objmr.runtypeid = 4 Then
                        If rdbtnTophatch1.Checked = True Then
                            objmr.HatchType = "Top Hatch"
                        ElseIf rdbtnBottomhatch2.Checked = True Then
                            objmr.HatchType = "Bottom Hatch"
                        ElseIf rdbtnBothhatch.Checked = True Then
                            objmr.HatchType = "Both"
                        End If
                    End If

                    If RadioBtnlistdcv.SelectedItem.Text = "Yes" Then
                        objmr.isDCVRoute = 1
                    Else
                        objmr.isDCVRoute = 0
                    End If

                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = objmr.Save()
                        If dVal >= 0 Then
                            If VReturn = True Then
                                Server.Transfer("mr.aspx")
                            Else
                                If objmr.runtypeid = 2 Or objmr.runtypeid = 4 Or objmr.runtypeid = 7 Then
                                    If Vatm = True Then
                                        Server.Transfer("mraddatm.aspx?mid=" & dVal)
                                    End If
                                    If Satm = True Then
                                        Server.Transfer("mraddstop.aspx?msid=" & dVal)
                                    End If
                                    If adhocatm = True Then
                                        Server.Transfer("mraddadhocrun.aspx?msid=" & dVal)
                                    End If
                                ElseIf objmr.runtypeid = 6 Then
                                    If Vatm = True Then
                                        Server.Transfer("../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & dVal)
                                    End If
                                    'If Satm = True Then
                                    '    Server.Transfer("mraddstop.aspx?msid=" & dVal)
                                    'End If
                                    If adhocatm = True Then
                                        Server.Transfer("../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & dVal)
                                    End If
                                End If
                            End If
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -2 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = objmr.Edit()
                        If dVal >= 0 Then
                            If VReturn = True Then
                                Server.Transfer("mr.aspx")
                            Else
                                If objmr.runtypeid = 2 Or objmr.runtypeid = 4 Or objmr.runtypeid = 7 Then
                                    If Vatm = True Or adhocatm = True Then
                                        Server.Transfer("mrupdateatm.aspx?flg=2&mid=" & Request.QueryString("id"))
                                    End If
                                    If Satm = True Then
                                        Server.Transfer("mrupdatestops.aspx?flg=2&msid=" & Request.QueryString("id"))
                                    End If
                                ElseIf objmr.runtypeid = 6 Then
                                    If Vatm = True Then
                                        Server.Transfer("../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & dVal)
                                    End If
                                    'If Satm = True Then
                                    '    Server.Transfer("mraddstop.aspx?msid=" & dVal)
                                    'End If
                                    If adhocatm = True Then
                                        Server.Transfer("../HolidayRun/HRMasterRun.aspx?flg=1&mid=" & dVal)
                                    End If
                                End If
                            End If
                            lblmessage.Text = REC_MODIDIED
                        ElseIf dVal = -2 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                Else
                    lblmessage.Text = "<b><i><font color=red size=2>Please select Is this dedicated Van route</font></i></b>"
                End If
            End If
                ' Catch ex As Exception
                '    Call TrapError(ex)
                '   Finally
                objmr.Dispose()
            '      End Try
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, False, False, False)
            ddlvehicle.SelectedIndex = 0
            ddlatmoff1.SelectedIndex = 0
            ddlatmoff2.SelectedIndex = 0

        End Sub

        Private Sub lbSave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, False, False, False)
        End Sub
        Private Sub Submit1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Submit1.Click
            SubmitValue(False, True, False, False)
        End Sub

        Private Sub Submit3_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Submit3.Click
            SubmitValue(False, False, True, False)
        End Sub
        Protected Sub btnadhoatm_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnadhoatm.Click
            SubmitValue(False, False, False, True)
        End Sub
        Protected Sub ddlvehiclebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlvehiclebranch.SelectedIndexChanged
            'If ddlvehiclebranch.SelectedIndex > 0 Then

            Call BindVehicle_Sharing(Me.ddlvehiclebranch.SelectedItem.Value)
            'Else
            'Call BindVehicle_Sharing(0)

            'End If

        End Sub
        Sub BindVehicle_Sharing(ByVal branchid As Integer)
            Dim objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim WhrClause As String = Nothing
            'If lblbranchid.Text <> branchid Then
            '    WhrClause = GetVehicleTypeSharing(branchid)
            'End If
            objvehicle.WhereClause = "where branchid=" & branchid & WhrClause
            objvehicle.OrderBy = " order by vehicleno"
            Me.ddlvehicle.DataSource = objvehicle.Getvehicle(True)
            Me.ddlvehicle.DataBind()

            objvehicle.Dispose()
        End Sub
        Protected Sub ddlatmo1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo1branch.SelectedIndexChanged
            'If ddlatmo1branch.SelectedIndex > 0 Then
            Call bindAtmofficer1_Sharing(Me.ddlatmo1branch.SelectedItem.Value)
            'Else
            'Call bindAtmofficer1_Sharing(0)
            'End If

        End Sub
        Sub bindAtmofficer1_Sharing(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Obj.WhereClause = "where branchid=" & branchid
            Dim ato As ArrayList
            ato = Obj.GetEmpforMRun(True)
            ddlatmoff1.DataSource = ato
            ddlatmoff1.DataBind()
            Obj.Dispose()
            'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            'objemp.OrderBy = " order by fname"
            'Me.ddlatmoff1.DataSource = objemp.Getbranchemployees(True)
            'Me.ddlatmoff1.DataBind()
            'objemp.Dispose()
        End Sub
        Sub bindAtmofficer1_bottomhtype(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Obj.WhereClause = "where branchid=" & branchid & " and (issnglock=1 or ismhlock=1)"
            Dim ato As ArrayList
            ato = Obj.GetEmpforMRunbottomhtyp(True)
            ddlatmoff1.DataSource = ato
            ddlatmoff1.DataBind()
            Obj.Dispose()
            'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            'objemp.OrderBy = " order by fname"
            'Me.ddlatmoff1.DataSource = objemp.Getbranchemployees(True)
            'Me.ddlatmoff1.DataBind()
            'objemp.Dispose()
        End Sub
        'Sub bindAtmofficer2_bottomhtype(ByVal branchid As Integer)
        '    Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
        '    Obj.WhereClause = "where branchid=" & branchid & " and issnglock=1 and ismhlock=1"
        '    Dim ato As ArrayList
        '    ato = Obj.GetEmpforMRunbottomhtyp(True)
        '    ddlatmoff2.DataSource = ato
        '    ddlatmoff2.DataBind()
        '    Obj.Dispose()
        '    'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        '    'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
        '    'objemp.OrderBy = " order by fname"
        '    'Me.ddlatmoff1.DataSource = objemp.Getbranchemployees(True)
        '    'Me.ddlatmoff1.DataBind()
        '    'objemp.Dispose()
        'End Sub
        Sub bindAtmofficer1_bothtype(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Obj.WhereClause = "where branchid=" & branchid & " and (issnglock=1 or ismhlock=1)"
            Dim ato As ArrayList
            ato = Obj.GetEmpforMRunbothtype(True)
            ddlatmoff1.DataSource = ato
            ddlatmoff1.DataBind()
            Obj.Dispose()
            'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            'objemp.OrderBy = " order by fname"
            'Me.ddlatmoff1.DataSource = objemp.Getbranchemployees(True)
            'Me.ddlatmoff1.DataBind()
            'objemp.Dispose()
        End Sub
        'Sub bindAtmofficer2_bothtype(ByVal branchid As Integer)
        '    Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
        '    Obj.WhereClause = "where branchid=" & branchid & " and issnglock=1 and ismhlock=1"
        '    Dim ato As ArrayList
        '    ato = Obj.GetEmpforMRunbothtype(True)
        '    ddlatmoff2.DataSource = ato
        '    ddlatmoff2.DataBind()
        '    Obj.Dispose()
        '    'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        '    'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
        '    'objemp.OrderBy = " order by fname"
        '    'Me.ddlatmoff1.DataSource = objemp.Getbranchemployees(True)
        '    'Me.ddlatmoff1.DataBind()
        '    'objemp.Dispose()
        'End Sub
        Protected Sub ddlatmo2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo2branch.SelectedIndexChanged
            'If ddlatmo2branch.SelectedIndex > 0 Then

            Call bindAtmofficer2_Sharing(Me.ddlatmo2branch.SelectedItem.Value)
            'Else
            '    Call bindAtmofficer2_Sharing(0)
            'End If

        End Sub
        Sub bindAtmofficer2_Sharing(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Obj.WhereClause = "where branchid=" & branchid
            Dim ato As ArrayList
            ato = Obj.GetEmpforMRun(True)
            ddlatmoff2.DataSource = ato
            ddlatmoff2.DataBind()

            'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            'objemp.OrderBy = " order by fname"
            'Me.ddlatmoff2.DataSource = objemp.Getbranchemployees(True)
            'Me.ddlatmoff2.DataBind()

            Obj.Dispose()
        End Sub

        Protected Sub ddlruntype_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlruntype.SelectedIndexChanged
            If Session("IsAddStopAllowed") = 1 Then

                If Me.ddlruntype.SelectedItem.Value = 4 Then
                        Me.Submit3.Visible = False
                    Else
                        Me.Submit3.Visible = True
                    End If
                End If
                If Me.ddlruntype.SelectedItem.Value = 2 Then
                Me.RadioBtnlistdcv.Enabled = True
                Me.RadioBtnlistdcv.ClearSelection()
            Else
                Me.RadioBtnlistdcv.Enabled = False
                Me.RadioBtnlistdcv.Items.FindByText("No").Selected = True
            End If
            If Me.ddlruntype.SelectedItem.Value = 4 Then
                rdbtnTophatch1.Checked = True
                rdbtnBottomhatch2.Checked = False
                rdbtnBothhatch.Checked = False
                rowHatchHide.Visible = True
            Else
                citRouteRow.Style("display") = "none"
                rowHatchHide.Visible = False
                Call bindAtmofficer1_Sharing(Me.ddlatmo1branch.SelectedItem.Value)
            End If
        End Sub

        Protected Sub rdbtnTophatch1_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnTophatch1.CheckedChanged
            Call bindAtmofficer1_Sharing(Me.ddlatmo1branch.SelectedItem.Value)
            'Call bindAtmofficer2_Sharing(Me.ddlatmo2branch.SelectedItem.Value)
        End Sub

        Protected Sub rdbtnBottomhatch2_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnBottomhatch2.CheckedChanged
            Call bindAtmofficer1_bottomhtype(Me.ddlatmo1branch.SelectedItem.Value)
            'Call bindAtmofficer2_bottomhtype(Me.ddlatmo2branch.SelectedItem.Value)
        End Sub

        Protected Sub rdbtnBothhatch_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnBothhatch.CheckedChanged
            Call bindAtmofficer1_bothtype(Me.ddlatmo1branch.SelectedItem.Value)
            'Call bindAtmofficer2_bothtype(Me.ddlatmo2branch.SelectedItem.Value)
        End Sub
        'Added by Wasim 
        Protected Sub ddlatmoff1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlatmoff1.SelectedIndexChanged
            
            ValidateATM()

        End Sub
        'Added by Wasim
        Private Sub ValidateATM()
            Dim objmr As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            ' Try

            objmr.vehicleid = ddlvehicle.SelectedValue
            objmr.atmofficer1empid = ddlatmoff1.SelectedValue
            objmr.atmofficer2empid = ddlatmoff2.SelectedValue
            objmr.dayno = ddlday.SelectedValue
            objmr.branchid = ddlbranch.SelectedValue
            objmr.WhereClause = "where branchid=" & objmr.branchid & " and dayno=" & objmr.dayno & " and (atmofficer1empid=" & objmr.atmofficer1empid & " or atmofficer2empid =" & objmr.atmofficer1empid & ")"
            Dim ds As DataSet
            ds = objmr.GetRunNoforvalidate()

            If ddlroute.Enabled = True Then
                Dim a As Integer
                a = objmr.ValidateAtmOfficer()
                If a > 0 Then
                    Dim message As String = "ATM officer is already assign to" & " " & ds.Tables(0).Rows(0)(0).ToString() & " Route!!! "
                    Dim sb As New System.Text.StringBuilder()
                    sb.Append("<script type = 'text/javascript'>")
                    sb.Append("window.onload=function(){")
                    sb.Append("alert('")
                    sb.Append(message)
                    sb.Append("')};")
                    sb.Append("</script>")
                    ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
                    ddlatmoff1.SelectedIndex = 0
                    Return
                Else
                    lblvalidateatm.Text = ""

                End If
            End If

            

        End Sub
        'Added by Wasim
        Private Sub ValidateATMVehicle()
            Dim objmr As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            ' Try

            objmr.vehicleid = ddlvehicle.SelectedValue
            objmr.dayno = ddlday.SelectedValue
            objmr.branchid = ddlbranch.SelectedValue

            objmr.WhereClause = "where branchid=" & objmr.branchid & " and dayno=" & objmr.dayno & "and vehicleid=" & objmr.vehicleid
            Dim ds As DataSet
            ds = objmr.GetRunNoforvalidate()

            If ddlroute.Enabled = True Then
                Dim a As Integer
                a = objmr.ValidateAtmVehicle()
                If a > 0 Then
                    Dim message As String = "Vehicle is already assign to" & " " & ds.Tables(0).Rows(0)(0).ToString() & " Route!!! "
                    Dim sb As New System.Text.StringBuilder()
                    sb.Append("<script type = 'text/javascript'>")
                    sb.Append("window.onload=function(){")
                    sb.Append("alert('")
                    sb.Append(message)
                    sb.Append("')};")
                    sb.Append("</script>")
                    ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
                    ddlvehicle.SelectedIndex = 0
                    Return
                Else
                    lblvalidateatm.Text = ""
                End If


            End If
	
'Added by Aakash
            If ddlroute.Enabled = False Then
                Dim a As Integer
                a = objmr.ValidateAtmVehicle()
                If a > 0 Then
                    Dim message As String = "Vehicle is already assign to" & " " & ds.Tables(0).Rows(0)(0).ToString() & " Route!!! "
                    Dim sb As New System.Text.StringBuilder()
                    sb.Append("<script type = 'text/javascript'>")
                    sb.Append("window.onload=function(){")
                    sb.Append("alert('")
                    sb.Append(message)
                    sb.Append("')};")
                    sb.Append("</script>")
                    ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
                    ddlvehicle.SelectedIndex = 0
                    Return
                Else
                    lblvalidateatm.Text = ""
                End If


            End If



        End Sub
        'Added by Wasim
        Private Sub ValidateATMOFF2()
            Dim objmr As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            ' Try

            objmr.atmofficer2empid = ddlatmoff2.SelectedValue
            objmr.dayno = ddlday.SelectedValue
            objmr.branchid = ddlbranch.SelectedValue

            objmr.WhereClause = "where branchid=" & objmr.branchid & " and dayno=" & objmr.dayno & " and (atmofficer2empid =" & objmr.atmofficer2empid & " or atmofficer1empid =" & objmr.atmofficer2empid & ")"
            Dim ds As DataSet
            ds = objmr.GetRunNoforvalidate()

            If ddlroute.Enabled = True Then
                Dim a As Integer
                a = objmr.ValidateAtmOfficer2()
                If a > 0 Then
                    Dim message As String = "ATM officer 2 is already assign to" & " " & ds.Tables(0).Rows(0)(0).ToString() & " Route!!!"
                    Dim sb As New System.Text.StringBuilder()
                    sb.Append("<script type = 'text/javascript'>")
                    sb.Append("window.onload=function(){")
                    sb.Append("alert('")
                    sb.Append(message)
                    sb.Append("')};")
                    sb.Append("</script>")
                    ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())
                    ddlatmoff2.SelectedIndex = 0
                    Return
                Else
                    lblvalidateatm.Text = ""

                End If
            End If



        End Sub
        Private Sub ValidateMasterRoute()
            'START - Added by wasim for route validate
            Dim objmr As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            ' Try

            objmr.branchid = ddlbranch.SelectedValue
            objmr.shiftid = ddlshift.SelectedValue
            objmr.dayno = ddlday.SelectedValue
            Dim ds As DataSet
            ds = objmr.ValidateRoute()

            ddlroute.DataSource = ds
            ddlroute.DataBind()
            ddlroute.Items.Insert(0, New ListItem("--Select--", "0"))
            'END - Added by wasim for route validate
        End Sub
       
        'Added by Wasim
        Protected Sub ddlday_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlday.SelectedIndexChanged
            If ddlday.SelectedIndex = 0 Then
                ValidateMasterRoute()
                txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(IIf(ddlroute.SelectedItem.Value.Trim = 0, 0, ddlroute.SelectedItem.Text.Trim)) & "/" & addzero(IIf(ddlshift.SelectedItem.Value.Trim = "", 0, ddlshift.SelectedItem.Value))
            Else
                txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(IIf(ddlroute.SelectedItem.Value.Trim = 0, 0, ddlroute.SelectedItem.Text.Trim)) & "/" & addzero(IIf(ddlshift.SelectedItem.Value.Trim = "", 0, ddlshift.SelectedItem.Value))
            End If


        End Sub
        'Added by Wasim
        Protected Sub ddlvehicle_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlvehicle.SelectedIndexChanged
            ValidateATMVehicle()
        End Sub
        'Added by Wasim
        Protected Sub ddlatmoff2_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlatmoff2.SelectedIndexChanged
            ValidateATMOFF2()
        End Sub

        Private Sub RadioBtnlistdcv_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RadioBtnlistdcv.SelectedIndexChanged
            If RadioBtnlistdcv.SelectedItem.Value = 1 Then
                lblAtmo1Star.Visible = False
                Rangevalidator7.Visible = False
                cvatmoff.Visible = False
                btnadhoatm.Visible = False
                Submit1.Visible = False
            Else
                lblAtmo1Star.Visible = True
                Rangevalidator7.Visible = True
                cvatmoff.Visible = True
                btnadhoatm.Visible = True
                Submit1.Visible = True

            End If
        End Sub
    End Class

End Namespace
