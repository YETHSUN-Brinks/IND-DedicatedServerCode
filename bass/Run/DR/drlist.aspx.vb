Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS
    Public Class drlist
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private bSearch As Boolean
        Private Image As String
        Private Image_Name As String = Nothing
        Private drid As String
        Private currpage As Integer
        Private dailyrunid As String
        Private branchid As String
        Private rundate As String
        Shared dailyrunatmids As String
        Dim Isallowed As Integer


#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents lbprev As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbnext As System.Web.UI.WebControls.HyperLink
        Protected WithEvents dlbc1 As System.Web.UI.WebControls.DataList

        Protected WithEvents ddloff1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddloff2 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlvehicle As System.Web.UI.WebControls.DropDownList
        Protected WithEvents cmddel As System.Web.UI.WebControls.ImageButton
        Protected WithEvents cmdsave As System.Web.UI.WebControls.ImageButton
        Protected WithEvents lbrun As System.Web.UI.WebControls.LinkButton
        Protected WithEvents lblvehicle As System.Web.UI.WebControls.Label
        Protected WithEvents lblatmoff1 As System.Web.UI.WebControls.Label
        Protected WithEvents lblatmoff2 As System.Web.UI.WebControls.Label
        Protected WithEvents txtatmamt As System.Web.UI.WebControls.TextBox




        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Master.Page.Title = "Daily Run Finalization"
            Try
                'lblsearch.Text = session("BRANCH_IDS") comments  
                HdnBranchid.Value = Convert.ToString(Session("branchid"))

                ' getpermationforbranchhoildayroute() changes done by kiran '27/08/2018'

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("drlist.aspx")
                    'Call BindArrayRunno()
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Me.txtrundate.Text = objcommon.getBritishFormatDate(Now())
                            Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Call bindbranch()
                            Me.ddlbranch.ClearSelection()
                            'Me.ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            'Call bindrunno(Session("branchid"))
                            'lblsearch.Text = " where branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"
                            lblsearch.Text = "where branchid = -1 "
                            Call bindDrlist("dailyrunid")
                            bindRunType()

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../../blankpage.aspx")
            End Try
        End Sub

        Public Function getpermationforbranchhoildayroute() As DataTable
            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()
            Dim sqlquery As String = "SELECT *  from Tbl_BranchwiseImage where  IsallowedHoildayRoute=1 and brnachid = " + HdnBranchid.Value + ""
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
        Sub bindRunType()
            Dim Objruntype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            ddlRunType.DataSource = Objruntype.BindMergeRunTypeForDRRUN()
            ddlRunType.DataBind()
            ddlRunType.Items.Insert(0, "--Select--")

        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by branchname"
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindrunno(ByVal branchid As Integer)
            Dim objrunno As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim ScriptString As StringBuilder = New StringBuilder
            Dim i As Integer = 0
            If Not txtrundate.Text = "" Then
                objrunno.WhereClause = " where rundate='" & objcommon.GetUSFormatDate(txtrundate.Text) & "' and branchid=" & branchid
            Else
                objrunno.WhereClause = " where   branchid=" & branchid
            End If

            'Me.ddlrouteno.DataSource = objrunno.GetDailyRun(True)
            'Me.ddlrouteno.DataBind()

            objrunno.Dispose()
            objcommon.Dispose()

        End Sub
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Sub BindArrayRunno()
            Dim objrunno As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim ScriptString As StringBuilder = New StringBuilder
            Dim i As Integer = 0

            objrunno.WhereClause = " where rundate='" & Now.Today & "'"
            Dim obj As SqlDataReader = objrunno.GetDataReaderRunno()
            ScriptString.Append("<script language=""javascript"">")
            ScriptString.Append("var RunText = new Array();")
            ScriptString.Append("var RunValue = new Array();")
            ScriptString.Append("var RunComper = new Array();")
            If obj.HasRows Then
                Do While obj.Read
                    ScriptString.Append("RunText[" & i & "]=""" & obj("runno") & """;")
                    ScriptString.Append("RunValue[" & i & "]=""" & obj("runno") & """;")
                    ScriptString.Append("RunComper[" & i & "]=""" & obj("branchid") & """;")
                    i = i + 1
                Loop
                ScriptString.Append("</script>")
            Else
                ScriptString.Append("</script>")
            End If
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "src", ScriptString.ToString)
            objrunno.Dispose()
            obj.Close()

        End Sub
        Sub bindDrlist(ByVal ComandName As String)
            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
            Dim objpds As New PagedDataSource

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objMr.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                objMr.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If


            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If

            objMr.WhereClause = lblsearch.Text
            ' objpds.DataSource = objMr.GetDailyRunNotFinalised(False)
            objpds.DataSource = objMr.GetDailyRunNotFinalised_new(False)
            objpds.AllowPaging = True

            objpds.PageSize = PAGE_SIZE

            objpds.CurrentPageIndex = currpage - 1

            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1

            End If

            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount

            dlbc.DataSource = objpds
            dlbc.DataBind()
            dlbc.Dispose()

            ViewState("pagecount") = objpds.PageCount

            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                fillpages()
            End If
            objMr.Dispose()
            objpds = Nothing
            'Call bindrunno(Me.ddlbranch.SelectedValue)
        End Sub
        Private Sub fillpages()
            Dim i As Integer
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call bindDrlist(imgbtn.CommandName)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call bindDrlist(imgbtn.CommandName)
        End Sub
        Private Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property
        Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set

        End Property

        Private Function GetEmployeeLockType(ByVal Dailyrunid As String) As ArrayList
            Dim sql As String = "select distinct upperlocktypecode from V_DailyRunAtmNotFinalised where dailyrunid = '" & Dailyrunid & "'"
            Dim dr As SqlDataReader
            Dim al As New ArrayList
            dr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            If dr.HasRows Then
                While dr.Read
                    al.Add(dr("upperlocktypecode"))
                End While
            End If
            dr.Close()
            Return al
        End Function
        Private Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound
            Dim ddloff1 As DropDownList
            Dim ddloff2 As DropDownList
            Dim ddlvehicle As DropDownList
            Dim lblatmoff1 As Label
            Dim lblatmoff2 As Label
            Dim lbliscomp As Label
            Dim lblcomp As String
            Dim lblbranch, slblbranchname As Label
            Dim lblvehicleid As Label
            Dim hdnatmo1id, hdnatmo2id, hdnSatmo1id, hdnSatmo2id As HiddenField
            Dim Objoff1 As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
            Dim Objoff2 As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim Objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim hledit, hleplus As HyperLink
            Dim cmddel, cmdcompleted As ImageButton
            Dim amt As TextBox
            Dim hlplusstop As HyperLink
            Dim hlplusadhocstop As HyperLink
            Dim hlplusorder As HyperLink
            'add for BGVS
            Dim hlpluscase As HyperLink
            '------------------------
            Dim lblbranchid, lblshiftid As Integer
            Dim ibsort, imbassignAtmO, imbassignAtmOS As ImageButton

            Dim cmdsave, sibadd As ImageButton
            Dim dailyrunid, lblrundate As String
            Dim ar As ArrayList
            Dim lblatmf1, lblatm2, slblatm1, slblatm2, lblv, slblv, lblatmo1, lblatmo2, lblatmo1id, lblruntypeid, slblruntypeid,slblisdcv As Label
            Dim ibaddmul As ImageButton
            Dim slblrunamt, lblrouteamt As Label

            '' Changes Made by Santosh (Start)

            Dim lbrundate As Label
            Dim lblst, lblend As Label
            Dim linkrunno As LinkButton ' chages by shakti 03.11.2016  
            Dim Hdnishoilday As HiddenField
            Dim hdnisallowed As HiddenField
            Dim lblisdcv As Label


            '' Changes Made by Santosh (End)

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                    ibaddmul = CType(e.Item.FindControl("ibaddmul"), ImageButton)
                    ibaddmul.Attributes.Add("OnClick", "return OpenWindow(2,'','');")

                Case ListItemType.Item

                    lblbranchid = CType(e.Item.FindControl("lblbranchid"), Label).Text
                    lblshiftid = CType(e.Item.FindControl("lblshiftid"), Label).Text
                    lblrundate = CType(e.Item.FindControl("lblrundate"), Label).Text
                    lbliscomp = CType(e.Item.FindControl("lbliscomp"), Label)
                    ddloff1 = CType(e.Item.FindControl("ddloff1"), DropDownList)
                    ddloff2 = CType(e.Item.FindControl("ddloff2"), DropDownList)
                    lblatmf1 = CType(e.Item.FindControl("lblatmf1"), Label)
                    lblatm2 = CType(e.Item.FindControl("lblatm2"), Label)
                    lblatmoff1 = CType(e.Item.FindControl("lblatmoff1"), Label)
                    lblatmoff2 = CType(e.Item.FindControl("lblatmoff2"), Label)
                    dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    amt = CType(e.Item.FindControl("txtrouteamt"), TextBox)
                    hleplus = CType(e.Item.FindControl("hleplus"), HyperLink)
                    cmdcompleted = CType(e.Item.FindControl("cmdcompleted"), ImageButton)
                    hlplusstop = CType(e.Item.FindControl("hlplusstop"), HyperLink)
                    hlplusadhocstop = CType(e.Item.FindControl("hlplusadhocstop"), HyperLink)
                    hlplusorder = CType(e.Item.FindControl("hlplusorder"), HyperLink)
                    'add for BGVS
                    hlpluscase = CType(e.Item.FindControl("hlpluscase"), HyperLink)
                    lblcomp = CType(e.Item.FindControl("lblcomp"), Label).Text
                    cmdsave = CType(e.Item.FindControl("cmdsave"), ImageButton)
                    lblatmo1 = CType(e.Item.FindControl("lblatmo1"), Label)
                    lblatmo2 = CType(e.Item.FindControl("lblatmo2"), Label)
                    lblatmo1id = CType(e.Item.FindControl("lblatmo1id"), Label)
                    hdnatmo1id = CType(e.Item.FindControl("hdnatmo1id"), HiddenField)
                    hdnatmo2id = CType(e.Item.FindControl("hdnatmo2id"), HiddenField)
                    lblrouteamt = CType(e.Item.FindControl("lblrouteamt"), Label)
                    lblbranch = CType(e.Item.FindControl("lblbranch"), Label)
                    lblruntypeid = CType(e.Item.FindControl("lblruntypeid"), Label)
                    linkrunno = CType(e.Item.FindControl("lbrun"), LinkButton)
                    Hdnishoilday = CType(e.Item.FindControl("Hdnishoilday"), HiddenField)
                    hdnisallowed = CType(e.Item.FindControl("hdnisallowed"), HiddenField)
                    lblisdcv = CType(e.Item.FindControl("lblisdcv"), Label)

                    imbassignAtmO = CType(e.Item.FindControl("imbassignAtmO"), ImageButton)
                    imbassignAtmO.Attributes.Add("OnClick", "return OpenAssignAtmO('assignAtmO.aspx','" & dailyrunid & "','" & e.Item.ItemIndex + 1 & "','" & lblatmo1.ClientID & "','" & lblatmo2.ClientID & "','" & lblbranchid & "','" & hdnatmo1id.ClientID & "','" & hdnatmo2id.ClientID & "','" & hdnatmo1id.Value & "','" & hdnatmo2id.Value & "','" & lblrouteamt.Text & "','" & lblbranch.Text & "');")

                    If lblruntypeid.Text = "3" And lblisdcv.Text = "1" Then
                        hleplus.Visible = False
                        hlplusorder.Visible = False
                        hlpluscase.Visible = False
                        hlplusstop.Visible = True
                        hlplusadhocstop.Visible = True


                    Else
                        If lblruntypeid.Text = "4" Then

                            hlplusstop.Visible = False
                            hlplusadhocstop.Visible = False
                            hleplus.Visible = False
                            hlplusorder.Visible = False
                            'add for BGVS
                            hlpluscase.Visible = False

                        Else

                            hlplusstop.Visible = True
                            hlplusadhocstop.Visible = True
                            hleplus.Visible = True
                            hlplusorder.Visible = True
                            'add for BGVS
                            hlpluscase.Visible = False

                        End If

                        'shakti 22032016
                        If Session("branchid") = "0" Then

                            hlplusorder.Visible = True

                        ElseIf Session("branchid") <> "1" Then

                            hlplusorder.Visible = False

                        End If
                        'end
                        'add for BGVS
                        If Session("branchid") = "0" Then

                            hlpluscase.Visible = True

                        ElseIf Session("branchid") <> "1" Then

                            hlpluscase.Visible = False

                        End If
                        'end	
                        'If Isallowed = 1 Then
                        If hdnisallowed.Value = "1" Then
                            If Hdnishoilday.Value = "1" And lblruntypeid.Text <> "6" Then

                                hleplus.Visible = False

                            ElseIf Hdnishoilday.Value = "0" Then

                                hleplus.Visible = True

                            End If

                        End If




                        'START - Added by Wasim on 17/01/2017
                        If lblruntypeid.Text = "6" Then
                            imbassignAtmO.Visible = False
                        Else
                            imbassignAtmO.Visible = True
                        End If
                        'END - Added by Wasim on 17/01/2017



                        '' Changes Made by Santosh (Start)
                        lbrundate = CType(e.Item.FindControl("lbrundate"), Label)
                        lblst = CType(e.Item.FindControl("lblst"), Label)
                        lblend = CType(e.Item.FindControl("lblend"), Label)
                        ' '' Changes Made by Santosh (End)

                        If lbliscomp.Text = "-1" Then
                            cmddel.Visible = False
                            cmdsave.Visible = False
                            ddloff1.Visible = False
                            ddloff2.Visible = False


                            lblatmf1.Visible = True
                            lblatm2.Visible = True

                        Else
                            'cmdsave.Visible = true
                            cmdsave.Visible = False
                            cmddel.Visible = Session("IsDeleteAllowed")
                            lblatmf1.Visible = False
                            lblatm2.Visible = False




                        End If
                    End If
                    cmdsave.Attributes.Add("onClick", "return CheckOff(" & ddloff1.ClientID & "," & ddloff2.ClientID & ");")
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "#?flg=2&id=" & dailyrunid
                    amt.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    hleplus.ToolTip = "Add More Atm to Daily Run"

                    'shakti 02.11.2016
                    If lblruntypeid.Text = 6 Then

                        hleplus.NavigateUrl = "../Merge_RouteCreation/AddATMINHR.aspx?flg=1&drid=" & dailyrunid & "&Branchid=" & lblbranchid & "&RunNo=" & linkrunno.Text & "&rundate=" & lbrundate.Text


                    Else

                        hleplus.NavigateUrl = "../tr/traddatm.aspx?flg=1&drid=" & dailyrunid

                    End If
                    'end

                    'hlplusstop.NavigateUrl = "../tr/traddstop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text
                    hlplusstop.NavigateUrl = "../tr/traddstop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text & "&dcv=" & lblisdcv.Text
                    hlplusadhocstop.NavigateUrl = "../tr/traddAdhocStop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text & "&dcv=" & lblisdcv.Text

                    ' shakti 06032017 1036
                    hlplusorder.NavigateUrl = "../tr/traddorder.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text
                    'For adding additional cases in BGVS
                    hlpluscase.NavigateUrl = "../tr/traddcase.aspx?flg=1&Headerflag=0&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text
                    'end
                    If (lblcomp And Session("IsCompleteAllowed")) = 1 Then
                        cmdcompleted.Visible = True
                    Else
                        cmdcompleted.Visible = False
                    End If

                Case (ListItemType.AlternatingItem)

                    lblbranchid = CType(e.Item.FindControl("lblbranchid"), Label).Text
                    lblshiftid = CType(e.Item.FindControl("lblshiftid"), Label).Text
                    lblrundate = CType(e.Item.FindControl("lblrundate"), Label).Text
                    lbliscomp = CType(e.Item.FindControl("lbliscomp"), Label)
                    ddloff1 = CType(e.Item.FindControl("ddloff1"), DropDownList)
                    ddloff2 = CType(e.Item.FindControl("ddloff2"), DropDownList)
                    lblatmf1 = CType(e.Item.FindControl("lblatmf1"), Label)
                    lblatm2 = CType(e.Item.FindControl("lblatm2"), Label)
                    lblatmoff1 = CType(e.Item.FindControl("lblatmoff1"), Label)
                    lblatmoff2 = CType(e.Item.FindControl("lblatmoff2"), Label)

                    dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    amt = CType(e.Item.FindControl("txtrouteamt"), TextBox)
                    hleplus = CType(e.Item.FindControl("hleplus"), HyperLink)
                    cmdcompleted = CType(e.Item.FindControl("cmdcompleted"), ImageButton)
                    hlplusstop = CType(e.Item.FindControl("hlplusstop"), HyperLink)
                    hlplusadhocstop = CType(e.Item.FindControl("hlplusadhocstop"), HyperLink)
                    ' shakti 06032017  1050
                    hlplusorder = CType(e.Item.FindControl("hlplusorder"), HyperLink)
                    'add for BGVS
                    hlpluscase = CType(e.Item.FindControl("hlpluscase"), HyperLink)
                    'end
                    lblcomp = CType(e.Item.FindControl("lblcomp"), Label).Text

                    lblatmo1 = CType(e.Item.FindControl("lblatmo1"), Label)
                    lblatmo2 = CType(e.Item.FindControl("lblatmo2"), Label)

                    hdnatmo1id = CType(e.Item.FindControl("hdnatmo1id"), HiddenField)
                    hdnatmo2id = CType(e.Item.FindControl("hdnatmo2id"), HiddenField)
                    lblrouteamt = CType(e.Item.FindControl("lblrouteamt"), Label)
                    lblbranch = CType(e.Item.FindControl("lblbranch"), Label)
                    lblruntypeid = CType(e.Item.FindControl("lblruntypeid"), Label)
                    linkrunno = CType(e.Item.FindControl("lbrun"), LinkButton)
                    Hdnishoilday = CType(e.Item.FindControl("Hdnishoilday"), HiddenField)
                    hdnisallowed = CType(e.Item.FindControl("hdnisallowed"), HiddenField)
                    lblisdcv = CType(e.Item.FindControl("lblisdcv"), Label)
                    imbassignAtmO = CType(e.Item.FindControl("imbassignAtmO"), ImageButton)
                    imbassignAtmO.Attributes.Add("OnClick", "return OpenAssignAtmO('assignAtmO.aspx','" & dailyrunid & "','" & e.Item.ItemIndex + 1 & "','" & lblatmo1.ClientID & "','" & lblatmo2.ClientID & "','" & lblbranchid & "','" & hdnatmo1id.ClientID & "','" & hdnatmo2id.ClientID & "','" & hdnatmo1id.Value & "','" & hdnatmo2id.Value & "','" & lblrouteamt.Text & "','" & lblbranch.Text & "');")
                    cmdsave = CType(e.Item.FindControl("cmdsave"), ImageButton)

                    If lblruntypeid.Text = "3" Then

                        If lblisdcv.Text = "1" Then
                            hleplus.Visible = False
                            hlplusorder.Visible = False
                            hlpluscase.Visible = False
                            hlplusstop.Visible = True
                            hlplusadhocstop.Visible = True
                        Else
                            hleplus.Visible = True
                            hlplusorder.Visible = True
                            hlpluscase.Visible = True
                            hlplusstop.Visible = True
                            hlplusadhocstop.Visible = True
                        End If





                    Else
                        If lblruntypeid.Text = "4" Then
                            hlplusstop.Visible = False
                            hlplusadhocstop.Visible = False
                            hleplus.Visible = False
                            hlplusorder.Visible = False
                            'add fot BGVS
                            hlpluscase.Visible = False
                        Else

                            hlplusstop.Visible = True
                            hlplusadhocstop.Visible = True
                            hleplus.Visible = True
                            hlplusorder.Visible = True
                            'add fot BGVS
                            hlpluscase.Visible = True
                        End If

                        'shakti 22032016
                        If Session("branchid") = "0" Then

                            hlplusorder.Visible = True
                            'add for BGVS
                            hlpluscase.Visible = True

                        ElseIf Session("branchid") <> "1" Then

                            hlplusorder.Visible = False
                            'add for BGVS
                            hlpluscase.Visible = False

                        End If
                        'end

                        '   If Isallowed = 1 Then
                        If hdnisallowed.Value = "1" Then

                            If Hdnishoilday.Value = "1" And lblruntypeid.Text <> "6" Then

                                hleplus.Visible = False

                            ElseIf Hdnishoilday.Value = "0" Then

                                hleplus.Visible = True

                            End If

                        End If

                        'START - Added by Wasim on 17/01/2017
                        If lblruntypeid.Text = "6" Then
                            imbassignAtmO.Visible = False
                        Else
                            imbassignAtmO.Visible = True
                        End If
                        'END - Added by Wasim on 17/01/2017

                        '/''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''' Changes Made by Santosh (Start)
                        lbrundate = CType(e.Item.FindControl("lbrundate"), Label)
                        lblst = CType(e.Item.FindControl("lblst"), Label)
                        lblend = CType(e.Item.FindControl("lblend"), Label)

                        '/''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''Changes Made by Santosh (End)

                        If lbliscomp.Text = "-1" Then
                            cmddel.Visible = False
                            cmdsave.Visible = False
                            ddloff1.Visible = False
                            ddloff2.Visible = False


                            lblatmf1.Visible = True
                            lblatm2.Visible = True

                        Else
                            'cmdsave.Visible = True
                            cmdsave.Visible = False
                            cmddel.Visible = Session("IsDeleteAllowed")
                            lblatmf1.Visible = False
                            lblatm2.Visible = False




                        End If
                    End If
                    cmdsave.Attributes.Add("onClick", "return CheckOff(" & ddloff1.ClientID & "," & ddloff2.ClientID & ");")
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "#?flg=2&id=" & dailyrunid
                    amt.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    hleplus.ToolTip = "Add More Atm to Daily Run"



                    'shakti 02.11.2016
                    If lblruntypeid.Text = 6 Then

                        hleplus.NavigateUrl = "../Merge_RouteCreation/AddATMINHR.aspx?flg=1&drid=" & dailyrunid & "&Branchid=" & lblbranchid & "&RunNo=" & linkrunno.Text & "&rundate=" & lbrundate.Text

                    Else

                        hleplus.NavigateUrl = "../tr/traddatm.aspx?flg=1&drid=" & dailyrunid

                    End If
                    'end

                    'hlplusstop.NavigateUrl = "../tr/traddstop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text
                    hlplusstop.NavigateUrl = "../tr/traddstop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text & "&dcv=" & lblisdcv.Text
                    hlplusadhocstop.NavigateUrl = "../tr/traddAdhocStop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text & "&dcv=" & lblisdcv.Text
                    ' shakti 06032017  1039
                    hlplusorder.NavigateUrl = "../tr/traddorder.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text
                    'add for BGVS
                    hlpluscase.NavigateUrl = "../tr/traddcase.aspx?flg=1&Headerflag=0&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text
                    ' end
                    If (lblcomp And Session("IsCompleteAllowed")) = 1 Then
                        cmdcompleted.Visible = True
                    Else
                        cmdcompleted.Visible = False
                    End If


                Case ListItemType.SelectedItem


                    lblbranchid = CType(e.Item.FindControl("slblbranchid"), Label).Text
                    lblshiftid = CType(e.Item.FindControl("slblshiftid"), Label).Text
                    lblrundate = CType(e.Item.FindControl("slblrundate"), Label).Text
                    ddloff1 = CType(e.Item.FindControl("sddlempid"), DropDownList)
                    lblatmoff1 = CType(e.Item.FindControl("slblatmoff1"), Label)
                    ddloff2 = CType(e.Item.FindControl("sddlempid2"), DropDownList)
                    lblatmoff2 = CType(e.Item.FindControl("slblatmoff2"), Label)

                    cmddel = CType(e.Item.FindControl("sibdelete"), ImageButton)
                    sibadd = CType(e.Item.FindControl("sibadd"), ImageButton)
                    dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)
                    amt = CType(e.Item.FindControl("stxtrunamt"), TextBox)
                    hleplus = CType(e.Item.FindControl("shlatm"), HyperLink)
                    cmdcompleted = CType(e.Item.FindControl("sibcompleted"), ImageButton)
                    hlplusstop = CType(e.Item.FindControl("shlstop"), HyperLink)
                    hlplusadhocstop = CType(e.Item.FindControl("shladhocstop"), HyperLink)
                    hlplusorder = CType(e.Item.FindControl("shlorder"), HyperLink)
                    'add for BGVS
                    hlpluscase = CType(e.Item.FindControl("shlorder"), HyperLink)

                    lbliscomp = CType(e.Item.FindControl("slbliscompleted"), Label)
                    lblcomp = CType(e.Item.FindControl("slblisfina"), Label).Text
                    slblatm1 = CType(e.Item.FindControl("slblatm1"), Label)
                    slblatm2 = CType(e.Item.FindControl("slblatm2"), Label)

                    hdnSatmo1id = CType(e.Item.FindControl("hdnSatmo1id"), HiddenField)
                    hdnSatmo2id = CType(e.Item.FindControl("hdnSatmo2id"), HiddenField)
                    slblrunamt = CType(e.Item.FindControl("slblrunamt"), Label)
                    slblbranchname = CType(e.Item.FindControl("slblbranchname"), Label)
                    slblruntypeid = CType(e.Item.FindControl("slblruntypeid"), Label)
                    linkrunno = CType(e.Item.FindControl("slbruno"), LinkButton)
                    Hdnishoilday = CType(e.Item.FindControl("Hdnishoilday"), HiddenField)
                    lblruntypeid = CType(e.Item.FindControl("lblruntypeid"), Label)
                    hdnisallowed = CType(e.Item.FindControl("hdnisallowed"), HiddenField)
                    slblisdcv = CType(e.Item.FindControl("slblisdcv"), Label)
                    imbassignAtmOS = CType(e.Item.FindControl("imbassignAtmOS"), ImageButton)
                    imbassignAtmOS.Attributes.Add("OnClick", "return OpenAssignAtmO('assignAtmO.aspx','" & dailyrunid & "','" & e.Item.ItemIndex + 1 & "','" & slblatm1.ClientID & "','" & slblatm2.ClientID & "','" & lblbranchid & "','" & hdnSatmo1id.ClientID & "','" & hdnSatmo2id.ClientID & "','" & hdnSatmo1id.Value & "','" & hdnSatmo2id.Value & "','" & slblrunamt.Text & "','" & slblbranchname.Text & "');")

                    If slblruntypeid.Text = "3" Then

                        If slblisdcv.Text = "1" Then
                            hleplus.Visible = False
                            hlplusorder.Visible = False
                            hlpluscase.Visible = False
                            hlplusstop.Visible = True
                            hlplusadhocstop.Visible = True
                        Else
                            hleplus.Visible = True
                            hlplusorder.Visible = True
                            hlpluscase.Visible = True
                            hlplusstop.Visible = True
                            hlplusadhocstop.Visible = True
                        End If

                    Else
                        If slblruntypeid.Text = "4" Then
                            hlplusstop.Visible = False
                            hlplusadhocstop.Visible = False
                            hleplus.Visible = False
                            hlplusorder.Visible = False
                            'add for BGVS
                            hlpluscase.Visible = False

                        Else

                            hlplusstop.Visible = True
                            hlplusadhocstop.Visible = True
                            hleplus.Visible = True
                            hlplusorder.Visible = True
                            'add for BGVS
                            hlpluscase.Visible = True

                        End If
                        '  If Isallowed = 1 Then
                        If hdnisallowed.Value = "1" Then

                            'If Hdnishoilday.Value = "1" And lblruntypeid.Text = "3" Then
                            If Hdnishoilday.Value = "1" And slblruntypeid.Text <> "6" Then

                                hleplus.Visible = False

                            ElseIf Hdnishoilday.Value = "0" Then

                                hleplus.Visible = True

                            End If

                        End If

                        '/''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''' Changes Made by Santosh (Start)
                        lbrundate = CType(e.Item.FindControl("slbrundate"), Label)  ''' Run Date
                        lblst = CType(e.Item.FindControl("slblst"), Label)                   ''' ET ''''lblend
                        lblend = CType(e.Item.FindControl("slblstoptime"), Label)             '''slblstoptime

                        '/''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''Changes Made by Santosh (End)

                        If lbliscomp.Text = "-1" Then
                            cmddel.Visible = False
                            sibadd.Visible = False
                            ddloff1.Visible = False
                            ddloff2.Visible = False

                            slblatm1.Visible = True
                            slblatm2.Visible = True

                        Else
                            'sibadd.Visible = True
                            sibadd.Visible = False
                            cmddel.Visible = True


                        End If

                    End If

                    dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)




                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    sibadd.Attributes.Add("onClick", "return CheckOff(" & ddloff1.ClientID & "," & ddloff2.ClientID & ");")
                    amt.Attributes.Add("OnKeyPress", ONLY_NUMBER)

                    hleplus.ToolTip = "Add More Atm to Daily Run"
                    'shakti 02.11.2016
                    If slblruntypeid.Text = 6 Then

                        'hleplus.NavigateUrl = "../Run/Merge_RouteCreation/AddATMINHR.aspx?flg=1&drid=" & dailyrunid & "&Branchid=" & lblbranchid & "&RunNo=" & linkrunno.Text 'linkrunno.Text
                        hleplus.NavigateUrl = "../Merge_RouteCreation/AddATMINHR.aspx?flg=1&drid=" & dailyrunid & "&Branchid=" & lblbranchid & "&RunNo=" & linkrunno.Text & "&rundate=" & lbrundate.Text 'linkrunno.Text

                    Else

                        hleplus.NavigateUrl = "../tr/traddatm.aspx?flg=1&drid=" & dailyrunid

                    End If
                    'end


                    'hlplusstop.NavigateUrl = "../tr/traddstop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & slblruntypeid.Text
                    hlplusstop.NavigateUrl = "../tr/traddstop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & slblruntypeid.Text & "&dcv=" & slblisdcv.Text
                    hlplusadhocstop.NavigateUrl = "../tr/traddAdhocStop.aspx?flg=1&drid=" & dailyrunid & "&rid=" & slblruntypeid.Text & "&dcv=" & slblisdcv.Text
                    ' shakti 06032017  1039
                    hlplusorder.NavigateUrl = "../tr/traddorder.aspx?flg=1&drid=" & dailyrunid & "&rid=" & slblruntypeid.Text
                    'add for BGVS
                    hlpluscase.NavigateUrl = "../tr/traddcase.aspx?flg=1&drid=" & dailyrunid & "&rid=" & slblruntypeid.Text
                    ' end


                    If (lblcomp And Session("IsCompleteAllowed")) = 1 Then
                        cmdcompleted.Visible = True
                    Else
                        cmdcompleted.Visible = False
                    End If
            End Select
            Objoff1.Dispose()
            Objvehicle.Dispose()
            ar = Nothing
        End Sub
        Private Sub dlbc_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc.ItemCommand
            Try

                If TypeOf e.CommandSource Is LinkButton Then
                    Dim cmd As String = CType(e.CommandSource, LinkButton).CommandName
                    If cmd = "select" Then
                        CType(source, DataList).SelectedIndex = e.Item.ItemIndex
                    Else
                        CType(source, DataList).SelectedIndex = -1
                    End If
                    Call Me.bindDrlist(Nothing)
                End If


                If TypeOf e.CommandSource Is ImageButton Then
                    Dim cmd As String = CType(e.CommandSource, ImageButton).AlternateText

                    If cmd = "Delete" Then
                        'Dim dd1 As String = CType(source, ImageButton).CommandArgument
                        Dim rundate As String
                        Dim branchid As Integer
                        Select Case e.Item.ItemType
                            Case ListItemType.Item
                                branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text
                                rundate = CType(e.Item.FindControl("lblrundate"), Label).Text
                            Case ListItemType.SelectedItem
                                branchid = CType(e.Item.FindControl("slblbranchid"), Label).Text
                                rundate = CType(e.Item.FindControl("slblrundate"), Label).Text
                            Case ListItemType.AlternatingItem
                                branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text
                                rundate = CType(e.Item.FindControl("lblrundate"), Label).Text
                        End Select

                        Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
                        Obj.dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)  '"69F18A63-6BA4-44CE-8AD3-791186A26D43" '
                        Obj.branchid = branchid
                        Obj.rundate = rundate

                        Dim indentid As Long = Obj.CheckDRunIDbeforeDelete()
                        If indentid > 0 Then
                            MaintainScrollPositionOnPostBack = False
                            'lblPopMessage.Text = " Selected ATM is scheduled for daily replenishmnet or EOD.</br> Do you still want to remove the selected atm from route?"
                            lblPopMessage.Text = " Selected Route is scheduled for daily replenishment or EOD.</br> you can not remove this route."
                            PopMessageControl1.ImageUrl = "~/Images/User_Male_Error.png"
                            PopMessageControl1.Title = "Error"
                            'PopMessageControl1.PopupButtonSet = PopupButtonSet.OkPostback Or PopupButtonSet.Close
                            PopMessageControl1.PopupButtonSet = PopupButtonSet.Close
                            PopMessageControl1.Show()
                        Else
                            Dim retVal As Int16 = Obj.CheckBeatStopInRouteBeforeDelete_Finalization()

                            If retVal = -1 Then
                                MaintainScrollPositionOnPostBack = False
                                'lblPopMessage.Text = " Selected ATM is scheduled for daily replenishmnet or EOD.</br> Do you still want to remove the selected atm from route?"
                                lblPopMessage.Text = " Selected Route have beat stops.</br> Hence system not allow you to delete route.."
                                PopMessageControl1.ImageUrl = "~/Images/User_Male_Error.png"
                                PopMessageControl1.Title = "Error"
                                'PopMessageControl1.PopupButtonSet = PopupButtonSet.OkPostback Or PopupButtonSet.Close
                                PopMessageControl1.PopupButtonSet = PopupButtonSet.Close
                                PopMessageControl1.Show()
                            Else
                                Call drDelete(e)

                                Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
                            End If




                        End If

                    End If

                    If cmd = "Save" Then
                        Call drSave(e, True)
                    End If

                    If cmd = "Save1" Then
                        Call drSave(e, False)
                    End If

                    If cmd = "completed" Then
                        Dim RunType As String
                        Select Case e.Item.ItemType
                            Case ListItemType.Item
                                RunType = CType(e.Item.FindControl("lblruntypeid"), Label).Text
                            Case ListItemType.SelectedItem
                                RunType = CType(e.Item.FindControl("slblruntypeid"), Label).Text
                            Case ListItemType.AlternatingItem
                                RunType = CType(e.Item.FindControl("lblruntypeid"), Label).Text
                        End Select

                        Dim DailyRunNo As String = dlbc.DataKeys(e.Item.ItemIndex)
                        If RunType = 6 Then
                            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
                            Obj.dailyrunid = DailyRunNo

                            Dim dtATMOfficerCount As DataTable
                            dtATMOfficerCount = Obj.GetCountATMOfficer()
                            If (dtATMOfficerCount.Rows.Count = 0) Then
                                Dim message As String = "alert('Please Select Assign atleast 1 ATM Officer')"
                                ScriptManager.RegisterClientScriptBlock(Me, Me.GetType(), "alert", message, True)
                                Return
                            End If


                            Dim dt As DataTable
                            dt = Obj.GetUnassignATMOfficer()
                            If (dt.Rows.Count > 0) Then
                                For i = 1 To dt.Rows.Count

                                    Obj.dailyrunatmid = Integer.Parse(dt.Rows(i - 1).Item(0))
                                    ' Obj.RemoveUnassignATMOfficer()
                                Next

                            End If


                        End If
                        Call drCompleted(e)
                    End If

                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Sub drCompleted(ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
            Dim ObjC As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            ' Dim SngExceptionId As Integer
            ' Dim CenconExceptionId As Integer

            Dim ErrMsg As String = ""
            'Dim dailyrunid As String


            Obj.dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)
            Obj.AddedBy = Session("userid")

            ExceptionId = 0
            Obj.DrComplete() '02122016 uncomment before deploy on live
            ObjC.UpdateLockOpenXml()
            ObjC.UpdateLockCloseXml()
            ObjC.UpdateLockReasignXml()
            ObjC.UpdateLockNotCloseXml()

            If ExceptionId = -2 Then
                Dim jscript As String
                jscript = "<script language=JavaScript>alert('Please add atleast one Atm to dailyrun')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            Else
                Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
            End If

            Obj.Dispose()
            If ExceptionId = -1 Then
                ErrMsg = "Please try again. Or contact admin"
                CustTrapError("1", ErrMsg, "1")
            End If

        End Sub
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                'If Not Me.txtrunno.Text.Trim.Equals("") Then
                'If strQuery.Length = 0 Then strQuery.Append(" WHERE runno like '%" & Objcommon.StringHandler(txtrunno.Text) & "%'") Else strQuery.Append(" and runno like '%" & Objcommon.StringHandler(txtrunno.Text) & "%'")
                'End If

                ViewState("currpage") = 0
                ViewState("pagecount") = 0
                ddlpages.Items.Clear()
                strQuery.Append(Session("BRANCH_IDS"))

                If Not Me.txtrundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE rundate= '" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'") Else strQuery.Append(" and rundate='" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'")
                End If
                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid = " & Objcommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & Objcommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If
                If Not txtrunno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE runno like '%" & Objcommon.StringHandler(txtrunno.Text.Trim) & "%'") Else strQuery.Append(" and runno like '%" & Objcommon.StringHandler(txtrunno.Text.Trim) & "%'")
                End If
                If Not ddlday.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE dayno = " & Objcommon.StringHandler(ddlday.SelectedItem.Value.Trim)) Else strQuery.Append(" and dayno = " & Objcommon.StringHandler(ddlday.SelectedItem.Value.Trim))
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno = " & Objcommon.StringHandler(txtroute.Text.Trim)) Else strQuery.Append(" and routeno =" & Objcommon.StringHandler(txtroute.Text.Trim))
                End If
                If Not ddlshift.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE shiftid = " & Objcommon.StringHandler(ddlshift.SelectedItem.Value.Trim)) Else strQuery.Append(" and shiftid =" & Objcommon.StringHandler(ddlshift.SelectedItem.Value.Trim))
                End If
                If Not ddlRunType.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE runtypeid = " & Objcommon.StringHandler(ddlRunType.SelectedItem.Value.Trim)) Else strQuery.Append(" and runtypeid = " & Objcommon.StringHandler(ddlRunType.SelectedItem.Value.Trim))
                End If

                lblsearch.Text = strQuery.ToString
                Call bindDrlist("dailyrunid")
                'bindrunno(ddlbranch.SelectedValue)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objcommon.Dispose()
            End Try
        End Sub

#Region "bindDrAtm()"
        '***Old Code Start 18-APR-2009****
        'Public Function bindDrAtm(ByVal drrunid As String) As SqlDataReader
        '    Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
        '    dailyrunid = drrunid
        '    objdr.WhereClause = " where  dailyrunid='" & drrunid & "'"
        '    objdr.OrderBy = " order by arrivaltime "
        '    Return objdr.GetDailyRunAtmNotFinalised
        'End Function
        '***END***

        '***New Code Start 18-APR-2009****
        Public Function bindDrAtm(ByVal drrunid As String) As SqlDataReader
            dailyrunid = drrunid
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetDailyrunAtmStop", sqlparams(0))
        End Function



#End Region
        Public Function CountLock(ByVal drrunid As String, ByVal Lock As String) As Integer
            Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
            objdr.WhereClause = " where  dailyrunid='" & drrunid & "' and upperlocktypecode='" & Lock & "'"
            Return objdr.GetCountLock
        End Function
        Public Function GetATMOfficer(ByVal drrunid As String, ByVal rundate As String, ByVal shiftid As Integer) As Integer
            Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
            objdr.WhereClause = " where  dailyrunid='" & drrunid & "' and rundate = '" & rundate & "' and shiftid = " & shiftid
            Return objdr.GetAtmoff
        End Function

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Public Sub dlbc1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemDataBound
            Dim cmddel2, cmdsave3, ibaddmultiple, imbtransfer, imtransfer As ImageButton
            Dim lbliscompleted, lbldailyrunatmid, lblbranchid As Label
            Dim amt As TextBox
            Select Case e.Item.ItemType

                Case ListItemType.Header
                    ibaddmultiple = CType(e.Item.FindControl("ibaddmultiple"), ImageButton)
                    ibaddmultiple.Attributes.Add("OnClick", "return OpenWindow(1,'" & dailyrunid & "','" & Me.lblmessage.ClientID & "');")
                    imbtransfer = CType(e.Item.FindControl("imbtransfer"), ImageButton)
                    imbtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & dailyrunid & "',0);")
                Case ListItemType.Item


                    cmddel2 = CType(e.Item.FindControl("cmddel2"), ImageButton)


                    lbldailyrunatmid = CType(e.Item.FindControl("lbldailyrunatmiddlbc1"), Label)
                    lblbranchid = CType(e.Item.FindControl("lblbranchidddlbc1"), Label)
                    Dim dr As SqlDataReader = GetIndentid(lbldailyrunatmid.Text)
                    Dim dt As DataTable = New DataTable()
                    dt.Load(dr)



                    Dim dtbranchstatus As DataTable = Getbranchstatus(lblbranchid.Text)

                    If dtbranchstatus.Rows.Count > 0 Then

                        Dim branchstatus As Integer = CType(dtbranchstatus.Rows(0)("icondisable"), Integer)

                        If branchstatus = 1 Then

                            If dt.Rows.Count > 0 Then
                                Dim indentid As Integer = CType(dt.Rows(0)(0), Integer)
                                If indentid <> 0 Then

                                    Dim dtintent As DataTable = GetIndentAmount(indentid)
                                    If dtintent.Rows.Count > 0 Then

                                        cmddel2.Visible = False

                                    Else
                                        cmddel2.Visible = False
                                    End If



                                Else
                                    cmddel2.Visible = True
                                End If
                            Else
                                cmddel2.Visible = True
                            End If

                        Else
                            cmddel2.Visible = True
                        End If
                    Else
                        cmddel2.Visible = True

                    End If


                    cmddel2.Attributes.Add("onclick", "return getconfirm();")
                    amt = CType(e.Item.FindControl("txtatmamt"), TextBox)
                    amt.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    lbliscompleted = CType(e.Item.FindControl("lbliscompleted"), Label)
                    If lbliscompleted.Text.Trim = "True" Then
                        cmddel2.Visible = False
                        amt.ReadOnly = True
                        cmdsave3 = CType(e.Item.FindControl("cmdsave3"), ImageButton)
                        cmdsave3.Visible = False
                    End If

                    Dim lblActivityid As Label = CType(e.Item.FindControl("lblActivityid"), Label)
                    If lblActivityid.Text <> Nothing Then
                        If lblActivityid.Text = 3 Or lblActivityid.Text = 4 Or lblActivityid.Text = 6 Then
                            Dim lblStopname As Label = CType(e.Item.FindControl("lblStopname"), Label)
                            Dim lblStoptype As Label = CType(e.Item.FindControl("lblStoptype"), Label)
                            If lblStopname.Text <> Nothing And lblStoptype.Text <> Nothing Then
                                If lblStopname.Text = "Beat" And lblStoptype.Text = "STOP" Then
                                    cmddel2.Visible = False
                                Else
                                    cmddel2.Visible = True
                                End If

                            End If
                        Else
                            cmddel2.Visible = True
                        End If
                    End If
                    imtransfer = CType(e.Item.FindControl("imtransfer"), ImageButton)
                    imtransfer.Attributes.Add("OnClick", "return OpenWindow1(2,'" & dailyrunid & "','" & cmddel2.CommandName & "');")
                Case ListItemType.AlternatingItem
                    cmddel2 = CType(e.Item.FindControl("cmddel2"), ImageButton)




                    cmddel2.Attributes.Add("onclick", "return getconfirm();")
                    amt = CType(e.Item.FindControl("txtatmamt"), TextBox)
                    amt.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    lbliscompleted = CType(e.Item.FindControl("lbliscompleted"), Label)
                    If lbliscompleted.Text.Trim = "True" Then
                        cmddel2.Visible = False
                        amt.ReadOnly = True
                        cmdsave3 = CType(e.Item.FindControl("cmdsave3"), ImageButton)
                        cmdsave3.Visible = False
                    End If

                    lbldailyrunatmid = CType(e.Item.FindControl("lbldailyrunatmiddlbc1"), Label)
                    lblbranchid = CType(e.Item.FindControl("lblbranchidddlbc1"), Label)
                    Dim dr As SqlDataReader = GetIndentid(lbldailyrunatmid.Text)
                    Dim dt As DataTable = New DataTable()
                    dt.Load(dr)

                    Dim dtbranchstatus As DataTable = Getbranchstatus(lblbranchid.Text)

                    If dtbranchstatus.Rows.Count > 0 Then

                        Dim branchstatus As Integer = CType(dtbranchstatus.Rows(0)("icondisable"), Integer)

                        If branchstatus = 1 Then
                            If dt.Rows.Count > 0 Then
                                Dim indentid As Integer = CType(dt.Rows(0)(0), Integer)
                                If indentid <> 0 Then

                                    Dim dtintent As DataTable = GetIndentAmount(indentid)
                                    If dtintent.Rows.Count > 0 Then

                                        cmddel2.Visible = False

                                    Else
                                        cmddel2.Visible = False
                                    End If

                                Else
                                    cmddel2.Visible = True
                                End If
                            Else
                                cmddel2.Visible = True
                            End If

                        Else
                            cmddel2.Visible = True
                        End If
                    Else
                        cmddel2.Visible = True

                    End If

                    Dim lblActivityid As Label = CType(e.Item.FindControl("lblActivityid"), Label)
                    If lblActivityid.Text <> Nothing Then
                        If lblActivityid.Text = 3 Or lblActivityid.Text = 4 Or lblActivityid.Text = 6 Then

                            Dim lblStopname As Label = CType(e.Item.FindControl("lblStopname"), Label)
                            Dim lblStoptype As Label = CType(e.Item.FindControl("lblStoptype"), Label)
                            If lblStopname.Text <> Nothing And lblStoptype.Text <> Nothing Then
                                If lblStopname.Text = "Beat" And lblStoptype.Text = "STOP" Then
                                    cmddel2.Visible = False
                                Else
                                    cmddel2.Visible = True
                                End If

                            End If
                        Else
                            cmddel2.Visible = True
                        End If
                    End If
                    imtransfer = CType(e.Item.FindControl("imtransfer"), ImageButton)
                    imtransfer.Attributes.Add("OnClick", "return OpenWindow1(2,'" & dailyrunid & "','" & cmddel2.CommandName & "');")
            End Select
        End Sub
        Private Sub drDelete(ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs)
            Dim dailyrunid As String
            dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            Obj.dailyrunid = dailyrunid
            ExceptionId = Obj.DrDelete
            If ExceptionId < 0 Then
                ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
            Else
                Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
            End If


            Obj.Dispose()
            ObjCommon.Dispose()

        End Sub
        '*********************************
        Protected Sub dratmDelete(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)

            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            dailyrunatmids = CType(sender, ImageButton).CommandName
            Dim lowerlocktypeid As Integer = CType(sender, ImageButton).CommandArgument
            Obj.dailyrunatmid = dailyrunatmids
            If lowerlocktypeid = 101 Then
                ExceptionId = Obj.DrStopDelete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
                End If
            Else
                Dim indentid As Long = Obj.CheckDRAtmbeforeDelete()
                If indentid > 0 Then
                    MaintainScrollPositionOnPostBack = False
                    'lblPopMessage.Text = " Selected ATM is scheduled for daily replenishmnet or EOD.</br> Do you still want to remove the selected atm from route?"
                    lblPopMessage.Text = " Selected ATM is scheduled for daily replenishmnet or EOD.</br> you can not remove it from the route."
                    PopMessageControl1.ImageUrl = "~/Images/User_Male_Error.png"
                    PopMessageControl1.Title = "Error"
                    'PopMessageControl1.PopupButtonSet = PopupButtonSet.OkPostback Or PopupButtonSet.Close
                    PopMessageControl1.PopupButtonSet = PopupButtonSet.Close
                    PopMessageControl1.Show()
                Else
                    ExceptionId = Obj.DrAtmDelete
                    dailyrunatmids = 0
                    If ExceptionId < 0 Then
                        ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                    Else
                        Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
                    End If
                End If
            End If

            'If ExceptionId < 0 Then
            '    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
            'Else
            '    Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
            'End If

            Obj.Dispose()
            ObjCommon.Dispose()

        End Sub

        Protected Sub DrAtmTransfer(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim dailyrunatmid As String = CType(sender, ImageButton).CommandName
        End Sub

        Sub drSave(ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs, ByVal isSelect As Boolean)
            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Obj.dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)
            If isSelect = True Then
                Dim str As String = ""
                str = CType(e.Item.FindControl("slblrunamt"), Label).Text
                Obj.runamt = IIf(str = "", 0, str)

                'Obj.atmofficer1empid = CType(e.Item.FindControl("sddlempid"), DropDownList).SelectedItem.Value
                'Obj.atmofficer2empid = CType(e.Item.FindControl("sddlempid2"), DropDownList).SelectedItem.Value
                Obj.atmofficer1empid = CType(e.Item.FindControl("hdnSatmo1id"), HiddenField).Value
                Obj.atmofficer2empid = CType(e.Item.FindControl("hdnSatmo2id"), HiddenField).Value


            End If

            If isSelect = False Then
                Dim str1 As String
                str1 = CType(e.Item.FindControl("lblrouteamt"), Label).Text
                Obj.runamt = IIf(str1 = "", 0, str1)

                'Obj.atmofficer1empid = CType(e.Item.FindControl("ddloff1"), DropDownList).SelectedItem.Value
                'Obj.atmofficer2empid = CType(e.Item.FindControl("ddloff2"), DropDownList).SelectedItem.Value

                Obj.atmofficer1empid = CType(e.Item.FindControl("hdnatmo1id"), HiddenField).Value
                Obj.atmofficer2empid = CType(e.Item.FindControl("hdnatmo2id"), HiddenField).Value


            End If

            ExceptionId = Obj.DrAtmUpdateAll

            Call bindDrlist(Nothing)

            Obj.Dispose()
            ObjCommon.Dispose()

        End Sub
        Public Sub dratmSave(ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs)
            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""


            Dim lowerlocktypeid As Integer = CType(e.Item.FindControl("cmdsave3"), ImageButton).CommandArgument
            Obj.dailyrunatmid = CType(e.Item.FindControl("cmdsave3"), ImageButton).CommandName
            Dim str As String = ""
            str = CType(e.Item.FindControl("txtatmamt"), TextBox).Text
            Obj.atmamount = IIf(str = "", 0, str)
            Obj.AddedBy = Session("UserId")
            If lowerlocktypeid = 101 Then
                ExceptionId = Obj.DrStopUpdate
            Else
                ExceptionId = Obj.DrAtmUpdate
            End If


            Obj.Dispose()
            ObjCommon.Dispose()
            If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)

        End Sub
        Private Sub CustTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError

        Public Sub dlbc1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc1.ItemCommand
            Try
                If TypeOf e.CommandSource Is ImageButton Then
                    Dim cmd As String = CType(e.CommandSource, ImageButton).AlternateText
                    If cmd = "Save" Then
                        Call dratmSave(e)
                        bindDrlist(Nothing)
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            bindDrlist(Nothing)
        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            'bindrunno(ddlbranch.SelectedValue)
        End Sub

        Public Function ConvertFormatTime(ByVal Dte As DateTime) As String
            Return Format(Dte, "HH:mm")
        End Function

        Public Function ConvertFormatDate(ByVal Dte As DateTime) As String
            Return Format(Dte, "dd/MM/yyyy")
        End Function


        Protected Sub PopMessageControl1_OkClicked(ByVal sender As Object, ByVal e As System.EventArgs)

            EnableSearch()
            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Obj.dailyrunatmid = dailyrunatmids

                ExceptionId = Obj.DrAtmDelete
                dailyrunatmids = 0
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    ScriptManager.RegisterStartupScript(Me, Me.GetType, UniqueID, " alert('ATM deleted successfully.');", True)
                    Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
            End Try
            PopMessageControl1.Hide()
        End Sub

        'Protected Sub btnrplyes_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnrplyes.Click
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRunList
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Dim ExceptionId As Integer
        '    Dim ErrMsg As String = ""


        '    Obj.dailyrunatmid = dailyrunatmids

        '    ExceptionId = Obj.DrAtmDelete
        '    dailyrunatmids = 0


        '    If ExceptionId < 0 Then
        '        ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
        '    Else
        '        ConfrplMsgbox.Hide()
        '        Call bindDrlist(Nothing) ' Binds the datagrid with remainig record
        '    End If

        '    Obj.Dispose()
        '    ObjCommon.Dispose()
        'End Sub


        'Protected Sub btnrplclose_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnrplclose.Click
        '    EnableSearch()
        'End Sub

        'Protected Sub btnrplno_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnrplno.Click
        '    EnableSearch()
        '    ConfrplMsgbox.Hide()
        '    Return
        '    'Searchcriteria()
        '    'GetRouteInfoForCBR(ddlatm.SelectedValue, parseDateTime)
        'End Sub

        Public Sub DisableSearch()
            ibsearch.Visible = False
            txtrundate.Enabled = False
            ddlday.Enabled = False
            txtroute.Enabled = False
            ddlbranch.Enabled = False
            txtrunno.Enabled = False
            ddlshift.Enabled = False
            ddltype.Enabled = False

        End Sub
        Public Sub EnableSearch()
            ibsearch.Visible = True
            txtrundate.Enabled = True
            ddlday.Enabled = True
            txtroute.Enabled = True
            ddlbranch.Enabled = True
            txtrunno.Enabled = True
            ddlshift.Enabled = True
            ddltype.Enabled = True
        End Sub


        Public Function GetIndentid(ByVal dailyrunatmid As Integer) As SqlDataReader
            Dim strquery As String = "select isnull(indentid,0) indentid,indentamount from t_dailyrunatm where dailyrunatmid=" & dailyrunatmid
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, strquery)
        End Function

        Public Function Getbranchstatus(ByVal branchid As Integer) As DataTable
            Dim strquery As String = "select * from  t_atmdeletediconvisible where branchid=" & branchid
            Dim dr As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, strquery)
            Dim dt As DataTable = New DataTable()
            dt.Load(dr)
            Return dt
        End Function

        Public Function GetIndentAmount(ByVal indent As Integer) As DataTable
            Dim sqlParams(0) As SqlParameter
            Dim dtindent As DataTable = New DataTable()

            sqlParams(0) = New SqlParameter("@indentid", indent)
            ' ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_indentamountget", sqlParams)
            Dim dr As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_indentdetailsRotesheet", sqlParams)
            dtindent.Load(dr)

            Return dtindent
        End Function
    End Class

End Namespace
