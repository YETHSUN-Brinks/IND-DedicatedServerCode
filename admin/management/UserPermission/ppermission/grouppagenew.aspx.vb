Imports System.IO
Imports System.Data.SqlClient
Imports System
Imports System.Collections
Imports System.Text
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin
    Partial Class grouppagenew
        Inherits System.Web.UI.Page
        'Protected WithEvents dlGroupPage As DataList
        Protected lblGroupId As Label
        'Protected lblSearch As Label
        Protected txtGroupID As TextBox
        Protected txtGroupName As TextBox
        Protected txtPageName As TextBox
        Protected txtAccessName As TextBox
        ' Protected WithEvents pagename As New System.Web.UI.WebControls.Panel
        Private Image As String
        Protected WithEvents vsmessage As System.Web.UI.WebControls.ValidationSummary
        Private Image_Name As String = Nothing
        'Protected WithEvents btnAdd As System.Web.UI.WebControls.Button
        Private ViewFlag As Boolean
        Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents hdnEmailId As System.Web.UI.HtmlControls.HtmlInputHidden
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetValue As Long
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Try
                Master.Page.Title = "Group Page"
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "grouppagenew.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    'RetValue = 15
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Call BindGroup()
                            Call BindPage(-1, -1)
                            Call BindInterface()
                            Me.dgGroup.CurrentPageIndex = 0
                            Me.dgGroup.PagerStyle.Mode = PagerMode.NumericPages
                            Me.dgGroup.PageSize = PAGE_SIZE
                            Me.dgGroup.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            SortOrder = " order by pagedesc"
                            lblsearch.Text = " where groupid=-1"
                            Call GetGroupPageDetail(Nothing)
                            Me.ddlpage.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub 'Page_Load
        Private Sub BindInterface()
            Me.ddlinterface1.Items.Clear()
            Dim ObjInterface As New BrinksArya.BusinessLogicLayer.Interface1
            ' List Group page records
            Me.ddlinterface1.DataSource = ObjInterface.GetInterface()
            Me.ddlinterface1.DataBind()
        End Sub
        Private Sub BindGroup()
            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
            ' List Group page records
            ddlgroupname.DataSource = ObjGroup.GetGroup(True)
            ddlgroupname.DataBind()
        End Sub
        Private Sub BindPage(ByVal groupid As Integer, ByVal interfaceid As Integer)
            Dim objpage As New Admin.BrinksArya.BusinessLogicLayer.GroupPages
            objpage.WhereClause = " where GroupId=" & groupid & " and interfaceid=" & interfaceid
            objpage.OrderBy = " order by pagedesc "
            ddlpage.DataSource = objpage.GetGroupPageDtl(True)
            ddlpage.DataBind()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Sub bindgrid1()
            'Declaring objects of the DataTable and DataRow classes
            Dim DataTable1 As DataTable
            Dim DataRow1 As DataRow
            'Initializing the DataTable object
            DataTable1 = New DataTable
            'Adding columns to the DataTable object
            DataTable1.Columns.Add(New DataColumn("groupname", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("interfacename", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("page", GetType(String)))
            'DataTable1.Columns.Add(New DataColumn("DateOfError", GetType(String)))
            'DataTable1.Columns.Add(New DataColumn("ResolvedDate", GetType(String)))
            'DataTable1.Columns.Add(New DataColumn("Status", GetType(String)))
            'Creating arrays to store cities and their respective states
            DataRow1 = DataTable1.NewRow()
            DataRow1(0) = "Admin"
            DataRow1(1) = "e-Route"
            DataRow1(2) = "Alarm Co."
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            DataTable1.Rows.Add(DataRow1)

            DataRow1 = DataTable1.NewRow()
            DataRow1(0) = "ABC"
            DataRow1(1) = "e-Route"
            DataRow1(2) = "Atm Hand Over"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            DataTable1.Rows.Add(DataRow1)


            DataRow1 = DataTable1.NewRow()

            DataRow1(0) = "Admin"
            DataRow1(1) = "e-Call"
            DataRow1(2) = "Atm Site"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            DataTable1.Rows.Add(DataRow1)

            DataRow1 = DataTable1.NewRow()
            DataRow1(0) = "Switch User"
            DataRow1(1) = "e-Call"
            DataRow1(2) = "City"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            DataTable1.Rows.Add(DataRow1)

            DataRow1 = DataTable1.NewRow()
            DataRow1(0) = "User"
            DataRow1(1) = "e-Route"
            DataRow1(2) = "Bank"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            DataTable1.Rows.Add(DataRow1)



            dgGroup.DataSource = New DataView(DataTable1)
            dgGroup.DataBind()

        End Sub
        Protected Function GetGroupPageDetail(ByVal ComandName As String) As GroupPageCollection
            Dim objPDS As New PagedDataSource
            Dim ObjGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Try
                If Not ComandName Is Nothing Then
                    SortOrder = ComandName
                    ' Toggle Sort Order
                    If Not SortAscending Then
                        ObjGP.OrderBy = " Order by " & SortOrder & " desc "
                        Image = IMAGE_DOWN
                    Else
                        ObjGP.OrderBy = " Order by " & SortOrder
                        Image = IMAGE_UP
                    End If
                Else
                    ObjGP.OrderBy = " order by pagedesc"
                End If
                ObjGP.WhereClause = lblsearch.Text

                Dim GetGrp As ArrayList = ObjGP.GetGroupPageDtl(False)
                dgGroup.DataSource = GetGrp
                dgGroup.DataBind()
                Call PagePosition.PageInfo(dgGroup.PageCount, dgGroup.CurrentPageIndex, GetGrp.Count)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Function 'GetGroupPageDetail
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
        ' SortAscending property is tracked in ViewState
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

        '*********************************************************************
        ' SortMe() subroutine sorts the record on sort key values
        '*********************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Try
                Dim imgbtn As ImageButton = CType(sender, ImageButton)
                Image_Name = imgbtn.CommandArgument
                Call GetGroupPageDetail(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Try
                Dim imgbtn As LinkButton = CType(sender, LinkButton)
                Image_Name = imgbtn.CommandArgument
                Call GetGroupPageDetail(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim strBuild As New StringBuilder
            Me.dgGroup.CurrentPageIndex = 0
            Try
                ' search on GroupId field  
                If Not ddlgroupname.SelectedValue.Equals("0") Then
                    If strBuild.Length = 0 Then strBuild.Append(" where GroupId= " & ddlgroupname.SelectedItem.Value) Else strBuild.Append(" and GroupId= " & ddlgroupname.SelectedItem.Value)
                End If

                If Not ddlpage.SelectedValue.Equals("0") Then
                    If strBuild.Length = 0 Then strBuild.Append(" where pageid= " & ddlpage.SelectedItem.Value) Else strBuild.Append(" and pageid= " & ddlpage.SelectedItem.Value)
                End If

                If Not Me.ddlinterface1.SelectedValue.Equals("0") Then
                    If strBuild.Length = 0 Then strBuild.Append(" where interfaceid= " & Me.ddlinterface1.SelectedItem.Value) Else strBuild.Append(" and interfaceid= " & Me.ddlinterface1.SelectedItem.Value)
                End If
                lblsearch.Text = strBuild.ToString
                'SortAscending = False
                Call GetGroupPageDetail(Nothing)
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub

        Protected Sub ddlgroupname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgroupname.SelectedIndexChanged
            Me.dgGroup.CurrentPageIndex = 0
            Me.lblsearch.Text = " where groupid=-1"
            If ddlgroupname.SelectedItem.Value = "" Then
                Call BindPage(-1, -1)
                Call GetGroupPageDetail(Nothing)
            Else
                Call BindPage(Me.ddlgroupname.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                Call GetGroupPageDetail(Nothing)
            End If
        End Sub

        Protected Sub ddlinterface1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlinterface1.SelectedIndexChanged
            Me.dgGroup.CurrentPageIndex = 0
            Me.lblsearch.Text = " where groupid=-1"
            If ddlgroupname.SelectedItem.Value = "" Then
                Call BindPage(-1, -1)
                Call GetGroupPageDetail(Nothing)
            Else
                Call BindPage(Me.ddlgroupname.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                Call GetGroupPageDetail(Nothing)
            End If
        End Sub
        Protected Sub dgGroup_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgGroup.DeleteCommand
            Dim grouppageid As Integer
            grouppageid = CType(e.Item.FindControl("hdngrouppageid"), Label).Text
            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.Page
            Dim ObjCommon As New Admin.BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String
            Try

                Obj.GroupPageId = grouppageid
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call GetGroupPageDetail(Nothing) ' Binds the datagrid with remainig record
                    'Call GetGroupPageDetail()
                    Call BindPage(Me.ddlgroupname.SelectedItem.Value, Me.ddlinterface1.SelectedItem.Value)
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Protected Sub dgGroup_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgGroup.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub

        Protected Sub dgGroup_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgGroup.ItemDataBound
            Dim hledit As New HyperLink
            Dim hdnpageid As New Label
            Dim hdninterfaceid As New Label
            Dim pageid As Integer
            Dim groupid As Integer
            Dim interfaceid As Integer
            Dim ibdelete As ImageButton
            Dim ibsort As ImageButton

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                        ibsort.Attributes.Add("onclick", "return getListSelectedValues();")
                    End If
                Case ListItemType.Item
                    hdnpageid = CType(e.Item.FindControl("hdnpageid"), Label)
                    hdninterfaceid = CType(e.Item.FindControl("hdninterfaceid"), Label)

                    pageid = Convert.ToInt32(hdnpageid.Text)
                    interfaceid = hdninterfaceid.Text
                    groupid = dgGroup.DataKeys(e.Item.ItemIndex)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.NavigateUrl = "editGroupPageNew.aspx?flg=2&Pid=" & pageid & "&Iid=" & interfaceid & "&id=" & groupid

                    ibdelete = CType(e.Item.FindControl("ibdelete"), ImageButton)
                    ibdelete.Attributes.Add("OnClick", "return getconfirm()")
                Case ListItemType.AlternatingItem
                    hdnpageid = CType(e.Item.FindControl("hdnpageid"), Label)
                    hdninterfaceid = CType(e.Item.FindControl("hdninterfaceid"), Label)

                    pageid = hdnpageid.Text
                    interfaceid = hdninterfaceid.Text
                    groupid = dgGroup.DataKeys(e.Item.ItemIndex)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.NavigateUrl = "editGroupPageNew.aspx?flg=2&Pid=" & pageid & "&Iid=" & interfaceid & "&id=" & groupid

                    ibdelete = CType(e.Item.FindControl("ibdelete"), ImageButton)
                    ibdelete.Attributes.Add("OnClick", "return getconfirm()")
            End Select
        End Sub

        Protected Sub dgGroup_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgGroup.PageIndexChanged
            Try
                SortAscending = False
                dgGroup.CurrentPageIndex = e.NewPageIndex
                Call GetGroupPageDetail("pagedesc")
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
    End Class
End Namespace
