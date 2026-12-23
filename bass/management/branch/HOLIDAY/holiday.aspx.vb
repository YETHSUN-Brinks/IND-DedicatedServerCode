'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\branch\holiday\Stub_holiday_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\branch\holiday\holiday.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS


    'Public Class Holiday
    Public Class Holiday

        Inherits System.Web.UI.Page
        Protected WithEvents ddlbranch As DropDownList
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean = True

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

            Master.Page.Title = "Holiday"
            Try
                txtHoliday.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("Holiday.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = False
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by routeno"
                            dgholiday.CurrentPageIndex = 0
                            dgholiday.PagerStyle.Mode = PagerMode.NumericPages
                            dgholiday.PageSize = PAGE_SIZE
                            dgholiday.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call bindholiday("holiday")
                            Call BindYear()
                        Else
                            ViewFlag = False
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub BindYear()
            Dim BaseYear As Integer = 2010

            For i As Integer = BaseYear To Date.Now().Year()
                Me.ddlyear.Items.Insert(0, New ListItem(i, i))
            Next

        End Sub
        Private Overloads Sub bindholiday(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Holiday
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
            'Obj.OrderBy = " order by hdate"
            Dim GetAtmrouteno As ArrayList = Obj.GetHoliday
            dgholiday.DataSource = GetAtmrouteno
            dgholiday.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgholiday.PageCount, dgholiday.CurrentPageIndex, GetAtmrouteno.Count)
            Obj.Dispose()
        End Sub 'BindATM
        Public Function ConvertToDate(ByVal dt As String) As String
            Dim obj As New BrinksArya.BusinessLogicLayer.Common
            Return obj.getBritishFormatDate(dt)
            obj.Dispose()
        End Function

        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgholiday_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgholiday.PageIndexChanged
            dgholiday.CurrentPageIndex = e.NewPageIndex
            Call bindholiday(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgholiday_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgholiday.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim Routeid As Integer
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
                    Routeid = dgholiday.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editholiday.aspx?flg=2&id=" & Routeid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    Routeid = dgholiday.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editholiday.aspx?flg=2&id=" & Routeid
            End Select
        End Sub 'dgatm_ItemDataBound
        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgholiday.DeleteCommand
            Dim Obj As New BrinksArya.BusinessLogicLayer.Holiday
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.holidayid = dgholiday.DataKeys(e.Item.ItemIndex)
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call bindholiday(Nothing)  ' Binds the datagrid with remainig record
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
            Call bindholiday(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call bindholiday(imgbtn.CommandName)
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
                dgholiday.CurrentPageIndex = 0
                ' Search on Location

                If Not txtHoliday.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE holiday like '%" & ObjCommon.StringHandler(txtHoliday.Text) & "%'") Else strQuery.Append(" and holiday like '%" & ObjCommon.StringHandler(Me.txtHoliday.Text) & "%'")
                End If

                If strQuery.Length = 0 Then strQuery.Append(" where datepart(year,hdate) = " & Me.ddlyear.SelectedItem.Value) Else strQuery.Append(" and datepart(year,hdate) = " & Me.ddlyear.SelectedItem.Value)


                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                If dgholiday.CurrentPageIndex > 0 Then dgholiday.CurrentPageIndex = 0
                Call bindholiday(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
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
    End Class

End Namespace
