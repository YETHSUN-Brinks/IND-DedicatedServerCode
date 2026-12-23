'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/15/2005
'Modified By    : VishalSingh
'Modified On    : 09/15/2005
'Path           : /masters/escalationgroup.aspx
'Version        : 1.0
'Description    : This is a source code file of UI escalationgroup.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS



    Public Class branchescalation
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

        Protected WithEvents txtlevelno As System.Web.UI.WebControls.TextBox
#Region " Web Form Designer Generated Code "
        Protected WithEvents ibDepartmentid As ImageButton
        Private Image As String
        Private Image_Name As String = Nothing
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
            Master.Page.Title = "Escalation Group"
            Try
                If Not Page.IsPostBack Then
                    Txtescalationno.Focus()

                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("escalationgroup.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            '  SortOrder = "order by escalationgroupname"
                            dgescalationgroup.CurrentPageIndex = 0
                            dgescalationgroup.PagerStyle.Mode = PagerMode.NumericPages
                            dgescalationgroup.PageSize = PAGE_SIZE
                            dgescalationgroup.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call bindbranch()
                            ddlbranch.ClearSelection()
                            ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call Bindescalationgroup("escalationno")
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

        End Sub 'Page_Load
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub
        Private Overloads Sub Bindescalationgroup(ByVal ComandName As String)
            Dim Objescalationgroup As New BrinksArya.BusinessLogicLayer.EscalationGroup
            Objescalationgroup.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objescalationgroup.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objescalationgroup.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = Objescalationgroup.Getescalationgroup

            dgescalationgroup.DataSource = GetVeh
            dgescalationgroup.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgescalationgroup.PageCount, dgescalationgroup.CurrentPageIndex, GetVeh.Count)
            Objescalationgroup.Dispose()
        End Sub 'Bindescalationgroup

        '********************************************************************
        'dgbranchemploees_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgbranch_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgescalationgroup.PageIndexChanged
            dgescalationgroup.CurrentPageIndex = e.NewPageIndex
            Call Bindescalationgroup(Nothing)
        End Sub 'dgescalationgroup_PageIndexChanged




        Private Sub dgbranch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgescalationgroup.ItemDataBound

            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim escalationgroupid As Integer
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
                    escalationgroupid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editescalationgroup.aspx?flg=2&id=" & escalationgroupid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    escalationgroupid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editescalationgroup.aspx?flg=2&id=" & escalationgroupid
            End Select


        End Sub

        '*******************************************************************************************************
        'dgescalationgroup_DeleteCommand() soubroutine delete the selected record
        '********************************************************************************************************
        Public Sub dgbranch_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgescalationgroup.DeleteCommand
            Dim escalationgroupid As Integer
            'employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            escalationgroupid = dgescalationgroup.DataKeys(e.Item.ItemIndex)
            Dim Objescalationgroup As New BrinksArya.BusinessLogicLayer.EscalationGroup
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                'Get the Department id of the record to be deleted
                Objescalationgroup.escalationgroupid = escalationgroupid
                ExceptionId = Objescalationgroup.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindescalationgroup(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objescalationgroup.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgescalationgroup_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindescalationgroup(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindescalationgroup(imgbtn.CommandName)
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
                dgescalationgroup.CurrentPageIndex = 0

                If Not Txtescalationno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE escalationno like '%" & ObjCommon.StringHandler(Txtescalationno.Text) & "%'") Else strQuery.Append(" and escalationno like '%" & ObjCommon.StringHandler(Txtescalationno.Text) & "%'")
                End If

                ' Search on Location
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                    'Else
                    ' If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
                End If

                lblsearch.Text = strQuery.ToString


                ' Bind the data grid with filtered records
                Call Bindescalationgroup(Nothing)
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

        Private Sub dgescalationgroup_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgescalationgroup.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace

