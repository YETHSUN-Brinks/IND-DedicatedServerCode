Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls

Namespace BASS

    Public Class atmLocation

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
            Master.Page.Title = "Atm Location"
            Try
                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then

                    Me.txtatmLocation.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmLocation.aspx")
                   
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                           
                            SortOrder = "order by atmnumber"
                            dgatmLocation.CurrentPageIndex = 0
                            dgatmLocation.PagerStyle.Mode = PagerMode.NumericPages
                            dgatmLocation.PageSize = PAGE_SIZE
                            dgatmLocation.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = Session("CASH_BRANCH") & " and branchid = " & Session("branchid")
                            bindbranch()
                            ddlbranch.ClearSelection()
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            'lblsearch.Text = session("BRANCH_IDS")
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call BindATMLocation("branchname")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If (ViewFlag) Then Server.Transfer("../../../blankpage.aspx")
            End Try


        End Sub
        Private Overloads Sub BindATMLocation(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmLocation
            Obj.WhereClause = lblsearch.Text
            Try
                If lblsearch.Text.Equals("") Then
                    Obj.WhereClause = Session("BRANCH_IDS")
                Else
                    Obj.WhereClause = lblsearch.Text
                End If

                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    Obj.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    Obj.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If

                Dim GetAtmLocation As ArrayList = Obj.Get_atmLocation
                dgatmLocation.DataSource = GetAtmLocation
                dgatmLocation.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgatmLocation.PageCount, dgatmLocation.CurrentPageIndex, GetAtmLocation.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Obj.Dispose()
            End Try
        End Sub 'BindATM


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatmLocation_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatmLocation.PageIndexChanged
            dgatmLocation.CurrentPageIndex = e.NewPageIndex
            Call BindATMLocation(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatmLocation_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmLocation.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim atmLocationid As Integer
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
                        atmLocationid = dgatmLocation.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmLocation.aspx?flg=2&id=" & atmLocationid
                    Case (ListItemType.AlternatingItem)
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmLocationid = dgatmLocation.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmLocation.aspx?flg=2&id=" & atmLocationid
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgatm_ItemDataBound
        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatmLocation.DeleteCommand
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmLocation
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.Locationid = dgatmLocation.DataKeys(e.Item.ItemIndex)
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindATMLocation(Nothing)  ' Binds the datagrid with remainig record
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
            Call BindATMLocation(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATMLocation(imgbtn.CommandName)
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
                dgatmLocation.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))

                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))

                End If

                If Not txtatmLocation.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE Locationname like '%" & ObjCommon.StringHandler(txtatmLocation.Text) & "%'") Else strQuery.Append(" and Locationname like '%" & ObjCommon.StringHandler(Me.txtatmLocation.Text) & "%'")
                End If


                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                If dgatmLocation.CurrentPageIndex > 0 Then dgatmLocation.CurrentPageIndex = 0
                Call BindATMLocation(Nothing)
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

        Private Sub dgatmLocation_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmLocation.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
