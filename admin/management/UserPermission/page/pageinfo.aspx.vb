'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\userpermission\page\Stub_pageinfo_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\userpermission\page\pageinfo.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya
Imports Admin.BrinksArya.BusinessLogicLayer


Namespace Admin

    'Public Class PageInfo
    Public Class PageInfo

        Inherits System.Web.UI.Page

        Protected WithEvents lbltitle As System.Web.UI.WebControls.Label
        Protected WithEvents ddlbranch As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddluser As System.Web.UI.WebControls.DropDownList
        Private imgpath As String
        Private Image As String
        Private imagebtn As String = "ibpage"
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean = False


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
                Master.Page.Title = "Page Information"
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "pageinfo.aspx"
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
                            SortOrder = "order by pagename"
                            dgpage.CurrentPageIndex = 0
                            dgpage.PagerStyle.Mode = PagerMode.NumericPages
                            dgpage.PageSize = PAGE_SIZE
                            dgpage.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call BindInterface()
                            Call BindPageInfo("pagename")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Private Overloads Sub BindPageInfo(ByVal ComandName As String)
            Try
                Dim Objbranch As New BrinksArya.BusinessLogicLayer.Page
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
                'Objbranch.OrderBy = " order by pageid"
                Dim GetVeh As ArrayList = Objbranch.GetPageInfo()
                dgpage.DataSource = GetVeh
                dgpage.DataBind()
                Call PagePosition.PageInfo(dgpage.PageCount, dgpage.CurrentPageIndex, GetVeh.Count)
            Catch ex As Exception
                Call TrapError(ex)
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
        Private Property SortAscending() As Boolean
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
                Call BindPageInfo(imgbtn.CommandName)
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
                Call BindPageInfo(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dgpage.CurrentPageIndex = 0
            Try
                If Not txtpage.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE pagename like '%" & ObjCommon.StringHandler(txtpage.Text) & "%'") Else strQuery.Append(" and pagename like '%" & ObjCommon.StringHandler(txtpage.Text) & "%'")
                End If

                If Not Me.ddlinterface.SelectedItem.Value.Equals("0") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE interfaceid =" & Me.ddlinterface.SelectedItem.Value) Else strQuery.Append(" and interfaceid =" & Me.ddlinterface.SelectedItem.Value)
                End If
                lblsearch.Text = strQuery.ToString

                ' Bind the data grid with filtered records
                Call BindPageInfo("pagename")

            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try

        End Sub

        Private Sub dgpage_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgpage.ItemDataBound
            Dim hledit As HyperLink

            Dim pageid As Integer
            Dim ibsort As ImageButton

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    pageid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editpage.aspx?flg=2&id=" & pageid

                Case (ListItemType.AlternatingItem)
                    pageid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editpage.aspx?flg=2&id=" & pageid
            End Select

        End Sub

        Private Sub dgpage_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgpage.PageIndexChanged
            Try
                dgpage.CurrentPageIndex = e.NewPageIndex
                Call BindPageInfo(Nothing)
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
        Private Sub BindInterface()
            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.Interface1
            Me.ddlinterface.DataSource = Obj.GetInterface(True)
            Me.ddlinterface.DataBind()
            Obj.Dispose()
        End Sub
    End Class
    
End Namespace
