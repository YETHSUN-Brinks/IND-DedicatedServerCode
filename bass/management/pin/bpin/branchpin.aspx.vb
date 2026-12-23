'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\pin\bpin\Stub_branchpin_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\pin\bpin\branchpin.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
'*******************************************************************
'Created By     : VishalSingh
'Created On     : 10/12/2005
'Modified By    : VishalSingh
'Modified On    : 10/25/2005
'Path           : /masters/BranchPin.aspx
'Version        : 1.0
'Description    : This is a source code file of UI BranchPin.aspx.
'Copyright      : Binks Arya India Pvt. Ltd.
'*******************************************************************
Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer


Namespace BASS

    'Public Class BranchPin
    Public Class BranchPin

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
            Master.Page.Title = "Branch Pin Allocation"
            Try
                ddlbranch.Focus()

                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("BranchPin.aspx")




                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            ' Session("IsEditAllowed") = (RetValue And 4) / 4
                            ' Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            DgBranchPin.CurrentPageIndex = 0
                            DgBranchPin.PagerStyle.Mode = PagerMode.NumericPages
                            DgBranchPin.PageSize = PAGE_SIZE
                            DgBranchPin.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            bindbranch()
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            lblsearch.Text = Session("BRANCH_IDS")
                            Call BindBranchPin("Branchname")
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
        Private Overloads Sub BindBranchPin(ByVal ComandName As String)
            Dim ObjBranchPin As New BrinksArya.BusinessLogicLayer.BranchPin
            Try
                ObjBranchPin.WhereClause = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    ObjBranchPin.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    ObjBranchPin.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                Dim GetVeh As ArrayList = ObjBranchPin.GetBranchPin

                dgBranchPin.DataSource = GetVeh
                dgBranchPin.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgBranchPin.PageCount, dgBranchPin.CurrentPageIndex, GetVeh.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjBranchPin.Dispose()
            End Try
        End Sub 'BindBranchPin
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgBranchPin_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgBranchPin.PageIndexChanged
            dgBranchPin.CurrentPageIndex = e.NewPageIndex
            Call BindBranchPin(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgBranchPin_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgBranchPin.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim BranchPinid As Integer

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
                    'BranchPinid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    BranchPinid = dgBranchPin.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editBranchPin.aspx?flg=2&id=" & BranchPinid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    BranchPinid = dgBranchPin.DataKeys(e.Item.ItemIndex)
                    'BranchPinid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editBranchPin.aspx?flg=2&id=" & BranchPinid
            End Select
            
        End Sub 'dgBranchPin_ItemDataBound
        Public Sub dgBranchPin_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgBranchPin.DeleteCommand
            Dim BranchPinid As Integer
            'BranchPinid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            BranchPinid = dgBranchPin.DataKeys(e.Item.ItemIndex)
            Dim ObjBranchPin As New BrinksArya.BusinessLogicLayer.BranchPin
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                ObjBranchPin.branchpinid = BranchPinid
                ExceptionId = ObjBranchPin.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindBranchPin(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjBranchPin.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgBranchPin_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindBranchPin(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindBranchPin(imgbtn.CommandName)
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
            dgBranchPin.CurrentPageIndex = 0
            Try
                strQuery.Append(session("BRANCH_IDS"))
                ' Search on Location
                If ddlbranch.SelectedItem.Value > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE Branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue.ToString) & "") Else strQuery.Append(" and Branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue.ToString) & "")
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindBranchPin(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click

        Private Sub bindbranch()
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = objbranch.Getbranch(True)
            ddlbranch.DataBind()
            objbranch.Dispose()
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


        Private Sub dgBranchPin_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgBranchPin.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
