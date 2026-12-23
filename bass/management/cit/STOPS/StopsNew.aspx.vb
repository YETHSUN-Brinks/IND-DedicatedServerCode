Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Exception

Namespace BASS
    Partial Class StopsNew
        Inherits System.Web.UI.Page
        Private Image_Name As String = Nothing
        Private Image As String
        Private ViewFlag As Boolean
        Private stopids As String

#Region "Old Code"


        'Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '    'Put user code to initialize the page here
        '    Dim RetValue As Integer
        '    Try
        '        txtnetwork.Focus()

        '        If Not Page.IsPostBack Then
        '            Dim BassMst As MPBASSMain = Me.Master
        '            RetValue = BassMst.GetPermission("stops.aspx")



        '            If RetValue <= 0 Then
        '                ViewFlag = True
        '            Else
        '                If (RetValue And 1) / 1 Then
        '                    ' Session("IsAddAllowed") = (RetValue And 2) / 2
        '                    'Session("IsEditAllowed") = (RetValue And 4) / 4
        '                    'Session("IsDeleteAllowed") = (RetValue And 8) / 8
        '                    SortOrder = "order by billtocustomer"
        '                    dgcitloc.CurrentPageIndex = 0
        '                    dgcitloc.PagerStyle.Mode = PagerMode.NumericPages
        '                    dgcitloc.PageSize = PAGE_SIZE
        '                    dgcitloc.PagerStyle.HorizontalAlign = HorizontalAlign.Right
        '                    'lblsearch.Text = " where statusid=46 "
        '                    lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & "and statusid=46"
        '                    Call BindCitLoc("customername")
        '                    BindStatus()
        '                    Me.ddlstatus.Items.FindByValue("46").Selected = True
        '                    bindstatename()
        '                    BindCitLocyname()
        '                    Call bindBranch()
        '                    ddlbranch.ClearSelection()
        '                    If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
        '                        ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
        '                    End If

        '                Else
        '                    ViewFlag = True
        '                End If
        '            End If
        '        End If
        '    Catch er As Exception
        '        Call TrapError(er)
        '    Finally
        '        If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
        '    End Try
        'End Sub
        'Private Sub bindBranch()
        '    Dim obj As New BrinksArya.BusinessLogicLayer.Branch
        '    obj.WhereClause = Session("BRANCH_IDS")
        '    ddlbranch.DataSource = obj.Getbranch(True)
        '    ddlbranch.DataBind()
        '    obj.Dispose()
        'End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    'Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad
        'Private Sub BindStatus()
        '    Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.status
        '    objmanu.WhereClause = " where parentid=45 "
        '    'ddlstatus.DataSource = objmanu.Getstatus(True)
        '    ddlstatus.DataSource = objmanu.Getallstatus(True)
        '    ddlstatus.DataBind()
        'End Sub
        'Private Overloads Sub BindCitLoc(ByVal ComandName As String)
        '    Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops
        '    'Try
        '    Objcit.WhereClause = lblsearch.Text

        '    If Not ComandName Is Nothing Then SortOrder = ComandName
        '    ' Toggle sort order
        '    If Not SortAscending Then
        '        Objcit.OrderBy = "Order by " & SortOrder & " desc "
        '        Image = IMAGE_DOWN
        '    Else
        '        Objcit.OrderBy = "Order by " & SortOrder
        '        Image = IMAGE_UP
        '    End If

        '    Dim GetArrya As ArrayList = Objcit.GetCitLocation(False)
        '    dgcitloc.DataSource = GetArrya
        '    dgcitloc.DataBind()
        '    ' Get and Sets the record count and page defenition
        '    Call PagePosition.PageInfo(dgcitloc.PageCount, dgcitloc.CurrentPageIndex, GetArrya.Count)
        '    Objcit.Dispose()
        '    'Catch ex As Exception
        '    '    Call TrapError(ex)
        '    'End Try
        'End Sub 'BindCitLoc

        ''********************************************************************
        ''dgdepartment_PageIndexChanged()  when user navigates the data
        ''********************************************************************
        'Private Sub dgcitloc_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcitloc.PageIndexChanged
        '    dgcitloc.CurrentPageIndex = e.NewPageIndex
        '    Call BindCitLoc(Nothing)
        'End Sub 'dgtm_PageIndexChanged

        'Private Sub dgcitloc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcitloc.ItemDataBound
        '    Dim cmddel As ImageButton
        '    Dim ibsort As ImageButton
        '    Dim hledit As HyperLink
        '    Dim hladd, hlaccess As HyperLink
        '    Dim citlocid As Integer
        '    Dim stname As String

        '    Select Case e.Item.ItemType
        '        Case ListItemType.Header
        '            If Not Image_Name Is Nothing Then
        '                ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
        '                ibsort.ImageUrl = ".." & Image
        '                ibsort.Visible = True
        '            End If
        '            hladd = CType(e.Item.FindControl("hladd"), HyperLink)
        '            hladd.ToolTip = ADD_RECORD
        '        Case ListItemType.Item
        '            cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
        '            cmddel.Attributes.Add("onclick", "return getconfirm();")
        '            citlocid = dgcitloc.DataKeys(e.Item.ItemIndex)
        '            hledit = CType(e.Item.FindControl("hledit"), HyperLink)
        '            hledit.ToolTip = EDIT_RECORD
        '            hledit.NavigateUrl = "editstops.aspx?flg=2&id=" & citlocid

        '            hlaccess = CType(e.Item.FindControl("hlaccess"), HyperLink)
        '            stname = CType(e.Item.FindControl("Label1"), Label).Text.Trim
        '            hlaccess.ToolTip = "Stop Accessories"
        '            hlaccess.NavigateUrl = "../StopDtlAccessories/StopDtlAccessoriesList.aspx?Stopid=" & citlocid & "&stopno=" & stname

        '        Case (ListItemType.AlternatingItem)
        '            cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
        '            cmddel.Attributes.Add("onclick", "return getconfirm();")
        '            citlocid = dgcitloc.DataKeys(e.Item.ItemIndex)
        '            hledit = CType(e.Item.FindControl("hledit"), HyperLink)
        '            hledit.ToolTip = EDIT_RECORD
        '            hledit.NavigateUrl = "editstops.aspx?flg=2&id=" & citlocid
        '            hlaccess = CType(e.Item.FindControl("hlaccess"), HyperLink)
        '            stname = CType(e.Item.FindControl("Label1"), Label).Text.Trim
        '            hlaccess.ToolTip = "Stop Accessories"
        '            hlaccess.NavigateUrl = "../StopDtlAccessories/StopDtlAccessoriesList.aspx?Stopid=" & citlocid & "&stopno=" & stname
        '    End Select
        'End Sub 'dgcitloc_ItemDataBound
        'Public Sub dgcitloc_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcitloc.DeleteCommand
        '    Dim stopid As Integer
        '    'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
        '    stopid = dgcitloc.DataKeys(e.Item.ItemIndex)
        '    Dim objcit As New BrinksArya.BusinessLogicLayer.Stops
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Dim ExceptionId As Integer
        '    Dim ErrMsg As String = ""
        '    Try

        '        objcit.stopid = stopid
        '        ExceptionId = objcit.Delete
        '        If ExceptionId < 0 Then
        '            ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
        '        Else
        '            Call BindCitLoc(Nothing) ' Binds the datagrid with remainig record
        '        End If
        '    Catch er As Exception
        '        Call TrapError(er)
        '    Finally
        '        objcit.Dispose()
        '        ObjCommon.Dispose()
        '        If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
        '    End Try
        'End Sub      'dgcitloc_DeleteCommand

        'Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        '    Dim imgbtn As ImageButton = CType(sender, ImageButton)
        '    Image_Name = imgbtn.CommandArgument
        '    Call BindCitLoc(imgbtn.CommandName)
        'End Sub

        ''*****************************************************************************************
        ''SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        ''*****************************************************************************************
        'Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
        '    Dim imgbtn As LinkButton = CType(sender, LinkButton)
        '    Image_Name = imgbtn.CommandArgument
        '    Call BindCitLoc(imgbtn.CommandName)
        'End Sub

        'Private Property SortOrder() As String
        '    Get
        '        Dim o As Object = ViewState("SortOrder")
        '        If o Is Nothing Then
        '            Return [String].Empty
        '        End If
        '        Return CStr(o)
        '    End Get
        '    Set(ByVal Value As String)
        '        If Value = SortOrder Then
        '            ' same as current sort file, toggle sort direction
        '            SortAscending = Not SortAscending
        '        End If
        '        ViewState("SortOrder") = Value
        '    End Set
        'End Property
        ''*********************************************************************
        ''
        '' SortAscending property is tracked in ViewState
        ''
        ''*********************************************************************
        'Private Property SortAscending() As Boolean
        '    Get
        '        Dim o As Object = ViewState("SortAscending")
        '        If o Is Nothing Then
        '            Return True
        '        End If
        '        Return CBool(o)
        '    End Get

        '    Set(ByVal Value As Boolean)
        '        ViewState("SortAscending") = Value
        '    End Set

        'End Property
        'Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        '    Dim strQuery As New StringBuilder
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Try
        '        dgcitloc.CurrentPageIndex = 0
        '        strQuery.Append(Session("BRANCH_IDS"))

        '        If Convert.ToInt32(ddlstatename.SelectedItem.Value) > 0 Then
        '            If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value)) Else strQuery.Append(" and stateid =" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value))
        '        End If

        '        If Convert.ToInt32(ddlcityname.SelectedItem.Value) > 0 Then
        '            If strQuery.Length = 0 Then strQuery.Append(" WHERE cityid=" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value)) Else strQuery.Append(" and cityid =" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value))
        '        End If

        '        If Convert.ToInt64(Me.ddlstatus.SelectedItem.Value) > 0 Then
        '            If strQuery.Length = 0 Then strQuery.Append(" WHERE statusid = " & ObjCommon.StringHandler(Me.ddlstatus.SelectedValue)) Else strQuery.Append(" and statusid=" & ObjCommon.StringHandler(Me.ddlstatus.SelectedValue))
        '        End If

        '        If ddlbranch.SelectedValue <> 0 Then
        '            If strQuery.Length = 0 Then
        '                strQuery.Append("where branchid = " & ddlbranch.SelectedValue)
        '            Else
        '                strQuery.Append("and branchid = " & ddlbranch.SelectedValue)
        '            End If
        '        End If

        '        If txtstopid.Text <> "" Then
        '            If strQuery.Length = 0 Then
        '                strQuery.Append("where stopname like '%" & txtstopid.Text & "%'")
        '            Else
        '                strQuery.Append("and stopname like '%" & txtstopid.Text & "%'")
        '            End If
        '        End If

        '        If txtstopname.Text <> "" Then
        '            If strQuery.Length = 0 Then
        '                strQuery.Append("where stopdesc like '%" & txtstopname.Text & "%'")
        '            Else
        '                strQuery.Append("and stopdesc like '%" & txtstopname.Text & "%'")
        '            End If
        '        End If

        '        If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")

        '        lblsearch.Text = strQuery.ToString
        '        ' Bind the data grid with filtered records
        '        Call BindCitLoc(Nothing)
        '    Catch er As Exception
        '        TrapError(er)
        '    Finally
        '        ObjCommon.Dispose()
        '    End Try
        'End Sub 'ibsearch_Click

        ''*****************************************************************************
        ''TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        ''*****************************************************************************
        'Private Overloads Sub TrapError(ByVal ex As System.Exception)
        '    Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        '    Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        '    Server.Transfer(ERROR_PAGE)
        '    traperror.Dispose()
        'End Sub
        'Private Overloads Sub TrapError(ByVal ex As String)
        '    Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        '    Session("Message") = traperror.TrapError(ex)
        '    Server.Transfer(ERROR_PAGE)
        '    traperror.Dispose()
        'End Sub
        'Sub bindstatename()
        '    Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
        '    ddlstatename.DataSource = Objstatename.Getstate(True)
        '    ddlstatename.DataBind()
        '    Objstatename.Dispose()
        'End Sub
        'Sub BindCitLocyname()
        '    Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
        '    ddlcityname.DataSource = Objcityname.Getcity(True)
        '    ddlcityname.DataBind()
        '    Objcityname.Dispose()
        'End Sub
        'Private Sub dgcitloc_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcitloc.ItemCreated
        '    If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
        '        e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
        '        e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
        '    End If
        '    If e.Item.ItemType = ListItemType.AlternatingItem Then
        '        e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
        '        e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
        '    End If
        'End Sub
