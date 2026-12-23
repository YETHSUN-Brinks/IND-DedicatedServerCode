Imports System
Imports System.Data
Imports System.Text
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Data.SqlClient


Namespace BASS


    Public Class CustomerList
        Inherits System.Web.UI.Page
        Protected WithEvents dlcustomer As System.Web.UI.WebControls.DataList
        Private bSearch As Boolean
        Private Image_Name As String = Nothing
        Private Image As String
        Private viewFlag As Boolean = True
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
                Master.Page.Title = "Customer List"
                ddlswitch.Focus()
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "CustomerList.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If (RetValue And 1) / 1 Then
                        Session("IsAddAllowed") = (RetValue And 2) / 2
                        Session("IsEditAllowed") = (RetValue And 4) / 4
                        Session("IsDeleteAllowed") = (RetValue And 8) / 8
                        Call BindSwitch("username")
                        Call BindSwitchUser()
                    Else
                        viewFlag = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub BindSwitch(ByVal commandname As String)
            Dim objswitch As New Switch
            Dim objpds As New PagedDataSource
            Dim currpage As Integer
            If Not commandname Is Nothing Then SortOrder = commandname
            ' Toggle sort order
            If Not SortAscending Then
                objswitch.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                objswitch.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If
            lbnext.NavigateUrl = Nothing
            lbprev.NavigateUrl = Nothing
            objswitch.WhereClause = lblsearch.Text
            objpds.DataSource = objswitch.GetSwitchList
            objpds.AllowPaging = True
            objpds.PageSize = PAGE_SIZE
            If Not Request.QueryString("Page") Is Nothing Then
                currpage = Convert.ToInt32(Request.QueryString("Page"))
            Else
                currpage = 1
            End If

            objpds.CurrentPageIndex = currpage - 1
            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If
            If Not objpds.IsFirstPage Then
                Dim nSearch As Integer
                If bSearch = False Then
                    nSearch = 0
                    lbprev.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage - 1) + "&bSearch=" + nSearch.ToString
                Else
                    nSearch = 1
                    lbprev.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage - 1) + "&bSearch=" + nSearch.ToString
                End If
            End If
            If Not objpds.IsLastPage Then
                Dim nSearch As Integer
                If bSearch = False Then
                    nSearch = 0
                    lbnext.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage + 1) + "&bSearch=" + nSearch.ToString
                Else
                    nSearch = 1
                    lbnext.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage + 1) + "&bSearch=" + nSearch.ToString
                End If

            End If
            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;&nbsp;Of&nbsp;&nbsp;" & objpds.PageCount
            dlswitch.DataSource = objpds
            dlswitch.DataBind()
        End Sub
        Private Sub BindSwitchUser()
            Dim objswitch As New Switch
            ddlswitch.DataSource = objswitch.GetSwitch(True)
            ddlswitch.DataBind()
        End Sub
        Public Function BindSwitchCustoer(ByVal clsid As Integer) As SqlDataReader
            Dim objswitch As New Switch
            objswitch.Clsid = clsid
            Return objswitch.GetSwitchCustomer
        End Function
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim objComm As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                If Convert.ToInt32(ddlswitch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where clsid=" & ddlswitch.SelectedItem.Value) Else strQuery.Append(" and clsid=" & ddlswitch.SelectedItem.Value)
                End If
                lblsearch.Text = strQuery.ToString
                Call BindSwitch(Nothing)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub dlswitch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlswitch.ItemDataBound
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim clsid As String
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    clsid = CType(e.Item.FindControl("hdnnetworkid"), Label).Text
                    hledit.NavigateUrl = "securityPermission.aspx?flg=2&uid=" & Session("Userid") & "&clsid=" & clsid
                Case ListItemType.AlternatingItem
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    clsid = CType(e.Item.FindControl("hdnnetworkid"), Label).Text
                    hledit.NavigateUrl = "securityPermission.aspx?flg=2&uid=" & Session("Userid") & "&clsid=" & clsid
            End Select
        End Sub
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            Call TrapError(ErrNo, ErrMessage, ErrSource)
            ObjCommon.Dispose()
        End Sub 'TrapError
        '*****************************************************************************
        'TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Try
                Dim imgbtn As ImageButton = CType(sender, ImageButton)
                Image_Name = imgbtn.CommandArgument
                Call BindSwitch(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Try
                Dim imgbtn As LinkButton = CType(sender, LinkButton)
                Image_Name = imgbtn.CommandArgument
                Call BindSwitch(imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe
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
    End Class

End Namespace
