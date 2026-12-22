Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports admin.BrinksArya
Imports admin.BrinksArya.BusinessLogicLayer
Imports admin.BrinksArya.BusinessLogicLayer.Collections
Namespace admin

    Public Class UserInfo
        Inherits System.Web.UI.Page
        Protected WithEvents ddluser As System.Web.UI.WebControls.DropDownList
        Private imgpath As String
        Private Image As String
        Private imagebtn As String = "ibVehicleid"
        Private Image_Name As String = Nothing
        Private Viewflag As Boolean = True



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
            'Put user code to initialize the page here
            Dim RetValue As Integer
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize

            Try
                If Not Page.IsPostBack Then
                    Master.Page.Title = "User Login Infomation"
                    ObjAuthorize.PageName = "userinfo.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If RetValue <= 0 Then
                        Viewflag = False
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by userid"
                            dguser.CurrentPageIndex = 0
                            dguser.PagerStyle.Mode = PagerMode.NumericPages
                            dguser.PageSize = PAGE_SIZE
                            dguser.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where usertypeid <> 4"
                            Call BindAgency()
                            ddlAgency.SelectedValue = 1
                            Call BindBranch()
                            Call BindGroup()
                            Call BindBranchInfo("userid")
                        Else
                            Viewflag = False
                        End If
                    End If

                End If
                'Me.ddlAgency.SelectedItem.Value = 1
            Catch er As Exception
                TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If Viewflag = False Then
                    Server.Transfer("../../../Blankpage.aspx")
                End If
            End Try

        End Sub
        Private Sub BindBranch()

            Dim Objbranch As New Branch
            If ddlAgency.SelectedItem.Value = 1 Then
                Objbranch.WhereClause = " WHERE branchid in (" & Session("branchids") & ")"
            Else
                Objbranch.WhereClause = "  WHERE branchid in (" & Session("branchids") & ") and agencyid = " & ddlAgency.SelectedItem.Value
                Objbranch.OrderBy = " order by branchname"
                ddlbranch.DataSource = Objbranch.GetbranchAgency(True)
                ddlbranch.DataBind()
                Objbranch.Dispose()
                Return
            End If
            Objbranch.OrderBy = " order by branchname"
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Private Sub BindAgency()
            Dim ObjAgency As New BrinksArya.BusinessLogicLayer.Agency
            ObjAgency.WhereClause = "WHERE isdeleted = 0 "
            ObjAgency.OrderBy = " order by agencyname"
            ddlAgency.DataSource = ObjAgency.GetAgency(True)
            ddlAgency.DataBind()
            ObjAgency.Dispose()
        End Sub
        Private Sub BindGroup()
            Dim obj As New User
            obj.OrderBy = " order by groupname"
            ddlgroup.DataSource = obj.GetGroup(True)
            ddlgroup.DataBind()
            obj.Dispose()

        End Sub
        Public Sub dguser_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dguser.DeleteCommand
            Dim userid As Integer
            userid = dguser.DataKeys(e.Item.ItemIndex)
            Dim Objuser As New User
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objuser.UserId = userid
                ExceptionId = Objuser.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindBranchInfo(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
        Private Overloads Sub BindBranchInfo(ByVal ComandName As String)

            Dim Objbranch As New User
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objbranch.OrderBy = " Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objbranch.OrderBy = " Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Objbranch.WhereClause = lblsearch.Text
            Dim GetVeh As ArrayList = Objbranch.GetUserInfo()
            dguser.DataSource = GetVeh
            dguser.DataBind()
            Call PagePosition.PageInfo(dguser.PageCount, dguser.CurrentPageIndex, GetVeh.Count)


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
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Try
                Dim imgbtn As ImageButton = CType(sender, ImageButton)
                Image_Name = imgbtn.CommandArgument
                Call BindBranchInfo(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Try
                Dim imgbtn As LinkButton = CType(sender, LinkButton)
                Image_Name = imgbtn.CommandArgument
                Call BindBranchInfo(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub dguser_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dguser.ItemDataBound
            Dim hledit As HyperLink
            Dim cmddel As ImageButton
            Dim userid As Integer
            Dim ibsort As ImageButton

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    userid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editusermas.aspx?flg=2&id=" & userid

                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    userid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editusermas.aspx?flg=2&id=" & userid
            End Select

        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dguser.CurrentPageIndex = 0
            strQuery.Append(" where usertypeid<> 4")
            Try
                If Not txtuser.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE username like '%" & ObjCommon.StringHandler(txtuser.Text) & "%'") Else strQuery.Append(" and username like '%" & ObjCommon.StringHandler(txtuser.Text) & "%'")
                End If
                If Convert.ToInt32(ddlAgency.SelectedItem.Value) > 1 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE agencyid=" & ObjCommon.StringHandler(ddlAgency.SelectedItem.Value)) Else strQuery.Append(" and agencyid =" & ObjCommon.StringHandler(ddlAgency.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlgroup.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE groupid=" & ObjCommon.StringHandler(ddlgroup.SelectedItem.Value)) Else strQuery.Append(" and groupid =" & ObjCommon.StringHandler(ddlgroup.SelectedItem.Value))
                End If
                If Not txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE firstname like '%" & ObjCommon.StringHandler(txtfname.Text) & "%'") Else strQuery.Append(" and firstname like '%" & ObjCommon.StringHandler(txtfname.Text) & "%'")
                End If
                If Not txtmname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE mname like '%" & ObjCommon.StringHandler(txtmname.Text) & "%'") Else strQuery.Append(" and mname like '%" & ObjCommon.StringHandler(txtmname.Text) & "%'")
                End If
                If Not txtlname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE lname like '%" & ObjCommon.StringHandler(txtlname.Text) & "%'") Else strQuery.Append(" and lname like '%" & ObjCommon.StringHandler(txtlname.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString

                ' Bind the data grid with filtered records
                Call BindBranchInfo(Nothing)

            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try

        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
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

        Protected Sub dguser_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dguser.PageIndexChanged
            dguser.CurrentPageIndex = e.NewPageIndex
            Call BindBranchInfo(Nothing)
        End Sub

        Protected Sub ddlAgency_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAgency.SelectedIndexChanged
            Call BindBranch()
        End Sub
    End Class

End Namespace
