
Namespace BASS

    Public Class commodity
        Inherits System.Web.UI.Page
        Private viewflag As Boolean = False
        Private Image_Name As String
        Private Image As String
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
            Master.Page.Title = "Commodity"
            Dim RetValue As Integer
            If Not Page.IsPostBack Then
                Try
                    txtcommodity.Focus()

                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("commodity.aspx")

                    If RetValue <= 0 Then
                        viewflag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            ' Session("IsEditAllowed") = (RetValue And 4) / 4
                            ' Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            '  SortOrder = "order by servicetypename"
                            dgcommodity.CurrentPageIndex = 0
                            dgcommodity.PagerStyle.Mode = PagerMode.NumericPages
                            dgcommodity.PageSize = PAGE_SIZE
                            dgcommodity.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindCommodity("comodityid")
                        Else
                            viewflag = True
                        End If

                    End If
                Catch ex As Exception
                    TrapError(ex)
                Finally

                    If viewflag Then Server.Transfer("../../../Blankpage.aspx")
                End Try
            End If
        End Sub
        Private Sub BindCommodity(ByVal ComandName As String)
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Comodity
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objcomm.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objcomm.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            objcomm.WhereClause = lblsearch.Text
            dgcommodity.DataSource = objcomm.GetV_Comodity(False)
            dgcommodity.DataBind()
            objcomm.Dispose()
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCommodity(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCommodity(imgbtn.CommandName)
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
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click

            lblsearch.Text = "where comodity like '%" & txtcommodity.Text & "%'"

            BindCommodity(Nothing)
        End Sub

        Private Sub dgcommodity_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcommodity.ItemDataBound
            Dim hledit As HyperLink
            Dim lblcomodityid As String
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
                    lblcomodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.NavigateUrl = "editcommodity.aspx?id=" & lblcomodityid & "&flg=2"
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                Case ListItemType.AlternatingItem
                    lblcomodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.NavigateUrl = "editcommodity.aspx?id=" & lblcomodityid & "&flg=2"
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
            End Select
        End Sub

        Private Sub dgcommodity_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcommodity.ItemCommand
            Dim lblcomodityid As Integer
            If CType(e.Item.FindControl("cmddel"), ImageButton).ID = "cmddel" Then
                Dim obj As New BrinksArya.BusinessLogicLayer.Comodity
                lblcomodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                obj.comodityid = lblcomodityid
                If obj.Delete() >= 0 Then
                    BindCommodity(Nothing)
                End If
            End If
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
