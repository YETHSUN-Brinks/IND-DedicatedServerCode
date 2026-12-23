Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS
    Public Class CompleteRS
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private bSearch As Boolean
        Private Image As String
        Private Image_Name As String = Nothing
        Private drid As String
        Private currpage As Integer
        Dim isupdate As Boolean = True

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents lbprev As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbnext As System.Web.UI.WebControls.HyperLink
        Protected WithEvents dlbc1 As System.Web.UI.WebControls.DataList
        'Protected WithEvents frmroute As System.Web.UI.WebControls.FormView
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
            'Master.Page.Title = "Daily Run Finalization"

            Try
                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then

                    ObjAuthorize.PageName = "CompleteRS.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission()
                    If RetValue <= 0 Then
                        ViewFlag = True

                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            Me.txtrundate.Text = objcommon.getBritishFormatDate(Now())
                            Me.txtrundate.Attributes.Add("onchange", "return isValidDate();")

                            'Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Call bindbranch()
                            Me.ddlbranch.ClearSelection()
                            Me.ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            Call bindrunno(Session("branchid"))
                            lblsearch.Text = "where branchid = -1 "
                            Call bindDrlist("dailyrunid")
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

        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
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
            objrunno.OrderBy = " order by runno"
            Me.ddlrouteno.DataSource = objrunno.GetDailyRun(True)
            Me.ddlrouteno.DataBind()
            objrunno.Dispose()
            objcommon.Dispose()

        End Sub
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function

        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function

        Sub bindDrlist(ByVal ComandName As String)
            Dim objmr As New BrinksArya.BusinessLogicLayer.DailyRun



            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objmr.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                objmr.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            'If ComandName = "dailyrunid" Then
            '    objmr.OrderBy = " order by branchname,runno"
            'End If

            If SortOrder = "dailyrunid" Or SortOrder Is Nothing Then
                objmr.OrderBy = " order by branchname,runno"
            End If


            Dim objpds As New PagedDataSource


            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If

            objmr.WhereClause = lblsearch.Text '& " and iscompleted =1 and isclose in (0,2) "

            objpds.DataSource = objmr.GetDailyRun()

            objpds.AllowPaging = True

            objpds.PageSize = PAGE_SIZE

            objpds.CurrentPageIndex = currpage - 1

            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1

            End If

            'lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount

            dlbc.DataSource = objpds
            dlbc.DataBind()

            ViewState("pagecount") = objpds.PageCount

            If (ViewState("currpage") = 1) Then
                ' ddlpages.Items.Clear()
                fillpages()
            End If
            objmr.Dispose()
            objpds = Nothing
            'Call bindrunno(Me.ddlbranch.SelectedValue)
        End Sub
        Private Sub fillpages()
            Dim i As Integer
            For i = 1 To ViewState("pagecount")
                ' ddlpages.Items.Add(i)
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
        Private Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound

            Dim Objoff1 As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
            Dim Objoff2 As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim Objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim hledit, hlreasign As HyperLink
            Dim hlplus As HyperLink
            Dim ibsort As ImageButton
            Dim ibedit As ImageButton
            Dim dailyrunid, atmoff1 As String
            Dim lblisclose As Label

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    ibedit = CType(e.Item.FindControl("hledit"), ImageButton)
                    ibedit.Visible = Session("IsEditAllowed")

                Case ListItemType.SelectedItem
                    ibedit = CType(e.Item.FindControl("hledit1"), ImageButton)
                    ibedit.Visible = Session("IsEditAllowed")
                    dailyrunid = dlbc.DataKeys(e.Item.ItemIndex)
                    Dim dg As New DataList
                    dg = CType(e.Item.FindControl("dlbc1"), DataList)
                    dg.DataSource = bindDrAtm(dailyrunid)
                    dg.DataBind()

            End Select


        End Sub
        Private Sub dlbc_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc.ItemCommand
            Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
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
                    Dim cmd As String = CType(e.CommandSource, ImageButton).CommandName
                    If cmd = "ShowForm" Then
                        Dim dailyrunid As String = dlbc.DataKeys(e.Item.ItemIndex) 'CType(source, DataList).DataKeys(CType(source, DataList).SelectedIndex)
                        objrsdailyrun.WhereClause = " where dailyrunid='" & dailyrunid & "'"
                        Me.frmroute.Visible = False
                        Me.frmheader.DataSource = objrsdailyrun.GetDailyRun
                        'hdnAtmoff2branch.Value = DirectCast(objrsdailyrun.GetDailyRun ).DailyRun.atmofficer2_branch
                        Me.frmheader.DataBind()
                        Me.frmheader.Visible = True
                        '''' Changes Made By Santosh For Adding ATm Officer 2 in Drop Down (Start)
                        ' Call bindAtmofficer(objreder(0).atmofficer2empid)
                        '''' Changes Made By Santosh For Adding ATm Officer 2 in Drop Down (End)
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try

                ViewState("currpage") = 0
                ViewState("pagecount") = 0
                strQuery.Append(Session("BRANCH_IDS"))

                If Not Me.txtrundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE rundate= '" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'") Else strQuery.Append(" and rundate='" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'")
                End If
                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid = " & Objcommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & Objcommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If
                If Not ddlrouteno.SelectedItem.Value.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE runno='" & Objcommon.StringHandler(ddlrouteno.SelectedItem.Value) & "'") Else strQuery.Append(" and runno='" & Objcommon.StringHandler(ddlrouteno.SelectedItem.Value) & "'")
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
        Public Function bindDrAtm(ByVal drrunid As String) As SqlDataReader
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.dailyrunid = drrunid
            Return obj.GetDataReaderAtmsNew
        End Function
        Public Function bindDrAtm1(ByVal drrunatmid As Integer, ByVal lbldid As String) As SqlDataReader
            Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm
            objdr.dailyrunatmid = drrunatmid
            objdr.dailyrunid = lbldid
            'objdr.WhereClause = " where  dailyrunid= '" & drrunid & "'"
            'objdr.OrderBy = " order by arrivaltime "
            Return objdr.GetDataReaderAtmsform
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
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Public Sub dlbc1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemDataBound

            'Dim dailyrunid As String
            'Select Case e.Item.ItemType

            '    Case ListItemType.SelectedItem

            '        dailyrunid = CType(e.Item.FindControl("lbldaily"), Label).Text
            '        Dim dg As New FormView
            '        dg = CType(e.Item.FindControl("frmroute"), FormView)
            '        dg.DataSource = bindDrAtm1(dailyrunid)
            '        dg.DataBind()
            '        Dim UpperLock, StopType As Integer
            '        UpperLock = CType(e.Item.FindControl("lblupperlockid"), Label).Text.Trim
            '        StopType = CType(e.Item.FindControl("lblstid"), Label).Text.Trim

            '        Dim lblservice As String = CType(dg.FindControl("lblservice"), Label).Text
            '        Dim lblbranch As Label = CType(dg.FindControl("lblbranch"), Label)
            '        Dim lbltitle As Label = CType(dg.FindControl("lbltitle"), Label)
            '        Dim lblac As Label = CType(dg.FindControl("lblac"), Label)
            '        Dim txtac As TextBox = CType(dg.FindControl("txtac"), TextBox)
            '        Dim txtcloseseal As TextBox = CType(dg.FindControl("txtcloseseal"), TextBox)
            '        Dim lblcloseseal As Label = CType(dg.FindControl("lblcloseseal"), Label)
            '        Dim spncl As Label = CType(dg.FindControl("spncl"), Label)
            '        Dim lbcom As Label = CType(dg.FindControl("lbcom"), Label)
            '        Dim spnau As Label = CType(dg.FindControl("spnau"), Label)
            '        Dim spnqty As Label = CType(dg.FindControl("spnqty"), Label)
            '        Dim spnparcel As Label = CType(dg.FindControl("spnparcel"), Label)
            '        Dim txtvalue As TextBox = CType(dg.FindControl("txtvalue"), TextBox)
            '        Dim txtqty As TextBox = CType(dg.FindControl("txtqty"), TextBox)

            '        ''' New Changes Made By Santosh (Start)

            '        ''''' For AtmS
            '        'lbllbldramt
            '        Dim lbllbldramt As Label = CType(dg.FindControl("lbllbldramt"), Label)
            '        'lbldramt
            '        Dim lbldramt As Label = CType(dg.FindControl("lbldramt"), Label)
            '        'LblSwapAmt
            '        Dim LblSwapAmt As Label = CType(dg.FindControl("LblSwapAmt"), Label)
            '        'TxtSwapAmt
            '        Dim TxtSwapAmt As TextBox = CType(dg.FindControl("TxtSwapAmt"), TextBox)
            '        'LblReplAmt
            '        Dim LblReplAmt As Label = CType(dg.FindControl("LblReplAmt"), Label)
            '        'TxtReplAmt
            '        Dim TxtReplAmt As TextBox = CType(dg.FindControl("TxtReplAmt"), TextBox)

            '        '' For Sng
            '        Dim ddloprresult As DropDownList = CType(dg.FindControl("ddloprresult"), DropDownList)
            '        Dim lbloprresult As Label = CType(dg.FindControl("lbloprresult"), Label)


            '        lbllbldramt.Visible = False
            '        lbldramt.Visible = False
            '        LblSwapAmt.Visible = False
            '        TxtSwapAmt.Visible = False
            '        LblReplAmt.Visible = False
            '        TxtReplAmt.Visible = False

            '        lbloprresult.Visible = False
            '        ddloprresult.Visible = False


            '        ''' New Changes Made By Santosh (End)

            '        txtqty.Visible = False
            '        txtqty.Text = "1"
            '        txtvalue.Text = "0"
            '        txtvalue.Visible = False
            '        spnqty.Visible = False
            '        spnparcel.Visible = False
            '        Dim ddl As DropDownList = CType(dg.FindControl("ddlservice"), DropDownList)
            '        Dim ddlcomodity As DropDownList = CType(dg.FindControl("ddlcomodity"), DropDownList)
            '        BindComodity(ddlcomodity)
            '        BindService(ddl)
            '        If Not ddl.Items.FindByValue(lblservice) Is Nothing Then
            '            ddl.Items.FindByValue(lblservice).Selected = True
            '        End If
            '        spnau.Visible = False
            '        spncl.Visible = False
            '        txtcloseseal.Visible = False
            '        txtac.Visible = False
            '        lblac.Visible = False
            '        lblcloseseal.Visible = False

            '        '' Checking Lock is open or close (Start)
            '        Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            '        Dim oi As Integer
            '        spncl.Visible = True
            '        spnau.Visible = True

            '        o.dailyrunatmid = dailyrunid
            '        oi = o.IslockOpen
            '        '' Checking Lock is open or close (End)

            '        If UpperLock = 2 And StopType = 1 Then

            '            '''' Make Cooments 
            '            'Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            '            'Dim oi As Integer
            '            'spncl.Visible = True
            '            'spnau.Visible = True

            '            'o.dailyrunatmid = dailyrunid
            '            'oi = o.IslockOpen
            '            '''' Make Cooments 


            '            ''' Makeing Visible All Cencon ATM Data (Start)
            '            lbllbldramt.Visible = True
            '            lbldramt.Visible = True
            '            LblSwapAmt.Visible = True
            '            TxtSwapAmt.Visible = True
            '            LblReplAmt.Visible = True
            '            TxtReplAmt.Visible = True
            '            ''' Makeing Visible All Cencon ATM Data (End)

            '            If oi = 1 Then  ''' LOCK IS NOT OPEN 
            '                txtac.Visible = True
            '                lblac.Visible = True
            '                txtcloseseal.Visible = True
            '                lblcloseseal.Visible = True
            '                '' All Cooments Made (Start)
            '                'txtcloseseal.Visible = False
            '                'txtac.Visible = False
            '                'lblcloseseal.Visible = True
            '                'lblac.Visible = True
            '                '''' New Changes Made By Santosh (Start)
            '                'lbloprresult.Visible = True
            '                'ddloprresult.Visible = True
            '                '''' New Changes Made By Santosh (End)
            '                'lblcloseseal.Text = "N/A Lock Not Open"
            '                'lblac.Text = "N/A Lock Not Open"
            '                '' All Cooments Made (eND)

            '            Else
            '                txtac.Visible = False
            '                lblac.Visible = False
            '                txtcloseseal.Visible = False
            '                lblcloseseal.Visible = False

            '                '' All Cooments Made (Start)
            '                'txtcloseseal.Visible = True
            '                'txtac.Visible = True
            '                'txtcloseseal.Enabled = True
            '                'txtac.Enabled = True
            '                'lblcloseseal.Visible = False
            '                'lblac.Visible = False
            '                '''' New Changes Made By Santosh (Start)
            '                'lbloprresult.Visible = False
            '                'ddloprresult.Visible = False
            '                '''' New Changes Made By Santosh (End)
            '                '' All Cooments Made (eND)
            '            End If

            '            lbltitle.Text = "You are Adding Cencon Information"
            '            ddlcomodity.Visible = False
            '            lbcom.Visible = False

            '        ElseIf StopType = 2 Then
            '            isupdate = False
            '            lbltitle.Text = "You are Adding CIT Stop Information"
            '            txtqty.Visible = True
            '            txtvalue.Visible = True
            '            spnqty.Visible = True
            '            spnparcel.Visible = True

            '        ElseIf (UpperLock = 1 Or UpperLock = 3) And StopType = 1 Then
            '            If UpperLock = 3 Then
            '                lbltitle.Text = "You are Adding SNG ATM Information"

            '                ''' Visible SNG Data (Start)
            '                lbllbldramt.Visible = True
            '                lbldramt.Visible = True
            '                LblSwapAmt.Visible = True
            '                TxtSwapAmt.Visible = True
            '                LblReplAmt.Visible = True
            '                TxtReplAmt.Visible = True
            '                ''' Visible SNG Data (End)

            '                If oi = 1 Then  ''' LOCK IS NOT OPEN 
            '                    lbloprresult.Visible = True
            '                    ddloprresult.Visible = True
            '                Else
            '                    lbloprresult.Visible = False
            '                    ddloprresult.Visible = False
            '                End If


            '            Else
            '                lbltitle.Text = "You are Adding Fixed ATM Information"
            '                ''' Visible SNG Data (Start)
            '                lbllbldramt.Visible = True
            '                lbldramt.Visible = True
            '                LblSwapAmt.Visible = True
            '                TxtSwapAmt.Visible = True
            '                LblReplAmt.Visible = True
            '                TxtReplAmt.Visible = True
            '                ''' Visible SNG Data (End)
            '            End If
            '            ddlcomodity.Visible = False
            '            lbcom.Visible = False

            '        ElseIf StopType = 3 Then
            '            lbltitle.Text = "You are Adding  Kiosk Information"
            '            txtqty.Visible = True
            '            txtvalue.Visible = True
            '            spnqty.Visible = True
            '            spnparcel.Visible = True
            '        End If
            'End Select

        End Sub
        Sub BindComodity(ByVal ddl As DropDownList)
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            ddl.DataSource = obj.GetComodity
            ddl.DataBind()
            obj.Dispose()
        End Sub
        Sub BindService(ByVal ddl As DropDownList, ByVal grid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            obj.WhereClause = " where servicegroupid = " & grid
            obj.OrderBy = " order by servicetype"
            ddl.DataSource = obj.Getservicetype(True)
            ddl.DataBind()
            obj.Dispose()
        End Sub
        Public Sub dlbc1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc1.ItemCommand
            Dim lbldid As String
            Try
                If TypeOf e.CommandSource Is ImageButton Then
                    Dim cmd As String = CType(e.CommandSource, ImageButton).CommandName



                    If cmd = "Select" Then
                        CType(source, DataList).SelectedIndex = e.Item.ItemIndex
                    Else
                        CType(source, DataList).SelectedIndex = -1
                    End If
                    Dim str As String = CType(source, DataList).DataKeys(CType(source, DataList).SelectedIndex)


                    lbldid = CType(e.Item.FindControl("lbldid"), Label).Text

                    frmheader.Visible = False
                    Me.frmroute.Visible = True
                    frmroute.DataSource = bindDrAtm1(str, lbldid)
                    frmroute.DataBind()

                End If

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        'Public Function GetTime(ByVal Date1 As DateTime) As String
        '    Return Format(Date1, "HH:mm")
        'End Function
        'Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
        '    ViewState("currpage") = 'ddlpages.SelectedItem.Text
        '    bindDrlist(Nothing)
        'End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindrunno(ddlbranch.SelectedValue)
        End Sub

        Public Sub frmroute_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles frmroute.DataBound
            Dim UpperLock, StopType As Integer
            UpperLock = CType(frmroute.FindControl("lblupperlockid"), Label).Text.Trim
            StopType = CType(frmroute.FindControl("lblstid"), Label).Text.Trim
            Dim dailyrunid As String = CType(frmroute.FindControl("lbldratmid"), Label).Text
            Dim lblservice As String = CType(frmroute.FindControl("lblservice"), Label).Text
            Dim lblbranch As Label = CType(frmroute.FindControl("lblbranch"), Label)
            Dim lbltitle As Label = CType(frmroute.FindControl("lbltitle"), Label)
            Dim lblac As Label = CType(frmroute.FindControl("lblac"), Label)
            Dim txtac As TextBox = CType(frmroute.FindControl("txtac"), TextBox)
            Dim txtcloseseal As TextBox = CType(frmroute.FindControl("txtcloseseal"), TextBox)
            Dim lblcloseseal As Label = CType(frmroute.FindControl("lblcloseseal"), Label)
            Dim spncl As Label = CType(frmroute.FindControl("spncl"), Label)
            Dim lbcom As Label = CType(frmroute.FindControl("lbcom"), Label)
            Dim spnau As Label = CType(frmroute.FindControl("spnau"), Label)
            Dim spnqty As Label = CType(frmroute.FindControl("spnqty"), Label)
            Dim spnparcel As Label = CType(frmroute.FindControl("spnparcel"), Label)
            Dim txtvalue As TextBox = CType(frmroute.FindControl("txtvalue"), TextBox)
            Dim txtqty As TextBox = CType(frmroute.FindControl("txtqty"), TextBox)

            Dim lblstname As Label = CType(frmroute.FindControl("lblstname"), Label)
            Dim statusid As Label = CType(frmroute.FindControl("statusid"), Label)
            lblstname.Text = Getstatusname(statusid.Text)

            '''
            ''' New Changes Made By Santosh (Start)

            ''''' For AtmS
            'lbllbldramt
            Dim lbllbldramt As Label = CType(frmroute.FindControl("lbllbldramt"), Label)
            'lbldramt
            Dim lbldramt As TextBox = CType(frmroute.FindControl("lbldramt"), TextBox)
            'LblSwapAmt
            Dim LblSwapAmt As Label = CType(frmroute.FindControl("LblSwapAmt"), Label)
            'TxtSwapAmt
            Dim TxtSwapAmt As TextBox = CType(frmroute.FindControl("TxtSwapAmt"), TextBox)
            'LblReplAmt
            Dim LblReplAmt As Label = CType(frmroute.FindControl("LblReplAmt"), Label)
            'TxtReplAmt
            Dim TxtReplAmt As TextBox = CType(frmroute.FindControl("TxtReplAmt"), TextBox)
            '' For Sng
            Dim ddloprresult As DropDownList = CType(frmroute.FindControl("ddloprresult"), DropDownList)
            Dim LblOperation As Label = CType(frmroute.FindControl("LblOperation"), Label)
            Dim lbloprresult As Label = CType(frmroute.FindControl("lbloprresult"), Label)
            Dim LblStatus As Label = CType(frmroute.FindControl("LblStatus"), Label)

            ddloprresult.SelectedValue = LblOperation.Text





            'lbllbldramt.Visible = False
            'lbldramt.Visible = False
            LblSwapAmt.Visible = False
            TxtSwapAmt.Visible = False
            LblReplAmt.Visible = False
            TxtReplAmt.Visible = False

            lbloprresult.Visible = False
            ddloprresult.Visible = False


            ''' New Changes Made By Santosh (End)

            '''
            txtqty.Visible = False
            'txtqty.Text = "1"
            'txtvalue.Text = "0"
            txtvalue.Visible = False
            spnqty.Visible = False
            spnparcel.Visible = False
            Dim ddl As DropDownList = CType(frmroute.FindControl("ddlservice"), DropDownList)
            Dim ddlcomodity As DropDownList = CType(frmroute.FindControl("ddlcomodity"), DropDownList)
            Dim servicegroupid As Label = CType(frmroute.FindControl("servicegroupid"), Label)
            BindComodity(ddlcomodity)
            BindService(ddl, servicegroupid.Text)
            If Not ddl.Items.FindByValue(lblservice) Is Nothing Then
                ddl.Items.FindByValue(lblservice).Selected = True
            End If
            spnau.Visible = False
            spncl.Visible = False
            txtcloseseal.Visible = False
            txtac.Visible = False
            lblac.Visible = False
            lblcloseseal.Visible = False


            '' Checking Lock is open or close (Start)
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oi As Integer
            'spncl.Visible = True
            'spnau.Visible = True

            o.dailyrunatmid = dailyrunid
            oi = o.SP_IsLockOpen_History
            '' Checking Lock is open or close (End)
            If oi = 1 Then
                LblStatus.Text = "Lock is not open or Lock is close"
            Else
                LblStatus.Text = "Lock is open"
            End If

            If UpperLock = 2 And StopType = 1 Then
                ''' Makeing Visible All Cencon ATM Data (Start)
                lbllbldramt.Visible = True
                lbldramt.Visible = True
                LblSwapAmt.Visible = True
                TxtSwapAmt.Visible = True
                LblReplAmt.Visible = True
                TxtReplAmt.Visible = True
                ''' Makeing Visible All Cencon ATM Data (End)

                If oi = 1 Then  ''' LOCK IS NOT OPEN or close
                    spnau.Visible = False
                    txtac.Visible = False
                    spncl.Visible = False
                    txtcloseseal.Visible = False
                Else
                    spnau.Visible = True
                    txtac.Visible = True
                    spncl.Visible = True
                    txtcloseseal.Visible = True
                End If
                lbltitle.Text = "You are Adding Cencon Information"
                ddlcomodity.Visible = False
                lbcom.Visible = False

            ElseIf StopType = 2 Then
                isupdate = False
                lbltitle.Text = "You are Adding CIT Stop Information"
                txtqty.Visible = True
                txtvalue.Visible = True
                spnqty.Visible = True
                spnparcel.Visible = True
            ElseIf (UpperLock = 1 Or UpperLock = 3) And StopType = 1 Then
                If UpperLock = 3 Then
                    lbltitle.Text = "You are Adding SNG ATM Information"
                    ''' Visible SNG Data (Start)
                    lbllbldramt.Visible = True
                    lbldramt.Visible = True
                    LblSwapAmt.Visible = True
                    TxtSwapAmt.Visible = True
                    LblReplAmt.Visible = True
                    TxtReplAmt.Visible = True
                    ''' Visible SNG Data (End)

                    If oi = 1 Then  ''' LOCK IS NOT OPEN or close 
                        lbloprresult.Visible = False
                        ddloprresult.Visible = False
                    Else
                        lbloprresult.Visible = True
                        ddloprresult.Visible = True
                    End If

                Else
                    lbltitle.Text = "You are Adding Fixed ATM Information"
                    ''' Visible SNG Data (Start)
                    lbllbldramt.Visible = True
                    lbldramt.Visible = True
                    LblSwapAmt.Visible = True
                    TxtSwapAmt.Visible = True
                    LblReplAmt.Visible = True
                    TxtReplAmt.Visible = True
                    ''' Visible SNG Data (End)
                End If
                ddlcomodity.Visible = False
                lbcom.Visible = False

            ElseIf StopType = 3 Then
                lbltitle.Text = "You are Adding  Kiosk Information"
                txtqty.Visible = True
                txtvalue.Visible = True
                spnqty.Visible = True
                spnparcel.Visible = True
            End If
        End Sub

        Public Sub frmroute_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewCommandEventArgs) Handles frmroute.ItemCommand
            If e.CommandName = "Submit" Then

                SubmitValues(sender)
            End If
            If e.CommandName = "Close" Then
                CType(sender, FormView).Visible = False
            End If
        End Sub
        Private Function Getstatusname(ByVal statusid As String) As String
            Dim st As String
            Dim str As String = "select statusname from t_status where statusid = " & statusid
            st = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)
            Return st
        End Function
        Public Sub SubmitValues(ByVal frm As FormView)
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim result As Integer
            Dim arrd, arrt, ded, det, lblstopt As String

            Dim lblmesg As Label = CType(frm.FindControl("lblmesg"), Label)
            lblstopt = CType(frm.FindControl("lblstopt"), Label).Text
            arrd = CType(frm.FindControl("txtstartdate"), TextBox).Text
            arrt = CType(frm.FindControl("txtat"), TextBox).Text
            ded = CType(frm.FindControl("txtstopdate"), TextBox).Text
            det = CType(frm.FindControl("txtdepttime"), TextBox).Text
            Try
                If Page.IsValid = True Then
                    obj.dailyrunatmid = CType(frm.FindControl("lbldailyat"), Label).Text
                    obj.dailyrunid = frm.SelectedValue.ToString
                    obj.arrivaltime = objc.GetUSFormatDate(arrd & " " & arrt)
                    obj.departuretime = objc.GetUSFormatDate(ded & " " & det)
                    obj.comodityid = CType(frm.FindControl("ddlcomodity"), DropDownList).SelectedItem.Value.Trim   '1 'ddlcomodity.SelectedItem.Value.Trim
                    obj.parcelvalue = CType(frm.FindControl("txtvalue"), TextBox).Text '1 'txtvalue.Text.Trim
                    obj.qty = CType(frm.FindControl("txtqty"), TextBox).Text 'txtqty.Text.Trim
                    obj.servicetypeid = CType(frm.FindControl("ddlservice"), DropDownList).SelectedItem.Value.Trim
                    obj.km = CType(frm.FindControl("txtkm"), TextBox).Text
                    obj.counted = CType(frm.FindControl("cbcounted"), CheckBox).Checked  'Me.cbCompleted.Checked
                    obj.closeseal = CType(frm.FindControl("txtcloseseal"), TextBox).Text
                    obj.servicetypeid = CType(frm.FindControl("ddlservice"), DropDownList).SelectedItem.Value.Trim  'Me.ddluservice.SelectedItem.Value.Trim
                    obj.auditcount = CType(frm.FindControl("txtac"), TextBox).Text 'txtac.Text

                    obj.swapAmt = CType(frmroute.FindControl("TxtSwapAmt"), TextBox).Text
                    obj.repelAmt = CType(frmroute.FindControl("TxtReplAmt"), TextBox).Text
                    obj.LiablityAmt = IIf(CType(frmroute.FindControl("lbldramt"), TextBox).Text = "", 0, CType(frmroute.FindControl("lbldramt"), TextBox).Text)
                    obj.oprresult = CType(frmroute.FindControl("ddloprresult"), DropDownList).SelectedValue
                    obj.statusid = CType(frmroute.FindControl("statusid"), Label).Text
                    'CType(frmroute.FindControl("LblOperation"), Label).Text
                    obj.ModifiedBy = Session("userid")
                    obj.overagee = 0
                    obj.shortage = 0

                    If lblstopt = 2 Then
                        result = obj.UpdateStopNoValidation()
                        If result = 0 Then
                            lblmesg.Text = REC_MODIDIED
                        ElseIf result = -2 Then
                            lblmesg.Text = "<b><i><font color=red size=2>Stop status is cancelled. you cannot modifiy the information. </font></i></b>"
                        Else
                            lblmesg.Text = CONTACT_ADMIN
                        End If
                    Else

                        result = obj.UpdateATMNoValidation()
                        If result = 0 Then
                            lblmesg.Text = REC_MODIDIED
                        ElseIf result = -2 Then
                            lblmesg.Text = "<b><i><font color=red size=2>Stop status is cancelled. you cannot modifiy the information. </font></i></b>"
                        Else
                            lblmesg.Text = CONTACT_ADMIN
                        End If
                    End If
                End If


            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
            End Try

        End Sub
        Protected Sub ddlatmo2branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddlatmo2branch As DropDownList = CType(frmheader.FindControl("ddlatmo2branch"), DropDownList)
            Dim ddlatmo2branchid As Integer = ddlatmo2branch.SelectedValue
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isatmorole=1 and statusid=36 and branchid=" & ddlatmo2branchid
            'DDatmoff2.DataSource = objemp.GetBranchEmpAtmOff(True)
            Dim DDatmoff2 As DropDownList = CType(frmheader.FindControl("DDatmoff2"), DropDownList)
            DDatmoff2.DataSource = objemp.Getbranchemployees(True)
            DDatmoff2.DataBind()


        End Sub
        Protected Sub ddlvehiclebranch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddlvehiclebranch As DropDownList = CType(frmheader.FindControl("ddlvehiclebranch"), DropDownList)
            Dim ddlvehiclebranchid As Integer = ddlvehiclebranch.SelectedValue
            Dim objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            Dim ddlvehicle As DropDownList = CType(frmheader.FindControl("ddlvehicle"), DropDownList)
            objvehicle.WhereClause = "where branchid=" & ddlvehiclebranchid

            objvehicle.OrderBy = " order by vehicleno"
            ddlvehicle.DataSource = objvehicle.Getvehicle(True)
            ddlvehicle.DataBind()


        End Sub

        Protected Sub ddldriverbranch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddldriverbranch As DropDownList = CType(frmheader.FindControl("ddldriverbranch"), DropDownList)
            Dim ddldriver As DropDownList = CType(frmheader.FindControl("ddldriver"), DropDownList)
            Dim ddldriverbranchid As Integer = ddldriverbranch.SelectedValue
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isdriverrole=1 and statusid=36 and branchid=" & ddldriverbranchid
            objemp.OrderBy = " order by fname"
            'ddldriver.DataSource = objemp.GetEmpDriver(True)
            ddldriver.DataSource = objemp.Getbranchemployees(True)
            ddldriver.DataBind()


        End Sub

        Protected Sub ddlgunman1branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddlgunman1branch As DropDownList = CType(frmheader.FindControl("ddlgunman1branch"), DropDownList)
            Dim ddlgunman1 As DropDownList = CType(frmheader.FindControl("ddlgunman1"), DropDownList)
            Dim ddlgunman1branchid As Integer = ddlgunman1branch.SelectedValue
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isgunmanrole=1 and statusid=36 and branchid=" & ddlgunman1branchid
            'aremp = objemp.GetEmpGunman(True)
            objemp.OrderBy = " order by fname"
            ddlgunman1.DataSource = objemp.Getbranchemployees(True)
            ddlgunman1.DataBind()


        End Sub

        Protected Sub ddlgunman2branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddlgunman2branch As DropDownList = CType(frmheader.FindControl("ddlgunman2branch"), DropDownList)
            Dim ddlgunman2 As DropDownList = CType(frmheader.FindControl("ddlgunman2"), DropDownList)
            Dim ddlgunman2branchid As Integer = ddlgunman2branch.SelectedValue
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isgunmanrole=1 and statusid=36 and branchid=" & ddlgunman2branchid
            'aremp = objemp.GetEmpGunman(True)
            objemp.OrderBy = " order by fname"
            ddlgunman2.DataSource = objemp.Getbranchemployees(True)
            ddlgunman2.DataBind()


        End Sub

        Protected Sub ddlloader1branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddlloader1branch As DropDownList = CType(frmheader.FindControl("ddlloader1branch"), DropDownList)
            Dim ddlloader1 As DropDownList = CType(frmheader.FindControl("ddlloader1"), DropDownList)
            Dim ddlloader1branchid As Integer = ddlloader1branch.SelectedValue
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isloaderrole=1 and statusid=36 and branchid=" & ddlloader1branchid
            objemp.OrderBy = " order by fname"
            'arloader = objemp.GetEmpLoader(True)
            ddlloader1.DataSource = objemp.Getbranchemployees(True)
            ddlloader1.DataBind()


        End Sub

        Protected Sub ddlloader2branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddlloader2branch As DropDownList = CType(frmheader.FindControl("ddlloader2branch"), DropDownList)
            Dim ddlloader2 As DropDownList = CType(frmheader.FindControl("ddlloader2"), DropDownList)
            Dim ddlloader2branchid As Integer = ddlloader2branch.SelectedValue
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where isloaderrole=1 and statusid=36 and branchid=" & ddlloader2branchid
            objemp.OrderBy = " order by fname"
            'arloader = objemp.GetEmpLoader(True)
            ddlloader2.DataSource = objemp.Getbranchemployees(True)
            ddlloader2.DataBind()


        End Sub

        Public Sub frmheader_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles frmheader.DataBound

            Dim ddlatmo2branch As DropDownList = CType(frmheader.FindControl("ddlatmo2branch"), DropDownList)
            Dim ddlvehiclebranch As DropDownList = CType(frmheader.FindControl("ddlvehiclebranch"), DropDownList)
            Dim ddldriverbranch As DropDownList = CType(frmheader.FindControl("ddldriverbranch"), DropDownList)
            Dim ddlgunman1branch As DropDownList = CType(frmheader.FindControl("ddlgunman1branch"), DropDownList)
            Dim ddlgunman2branch As DropDownList = CType(frmheader.FindControl("ddlgunman2branch"), DropDownList)
            Dim ddlloader1branch As DropDownList = CType(frmheader.FindControl("ddlloader1branch"), DropDownList)
            Dim ddlloader2branch As DropDownList = CType(frmheader.FindControl("ddlloader2branch"), DropDownList)

            Dim lblatmoff2branch As String = CType(frmheader.FindControl("lblatmoff2branch"), Label).Text
            Dim lblvehiclabranch As String = CType(frmheader.FindControl("lblvehiclabranch"), Label).Text
            Dim lbldriverbranch As String = CType(frmheader.FindControl("lbldriverbranch"), Label).Text
            Dim lblgunman1branch As String = CType(frmheader.FindControl("lblgunman1branch"), Label).Text
            Dim lblgun2branch As String = CType(frmheader.FindControl("lblgun2branch"), Label).Text
            Dim lblloader1branch As String = CType(frmheader.FindControl("lblloader1branch"), Label).Text
            Dim lblloader2branch As String = CType(frmheader.FindControl("lblloader2branch"), Label).Text





            Dim ddlvehicle As DropDownList = CType(frmheader.FindControl("ddlvehicle"), DropDownList)
            Dim ddldriver As DropDownList = CType(frmheader.FindControl("ddldriver"), DropDownList)
            ' Changes Start by Santosh For Atm Officer2 (Start)
            Dim DDatmoff2 As DropDownList = CType(frmheader.FindControl("DDatmoff2"), DropDownList)
            Dim lblatmoff2Id As String = CType(frmheader.FindControl("lblatmoff2Id"), Label).Text
            ' Changes Start by Santosh For Atm Officer2 (Start)
            Dim ddlgunman1 As DropDownList = CType(frmheader.FindControl("ddlgunman1"), DropDownList)
            Dim ddlgunman2 As DropDownList = CType(frmheader.FindControl("ddlgunman2"), DropDownList)
            Dim ddlloader1 As DropDownList = CType(frmheader.FindControl("ddlloader1"), DropDownList)
            Dim ddlloader2 As DropDownList = CType(frmheader.FindControl("ddlloader2"), DropDownList)
            Dim txtmodifiedon As TextBox = CType(frmheader.FindControl("txtmodifiedon"), TextBox)
            Dim txtmodifiedby As TextBox = CType(frmheader.FindControl("txtmodifiedby"), TextBox)
            Dim lblveid As String = CType(frmheader.FindControl("lblveid"), Label).Text
            Dim lbldriverid As String = CType(frmheader.FindControl("lbldriverid"), Label).Text
            Dim lblgun2id As String = CType(frmheader.FindControl("lblgun2id"), Label).Text
            Dim lblloader1id As String = CType(frmheader.FindControl("lblloader1id"), Label).Text
            Dim lblloaderid As String = CType(frmheader.FindControl("lblloaderid"), Label).Text
            Dim lblgun1id As String = CType(frmheader.FindControl("lblgun1id"), Label).Text
            Dim lblbranchid As String = CType(frmheader.FindControl("lblbranchid"), Label).Text
            Dim lblbranchname As String = CType(frmheader.FindControl("lblbranch"), Label).Text

            Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objreder As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common

            objrsdailyrun.WhereClause = " where dailyrunid='" & 1 & "'"
            Dim str, st As Date
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim ds As New DataSet


            'Me.lblbranch.Text = objreder(0).branchname
            'lblbranchid.Text = objreder(0).branchid
            'Me.lblrunno.Text = objreder(0).runno
            'Me.lblatmoff1.Text = objreder(0).fname & " " & objreder(0).lname
            'atmofficer1empid()
            'Me.TxtAtmOff1id.Text = objreder(0).atmofficer1empid

            ' Shared Resources''''''''''''''''''''START'''''''''''''''''''''''''''''''''''''''''''''''
          
            objsharedresources.WhereClause = " where t_sharedresources.branchid = " & lblbranchid
            ds = objsharedresources.GetSharedBranch(False)

            ds.Tables(0).DefaultView.RowFilter = " isatmosharing = 1"
            If ddlatmo2branch.SelectedValue = Nothing And ddldriverbranch.SelectedValue = Nothing And ddlgunman1branch.SelectedValue = Nothing And ddlgunman2branch.SelectedValue = Nothing And ddlloader1branch.SelectedValue = Nothing And ddlloader2branch.SelectedValue = Nothing Then


                ddlatmo2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView

                ddlatmo2branch.DataBind()
                ddlatmo2branch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))

                If String.IsNullOrEmpty(lblatmoff2branch) Then

                    ddlatmo2branch.SelectedItem.Value = lblbranchid
                Else
                    ddlatmo2branch.SelectedValue = lblatmoff2branch
                End If


                'If ddlatmo2branch.SelectedValue <> "" Then

                '    If ddlatmo2branch.Items.FindByValue(ddlatmo2branch.SelectedValue) IsNot Nothing Then
                '        ddlatmo2branch.Items.FindByValue(ddlatmo2branch.SelectedValue).Selected = True
                '    Else
                '        ddlatmo2branch.Items.FindByValue(lblbranchid).Selected = True
                '    End If
                'End If
                'ddlatmo2branch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))

                ddlvehiclebranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                ddlvehiclebranch.DataBind()
                ddlvehiclebranch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))

                If String.IsNullOrEmpty(lblvehiclabranch) Then
                    ddlvehiclebranch.SelectedValue = lblbranchid
                Else
                    ddlvehiclebranch.SelectedValue = lblvehiclabranch
                End If


                'If ddlvehiclebranch.SelectedValue <> "" Then
                '    If Not ddlvehiclebranch.Items.FindByValue(ddlvehiclebranch.SelectedValue) Is Nothing Then
                '        ddlvehiclebranch.Items.FindByValue(ddlvehiclebranch.SelectedValue).Selected = True
                '    Else
                '        ddlvehiclebranch.Items.FindByValue(objreder(0).branchid).Selected = True
                '    End If
                '    'Session.Add("vehiclebranchid", ddlvehiclebranch.SelectedItem.Value)
                'End If


                'ds.Tables(0).DefaultView.RowFilter = " issecvehiclesharing = 1 or ishirvehiclesharing = 1 or ispubvehiclesharing = 1"

                'ddlvehiclebranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                'ddlvehiclebranch.DataBind()
                'ddlvehiclebranch.Items.Insert(0, New ListItem(objreder(0).branchname, objreder(0).branchid))

                'If objreder(0).vehicle_branch <> "" Then
                '    If Not ddlvehiclebranch.Items.FindByValue(objreder(0).vehicle_branch) Is Nothing Then
                '        ddlvehiclebranch.Items.FindByValue(objreder(0).vehicle_branch).Selected = True
                '    Else
                '        ddlvehiclebranch.Items.FindByValue(objreder(0).branchid).Selected = True
                '    End If
                'End If

                'ds.Tables(0).DefaultView.RowFilter = " isdriversharing = 1"
                ddldriverbranch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                ddldriverbranch.DataBind()
                ddldriverbranch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))
                If String.IsNullOrEmpty(lbldriverbranch) Then
                    ddldriverbranch.SelectedValue = lblbranchid
                Else
                    ddldriverbranch.SelectedValue = lbldriverbranch
                End If
                'If ddldriverbranch.SelectedValue <> "" Then
                '    If Not ddldriverbranch.Items.FindByValue(ddldriverbranch.SelectedValue) Is Nothing Then
                '        ddldriverbranch.Items.FindByValue(ddldriverbranch.SelectedValue).Selected = True
                '    Else
                '        ddldriverbranch.Items.FindByValue(objreder(0).branchid).Selected = True
                '    End If
                'End If


                'ds.Tables(0).DefaultView.RowFilter = " isgunmansharing = 1"
                ddlgunman1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                ddlgunman1branch.DataBind()
                ddlgunman1branch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))
                If String.IsNullOrEmpty(lblgunman1branch) Then
                    ddlgunman1branch.SelectedValue = lblbranchid
                Else
                    ddlgunman1branch.SelectedValue = lblgunman1branch
                End If

                'If ddlgunman1branch.SelectedValue <> "" Then
                '    If Not ddlgunman1branch.Items.FindByValue(ddlgunman1branch.SelectedValue) Is Nothing Then
                '        ddlgunman1branch.Items.FindByValue(ddlgunman1branch.SelectedValue).Selected = True
                '    Else
                '        ddlgunman1branch.Items.FindByValue(objreder(0).branchid).Selected = True
                '    End If
                'End If


                'ds.Tables(0).DefaultView.RowFilter = " isgunmansharing = 1"
                ddlgunman2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                ddlgunman2branch.DataBind()
                ddlgunman2branch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))
                If String.IsNullOrEmpty(lblgun2branch) Then
                    ddlgunman2branch.SelectedValue = lblbranchid
                Else
                    ddlgunman2branch.SelectedValue = lblgun2branch
                End If


                'If ddlgunman2branch.SelectedValue <> "" Then
                '    If Not ddlgunman2branch.Items.FindByValue(ddlgunman2branch.SelectedValue) Is Nothing Then
                '        ddlgunman2branch.Items.FindByValue(ddlgunman2branch.SelectedValue).Selected = True
                '    Else
                '        ddlgunman2branch.Items.FindByValue(objreder(0).branchid).Selected = True
                '    End If
                'End If


                'ds.Tables(0).DefaultView.RowFilter = " isloadersharing = 1"
                ddlloader1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                ddlloader1branch.DataBind()
                ddlloader1branch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))

                If String.IsNullOrEmpty(lblloader1branch) Then
                    ddlloader1branch.SelectedValue = lblbranchid
                Else
                    ddlloader1branch.SelectedValue = lblloader1branch
                End If


                'If ddlloader1branch.SelectedValue <> "" Then
                '    If Not ddlloader1branch.Items.FindByValue(ddlloader1branch.SelectedValue) Is Nothing Then
                '        ddlloader1branch.Items.FindByValue(ddlloader1branch.SelectedValue).Selected = True
                '    Else
                '        ddlloader1branch.Items.FindByValue(objreder(0).branchid).Selected = True
                '    End If
                'End If


                'ds.Tables(0).DefaultView.RowFilter = " isloadersharing = 1"
                ddlloader2branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                ddlloader2branch.DataBind()
                ddlloader2branch.Items.Insert(0, New ListItem(lblbranchname, lblbranchid))
                If String.IsNullOrEmpty(lblloader2branch) Then
                    ddlloader2branch.SelectedValue = lblbranchid
                Else
                    ddlloader2branch.SelectedValue = lblloader2branch
                End If


                'If ddlloader2branch.SelectedValue <> "" Then
                '    If Not ddlloader2branch.Items.FindByValue(ddlloader2branch.SelectedValue) Is Nothing Then
                '        ddlloader2branch.Items.FindByValue(ddlloader2branch.SelectedValue).Selected = True
                '    Else
                '        ddlloader2branch.Items.FindByValue(objreder(0).branchid).Selected = True
                '    End If
                'End If



                ' Shared Resources''''''''''''''''''''END'''''''''''''''''''''''''''''''''''''''''''''''



                txtmodifiedby.Text = Session("UserName")
                txtmodifiedon.Text = Now
                Dim objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
                objvehicle.WhereClause = "where branchid=" & ddlvehiclebranch.SelectedValue

                objvehicle.OrderBy = " order by vehicleno"
                ddlvehicle.DataSource = objvehicle.Getvehicle(True)
                ddlvehicle.DataBind()
                If lblveid > 0 Then
                    ddlvehicle.ClearSelection()
                    If ddlvehicle.Items.FindByValue(lblveid) IsNot Nothing Then
                        ddlvehicle.Items.FindByValue(lblveid).Selected = True
                    End If
                End If


                Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
                objemp.WhereClause = "where isdriverrole=1 and statusid=36 and branchid=" & ddldriverbranch.SelectedValue
                objemp.OrderBy = " order by fname"

                Dim aremp, arloader As New ArrayList
                'ddldriver.DataSource = objemp.GetEmpDriver(True)
                ddldriver.DataSource = objemp.Getbranchemployees(True)
                ddldriver.DataBind()
                If lbldriverid > 0 Then
                    ddldriver.ClearSelection()
                    If ddldriver.Items.FindByValue(lbldriverid) IsNot Nothing Then
                        ddldriver.Items.FindByValue(lbldriverid).Selected = True
                    End If
                End If

                objemp.WhereClause = "where isgunmanrole=1 and statusid=36 and branchid=" & ddlgunman1branch.SelectedValue
                'aremp = objemp.GetEmpGunman(True)
                objemp.OrderBy = " order by fname"
                aremp = objemp.Getbranchemployees(True)
                ddlgunman1.DataSource = aremp
                ddlgunman1.DataBind()

                '''' Changes Made By Santosh For Adding ATm Officer 2 in Drop Down (Start)
                objemp.WhereClause = "where isatmorole=1 and statusid=36 and branchid=" & ddlatmo2branch.SelectedValue
                'DDatmoff2.DataSource = objemp.GetBranchEmpAtmOff(True)
                DDatmoff2.DataSource = objemp.Getbranchemployees(True)
                DDatmoff2.DataBind()

                If lblatmoff2Id > 0 Then
                    DDatmoff2.ClearSelection()
                    If DDatmoff2.Items.FindByValue(lblatmoff2Id) IsNot Nothing Then
                        DDatmoff2.Items.FindByValue(lblatmoff2Id).Selected = True
                    End If
                End If
                '''' Changes Made By Santosh For Adding ATm Officer 2 in Drop Down (End)

                If lblgun1id > 0 Then
                    ddlgunman1.ClearSelection()
                    If ddlgunman1.Items.FindByValue(lblgun1id) IsNot Nothing Then
                        ddlgunman1.Items.FindByValue(lblgun1id).Selected = True
                    End If

                End If


                objemp.WhereClause = "where isgunmanrole=1 and statusid=36 and branchid=" & ddlgunman2branch.SelectedValue
                'aremp = objemp.GetEmpGunman(True)
                objemp.OrderBy = " order by fname"
                aremp = objemp.Getbranchemployees(True)
                ddlgunman2.DataSource = aremp
                ddlgunman2.DataBind()

                If lblgun2id > 0 Then
                    ddlgunman2.ClearSelection()
                    If ddlgunman2.Items.FindByValue(lblgun2id) IsNot Nothing Then
                        ddlgunman2.Items.FindByValue(lblgun2id).Selected = True
                    End If

                End If
                objemp.WhereClause = "where isloaderrole=1 and statusid=36 and branchid=" & ddlloader1branch.SelectedValue
                objemp.OrderBy = " order by fname"
                'arloader = objemp.GetEmpLoader(True)
                arloader = objemp.Getbranchemployees(True)
                ddlloader1.DataSource = arloader
                ddlloader1.DataBind()

                If lblloader1id > 0 Then
                    ddlloader1.ClearSelection()
                    If ddlloader1.Items.FindByValue(lblloader1id) IsNot Nothing Then
                        ddlloader1.Items.FindByValue(lblloader1id).Selected = True
                    End If
                End If


                objemp.WhereClause = "where isloaderrole=1 and statusid=36 and branchid=" & ddlloader2branch.SelectedValue
                objemp.OrderBy = " order by fname"
                'arloader = objemp.GetEmpLoader(True)
                arloader = objemp.Getbranchemployees(True)
                ddlloader2.DataSource = arloader
                ddlloader2.DataBind()

                If lblloaderid > 0 Then
                    ddlloader2.ClearSelection()
                    If ddlloader2.Items.FindByValue(lblloaderid) IsNot Nothing Then
                        ddlloader2.Items.FindByValue(lblloaderid).Selected = True
                    End If
                End If
                objemp.Dispose()

            End If

        End Sub

        Public Sub frmheader_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewCommandEventArgs) Handles frmheader.ItemCommand
            If e.CommandName = "Submit" Then

                SubmitHeaderValues(sender)
            End If
            If e.CommandName = "Close" Then
                CType(sender, FormView).Visible = False
            End If
        End Sub
        Public Sub SubmitHeaderValues(ByVal frm As FormView)
            Dim objdrrs As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            Dim arrd, arrt, ded, det, txtkmo, txtkin As String

            Dim lblms As Label = CType(frm.FindControl("lblms"), Label)
            'lblms = CType(frm.FindControl("lblms"), Label).Text
            arrd = CType(frm.FindControl("txtstartdate"), TextBox).Text
            arrt = CType(frm.FindControl("txtstarttime"), TextBox).Text
            ded = CType(frm.FindControl("txtstopdate"), TextBox).Text
            det = CType(frm.FindControl("txtstoptime"), TextBox).Text

            Try
                If Page.IsValid = True Then
                    objdrrs.dailyrunid = frm.SelectedValue.ToString
                    objdrrs.vehicleid = CType(frm.FindControl("ddlvehicle"), DropDownList).SelectedItem.Value
                    objdrrs.driver = CType(frm.FindControl("ddldriver"), DropDownList).SelectedItem.Value
                    objdrrs.gunman1 = CType(frm.FindControl("ddlgunman1"), DropDownList).SelectedItem.Value
                    objdrrs.gunman2 = CType(frm.FindControl("ddlgunman2"), DropDownList).SelectedItem.Value
                    objdrrs.loader1id = CType(frm.FindControl("ddlloader1"), DropDownList).SelectedItem.Value
                    objdrrs.loader2id = CType(frm.FindControl("ddlloader2"), DropDownList).SelectedItem.Value
                    '''' Changes Made By Santosh For Adding ATm Officer 2 in Drop Down (Start)
                    objdrrs.atmofficer2empid = CType(frm.FindControl("DDatmoff2"), DropDownList).SelectedItem.Value
                    '''' Changes Made By Santosh For Adding ATm Officer 2 in Drop Down (End)
                    objdrrs.AtmOfficer2_Branch = CType(frm.FindControl("ddlatmo2branch"), DropDownList).SelectedItem.Value
                    objdrrs.Driver_Branch = CType(frm.FindControl("ddldriverbranch"), DropDownList).SelectedItem.Value
                    objdrrs.Gunman1_Branch = CType(frm.FindControl("ddlgunman1branch"), DropDownList).SelectedItem.Value
                    objdrrs.Gunman2_Branch = CType(frm.FindControl("ddlgunman2branch"), DropDownList).SelectedItem.Value
                    objdrrs.Loader1_Branch = CType(frm.FindControl("ddlloader1branch"), DropDownList).SelectedItem.Value
                    objdrrs.Loader2_Branch = CType(frm.FindControl("ddlloader2branch"), DropDownList).SelectedItem.Value
                    objdrrs.Vehicle_Branch = CType(frm.FindControl("ddlvehiclebranch"), DropDownList).SelectedItem.Value

                    objdrrs.starttime = objcommon.GetUSFormatDate(arrd & "  " & arrt)
                    objdrrs.endtime = objcommon.GetUSFormatDate(ded & " " & det)
                    txtkmo = CType(frm.FindControl("txtkmout"), TextBox).Text
                    txtkin = CType(frm.FindControl("txtkmin"), TextBox).Text
                    objdrrs.kmout = IIf(txtkmo = "", 0, txtkmo)
                    objdrrs.kmin = IIf(txtkin = "", 0, txtkin)
                    objdrrs.ModifiedBy = Session("UserId")

                    dval = objdrrs.SP_UpdateDailyRunHeader_History()
                    If dval >= 0 Then
                        lblms.Text = REC_MODIDIED
                    ElseIf dval = -1 Then
                        lblms.Text = CONTACT_ADMIN
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)


            End Try
        End Sub

        Public Sub homelink_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles homelink.Click
            Response.Redirect("../../default.aspx")
        End Sub

    End Class

End Namespace
