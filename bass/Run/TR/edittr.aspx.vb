Imports System.Data.SqlClient

Namespace BASS
    Public Class edittr
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Protected WithEvents cvetime As System.Web.UI.WebControls.CompareValidator
        'Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Private dVal As Integer

        Private G_routeid As Integer = 0
        Public HiredVan As Integer = 6
        Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")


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
        Protected WithEvents Submit1 As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents Submit2 As System.Web.UI.HtmlControls.HtmlInputButton
        ' Protected WithEvents Rangevalidator3 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Rangevalidator5 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Rangevalidator6 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Rangevalidator8 As System.Web.UI.WebControls.RangeValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            'Put user code to initialize the page here
            Dim retval As Integer
            Master.Page.Title = "Adhoc Run Creation"
            Try
                'Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                Editflg = 1

                'Response.Write(Page.Request.UrlReferrer)
                If Not Page.IsPostBack Then
                    rdidname.Visible = False
                    rdid.Visible = False
                    RadioBtnlistdcv.SelectedValue = 2
                    Session("vehiclebranchid") = Nothing
                    ddlbranch.Focus()
                    'ddlday.Attributes.Add("onchange", "getrunno();")
                    ddlshift.Attributes.Add("onchange", "getadhocrunno();")
                    ddlroute.Attributes.Add("onchange", "getadhocrunno();")
                    'txtrundate.Attributes.Add("onchange", "return getdateValidation" + "('txtrundate',' Adhoc Run Date ');")
                    txtrundate.Attributes.Add("onBlur", "return getdateValidationGT" + "('txtrundate',' Adhoc Run Date ')")
                    Me.lbsubmit.Attributes.Add("onClick", "return validate();")
                    'Me.lbSave.Attributes.Add("onClick", "return validate();")
                    'ddlroute.Attributes.Add("onchange", "getrunno();")
                    ' Adding new record
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    ' RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("edittr.aspx")




                    If retval > 0 Then
                        ' txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        DDatmoff1.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        DDatmoff2.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")


                        Me.ddldriver.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlgunman1.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlgunman2.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")


                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
                                lbltitle.Text = "You are adding Temp Run Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Me.lblmodifiedby.Text = "Added by"
                                txtrundate.Text = objcomm.getBritishFormatDate(Now.Date)
                                Me.txtstartdate.Text = objcomm.getBritishFormatDate(Now.Date)
                                'ddlday.Items.FindByValue(Now.DayOfWeek).Selected = True
                                bindbranch()
                                bindtimezone()
                                bindshift(-1)
                                bindeg(-1)
                                bindnotgeneratedroute(-1, "01/01/1900", G_routeid)
                                bindvehicle(-1)
                                bindatmo(-1)
                                binddriver(-1)
                                bindgunman(-1)
                                viewFlag = True
                                ddltimezone.Items.FindByValue(ConfigurationManager.AppSettings("TZ")).Selected = True
                                GetDayOfWeek()
                                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Value.Trim) & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
                            Else
                                viewFlag = False
                            End If

                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying Master Run Information"
                                Me.lblmodifiedby.Text = "Modified by"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                bindbranch()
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
                If viewFlag = False Then Server.Transfer("../../Blankpage.aspx")
            End Try
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindshift(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.BranchShift
            Obj.WhereClause = "where branchid=" & branchid
            Obj.OrderBy = " order by shiftname"
            ddlshift.DataSource = Obj.GetBranchShift(True)
            ddlshift.DataBind()
            Obj.Dispose()
        End Sub
        'Public Function bindroute(ByVal branchid As Integer)
        '    Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
        '    Obj.WhereClause = "where branchid=" & branchid
        '    Obj.OrderBy = " order by routeno "
        '    ddlroute.DataSource = Obj.Get_BranchRoute(True)
        '    ddlroute.DataBind()
        '    Obj.Dispose()
        'End Function
        Sub bindtimezone()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.timezone
            Obj.OrderBy = " order by timezone"
            ddltimezone.DataSource = Obj.Gettimezone(True)
            ddltimezone.DataBind()
            Obj.Dispose()
        End Sub
        Sub bindeg(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.escalation
            Obj.WhereClause = "where branchid=" & branchid
            Obj.OrderBy = " order by escalationno"
            ddlescalationgroup.DataSource = Obj.Getescalation(True)
            ddlescalationgroup.DataBind()
            Obj.Dispose()
        End Sub
        Public Sub bindroute(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Obj.WhereClause = "where branchid=" & branchid & " and routeid not in (select distinct routeid from T_DailyRun where branchid= " & branchid & " and rundate <= '" & objcomm.GetUSFormatDate(txtrundate.Text) & "' and isclose=0 union select distinct routeid from T_MasterRun where  branchid= " & branchid & " and dayno = " & Me.HdDay.Value.Trim & ")"
            Obj.OrderBy = " order by routeno "
            ddlroute.DataSource = Obj.Get_BranchRouteNotInMR(True)
            ddlroute.DataBind()
            Obj.Dispose()
        End Sub

        Public Sub bindnotgeneratedroute(ByVal branchid As Integer, ByVal rundate As Date, ByVal routeid As Integer)
            ddlroute.Items.Clear()
            ddlroute.DataSource = GetRunNo(branchid, rundate, routeid, "SP_GetNotGeneratedRouteForHistoricRun")
            ddlroute.DataBind()
            ddlroute.Items.Insert(0, "--Select--")
            'Obj.Dispose()
        End Sub

        Private Function GetRunNo(ByVal branchid As String, ByVal rundate As Date, ByVal routeid As Integer, ByVal SP_Name As String) As DataSet
            Dim sqlparam(3) As SqlParameter
            Dim ds As New DataSet
            sqlparam(0) = New SqlParameter("@branchid", branchid)
            sqlparam(1) = New SqlParameter("@rundate", rundate)
            sqlparam(2) = New SqlParameter("@routeid", routeid)
            sqlparam(3) = New SqlParameter("@runno", HdDay.Value)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, SP_Name, sqlparam)
            Return ds
        End Function

        Public Function GetBranchWiseImagedcv(ByVal branchid As Int32, ByVal SP_Name As String) As DataSet
            Dim sqlparam(0) As SqlParameter
            Dim ds As New DataSet
            sqlparam(0) = New SqlParameter("@branchid", branchid)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, SP_Name, sqlparam)
            Return ds
        End Function

        Sub bindvehicle(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by vehicleno"
            'ddlvehicle.DataSource = Obj.Getvehicle(True)
            'ddlvehicle.DataBind()
            'Obj.Dispose()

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
        End Sub
        Sub bindatmo(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            'Obj.WhereClause = "where branchid=" & branchid
            'Dim ato As ArrayList
            'Obj.OrderBy = " order by fname"
            'ato = Obj.GetEmpforMRun(True)
            'ddlatmoff1.DataSource = ato
            'ddlatmoff1.DataBind()
            'ddlatmoff2.DataSource = ato
            'ddlatmoff2.DataBind()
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

            Obj.Dispose()
        End Sub
        Sub binddriver(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources

            Dim ds As New DataSet
            objsharedresources.WhereClause = " where t_sharedresources.branchid = " & branchid
            ds = objsharedresources.GetSharedBranch(False)
            ds.Tables(0).DefaultView.RowFilter = " isdriversharing = 1"
            Me.ddldriverbranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddldriverbranch.DataBind()



            If branchid > 0 Then
                Me.ddldriverbranch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
            Else
                Me.ddldriverbranch.Items.Insert(0, New ListItem("--Select--", 0))
            End If
            If ddlbranch.SelectedItem.Text <> "" Then

                Me.ddldriverbranch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                Call BindDriver_Sharing(ddlbranch.SelectedValue)

            End If
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by fname"
            'ddldriver.DataSource = Obj.GetEmpDriver(True)
            'ddldriver.DataBind()

            'Obj.Dispose()
        End Sub
        Sub bindgunman(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by fname"
            'ddlgunman1.DataSource = Obj.GetEmpGunman(True)
            'ddlgunman1.DataBind()
            'ddlgunman2.DataSource = Obj.GetEmpGunman(True)
            'ddlgunman2.DataBind()
            'Obj.Dispose()
            Dim ds As New DataSet
            objsharedresources.WhereClause = " where t_sharedresources.branchid = " & branchid
            ds = objsharedresources.GetSharedBranch(False)
            ds.Tables(0).DefaultView.RowFilter = " isgunmansharing = 1"
            Me.ddlgunman1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlgunman1branch.DataBind()


            Me.ddlgunman2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlgunman2branch.DataBind()


            If branchid > 0 Then
                Me.ddlgunman1branch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
                Me.ddlgunman2branch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
            Else
                Me.ddlgunman2branch.Items.Insert(0, New ListItem("--Select--", 0))
                Me.ddlgunman1branch.Items.Insert(0, New ListItem("--Select--", 0))
            End If
            If ddlbranch.SelectedItem.Text <> "" Then

                Me.ddlgunman1branch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                Me.ddlgunman2branch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                Call BindGunman1_Sharing(ddlbranch.SelectedValue)
                Call BindGunman2_Sharing(ddlbranch.SelectedValue)

            End If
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
            If ddlshift.SelectedItem.Text <> "--Select--" Then
                Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Shift
                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.shiftCollection
                Obj.WhereClause = "where shiftid=" & ddlshift.SelectedItem.Value.Trim
                itm = Obj.Getshift()
                Me.txtstarttime.Text = itm(0).starttime
                Me.txtstoptime.Text = itm(0).endtime
                itm = Nothing
                txtrunno.Text = Me.HdDay.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
            Else
                txtrunno.Text = Me.HdDay.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & "0"
            End If

        End Sub
        Private Sub Submit1_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Submit1.ServerClick
            SubmitValue(False, True)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged

            Dim ds As New DataSet
            ds = GetBranchWiseImagedcv(Me.ddlbranch.SelectedItem.Value, "GetBranchWiseImage")

         If ds.Tables(0).Rows.Count > 0 Then
                If (ds.Tables(0).Rows(0)("isDCVRouteActivated").ToString() = "True") Then
                    rdidname.Visible = True
                    rdid.Visible = True
                    RadioBtnlistdcv.SelectedValue = 2
                End If
            Else
                rdidname.Visible = False
                rdid.Visible = False
            End If
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Session("vehiclebranchid") = Me.ddlbranch.SelectedItem.Value
            bindshift(ddlbranch.SelectedValue)
            bindroute(ddlbranch.SelectedValue)
            bindeg(ddlbranch.SelectedValue)
            bindvehicle(ddlbranch.SelectedValue)
            bindatmo(ddlbranch.SelectedValue)
            binddriver(ddlbranch.SelectedValue)
            bindgunman(ddlbranch.SelectedValue)
            bindnotgeneratedroute(ddlbranch.SelectedValue, ObjCommon.GetUSFormatDate(txtrundate.Text), G_routeid)

            Dim currentdate As Date = DateTime.Now.Date
            Dim monthday As Integer = DateTime.Now.Day
            Dim fromdate As Date
            Dim todate As Date
            If monthday = 1 Then
                fromdate = DateAdd(DateInterval.Month, -monthday, currentdate)
                todate = DateAdd(DateInterval.Day, -1, currentdate)

            Else

                fromdate = DateAdd(DateInterval.Day, -(monthday - 1), currentdate)

                todate = DateAdd(DateInterval.Day, -1, currentdate)

            End If

            GetOpenAdocRoute(ddlbranch.SelectedValue, fromdate, todate)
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

            obj.WhereClause = " where masterrunid = " & Request.QueryString("id")
            itm = obj.GetMasterRun()

            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            bindvehicle(ddlbranch.SelectedValue)
            bindroute(ddlbranch.SelectedValue)
            bindatmo(ddlbranch.SelectedValue)
            bindshift(ddlbranch.SelectedValue)
            bindeg(ddlbranch.SelectedValue)

            If Not ddltimezone.Items.FindByValue(itm(0).timezoneid) Is Nothing Then
                ddltimezone.Items.FindByValue(itm(0).timezoneid).Selected = True
            End If

            'If Not ddlday.Items.FindByValue(itm(0).dayno) Is Nothing Then
            '    ddlday.Items.FindByValue(itm(0).dayno).Selected = True
            'End If

            If Not ddlshift.Items.FindByValue(itm(0).shiftid) Is Nothing Then
                ddlshift.Items.FindByValue(itm(0).shiftid).Selected = True
            End If
            Me.txtstarttime.Text = itm(0).starttime
            Me.txtstoptime.Text = itm(0).endtime
            Me.txtrunno.Text = itm(0).runno
            If Not ddlroute.Items.FindByValue(itm(0).routeid) Is Nothing Then
                ddlroute.Items.FindByValue(itm(0).routeid).Selected = True
            End If
            ddlroute.Enabled = False
            If Not ddlescalationgroup.Items.FindByValue(itm(0).branchescalationid) Is Nothing Then
                ddlescalationgroup.Items.FindByValue(itm(0).branchescalationid).Selected = True
            End If
            If Not ddlvehicle.Items.FindItemByValue(itm(0).vehicleid) Is Nothing Then
                ddlvehicle.Items.FindItemByValue(itm(0).vehicleid).Selected = True
            End If
            If Not DDatmoff1.Items.FindByValue(itm(0).atmofficer1empid) Is Nothing Then
                ddlatmo1branch.Items.FindByValue(itm(0).atmofficer1empid).Selected = True
            End If

            If Not DDatmoff2.Items.FindByValue(itm(0).atmofficer2empid) Is Nothing Then
                DDatmoff2.Items.FindByValue(itm(0).atmofficer2empid).Selected = True
            End If
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal Vatm As Boolean)

            Dim objtr As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objtr.starttime = objcommon.GetUSFormatDate(txtstartdate.Text & "  " & txtstarttime.Text)
            objtr.endtime = objcommon.GetUSFormatDate(txtstopdate.Text & "  " & txtstoptime.Text)
            Dim a1 As DateTime = objtr.starttime
            Dim b1 As DateTime = objtr.endtime
            Try
                If Page.IsValid = True Then
                    If txtstartdate.Text = txtstopdate.Text Then
                        If a1.TimeOfDay <= b1.TimeOfDay Then

                            objtr.dailyrunid = Request.QueryString("id")
                            objtr.branchid = ddlbranch.SelectedItem.Value
                            'objtr.dayno = ddlday.SelectedItem.Value
                            objtr.dayno = Me.HdDay.Value
                            objtr.timezoneid = ddltimezone.SelectedItem.Value
                            '''''txtrunno.Text = "8/" & ddlday.SelectedItem.Value.Trim & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
                            txtrunno.Text = Me.HdDay.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
                            objtr.runno = txtrunno.Text
                            objtr.shiftid = ddlshift.SelectedItem.Value
                            objtr.starttime = objcommon.GetUSFormatDate(txtstartdate.Text & "  " & txtstarttime.Text)
                            objtr.endtime = objcommon.GetUSFormatDate(txtstopdate.Text & "  " & txtstoptime.Text)
                            objtr.branchescalationid = ddlescalationgroup.SelectedItem.Value


                            objtr.AtmOfficer1_Branch = Me.ddlatmo1branch.SelectedItem.Value
                            objtr.AtmOfficer2_Branch = Me.ddlatmo2branch.SelectedItem.Value
                            objtr.Vehicle_Branch = Me.ddlvehiclebranch.SelectedItem.Value
                            objtr.Driver_Branch = Me.ddldriverbranch.SelectedItem.Value
                            objtr.Gunman1_Branch = Me.ddlgunman1branch.SelectedItem.Value
                            objtr.Gunman2_Branch = Me.ddlgunman2branch.SelectedItem.Value

                            ' objtr.vehicleid = ddlvehicle.SelectedItem.Value

                            If ddlvehicle.Items.Count = 1 Then

                                objtr.vehicleid = 0
                            Else
                                objtr.vehicleid = ddlvehicle.SelectedItem.Value
                            End If




                            objtr.atmofficer1empid = Me.DDatmoff1.SelectedItem.Value
                            objtr.atmofficer2empid = Me.DDatmoff2.SelectedItem.Value
                            objtr.driver = ddldriver.SelectedItem.Value
                            objtr.gunman1 = ddlgunman1.SelectedItem.Value
                            objtr.gunman2 = ddlgunman2.SelectedItem.Value
                            'objtr.vehicleid = ddlvehicle.SelectedItem.Value
                            'objtr.atmofficer1empid = ddlatmoff1.SelectedItem.Value
                            'objtr.atmofficer2empid = ddlatmoff2.SelectedItem.Value
                            'objtr.driver = ddldriver.SelectedItem.Value
                            'objtr.gunman1 = ddlgunman1.SelectedItem.Value
                            'objtr.gunman2 = ddlgunman2.SelectedItem.Value
                            objtr.rundate = objcommon.GetUSFormatDate(txtrundate.Text)
                            objtr.runamt = IIf(txtrunamt.Text.Trim = "", 0, txtrunamt.Text.Trim)
                            objtr.routeid = ddlroute.SelectedItem.Value
                            objtr.remarks = txtremarks.Text
                            objtr.reasonid = ConfigurationManager.AppSettings("AdhocReasonId")
                            objtr.AddedBy = Session("UserId")
                            objtr.ModifiedBy = Session("UserId")
                            objtr.IsDCVRouteid = RadioBtnlistdcv.SelectedItem.Value
                            objtr.kmout = Me.txtkmout.Text
                            If Editflg = 1 Or Editflg = 3 Then
                                dVal = objtr.Save()
                                If dVal >= 0 Then
                                    If Vatm = True Then
                                        Server.Transfer("mraddatm.aspx?mid=" & dVal)
                                    End If
                                    lblmessage.Text = REC_ADDED
                                    Me.ddlbranch.Enabled = False
                                ElseIf dVal = -2 Then
                                    lblmessage.Text = REC_EXISTS
                                ElseIf dVal = -3 Then
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = "KM Out Reading & Previous KM Reading Should be same."
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            ElseIf Request.QueryString("flg") = 2 Then
                                dVal = objtr.Edit()
                                If dVal >= 0 Then
                                    If Vatm = True Then
                                        Server.Transfer("mrupdateatm.aspx?flg=2&mid=" & Request.QueryString("id"))
                                    End If
                                    lblmessage.Text = REC_MODIDIED
                                ElseIf dVal = -2 Then
                                    lblmessage.Text = REC_EXISTS
                                ElseIf dVal = -3 Then
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = "KM Out Reading & Previous KM Reading Should be same."
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            End If
                        Else
                            ClientScript.RegisterStartupScript(Me.GetType(), "AlertScript", "alert('Start Date and Time should not be less than or greater than stop Date and Time.');", True)

                        End If
                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "AlertScript", "alert('Start Date and Time should not be less than or greater than stop Date and Time.');", True)
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        objtr.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Response.Redirect("../../default.aspx")
                        End If
                    End If
                End If
                objtr.Dispose()
            End Try

        End Sub

        Public Sub GetDayOfWeek()
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dw As Integer
            Dim rundate As Date
            rundate = ObjCommon.GetUSFormatDate(txtrundate.Text)
            dw = rundate.DayOfWeek
            Me.LblDay.Text = rundate.DayOfWeek.ToString
            Me.HdDay.Value = rundate.DayOfWeek

            If HdDay.Value = 0 Then
                HdDay.Value = 7
            Else
                HdDay.Value = HdDay.Value
            End If
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Dim starttime As String = objcommon.GetUSFormatDate(txtstartdate.Text & "  " & txtstarttime.Text)
            Dim endtime As String = objcommon.GetUSFormatDate(txtstopdate.Text & "  " & txtstoptime.Text)
            Dim startdatetime As DateTime = CType(starttime, DateTime)
            Dim enddatetime As DateTime = CType(endtime, DateTime)
            Dim difftime As Int32 = DateDiff(DateInterval.Minute, startdatetime, enddatetime)
            If difftime <= 10080 Then

                If difftime >= 720 Or difftime <= 10080 Then

                    SubmitValue(False, False)

                End If

            Else
                lblmessage.Text = "Your route is taking more than 7 days. So you cannot create the route."
            End If
            ddlvehicle.SelectedItemIndex = 0
            DDatmoff1.SelectedIndex = 0
            DDatmoff2.SelectedIndex = 0
            ddldriver.SelectedIndex = 0
            ddlgunman1.SelectedIndex = 0
            ddlgunman2.SelectedIndex = 0
        End Sub
        Private Sub lbSave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Dim starttime As String = objcommon.GetUSFormatDate(txtstartdate.Text & "  " & txtstarttime.Text)
            Dim endtime As String = objcommon.GetUSFormatDate(txtstopdate.Text & "  " & txtstoptime.Text)
            Dim startdatetime As DateTime = CType(starttime, DateTime)
            Dim enddatetime As DateTime = CType(endtime, DateTime)
            Dim difftime As Int32 = DateDiff(DateInterval.Minute, startdatetime, enddatetime)
            If difftime <= 10080 Then

                If difftime >= 720 Or difftime <= 10080 Then

                    SubmitValue(True, False)

                End If

            Else

                lblmessage.Text = "Your route is takeing more than 7 days. So you cannot create the route."

            End If
        End Sub

        Protected Sub ddlatmo2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo2branch.SelectedIndexChanged
            'If ddlatmo2branch.SelectedIndex > 0 Then

            Call bindAtmofficer2_Sharing(Me.ddlatmo2branch.SelectedItem.Value)
            'Else
            '    Call bindAtmofficer2_Sharing(0)
            'End If

        End Sub
        Sub bindAtmofficer2_Sharing(ByVal branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            objemp.OrderBy = " order by fname"
            Me.DDatmoff2.DataSource = objemp.Getbranchemployees(True)
            Me.DDatmoff2.DataBind()

            objemp.Dispose()
        End Sub
        Protected Sub ddlatmo1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo1branch.SelectedIndexChanged
            'If ddlatmo1branch.SelectedIndex > 0 Then
            Call bindAtmofficer1_Sharing(Me.ddlatmo1branch.SelectedItem.Value)
            'Else
            '    Call bindAtmofficer1_Sharing(0)
            'End If

        End Sub
        Sub bindAtmofficer1_Sharing(ByVal branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            objemp.OrderBy = " order by fname"
            Me.DDatmoff1.DataSource = objemp.Getbranchemployees(True)
            Me.DDatmoff1.DataBind()

            objemp.Dispose()
        End Sub
        Protected Sub ddlvehiclebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlvehiclebranch.SelectedIndexChanged
            'If ddlvehiclebranch.SelectedIndex > 0 Then

            Call BindVehicle_Sharing(Me.ddlvehiclebranch.SelectedItem.Value)

            'Else
            '    Call BindVehicle_Sharing(0)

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
        Protected Sub ddldriverbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddldriverbranch.SelectedIndexChanged


            Call BindDriver_Sharing(Me.ddldriverbranch.SelectedItem.Value)


        End Sub
        Private Sub BindDriver_Sharing(ByVal BranchId As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where branchid=" & BranchId
            objemp.WhereClause = "where isdriverrole=1 and statusid = 36 and branchid=" & BranchId
            objemp.OrderBy = " order by fname"
            Me.ddldriver.DataSource = objemp.Getbranchemployees(True)
            Me.ddldriver.DataBind()

            objemp.Dispose()

        End Sub
        Protected Sub ddlgunman1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgunman1branch.SelectedIndexChanged
            'If ddlgunman1branch.SelectedIndex > 0 Then

            Call BindGunman1_Sharing(Me.ddlgunman1branch.SelectedItem.Value)
            'Else
            '    Call BindGunman1_Sharing(0)
            'End If

        End Sub

        Protected Sub ddlgunman2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgunman2branch.SelectedIndexChanged
            'If ddlgunman2branch.SelectedIndex > 0 Then

            Call BindGunman2_Sharing(Me.ddlgunman2branch.SelectedItem.Value)
            'Else
            '    Call BindGunman2_Sharing(0)
            'End If

        End Sub
        Private Sub BindGunman1_Sharing(ByVal BranchId As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and branchid=" & BranchId & " and (isgunmanrole=1 or IsUnArmedRole=1 )"
            objemp.OrderBy = " order by fname"
            Me.ddlgunman1.DataSource = objemp.Getbranchemployees(True)
            Me.ddlgunman1.DataBind()

            objemp.Dispose()
        End Sub

        Private Sub BindGunman2_Sharing(ByVal BranchId As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and branchid=" & BranchId & " and (isgunmanrole=1 or IsUnArmedRole=1) "
            objemp.OrderBy = " order by fname"
            Me.ddlgunman2.DataSource = objemp.Getbranchemployees(True)
            Me.ddlgunman2.DataBind()

            objemp.Dispose()
        End Sub


        Protected Sub ddlvehicle_SelectionChanged(sender As Object, e As Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs) Handles ddlvehicle.SelectionChanged
            Dim vechid As Integer
            vechid = Convert.ToInt32(ddlvehicle.SelectedItem.Value)
            hdnselectedvehicleid.Value = vechid
            GetVendor(vechid)
            GetVehicleDetails(vechid)
            ddldriver.SelectedIndex = 0
            ddlgunman1.SelectedIndex = 0
            ddlgunman2.SelectedIndex = 0
            If Me.hdnvehicletypeid.Value <> PublicTransport Then
                If Me.hdnvehicletypeid.Value = SecurityVan Or Me.hdnvehicletypeid.Value = HiredVan Then
                    If Me.ddlvehicle.SelectedItem.Text <> "--Select--" Then
                        If CheckVehicleUsedInLastRoute(vechid, ddlvehicle.SelectedItem.Text) = True Then
                            Me.lblvehicletype.Text = ""
                            Me.lblvendor.Text = ""
                            hdnselectedvehicleid.Value = 0
                            Me.ddlvehicle.ClearSelection()
                            AlertMessagebox.Show()
                            Return
                        End If
                    End If
                End If

                Me.txtkmout.Enabled = True
                Me.txtkmout.Text = Nothing
                Me.rfvkmout.Enabled = True
                Me.rvtxtkmout.Enabled = True
                GetMaxKm(vechid)
                If Me.hdnvehicletypeid.Value = 3 Then
                    ddlgunman1.Enabled = False
                    ddlgunman1branch.Enabled = False
                    ddlgunman2branch.Enabled = False
                    ddlgunman2.Enabled = False
                    ddldriverbranch.Enabled = False
                Else
                    ddlgunman1.Enabled = True
                    ddlgunman1branch.Enabled = True
                    ddlgunman2branch.Enabled = True
                    ddlgunman2.Enabled = True
                    ddldriverbranch.Enabled = True

                End If
            Else

                Me.txtkmout.Enabled = False

                Me.txtkmout.Text = "N/A"

                Label3.Visible = True

                Rangevalidator3.Visible = False
                Me.rfvkmout.Enabled = False
                Me.rvtxtkmout.Enabled = False
            End If
        End Sub
        Sub GetMaxKm(ByVal vechid As String)
            Dim objdratm As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            '''''SELECT isnull(MAX(kmin),0) AS 'Max' FROM  v_GetVechicleLastKmInReading  where vehicleid = '0 and rundate < '1/16/2009'
            '' where vehicleid = 264 and rundate < '4/1/2009'
            objdratm.OrderBy = " order by rundate desc, kmin desc"
            objdratm.WhereClause = " where vehicleid = " & vechid & " and isclose = 1 and rundate < ='" & objcommon.GetUSFormatDate(txtrundate.Text).ToString("MM/dd/yyyy") & "'" & objdratm.OrderBy

            ''objdratm.WhereClause = " where vehicleid = '" & vechid '& " and rundate < "

            Dim objreder As SqlDataReader = objdratm.GetMaxKm()

            If objreder.HasRows Then
                Do While objreder.Read()
                    Dim max As Integer
                    max = objreder(0)
                    Me.txtkmout.Text = max
                    Me.txtkmout1.Value = max

                    If Me.hdnvehicletypeid.Value = 1 Then
                        If max = 0 Then
                            Me.txtkmout.Enabled = True
                        Else
                            Me.txtkmout.Enabled = False
                        End If
                    Else
                        Me.txtkmout.Enabled = True
                    End If



                Loop
            Else
                Me.txtkmout.Text = "0"
            End If
            objreder.Close()
            objdratm.Dispose()
            objcommon.Dispose()
        End Sub
        Private Function CheckVehicleUsedInLastRoute(ByVal vehicleid As Integer, ByVal vehicleno As String) As Boolean
            Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
            Using con As SqlConnection = New SqlConnection(constring)
                Using cmd As SqlCommand = New SqlCommand("procIsVehicleUsedLastRoute", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@dailyrunid", Request.QueryString("id"))
                    cmd.Parameters.AddWithValue("@vehicleid", vehicleid)
                    cmd.Parameters.AddWithValue("@vehicleno", vehicleno)
                    cmd.Parameters.AddWithValue("@rundate", Me.txtrundate.Text)
                    cmd.Parameters.AddWithValue("@screen", "NEW ADHOC")
                    cmd.Parameters.Add("@retStatus", SqlDbType.VarChar, 25)
                    cmd.Parameters("@retStatus").Direction = ParameterDirection.Output
                    cmd.Parameters.Add("@retMessage", SqlDbType.VarChar, 1000)
                    cmd.Parameters("@retMessage").Direction = ParameterDirection.Output
                    con.Open()
                    cmd.ExecuteNonQuery()
                    con.Close()

                    If cmd.Parameters("@retStatus").Value = "Validation" Or cmd.Parameters("@retStatus").Value = "Failed" Then
                        lblvcb.Text = "Error"
                        lblerrormessge.Text = cmd.Parameters("@retMessage").Value
                        Return True
                    Else
                        Return False
                    End If
                End Using
            End Using
            objCommon.Dispose()


        End Function
        Private Sub GetVendor(ByVal vehicleid As Integer)

            Dim objvehicle As New BrinksArya.BusinessLogicLayer.Vehicles
            Dim vehiclecoll As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            objvehicle.WhereClause = " where vehicleid=" & vehicleid
            vehiclecoll = objvehicle.GetVehicle()

            If vehiclecoll.Count <> 0 Then
                Me.lblvendor.Text = "Vendor :- " & vehiclecoll(0).vendorname
                Me.hdnvendor.Value = vehiclecoll(0).vendorid
                Me.lblvehicletype.Text = "Vehicle Type :- " & vehiclecoll(0).vehicleoption
                Me.hdnvehicletypeid.Value = vehiclecoll(0).vehicleoptionid

            End If

            'sda.Close()
            objvehicle.Dispose()
        End Sub


        Private Sub GetOpenAdocRoute(ByVal BranchId As Integer, ByVal fromdate As DateTime, ByVal todate As DateTime)

            Dim sqlparams(2) As SqlParameter
            sqlparams(0) = New SqlParameter("@branchid", BranchId)
            sqlparams(1) = New SqlParameter("@fromdate", fromdate)
            sqlparams(2) = New SqlParameter("@todate", todate)
            Dim ddadoc As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..sp_OpenAdhocroute", sqlparams)


            If ddadoc.Tables(0).Rows.Count > 0 Then

                gvopenadhoc.DataSource = ddadoc.Tables(0)
                gvopenadhoc.DataBind()
                ModalPopupExtender1.Show()
                lbsubmit.Disabled = True
                lbSave.Disabled = True
            Else

                ModalPopupExtender1.Hide()
                lbsubmit.Disabled = False
                lbSave.Disabled = False
            End If





        End Sub
        'Method is for checking that selected ATM Officer is already assign or not for same rundate
        Private Sub CheckATMOfficerExistence(AtmOff As Integer, Branch As Integer, ATMOffNo As Integer, Name As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim ds As DataSet
            Dim ATMOffva As Integer
            obj.rundate = txtrundate.Text
            obj.atmofficer1empid = AtmOff
            obj.branchid = Branch

            ATMOffva = ATMOffNo
            ds = obj.GetATMOfficerCountForDailyRunonDate()
            If (ds.Tables.Count > 0) Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    Dim activityGuids As New List(Of String)()
                    For Each row As DataRow In ds.Tables(0).Rows

                        activityGuids.Add(Convert.ToString(row.Item("routeid")))

                    Next
                    Dim routids As String = [String].Join(",", activityGuids.ToArray())
                    Dim massage As String = Name & " is already assign to Route " + routids
                    ScriptManager.RegisterStartupScript(Page, Page.GetType, Guid.NewGuid().ToString(), "alert('" & massage & "')", True)
                    Select Case ATMOffva

                        Case 1
                            bindAtmofficer1_Sharing(Branch)
                        Case 2
                            bindAtmofficer2_Sharing(Branch)
                        Case 3
                            BindDriver_Sharing(Branch)
                        Case 4
                            BindGunman1_Sharing(Branch)
                        Case 5
                            BindGunman2_Sharing(Branch)
                    End Select

                    Return
                End If

            End If
        End Sub

        Protected Sub DDatmoff1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles DDatmoff1.SelectedIndexChanged
            CheckATMOfficerExistence(DDatmoff1.SelectedValue, ddlatmo1branch.SelectedValue, 1, DDatmoff1.SelectedItem.Text)
        End Sub


        Protected Sub DDatmoff2_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles DDatmoff2.SelectedIndexChanged
            CheckATMOfficerExistence(DDatmoff2.SelectedValue, ddlatmo2branch.SelectedValue, 2, DDatmoff2.SelectedItem.Text)
        End Sub

        Protected Sub ddldriver_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddldriver.SelectedIndexChanged
            CheckATMOfficerExistence(ddldriver.SelectedValue, ddldriverbranch.SelectedValue, 3, ddldriver.SelectedItem.Text)
        End Sub

        Protected Sub ddlgunman1_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlgunman1.SelectedIndexChanged
            CheckATMOfficerExistence(ddlgunman1.SelectedValue, ddlgunman1branch.SelectedValue, 4, ddlgunman1.SelectedItem.Text)
        End Sub

        Protected Sub ddlgunman2_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlgunman2.SelectedIndexChanged
            CheckATMOfficerExistence(ddlgunman2.SelectedValue, ddlgunman2branch.SelectedValue, 5, ddlgunman2.SelectedItem.Text)
        End Sub

        Private Sub GetVehicleDetails(ByVal vehicleid As Integer)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim ds As DataSet

            obj.rundate = txtrundate.Text
            obj.vehicleno = vehicleid
            obj.branchid = ddlbranch.SelectedValue

            ds = obj.GetVehicleCountForDailyRun()
            If (ds.Tables.Count > 0) Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    Dim activityGuids As New List(Of String)()
                    For Each row As DataRow In ds.Tables(0).Rows

                        activityGuids.Add(Convert.ToString(row.Item("routeid")))

                    Next
                    Dim routids As String = [String].Join(",", activityGuids.ToArray())
                    Dim massage As String = "Vehicle is already assign to Route " + routids
                    ScriptManager.RegisterStartupScript(Page, Page.GetType, Guid.NewGuid().ToString(), "alert('" & massage & "')", True)
                    ddlvehicle.SelectedItemIndex = 0
                End If
            End If

        End Sub
    End Class
End Namespace