#End Region

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Try
                If Page.IsPostBack = False Then
                    RetValue = GetPermission("stopsnew.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks Arya's  </font><font size=5 color=#ffffff face=impact><i>e</i></font><font size=5 color=#ffffff face=Impact>&nbsp;Routing</font>"
                            lblusername.Text = " " & Session("UserName")
                            athelp.HRef = "#"
                            athelp.HRef = "#"
                            atso.HRef = "..\..\..\Logout.aspx"
                            SortOrder = "order by billtocustomer"
                            Me.dgstop.CurrentPageIndex = 0
                            Me.dgstop.PagerStyle.Mode = PagerMode.NumericPages
                            Me.dgstop.PageSize = PAGE_SIZE
                            Me.dgstop.PagerStyle.HorizontalAlign = HorizontalAlign.Right

                            If Not Request.QueryString("StatusId") Is Nothing Then
                                If Request.QueryString("StatusId") = ConfigurationManager.AppSettings("StopTO") Then
                                    Me.lblsearch.Text = Session("BRANCH_IDS") & " and isapproved=0 and isrejected=0 and  ishandoverrequest=0 and statusid = " & ConfigurationManager.AppSettings("StopTO")
                                ElseIf Request.QueryString("StatusId") = ConfigurationManager.AppSettings("StopRejectTO") Then
                                    Me.lblsearch.Text = Session("BRANCH_IDS") & " and isapproved=0 and isrejected=1 and  statusid = " & ConfigurationManager.AppSettings("StopRejectTO")
                                ElseIf Request.QueryString("StatusId") = ConfigurationManager.AppSettings("StopActive") Then
                                    Me.lblsearch.Text = Session("BRANCH_IDS") & " and  (statusid = " & ConfigurationManager.AppSettings("StopActive") & " or (statusid=" & ConfigurationManager.AppSettings("StopTO") & " and isapproved=1)) "
                                ElseIf Request.QueryString("StatusId") = ConfigurationManager.AppSettings("StopHOrequest") Then
                                    Me.lblsearch.Text = Session("BRANCH_IDS") & " and (statusid = " & ConfigurationManager.AppSettings("StopHOrequest") & " or (statusid=" & ConfigurationManager.AppSettings("StopActive") & " and ishandoverrequest=1)) "
                                ElseIf Request.QueryString("StatusId") = ConfigurationManager.AppSettings("StopHO") Then
                                    Me.lblsearch.Text = Session("BRANCH_IDS") & " and isapproved=1 and ishandoverrequest=1 and isrejected=0 and statusid in (" & ConfigurationManager.AppSettings("StopHOrequest") & "," & ConfigurationManager.AppSettings("StopActive") & ")"
                                ElseIf Request.QueryString("StatusId") = ConfigurationManager.AppSettings("StopRejectHO") Then
                                    Me.lblsearch.Text = Session("BRANCH_IDS") & " and isapproved=0 and ishandoverrequest=1 and isrejected=1 and statusid in (" & ConfigurationManager.AppSettings("StopRejectHO") & "," & ConfigurationManager.AppSettings("StopActive") & ")"
                                End If
                                'Me.lblsearch.Text = Session("BRANCH_IDS") & " and statusid=" & Request.QueryString("StatusId")
                            Else
                                Me.lblsearch.Text = " where statusid = -1"
                            End If

                            Call bindBranch()
                            Call BindCity()
                            Call bindstate()
                            Call BindStatus()
                            Call BindBillingCust()
                            Call BindCustomer(-1, -1)
                            Call BindStop("takeoverdate")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Public Function GetDate(ByVal dt As String) As String
            Dim obj As New BrinksArya.BusinessLogicLayer.Common
            Dim ret As String
            If dt = "1/1/1900" Then
                ret = Nothing
            Else
                ret = obj.getBritishFormatDate(dt)
            End If
            obj.Dispose()
            Return ret
        End Function
        Sub BindBillingCust()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'objbillingcust.WhereClause = " where branchid=" & branchid
            ddlbillingcust.DataSource = objbillingcust.GetCitCustomer(True)
            ddlbillingcust.DataBind()
            objbillingcust.Dispose()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid

            ddlcitcustomer.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
            ddlcitcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Sub BindCity()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
        End Sub
        Sub bindstate()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            ddlstatename.DataSource = Objstatename.Getstate(True)
            ddlstatename.DataBind()
            Objstatename.Dispose()
        End Sub
        Private Sub BindStatus()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.status
            objmanu.WhereClause = " where parentid=45 "
            'ddlstatus.DataSource = objmanu.Getstatus(True)
            ddlstatus.DataSource = objmanu.Getallstatus(True)
            ddlstatus.DataBind()
        End Sub
        Private Sub bindBranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            obj.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub

        Private Overloads Sub BindStop(ByVal ComandName As String)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops
            'Try
            Objcit.WhereClause = lblsearch.Text


            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objcit.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objcit.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            'Else
            'Objcit.OrderBy = " Order by takeoverdate desc"
            'End If

            Dim GetArrya As ArrayList = Objcit.GetCitLocation(False)
            dgstop.DataSource = GetArrya
            dgstop.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgstop.PageCount, dgstop.CurrentPageIndex, GetArrya.Count)
            Objcit.Dispose()
            'Catch ex As Exception
            '    Call TrapError(ex)
            'End Try
        End Sub 'Bind DG Stop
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

