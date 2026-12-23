'*******************************************************************'Created By     : VishalSingh
'Created On     : 10/04/2005
'Modified By    : VishalSingh
'Modified On    : 10/04/2005
'Path           : /masters/branchescalation.aspx
'Version        : 1.0
'Description    : This is a source code file of UI branchescalation.aspx.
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

    Public Class branchexcalation
        Inherits System.Web.UI.Page
        Private Editflg As String
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton

        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox

        Private imgpath As String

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

            Master.Page.Title = "Rule"
            Try
                'lblsearch.Text = session("BRANCH_IDS")
                Txtescalationno.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("branchescalation.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            '  SortOrder = "order by escalation"
                            dgescalation.CurrentPageIndex = 0
                            dgescalation.PagerStyle.Mode = PagerMode.NumericPages
                            dgescalation.PageSize = PAGE_SIZE
                            dgescalation.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            bindbranch()
                            ddlbranch.ClearSelection()
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call Bindescalation("escalationno")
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
        Private Overloads Sub Bindescalation(ByVal ComandName As String)
            Dim Objescalation As New BrinksArya.BusinessLogicLayer.escalation

            Objescalation.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objescalation.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objescalation.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = Objescalation.Getescalation

            dgescalation.DataSource = GetVeh
            dgescalation.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgescalation.PageCount, dgescalation.CurrentPageIndex, GetVeh.Count)
            Objescalation.Dispose()
           
        End Sub 'Bindescalation
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgescalation_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgescalation.PageIndexChanged
            dgescalation.CurrentPageIndex = e.NewPageIndex
            Call Bindescalation(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgescalation_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgescalation.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim escalationid As Integer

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
                    'escalationid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    escalationid = dgescalation.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranchescalation.aspx?flg=2&id=" & escalationid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    escalationid = dgescalation.DataKeys(e.Item.ItemIndex)
                    'escalationid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranchescalation.aspx?flg=2&id=" & escalationid
            End Select
            
        End Sub 'dgescalation_ItemDataBound
        Public Sub dgescalation_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgescalation.DeleteCommand
            Dim escalationid As Integer
            'escalationid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            escalationid = dgescalation.DataKeys(e.Item.ItemIndex)
            Dim Objescalation As New BrinksArya.BusinessLogicLayer.escalation
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objescalation.escalationId = escalationid
                ExceptionId = Objescalation.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindescalation(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objescalation.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgescalation_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindescalation(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindescalation(imgbtn.CommandName)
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
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                dgescalation.CurrentPageIndex = 0
                ' Search on Location
                'strQuery.Append(Session("BRANCH_IDS"))
                If ddlbranch.SelectedValue > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid = " & ObjCommon.StringHandler(ddlbranch.SelectedValue.ToString) & "") Else strQuery.Append(" and branchid " & ObjCommon.StringHandler(ddlbranch.SelectedValue.ToString) & "")
                End If

                If Not Txtescalationno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE escalationno like '%" & ObjCommon.StringHandler(Txtescalationno.Text) & "%'") Else strQuery.Append(" and escalationno like '%" & ObjCommon.StringHandler(Txtescalationno.Text) & "%'")
                End If
                'If Not txtbranchname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchname like '%" & ObjCommon.StringHandler(txtbranchname.Text) & "%'") Else strQuery.Append(" and branchname like '%" & ObjCommon.StringHandler(txtbranchname.Text) & "%'")
                'End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindescalation(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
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

        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            ddlBranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad

        Private Sub dgescalation_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgescalation.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace

