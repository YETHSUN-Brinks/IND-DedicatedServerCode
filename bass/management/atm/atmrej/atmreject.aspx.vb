Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Imports System.Data
Namespace BASS
    Public Class atmreject
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txthandedOverdate As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlbank As DropDownList
        Protected WithEvents ddlbranch As DropDownList
        Protected WithEvents ddlisapproved As DropDownList
        Protected WithEvents txtatmreason As System.Web.UI.WebControls.TextBox

        Private Image As String
        Private Image_Name As String = Nothing
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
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

            Try
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Reject Atm"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmreject.aspx")

                    ' ObjAuthorize.PageName = "atmhandedover.aspx"
                    ' ObjAuthorize.UserName = Session("UserName")
                    ' ObjAuthorize.GroupId = Session("GroupId")
                    ' RetValue = ObjAuthorize.GetPermission



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            ' Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by atmnumber"
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            dgatm.DataSource = GetAtmStatus()
                            dgatm.DataBind()

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                'If ViewFlag Then Server.Transfer(BLANK_PAGE)
            End Try


        End Sub
        Private Overloads Sub BindATM(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Obj.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetAtmHandedOver As ArrayList = Obj.Get_atmHandedOver
            dgatm.DataSource = GetAtmHandedOver
            dgatm.DataBind()
            Obj.Dispose()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetAtmHandedOver.Count)
        End Sub 'BindATM


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************

        'dgatm_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)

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

        End Sub 'ibsearch_Click

        Public Sub bindbank()
            Try
                Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.Customer
                ddlbank.DataSource = Objbank.GetCustomer(True)

                ddlbank.DataBind()
                Objbank.Dispose()

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Sub bindbranch()
            Try
                Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
                ddlbranch.DataSource = Objbranch.Getbranch(True)
                ddlbranch.DataBind()
                Objbranch.Dispose()

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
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
        Public Function GetAtmStatus() As DataSet
            Dim connstr As String = "User ID=sa;Password=;Initial Catalog=ebass;Data Source=Software"
            Dim cnn As New SqlConnection(connstr)
            Dim da As New SqlDataAdapter("select * from t_status where parentid=1", cnn)
            Dim ds As New DataSet
            da.Fill(ds, "customers")
            Return ds
        End Function
        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='#ffff33';this.style.cursor='hand'")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
                Dim atmid As Integer
                atmid = dgatm.DataKeys(e.Item.ItemIndex)
                Select Case atmid
                    Case 25
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../ato/atmtakenover.aspx?flg=1&id=" & atmid & "');")
                    Case 26
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aho/atmhandedover.aspx?flg=1&id=" & atmid & "');")
                    Case 27
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../ahold/atmonhold.aspx?flg=1&id=" & atmid & "');")
                    Case 28
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aresume/atmonresume.aspx?flg=1&id=" & atmid & "');")
                    Case 29
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aresume/atmonresume.aspx?flg=1&id=" & atmid & "');")
                    Case 30
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aresume/atmonresume.aspx?flg=1&id=" & atmid & "');")
                End Select

            End If

            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='#ffff33';this.style.cursor='hand'")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
                Dim atmid As Integer
                atmid = dgatm.DataKeys(e.Item.ItemIndex)
                Select Case atmid
                    Case 25
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../ato/atmtakenover.aspx?flg=1&id=" & atmid & "');")
                    Case 26
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aho/atmhandedover.aspx?flg=1&id=" & atmid & "');")
                    Case 27
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../ahold/atmonhold.aspx?flg=1&id=" & atmid & "');")
                    Case 28
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aresume/atmonresume.aspx?flg=1&id=" & atmid & "');")
                    Case 29
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aresume/atmonresume.aspx?flg=1&id=" & atmid & "');")
                    Case 30
                        e.Item.Attributes.Add("onclick", "javascript:window.open('../aresume/atmonresume.aspx?flg=1&id=" & atmid & "');")
                End Select
            End If
        End Sub

        Private Sub dgatm_EditCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.EditCommand

        End Sub
    End Class

End Namespace
