Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS

    'Public Class atmlandmark
    Public Class atmlandmark

        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton

        Private imgpath As String
        Private imagebtn As String = "ibBranchid"


        Private Image As String
        Private Image_Name As String = Nothing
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
            Master.Page.Title = "Atm Landmark"
            Try
                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then

                    Me.txtatmlandmark.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmLandmark.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by atmnumber"
                            dgatmLandmark.CurrentPageIndex = 0
                            dgatmLandmark.PagerStyle.Mode = PagerMode.NumericPages
                            dgatmLandmark.PageSize = PAGE_SIZE
                            dgatmLandmark.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            'lblsearch.Text = Session("CASH_BRANCH") & " and branchid = " & Session("branchid")
                            bindbranch()
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(0).Selected = True
                            'lblsearch.Text = Session("BRANCH_IDS")
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call BindATMlandmark("branchname")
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
        Private Overloads Sub BindATMlandmark(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmLandmark
            Try
                If lblsearch.Text.Equals("") Then
                    Obj.WhereClause = Session("BRANCH_IDS")
                Else
                    Obj.WhereClause = lblsearch.Text
                End If
                ' Obj.WhereClause = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    Obj.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    Obj.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If

                Dim GetAtmlandmark As ArrayList = Obj.Get_atmLandmark
                dgatmLandmark.DataSource = GetAtmlandmark
                dgatmLandmark.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgatmLandmark.PageCount, dgatmLandmark.CurrentPageIndex, GetAtmlandmark.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Obj.Dispose()
            End Try
        End Sub 'BindATM


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatmlandmark_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatmlandmark.PageIndexChanged
            dgatmlandmark.CurrentPageIndex = e.NewPageIndex
            Call BindATMlandmark(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatmlandmark_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmlandmark.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim atmlandmarkid As Integer
            Try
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
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmlandmarkid = dgatmlandmark.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmLandmark.aspx?flg=2&id=" & atmlandmarkid
                    Case (ListItemType.AlternatingItem)
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmlandmarkid = dgatmlandmark.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmlandmark.aspx?flg=2&id=" & atmlandmarkid
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgatm_ItemDataBound
        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatmlandmark.DeleteCommand
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmLandmark
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.atmLandmarkid = dgatmlandmark.DataKeys(e.Item.ItemIndex)
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindATMlandmark(Nothing)  ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatm_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATMlandmark(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATMlandmark(imgbtn.CommandName)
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
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                dgatmLandmark.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))
                ' Search on Location
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))

                End If

                If Not txtatmlandmark.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE landmarkname like '%" & ObjCommon.StringHandler(txtatmlandmark.Text) & "%'") Else strQuery.Append(" and landmarkname like '%" & ObjCommon.StringHandler(Me.txtatmlandmark.Text) & "%'")
                End If

                If Not txtatmlocation.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE locationname like '%" & ObjCommon.StringHandler(txtatmlocation.Text) & "%'") Else strQuery.Append(" and locationname like '%" & ObjCommon.StringHandler(Me.txtatmlocation.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                If dgatmLandmark.CurrentPageIndex > 0 Then dgatmLandmark.CurrentPageIndex = 0
                Call BindATMlandmark(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Public Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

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

        Private Sub dgatmlandmark_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmlandmark.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
