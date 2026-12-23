Imports System.Data.SqlClient

Namespace BASS
    Public Class edithr
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Protected WithEvents cvetime As System.Web.UI.WebControls.CompareValidator
        'Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Public ReadOnly ONLY_INTEGERJS As String = "javascript:if((event.keyCode < 45) ||(event.keyCode > 57)){alert('Only Enter INTEGER');event.returnValue = false;}"

        Private dVal As Integer = -100
        Private deVal As Integer

        Private Update As Boolean

        Private G_routeid As Integer = 0
        Private Vech As String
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
        ' Protected WithEvents Rangevalidator8 As System.Web.UI.WebControls.RangeValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            'Put user code to initialize the page here
            Dim retval As Integer
            Master.Page.Title = "Historical Adhoc Run Creation"
            Try
                Editflg = Request.QueryString("flg")
                If Editflg Is Nothing Then
                    Editflg = 1
                End If

                If Not Page.IsPostBack Then
                    Session("vehiclebranchid") = Nothing
                    Session("val") = Nothing
                    'ddlbranch.Focus()
                    Me.txtrundate.Focus()
                    Me.TxtKmIn.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    Me.TxtKmOut.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    Me.txtrunamt.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    'ddlday.Attributes.Add("onchange", "getrunno();")
                    'ddlshift.Attributes.Add("onchange", "getrunno();")
                    'ddlroute.Attributes.Add("onchange", "getrunno();")
                    txtrundate.Attributes.Add("onBlur", "return GetHistoicalRunDate()")
                    Me.lbsubmit.Attributes.Add("onClick", "return validate();")
                    ' Adding new record
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If

                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("edithr.aspx")
                    'retval = BassMst.GetPermission("edittr.aspx")


                    If retval > 0 Then
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        DDatmoff1.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        DDatmoff2.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")


                        Me.ddldriver.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlgunman1.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlgunman2.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
                                lbltitle.Text = "You are adding Historical Run Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Me.lblmodifiedby.Text = "Added by"
                                txtrundate.Text = objcomm.getBritishFormatDate(Now.AddDays(-1))
                                txtrundate1.Value = objcomm.getBritishFormatDate(Now.AddDays(-1))
                                Me.txtstartdate.Text = objcomm.getBritishFormatDate(Now.AddDays(-1))
                                bindbranch()
                                BindLoader(-1)
                                bindruntype()
                                Reason()

                                bindtimezone()
                                bindshift(-1)
                                bindeg(-1)
                                bindroute(-1, "01/01/1900", G_routeid)
                                bindvehicle(-1)
                                bindatmo(-1)
                                binddriver(-1)
                                bindgunman(-1)
                                viewFlag = True
                                ddltimezone.Items.FindByValue(ConfigurationManager.AppSettings("TZ")).Selected = True
                                GetDayOfWeek()
                            Else
                                viewFlag = False
                            End If

                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                Dim objtr As New BrinksArya.BusinessLogicLayer.DailyRun
                                '''
                                Me.txtrundate.AutoPostBack = True
                                objtr.dailyrunid = Request.QueryString("id")
                                '''
                                deVal = objtr.CheckRouteDataEntry()
                                If deVal = 0 Then
                                    Enable(True)
                                Else
                                    Enable(False)
                                End If

                                lbltitle.Text = "You are modifying Historical Run Information"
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
                Else
                    GetDayOfWeek()
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If viewFlag = False Then Server.Transfer("../../Blankpage.aspx")
            End Try
        End Sub
        Sub BindLoader(ByVal branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = " where isloaderrole=1 and statusid = 36 and branchid=" & branchid
            'objemp.OrderBy = " order by fname "
            'Dim arr As ArrayList
            'arr = objemp.Getbranchemployees(True)
            'Me.ddlloader1.DataSource = arr
            'Me.ddlloader1.DataBind()
            'Me.ddlloader2.DataSource = arr
            'Me.ddlloader2.DataBind()
            ''If arr.Count > 1 Then
            'Me.ddlloader2.Items.RemoveAt(0)
            'Me.ddlloader2.Items.Insert(0, New ListItem("--Select--", -1))
            ''End If
            
            If Editflg <> "2" Then

                Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
                Dim ds As New DataSet
                objsharedresources.WhereClause = " where t_sharedresources.branchid = " & branchid
                ds = objsharedresources.GetSharedBranch(False)
                ds.Tables(0).DefaultView.RowFilter = " isloadersharing = 1"
                Me.ddlloader1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlloader1branch.DataBind()
                Me.ddlloader2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlloader2branch.DataBind()
                If branchid > 0 Then
                    Me.ddlloader1branch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
                    Me.ddlloader2branch.Items.Insert(0, New ListItem(ddlbranch.SelectedItem.Text, ddlbranch.SelectedValue))
                Else
                    Me.ddlloader1branch.Items.Insert(0, New ListItem("--Select--", 0))
                    Me.ddlloader2branch.Items.Insert(0, New ListItem("--Select--", 0))
                End If
                If Me.ddlbranch.SelectedItem.Text <> "" Then
                    Me.ddlloader1branch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                    Me.ddlloader2branch.Items.FindByText(ddlbranch.SelectedItem.Text).Selected = True
                    Call BindLoader2_Sharing(ddlbranch.SelectedValue)
                    Call BindLoader1_Sharing(ddlbranch.SelectedValue)
                End If
            Else
                Call BindLoader2_Sharing(ddlloader2branch.SelectedValue)
                Call BindLoader1_Sharing(ddlloader1branch.SelectedValue)
            End If


        End Sub
        Sub bindruntype()
            'DdlRunType
            Dim ds As New DataSet
            Dim qry As String
            qry = "select runtypeid , runtype  from V_RunType where isdeleted = 0  and runtypeid <> 1"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, qry)
            DdlRunType.DataSource = ds.Tables(0)
            DdlRunType.DataBind()
            DdlRunType.Items.Insert(0, "--Select--")
            DdlRunType.SelectedIndex = 2

        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub Reason()
            Dim ObjReason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            ObjReason.WhereClause = " where parentid = " & ConfigurationManager.AppSettings("RunReasonId")
            ObjReason.OrderBy = " order by rejectedreason "
            Me.DdlReason.DataSource = ObjReason.Get_atmrejectedreason(True)
            Me.DdlReason.DataBind()
            ObjReason.Dispose()
        End Sub
        Sub bindshift(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.BranchShift
            Obj.WhereClause = "where branchid=" & branchid
            'ddlshift.DataSource = Obj.GetBranchShift(False)
            ddlshift.DataSource = Obj.GetBranchShift(True)
            ddlshift.DataBind()
            ''ddlshift.Items.Insert(0, "--Select--")
            Obj.Dispose()
        End Sub
        
        Sub bindtimezone()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.timezone
            ddltimezone.DataSource = Obj.Gettimezone(True)
            ddltimezone.DataBind()
            Obj.Dispose()
        End Sub
        Sub bindeg(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.escalation
            Obj.WhereClause = "where branchid=" & branchid
            ddlescalationgroup.DataSource = Obj.Getescalation(True)
            ddlescalationgroup.DataBind()
            Obj.Dispose()
        End Sub
        Public Sub bindrouteForEdit(ByVal branchid As Integer, ByVal rundate As Date, ByVal routeid As Integer)

            ddlroute.Items.Clear()
            ddlroute.DataSource = GetRunNo(branchid, rundate, routeid, "SP_GetNotGeneratedRouteForHistoricRunForEdit")
            ddlroute.DataBind()
            ddlroute.Items.Insert(0, "--Select--")
            'Obj.Dispose()

        End Sub
        Public Sub bindroute(ByVal branchid As Integer, ByVal rundate As Date, ByVal routeid As Integer)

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

        Sub bindvehicle(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by vehicleno "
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

        End Sub


        Sub bindatmo(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by fname "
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


        End Sub
        Sub binddriver(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources

            If Editflg <> "2" Then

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
                'Obj.OrderBy = " order by fname "
                'ddldriver.DataSource = Obj.GetEmpDriver(True)
                'ddldriver.DataBind()
                Obj.Dispose()
            Else
                Call BindDriver_Sharing(ddldriverbranch.SelectedValue)
            End If
        End Sub
        Sub bindgunman(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            'Obj.WhereClause = "where branchid=" & branchid
            'Obj.OrderBy = " order by fname "
            'Dim arr As ArrayList
            'arr = Obj.GetEmpGunman(True)
            'ddlgunman1.DataSource = arr
            'ddlgunman1.DataBind()
            'ddlgunman2.DataSource = arr
            'ddlgunman2.DataBind()
            ''If arr.Count > 1 Then
            'Me.ddlgunman2.Items.RemoveAt(0)
            'Me.ddlgunman2.Items.Insert(0, New ListItem("--Select--", -1))
            ''End If
            If Editflg <> "2" Then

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

                Obj.Dispose()
            Else
                Call BindGunman1_Sharing(ddlgunman1branch.SelectedValue)
                Call BindGunman2_Sharing(ddlgunman2branch.SelectedValue)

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


            Me.txtstartdate.Text = Me.txtrundate.Text

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Shift
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.shiftCollection
            If ddlshift.SelectedItem.Value.Trim <> "" Then
                Obj.WhereClause = "where shiftid=" & ddlshift.SelectedItem.Value.Trim
                itm = Obj.Getshift()
                Me.TxtStartTime.Text = itm(0).starttime
                Me.TxtStopTime.Text = itm(0).endtime
                itm = Nothing
                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & ddlshift.SelectedItem.Value.Trim
                If HdDay.Value = 0 Then
                    HdDay.Value = 7
                Else
                    HdDay.Value = HdDay.Value
                End If
                'txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & ddlshift.SelectedItem.Value.Trim
                txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & ddlshift.SelectedItem.Value.Trim
            Else
                Me.TxtStartTime.Text = ""
                Me.TxtStopTime.Text = ""
                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & "0"
                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & "0"
                If HdDay.Value = 0 Then
                    HdDay.Value = 7
                Else
                    HdDay.Value = HdDay.Value
                End If
                'txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & "0"
                txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & "0"

            End If

        End Sub
        Private Sub Submit1_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Submit1.ServerClick
            SubmitValue(False, True)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Me.txtstartdate.Text = Me.txtrundate.Text

            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Session("vehiclebranchid") = Me.ddlbranch.SelectedItem.Value
            Editflg = ""
            bindshift(ddlbranch.SelectedValue)
            bindroute(ddlbranch.SelectedValue, ObjCommon.GetUSFormatDate(txtrundate.Text), G_routeid)
            bindeg(ddlbranch.SelectedValue)
            bindvehicle(ddlbranch.SelectedValue)
            bindatmo(ddlbranch.SelectedValue)
            binddriver(ddlbranch.SelectedValue)
            bindgunman(ddlbranch.SelectedValue)
            BindLoader(ddlbranch.SelectedValue)

            'GetDayOfWeek()


        End Sub

        Public Sub GetDayOfWeek()
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dw As Integer
            Dim rundate As Date
            rundate = ObjCommon.GetUSFormatDate(txtrundate.Text)
            dw = rundate.DayOfWeek

            'If dw = 0 Then
            '    dw = 0
            'End If

            'ddlday.SelectedIndex = dw

            Me.LblDay.Text = rundate.DayOfWeek.ToString
            Me.HdDay.Value = rundate.DayOfWeek

            ''''

            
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
            'Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            'Dim objreder As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            'Dim objc As New BrinksArya.BusinessLogicLayer.Common

            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet



            obj.WhereClause = " where dailyrunid = '" & Request.QueryString("id") & "'"
            itm = obj.GetDailyRun()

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
                    Me.ddlatmo1branch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If
            If itm(0).AtmOfficer2_Branch <> "" Then

                If Not Me.ddlatmo2branch.Items.FindByValue(itm(0).AtmOfficer2_Branch) Is Nothing Then
                    Me.ddlatmo2branch.Items.FindByValue(itm(0).AtmOfficer2_Branch).Selected = True
                Else
                    Me.ddlatmo2branch.Items.FindByValue(itm(0).branchid).Selected = True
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
                    Me.ddlvehiclebranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If

            ds.Tables(0).DefaultView.RowFilter = " isdriversharing = 1"
            Me.ddldriverbranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddldriverbranch.DataBind()
            Me.ddldriverbranch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).driver_branch <> "" Then
                If Not Me.ddldriverbranch.Items.FindByValue(itm(0).driver_branch) Is Nothing Then
                    Me.ddldriverbranch.Items.FindByValue(itm(0).driver_branch).Selected = True
                Else
                    Me.ddldriverbranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If

            ds.Tables(0).DefaultView.RowFilter = " isgunmansharing = 1"
            Me.ddlgunman1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlgunman1branch.DataBind()
            Me.ddlgunman1branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).gunman1_branch <> "" Then
                If Not Me.ddlgunman1branch.Items.FindByValue(itm(0).gunman1_branch) Is Nothing Then
                    Me.ddlgunman1branch.Items.FindByValue(itm(0).gunman1_branch).Selected = True
                Else
                    Me.ddlgunman1branch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If

            ds.Tables(0).DefaultView.RowFilter = " isgunmansharing = 1"
            Me.ddlgunman2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlgunman2branch.DataBind()
            Me.ddlgunman2branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).gunman2_branch <> "" Then
                If Not Me.ddlgunman2branch.Items.FindByValue(itm(0).gunman2_branch) Is Nothing Then
                    Me.ddlgunman2branch.Items.FindByValue(itm(0).gunman2_branch).Selected = True
                Else
                    Me.ddlgunman2branch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If

            ds.Tables(0).DefaultView.RowFilter = " isloadersharing = 1"
            Me.ddlloader1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlloader1branch.DataBind()
            Me.ddlloader1branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).loader1_branch <> "" Then
                If Not Me.ddlloader1branch.Items.FindByValue(itm(0).loader1_branch) Is Nothing Then
                    Me.ddlloader1branch.Items.FindByValue(itm(0).loader1_branch).Selected = True
                Else
                    Me.ddlloader1branch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If

            ds.Tables(0).DefaultView.RowFilter = " isloadersharing = 1"
            Me.ddlloader2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
            Me.ddlloader2branch.DataBind()
            Me.ddlloader2branch.Items.Insert(0, New ListItem(itm(0).branchname, itm(0).branchid))

            If itm(0).loader2_branch <> "" Then
                If Not Me.ddlloader2branch.Items.FindByValue(itm(0).loader2_branch) Is Nothing Then
                    Me.ddlloader2branch.Items.FindByValue(itm(0).loader2_branch).Selected = True
                Else
                    Me.ddlloader2branch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
            End If

            Dim starttime As Date
            starttime = itm(0).starttime
            Me.txtstartdate.Text = Format(starttime, "dd/MM/yyyy")
            Me.TxtStartTime.Text = Format(starttime, "HH:mm")

            Dim endtime As Date
            endtime = itm(0).endtime
            Me.TxtStopDate.Text = Format(endtime, "dd/MM/yyyy")
            Me.TxtStopTime.Text = Format(endtime, "HH:mm")
            
            Me.txtrunno.Text = itm(0).runno
            Me.txtremarks.Text = itm(0).remarks
            
            Dim rundate As Date
            rundate = itm(0).rundate

            Me.txtrundate.Text = Format(rundate, "dd/MM/yyyy")
            GetDayOfWeek()
            Me.txtrundate1.Value = ObjCommon.getBritishFormatDate(Now.AddDays(-1))

            Me.txtrunamt.Text = itm(0).runamt

            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If

            
          



            bindruntype()
            Reason()
            bindshift(ddlbranch.SelectedValue)
            G_routeid = itm(0).routeid
            bindrouteForEdit(ddlbranch.SelectedValue, rundate, G_routeid)
            bindeg(ddlbranch.SelectedValue)
            bindvehicle(ddlbranch.SelectedValue)
            bindatmo(ddlbranch.SelectedValue)
            binddriver(ddlbranch.SelectedValue)
            bindgunman(ddlbranch.SelectedValue)
            BindLoader(ddlbranch.SelectedValue)


            If Not ddltimezone.Items.FindByValue(itm(0).timezoneid) Is Nothing Then
                ddltimezone.Items.FindByValue(itm(0).timezoneid).Selected = True
            End If

            'If Not ddlday.Items.FindByValue(itm(0).dayno) Is Nothing Then
            '    ddlday.Items.FindByValue(itm(0).dayno).Selected = True
            'End If

            If Not ddlshift.Items.FindByValue(itm(0).shiftid) Is Nothing Then
                ddlshift.Items.FindByValue(itm(0).shiftid).Selected = True
            End If


            If Not ddlroute.Items.FindByValue(itm(0).routeid) Is Nothing Then
                ddlroute.Items.FindByValue(itm(0).routeid).Selected = True
            End If

            'ddlroute.Enabled = False

            If Not ddlescalationgroup.Items.FindByValue(itm(0).branchescalationid) Is Nothing Then
                ddlescalationgroup.Items.FindByValue(itm(0).branchescalationid).Selected = True
            End If

            'If Not ddlvehicle.Items.FindItemByValue(itm(0).vehicleid) Is Nothing Then
            '    ddlvehicle.Items.FindItemByValue(itm(0).vehicleid).Selected = True
            'End If
            ddlvehicle.SelectedValue = itm(0).vehicleid

            If Not DDatmoff1.Items.FindByValue(itm(0).atmofficer1empid) Is Nothing Then
                DDatmoff1.Items.FindByValue(itm(0).atmofficer1empid).Selected = True
            End If

            If Not DDatmoff2.Items.FindByValue(itm(0).atmofficer2empid) Is Nothing Then
                DDatmoff2.Items.FindByValue(itm(0).atmofficer2empid).Selected = True
            End If

            '''''''
            If Not DdlRunType.Items.FindByValue(itm(0).runtypeid) Is Nothing Then
                DdlRunType.Items.FindByValue(itm(0).runtypeid).Selected = True
            End If

            If Not ddlroute.Items.FindByValue(itm(0).routeid) Is Nothing Then
                ddlroute.Items.FindByValue(itm(0).routeid).Selected = True
            End If

            If Not ddldriver.Items.FindByValue(itm(0).driver) Is Nothing Then
                ddldriver.Items.FindByValue(itm(0).driver).Selected = True
            End If

            If Not ddlgunman1.Items.FindByValue(itm(0).gunman1) Is Nothing Then
                ddlgunman1.Items.FindByValue(itm(0).gunman1).Selected = True
            End If

            If Not ddlgunman2.Items.FindByValue(itm(0).gunman2) Is Nothing Then
                ddlgunman2.Items.FindByValue(itm(0).gunman2).Selected = True
            End If

            If Not ddlloader1.Items.FindByValue(itm(0).loader1id) Is Nothing Then
                ddlloader1.Items.FindByValue(itm(0).loader1id).Selected = True
            End If

            If Not ddlloader2.Items.FindByValue(itm(0).loader2id) Is Nothing Then
                ddlloader2.Items.FindByValue(itm(0).loader2id).Selected = True
            End If

            If Not DdlReason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                DdlReason.Items.FindByValue(itm(0).reasonid).Selected = True
            End If

            ''''''

            ''''''''''''''''''''''''' Vehicle Start

            Dim vechid As String
            vechid = ddlvehicle.SelectedValue.ToString
            If Not String.IsNullOrEmpty(vechid) Then
                If Convert.ToString(vechid) > 0 Then
                    GetVehicleType(vechid)
                    SP_GetKmInOutForHistoricalRun(vechid, rundate)
                Else
                    LblStartDate.Text = ""
                    LblStartTime.Text = ""
                    LblKmOut.Text = ""
                    LblStopDate.Text = ""
                    LblStopTime.Text = ""
                    LblKmIn.Text = ""
                    lblvehicletype.Text = ""
                    vehicletype.Value = "No"
                End If
            Else
                LblStartDate.Text = ""
                LblStartTime.Text = ""
                LblKmOut.Text = ""
                LblStopDate.Text = ""
                LblStopTime.Text = ""
                LblKmIn.Text = ""
                lblvehicletype.Text = ""
                vehicletype.Value = "No"
            End If
            '''''''''''''''''''''''''Vehicle End
            RangeValidation()

            Me.TxtKmIn.Text = itm(0).kmin
            Me.TxtKmOut.Text = itm(0).kmout

            obj.Dispose()
            itm = Nothing

        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal Vatm As Boolean)

            Dim objtr As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                Page_Validation()

                If Update = True Then



                    If Page.IsValid = True Then
                        objtr.dailyrunid = Request.QueryString("id")
                        objtr.branchid = ddlbranch.SelectedItem.Value

                        If HdDay.Value = 0 Then
                            HdDay.Value = 7
                        Else
                            HdDay.Value = HdDay.Value
                        End If
                        objtr.dayno = HdDay.Value
                        objtr.timezoneid = ddltimezone.SelectedItem.Value
                        objtr.reasonid = DdlReason.SelectedItem.Value
                        objtr.runtypeid = Me.DdlRunType.SelectedItem.Value
                        'txtrunno.Text = "8/" & ddlday.SelectedItem.Value.Trim & "/" & addzero(ddlshift.SelectedItem.Value.Trim)                        
                        txtrunno.Text = HdDay.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
                        objtr.runno = txtrunno.Text
                        objtr.shiftid = ddlshift.SelectedItem.Value
                        objtr.starttime = objcommon.GetUSFormatDate(txtstartdate.Text & "  " & TxtStartTime.Text)
                        objtr.endtime = objcommon.GetUSFormatDate(TxtStopDate.Text & "  " & TxtStopTime.Text)
                        objtr.branchescalationid = ddlescalationgroup.SelectedItem.Value

                        objtr.AtmOfficer1_Branch = Me.ddlatmo1branch.SelectedItem.Value
                        objtr.AtmOfficer2_Branch = Me.ddlatmo2branch.SelectedItem.Value
                        objtr.Vehicle_Branch = Me.ddlvehiclebranch.SelectedItem.Value
                        objtr.Driver_Branch = Me.ddldriverbranch.SelectedItem.Value
                        objtr.Gunman1_Branch = Me.ddlgunman1branch.SelectedItem.Value
                        objtr.Gunman2_Branch = Me.ddlgunman2branch.SelectedItem.Value
                        objtr.Loader1_Branch = Me.ddlloader1branch.SelectedItem.Value
                        objtr.Loader2_Branch = Me.ddlloader2branch.SelectedItem.Value

                        objtr.vehicleid = ddlvehicle.SelectedItem.Value
                        objtr.atmofficer1empid = Me.DDatmoff1.SelectedItem.Value
                        objtr.atmofficer2empid = Me.DDatmoff2.SelectedItem.Value
                        objtr.driver = ddldriver.SelectedItem.Value
                        objtr.gunman1 = ddlgunman1.SelectedItem.Value
                        objtr.gunman2 = IIf(ddlgunman2.SelectedItem.Value < 0, 0, ddlgunman2.SelectedItem.Value)
                        objtr.loader1id = Me.ddlloader1.SelectedItem.Value
                        objtr.loader2id = IIf(ddlloader2.SelectedItem.Value < 0, 0, ddlloader2.SelectedItem.Value)

                        'objtr.vehicleid = ddlvehicle.SelectedItem.Value
                        'objtr.atmofficer1empid = ddlatmoff1.SelectedItem.Value
                        'objtr.atmofficer2empid = ddlatmoff2.SelectedItem.Value
                        'objtr.driver = ddldriver.SelectedItem.Value
                        'objtr.gunman1 = ddlgunman1.SelectedItem.Value
                        ''IIf(Obj.getBritishFormatDate(lastendtime) = "01/01/1900", "", Obj.getBritishFormatDate(lastendtime))
                        'objtr.gunman2 = ddlgunman2.SelectedItem.Value
                        'objtr.gunman2 = IIf(ddlgunman2.SelectedItem.Value < 0, "", ddlgunman2.SelectedItem.Value)
                        'objtr.loader2id = Me.ddlloader2.SelectedItem.Value

                        objtr.rundate = objcommon.GetUSFormatDate(txtrundate.Text)
                        objtr.runamt = IIf(txtrunamt.Text.Trim = "", 0, txtrunamt.Text.Trim)
                        objtr.routeid = ddlroute.SelectedItem.Value
                        objtr.remarks = txtremarks.Text
                        objtr.AddedBy = Session("UserId")
                        objtr.ModifiedBy = Session("UserId")
                        objtr.kmin = Me.TxtKmIn.Text
                        objtr.kmout = Me.TxtKmOut.Text

                        Call Sub_differkm()

                        If Session("val") = "ok" Then
                            Session("val") = Nothing
                            If Editflg = 1 Or Editflg = 3 Then
                                dVal = objtr.HistoricalSave()
                                If dVal >= 0 Then
                                    If Vatm = True Then
                                        'Server.Transfer("mraddatm.aspx?mid=" & dVal)
                                        Response.Redirect("../../default.aspx")
                                    End If
                                    lblmessage.Text = REC_ADDED
                                    Session("val") = Nothing
                                ElseIf dVal = -2 Then
                                    lblmessage.Text = REC_EXISTS
                                    Session("val") = Nothing
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                    Session("val") = Nothing
                                End If

                            ElseIf Request.QueryString("flg") = 2 Then

                                deVal = objtr.CheckRouteDataEntry()

                                If deVal = 0 Then
                                    dVal = objtr.HistoricalAdocRunEditBefore()
                                Else
                                    dVal = objtr.HistoricalAdocRunEditAfter()
                                End If


                                If dVal >= 0 Then
                                    If Vatm = True Then
                                        'Server.Transfer("mrupdateatm.aspx?flg=2&mid=" & Request.QueryString("id"))
                                        ' Server.Transfer("../hr/rslist.aspx")
                                        Response.Redirect("../hr/rslist.aspx")
                                    End If
                                    lblmessage.Text = REC_MODIDIED
                                ElseIf dVal = -2 Then
                                    lblmessage.Text = DATAENTRY_DONE
                                ElseIf dVal = -6 Then
                                    lblmessage.Text = GUNMANMANDTORY
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            End If
                        Else
                            'Session("val") = "ok"
                        End If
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
                            If Session("val") = "ok" Or Session("val") = Nothing Then
                                Response.Redirect("../../default.aspx")
                                Session("val") = Nothing
                            End If
                            ''''
                            If Session("val") = "notok" Then
                                Session("val") = "ok"
                            End If
                        End If
                    Else
                        If lblmessage.Text = "<b><i><font color=black size=2>Record saved successfully</i></b>" Or lblmessage.Text = "<b><i><font color=black size=2>Record modified successfully</i></b>y" Then
                            Session("val") = Nothing
                        Else
                            Session("val") = "ok"
                        End If
                    End If
                Else
                    If lblmessage.Text = REC_MODIDIED Or lblmessage.Text = CONTACT_ADMIN Or lblmessage.Text = DATAENTRY_DONE Or lblmessage.Text = GUNMANMANDTORY Then
                        Session("val") = Nothing
                    Else
                        Session("val") = "ok"
                    End If
                End If
                objtr.Dispose()
            End Try

        End Sub
        Private Sub Enable(ByVal value As Boolean)
            'Me.DdlRunType.Enabled = value
            Me.ddlbranch.Enabled = value
            Me.txtrundate.Enabled = value
            'Me.txtrunamt.Enabled = value
            'Me.ddlday.Enabled = value
            Me.ddlroute.Enabled = value
            Me.ddlshift.Enabled = value
            Me.ddltimezone.Enabled = value
            Me.ddlvehicle.Enabled = value
            'Me.txtstartdate.Enabled = value
            Me.TxtStartTime.Enabled = value
            Me.TxtKmOut.Enabled = value
            Me.TxtStopDate.Enabled = value
            Me.TxtStopTime.Enabled = value
            Me.TxtKmIn.Enabled = value
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, False)
        End Sub
        Private Sub lbSave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, False)
        End Sub

        Protected Sub ddlvehicle_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlvehicle.SelectionChanged
            ''txtstartdate.Text = txtrundate.Text
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim vechid As String
            vechid = ddlvehicle.SelectedValue.ToString
            If vechid > 0 Then
                GetVehicleType(vechid)
                SP_GetKmInOutForHistoricalRun(vechid, ObjCommon.GetUSFormatDate(txtrundate.Text))
            Else
                LblStartDate.Text = ""
                LblStartTime.Text = ""
                LblKmOut.Text = ""
                LblStopDate.Text = ""
                LblStopTime.Text = ""
                LblKmIn.Text = ""
                lblvehicletype.Text = ""
                vehicletype.Value = "No"
                LblStRunNo.Text = ""
            End If

            RangeValidation()

            ObjCommon.Dispose()
        End Sub

        Sub RangeValidation()

            If Vech = "Security - Van" Then
                LblDriverStar.Visible = True
                rgvdriver.Enabled = True
                LblGunManStar.Visible = True
                Rangevalidator6.Enabled = True
            Else
                LblDriverStar.Visible = False
                rgvdriver.Enabled = False
                LblGunManStar.Visible = False
                Rangevalidator6.Enabled = False
            End If
            'If txtrunamt.Text > 1000000 Then
            '    LblGunManStar.Visible = True
            '    Rangevalidator6.Enabled = True
            'Else
            '    LblGunManStar.Visible = False
            '    Rangevalidator6.Enabled = False
            'End If
        End Sub

        Private Sub SP_GetKmInOutForHistoricalRun(ByVal branchid As String, ByVal rundate As Date)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim nextkmout, lastkmin As Integer
            Dim nextstarttime, lastendtime As Date
            Dim LtRunNo, NtRunNo As String

            Dim sqlparam(1) As SqlParameter
            Dim ds As New DataSet
            sqlparam(0) = New SqlParameter("@vehicleid", branchid)
            sqlparam(1) = New SqlParameter("@rundate", rundate)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetKmInOutForHistoricalRun", sqlparam)

            nextkmout = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("nextkmout")), 0, ds.Tables(0).Rows(0).Item("nextkmout"))
            lastkmin = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("lastkmin")), 0, ds.Tables(0).Rows(0).Item("lastkmin"))
            nextstarttime = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("nextstarttime")), "01/01/1900", ds.Tables(0).Rows(0).Item("nextstarttime"))
            lastendtime = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("lastendtime")), "01/01/1900", ds.Tables(0).Rows(0).Item("lastendtime"))
            LtRunNo = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("lastrunno")), "", ds.Tables(0).Rows(0).Item("lastrunno"))
            NtRunNo = IIf(IsDBNull(ds.Tables(0).Rows(0).Item("NextRunNo")), "", ds.Tables(0).Rows(0).Item("NextRunNo"))

            'LblStartDate.Text = Obj.getBritishFormatDate(lastendtime)
            'LblStartTime.Text = Obj.gettime(lastendtime)
            'LblKmOut.Text = lastkmin
            'LblStopDate.Text = Obj.getBritishFormatDate(nextstarttime)
            'LblStopTime.Text = Obj.gettime(nextstarttime)
            'LblKmIn.Text = nextkmout

            LblStartDate.Text = IIf(Obj.getBritishFormatDate(lastendtime) = "01/01/1900", "", Obj.getBritishFormatDate(lastendtime))
            LblStartTime.Text = IIf(Obj.gettime(lastendtime) = "00:00", "", Obj.gettime(lastendtime)) 'Obj.gettime(lastendtime)
            LblKmOut.Text = IIf(lastkmin = 0, "", lastkmin) 'lastkmin
            Me.LblStRunNo.Text = IIf(LtRunNo = "", "", LtRunNo) 'lastkmin

            Me.TxtKmOut.Text = IIf(lastkmin = 0, 0, lastkmin)

            LblStopDate.Text = IIf(Obj.getBritishFormatDate(nextstarttime) = "01/01/1900", "", Obj.getBritishFormatDate(nextstarttime)) 'Obj.getBritishFormatDate(nextstarttime)
            LblStopTime.Text = IIf(Obj.gettime(nextstarttime) = "00:00", "", Obj.gettime(nextstarttime)) 'Obj.gettime(nextstarttime)
            LblKmIn.Text = IIf(nextkmout = 0, "", nextkmout) 'nextkmout
            Me.LblNtRunNo.Text = IIf(NtRunNo = "", "", NtRunNo) 'lastkmin


        End Sub


        Private Sub GetVehicleType(ByVal vehicleid As Integer)
            Dim objvehicle As New BrinksArya.BusinessLogicLayer.Vehicle
            Dim sda As SqlDataReader
            objvehicle.WhereClause = " where vehicleid=" & vehicleid
            sda = objvehicle.GetVehicleType()
            If sda.HasRows Then
                While sda.Read
                    Vech = sda(2)
                    vehicletype.Value = sda(2)
                    Me.lblvehicletype.Text = "Vehicle Type :- " & Vech
                End While
            Else
                Me.lblvehicletype.Text = ""
                vehicletype.Value = "No"
            End If
            If Me.lblvehicletype.Text = "Vehicle Type :- Public Transport" Then
                Me.TxtKmIn.Enabled = False
                Me.TxtKmOut.Enabled = False
            Else
                Me.TxtKmIn.Enabled = True
                Me.TxtKmOut.Enabled = True
            End If
            sda.Close()
            objvehicle.Dispose()
        End Sub

        

        Public Sub Sub_differkm()

            Dim kmin, kmout, diffkm As Integer
            Dim stdate, stpdate As String
            Dim sttime, stptime As String

            stdate = txtstartdate.Text
            stpdate = txtstopdate.Text

            sttime = txtstarttime.Text
            stptime = txtstoptime.Text

            Dim difftm, diffst As String

            If txtkmin.Enabled = True Then

                If txtkmin.Text = 0 Or txtkmin.Text.Length = 0 Then
                    kmin = 0
                Else
                    kmin = txtkmin.Text
                End If
            End If


            If txtkmout.Text = 0 Or txtkmout.Text = "" Then
                kmout = 0
            Else
                kmout = txtkmout.Text
            End If

            diffkm = kmin - kmout

            Dim st As String
            Dim et As String

            If Session("val") = "ok" Then

            Else

                If diffkm > 150 Then
                    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    Dim d2, m2, y2 As String
                    Dim d3, m3, y3 As String

                    d2 = Mid(txtstartdate.Text, 1, 2)
                    m2 = Mid(txtstartdate.Text, 4, 2)
                    y2 = Mid(txtstartdate.Text, 7, 4)

                    d3 = Mid(txtstopdate.Text, 1, 2)
                    m3 = Mid(txtstopdate.Text, 4, 2)
                    y3 = Mid(txtstopdate.Text, 7, 4)

                    Dim dt1 As String
                    Dim dt2 As String

                    dt1 = m2 & "/" & d2 & "/" & y2 & " " & Format("Long Time", txtstarttime.Text)
                    dt2 = m3 & "/" & d3 & "/" & y3 & " " & Format("Long Time", txtstoptime.Text)

                    Dim dtdif As String
                    dtdif = DateDiff(DateInterval.Minute, System.DateTime.Parse(dt1), System.DateTime.Parse(dt2))

                    Dim h, m As Double
                    h = (Convert.ToInt64(dtdif) / 60) '' gives hrs

                    Dim d As String
                    ''
                    Dim ln As Integer
                    ln = h.ToString.IndexOf(".")
                    If ln > 0 Then
                        d = h.ToString.Substring(0, h.ToString.IndexOf("."))
                        m = Convert.ToInt64(dtdif) - (Convert.ToInt32(d) * 60)
                    Else
                        d = (Convert.ToInt64(dtdif) / 60)
                    End If

                    Dim HrMn As String
                    If h < 1 Then
                        HrMn = dtdif & " Minutes."
                    Else
                        HrMn = d & " Hrs and " & m & " Miuntes"
                    End If

                    'dtdif = DateDiff(DateInterval.Hour, System.DateTime.Parse(dt1), System.DateTime.Parse(dt2))
                    lblmsg.Text = "Are You Sure Vechicle has traveled " & diffkm & " Km. in " & HrMn & " ? If Yes Click on Submit to Continue otherwise change reading & then click on submit to continue"
                    'val = val + 1
                    Session("val") = "notok"
                Else
                    lblmsg.Text = ""
                    Session("val") = "ok"
                End If
            End If

            '''''''''''''''''''''''
            If diffkm > 150 Then
                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                Dim d2, m2, y2 As String
                Dim d3, m3, y3 As String

                d2 = Mid(txtstartdate.Text, 1, 2)
                m2 = Mid(txtstartdate.Text, 4, 2)
                y2 = Mid(txtstartdate.Text, 7, 4)

                d3 = Mid(txtstopdate.Text, 1, 2)
                m3 = Mid(txtstopdate.Text, 4, 2)
                y3 = Mid(txtstopdate.Text, 7, 4)

                Dim dt1 As String
                Dim dt2 As String

                dt1 = m2 & "/" & d2 & "/" & y2 & " " & Format("Long Time", txtstarttime.Text)
                dt2 = m3 & "/" & d3 & "/" & y3 & " " & Format("Long Time", txtstoptime.Text)

                Dim dtdif As String
                dtdif = DateDiff(DateInterval.Minute, System.DateTime.Parse(dt1), System.DateTime.Parse(dt2))

                Dim h, m As Double
                h = (Convert.ToInt64(dtdif) / 60) '' gives hrs

                Dim d As String
                ''
                Dim ln As Integer
                ln = h.ToString.IndexOf(".")
                If ln > 0 Then
                    d = h.ToString.Substring(0, h.ToString.IndexOf("."))
                    m = Convert.ToInt64(dtdif) - (Convert.ToInt32(d) * 60)
                Else
                    d = (Convert.ToInt64(dtdif) / 60)
                End If

                Dim HrMn As String

                If h < 1 Then
                    HrMn = dtdif & " Minutes."
                Else
                    HrMn = d & " Hrs and " & m & " Miuntes"
                End If

                'dtdif = DateDiff(DateInterval.Hour, System.DateTime.Parse(dt1), System.DateTime.Parse(dt2))
                lblmsg.Text = "Vechicle has travelled " & diffkm & " Km in " & HrMn & ". If it is correct then click on submit and continue or otherwise make changes and click on submit"
                'val = val + 1
            Else
                lblmsg.Text = ""

            End If
        End Sub

      

        Protected Sub ddlroute_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlroute.SelectedIndexChanged

            Me.txtstartdate.Text = Me.txtrundate.Text

            If ddlroute.SelectedValue = "--Select--" Then
                Me.txtrundate.Enabled = True
            Else
                Me.txtrundate.Enabled = False
            End If

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Shift
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.shiftCollection
            If ddlshift.SelectedItem.Value.Trim <> "" Then
                Obj.WhereClause = "where shiftid=" & ddlshift.SelectedItem.Value.Trim
                itm = Obj.Getshift()
                If itm.Count > 0 Then
                    Me.TxtStartTime.Text = itm(0).starttime
                    Me.TxtStopTime.Text = itm(0).endtime
                    itm = Nothing
                End If
                
                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & addzero(ddlshift.SelectedItem.Value.Trim)
                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & ddlshift.SelectedItem.Value.Trim
                If HdDay.Value = 0 Then
                    HdDay.Value = 7
                Else
                    HdDay.Value = HdDay.Value
                End If
                'txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & ddlshift.SelectedItem.Value.Trim
                txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & ddlshift.SelectedItem.Value.Trim

            ElseIf ddlroute.SelectedItem.Text.Trim = "--Select--" Then
                Me.TxtStartTime.Text = ""
                Me.TxtStopTime.Text = ""
                If HdDay.Value = 0 Then
                    HdDay.Value = 7
                Else
                    HdDay.Value = HdDay.Value
                End If
                txtrunno.Text = HdDay.Value.Trim & "/" & "0" & "/" & "0"
            Else
                Me.TxtStartTime.Text = ""
                Me.TxtStopTime.Text = ""
                'txtrunno.Text = ddlday.SelectedItem.Value.Trim & "/" & addzero(ddlroute.SelectedItem.Text.Trim) & "/" & "0"
                If HdDay.Value = 0 Then
                    HdDay.Value = 7
                Else
                    HdDay.Value = HdDay.Value
                End If

                'txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & "0"
                txtrunno.Text = HdDay.Value.Trim & "/" & ddlroute.SelectedItem.Text.Trim & "/" & "0"
            End If

        End Sub

        Protected Sub btnclose_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnclose.ServerClick
            If Request.QueryString("flg") = 2 Then
                Response.Redirect("../rs/rslist.aspx")
            Else
                Response.Redirect("../../default.aspx")
            End If
        End Sub

        Protected Sub txtrundate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtrundate.TextChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim mtxtrundate1, mtxtrundate As Date
            Me.txtstartdate.Text = Me.txtrundate.Text
            mtxtrundate = ObjCommon.GetUSFormatDate(Me.txtrundate.Text)
            mtxtrundate1 = ObjCommon.GetUSFormatDate(Me.txtrundate1.Value)

            If mtxtrundate > mtxtrundate1 Then
                Me.txtrundate.Focus()
            Else
                bindroute(ddlbranch.SelectedValue, ObjCommon.GetUSFormatDate(txtrundate.Text), G_routeid)
                bindvehicle(ddlbranch.SelectedValue)
            End If
            'GetDayOfWeek()
        End Sub

        Public Sub Page_Validation()
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Dim d1, d2 As Date
            d1 = objcomm.GetUSFormatDate(txtrundate.Text)
            d2 = Now.AddDays(-1)

            If d1 > d2 Then
                Update = False
                JSMessageBox("Historical Adhoc Date can not be greater then future date")
                txtrundate.Enabled = True
                txtrundate.Focus()
            else
                Update = True
            End If
        End Sub

        Public Sub JSMessageBox(ByVal msg As String)
            Dim jscript As String
            jscript = "<script language=JavaScript>alert('" & msg.ToString & "')<" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            Exit Sub
        End Sub

        Protected Sub ddlatmo2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo2branch.SelectedIndexChanged


            Call bindAtmofficer2_Sharing(Me.ddlatmo2branch.SelectedItem.Value)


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

            Call bindAtmofficer1_Sharing(Me.ddlatmo1branch.SelectedItem.Value)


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


            Call BindVehicle_Sharing(Me.ddlvehiclebranch.SelectedItem.Value)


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


            Call BindGunman1_Sharing(Me.ddlgunman1branch.SelectedItem.Value)


        End Sub

        Protected Sub ddlgunman2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgunman2branch.SelectedIndexChanged


            Call BindGunman2_Sharing(Me.ddlgunman2branch.SelectedItem.Value)


        End Sub
        Private Sub BindGunman1_Sharing(ByVal BranchId As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and branchid=" & BranchId & " and isgunmanrole=1 "
            objemp.OrderBy = " order by fname"
            Me.ddlgunman1.DataSource = objemp.Getbranchemployees(True)
            Me.ddlgunman1.DataBind()

            objemp.Dispose()
        End Sub

        Private Sub BindGunman2_Sharing(ByVal BranchId As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and branchid=" & BranchId & " and isgunmanrole=1 "
            objemp.OrderBy = " order by fname"
            Me.ddlgunman2.DataSource = objemp.Getbranchemployees(True)
            Me.ddlgunman2.DataBind()
            Me.ddlgunman2.Items.RemoveAt(0)
            Me.ddlgunman2.Items.Insert(0, New ListItem("--Select--", -1))
            objemp.Dispose()
        End Sub
        Protected Sub ddlloader1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloader1branch.SelectedIndexChanged
            Call BindLoader1_Sharing(Me.ddlloader1branch.SelectedItem.Value)
        End Sub

        Protected Sub ddlloader2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloader2branch.SelectedIndexChanged
            Call BindLoader2_Sharing(Me.ddlloader2branch.SelectedItem.Value)
        End Sub

        Private Sub BindLoader1_Sharing(ByVal BranchId As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isloaderrole=1 and statusid = 36 and branchid=" & BranchId
            objemp.OrderBy = " order by fname"
            Me.ddlloader1.DataSource = objemp.Getbranchemployees(True)
            Me.ddlloader1.DataBind()
            objemp.Dispose()
        End Sub
        Private Sub BindLoader2_Sharing(ByVal BranchId As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isloaderrole=1 and statusid = 36 and branchid=" & BranchId
            objemp.OrderBy = " order by fname"
            Me.ddlloader2.DataSource = objemp.Getbranchemployees(True)
            Me.ddlloader2.DataBind()
            Me.ddlloader2.Items.RemoveAt(0)
            Me.ddlloader2.Items.Insert(0, New ListItem("--Select--", -1))
            objemp.Dispose()
        End Sub

        Protected Sub txtrundate1_ValueChanged(sender As Object, e As System.EventArgs) Handles txtrundate1.ValueChanged

        End Sub

        Protected Sub HdDay_ValueChanged(sender As Object, e As System.EventArgs) Handles HdDay.ValueChanged

        End Sub

        Protected Sub ddlvehicle_SelectionChanged(sender As Object, e As Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs) Handles ddlvehicle.SelectionChanged
            Dim vechid As Integer
            vechid = Convert.ToInt32(ddlvehicle.SelectedItem.Value)
            GetVendor(vechid)
        End Sub
        Private Sub GetVendor(ByVal vehicleid As Integer)

            Dim objvehicle As New BrinksArya.BusinessLogicLayer.Vehicles
            Dim vehiclecoll As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            objvehicle.WhereClause = " where vehicleid=" & vehicleid
            vehiclecoll = objvehicle.GetVehicle()

            If vehiclecoll.Count <> 0 Then
                Me.lblvendor.Text = "Vendor :- " & vehiclecoll(0).vendorname
                Me.hdnvendor.Value = vehiclecoll(0).vendorid
                Me.lblvehicletype.Text = "Vehicle Type :- " & vehiclecoll(0).vehicleoption

            End If

            'sda.Close()
            objvehicle.Dispose()
        End Sub
    End Class
End Namespace

