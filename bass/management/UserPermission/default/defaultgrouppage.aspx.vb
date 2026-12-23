Imports System.Data.SqlClient
Imports System
Imports System.Collections
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS

    Public Class defaultgrouppage
        Inherits System.Web.UI.Page
        Protected lblGroupId As Label
        Protected lblSearch As Label
        Protected txtGroupID As TextBox
        Protected txtGroupName As TextBox
        Protected txtPageName As TextBox
        Protected txtAccessName As TextBox
        Protected WithEvents ibsearch As ImageButton

        Protected WithEvents ddlgroupname As DropDownList

        Private Image As String
        Protected WithEvents vsmessage As System.Web.UI.WebControls.ValidationSummary
        Private Image_Name As String = Nothing
        'Protected WithEvents btnAdd As System.Web.UI.WebControls.Button
        Private ViewFlag As Boolean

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
                    ObjAuthorize.PageName = "defaultgrouppage.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    Session("IsDeleteAllowed") = 1
                    RetValue = ObjAuthorize.GetPermission
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            Dim objPDS As New PagedDataSource
                            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
                            ' List Group page records
                            'ddlgroupname.DataSource = ObjGroup.GetGroup(True)
                            'ddlgroupname.DataBind()

                            dgGroup.CurrentPageIndex = 0
                            dgGroup.PagerStyle.Mode = PagerMode.NumericPages
                            dgGroup.PageSize = PAGE_SIZE
                            dgGroup.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call BindGroupPage("pageid")
                        Else
                            ViewFlag = True
                        End If
                    End If
                    'lbPrint.Attributes.Add("onclick", "return getEmail();")
                    'ibsearch.Attributes.Add("onclick", "return getListSelectedValues();")
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag Then Server.Transfer("../Blankpage.aspx")
            End Try
        End Sub 'Page_Load

        '*************************************************************
        'BindGroupPage() binds data with datagrid
        '*************************************************************
        Private Overloads Sub BindGroupPage(ByVal ComandName As String)
            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
            Dim ObjGP As New defgrouppage
            Try
                'ObjGroup.WhereClause = lblSearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle Sort Order
                If Not SortAscending Then
                    ObjGroup.OrderBy = " Order by " & SortOrder & " desc "
                    ObjGP.OrderBy = " Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    ObjGroup.OrderBy = " Order by " & SortOrder
                    ObjGP.OrderBy = " Order by " & SortOrder
                    Image = IMAGE_UP
                End If

                'ObjGP.WhereClause = " WHERE GroupId = " & Session("GroupId")

                Dim GetGrp As ArrayList = ObjGP.GetDefGroupPageDtl()
                'If hdnQuery.Value.ToString.Trim.Equals("") Then hdnQuery.Value = ObjGP.Query
                dgGroup.DataSource = GetGrp
                dgGroup.DataBind()
                Call PagePosition.PageInfo(dgGroup.PageCount, dgGroup.CurrentPageIndex, GetGrp.Count)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'BindGroupPage

        '*************************************************************
        ' GetGroupPageDetail() gets the Access details of a group
        '*************************************************************
        Protected Function GetDefGroupPageDetail(ByVal GroupId As Integer) As DefGroupPageCollection
            Try
                If Not GroupId.Equals("") Then
                    Dim ObjGP As New BrinksArya.BusinessLogicLayer.GroupPages
                    ObjGP.WhereClause = " WHERE GroupId = " & GroupId
                    Dim GetGrp As ArrayList = ObjGP.GetDefGroupPageDtl(GroupId)
                    dgGroup.DataSource = GetGrp
                    dgGroup.DataBind()
                    Call PagePosition.PageInfo(dgGroup.PageCount, dgGroup.CurrentPageIndex, GetGrp.Count)
                End If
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
                Call BindGroupPage(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Try
                Dim imgbtn As LinkButton = CType(sender, LinkButton)
                Image_Name = imgbtn.CommandArgument
                Call BindGroupPage(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe
        '*********************************************************************
        ' ibsearch_Click() Allows to filter record on search key value
        '*********************************************************************
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                ' search on GroupId field            
                If Not ddlgroupname.SelectedValue.Equals("0") Then
                    'If strQuery.Length = 0 Then strQuery.Append(" WHERE GroupId = " & ObjCommon.StringHandler(ddlgroupname.SelectedItem.Value) & "")
                    Session("GroupId") = ddlgroupname.SelectedItem.Value
                    dgGroup.CurrentPageIndex = 0
                    GetDefGroupPageDetail(ddlgroupname.SelectedItem.Value)
                End If
                'lblSearch.Text = strQuery.ToString
                '' List filtered record 
                'Call BindGroupPage(Nothing)
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub

        Private Sub dggroup_UpdateCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgGroup.UpdateCommand
            Dim PageGroupid As Integer = dgGroup.DataKeys(e.Item.ItemIndex)
            'Dim groupid As Integer = ddlgroupname.SelectedItem.Value
            Dim groupid As Integer = CType(e.Item.FindControl("hdngroupid"), Label).Text
            Dim gpid As Integer = CType(e.Item.FindControl("hdngpid"), Label).Text
            Dim pageid As Integer = CType(e.Item.FindControl("lblpageid"), Label).Text
            Dim at As Integer = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue
            Dim objGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                objGP.GroupId = groupid
                objGP.PageId = pageid
                objGP.AccessId = at
                objGP.pagegroupid = gpid
                objGP.modifiedby = Session("UserId")
                objGP.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                ExceptionId = objGP.ModifyDGP()
                If ExceptionId <= 0 Then Errmsg = ObjCommon.GetException(ExceptionId, ConfigurationManager.AppSettings("ConnectionString"))
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ExceptionId < 0 Then Call TrapError(Errmsg)
            End Try
        End Sub

        Private Sub dggroup_ItemDataBound(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgGroup.ItemDataBound
            Dim ucAOType As AccessTypeControl
            Dim ibsort As ImageButton

           

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)
                    'GPid = CType(e.Item.FindControl("hdngpid"), Label).Text
                    ucAOType.LoadPermission()

                Case (ListItemType.AlternatingItem)
                    ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)
                    'GPid = CType(e.Item.FindControl("hdngpid"), Label).Text
                    ucAOType.LoadPermission()
            End Select
            
        End Sub
        Private Sub dgGroup_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgGroup.DeleteCommand
            Dim PageGroupid As Integer = dgGroup.DataKeys(e.Item.ItemIndex)
            'Dim groupid As Integer = ddlgroupname.SelectedItem.Value
            Dim groupid As Integer = CType(e.Item.FindControl("hdngroupid"), Label).Text
            Dim gpid As Integer = CType(e.Item.FindControl("hdngpid"), Label).Text
            Dim pageid As Integer = CType(e.Item.FindControl("lblpageid"), Label).Text
            Dim at As Integer = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue
            Dim objGP As New defgrouppage
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                objGP.GroupId = groupid
                objGP.PageId = pageid
                objGP.AccessId = at
                objGP.pagegroupid = gpid
                objGP.modifiedby = Session("UserId")
                objGP.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                ExceptionId = objGP.Delete()
                If ExceptionId <= 0 Then Errmsg = ObjCommon.GetException(ExceptionId, ConfigurationManager.AppSettings("ConnectionString"))
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ExceptionId < 0 Then Call TrapError(Errmsg)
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
