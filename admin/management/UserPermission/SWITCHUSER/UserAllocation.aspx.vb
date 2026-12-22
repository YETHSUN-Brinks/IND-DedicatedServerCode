Imports System.Web
Imports Admin.BrinksArya.BusinessLogicLayer
Imports System.Data.SqlClient


Namespace Admin

    Public Class UserAllocation
        Inherits System.Web.UI.Page
        '   Protected WithEvents cblassignuser As System.Web.UI.WebControls.CheckBoxList
        Private imgpath As String
        Private Image As String
        Private imagebtn As String = "ibVehicleid"
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean = True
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
                Master.Page.Title = "Switch User"
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "UserAllocation.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If RetValue <= 0 Then
                        ViewFlag = False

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
                            lblsearch.Text = " where usertypeid = 4"
                            Call BindSwitch()
                            Call BindGroup()
                            Call BindBranchInfo("userid")
                        Else
                            ViewFlag = False
                        End If
                    End If

                End If
            Catch er As Exception
                TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If Viewflag = False Then
                    Server.Transfer("../../../Blankpage.aspx")
                End If
            End Try

        End Sub
        Private Sub BindGroup()
            Dim obj As New User

            ddlgroup.DataSource = obj.GetGroup(True)
            ddlgroup.DataBind()
            obj.Dispose()

        End Sub
        Private Sub BindSwitch()
            Dim objNet As New Admin.BrinksArya.BusinessLogicLayer.Network
            ddlswitch.DataSource = objNet.Getnetwork(True)
            ddlswitch.DataBind()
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

            Dim Objswitch As New SwitchUser
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objswitch.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objswitch.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Objswitch.WhereClause = lblsearch.Text
            Dim GetVeh As ArrayList = Objswitch.GetUsertypeInfo()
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
                    hledit.NavigateUrl = "editusertypeinfo.aspx?flg=2&id=" & userid

                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    userid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editusertypeinfo.aspx?flg=2&id=" & userid
            End Select

        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dguser.CurrentPageIndex = 0
            strQuery.Append(" where usertypeid=4")
            Try
                If Not txtuser.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE username like '%" & ObjCommon.StringHandler(txtuser.Text) & "%'") Else strQuery.Append(" and username like '%" & ObjCommon.StringHandler(txtuser.Text) & "%'")
                End If

                If Convert.ToInt32(ddlSwitch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE networkid=" & ObjCommon.StringHandler(ddlSwitch.SelectedItem.Value)) Else strQuery.Append(" and networkid =" & ObjCommon.StringHandler(ddlSwitch.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlgroup.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE groupid=" & ObjCommon.StringHandler(ddlgroup.SelectedItem.Value)) Else strQuery.Append(" and groupid =" & ObjCommon.StringHandler(ddlgroup.SelectedItem.Value))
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
    End Class

End Namespace
