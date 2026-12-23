Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer


Namespace BASS

    'Public Class employeepin
    Public Class employeepin

        Inherits System.Web.UI.Page

        Private ViewFlag As Boolean
        Private Image_Name As String = Nothing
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
            Dim RetValue As Integer
            Master.Page.Title = "Employee Pin Allocation"
            Try
                Txtfname.Focus()

                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("employeepin.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Dgemployeepin.CurrentPageIndex = 0
                            Dgemployeepin.PagerStyle.Mode = PagerMode.NumericPages
                            Dgemployeepin.PageSize = PAGE_SIZE
                            Dgemployeepin.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            bindbranch()
                            ddlbranch.ClearSelection()
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call Bindemployeepin("employeeid")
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
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad
        Private Overloads Sub Bindemployeepin(ByVal ComandName As String)

            Dim Objemployeepin As New BrinksArya.BusinessLogicLayer.EmployeePin
            Try
                Objemployeepin.WhereClause = lblsearch.Text 
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    Objemployeepin.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    Objemployeepin.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                Dim GetVeh As ArrayList = Objemployeepin.GetEmployeePin(False)

                Dgemployeepin.DataSource = GetVeh
                Dgemployeepin.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(Dgemployeepin.PageCount, Dgemployeepin.CurrentPageIndex, GetVeh.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objemployeepin.Dispose()
            End Try
        End Sub 'Bindemployeepin
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgemployeepin_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles Dgemployeepin.PageIndexChanged
            Dgemployeepin.CurrentPageIndex = e.NewPageIndex
            Call Bindemployeepin(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgemployeepin_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles Dgemployeepin.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim pinid As Integer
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
                        'pinid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                        pinid = Dgemployeepin.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editemployeepin.aspx?flg=2&id=" & pinid
                    Case (ListItemType.AlternatingItem)
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        pinid = Dgemployeepin.DataKeys(e.Item.ItemIndex)
                        'pinid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editemployeepin.aspx?flg=2&id=" & pinid
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgemployeepin_ItemDataBound
        Public Sub dgemployeepin_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles Dgemployeepin.DeleteCommand
            Dim pinid As Integer
            'pinid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            pinid = Dgemployeepin.DataKeys(e.Item.ItemIndex)
            Dim Objemployeepin As New BrinksArya.BusinessLogicLayer.EmployeePin
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objemployeepin.pinid = pinid
                ExceptionId = Objemployeepin.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindemployeepin(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objemployeepin.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgemployeepin_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindemployeepin(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindemployeepin(imgbtn.CommandName)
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
            Dgemployeepin.CurrentPageIndex = 0
            Try
                strQuery.Append(Session("BRANCH_IDS"))
                ' Search on Location
                If ddlbranch.SelectedValue > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid = '" & ObjCommon.StringHandler(ddlbranch.SelectedValue.ToString) & "'") Else strQuery.Append(" and branchid = '" & ObjCommon.StringHandler(ddlbranch.SelectedValue.ToString) & "'")
                End If

                If Not Txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE fname like '%" & ObjCommon.StringHandler(Txtfname.Text) & "%'") Else strQuery.Append(" and fname like '%" & ObjCommon.StringHandler(Txtfname.Text) & "%'")
                End If
                'If Not txtfname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE Branch like '%" & ObjCommon.StringHandler(txtemployeepincode.Text) & "%'") Else strQuery.Append(" and employeepincode like '%" & ObjCommon.StringHandler(txtemployeepincode.Text) & "%'")
                'End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindemployeepin(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Sub bindbranch()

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

        Private Sub dgemployeepin_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles Dgemployeepin.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
