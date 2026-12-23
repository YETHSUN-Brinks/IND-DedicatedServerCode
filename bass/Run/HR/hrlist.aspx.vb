Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Namespace BASS
    Public Class hrlist
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Image As String
        Private Image_Name As String
#Region " Web Form Designer Generated Code "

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
            Dim RetValue As Integer
            Master.Page.Title = "Route Sheet Data Entry"
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("rslist.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Session("IsApproveAllowed") = (RetValue And 16) / 16
                            'Session("IsRejectAllowed") = (RetValue And 32) / 32
                            'Session("IsAssignAtmOffAllowed") = (RetValue And 1024) / 1024
                            'Session("IsCloseRouteAllowed") = (RetValue And 262144) / 262144
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            txtday.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            txtroute.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            txtshift.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)

                            Call bindbranch()
                            ddlbranch.ClearSelection()
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If

                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"

                            '  lblsearch.Text = " where rundate =' " & Now.Today & " ' and branchid=" & Session("branchid")
                            'lblsearch.Text = session("BRANCH_IDS")
                            Call BindRSList("runno")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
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

        Private Overloads Sub BindRSList(ByVal ComandName As String)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun

            objrslist.WhereClause = lblsearch.Text & " and iscompleted=1 and ishistoricalrun = 1 and isclose in (0,2) "
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objrslist.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                objrslist.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If
            Dim GetVeh As ArrayList = objrslist.GetDailyRun()
            dgatm.DataSource = GetVeh
            dgatm.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetVeh.Count)

        End Sub
        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound

            Dim hledit As HyperLink
            Dim hlplus1, hlreasign, hlrs As HyperLink
            Dim ibsort, ibtransfer As ImageButton
            Dim ibedit, hlplus As ImageButton
            Dim lblisclose, lbledt, lblBranchid, LblIsHistoricalRun As Label
            Dim dailyrunid, atmoff1, lbled As String
            '

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item

                    dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)
                    lbledt = CType(e.Item.FindControl("lbledt"), Label)

                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)

                    hlplus = CType(e.Item.FindControl("hlplus"), ImageButton)
                    lblBranchid = CType(e.Item.FindControl("lblBranchid"), Label)

                    LblIsHistoricalRun = CType(e.Item.FindControl("LblIsHistoricalRun"), Label)

                    If lbledt.Text = "01/01/1900 00:00" Then
                        lbledt.Text = ""
                    End If


                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD

                    If LblIsHistoricalRun.Text = "True" Then
                        hledit.NavigateUrl = "../hr/edithr.aspx?flg=2&id=" & dailyrunid
                        hlreasign.Visible = False
                        ibtransfer.Visible = False
                        hlplus.Attributes.Add("OnClick", "return OpenDataEntryWindow('" & dailyrunid & "','" & lblBranchid.Text & "');")
                    Else
                        hledit.NavigateUrl = "editrslist.aspx?flg=2&id=" & dailyrunid
                        'hlreasign.Visible = True
                        'ibtransfer.Visible = True
                        hlreasign.Visible = False
                        ibtransfer.Visible = False
                    End If


                    atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.ToolTip = "Reasign Atm Officer"
                    hlreasign.NavigateUrl = "reasignatm.aspx?flg=2&id=" & dailyrunid


                    lblisclose = CType(e.Item.FindControl("lblisclose"), Label)
                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)

                    hlrs = CType(e.Item.FindControl("hlrs"), HyperLink)
                    hlrs.ToolTip = "Edit Header and Details"
                    hlrs.Attributes.Add("href", "javascript:viewrs('" & dailyrunid & "');")

                    If Not Session("GroupId") = ConfigurationManager.AppSettings("cscadminid") Then
                        If lblisclose.Text = "2" Then
                            ibedit.Visible = False
                            hledit.Visible = False
                            hlreasign.Visible = False
                            hlplus1.Visible = False
                            e.Item.BackColor = System.Drawing.Color.Cyan
                        End If
                    End If


                    'ibprint = CType(e.Item.FindControl("ibprint"), ImageButton)
                    'ibprint.Attributes.Add("onclick", "return getconfirm();")
                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ibtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & dailyrunid & "',0);")
                    ibedit.Attributes.Add("onClick", "return GetConfirmClose();")

                Case (ListItemType.AlternatingItem)

                    dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)
                    lbledt = CType(e.Item.FindControl("lbledt"), Label)

                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)

                    hlplus = CType(e.Item.FindControl("hlplus"), ImageButton)
                    lblBranchid = CType(e.Item.FindControl("lblBranchid"), Label)

                    If lbledt.Text = "01/01/1900 00:00" Then
                        lbledt.Text = ""
                    End If
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD

                    LblIsHistoricalRun = CType(e.Item.FindControl("LblIsHistoricalRun"), Label)

                    If LblIsHistoricalRun.Text = "True" Then
                        hledit.NavigateUrl = "../hr/edithr.aspx?flg=2&id=" & dailyrunid
                        hlreasign.Visible = False
                        ibtransfer.Visible = False
                        hlplus.Attributes.Add("OnClick", "return OpenDataEntryWindow('" & dailyrunid & "','" & lblBranchid.Text & "');")

                    Else
                        hledit.NavigateUrl = "editrslist.aspx?flg=2&id=" & dailyrunid
                        'hlreasign.Visible = True
                        'ibtransfer.Visible = True
                        hlreasign.Visible = False
                        ibtransfer.Visible = False
                    End If

                    atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    'hlplus = CType(e.Item.FindControl("hlplus"), HyperLink)
                    'hlplus.ToolTip = EDIT_RECORD & " ATM Information"
                    'hlplus.NavigateUrl = "editrsdetail.aspx?flg=2&id=" & dailyrunid

                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.ToolTip = "Reasign Atm Officer"
                    hlreasign.NavigateUrl = "reasignatm.aspx?flg=2&id=" & dailyrunid

                    lblisclose = CType(e.Item.FindControl("lblisclose"), Label)
                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                    If Not Session("GroupId") = ConfigurationManager.AppSettings("cscadminid") Then
                        If lblisclose.Text = "2" Then
                            ibedit.Visible = False
                            hledit.Visible = False
                            hlreasign.Visible = False
                            hlplus1.Visible = False
                            e.Item.BackColor = System.Drawing.Color.Cyan
                        End If
                    End If
                    hlrs = CType(e.Item.FindControl("hlrs"), HyperLink)
                    hlrs.ToolTip = "Edit Header and Details"
                    'hlrs.NavigateUrl = "ViewRs.aspx?flg=2&id=" & dailyrunid
                    hlrs.Attributes.Add("href", "javascript:viewrs('" & dailyrunid & "');")

                    'ibprint = CType(e.Item.FindControl("ibprint"), ImageButton)
                    'ibprint.Attributes.Add("onclick", "return getconfirm();")

                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ibtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & dailyrunid & "',0);")
                    ibedit.Attributes.Add("onClick", "return GetConfirmClose();")
            End Select

        End Sub 'dgatm_ItemDataBound
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy ")
        End Function
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                strQuery.Append(Session("BRANCH_IDS"))
                ' Search on Location
                If Not Me.rundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where rundate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'") Else strQuery.Append(" and rundate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'")
                End If

                If Not Me.txtrunno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where runno ='" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'") Else strQuery.Append(" and runno = '" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'")
                End If

                If Not txtday.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE dayno = " & ObjCommon.StringHandler(txtday.Text.Trim)) Else strQuery.Append(" and dayno = " & ObjCommon.StringHandler(txtday.Text.Trim))
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno = " & ObjCommon.StringHandler(txtroute.Text.Trim)) Else strQuery.Append(" and routeno =" & ObjCommon.StringHandler(txtroute.Text.Trim))
                End If
                If Not txtshift.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE shiftid = " & ObjCommon.StringHandler(txtshift.Text.Trim)) Else strQuery.Append(" and shiftid =" & ObjCommon.StringHandler(txtshift.Text.Trim))
                End If

                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedValue)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue))
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindRSList(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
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

        '*********************************************************************
        '
        ' SortAscending property is tracked in ViewState
        '
        '*********************************************************************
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
        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            ' GlobelFunction.SetGridColour(e)
        End Sub

        Private Sub dgatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.ItemCommand
            'Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
            Dim ExceptionId As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oC As New BrinksArya.BusinessLogicLayer.Common
            Dim LblIsHistoricalRun, lblBranchid As Label

            If e.CommandName = "Addcall" Then
                Try
                    Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
                    LblIsHistoricalRun = CType(e.Item.FindControl("LblIsHistoricalRun"), Label)
                    lblBranchid = CType(e.Item.FindControl("lblBranchid"), Label)

                    obj.dailyrunid = drid
                    ExceptionId = Nothing
                    ExceptionId = obj.GetRSValidation
                    '' Changes Made By Santosh R Dube (Start)
                    If ExceptionId > 0 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('  Please Enter all mandatory field like Vehicle/Driver/Gunman etc in the Routesheet Header')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    Else
                        '' Changes Made By Santosh R Dube (End)
                        If LblIsHistoricalRun.Text = True Then
                            'Dim jscript As String
                            'jscript = "<script language=JavaScript>window.open(""../hr/edithrdetail.aspx?flg=2&id=" & drid & "&br=" & lblBranchid.Text & """)<" & "/" & "script>"
                            'Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Else
                            Response.Redirect("editrsdetail.aspx?flg=2&id=" & drid)
                        End If

                        '' Changes Made By Santosh R Dube (Start)
                    End If
                    '' Changes Made By Santosh R Dube (End)
                Catch ex As Exception
                    TrapError(ex)
                End Try
            End If
            If e.CommandName = "Complete" Then
                Try

                    Dim vehicleid As Integer
                    Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)

                    vehicleid = CType(e.Item.FindControl("lblvehicleid"), Label).Text
                    Dim vehicletypeid As Integer = GetVehicleType(vehicleid)

                    'If vehicletypeid <> PublicTransport Then
                    obj.dailyrunid = drid
                    obj.VehicleTypeId = vehicletypeid

                    ExceptionId = Nothing
                    ExceptionId = obj.CheckRSWhileClose

                    '----------------------------------
                    'Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
                    'obj.dailyrunid = drid
                    ' '' New Changes Made By Santosh as on 21-12-2008 (Start)
                    'ExceptionId = Nothing
                    'ExceptionId = obj.CheckRSWhileClose
                    '--------------------------------------

                    '-1 -- Header entries are not done
                    '-2 -- Route sheet atm or stop data entry is 
                    '-3 -- Close seal and audit count 

                    If ExceptionId = -1 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Routesheet Header Information is not Entered')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If

                    If ExceptionId = -2 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Routesheet Header ATM Or Stop Data Entry is not Entered')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If

                    'Dim drid As String
                    If ExceptionId = -3 Then
                        'Dim jscript As String
                        'jscript = "<script language=JavaScript>alert(' " & ExceptionId & " Cencon Lock Opened, /n You have to Enter Close Seal and Audit Count in respective entry')<" & "/" & "script>"
                        'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        drid = dgatm.DataKeys(e.Item.ItemIndex)
                        obj.dailyrunid = drid
                        Response.Redirect("rsauditcloseseallist.aspx?flg=2&id=" & drid)
                        Exit Sub
                    End If

                    If ExceptionId = -4 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('No ATM or Stops are Assigned.')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If

                    '' New Changes Made By Santosh as on 21-12-2008 (End)

                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (Start)
                    '' '' '' ''ExceptionId = Nothing
                    '' '' '' ''ExceptionId = obj.GetRSValidation
                    '' '' '' ''If ExceptionId > 0 Then
                    '' '' '' ''    Dim jscript As String
                    '' '' '' ''    jscript = "<script language=JavaScript>alert('  Please Enter all mandatory field like Vehicle/Driver/Gunman etc in the Routesheet Header')<" & "/" & "script>"
                    '' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    '' '' '' ''    Exit Sub
                    '' '' '' ''End If
                    '' '' '' ''ExceptionId = Nothing
                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (eND)

                    '''''''''' Changes Made By Santosh as on 12-12-2008 (Start)
                    ' '' '' ''ExceptionId = Nothing
                    ' '' '' ''ExceptionId = obj.CheckRSHeaderWhileClose
                    ' '' '' ''If ExceptionId > 0 Then
                    ' '' '' ''    Dim jscript As String
                    ' '' '' ''    jscript = "<script language=JavaScript>alert('Routesheet will not be closed because Route end date & Time and KM In not entered ')<" & "/" & "script>"
                    ' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ' '' '' ''    Exit Sub
                    ' '' '' ''End If
                    '''''''''' Changes Made By Santosh as on 12-12-2008 (End)

                    ' '' '' ''ExceptionId = Nothing
                    ' '' '' ''ExceptionId = obj.GetRSCountCenCon
                    ' '' '' ''If ExceptionId > 0 Then
                    ' '' '' ''    Dim jscript As String
                    ' '' '' ''    jscript = "<script language=JavaScript>alert(' " & ExceptionId & " Cencon Lock Opened, /n You have to Enter Close Seal and Audit Count in respective entry')<" & "/" & "script>"
                    ' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ' '' '' ''    Exit Sub
                    ' '' '' ''End If

                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (Start)
                    ' '' '' ''ExceptionId = Nothing
                    ' '' '' ''ExceptionId = obj.CheckRSHeader
                    ' '' '' ''If ExceptionId > 0 Then
                    ' '' '' ''    Dim jscript As String
                    ' '' '' ''    jscript = "<script language=JavaScript>alert('You have not entered Rote Header stop time and km reading')<" & "/" & "script>"
                    ' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ' '' '' ''    Exit Sub
                    ' '' '' ''End If
                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (End)
                    '' '' '' ''ExceptionId = Nothing
                    '' '' '' ''ExceptionId = CloseLockSNG(drid)
                    '' '' '' ''If ExceptionId = -1 Then
                    '' '' '' ''    Dim jscript As String
                    '' '' '' ''    jscript = "<script language=JavaScript>alert('SNG Server Time Out!/ SNG Server Not Found')<" & "/" & "script>"
                    '' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    '' '' '' ''    Exit Sub
                    '' '' '' ''End If

                    '' '' '' ''ExceptionId = Nothing
                    '' '' '' ''ExceptionId = CloseLockCenCon(drid)
                    '' '' '' ''If ExceptionId = -1 Then
                    '' '' '' ''    Dim jscript As String
                    '' '' '' ''    jscript = "<script language=JavaScript>alert('CENCON Server Timeout /Cencon server not found')<" & "/" & "script>"
                    '' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    '' '' '' ''    Exit Sub
                    '' '' '' ''End If

                    obj.dailyrunid = drid
                    obj.ModifiedBy = Session("UserId")
                    ExceptionId = obj.CloseRouteSheet
                    If ExceptionId = -2 Then
                        ' oC.UpdateLockNotCloseXml()
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('All Atm of Lock in this route is not close.')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    End If
                    oC.UpdateLockOpenXml()
                    oC.UpdateLockCloseXml()
                    oC.UpdateLockReasignXml()
                    oC.UpdateLockNotCloseXml()
                    Me.BindRSList("runno")
                    oC.Dispose()
                Catch ex As Exception
                    TrapError(ex)
                End Try

            End If
        End Sub
        Function CloseLockSNG(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim i As New Collection
            obj.WhereClause = "where (upperlockid=3 or lowerlockid=3) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            objsng.dispid = Session("UserName")
            objsng.dailyrunid = dailyrunid
            objsng.statusid = 17
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                ds = objsng.dsItmClose(itm)
                Return objsng.GetCloseLockWithTouchKey(ds)
            End If
        End Function
        Function CloseLockCenCon(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            objcen.dispid = Session("UserName")
            objcen.dailyrunid = dailyrunid
            objcen.statusid = 17
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            obj.WhereClause = "where (upperlockid=2 or lowerlockid=2) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                objcen.dsItmClose(itm)
            End If
        End Function

        Protected Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindRSList(Nothing)
        End Sub

        Public Function ConvertFormatTime(ByVal Dte As DateTime) As String
            Return Format(Dte, "HH:mm")
        End Function

        Public Function ConvertFormatDate(ByVal Dte As DateTime) As String
            Return Format(Dte, "dd/MM/yyyy")
        End Function

        Private Function GetVehicleType(ByVal vehicleid As Integer) As Integer
            Dim sql As String = "select vehicleoptionid from v_getvehicletype where vehicleid=" & vehicleid
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
        End Function


    End Class
End Namespace
