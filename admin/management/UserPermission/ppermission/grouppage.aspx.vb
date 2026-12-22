Imports System.IO
Imports System.Data.SqlClient
Imports System
Imports System.Collections
Imports System.Text
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin
    Public Class grouppage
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
                Master.Page.Title = "Group Page"
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "grouppage.aspx"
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
                            Call BindGroup()
                            Call BindPage(-1)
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
        Private Sub BindGroup()
            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
            ' List Group page records
            ddlgroupname.DataSource = ObjGroup.GetGroup(True)
            ddlgroupname.DataBind()
        End Sub
        '*************************************************************
        ' GetGroupPageDetail() gets the Access details of a group
        '*************************************************************
        Protected Function GetGroupPageDetail(ByVal ComandName As String) As GroupPageCollection
            Dim objPDS As New PagedDataSource
            Dim ObjGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Try
                dgGroup.CurrentPageIndex = 0
                dgGroup.PagerStyle.Mode = PagerMode.NumericPages
                dgGroup.PageSize = PAGE_SIZE
                dgGroup.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle Sort Order
                If Not SortAscending Then
                    ObjGP.OrderBy = " Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    ObjGP.OrderBy = " Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                ObjGP.WhereClause = lblsearch.Text
                ' ObjGP.OrderBy = " order by pagename"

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
        Private Sub BindPage(ByVal groupid As Integer)
            Dim objpage As New Admin.BrinksArya.BusinessLogicLayer.GroupPages
            objpage.WhereClause = " where GroupId=" & groupid
            objpage.OrderBy = " order by pagedesc "
            ddlpage.DataSource = objpage.GetGroupPageDtl(True)
            ddlpage.DataBind()
        End Sub

        '*********************************************************************
        ' ibsearch_Click() Allows to filter record on search key value
        '*********************************************************************
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim strBuild As New StringBuilder
            Try
                ' search on GroupId field  
                If Not ddlgroupname.SelectedValue.Equals("0") Then
                    If strBuild.Length = 0 Then strBuild.Append(" where GroupId= " & ddlgroupname.SelectedItem.Value) Else strBuild.Append(" and GroupId= " & ddlgroupname.SelectedItem.Value)
                End If
                If Not ddlpage.SelectedValue.Equals("0") Then
                    If strBuild.Length = 0 Then strBuild.Append(" where pageid= " & ddlpage.SelectedItem.Value) Else strBuild.Append(" and pageid= " & ddlpage.SelectedItem.Value)
                End If
                lblsearch.Text = strBuild.ToString
                Call GetGroupPageDetail("pagename")
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        Private Sub dggroup_UpdateCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgGroup.UpdateCommand
            Dim servername As String = ConfigurationManager.AppSettings("WebServerName") & Request.ApplicationPath
            lblmsg.Text = ""
            Dim GroupPageid As Integer = dgGroup.DataKeys(e.Item.ItemIndex)
            'Dim groupid As Integer = ddlgroupname.SelectedItem.Value
            Dim groupid As Integer = CType(e.Item.FindControl("hdngroupid"), Label).Text
            Dim gpid As Integer = CType(e.Item.FindControl("hdngpid"), Label).Text
            Dim pageid As Integer = CType(e.Item.FindControl("lblpageid"), Label).Text
            Dim at As Integer = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue
            Dim objGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim mnobj As New BrinksArya.BusinessLogicLayer.MenuWriter
            Dim ExceptionId As Integer
            Dim Exception As Integer
            Dim ErrMsg As String = ""
            Try

                SetDirectoryToNormal("Js")
                SetDirectoryToNormal("Includes")

                objGP.GroupId = groupid
                objGP.PageId = pageid
                objGP.AccessId = at
                objGP.grouppageid = gpid
                objGP.modifiedby = Session("UserId")
                objGP.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                ExceptionId = objGP.Modify()
                If ExceptionId >= 0 Then
                    Exception = mnobj.GeneratejsMenu(groupid)
                    If Exception = "-11" Then
                        lblmsg.Text = "Menu Generation Interrupted, Please Contact Administrator"
                    Else
                        mnobj.GetMenuInc(servername)
                    End If
                End If

            Catch er As Exception
                Call TrapError(er)
            Finally
                objGP.Dispose()
                ObjCommon.Dispose()
                mnobj.Dispose()
            End Try


        End Sub
        Private Sub SetDirectoryToNormal(ByVal DicName As String)
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & DicName
            Dim lngDirSize As Long = 0
            Dim objDirInfo As DirectoryInfo = New DirectoryInfo(path)
            Dim arrChildFiles As Array = objDirInfo.GetFiles()
            Dim objChildFile As FileInfo

            For Each objChildFile In arrChildFiles
                File.SetAttributes(objChildFile.FullName, FileAttributes.Normal)
            Next
        End Sub
        Private Sub dggroup_ItemDataBound(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgGroup.ItemDataBound
            Dim ucAOType As AccessTypeControl
            Dim ibsort As ImageButton

            Dim GPid As Integer
            Try
                Select Case e.Item.ItemType
                    Case ListItemType.Header
                        If Not Image_Name Is Nothing Then
                            ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                            ibsort.ImageUrl = ".." & Image
                            ibsort.Visible = True
                        End If

                    Case ListItemType.Item
                        ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)
                        GPid = CType(e.Item.FindControl("hdngpid"), Label).Text
                        ucAOType.LoadPermission()

                    Case (ListItemType.AlternatingItem)
                        ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)
                        GPid = CType(e.Item.FindControl("hdngpid"), Label).Text
                        ucAOType.LoadPermission()
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        '********************************************************************
        'dgGroup_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgGroup_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgGroup.PageIndexChanged
            Try
                dgGroup.CurrentPageIndex = e.NewPageIndex
                Call GetGroupPageDetail(Session("GroupId"))
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgtm_PageIndexChanged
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

        Private Sub dgGroup_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgGroup.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub

        Private Sub ddlgroupname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlgroupname.SelectedIndexChanged
            Call BindPage(ddlgroupname.SelectedItem.Value)
        End Sub
    End Class
End Namespace