#Region "Old Code"
        'Private Sub BindBranch()
        '    Dim branchid As New DataColumn("branchid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(branchid)
        '    dt.Columns.Add(branchname)
        '    dr = dt.NewRow()
        '    dr("branchid") = 0
        '    dr("branchname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("branchid") = 1
        '    dr1("branchname") = "Mumbai"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("branchid") = 2
        '    dr2("branchname") = "Ahmedabad"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlbranch.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlbranch.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindBillingCustomer()
        '    Dim billtocustomerid As New DataColumn("billtocustomerid", System.Type.GetType("System.Int32"))
        '    Dim billtocustomer As New DataColumn("billtocustomer", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(billtocustomerid)
        '    dt.Columns.Add(billtocustomer)
        '    dr = dt.NewRow()
        '    dr("billtocustomerid") = 0
        '    dr("billtocustomer") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("billtocustomerid") = 1
        '    dr1("billtocustomer") = "Shopper Stop"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("billtocustomerid") = 2
        '    dr2("billtocustomer") = "Big Bazar"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlbillingcust.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlbillingcust.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindCustomer()
        '    Dim customerid As New DataColumn("customerid", System.Type.GetType("System.Int32"))
        '    Dim customername As New DataColumn("customername", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(customerid)
        '    dt.Columns.Add(customername)
        '    dr = dt.NewRow()
        '    dr("customerid") = 0
        '    dr("customername") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("customerid") = 1
        '    dr1("customername") = "ICICI BANK"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("customerid") = 2
        '    dr2("customername") = "HDFC BANK"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlcitcustomer.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlcitcustomer.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindCity()
        '    Dim cityid As New DataColumn("cityid", System.Type.GetType("System.Int32"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(cityid)
        '    dt.Columns.Add(cityname)
        '    dr = dt.NewRow()
        '    dr("cityid") = 0
        '    dr("cityname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("cityid") = 1
        '    dr1("cityname") = "Andheri"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("cityid") = 2
        '    dr2("cityname") = "Maninagar"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlcityname.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlcityname.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindState()
        '    Dim stateid As New DataColumn("stateid", System.Type.GetType("System.Int32"))
        '    Dim statename As New DataColumn("statename", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stateid)
        '    dt.Columns.Add(statename)
        '    dr = dt.NewRow()
        '    dr("stateid") = 0
        '    dr("statename") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stateid") = 1
        '    dr1("statename") = "Maharashtra"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stateid") = 2
        '    dr2("statename") = "Gujrat"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatename.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatename.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindStatus()
        '    Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int32"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(statusid)
        '    dt.Columns.Add(statusname)
        '    dr = dt.NewRow()
        '    dr("statusid") = 0
        '    dr("statusname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("statusid") = 1
        '    dr1("statusname") = "ACTIVE"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("statusid") = 2
        '    dr2("statusname") = "TO"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatus.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatus.DataBind()
        '    ds.Dispose()
        'End Sub

        'Private Sub BindDG()
        '    Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim stopname As New DataColumn("stopname", System.Type.GetType("System.String"))
        '    Dim stopdesc As New DataColumn("stopdesc", System.Type.GetType("System.String"))
        '    Dim locationname As New DataColumn("locationname", System.Type.GetType("System.String"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stopid)
        '    dt.Columns.Add(branchname)
        '    dt.Columns.Add(stopname)
        '    dt.Columns.Add(stopdesc)
        '    dt.Columns.Add(locationname)
        '    dt.Columns.Add(cityname)
        '    dt.Columns.Add(statusname)
        '    dr = dt.NewRow()
        '    dr("stopid") = 0
        '    dr("branchname") = "Mumbai"
        '    dr("stopname") = "CIT0001"
        '    dr("stopdesc") = "MUMBAI-CIT0001"
        '    dr("locationname") = "J.B.Nager"
        '    dr("cityname") = "Andheri"
        '    dr("statusname") = "Active"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stopid") = 1
        '    dr1("branchname") = "Ahmedabad"
        '    dr1("stopname") = "CIT0002"
        '    dr1("stopdesc") = "AHMEDABAD-CIT0002"
        '    dr1("locationname") = "Kamla Nagar"
        '    dr1("cityname") = "Gandhi Nagar"
        '    dr1("statusname") = "TO"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stopid") = 2
        '    dr2("branchname") = "Chennai"
        '    dr2("stopname") = "CIT0003"
        '    dr2("stopdesc") = "CHENNAI-CIT0003"
        '    dr2("locationname") = "JCT"
        '    dr2("cityname") = "Kodur"
        '    dr2("statusname") = "HO"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.dgcitloc.DataSource = ds.Tables(0).DefaultView
        '    Me.dgcitloc.DataBind()
        '    ds.Dispose()
        'End Sub
