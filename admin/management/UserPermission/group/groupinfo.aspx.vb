Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya
Imports Admin.BrinksArya.BusinessLogicLayer


Namespace Admin

    Public Class groupinfo
        Inherits System.Web.UI.Page
        Protected WithEvents ddlbranch As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlgroup As System.Web.UI.WebControls.DropDownList
        Private imgpath As String
        Private ViewFlag As Boolean
        Private Image As String
        Private imagebtn As String = "ibVehicleid"
        Private Image_Name As String = Nothing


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
                Master.Page.Title = "Group information"
                txtgroup.Focus()

                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "groupinfo.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by groupid"
                            dggroup.CurrentPageIndex = 0
                            dggroup.PagerStyle.Mode = PagerMode.NumericPages
                            dggroup.PageSize = PAGE_SIZE
                            dggroup.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call BindBranchInfo("groupid")
                        Else
                            ViewFlag = True

                        End If
                    End If
                End If
            Catch er As Exception
                TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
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
        Private Overloads Sub BindBranchInfo(ByVal ComandName As String)
            Try
                Dim Objbranch As New Group1
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    Objbranch.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    Objbranch.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                Objbranch.WhereClause = lblsearch.Text
                Dim GetVeh As ArrayList = Objbranch.GetGroupInfo()
                dggroup.DataSource = GetVeh
                dggroup.DataBind()
                Call PagePosition.PageInfo(dggroup.PageCount, dggroup.CurrentPageIndex, GetVeh.Count)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub BindBranch()

            Dim ObjBranch As New BrinksArya.BusinessLogicLayer.Branch
            ObjBranch.WhereClause = BRANCH_IDS
            ddlbranch.DataSource = ObjBranch.Getbranch(True)
            ddlbranch.DataBind()
            ObjBranch.Dispose()

        End Sub

        Protected Sub dggroup_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dggroup.DeleteCommand
            Dim groupid As Integer
            groupid = Me.dggroup.DataKeys(e.Item.ItemIndex)
            Dim ObjGroup As New Admin.BrinksArya.BusinessLogicLayer.Group
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                ObjGroup.GroupId = groupid
                ExceptionId = ObjGroup.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindBranchInfo(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch ex As SqlException
                If ex.Number = 547 Then
                    Call TrapError(ex.Number, DeleteMess, ex.Source)
                Else
                    Call TrapError(ex)
                End If
            Finally

                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Private Sub dggroup_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dggroup.ItemDataBound
            Dim hledit As HyperLink
            Dim groupid As Integer
            Dim ibsort As ImageButton
            Dim cmddel As ImageButton

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    groupid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editGroup.aspx?flg=2&id=" & groupid

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("OnClick", "return getconfirmDel()")

                Case (ListItemType.AlternatingItem)
                    groupid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editGroup.aspx?flg=2&id=" & groupid

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("OnClick", "return getconfirmDel()")

            End Select

        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dggroup.CurrentPageIndex = 0
            Try
                If Not txtgroup.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE groupname like '%" & ObjCommon.StringHandler(txtgroup.Text) & "%'") Else strQuery.Append(" and groupname like '%" & ObjCommon.StringHandler(txtgroup.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString

                ' Bind the data grid with filtered records
                Call BindBranchInfo(Nothing)

            Catch ex As SqlException
                Call TrapError(ex)
            Finally
                ObjCommon.Dispose()
            End Try

        End Sub

        Private Sub dggroup_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dggroup.PageIndexChanged
            Try
                dggroup.CurrentPageIndex = e.NewPageIndex
                Call BindBranchInfo(Nothing)
            Catch ex As Exception
                Call TrapError(ex)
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

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
    End Class

End Namespace
