'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\atm\atmaccessories\Stub_atmaccessories_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\atm\atmaccessories\atmaccessories.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System.Text
Imports BASS
Namespace BASS

    'Public Class AtmAccessories
    Public Class AtmAccessories
        Inherits System.Web.UI.Page

        Private ViewFlag As Boolean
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
            Dim RetValue As Integer
            Master.Page.Title = "ATM Accessories"
            Try
                If Not Page.IsPostBack Then

                    Me.txtname.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("AtmAccessories.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else

                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            ' Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            dgAccessories.CurrentPageIndex = 0
                            dgAccessories.PagerStyle.Mode = PagerMode.NumericPages
                            dgAccessories.PageSize = PAGE_SIZE
                            dgAccessories.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindAccessories("name")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAccessories(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAccessories(imgbtn.CommandName)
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
        Private Sub BindAccessories(ByVal ComandName As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessories
            Dim getveh As New ArrayList
            Try
                obj.WhereClause = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    obj.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    obj.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                getveh = obj.GetT_AtmAccessories(False)
                dgAccessories.DataSource = getveh
                dgAccessories.DataBind()
                Call PagePosition.PageInfo(dgAccessories.PageCount, dgAccessories.CurrentPageIndex, getveh.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strquery As New StringBuilder
            If txtname.Text <> "" Then
                strquery.Append("where name like '%" & txtname.Text & "%' ")
            End If
            lblsearch.Text = strquery.ToString
            BindAccessories(Nothing)
        End Sub

        Private Sub dgAccessories_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgAccessories.ItemDataBound
            Dim hledit As HyperLink
            Dim aid As String
            Dim cmddel As ImageButton
            Dim hladd As HyperLink
            Dim ibsort As ImageButton
            Select Case e.Item.ItemType

                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    hladd.ToolTip = ADD_RECORD
                Case ListItemType.Item
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    aid = CType(e.Item.FindControl("aid"), Label).Text
                    hledit.NavigateUrl = "editAtmAccessories.aspx?flg=2&id=" & aid
                Case ListItemType.AlternatingItem
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    aid = CType(e.Item.FindControl("aid"), Label).Text
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    hledit.NavigateUrl = "editAtmAccessories.aspx?flg=2&id=" & aid
            End Select
        End Sub

        Private Sub dgAccessories_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgAccessories.ItemCommand
            If TypeOf e.CommandSource Is ImageButton Then
                If CType(e.Item.FindControl("cmddel"), ImageButton).ID = "cmddel" Then
                    Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessories
                    Dim aid As String
                    aid = CType(e.Item.FindControl("aid"), Label).Text
                    obj.accessoriesid = aid
                    If obj.Delete() > 0 Then
                        BindAccessories(Nothing)
                    End If
                End If
            End If
        End Sub

        Private Sub dgAccessories_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgAccessories.PageIndexChanged
            dgAccessories.CurrentPageIndex = e.NewPageIndex
            BindAccessories(Nothing)
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