#End Region

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStop(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStop(imgbtn.CommandName)
        End Sub

        'Protected Sub dgcitloc_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgstop.ItemCreated
        '    Select Case e.Item.ItemType
        '        Case ListItemType.Header
        '            Dim imgapproveTOmul As ImageButton = CType(e.Item.FindControl("imgapproveTOmul"), ImageButton)
        '            AddHandler imgapproveTOmul.Click, AddressOf ImageClickEventHandler
        '    End Select
        'End Sub
        'Protected Sub ImageClickEventHandler(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        '    Dim str As String = Nothing
        '    For Each itm As DataGridItem In Me.dgstop.Items
        '        Select Case itm.ItemType
        '            Case ListItemType.Item
        '                Dim chk As CheckBox
        '                chk = CType(itm.FindControl("chk"), CheckBox)
        '                'chk.Checked = True
        '                If chk.Checked = True Then
        '                    str = str & "," & Me.dgstop.DataKeys(itm.ItemIndex).ToString()
        '                End If
        '            Case ListItemType.AlternatingItem
        '                Dim chk As CheckBox
        '                chk = CType(itm.FindControl("chk"), CheckBox)
        '                'chk.Checked = True
        '                If chk.Checked = True Then
        '                    str = str & "," & Me.dgstop.DataKeys(itm.ItemIndex).ToString()
        '                End If
        '        End Select
        '    Next
        '    Dim jscript As String
        '    'jscript = "<script language=JavaScript>window.open(""approveTO.aspx?"",'','top=175,left=170,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=750,height=450;')<" & "/" & "script>"
        '    jscript = "<script language=JavaScript>window.open(""approveTO.aspx?" & str & """,'','top=175,left=170,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=no,resizable=no,copyhistory=1,width=750,height=450;')<" & "/" & "script>"
        '    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        'End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                Me.dgstop.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))

                If Convert.ToInt32(ddlstatename.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value)) Else strQuery.Append(" and stateid =" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlbillingcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcitcustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcityname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cityid=" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value)) Else strQuery.Append(" and cityid =" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value))
                End If

                If Convert.ToInt64(Me.ddlstatus.SelectedItem.Value) > 0 Then

                    If Me.ddlstatus.SelectedValue = ConfigurationManager.AppSettings("StopTO") Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE isapproved=0 and isrejected=0 and  ishandoverrequest=0 and statusid = " & ConfigurationManager.AppSettings("StopTO")) Else strQuery.Append(" and isapproved=0 and isrejected=0 and  ishandoverrequest=0 and statusid = " & ConfigurationManager.AppSettings("StopTO"))
                    ElseIf Me.ddlstatus.SelectedValue = ConfigurationManager.AppSettings("StopRejectTO") Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE isapproved=0 and isrejected=1 and  statusid = " & ConfigurationManager.AppSettings("StopRejectTO")) Else strQuery.Append(" and isapproved=0 and isrejected=1 and statusid = " & ConfigurationManager.AppSettings("StopRejectTO"))
                    ElseIf Me.ddlstatus.SelectedValue = ConfigurationManager.AppSettings("StopActive") Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE (statusid = " & ConfigurationManager.AppSettings("StopActive") & " or (statusid=" & ConfigurationManager.AppSettings("StopTO") & " and isapproved=1)) ") Else strQuery.Append(" and (statusid = " & ConfigurationManager.AppSettings("StopActive") & " or (statusid=" & ConfigurationManager.AppSettings("StopTO") & " and isapproved=1)) ")
                    ElseIf Me.ddlstatus.SelectedValue = ConfigurationManager.AppSettings("StopHOrequest") Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE (statusid = " & ConfigurationManager.AppSettings("StopHOrequest") & " or (statusid=" & ConfigurationManager.AppSettings("StopActive") & " and ishandoverrequest=1)) ") Else strQuery.Append(" and (statusid = " & ConfigurationManager.AppSettings("StopHOrequest") & " or (statusid=" & ConfigurationManager.AppSettings("StopHOrequest") & " and ishandoverrequest=1)) ")
                    ElseIf Me.ddlstatus.SelectedValue = ConfigurationManager.AppSettings("StopHO") Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE isapproved=1 and ishandoverrequest=1 and isrejected=0 and statusid in (" & ConfigurationManager.AppSettings("StopHOrequest") & "," & ConfigurationManager.AppSettings("StopActive") & "," & ConfigurationManager.AppSettings("StopHO") & ")") Else strQuery.Append(" and isapproved=1 and ishandoverrequest=1 and isrejected=0 and statusid in (" & ConfigurationManager.AppSettings("StopHOrequest") & "," & ConfigurationManager.AppSettings("StopActive") & "," & ConfigurationManager.AppSettings("StopHO") & ")")
                    ElseIf Me.ddlstatus.SelectedValue = ConfigurationManager.AppSettings("StopRejectHO") Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE isapproved=0 and ishandoverrequest=1 and isrejected=1 and statusid in (" & ConfigurationManager.AppSettings("StopRejectHO") & "," & ConfigurationManager.AppSettings("StopActive") & ")") Else strQuery.Append(" and isapproved=0 and ishandoverrequest=1 and isrejected=1 and statusid in (" & ConfigurationManager.AppSettings("StopRejectHO") & "," & ConfigurationManager.AppSettings("StopActive") & ")")
                    End If



                    'statusid = Me.ddlstatus.SelectedValue
                    'If strQuery.Length = 0 Then strQuery.Append(" WHERE statusid = " & statusid) Else strQuery.Append(" and statusid = " & statusid)
                End If

                If ddlbranch.SelectedValue <> 0 Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where branchid = " & ddlbranch.SelectedValue)
                    Else
                        strQuery.Append("and branchid = " & ddlbranch.SelectedValue)
                    End If
                End If

                If txtstopid.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where stopname like '%" & txtstopid.Text & "%'")
                    Else
                        strQuery.Append("and stopname like '%" & txtstopid.Text & "%'")
                    End If
                End If

                If txtstopname.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where stopdesc like '%" & txtstopname.Text & "%'")
                    Else
                        strQuery.Append("and stopdesc like '%" & txtstopname.Text & "%'")
                    End If
                End If
                If txtaccno.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where accountno like '%" & txtaccno.Text & "%'")
                    Else
                        strQuery.Append("and accountno like '%" & txtaccno.Text & "%'")
                    End If
                End If
                If txthrcode.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where hierarchycode like '%" & txthrcode.Text & "%'")
                    Else
                        strQuery.Append("and hierarchycode like '%" & txthrcode.Text & "%'")
                    End If
                End If
                If txtcustcode.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where customerunid like '%" & txtcustcode.Text & "%'")
                    Else
                        strQuery.Append("and customerunid like '%" & txtcustcode.Text & "%'")
                    End If
                End If

                'If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindStop(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(DEL_ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Function GetStopStatus(ByVal stopid As Integer, ByVal Statusid As Integer, ByVal isRejected As Integer, ByVal isHandOverRequest As Integer, ByVal isApproved As Integer) As Integer
            Dim Val As Integer
            Dim sql As String = "select count(1) as cnt from t_stop where ishandoverrequest=" & isHandOverRequest & " and isapproved=" & isApproved & " and statusid= " & Statusid & "  and stopid= " & stopid & " and isrejected=" & isRejected
            Val = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            Return Val
        End Function
        Protected Sub dgstop_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgstop.ItemCommand
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
            Dim RetVal As Integer
            'Dim EditStatus As Boolean = False
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim lblstatusid, lblisapproved, lblisrejected, lblishandoverrequest, lblHOdate As Label
            Try

                Select Case e.CommandName
                    'Case "Edit"
                    '    EditStatus = True
                    '    obj.Dispose()
                    '    ObjCommon.Dispose()
                    '    Dim stopid As Integer = Me.dgstop.DataKeys(e.Item.ItemIndex)
                    '    Dim statusid As Integer = CType(e.Item.FindControl("lblstatusid"), Label).Text
                    '    Dim isapproved As Integer = IIf(CType(e.Item.FindControl("lblisapproved"), Label).Text = "True", 1, 0)
                    '    Dim isrejected As Integer = IIf(CType(e.Item.FindControl("lblisrejected"), Label).Text = "True", 1, 0)
                    '    Dim ishandoverrequest As Integer = IIf(CType(e.Item.FindControl("lblishandoverrequest"), Label).Text = "True", 1, 0)
                    '    If GetStopStatus(stopid, statusid, isrejected, ishandoverrequest, isapproved) >= 1 Then
                    '        Server.Transfer("editstops.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex))
                    '        'Server.Transfer("editstops.aspx")
                    '    Else
                    '        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("You cannot edit stop because stop status is changed."))
                    '    End If

                    Case "ApproveTO"
                        obj.stopid = Me.dgstop.DataKeys(e.Item.ItemIndex)
                        obj.NewStatusID = ConfigurationManager.AppSettings("StopActive")
                        obj.statusid = ConfigurationManager.AppSettings("StopTO")
                        obj.TOapprovedby = Session("userid")
                        RetVal = obj.ApproveTO()

                        Dim script As ClientScriptManager = Page.ClientScript

                        'If Not script.IsClientScriptBlockRegistered(Me.GetType, "SubmitScript") Then
                        '    If RetVal = 0 Then
                        '        'script.RegisterOnSubmitStatement(Me.GetType, "SubmitScript", JavaScriptAlert("Stop Has Been Successfully Hand Over Approved."))
                        '        script.RegisterClientScriptBlock(Me.GetType, "SubmitScript", JavaScriptAlert("Stop Has Been Successfully Hand Over Approved."))
                        '    End If
                        'End If

                        If RetVal = 0 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Stop Has Been Successfully Taken Over Approved."))
                        ElseIf RetVal = -1 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("You cannot Approve Taken Over Stop. Stop status is changed."))
                        ElseIf RetVal = -2 Or RetVal = -3 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Please Contact System Administrator."))
                        End If

                    Case "RollBack"

                        lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                        lblisapproved = CType(e.Item.FindControl("lblisapproved"), Label)
                        lblisrejected = CType(e.Item.FindControl("lblisrejected"), Label)
                        lblishandoverrequest = CType(e.Item.FindControl("lblishandoverrequest"), Label)
                        lblHOdate = CType(e.Item.FindControl("lblHOdate"), Label)

                        If (lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectTO") Or lblstatusid.Text = ConfigurationManager.AppSettings("StopTO")) And lblisrejected.Text = "True" And lblisapproved.Text = "False" And lblishandoverrequest.Text = "False" Then
                            obj.statusid = lblstatusid.Text
                            obj.NewStatusID = ConfigurationManager.AppSettings("StopTO")
                            obj.ModifiedBy = Session("userid")
                            obj.isApproved = 0
                            obj.isRejected = 0
                            obj.isHandOverRequest = 0
                            obj.HOdate = Nothing
                            obj.RollbackStatus = "TOrejected"
                        ElseIf (lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectHO") Or lblstatusid.Text = ConfigurationManager.AppSettings("StopActive")) And lblisrejected.Text = "True" And lblisapproved.Text = "False" And lblishandoverrequest.Text = "True" Then
                            If lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") Then
                                obj.NewStatusID = ConfigurationManager.AppSettings("StopActive")
                            Else
                                obj.NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                            End If
                            obj.ModifiedBy = Session("userid")
                            obj.statusid = lblstatusid.Text
                            obj.isApproved = 0
                            obj.isRejected = 0
                            obj.isHandOverRequest = 1
                            obj.HOdate = IIf(lblHOdate.Text Is Nothing, Nothing, ObjCommon.GetUSFormatDate(lblHOdate.Text))
                            obj.RollbackStatus = "HOrejected"
                        ElseIf (lblstatusid.Text = ConfigurationManager.AppSettings("StopHO") Or lblstatusid.Text = ConfigurationManager.AppSettings("StopActive")) And lblisrejected.Text = "False" And lblisapproved.Text = "True" And lblishandoverrequest.Text = "True" Then
                            obj.NewStatusID = ConfigurationManager.AppSettings("StopActive")
                            obj.ModifiedBy = Session("userid")
                            obj.statusid = lblstatusid.Text
                            obj.isApproved = 1
                            obj.isRejected = 0
                            obj.isHandOverRequest = 0
                            obj.HOdate = Nothing
                            obj.RollbackStatus = "HOapproved"
                        ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") And lblishandoverrequest.Text = "True" And lblisapproved.Text = "False" And lblisrejected.Text = "False" Then
                            obj.NewStatusID = ConfigurationManager.AppSettings("StopActive")
                            obj.ModifiedBy = Session("userid")
                            obj.statusid = lblstatusid.Text
                            obj.isApproved = 1
                            obj.isRejected = 0
                            obj.isHandOverRequest = 0
                            obj.HOdate = Nothing
                            obj.RollbackStatus = "HOrequest"
                        ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopHOrequest") Then
                            obj.NewStatusID = ConfigurationManager.AppSettings("StopActive")
                            obj.ModifiedBy = Session("userid")
                            obj.statusid = lblstatusid.Text
                            obj.isApproved = 1
                            obj.isRejected = 0
                            obj.isHandOverRequest = 0
                            obj.HOdate = Nothing
                            obj.RollbackStatus = "HOrequest"
                        End If

                        'If lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectTO") Then
                        '    obj.statusid = ConfigurationManager.AppSettings("StopRejectTO")
                        '    obj.NewStatusID = ConfigurationManager.AppSettings("StopTO")
                        '    obj.ModifiedBy = Session("userid")
                        'ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectHO") Then
                        '    obj.statusid = ConfigurationManager.AppSettings("StopRejectHO")
                        '    obj.NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                        '    obj.ModifiedBy = Session("userid")
                        'ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopHO") Then
                        '    obj.statusid = ConfigurationManager.AppSettings("StopHO")
                        '    obj.NewStatusID = ConfigurationManager.AppSettings("StopActive")
                        '    obj.ModifiedBy = Session("userid")
                        'End If
                        obj.stopid = Me.dgstop.DataKeys(e.Item.ItemIndex)
                        RetVal = obj.RollBackStop()
                        If RetVal = 0 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Stop Has Been Successfully Rollback."))
                        ElseIf RetVal = -1 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("You cannot Rollback Stop. Stop status is changed."))
                        ElseIf RetVal = -2 Or RetVal = -3 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Please Contact System Administrator."))
                        End If

                    Case "ApproveHO"

                        lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                        obj.stopid = Me.dgstop.DataKeys(e.Item.ItemIndex)
                        obj.NewStatusID = ConfigurationManager.AppSettings("StopHO")
                        obj.statusid = lblstatusid.Text
                        obj.StatusActive = ConfigurationManager.AppSettings("StopActive")
                        obj.HOapprovedby = Session("userid")
                        RetVal = obj.ApproveHO()




                        If RetVal = 0 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Stop Has Been Successfully Hand Over Approved."))
                        ElseIf RetVal = -1 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("You cannot Approve Hand Over Stop. Stop status is changed."))
                        ElseIf RetVal = -2 Or RetVal = -3 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Please Contact System Administrator."))
                        ElseIf RetVal = -4 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Stop used in dailyrun after handover date."))
                        ElseIf RetVal = -5 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Hand over date should not be less than Taken over date."))
                        ElseIf RetVal = -6 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Stop data entry still not completed."))

                        End If

                    Case "Delete"
                        lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                        obj.statusid = lblstatusid.Text
                        obj.stopid = Me.dgstop.DataKeys(e.Item.ItemIndex)
                        obj.ModifiedBy = Session("UserId")
                        RetVal = obj.Delete
                        If RetVal = 0 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Stop Has Been Successfully deleted."))
                        ElseIf RetVal = -2 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Please Contact System Administrator."))
                        ElseIf RetVal = -1 Then
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("Stop cannot be deleted because stop status is changed."))
                        End If
                End Select



            Catch exsql As System.Data.SqlClient.SqlException
                Dim err As Integer = exsql.ErrorCode
                If exsql.ErrorCode = -2146232060 Then
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", JavaScriptAlert("You cannot delete this stop because this stop information been added into CDP or Route"))
                Else
                    Call TrapError(exsql)
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                'If EditStatus = False Then
                Call BindStop(Nothing)
                ObjCommon.UpdateStopXml()
                obj.Dispose()
                ObjCommon.Dispose()
                'End If
            End Try
        End Sub
        Private Function JavaScriptAlert(ByVal Msg As String) As String
            Dim jscript As String
            jscript = "<script language=JavaScript>alert('" & Msg & "')<" & "/" & "script>"
            Return jscript
        End Function
        Private Function GetBooleanVal(ByVal Str As String) As Integer
            Dim retval As Integer = Nothing
            If Str = "False" Then
                retval = 0
            ElseIf Str = "True" Then
                retval = 1
            End If
            Return retval
        End Function
        'Private Function GetApproveTOStatus(ByVal stopid As Integer) As Integer
        '    Dim sql As String = "select count(1) from t_stopdetail where statusid=48 and stopid=" & stopid
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
        'End Function

        Protected Sub dgstop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgstop.ItemDataBound
            'Dim imgaddHO, imgrejectHO, imgrejectTO, imgapproveTO, imgapproveHO, imgrollback As ImageButton
            'Dim lblstatusid As Label
            Dim ibsort, imgdetail, imgaddHO, imgrejectTO, imgrejectHO, cmddel, imgeditHO, imgrollback, imgapproveHO, imgapproveTO, imgapproveTOmul, imgapproveHOmul, imgrejectTOmul, imgrejectHOmul, imgaddHOmul As ImageButton
            Dim hladd, hledit As HyperLink
            Dim lblisapproved, lblisrejected, lblishandoverrequest, lblstatusid, lblstatusname As Label
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    imgaddHOmul = CType(e.Item.FindControl("imgaddHOmul"), ImageButton)
                    imgapproveHOmul = CType(e.Item.FindControl("imgapproveHOmul"), ImageButton)
                    imgapproveTOmul = CType(e.Item.FindControl("imgapproveTOmul"), ImageButton)
                    imgrejectHOmul = CType(e.Item.FindControl("imgrejectHOmul"), ImageButton)
                    imgrejectTOmul = CType(e.Item.FindControl("imgrejectTOmul"), ImageButton)
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    imgaddHOmul.Visible = Session("IsStopHandOverAddAllowed")
                    imgapproveHOmul.Visible = Session("IsStopHandOverApproveAllowed")
                    imgapproveTOmul.Visible = Session("IsStopTakeOverApproveAllowed")
                    imgrejectHOmul.Visible = Session("IsStopHandOverRejectAllowed")
                    imgrejectTOmul.Visible = Session("IsStopTakeOverRejectAllowed")
                    hladd.Visible = Session("IsAddAllowed")

                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    imgaddHO = CType(e.Item.FindControl("imgaddHO"), ImageButton)
                    imgeditHO = CType(e.Item.FindControl("imgeditHO"), ImageButton)
                    imgrejectTO = CType(e.Item.FindControl("imgrejectTO"), ImageButton)
                    imgrejectHO = CType(e.Item.FindControl("imgrejectHO"), ImageButton)
                    lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                    lblstatusname = CType(e.Item.FindControl("lblstatusname"), Label)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    imgapproveTO = CType(e.Item.FindControl("imgapproveTO"), ImageButton)
                    imgapproveHO = CType(e.Item.FindControl("imgapproveHO"), ImageButton)
                    imgrollback = CType(e.Item.FindControl("imgrollback"), ImageButton)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'CType(e.Item.FindControl("hledit"), HyperLink).NavigateUrl = "editstops.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&ia=" & GetBooleanVal(lblisapproved.Text) & "&ir=" & GetBooleanVal(lblisrejected.Text) & "&ihr=" & GetBooleanVal(lblishandoverrequest.Text) & "&statusid=" & lblstatusid.Text
                    CType(e.Item.FindControl("hledit"), HyperLink).NavigateUrl = "editstops.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex)
                    'ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                    lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                    lblisapproved = CType(e.Item.FindControl("lblisapproved"), Label)
                    lblisrejected = CType(e.Item.FindControl("lblisrejected"), Label)
                    lblishandoverrequest = CType(e.Item.FindControl("lblishandoverrequest"), Label)
                    imgdetail = CType(e.Item.FindControl("imgdetail"), ImageButton)
                    imgdetail.Attributes.Add("Onclick", "return OpenWindow2('stopinfo.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                    cmddel.Attributes.Add("onclick", "return getconfirm('Do You want to delete this record?');")
                    imgapproveTO.Attributes.Add("onclick", "return getconfirm('Do You want to approve this record?');")
                    imgapproveHO.Attributes.Add("onclick", "return getconfirm('Do You want to approve this record?');")
                    imgrollback.Attributes.Add("onclick", "return getconfirm('Do You want to rollback this record?');")

                    cmddel.Visible = Session("IsDeleteAllowed")
                    hledit.Visible = Session("IsEditAllowed")
                    'ibedit.Visible = Session("IsEditAllowed")


                    If lblstatusid.Text = ConfigurationManager.AppSettings("StopTO") And lblisapproved.Text = "False" And lblisrejected.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectHO.Visible = False
                        imgrejectTO.Visible = Session("IsStopTakeOverRejectAllowed")
                        imgapproveTO.Visible = Session("IsStopTakeOverApproveAllowed")
                        imgapproveHO.Visible = False
                        imgrollback.Visible = False
                        imgrejectTO.Attributes.Add("OnClick", "return OpenWindow('RejectTO.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                        hledit.Visible = Session("IsEditAllowed")
                        cmddel.Visible = Session("IsDeleteAllowed")
                        lblstatusname.Text = "TakenOver"
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectTO") And lblisapproved.Text = "False" And lblisrejected.Text = "True" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveTO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        lblstatusname.Text = "TakenOver - Reject"
                        hledit.Visible = Session("IsEditAllowed")
                        cmddel.Visible = Session("IsDeleteAllowed")
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopHOrequest") Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = Session("IsEditAllowed")
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = Session("IsStopHandOverRejectAllowed")
                        imgapproveTO.Visible = False
                        imgapproveHO.Visible = Session("IsStopHandOverApproveAllowed")
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        lblstatusname.Text = "HandOver Request"
                        hledit.Visible = False
                        imgeditHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        imgrejectHO.Attributes.Add("OnClick", "return OpenWindow('RejectHO.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                        cmddel.Visible = False
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") And lblishandoverrequest.Text = "True" And lblisapproved.Text = "False" And lblisrejected.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = Session("IsEditAllowed")
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = Session("IsStopHandOverRejectAllowed")
                        imgapproveTO.Visible = False
                        imgapproveHO.Visible = Session("IsStopHandOverApproveAllowed")
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        lblstatusname.Text = "HandOver Request"
                        hledit.Visible = False
                        imgrejectHO.Attributes.Add("OnClick", "return OpenWindow('RejectHO.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                        imgeditHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        cmddel.Visible = False
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") And lblishandoverrequest.Text = "False" And lblisapproved.Text = "True" Then
                        imgaddHO.Visible = Session("IsStopHandOverAddAllowed")
                        imgrejectHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = False
                        imgapproveTO.Visible = False
                        hledit.Visible = Session("IsEditAllowed")
                        imgaddHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=1&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        cmddel.Visible = False
                        lblstatusname.Text = "Active"
                    ElseIf (lblstatusid.Text = ConfigurationManager.AppSettings("StopTO") And lblisapproved.Text = "True" And lblisrejected.Text = "False" And lblishandoverrequest.Text = "False") Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectHO.Visible = False
                        imgrejectTO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = False
                        imgapproveTO.Visible = False
                        hledit.Visible = Session("IsEditAllowed")
                        cmddel.Visible = False
                        lblstatusname.Text = "Active In Future"
                    ElseIf (lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectHO") Or lblstatusid.Text = ConfigurationManager.AppSettings("StopActive")) And lblishandoverrequest.Text = "True" And lblisapproved.Text = "False" And lblisrejected.Text = "True" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = Session("IsEditAllowed")
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        imgapproveTO.Visible = False
                        lblstatusname.Text = "HandOver - Reject"
                        imgeditHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        hledit.Visible = False
                        cmddel.Visible = False
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopHO") And lblishandoverrequest.Text = "True" And lblisapproved.Text = "True" And lblisrejected.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        imgapproveTO.Visible = False
                        lblstatusname.Text = "Handed Over"
                        hledit.Visible = False
                        cmddel.Visible = False
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") And lblishandoverrequest.Text = "True" And lblisapproved.Text = "True" And lblisrejected.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        imgapproveTO.Visible = False
                        hledit.Visible = False
                        cmddel.Visible = False
                        lblstatusname.Text = "Handed Over In Future"
                    End If
                Case ListItemType.AlternatingItem
                    imgaddHO = CType(e.Item.FindControl("imgaddHO"), ImageButton)
                    imgeditHO = CType(e.Item.FindControl("imgeditHO"), ImageButton)
                    imgrejectTO = CType(e.Item.FindControl("imgrejectTO"), ImageButton)
                    imgrejectHO = CType(e.Item.FindControl("imgrejectHO"), ImageButton)
                    lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                    lblstatusname = CType(e.Item.FindControl("lblstatusname"), Label)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    imgapproveTO = CType(e.Item.FindControl("imgapproveTO"), ImageButton)
                    imgapproveHO = CType(e.Item.FindControl("imgapproveHO"), ImageButton)
                    imgrollback = CType(e.Item.FindControl("imgrollback"), ImageButton)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'CType(e.Item.FindControl("hledit"), HyperLink).NavigateUrl = "editstops.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&ia=" & GetBooleanVal(lblisapproved.Text) & "&ir=" & GetBooleanVal(lblisrejected.Text) & "&ihr=" & GetBooleanVal(lblishandoverrequest.Text) & "&statusid=" & lblstatusid.Text
                    CType(e.Item.FindControl("hledit"), HyperLink).NavigateUrl = "editstops.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex)
                    'ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                    lblisapproved = CType(e.Item.FindControl("lblisapproved"), Label)
                    lblisrejected = CType(e.Item.FindControl("lblisrejected"), Label)
                    lblishandoverrequest = CType(e.Item.FindControl("lblishandoverrequest"), Label)
                    imgdetail = CType(e.Item.FindControl("imgdetail"), ImageButton)
                    imgdetail.Attributes.Add("Onclick", "return OpenWindow2('stopinfo.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                    imgapproveTO.Attributes.Add("onclick", "return getconfirm('Do You want to approve this record?');")
                    imgapproveHO.Attributes.Add("onclick", "return getconfirm('Do You want to approve this record?');")
                    imgrollback.Attributes.Add("onclick", "return getconfirm('Do You want to rollback this record?');")
                    cmddel.Attributes.Add("onclick", "return getconfirm('Do You want to delete this record?');")


                    cmddel.Visible = Session("IsDeleteAllowed")
                    hledit.Visible = Session("IsEditAllowed")

                    If lblstatusid.Text = ConfigurationManager.AppSettings("StopTO") And lblisapproved.Text = "False" And lblisrejected.Text = "False" And lblishandoverrequest.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = Session("IsStopTakeOverRejectAllowed")
                        imgrejectHO.Visible = False
                        imgapproveTO.Visible = Session("IsStopTakeOverApproveAllowed")
                        imgapproveHO.Visible = False
                        imgrollback.Visible = False
                        imgrejectTO.Attributes.Add("OnClick", "return OpenWindow('RejectTO.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                        hledit.Visible = Session("IsEditAllowed")
                        cmddel.Visible = Session("IsDeleteAllowed")
                        lblstatusname.Text = "TakenOver"
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectTO") And lblisapproved.Text = "False" And lblisrejected.Text = "True" And lblishandoverrequest.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveTO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        hledit.Visible = Session("IsEditAllowed")
                        cmddel.Visible = Session("IsDeleteAllowed")
                        lblstatusname.Text = "TakeOver - Reject"
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopHOrequest") Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = Session("IsEditAllowed")
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = Session("IsStopHandOverRejectAllowed")
                        imgapproveTO.Visible = False
                        imgapproveHO.Visible = Session("IsStopHandOverApproveAllowed")
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        imgrejectHO.Attributes.Add("OnClick", "return OpenWindow('RejectHO.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                        imgeditHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        hledit.Visible = False
                        cmddel.Visible = False
                        lblstatusname.Text = "HandOver Request"
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") And lblishandoverrequest.Text = "True" And lblisapproved.Text = "False" And lblisrejected.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = Session("IsEditAllowed")
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = Session("IsStopHandOverRejectAllowed")
                        imgapproveTO.Visible = False
                        imgapproveHO.Visible = Session("IsStopHandOverApproveAllowed")
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        hledit.Visible = False
                        imgrejectHO.Attributes.Add("OnClick", "return OpenWindow('RejectHO.aspx?id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "')")
                        imgeditHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        cmddel.Visible = False
                        lblstatusname.Text = "HandOver Request"
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") And lblishandoverrequest.Text = "False" And lblisapproved.Text = "True" Then
                        imgaddHO.Visible = Session("IsStopHandOverAddAllowed")
                        imgrejectHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = False
                        imgapproveTO.Visible = False
                        imgaddHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=1&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        hledit.Visible = Session("IsEditAllowed")
                        cmddel.Visible = False
                        lblstatusname.Text = "Active"
                    ElseIf (lblstatusid.Text = ConfigurationManager.AppSettings("StopTO") And lblisapproved.Text = "True" And lblisrejected.Text = "False") Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectHO.Visible = False
                        imgrejectTO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = False
                        imgapproveTO.Visible = False
                        hledit.Visible = Session("IsEditAllowed")
                        cmddel.Visible = False
                        lblstatusname.Text = "Active In Future"
                    ElseIf (lblstatusid.Text = ConfigurationManager.AppSettings("StopRejectHO") Or lblstatusid.Text = ConfigurationManager.AppSettings("StopActive")) And lblishandoverrequest.Text = "True" And lblisapproved.Text = "False" And lblisrejected.Text = "True" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = Session("IsEditAllowed")
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        imgapproveTO.Visible = False
                        lblstatusname.Text = "HandOver - Reject"
                        imgeditHO.Attributes.Add("OnClick", "return OpenWindow1('EditHO.aspx?flg=2&id=" & Me.dgstop.DataKeys(e.Item.ItemIndex) & "&statusid=" & lblstatusid.Text & "')")
                        hledit.Visible = False
                        cmddel.Visible = False
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopHO") And lblishandoverrequest.Text = "True" And lblisapproved.Text = "True" And lblisrejected.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        imgapproveTO.Visible = False
                        hledit.Visible = False
                        cmddel.Visible = False
                        lblstatusname.Text = "Handed Over"
                    ElseIf lblstatusid.Text = ConfigurationManager.AppSettings("StopActive") And lblishandoverrequest.Text = "True" And lblisapproved.Text = "True" And lblisrejected.Text = "False" Then
                        imgaddHO.Visible = False
                        imgeditHO.Visible = False
                        imgrejectTO.Visible = False
                        imgrejectHO.Visible = False
                        imgapproveHO.Visible = False
                        imgrollback.Visible = Session("IsStopRollbackAllowed")
                        imgapproveTO.Visible = False
                        hledit.Visible = False
                        cmddel.Visible = False
                        lblstatusname.Text = "Handed Over In Future"
                    End If

            End Select
        End Sub

        Private Function GetDataGridDataSet() As DataTable
            Dim t_stopdetail As New DataTable
            Dim dgr As DataGridItem
            t_stopdetail.TableName = "t_stopdetail"
            Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
            Dim approvedby As New DataColumn("approvedby", System.Type.GetType("System.Int64"))

            t_stopdetail.Columns.Add(stopid)
            t_stopdetail.Columns.Add(approvedby)
            Dim dr As DataRow
            For Each dgr In Me.dgstop.Items
                dr = t_stopdetail.NewRow()
                dr("stopid") = Me.dgstop.DataKeys(dgr.ItemIndex)
                stopids = Me.dgstop.DataKeys(dgr.ItemIndex) & "," & stopids
                dr("approvedby") = Session("userid")
                t_stopdetail.Rows.Add(dr)
            Next
            Return t_stopdetail
        End Function
        Private Sub GetChange()
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
            Dim dt As New DataTable
            dt = GetDataGridDataSet()

            Dim where As String = "where statusid=" & ConfigurationManager.AppSettings("StopTO") & " and stopid in (" & stopids.Substring(0, stopids.Length - 1) & ")"
            Dim sda As New SqlDataAdapter("select stopid," & Session("userid") & " as approvedby from T_StopDetail " & where, conn)
            Dim sc As New SqlCommand()
            sda.UpdateCommand = sc
            sc.Connection = conn
            sc.CommandText = "SP_ApproveStopTakenOver"
            sc.CommandType = CommandType.StoredProcedure
            Dim sqlparam(2) As SqlParameter

            sqlparam(0) = New SqlParameter("@stopid", SqlDbType.BigInt)
            sqlparam(0).SourceColumn = "stopid"
            sqlparam(0).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(0))

            sqlparam(1) = New SqlParameter("@approvedby", SqlDbType.Int)
            sqlparam(1).SourceColumn = "approvedby"
            sqlparam(1).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(1))
            Dim ds As New DataSet()
            sda.Fill(ds, "T_StopDetail")
            sda.Update(ds, "T_StopDetail")
            ds.AcceptChanges()
            sda.Dispose()
            sc.Dispose()
            conn.Close()
        End Sub

        Protected Sub dgstop_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgstop.PageIndexChanged
            Me.dgstop.CurrentPageIndex = e.NewPageIndex
            Call BindStop(Nothing)
        End Sub
        Private Function GetPermission(ByVal pagename As String) As Long
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Long
            sqlParams(0) = New SqlParameter(("@PageName"), pagename)
            sqlParams(1) = New SqlParameter(("@groupid"), Session("GroupId"))
            sqlParams(2) = New SqlParameter(("@accessid"), Convert.ToInt64(0))
            sqlParams(2).Direction = ParameterDirection.Output
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
            RetValue = sqlParams(2).Value
            Session("IsAddAllowed") = (RetValue And 2) / 2
            Session("IsEditAllowed") = (RetValue And 4) / 4
            Session("IsDeleteAllowed") = (RetValue And 8) / 8
            Session("IsApproveAllowed") = (RetValue And 16) / 16
            Session("IsStopTakeOverApproveAllowed") = (RetValue And 8388608) / 8388608
            Session("IsStopHandOverApproveAllowed") = (RetValue And 16777216) / 16777216
            Session("IsStopTakeOverRejectAllowed") = (RetValue And 33554432) / 33554432
            Session("IsStopHandOverRejectAllowed") = (RetValue And 67108864) / 67108864
            Session("IsStopHandOverAddAllowed") = (RetValue And 134217728) / 134217728
            Session("IsStopRollbackAllowed") = (RetValue And 268435456) / 268435456
            sqlParams = Nothing
            Return RetValue
        End Function


        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Try
                Call BindCustomer(ddlbranch.SelectedItem.Value, ddlbillingcust.SelectedItem.Value)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
    End Class
End Namespace
