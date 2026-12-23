Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class editrslist
        Inherits System.Web.UI.Page

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator58 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rgvgun As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Button1 As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents lblsubup As System.Web.UI.HtmlControls.HtmlInputButton




        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Dim viewflag As Boolean = True
        Dim Editflg As String
        Dim CntEmp As Integer
        Dim val As Integer
        Dim regno As String
        Private dVal As Integer
        Dim Isallowed As Integer

        '''' Changes Made By Santosh (Start) on 05-12-08.
        Dim pendCount As Integer

        '''' Changes Made By Santosh (End)on 05-12-08

        Private AtmOfficer As Integer = 2
        Private Gunman As Integer = 15
        Private Driver As Integer = 14
        Private Loader As Integer = 16
        Public HiredVan As Integer = 6
        Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim retval As Long

            Master.Page.Title = "Edit RouteSheet Data Entry"
            Try

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                HdnBranchid.Value = Convert.ToString(Session("branchid"))
                'HdnBranchid.Value = 1
                getpermationforRouteHeaderinfovalidation()

                If Not Page.IsPostBack Then

                    ' Changes Made By Santosh (Start)
                    Call Pendingcount()
                    Call RouteStatus(Request.QueryString("id"))

                    ' Changes Made By Santosh (End)
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("rslist.aspx")

                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)

                    End If

                    Call RegisterCloseScript()

                    If retval > 0 Then
                        Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
                        Dim _obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                        Me.txtkmin.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                        Me.txtkmout.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                        Me.txtstarttime.Attributes.Add("OnKeyPress", ONLY_TIME)
                        Me.txtstoptime.Attributes.Add("OnKeyPress", ONLY_TIME)
                        ' Me.txtstoptime.Attributes.Add("OnBlur", "return gettime();")


                        'Me.lbsubmit.Attributes.Add("onClick", "return validate();")
                        Me.lbsubmit.Attributes.Add("onClick", "return ArrDepartDateTimeValidation();")
                        'Me.lbSave.Attributes.Add("onClick", "return validate();")
                        Me.lbSave.Attributes.Add("onClick", "return ArrDepartDateTimeValidation();")

                        Me.ddldriver.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlgunman1.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlgunman2.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        'Me.ddlvehicle.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        'Me.lbsubmit.Attributes.Add("onClick", "return Kmdiff();")
                        'Me.txtstartdate.Attributes.Add("onBlur", "return getdateValidationGT" + "('txtstartdate','startdate ');")
                        'Me.txtstopdate.Attributes.Add("onBlur", "return getdateValidation" + "('txtstopdate','stopdate ');")
                        lblDefKm.Text = _obj.GetKmConfig()
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        Me.txtstartdate.Text = objcomm.getBritishFormatDate(Now.Date)
                        rwRouteType.Visible = False
                        If Editflg = 1 Then
                            If (retval And 2) / 2 Then
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            ' shakti 08.11.2016
                            If Request.QueryString("RunTypeId") = 6 Then

                                Tratmofficer1.Visible = False
                                Tratmofficer2.Visible = False


                            End If
                            'end

                            If (retval And 4) / 4 Then
                                Call rsDisplay(Request.QueryString("id"))
                                Session("vehiclebranchid") = Me.lblbranchid.Text
                                viewflag = True
                            Else
                                viewflag = False
                            End If


                        ElseIf Editflg = 3 Then
                            If (retval And 4) / 4 Then
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now

                        'ddlvehicle_SelectedIndexChanged(Nothing, Nothing)

                        '----------------prashant-------
                        Dim vechid As String = ddlvehicle.SelectedValue.ToString

                        If vechid Is Nothing Or vechid = "" Then

                            vechid = "0"
                        End If
                        GetVehicleType(vechid)
                        '--------------------------------
			
                    End If
                    ' Changes Made By Santosh (Start) on 05-12-2008
                    Call disp()
                    DisplayFourWheelerCVLLimit(Me.TxtAtmOff1id.Text, DDatmoff2.SelectedValue, Me.ddlgunman1.SelectedValue, ddlgunman2.SelectedValue, Me.ddlvehicle.SelectedValue, Request.QueryString("id"))
                    ' Changes Made By Santosh (End) on  05- 12-2008
                End If
                'txtkmout1.Value = txtkmout.Text
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
            End Try
        End Sub
        Function getprevPageValue()
            If (Page.PreviousPage IsNot Nothing) Then
                If (Page.PreviousPage.Title = "ASP.vehicle_hiredvehicle.aspx") Then
                    Dim hdnvendorname As HiddenField
                    hdnvendorname = CType(PreviousPage.FindControl("hdnhiredvendorname"), HiddenField)
                    If Not hdnvendorname Is Nothing Then
                        lblvendor.Text = "Vendor -: " & hdnvendorname.Value
                    End If
                    Dim hdnvehicleno As HiddenField
                    hdnvehicleno = CType(PreviousPage.FindControl("hdnhiredvehicleno"), HiddenField)

                    If Not hdnvehicleno Is Nothing Then
                        ddlvehicle.SelectedValue = hdnvehicleno.Value
                    End If

                    Dim hdnvehicleid As HiddenField
                    hdnvehicleid = CType(PreviousPage.FindControl("hdnhiredvehicleid"), HiddenField)

                    If Not hdnvehicleid Is Nothing Then
                        ddlvehicle.SelectedValue = hdnvehicleid.Value
                    End If
                    If Not Me.ddlvehicle.Items.FindItemByValue(hdnvehicleid.Value) Is Nothing Then
                        'Me.ddlvehicle.Items.FindItemByValue(hdnvehicleid.Value).Selected = True
                        Me.ddlvehicle.SelectedValue = hdnvehicleid.Value
                    Else
                        'Me.ddlvehicle.Items.FindItemByValue(hdnvehicleid.Value).Selected = True
                        Me.ddlvehicle.SelectedValue = hdnvehicleid.Value
                    End If
                    If (lblvehicletype.Text = "Vehicle Type :- Mobike" Or lblvehicletype.Text = "Vehicle Type :- Hired") Then
                        txtVehicleno.Text = hdnvehicleno.Value
                    End If
                End If
            End If
        End Function
        Sub rsDisplay(ByVal dailyrunid As String)
            Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objreder As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            objrsdailyrun.WhereClause = " where dailyrunid='" & dailyrunid & "'"
            Dim str, st As Date
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet

            objreder = objrsdailyrun.GetDailyRun()

            If objreder.Count > 0 Then
                Me.lblbranch.Text = objreder(0).branchname
                lblbranchid.Text = objreder(0).branchid
                Me.lblrunno.Text = objreder(0).runno



                Me.TxtAtmOff1id.Text = objreder(0).atmofficer1empid

                ' Shared Resources''''''''''''''''''''START'''''''''''''''''''''''''''''''''''''''''''''''
                objsharedresources.WhereClause = " where t_sharedresources.branchid = " & objreder(0).branchid
                ds = objsharedresources.GetSharedBranch(False)

                ds.Tables(0).DefaultView.RowFilter = " isatmosharing = 1"

                hdnisDCVRoute.Value = objreder(0).IsDCVRouteid

                If objreder(0).IsDCVRouteid = 1 Then
                    ddlatmo1branch.Visible = True
                    ddlatmo1.Visible = True
                    lblatmoff1.Visible = False
                    cvatmoff.Visible = False

                    Me.ddlatmo1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                    Me.ddlatmo1branch.DataBind()
                    Me.ddlatmo1branch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                    If objreder(0).atmofficer1_branch <> "" Then

                        If Not Me.ddlatmo1branch.Items.FindByValue(objreder(0).atmofficer1_branch) Is Nothing Then
                            Me.ddlatmo1branch.Items.FindByValue(objreder(0).atmofficer1_branch).Selected = True
                        Else
                            Me.ddlatmo1branch.Items.FindByValue(objreder(0).branchid).Selected = True
                        End If
                    End If

                    LblGunManStar.Visible = False
                    reggunman.Visible = False

                Else
                    cvatmoff.Visible = True
                    LblGunManStar.Visible = True
                    reggunman.Visible = True

                    ddlatmo1branch.Visible = False
                    ddlatmo1.Visible = False
                    lblatmoff1.Visible = True
                    Me.lblatmoff1.Text = objreder(0).fname & " " & objreder(0).lname
                End If

                Me.ddlatmo2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlatmo2branch.DataBind()
                Me.ddlatmo2branch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).atmofficer2_branch <> "" Then

                    If Not Me.ddlatmo2branch.Items.FindByValue(objreder(0).atmofficer2_branch) Is Nothing Then
                        Me.ddlatmo2branch.Items.FindByValue(objreder(0).atmofficer2_branch).Selected = True
                    Else
                        Me.ddlatmo2branch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                End If
                Me.ddlvehiclebranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlvehiclebranch.DataBind()
                Me.ddlvehiclebranch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).vehicle_branch <> "" Then
                    If Not Me.ddlvehiclebranch.Items.FindByValue(objreder(0).vehicle_branch) Is Nothing Then
                        Me.ddlvehiclebranch.Items.FindByValue(objreder(0).vehicle_branch).Selected = True
                    Else
                        Me.ddlvehiclebranch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                    Session.Add("vehiclebranchid", ddlvehiclebranch.SelectedItem.Value)
                End If
                ds.Tables(0).DefaultView.RowFilter = " issecvehiclesharing = 1 or ishirvehiclesharing = 1 or ispubvehiclesharing = 1"

                Me.ddlvehiclebranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlvehiclebranch.DataBind()
                Me.ddlvehiclebranch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).vehicle_branch <> "" Then
                    If Not Me.ddlvehiclebranch.Items.FindByValue(objreder(0).vehicle_branch) Is Nothing Then
                        Me.ddlvehiclebranch.Items.FindByValue(objreder(0).vehicle_branch).Selected = True
                    Else
                        Me.ddlvehiclebranch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                End If

                ds.Tables(0).DefaultView.RowFilter = " isdriversharing = 1"
                Me.ddldriverbranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddldriverbranch.DataBind()
                Me.ddldriverbranch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).driver_branch <> "" Then
                    If Not Me.ddldriverbranch.Items.FindByValue(objreder(0).driver_branch) Is Nothing Then
                        Me.ddldriverbranch.Items.FindByValue(objreder(0).driver_branch).Selected = True
                    Else
                        Me.ddldriverbranch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                End If

                ds.Tables(0).DefaultView.RowFilter = " isgunmansharing = 1"
                Me.ddlgunman1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlgunman1branch.DataBind()
                Me.ddlgunman1branch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).gunman1_branch <> "" Then
                    If Not Me.ddlgunman1branch.Items.FindByValue(objreder(0).gunman1_branch) Is Nothing Then
                        Me.ddlgunman1branch.Items.FindByValue(objreder(0).gunman1_branch).Selected = True
                    Else
                        Me.ddlgunman1branch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                End If

                ds.Tables(0).DefaultView.RowFilter = " isgunmansharing = 1"
                Me.ddlgunman2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlgunman2branch.DataBind()
                Me.ddlgunman2branch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).gunman2_branch <> "" Then
                    If Not Me.ddlgunman2branch.Items.FindByValue(objreder(0).gunman2_branch) Is Nothing Then
                        Me.ddlgunman2branch.Items.FindByValue(objreder(0).gunman2_branch).Selected = True
                    Else
                        Me.ddlgunman2branch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                End If

                ds.Tables(0).DefaultView.RowFilter = " isloadersharing = 1"
                Me.ddlloader1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlloader1branch.DataBind()
                Me.ddlloader1branch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).loader1_branch <> "" Then
                    If Not Me.ddlloader1branch.Items.FindByValue(objreder(0).loader1_branch) Is Nothing Then
                        Me.ddlloader1branch.Items.FindByValue(objreder(0).loader1_branch).Selected = True
                    Else
                        Me.ddlloader1branch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                End If

                ds.Tables(0).DefaultView.RowFilter = " isloadersharing = 1"
                Me.ddlloader2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                Me.ddlloader2branch.DataBind()
                Me.ddlloader2branch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                If objreder(0).loader2_branch <> "" Then
                    If Not Me.ddlloader2branch.Items.FindByValue(objreder(0).loader2_branch) Is Nothing Then
                        Me.ddlloader2branch.Items.FindByValue(objreder(0).loader2_branch).Selected = True
                    Else
                        Me.ddlloader2branch.Items.FindByValue(objreder(0).branchid).Selected = True
                    End If
                End If
                ' Shared Resources''''''''''''''''''''END'''''''''''''''''''''''''''''''''''''''''''''''





                Me.hdnatm1id.Value = objreder(0).atmofficer1empid
                Me.lblatmoff2.Text = objreder(0).atmoff2fname
                Me.LblRunDate.Text = objreder(0).rundate

                Me.txtkmin.Text = objreder(0).kmin 'Changes Made By SRD Only Made Comments
                If txtkmin.Text = 0 Then
                    txtkmin.Text = ""
                End If

                str = objreder(0).starttime()
                Me.txtstartdate.Text = Format(str, "dd/MM/yyyy")

                If objreder(0).isroutestarted = 1 Then
                    Me.txtstarttime.Text = Format(str, "HH:mm")
                End If


                If (objreder(0).vehicleno <> Nothing Or objreder(0).vehicleno <> String.Empty) Then
                    Me.txtVehicleno.Text = objreder(0).regno
                    regno = objreder(0).regno
                End If

                st = objreder(0).endtime()
                Me.txtstoptime.Text = Format(st, "HH:mm") 'Changes Made By SRD Only Made Comments
                If txtstoptime.Text = "00:00" Then
                    txtstoptime.Text = ""
                End If
                Me.txtstopdate.Text = Format(st, "dd/MM/yyyy") 'Changes Made By SRD Only Made Comments
                If txtstopdate.Text = "01/01/1900" Then
                    txtstopdate.Text = ""
                End If

                Call bindvehicle(objreder(0).vehicleid, Me.ddlvehiclebranch.SelectedValue)
                Dim DataEntryCount As Integer = GetDataEntryCount(dailyrunid)

                If DataEntryCount > 0 Then
                    'Me.ddlvehicle.Enabled = False
                    If Me.hdnvehicletypeid.Value = 1 Then
                        Me.txtkmout.Enabled = False
                    End If
                    Me.txtkmout.Text = objreder(0).kmout
                Else
                    If Convert.ToInt16(hdnpendingcnt.Value) = -2 Then
                        Call GetMaxKm(objreder(0).vehicleid)
                    ElseIf (Convert.ToInt16(hdnpendingcnt.Value) - DataEntryCount) = Convert.ToInt16(hdnpendingcnt.Value) Then
                        If objreder(0).kmout = 0 Then
                            Call GetMaxKm(objreder(0).vehicleid)
                        Else
                            If Me.hdnvehicletypeid.Value = 1 Then
                                Me.txtkmout.Enabled = False
                            End If
                            Me.txtkmout.Text = objreder(0).kmout
                        End If
                    Else
                        Call GetMaxKm(objreder(0).vehicleid)
                    End If
                End If



                Me.hdnvehicleid.Value = objreder(0).vehicleid
                Me.hdnatmofficer2empid.Value = objreder(0).atmofficer2empid
                Me.hdndriver.Value = objreder(0).driver
                Me.hdngunman1id.Value = objreder(0).gunman1
                Me.hdngunman2id.Value = objreder(0).gunman2
                Me.hdnloader1id.Value = objreder(0).loader1id
                Me.hdnloader2id.Value = objreder(0).loader2id

                Call bindEmployee(objreder(0).driver, objreder(0).gunman1, objreder(0).gunman2, objreder(0).loader1id, objreder(0).loader2id, Me.ddldriverbranch.SelectedItem.Value, Me.ddlgunman1branch.SelectedItem.Value, Me.ddlgunman2branch.SelectedItem.Value, Me.ddlloader1branch.SelectedItem.Value, Me.ddlloader2branch.SelectedItem.Value)
                'Call bindEmployee(objreder(0).driver, objreder(0).gunman1, objreder(0).gunman2, objreder(0).loader1id, objreder(0).loader2id)
                'Changes Made By Santosh (St
                Call bindAtmofficer(objreder(0).atmofficer2empid, Me.ddlatmo2branch.SelectedValue)

                If objreder(0).IsDCVRouteid = 1 Then

                    bindAtmofficer1(objreder(0).atmofficer1empid, Me.ddlatmo1branch.SelectedValue)

                End If


                'Changes Made By Santosh (eND) ON 17-12-08

                ' Changes Made By Santosh (Start)
                Call lbDisplay(Request.QueryString("id"), objreder(0).runamt)
                ' Changes Made By Santosh (End)
            Else
                Call bindEmployee(-1, -1, -1, -1, -1, -1, -1, -1, -1, -1)
            End If

            objrsdailyrun.Dispose()
        End Sub

        ' Changes Made By Santosh (Start)
        Sub lbDisplay(ByVal dailyrunid As String, ByVal runamt As Double)
            Dim objdratm As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objdratm.WhereClause = " where statusid = 17 and dailyrunid= '" & dailyrunid
            Dim objreder As SqlDataReader = objdratm.GetMaxTimeKm()

            If objreder.HasRows Then
                Do While objreder.Read()
                    'Me.lbldate.Text = objcommon.getBritishFormatDate(objreder("rundate"))
                    Dim st, st1 As Date
                    st = objreder(0)
                    st1 = objreder(2)

                    Me.hdnarrivaldate.Value = Format(st1, "dd/MM/yyyy")
                    Me.hdnarrivaltime.Value = Format(st1, "HH:mm")

                    Me.lblst1.Text = Format(st1, "dd/MM/yyyy HH:mm")
                    If lblst1.Text = "01/01/1900 00:00" Then
                        lblst1.Text = ""
                    End If

                    Me.LblEndTime.Text = Format(st, "HH:mm")
                    If LblEndTime.Text = "00:00" Then
                        LblEndTime.Text = ""
                        'Label2.Visible = False
                    Else
                        'Label2.Visible = True
                    End If

                    Me.LblEndDate.Text = Format(st, "dd/MM/yyyy")
                    If LblEndDate.Text = "01/01/1900" Then
                        LblEndDate.Text = ""
                        'Label1.Visible = False
                    Else
                        'Label1.Visible = True
                    End If

                    Me.LblKmIn.Text = objreder(1)
                    Me.lblfarrivalkm.Text = objreder(3)

                    If objreder(3) <> 0 Then
                        Me.ddlvehicle.Enabled = False
                        Me.ddlvehiclebranch.Enabled = False
                    End If

                    If LblKmIn.Text = 0 Then
                        If Convert.ToInt32(Me.hdnvehicletypeid.Value) <> PublicTransport Then
                            LblKmIn.Text = "0"
                            LblEndDate.Text = ""
                            LblEndTime.Text = ""
                            'Me.lblst1.Text = "Null"
                            Me.lblst1.Text = ""
                            Me.lblfarrivalkm.Text = "0"
                            Me.hdnarrivaldate.Value = "Null"
                            Me.hdnarrivaltime.Value = "Null"
                            Label3.Visible = True
                            ' Label2.Visible = True
                            'Label1.Visible = True
                        Else
                            LblKmIn.Text = "N/A"
                            Me.lblfarrivalkm.Text = "N/A"
                        End If
                    Else
                        Label3.Visible = True
                    End If
                    'Dim HeadLiablity As Double = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select runamt from t_dailyrun where dailyrunid='" & Request.QueryString("id") & "'")
                    If Convert.ToInt64(objreder(4)) >= Convert.ToInt32(ConfigurationManager.AppSettings("RouteLiablity")) And runamt <= Convert.ToInt32(ConfigurationManager.AppSettings("RouteLiablity") And lblvehicletype.Text = "Vehicle Type :- Mobike") Then
                        LblGunManStar.Visible = False
                        reggunman.Visible = False
                    ElseIf Convert.ToInt64(objreder(4)) <= Convert.ToInt32(ConfigurationManager.AppSettings("RouteLiablity")) And runamt <= Convert.ToInt32(ConfigurationManager.AppSettings("RouteLiablity") And lblvehicletype.Text = "Vehicle Type :- Mobike") Then
                        LblGunManStar.Visible = False
                        reggunman.Visible = False
                    ElseIf Convert.ToInt64(objreder(4)) <= Convert.ToInt32(ConfigurationManager.AppSettings("RouteLiablity")) And runamt <= Convert.ToInt32(ConfigurationManager.AppSettings("RouteLiablity") And lblvehicletype.Text <> "Vehicle Type :- Mobike") Then
                        LblGunManStar.Visible = False
                        reggunman.Visible = False
                    ElseIf hdnvehicletypeid.Value <> 3 Then
                        If hdnisDCVRoute.Value = 1 Then
                            LblGunManStar.Visible = False
                            reggunman.Visible = False
                        Else
                            LblGunManStar.Visible = True
                            reggunman.Visible = True
                        End If
                    End If
                Loop
            End If
            objreder.Close()
            objdratm.Dispose()
        End Sub
        ' Changes Made By Santosh (End)
        Sub bindvehicle(ByVal vehicleid As Integer, ByVal branchid As Integer)
            Dim objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            objvehicle.WhereClause = "where branchid=" & branchid
            objvehicle.OrderBy = " order by vehicleno"
            'select branchvehicleid,branchid,branchname,vehicleno,remarks from v_vehicle where branchid=6
            Me.hdnselectedvehicleid.Value = vehicleid
            Me.ddlvehicle.DataSource = objvehicle.Getvehicle(True)
            Me.ddlvehicle.DataBind()
            'If (lblvehicletype.Text = "Vehicle Type :- Mobike" & lblvehicletype.Text = "Vehicle Type :- Hired") Then
            '    txtVehicleno.Visible = True
            '    lblVehicleno.Visible = True
            'End If
            If vehicleid > 0 Then
                Me.ddlvehicle.ClearSelection()
                If Not ddlvehicle.Items.FindItemByValue(vehicleid) Is Nothing Then
                    'Me.ddlvehicle.Items.FindItemByValue(vehicleid).Selected = True
                    Me.ddlvehicle.SelectedValue = vehicleid
                    GetVehicleType(vehicleid)
                Else
                    Me.hdnvehicletypeid.Value = 0
                End If
            Else
                Me.hdnvehicletypeid.Value = 0
            End If
            objvehicle.Dispose()
        End Sub
        Private Function GetDataEntryCount(ByVal dailyrunid As String) As Integer
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select count(1) as cnt from (select dailyrunatmid from t_dailyrunatm where dailyrunid='" & dailyrunid & "' and statusid=17 union select dailyrunstopid from t_dailyrunstop where dailyrunid='" & dailyrunid & "' and statusid=17) as x")
        End Function
        ' Changes Made By Santosh (Start)  on  17-12-2008 "DDatmoff2 ""GetBranchEmpAtmOff""" 
        Sub bindAtmofficer(ByVal atmofficer2id As Integer, ByVal atmofficer2branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & atmofficer2branchid
            objemp.OrderBy = " order by fname"

            Me.DDatmoff2.DataSource = objemp.Getbranchemployees(True)
            Me.DDatmoff2.DataBind()
            DDatmoff2.SelectedIndex = 0
            If atmofficer2id > 0 Then
                Me.DDatmoff2.ClearSelection()
                If Not DDatmoff2.Items.FindByValue(atmofficer2id) Is Nothing Then
                    Me.DDatmoff2.Items.FindByValue(atmofficer2id).Selected = True
                End If
            End If
        End Sub

        Sub bindAtmofficer1(ByVal atmofficer1id As Integer, ByVal atmofficer1branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & atmofficer1branchid
            objemp.OrderBy = " order by fname"

            Me.ddlatmo1.DataSource = objemp.Getbranchemployees(True)
            Me.ddlatmo1.DataBind()
            ddlatmo1.SelectedIndex = 0
            If atmofficer1id > 0 Then
                Me.ddlatmo1.ClearSelection()
                If Not ddlatmo1.Items.FindByValue(atmofficer1id) Is Nothing Then
                    Me.ddlatmo1.Items.FindByValue(atmofficer1id).Selected = True
                End If
            End If
        End Sub
        'Sub bindAtmofficer(ByVal atmid As Integer)
        '    Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        '    objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & lblbranchid.Text.Trim
        '    objemp.OrderBy = " order by fname"
        '    'Me.DDatmoff2.DataSource = objemp.GetBranchEmpAtmOff(True)
        '    Me.DDatmoff2.DataSource = objemp.Getbranchemployees(True)
        '    Me.DDatmoff2.DataBind()
        '    If atmid > 0 Then
        '        Me.DDatmoff2.ClearSelection()
        '        If Not DDatmoff2.Items.FindByValue(atmid) Is Nothing Then
        '            Me.DDatmoff2.Items.FindByValue(atmid).Selected = True
        '        End If
        '    End If
        'End Sub
        ' Changes Made By Santosh (End)
        Sub bindEmployee(ByVal driverid As Integer, ByVal gunman1 As Integer, ByVal gunman2 As Integer, ByVal loader1 As Integer, ByVal loader2 As Integer, ByVal driverbranchid As Integer, ByVal gunman1branchid As Integer, ByVal gunman2branchid As Integer, ByVal loader1branchid As Integer, ByVal loader2branchid As Integer)
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where branchid=" & lblbranchid.Text.Trim
            Dim aremp, arloader, aratmofficer As New ArrayList

            'Me.ddldriver.DataSource = objemp.GetEmpDriver(True)
            objemp.WhereClause = "where isdriverrole=1 and statusid = 36 and branchid=" & driverbranchid
            objemp.OrderBy = " order by fname"
            Me.ddldriver.DataSource = objemp.Getbranchemployees(True)
            Me.ddldriver.DataBind()
            If driverid > 0 Then
                Me.ddldriver.ClearSelection()
                If Not ddldriver.Items.FindByValue(driverid) Is Nothing Then
                    Me.ddldriver.Items.FindByValue(driverid).Selected = True
                End If
            End If

            objemp.WhereClause = "where statusid = 36 and branchid=" & gunman1branchid & " and (isgunmanrole=1 or IsUnArmedRole=1) "
            objemp.OrderBy = " order by fname"
            aremp = objemp.GetArmedUnArmedGuarad(True)
            Me.ddlgunman1.DataSource = aremp
            Me.ddlgunman1.DataBind()

            If gunman1 > 0 Then
                Me.ddlgunman1.ClearSelection()
                If Not ddlgunman1.Items.FindByValue(gunman1) Is Nothing Then
                    Me.ddlgunman1.Items.FindByValue(gunman1).Selected = True
                End If
            End If


            objemp.WhereClause = "where statusid = 36 and branchid=" & gunman2branchid & " and (isgunmanrole=1 or IsUnArmedRole=1) "
            objemp.OrderBy = " order by fname"
            Me.ddlgunman2.DataSource = objemp.GetArmedUnArmedGuarad(True)
            Me.ddlgunman2.DataBind()

            If gunman2 > 0 Then
                Me.ddlgunman2.ClearSelection()
                If Not ddlgunman2.Items.FindByValue(gunman2) Is Nothing Then
                    Me.ddlgunman2.Items.FindByValue(gunman2).Selected = True
                End If
            End If

            Me.ddlgunman2.Items.RemoveAt(0)
            Me.ddlgunman2.Items.Insert(0, New ListItem("--Select--", -1))


            objemp.WhereClause = "where isloaderrole=1 and statusid = 36 and branchid=" & lblbranchid.Text.Trim
            objemp.OrderBy = " order by fname"
            arloader = objemp.Getbranchemployees(True)
            Me.ddlloader1.DataSource = arloader
            Me.ddlloader1.DataBind()

            If loader1 > 0 Then
                Me.ddlloader1.ClearSelection()
                If Not ddlloader1.Items.FindByValue(loader1) Is Nothing Then
                    Me.ddlloader1.Items.FindByValue(loader1).Selected = True
                End If
            End If

            objemp.WhereClause = "where isloaderrole=1 and statusid = 36 and branchid=" & loader2branchid
            objemp.OrderBy = " order by fname"
            Me.ddlloader2.DataSource = objemp.Getbranchemployees(True)
            Me.ddlloader2.DataBind()

            Me.ddlloader2.Items.RemoveAt(0)
            Me.ddlloader2.Items.Insert(0, New ListItem("--Select--", -1))

            If loader2 > 0 Then
                Me.ddlloader2.ClearSelection()
                If Not ddlloader2.Items.FindByValue(loader2) Is Nothing Then
                    Me.ddlloader2.Items.FindByValue(loader2).Selected = True
                End If
            End If

            objemp.Dispose()
        End Sub
        'Sub bindEmployee(ByVal driverid As Integer, ByVal gunman1 As Integer, ByVal gunman2 As Integer, ByVal loader1 As Integer, ByVal loader2 As Integer)
        '    Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        '    objemp.WhereClause = "where branchid=" & lblbranchid.Text.Trim
        '    Dim aremp, arloader, aratmofficer As New ArrayList

        '    'Me.ddldriver.DataSource = objemp.GetEmpDriver(True)
        '    objemp.WhereClause = "where isdriverrole=1 and statusid = 36 and branchid=" & lblbranchid.Text.Trim
        '    objemp.OrderBy = " order by fname"
        '    Me.ddldriver.DataSource = objemp.Getbranchemployees(True)
        '    Me.ddldriver.DataBind()
        '    If driverid > 0 Then
        '        Me.ddldriver.ClearSelection()
        '        If Not ddldriver.Items.FindByValue(driverid) Is Nothing Then
        '            Me.ddldriver.Items.FindByValue(driverid).Selected = True
        '        End If
        '    End If

        '    objemp.WhereClause = "where statusid = 36 and branchid=" & lblbranchid.Text.Trim & " and isgunmanrole=1 "
        '    'aremp = objemp.GetEmpGunman(True)
        '    objemp.OrderBy = " order by fname"
        '    aremp = objemp.Getbranchemployees(True)
        '    Me.ddlgunman1.DataSource = aremp
        '    Me.ddlgunman1.DataBind()

        '    If gunman1 > 0 Then
        '        Me.ddlgunman1.ClearSelection()
        '        If Not ddlgunman1.Items.FindByValue(gunman1) Is Nothing Then
        '            Me.ddlgunman1.Items.FindByValue(gunman1).Selected = True
        '        End If
        '    End If


        '    Me.ddlgunman2.DataSource = aremp
        '    Me.ddlgunman2.DataBind()

        '    Me.ddlgunman2.Items.RemoveAt(0)
        '    Me.ddlgunman2.Items.Insert(0, New ListItem("--Select--", -1))

        '    If gunman2 > 0 Then
        '        Me.ddlgunman2.ClearSelection()
        '        If Not ddlgunman2.Items.FindByValue(gunman2) Is Nothing Then
        '            Me.ddlgunman2.Items.FindByValue(gunman2).Selected = True
        '        End If
        '    End If

        '    objemp.WhereClause = "where isloaderrole=1 and statusid = 36 and branchid=" & lblbranchid.Text.Trim
        '    'arloader = objemp.GetEmpLoader(True)
        '    objemp.OrderBy = " order by fname"
        '    arloader = objemp.Getbranchemployees(True)
        '    Me.ddlloader1.DataSource = arloader
        '    Me.ddlloader1.DataBind()

        '    If loader1 > 0 Then
        '        Me.ddlloader1.ClearSelection()
        '        If Not ddlloader1.Items.FindByValue(loader1) Is Nothing Then
        '            Me.ddlloader1.Items.FindByValue(loader1).Selected = True
        '        End If
        '    End If


        '    Me.ddlloader2.DataSource = arloader
        '    Me.ddlloader2.DataBind()

        '    Me.ddlloader2.Items.RemoveAt(0)
        '    Me.ddlloader2.Items.Insert(0, New ListItem("--Select--", -1))

        '    If loader2 > 0 Then
        '        Me.ddlloader2.ClearSelection()
        '        If Not ddlloader2.Items.FindByValue(loader2) Is Nothing Then
        '            Me.ddlloader2.Items.FindByValue(loader2).Selected = True
        '        End If
        '    End If
        '    objemp.Dispose()
        'End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('rslist.aspx');")
            End If
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal objPass As Boolean)
            Dim objdrrs As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim jscript As String
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then

                    CntEmp = 1
                    CheckEmpCnt()
                    If (lblvehicletype.Text = "Vehicle Type :- Mobike") Then
                        If (CntEmp > 2) Then
                            jscript = "<script language=JavaScript>alert('For 2 wheeler maximum 2 people are allowed ')</script>"
                            RegisterClientScriptBlock("scr", jscript)
                            Exit Sub

                        End If
                        'txtVehicleno.Visible = True
                        'lblVehicleno.Visible = True
                    End If
                    If (lblvehicletype.Text = "Vehicle Type :- Security - Van") Then
                        If ((ddlgunman1.SelectedItem.Value = 0) And (ddlgunman2.SelectedItem.Value = 0)) Then
                            jscript = "<script language=JavaScript>alert('For 4 wheeler gunman is mandatory ')</script>"
                            RegisterClientScriptBlock("scr", jscript)
                            Exit Sub
                        End If
                        'txtVehicleno.Visible = True
                        'lblVehicleno.Visible = True
                    End If

                    If txtstartdate.Text <> "" And txtstopdate.Text <> "" Then
                        ' Difference between Date ...
                        Dim elapsedMinutesText As Integer = DateDiff("n", objcommon.GetUSFormatDate(txtstartdate.Text), objcommon.GetUSFormatDate(txtstopdate.Text))

                        If elapsedMinutesText > 10080 Then
                            jscript = "<script language=JavaScript>alert('Your route has taken more than 7 days. So you cannot completed the route.')</script>"
                            RegisterClientScriptBlock("scr", jscript)
                            Exit Sub
                        End If

                    End If




                    If (Me.hdnselectedvehicleid.Value = 0) Then
                        jscript = "<script language=JavaScript>alert('Please select vehicle.')</script>"
                        RegisterClientScriptBlock("scr", jscript)
                        Exit Sub
                    End If
                    'txtVehicleno.Visible = True
                    'lblVehicleno.Visible = True


                    If ((lblvehicletype.Text = "Vehicle Type :- Mobike" & CntEmp < 2) Or lblvehicletype.Text <> "Vehicle Type :- Mobike") Then
                        objdrrs.dailyrunid = Request.QueryString("id")
                        If Not IsNothing(Me.ddlvehicle.SelectedItem) Then
                            If Me.ddlvehicle.SelectedItem.Value <> Nothing Then
                                objdrrs.vehicleid = Me.ddlvehicle.SelectedItem.Value
                            End If

                        End If

                        If Me.ddldriver.SelectedItem.Value = -1 Then objdrrs.driver = 0 Else objdrrs.driver = Me.ddldriver.SelectedItem.Value
                        If Me.ddlgunman1.SelectedItem.Value = -1 Then objdrrs.gunman1 = 0 Else objdrrs.gunman1 = Me.ddlgunman1.SelectedItem.Value
                        If Me.ddlgunman2.SelectedItem.Value = -1 Then objdrrs.gunman2 = 0 Else objdrrs.gunman2 = Me.ddlgunman2.SelectedItem.Value
                        If Me.ddlloader1.SelectedItem.Value = -1 Then objdrrs.loader1id = 0 Else objdrrs.loader1id = Me.ddlloader1.SelectedItem.Value
                        If Me.ddlloader2.SelectedItem.Value = -1 Then objdrrs.loader2id = 0 Else objdrrs.loader2id = Me.ddlloader2.SelectedItem.Value


                        ' Changes Made BY Santosh as on 17-12-2008 (Start)
                        objdrrs.atmofficer2empid = Me.DDatmoff2.SelectedItem.Value
                        ' Changes Made BY Santosh as on 17-12-2008 (End)
                        If (lblvehicletype.Text = "Vehicle Type :- Mobike" Or lblvehicletype.Text = "Vehicle Type :- Hired") Then
                            objdrrs.regno = txtVehicleno.Text
                        Else
                            objdrrs.vehicleno = ""
                        End If
                        objdrrs.starttime = objcommon.GetUSFormatDate(Me.txtstartdate.Text.Trim & "  " & Me.txtstarttime.Text.Trim)
                        If txtstopdate.Text = "" Or txtstoptime.Text = "" Then
                            objdrrs.endtime = System.Data.SqlTypes.SqlDateTime.MinValue.Value
                        Else
                            objdrrs.endtime = objcommon.GetUSFormatDate(Me.txtstopdate.Text.Trim & " " & Me.txtstoptime.Text.Trim)
                        End If

                        If Me.hdnvehicletypeid.Value = PublicTransport Then
                            objdrrs.kmout = 0
                            objdrrs.kmin = 0
                        Else
                            objdrrs.kmout = IIf(Me.txtkmout.Text = "", 0, Me.txtkmout.Text.Trim)
                            objdrrs.kmin = IIf(Me.txtkmin.Text = "", 0, txtkmin.Text.Trim)
                        End If

                        If hdnpendingcnt.Value = 0 And Me.hdnvehicletypeid.Value <> PublicTransport Then
                            Dim minDiff As Integer

                            Dim _endT As String = objcommon.GetUSFormatDate(Me.LblEndDate.Text.Trim & " " & Me.LblEndTime.Text.Trim)
                            minDiff = DateDiff(DateInterval.Minute, Convert.ToDateTime(_endT), Convert.ToDateTime(objdrrs.endtime))
                            If minDiff > 0 Then
                                If ((objdrrs.kmin - Convert.ToInt32(LblKmIn.Text)) / minDiff) > Convert.ToInt32(lblDefKm.Text) Then
                                    Dim jscript1 As String
                                    jscript1 = "<script language=JavaScript>alert('You have travelled " & (objdrrs.kmin - Convert.ToInt32(LblKmIn.Text)) & " km in " & minDiff & " minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript1)

                                    Exit Sub
                                End If
                            End If
                            If hdnisDCVRoute.Value <> 1 Then
                                Dim _obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                                Dim kmds As DataSet = _obj.GetRouteHeaderTimeKm(objdrrs.dailyrunid)
                                Dim premisetime As Integer = kmds.Tables(0).Rows(0).Item(6)
                                minDiff = DateDiff(DateInterval.Minute, Convert.ToDateTime(objdrrs.starttime), Convert.ToDateTime(objdrrs.endtime)) - premisetime
                                If minDiff > 0 Then
                                    If ((objdrrs.kmin - objdrrs.kmout) / minDiff) > Convert.ToInt32(lblDefKm.Text) Then
                                        Dim jscript1 As String
                                        jscript1 = "<script language=JavaScript>alert('You have travelled " & (objdrrs.kmin - objdrrs.kmout) & " km in " & minDiff & " minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript1)
                                        Exit Sub
                                    End If
                                End If
                            End If
                        End If


                        objdrrs.ModifiedBy = Session("UserId")
                        ' shakti 08.11.2016
                        If Request.QueryString("RunTypeId") = 6 Then

                            objdrrs.AtmOfficer1_Branch = Nothing 'Convert.ToInt32(ConfigurationManager.AppSettings("HrNaEmpId").ToString())
                            objdrrs.AtmOfficer2_Branch = Nothing 'Convert.ToInt32(ConfigurationManager.AppSettings("HrNaEmpId").ToString())
                        Else
                            If hdnisDCVRoute.Value = 1 Then
                                objdrrs.AtmOfficer1_Branch = Me.ddlatmo1branch.SelectedItem.Value
                                objdrrs.AtmOfficer2_Branch = Me.ddlatmo2branch.SelectedItem.Value
                                objdrrs.atmofficer1empid = Me.ddlatmo1.SelectedItem.Value
                                objdrrs.IsDCVRouteid = 1
                            Else
                                objdrrs.AtmOfficer1_Branch = Me.lblbranchid.Text
                                objdrrs.AtmOfficer2_Branch = Me.ddlatmo2branch.SelectedItem.Value
                                objdrrs.IsDCVRouteid = 2
                            End If


                        End If
                        'end

                        objdrrs.Vehicle_Branch = Me.ddlvehiclebranch.SelectedItem.Value
                        objdrrs.Driver_Branch = Me.ddldriverbranch.SelectedItem.Value
                        objdrrs.Gunman1_Branch = Me.ddlgunman1branch.SelectedItem.Value
                        objdrrs.Gunman2_Branch = Me.ddlgunman2branch.SelectedItem.Value
                        objdrrs.Loader1_Branch = Me.ddlloader1branch.SelectedItem.Value
                        objdrrs.Loader2_Branch = Me.ddlloader2branch.SelectedItem.Value

                        lblmessage.Text = ""
                        If Request.QueryString("flg") = 1 Then

                        ElseIf Request.QueryString("flg") = 2 Then

                            If Me.hdnvehicletypeid.Value <> 7 Then
                                Call Sub_differkm()
                            Else

                                Session("val") = "ok"
                            End If

                            If Session("val") = "ok" Then

                                If Me.hdnvehicletypeid.Value = SecurityVan Then
                                    dVal = objdrrs.EditDailRunRS()
                                Else
                                    dVal = objdrrs.EditDailRunRSVehicleType()
                                End If

                                Session("val") = Nothing

                                If dVal >= 0 Then
                                    lblmessage.ForeColor = Color.Black
                                    lblmessage.Text = REC_MODIDIED
                                ElseIf dVal = -1 Then
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = CONTACT_ADMIN
                                ElseIf dVal = -2 Then
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = "Stop time exceeding in Atm Departure Time or KM out Exceeding in Atm's Km"
                                ElseIf dVal = -3 Or dVal = -5 Then
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = "Route start time cannot greater than stop arrival time."
                                ElseIf dVal = -4 Then
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = "Route stop time cannot less than stop departure time."
                                ElseIf dVal = -6 Then
                                    Dim currrouteliablity As Double
                                    currrouteliablity = objdrrs.GetTotalRouteLiablity(Request.QueryString("id"))
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = "Gunman 1 is required when route liability exceed or equal to 1,500,000.00 <br> Current Route Liablility = " & currrouteliablity.ToString("N")
                                    LblGunManStar.Visible = True
                                    reggunman.Visible = True
                                ElseIf dVal = -7 Then
                                    lblmessage.ForeColor = Color.Red
                                    lblmessage.Text = "KM Out Reading & Previous KM Reading Should be same."
                                End If
                            End If

                        ElseIf Request.QueryString("flg") = 3 Then


                        End If
                    End If
                Else
                    dVal = -1
                End If


            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        objdrrs.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            If Session("val") = "ok" Or Session("val") = Nothing Then
                                Server.Transfer("rslist.aspx")
                                Session("val") = Nothing
                            End If
                            ''''
                            If Session("val") = "notok" Then
                                Session("val") = "ok"
                            End If
                            ''''
                        End If
                    Else
                        'If objPass = True Then
                        '    Server.Transfer("rslist.aspx?id=" & Request.QueryString("id"))
                        'End If
                        If Session("val") = "notok" Then
                            Session("val") = "ok"
                        End If
                    End If
                End If
            End Try
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Public Function getpermationforRouteHeaderinfovalidation() As DataTable
            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()
            Dim sqlquery As String = "SELECT *  from Tbl_BranchwiseImage where  IsallowedRouteHeaderInfo=1 and brnachid = " + HdnBranchid.Value + ""
            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                Isallowed = 1
            Else
                Isallowed = 0
            End If
            Return dt


        End Function
       


        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

            If Isallowed = 1 Then

                If hdnpendingcnt.Value = "0" Then

                    Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                    Dim ds As DataSet

                    obj.dailyrunid = Request.QueryString("id")
                    If DDatmoff2.SelectedIndex = 0 Then
                        obj.atmofficer2id = -1
                    Else
                        obj.atmofficer2id = DDatmoff2.SelectedValue
                    End If

                    If ddlvehicle.SelectedItemIndex = 0 Then
                        obj.vehicleid = -1
                    Else
                        obj.vehicleid = ddlvehicle.SelectedValue
                    End If

                    If ddldriver.SelectedIndex = 0 Then
                        obj.driver = -1
                    Else
                        obj.driver = ddldriver.SelectedValue
                    End If

                    If ddlgunman1.SelectedIndex = 0 Then
                        obj.Gunman1 = -1
                    Else
                        obj.Gunman1 = ddlgunman1.SelectedValue
                    End If

                    If ddlgunman2.SelectedIndex = 0 Then
                        obj.Gunman2 = -1
                    Else
                        obj.Gunman2 = ddlgunman2.SelectedValue
                    End If


                    If ddlloader1.SelectedIndex = 0 Then
                        obj.loader1 = -1
                    Else
                        obj.loader1 = ddlloader1.SelectedValue
                    End If

                    If ddlloader2.SelectedIndex = 0 Then
                        obj.loader2 = -1
                    Else
                        obj.loader2 = ddlloader2.SelectedValue
                    End If

                    obj.starttime = objcommon.GetUSFormatDate(Me.txtstartdate.Text.Trim & "  " & Me.txtstarttime.Text.Trim)

                    If txtstopdate.Text = "" Or txtstoptime.Text = "" Then
                        obj.endtime = System.Data.SqlTypes.SqlDateTime.MinValue.Value
                    Else
                        obj.endtime = objcommon.GetUSFormatDate(Me.txtstopdate.Text.Trim & " " & Me.txtstoptime.Text.Trim)
                    End If


                    ds = obj.GetValidatecrew()
                    If ds.Tables(0).Rows.Count > 0 Then


                        GrdHistoricalPendingEntry.DataSource = ds
                        GrdHistoricalPendingEntry.DataBind()
                        lblvcb.Text = "Following Employee or Vehicle No. are already Assigned in to Route"
                        AlertMessagebox.Show()


                        Return

                    End If




                Else


                End If

            End If

            Dim RetVal As String = ""
            Dim Message As String = ""

            Dim sqlParams(9) As SqlParameter
            sqlParams(0) = New SqlParameter("@cashOfficer1Id", Me.TxtAtmOff1id.Text)
            sqlParams(1) = New SqlParameter("@cashOfficer2Id", Me.DDatmoff2.SelectedValue)
            sqlParams(2) = New SqlParameter("@gunman1id", Me.ddlgunman1.SelectedValue)
            sqlParams(3) = New SqlParameter("@gunman2id", Me.ddlgunman2.SelectedValue)
            sqlParams(4) = New SqlParameter("@vehicleid", Me.ddlvehicle.SelectedValue)
            sqlParams(5) = New SqlParameter("@dailyrunid", Request.QueryString("id"))
            sqlParams(6) = New SqlParameter("@branchid", HdnBranchid.Value)
            sqlParams(7) = New SqlParameter("@retval", SqlDbType.NVarChar, 100, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(8) = New SqlParameter("@message", SqlDbType.NVarChar, 500, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "FWCVL_ValidateRouteLiablity", sqlParams)

            RetVal = sqlParams(7).Value
            Message = sqlParams(8).Value

            If RetVal = "Failed" Then
                lblmessage.ForeColor = Color.Red
                lblmessage.Text = Message
                Return
            End If

            Call SubmitValue(False, False)




        End Sub


        'Protected Sub btnClose1_clcik(ByVal sender As Object, ByVal e As EventArgs)


        '    AlertMessagebox.Hide()

        'End Sub


        Private Sub lbSave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick


            If Isallowed = 1 Then

                If hdnpendingcnt.Value = "0" Then

                    Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                    Dim ds As DataSet

                    obj.dailyrunid = Request.QueryString("id")
                    If DDatmoff2.SelectedIndex = 0 Then
                        obj.atmofficer2id = -1
                    Else
                        obj.atmofficer2id = DDatmoff2.SelectedValue
                    End If

                    If ddlvehicle.SelectedItemIndex = 0 Then
                        obj.vehicleid = -1
                    Else
                        obj.vehicleid = ddlvehicle.SelectedValue
                    End If

                    If ddldriver.SelectedIndex = 0 Then
                        obj.driver = -1
                    Else
                        obj.driver = ddldriver.SelectedValue
                    End If

                    If ddlgunman1.SelectedIndex = 0 Then
                        obj.Gunman1 = -1
                    Else
                        obj.Gunman1 = ddlgunman1.SelectedValue
                    End If

                    If ddlgunman2.SelectedIndex = 0 Then
                        obj.Gunman2 = -1
                    Else
                        obj.Gunman2 = ddlgunman2.SelectedValue
                    End If


                    If ddlloader1.SelectedIndex = 0 Then
                        obj.loader1 = -1
                    Else
                        obj.loader1 = ddlloader1.SelectedValue
                    End If

                    If ddlloader2.SelectedIndex = 0 Then
                        obj.loader2 = -1
                    Else
                        obj.loader2 = ddlloader2.SelectedValue
                    End If

                    obj.starttime = objcommon.GetUSFormatDate(Me.txtstartdate.Text.Trim & "  " & Me.txtstarttime.Text.Trim)

                    If txtstopdate.Text = "" Or txtstoptime.Text = "" Then
                        obj.endtime = System.Data.SqlTypes.SqlDateTime.MinValue.Value
                    Else
                        obj.endtime = objcommon.GetUSFormatDate(Me.txtstopdate.Text.Trim & " " & Me.txtstoptime.Text.Trim)
                    End If


                    ds = obj.GetValidatecrew()
                    If ds.Tables(0).Rows.Count > 0 Then


                        GrdHistoricalPendingEntry.DataSource = ds
                        GrdHistoricalPendingEntry.DataBind()
                        lblvcb.Text = "Following Employee or Vehicle No. are already Assigned in to Route"
                        AlertMessagebox.Show()


                        Return

                    End If

                Else


                End If

            End If

            Dim RetVal As String = ""
            Dim Message As String = ""

            Dim sqlParams(9) As SqlParameter
            sqlParams(0) = New SqlParameter("@cashOfficer1Id", Me.TxtAtmOff1id.Text)
            sqlParams(1) = New SqlParameter("@cashOfficer2Id", Me.DDatmoff2.SelectedValue)
            sqlParams(2) = New SqlParameter("@gunman1id", Me.ddlgunman1.SelectedValue)
            sqlParams(3) = New SqlParameter("@gunman2id", Me.ddlgunman2.SelectedValue)
            sqlParams(4) = New SqlParameter("@vehicleid", Me.ddlvehicle.SelectedValue)
            sqlParams(5) = New SqlParameter("@dailyrunid", Request.QueryString("id"))
            sqlParams(6) = New SqlParameter("@branchid", HdnBranchid.Value)
            sqlParams(7) = New SqlParameter("@retval", SqlDbType.NVarChar, 100, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(8) = New SqlParameter("@message", SqlDbType.NVarChar, 500, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "FWCVL_ValidateRouteLiablity", sqlParams)

            RetVal = sqlParams(7).Value
            Message = sqlParams(8).Value

            If RetVal = "Failed" Then
                lblmessage.ForeColor = Color.Red
                lblmessage.Text = Message
                Return
            End If


            Call SubmitValue(True, False)
        End Sub

        Private Sub lblsubup_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblsubup.ServerClick
            Call SubmitValue(False, True)
        End Sub

        '' Changes Made By Santosh R Dube (Start)

        'Protected Sub ddlvehicle_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlvehicle.SelectionChanged
        '    Dim vechid As String
        '    vechid = ddlvehicle.SelectedValue.ToString
        '    GetVehicleType(vechid)
        '    ddldriver.SelectedIndex = 0
        '    ddlgunman1.SelectedIndex = 0
        '    ddlgunman2.SelectedIndex = 0
        '    ddlloader1.SelectedIndex = 0
        '    ddlloader2.SelectedIndex = 0
        '    If Me.hdnvehicletypeid.Value <> PublicTransport Then
        '        Pendingcount()
        '        If pendCount = 0 Then
        '            Me.txtkmin.Enabled = True
        '        End If
        '        Me.txtkmout.Enabled = True
        '        Me.txtkmin.Text = Nothing
        '        Me.txtkmout.Text = Nothing
        '        Rangevalidator3.Visible = True
        '        Me.rfvkmout.Enabled = True
        '        Me.rvtxtkmout.Enabled = True
        '        GetMaxKm(vechid)
        '        If Me.hdnvehicletypeid.Value = 3 Then
        '            ddlgunman1.Enabled = False
        '            ddlgunman1branch.Enabled = False
        '            ddlgunman2branch.Enabled = False
        '            ddlgunman2.Enabled = False
        '            ddlloader1branch.Enabled = False
        '            ddlloader1.Enabled = False
        '            ddlloader2branch.Enabled = False
        '            ddlloader2.Enabled = False
        '            ddldriverbranch.Enabled = False
        '        Else
        '            ddlgunman1.Enabled = True
        '            ddlgunman1branch.Enabled = True
        '            ddlgunman2branch.Enabled = True
        '            ddlgunman2.Enabled = True
        '            ddlloader1branch.Enabled = True
        '            ddlloader1.Enabled = True
        '            ddlloader2branch.Enabled = True
        '            ddlloader2.Enabled = True
        '            ddldriverbranch.Enabled = True

        '        End If

        '        If CheckVehicleUsedInLastRoute(vechid, ddlvehicle.SelectedItem.Text) = True Then
        '            Me.ddlvehicle.ClearSelection()
        '            AlertMessagebox.Show()
        '            Return
        '        End If
        '    Else
        '            Me.txtkmin.Enabled = False
        '        Me.txtkmout.Enabled = False
        '        Me.txtkmin.Text = "N/A"
        '        Me.txtkmout.Text = "N/A"
        '        Me.LblKmIn.Text = "0"
        '        Me.lblfarrivalkm.Text = "0"
        '        'Me.lblst1.Text = "Null"
        '        Me.lblst1.Text = ""
        '        LblEndDate.Text = ""
        '        LblEndTime.Text = ""
        '        Label3.Visible = True
        '        'Label2.Visible = True
        '        'Label1.Visible = True
        '        Rangevalidator3.Visible = False
        '        Me.rfvkmout.Enabled = False
        '        Me.rvtxtkmout.Enabled = False
        '    End If
        '    'If (Me.hdnvehicletypeid.Value = Hired Or Me.hdnvehicletypeid.Value = PublicTransport) Then

        '    'End If
        'End Sub
        Private Function CheckVehicleUsedInLastRoute(ByVal vehicleid As Integer, ByVal vehicleno As String) As Boolean
            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
            Using con As SqlConnection = New SqlConnection(constring)
                Using cmd As SqlCommand = New SqlCommand("procIsVehicleUsedLastRoute", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@dailyrunid", Request.QueryString("id"))
                    cmd.Parameters.AddWithValue("@vehicleid", vehicleid)
                    cmd.Parameters.AddWithValue("@vehicleno", vehicleno)
                    cmd.Parameters.AddWithValue("@rundate", LblRunDate.Text)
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



        End Function
        Private Sub GetVehicleType(ByVal vehicleid As Integer)
            Dim objvehicle As New BrinksArya.BusinessLogicLayer.Vehicle
            Dim sda As SqlDataReader
            objvehicle.WhereClause = " where vehicleid=" & vehicleid
            sda = objvehicle.GetVehicleType()
            If sda.HasRows Then
                While sda.Read
                    Me.lblvehicletype.Text = "Vehicle Type :- " & sda(2)
                    Me.hdnvehicletypeid.Value = sda(1)

                End While
                '"Vehicle Type :- Security - Van"

                If Me.lblvehicletype.Text = "Vehicle Type :- Mobike" Or Me.lblvehicletype.Text = "Vehicle Type :- Public Transport" Then
                    LblDriverStar.Visible = False
                    rgvdriver.Visible = False
                    LblGunManStar.Visible = False
                    reggunman.Visible = False
                    ddldriver.Enabled = False
                    cvgunman2.Visible = False
                Else
                    LblDriverStar.Visible = True
                    rgvdriver.Visible = True
                    If hdnisDCVRoute.Value = 1 Then
                        LblGunManStar.Visible = False
                        reggunman.Visible = False
                    Else
                        LblGunManStar.Visible = True
                        reggunman.Visible = True
                    End If

                    ddldriver.Enabled = True
                    cvgunman2.Visible = True
                End If
                If Me.lblvehicletype.Text = "Vehicle Type :- Mobike" Or Me.lblvehicletype.Text = "Vehicle Type :- Hired" Then
                    lblVehicleno.Visible = True
                    txtVehicleno.Visible = True
                Else
                    lblVehicleno.Visible = False
                    txtVehicleno.Visible = False
                End If
                If Me.lblvehicletype.Text = "Vehicle Type :- Mobike" Then
                    ddlgunman1.Enabled = False
                    ddlgunman1branch.Enabled = False
                    ddlgunman2branch.Enabled = False
                    ddlgunman2.Enabled = False
                    ddlloader2.Enabled = False
                    ddlloader1.Enabled = False
                    ddlloader1branch.Enabled = False
                    ddlloader2branch.Enabled = False
                    ddldriverbranch.Enabled = False
                End If
            End If
            txtVehicleno.Text = ""
            sda.Close()
            objvehicle.Dispose()
        End Sub
        Sub GetMaxKm(ByVal vechid As String)
            Dim objdratm As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            '''''SELECT isnull(MAX(kmin),0) AS 'Max' FROM  v_GetVechicleLastKmInReading  where vehicleid = '0 and rundate < '1/16/2009'
            '' where vehicleid = 264 and rundate < '4/1/2009'
            objdratm.OrderBy = " order by rundate desc, kmin desc"
            objdratm.WhereClause = " where vehicleid = " & vechid & " and isclose = 1 and rundate < ='" & LblRunDate.Text & "'" & objdratm.OrderBy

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


                    'If max = 0 Then
                    '    Rangevalidator2.MaximumValue = max + 1
                    'Else
                    '    Rangevalidator2.MaximumValue = max
                    'End If
                Loop
            Else
                Me.txtkmout.Text = "0"
            End If
            objreder.Close()
            objdratm.Dispose()
            objcommon.Dispose()
        End Sub
        '' Changes Made By Santosh R Dube (End)
        ''' Changes Made By Santosh R Dube (Start) as on 05-12-2008
        Public Sub Pendingcount()
            Dim ExceptionId As Integer
            Dim RouteStatus As Integer

            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oC As New BrinksArya.BusinessLogicLayer.Common
            obj.dailyrunid = Request.QueryString("id")
            ExceptionId = Nothing
            ExceptionId = obj.GetRSCount
            pendCount = ExceptionId
            RouteStatus = obj.RouteStatus

            Me.hdnpendingcnt.Value = pendCount

            If RouteStatus > 0 Then
                LblRouteStatus.Text = ""
            Else
                LblRouteStatus.Text = "Route Not Started"
            End If

            obj.Dispose()
        End Sub
        Public Sub disp()
            If pendCount > 0 Or pendCount = -2 Then
                txtkmin.Enabled = False
                txtstoptime.Enabled = False
                txtstopdate.Enabled = False
                Me.rfvstopdate.Enabled = False
                Me.rfvstoptime.Enabled = False

                If pendCount = -2 Then
                    LblCount.Text = "No ATM/Stops are Assigned."
                    Me.hdnarrivaldate.Value = txtstartdate.Text
                    Me.hdnarrivaltime.Value = txtstarttime.Text
                Else
                    LblCount.Text = "Total Pending Calls Are : " & pendCount & "."
                End If

                LblCount.ForeColor = Color.Red
                If Me.hdnvehicletypeid.Value = PublicTransport Then
                    Me.txtkmout.Enabled = False
                    Me.txtkmout.Text = "N/A"
                    Me.txtkmin.Text = "N/A"
                    Rangevalidator3.Visible = False
                    Me.rfvkmout.Enabled = False
                    Me.rvtxtkmout.Enabled = False
                    Dim dataentrycnt As Integer = GetDataEntryCount(Request.QueryString("id"))
                    If dataentrycnt = 0 Then
                        LblKmIn.Text = "0"
                        LblEndDate.Text = ""
                        LblEndTime.Text = ""
                        Me.lblfarrivalkm.Text = "0"
                        'Me.lblst1.Text = "Null"
                        LblKmIn.Text = "0"
                        LblEndDate.Text = ""
                        LblEndTime.Text = ""
                        Me.lblfarrivalkm.Text = "0"
                        Me.lblst1.Text = ""
                        Label3.Visible = True
                        'Label2.Visible = True
                        'Label1.Visible = True
                    End If
                End If
            Else
                If Me.hdnvehicletypeid.Value = PublicTransport Then
                    Me.txtkmin.Enabled = False
                    Me.txtkmout.Enabled = False
                    Me.txtkmout.Text = "N/A"
                    Me.txtkmin.Text = "N/A"
                    Rangevalidator3.Visible = False
                    Me.rvtxtkmout.Enabled = False
                Else
                    Me.rfvkmin.Enabled = True
                    Me.rfvkmout.Enabled = True
                    Me.rvtxtkmout.Enabled = True
                End If

                LblCount.Text = "All Calls Are Completed. "
                LblCount.ForeColor = Color.Black
            End If
        End Sub
        ''' Changes Made By Santosh R Dube (End) as on 05-12-2008...
        ''' 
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

                If diffkm > 200 Then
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
                    h = (Convert.ToInt16(dtdif) / 60) '' gives hrs

                    Dim d As String
                    ''
                    Dim ln As Integer
                    ln = h.ToString.IndexOf(".")
                    If ln > 0 Then
                        d = h.ToString.Substring(0, h.ToString.IndexOf("."))
                        m = Convert.ToInt64(dtdif) - (Convert.ToInt32(d) * 60)
                    Else
                        d = (Convert.ToInt16(dtdif) / 60)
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
            If diffkm > 200 Then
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
                h = (Convert.ToInt16(dtdif) / 60) '' gives hrs

                Dim d As String
                ''
                Dim ln As Integer
                ln = h.ToString.IndexOf(".")
                If ln > 0 Then
                    d = h.ToString.Substring(0, h.ToString.IndexOf("."))
                    m = Convert.ToInt64(dtdif) - (Convert.ToInt32(d) * 60)
                Else
                    d = (Convert.ToInt16(dtdif) / 60)
                End If

                Dim HrMn As String

                If h < 1 Then
                    HrMn = dtdif & " Minutes."
                Else
                    HrMn = d & " Hrs and " & m & " Miuntes"
                End If

                'dtdif = DateDiff(DateInterval.Hour, System.DateTime.Parse(dt1), System.DateTime.Parse(dt2))
                lblmsg.Text = "Vechicle has travelled " & diffkm & " Km in " & HrMn & ". If you want to continue then click submit or submit & exit button."
                'val = val + 1
            Else
                lblmsg.Text = ""

            End If
        End Sub

        Public Sub RouteStatus(ByVal dailyrunid As String)
            'Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            ''Dim objreder As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            ''Dim objc As New BrinksArya.BusinessLogicLayer.Common
            'objrsdailyrun.WhereClause = " where dailyrunid='" & dailyrunid & "'"
        End Sub

        Public Sub CheckEmpCnt()

            If (DDatmoff2.SelectedItem.Value = 0) Then
                CntEmp = CntEmp
            Else
                CntEmp = CntEmp + 1
            End If
            If (ddlgunman1.SelectedItem.Value = 0) Then
                CntEmp = CntEmp
            Else
                CntEmp = CntEmp + 1
            End If
            If (ddlgunman2.SelectedItem.Value = -1) Then
                CntEmp = CntEmp
            Else
                CntEmp = CntEmp + 1
            End If
            If (ddlloader1.SelectedItem.Value = 0) Then
                CntEmp = CntEmp
            Else
                CntEmp = CntEmp + 1
            End If
            If (ddlloader2.SelectedItem.Value = -1) Then
                CntEmp = CntEmp
            Else
                CntEmp = CntEmp + 1
            End If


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
        Private Function GetVehicleTypeSharing(ByVal SharedBranchID As Integer) As String
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim arr As New BASS.BrinksArya.BusinessLogicLayer.Collections.SharedResourcesCollection
            Dim str As New StringBuilder
            obj.WhereClause = " where branchid = " & lblbranchid.Text & " and sharedbranchid= " & SharedBranchID
            arr = obj.GetVehcielTypeSharing(False)

            If arr(0).ishirvehiclesharing = 1 And arr(0).issecvehiclesharing = 1 And arr(0).ispubvehiclesharing = 1 Then
                str.Append(" and vehicletypeid in (" & ConfigurationManager.AppSettings("HiredVanId") & "," & ConfigurationManager.AppSettings("SecurityVanId") & "," & ConfigurationManager.AppSettings("PublicTransportId") & ")")
            End If

            If arr(0).issecvehiclesharing = 1 And arr(0).ispubvehiclesharing = 1 And arr(0).ishirvehiclesharing = 0 Then
                str.Append(" and vehicletypeid in (" & ConfigurationManager.AppSettings("SecurityVanId") & "," & ConfigurationManager.AppSettings("PublicTransportId") & ")")
            End If

            If arr(0).issecvehiclesharing = 1 And arr(0).ishirvehiclesharing = 1 And arr(0).ispubvehiclesharing = 0 Then
                str.Append(" and vehicletypeid in (" & ConfigurationManager.AppSettings("SecurityVanId") & "," & ConfigurationManager.AppSettings("HiredVanId") & ")")
            End If

            If arr(0).ishirvehiclesharing = 1 And arr(0).ispubvehiclesharing = 1 And arr(0).issecvehiclesharing = 0 Then
                str.Append(" and vehicletypeid in (" & ConfigurationManager.AppSettings("HiredVanId") & "," & ConfigurationManager.AppSettings("PublicTransportId") & ")")
            End If

            If arr(0).ispubvehiclesharing = 1 And arr(0).issecvehiclesharing = 0 And arr(0).ishirvehiclesharing = 0 Then
                str.Append(" and vehicletypeid in (" & ConfigurationManager.AppSettings("PublicTransportId") & ")")
            End If
            If arr(0).issecvehiclesharing = 1 And arr(0).ispubvehiclesharing = 0 And arr(0).ishirvehiclesharing = 0 Then
                str.Append(" and vehicletypeid in (" & ConfigurationManager.AppSettings("SecurityVanId") & ")")
            End If
            If arr(0).ishirvehiclesharing = 1 And arr(0).ispubvehiclesharing = 0 And arr(0).issecvehiclesharing = 0 Then
                str.Append(" and vehicletypeid in (" & ConfigurationManager.AppSettings("HiredVanId") & ")")
            End If

            Return str.ToString()
        End Function
        Protected Sub ddlvehiclebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlvehiclebranch.SelectedIndexChanged
            Call BindVehicle_Sharing(Me.ddlvehiclebranch.SelectedItem.Value)
            GetVehicleDetails(Me.ddlvehiclebranch.SelectedItem.Value, Me.hdnvehicleid.Value)
        End Sub
        Sub BindVehicle_Sharing(ByVal branchid As Integer)
            Dim objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim WhrClause As String = Nothing
            If lblbranchid.Text <> branchid Then
                WhrClause = GetVehicleTypeSharing(branchid)
            End If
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
            objemp.Dispose()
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
            objemp.Dispose()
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
                Me.hdnvehicletypeid.Value = vehiclecoll(0).vehicleoptionid
                'While vendorcoll.Read
                '    Me.lblvehicletype.Text = "Vehicle Type :- " & vendorcoll(2)
                '    Me.hdnvehicletypeid.Value = vendorcoll(1)

                'End While
                '"Vehicle Type :- Security - Van"

                If Me.lblvehicletype.Text = "Vehicle Type :- Mobike" Or Me.lblvehicletype.Text = "Vehicle Type :- Public Transport" Then
                    LblDriverStar.Visible = False
                    rgvdriver.Visible = False
                    LblGunManStar.Visible = False
                    reggunman.Visible = False
                    ddldriver.Enabled = False
                    cvgunman2.Visible = False
                Else
                    LblDriverStar.Visible = True
                    rgvdriver.Visible = True
                    LblGunManStar.Visible = True
                    reggunman.Visible = True
                    ddldriver.Enabled = True
                    cvgunman2.Visible = True
                End If
                If Me.lblvehicletype.Text = "Vehicle Type :- Mobike" Or Me.lblvehicletype.Text = "Vehicle Type :- Hired" Then
                    lblVehicleno.Visible = True
                    txtVehicleno.Visible = True
                Else
                    lblVehicleno.Visible = False
                    txtVehicleno.Visible = False
                End If
            End If
            txtVehicleno.Text = ""
            'sda.Close()
            objvehicle.Dispose()
        End Sub

        Protected Sub ddlgunman1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgunman1branch.SelectedIndexChanged
            Call BindGunman1_Sharing(Me.ddlgunman1branch.SelectedItem.Value)
        End Sub

        Protected Sub ddlgunman2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgunman2branch.SelectedIndexChanged
            Call BindGunman2_Sharing(Me.ddlgunman2branch.SelectedItem.Value)
        End Sub

        Protected Sub ddlloader1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloader1branch.SelectedIndexChanged
            Call BindLoader1_Sharing(Me.ddlloader1branch.SelectedItem.Value)
        End Sub

        Protected Sub ddlloader2branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloader2branch.SelectedIndexChanged
            Call BindLoader2_Sharing(Me.ddlloader2branch.SelectedItem.Value)
        End Sub
        Protected Sub ddlvehicle_SelectionChanged(ByVal sender As Object, ByVal e As Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs) Handles ddlvehicle.SelectionChanged

            Dim vechid As Integer
            vechid = Convert.ToInt32(ddlvehicle.SelectedItem.Value)
            hdnselectedvehicleid.Value = vechid
            GetVendor(vechid)
            GetVehicleType(vechid)
            ddldriver.SelectedIndex = 0
            ddlgunman1.SelectedIndex = 0
            ddlgunman2.SelectedIndex = 0
            ddlloader1.SelectedIndex = 0
            ddlloader2.SelectedIndex = 0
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

                Pendingcount()
                    If pendCount = 0 Then
                        Me.txtkmin.Enabled = True
                    End If
                    Me.txtkmout.Enabled = True
                    Me.txtkmin.Text = Nothing
                    Me.txtkmout.Text = Nothing
                    Rangevalidator3.Visible = True
                    Me.rfvkmout.Enabled = True
                    Me.rvtxtkmout.Enabled = True
                    GetMaxKm(vechid)
                    If Me.hdnvehicletypeid.Value = 3 Then
                        ddlgunman1.Enabled = False
                        ddlgunman1branch.Enabled = False
                        ddlgunman2branch.Enabled = False
                        ddlgunman2.Enabled = False
                        ddlloader1branch.Enabled = False
                        ddlloader1.Enabled = False
                        ddlloader2branch.Enabled = False
                        ddlloader2.Enabled = False
                        ddldriverbranch.Enabled = False
                    Else
                        ddlgunman1.Enabled = True
                        ddlgunman1branch.Enabled = True
                        ddlgunman2branch.Enabled = True
                        ddlgunman2.Enabled = True
                        ddlloader1branch.Enabled = True
                        ddlloader1.Enabled = True
                        ddlloader2branch.Enabled = True
                        ddlloader2.Enabled = True
                        ddldriverbranch.Enabled = True

                    End If



                Else
                    Me.txtkmin.Enabled = False
                Me.txtkmout.Enabled = False
                Me.txtkmin.Text = "N/A"
                Me.txtkmout.Text = "N/A"
                Me.LblKmIn.Text = "0"
                Me.lblfarrivalkm.Text = "0"
                'Me.lblst1.Text = "Null"
                Me.lblst1.Text = ""
                LblEndDate.Text = ""
                LblEndTime.Text = ""
                Label3.Visible = True
                'Label2.Visible = True
                'Label1.Visible = True
                Rangevalidator3.Visible = False
                Me.rfvkmout.Enabled = False
                Me.rvtxtkmout.Enabled = False
            End If
            GetVehicleDetails(vechid, Me.hdnvehicleid.Value)


            'Dim vechid As Integer
            'vechid = Convert.ToInt32(ddlvehicle.SelectedItem.Value)
            'hdnselectedvehicleid.Value = vechid
            'GetVendor(vechid)
            ''GetVendor(vechid)
            'ddldriver.SelectedIndex = 0
            'ddlgunman1.SelectedIndex = 0
            'ddlgunman2.SelectedIndex = 0
            'ddlloader1.SelectedIndex = 0
            'ddlloader2.SelectedIndex = 0
            'If Me.hdnvehicletypeid.Value <> PublicTransport Then
            '    Pendingcount()
            '    If pendCount = 0 Then
            '        Me.txtkmin.Enabled = True
            '    End If
            '    Me.txtkmout.Enabled = True
            '    Me.txtkmin.Text = Nothing
            '    Me.txtkmout.Text = Nothing
            '    Rangevalidator3.Visible = True
            '    Me.rfvkmout.Enabled = True
            '    Me.rvtxtkmout.Enabled = True
            '    GetMaxKm(vechid)
            '    If CheckVehicleUsedInLastRoute(vechid, ddlvehicle.SelectedItem.Text) = True Then
            '        Me.ddlvehicle.ClearSelection()
            '        AlertMessagebox.Show()
            '        Return
            '    End If


            'Else
            '    Me.txtkmin.Enabled = False
            '    Me.txtkmout.Enabled = False
            '    Me.txtkmin.Text = "N/A"
            '    Me.txtkmout.Text = "N/A"
            '    Me.LblKmIn.Text = "0"
            '    Me.lblfarrivalkm.Text = "0"
            '    'Me.lblst1.Text = "Null"
            '    Me.lblst1.Text = ""
            '    LblEndDate.Text = ""
            '    LblEndTime.Text = ""
            '    Label3.Visible = True
            '    'Label2.Visible = True
            '    'Label1.Visible = True
            '    Rangevalidator3.Visible = False
            '    Me.rfvkmout.Enabled = False
            '    Me.rvtxtkmout.Enabled = False
            'End If
            'GetVehicleDetails(vechid, Me.hdnvehicleid.Value)
            ''If (Me.hdnvehicletypeid.Value = Hired Or Me.hdnvehicletypeid.Value = PublicTransport) Then

            ''End If
        End Sub


        'Method is for checking that selected ATM Officer is already assign or not for same rundate
        Private Sub CheckATMOfficerExistence(ByVal ddl As DropDownList, ByVal id As Integer, ByVal AtmOff As Integer, ByVal Branch As Integer, ByVal ATMOffNo As Integer, ByVal Name As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim ds As DataSet
            Dim ATMOffva As Integer
            obj.dailyrunid = Request.QueryString("id")
            obj.atmofficer1empid = AtmOff
            obj.branchid = Branch

            ATMOffva = ATMOffNo
            ds = obj.GetATMOfficerCountForDailyRun()
            If (ds.Tables.Count > 0) Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    Dim activityGuids As New List(Of String)()
                    For Each row As DataRow In ds.Tables(0).Rows

                        activityGuids.Add(Convert.ToString(row.Item("routeid")))

                    Next
                    Select Case ATMOffva

                        Case 1
                            bindAtmofficer2_Sharing(Branch)


                    End Select

                    If Not ddl.Items.FindByValue(id) Is Nothing Then
                        ddl.ClearSelection()
                        'ddl.SelectedIndex = 1
                        ddl.Items.FindByValue(id).Selected = True
                    Else
                        ddl.SelectedIndex = 1
                    End If


                    Dim routids As String = [String].Join(",", activityGuids.ToArray())
                    Dim massage As String = Name & " is already assign to Route " + routids
                    'ScriptManager.RegisterStartupScript(Page, Page.GetType, Guid.NewGuid().ToString(), "alert('" & massage & "')", True)
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('" & massage & "');", True)


                    Return
                End If

            End If
        End Sub

        Private Sub GetVehicleDetails(ByVal vehicleid As Integer, ByVal id As Integer)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim ds As DataSet

            obj.rundate = Request.QueryString("rundate")
            obj.vehicleno = vehicleid
            obj.branchid = ddlatmo2branch.SelectedValue

            ds = obj.GetVehicleCountForDailyRun()
            If (ds.Tables.Count > 0) Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    Dim activityGuids As New List(Of String)()
                    For Each row As DataRow In ds.Tables(0).Rows

                        activityGuids.Add(Convert.ToString(row.Item("routeid")))

                    Next
                    If Not Me.ddlvehicle.Items.FindItemByValue(id) Is Nothing Then
                        'Me.ddlvehicle.ClearSelection()
                        'ddl.SelectedIndex = 1
                        'Me.ddlvehicle.Items.FindItemByValue(id).Selected = True
                        Me.ddlvehicle.SelectedValue = id
                    Else
                        Me.ddlvehicle.SelectedItemIndex = 1
                    End If
                    Dim routids As String = [String].Join(",", activityGuids.ToArray())
                    Dim massage As String = "Vehicle is already assign to Route " + routids
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('" & massage & "');", True)
                    'ddlvehicle.SelectedItemIndex = 0
                End If
            End If

        End Sub

        Protected Sub DDatmoff2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDatmoff2.SelectedIndexChanged
            CheckATMOfficerExistence(DDatmoff2, Me.hdnatmofficer2empid.Value, DDatmoff2.SelectedValue, Me.ddlatmo2branch.SelectedItem.Value, 1, DDatmoff2.SelectedItem.Text)
            DisplayFourWheelerCVLLimit(Me.TxtAtmOff1id.Text, DDatmoff2.SelectedValue, Me.ddlgunman1.SelectedValue, ddlgunman2.SelectedValue, Me.ddlvehicle.SelectedValue, Request.QueryString("id"))
        End Sub
        Private Sub DisplayFourWheelerCVLLimit(cashOfficer1Id As Integer, cashOfficer2Id As Integer, gunman1id As Integer, gunman2id As Integer, vehicleid As String, dailyrunid As String)
            Dim ds As New DataSet()
            Dim RetVal As String = ""

            Dim sqlParams(7) As SqlParameter
            sqlParams(0) = New SqlParameter("@cashOfficer1Id", cashOfficer1Id)
            sqlParams(1) = New SqlParameter("@cashOfficer2Id", cashOfficer2Id)
            sqlParams(2) = New SqlParameter("@gunman1id", gunman1id)
            sqlParams(3) = New SqlParameter("@gunman2id", gunman2id)
            sqlParams(4) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(5) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(6) = New SqlParameter("@retval", SqlDbType.NVarChar, 100, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "FWCVL_GetCVLLimit", sqlParams)

            RetVal = sqlParams(6).Value

            Me.lblFourWheelerCVLLimit.Text = RetVal

        End Sub



        Protected Sub ddlgunman1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgunman1.SelectedIndexChanged
            CheckATMOfficerExistence(ddlgunman1, Me.hdngunman1id.Value, ddlgunman1.SelectedValue, ddlgunman1branch.SelectedValue, 2, ddlgunman1.SelectedItem.Text)
            If ddlgunman1.SelectedItem.Text = ddlgunman2.SelectedItem.Text Then
                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Gunman2 and Gunman1 cannot be Same');", True)
                ddlgunman1.SelectedIndex = 0
                'Dim jscript1 As String
                'jscript1 = "<script language=JavaScript>alert('Gunman1 and Gunman2 cannot be Same!!!')</script>"
                'RegisterClientScriptBlock("scr", jscript1)

            End If
            DisplayFourWheelerCVLLimit(Me.TxtAtmOff1id.Text, DDatmoff2.SelectedValue, Me.ddlgunman1.SelectedValue, ddlgunman2.SelectedValue, Me.ddlvehicle.SelectedValue, Request.QueryString("id"))

        End Sub

        Protected Sub ddlgunman2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgunman2.SelectedIndexChanged
            CheckATMOfficerExistence(ddlgunman2, Me.hdngunman2id.Value, ddlgunman2.SelectedValue, ddlgunman2branch.SelectedValue, 3, ddlgunman2.SelectedItem.Text)
            If ddlgunman1.SelectedItem.Text = ddlgunman2.SelectedItem.Text Then

                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Gunman2 and Gunman1 cannot be Same');", True)
                ddlgunman2.SelectedIndex = 0
                'Dim jscript1 As String
                'jscript1 = "<script language=JavaScript>alert('Gunman1 and Gunman2 cannot be Same!!!')</script>"
                'RegisterClientScriptBlock("scr", jscript1)


            End If
            DisplayFourWheelerCVLLimit(Me.TxtAtmOff1id.Text, DDatmoff2.SelectedValue, Me.ddlgunman1.SelectedValue, ddlgunman2.SelectedValue, Me.ddlvehicle.SelectedValue, Request.QueryString("id"))

        End Sub

        Protected Sub ddlloader1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloader1.SelectedIndexChanged
            CheckATMOfficerExistence(ddlloader1, Me.hdnloader1id.Value, ddlloader1.SelectedValue, ddlloader1branch.SelectedValue, 3, ddlloader1.SelectedItem.Text)

            If ddlloader1.SelectedItem.Text = ddlloader2.SelectedItem.Text Then
                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Loader1 and Loader2 cannot be Same');", True)
                ddlloader1.SelectedIndex = 0

            End If

        End Sub

        Protected Sub ddlloader2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloader2.SelectedIndexChanged
            CheckATMOfficerExistence(ddlloader2, Me.hdnloader2id.Value, ddlloader2.SelectedValue, ddlloader2branch.SelectedValue, 4, ddlloader2.SelectedItem.Text)

            If ddlloader2.SelectedItem.Text = ddlloader1.SelectedItem.Text Then

                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Loader2 and Loader1 cannot be Same');", True)
                ddlloader2.SelectedIndex = 0
            End If
        End Sub

        Private Sub ddlatmo1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlatmo1.SelectedIndexChanged
            If Me.ddlatmo1.SelectedItem.Value = 0 Then
                Me.hdnatm1id.Value = -1
            Else
                Me.hdnatm1id.Value = Me.ddlatmo1.SelectedItem.Value
            End If
        End Sub
    End Class

End Namespace
