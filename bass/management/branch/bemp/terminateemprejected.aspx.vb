Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Public Class terminateemprejected
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txtdepartmentid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtcode As System.Web.UI.WebControls.TextBox
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents DataGrid1 As DataGrid
        Protected WithEvents lbDepartmentid As LinkButton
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
            Dim RetValue As Integer
            Master.Page.Title = "Terminate Rejected Employee "
            Try

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("emprejected.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Session("IsApproveAllowed") = (RetValue And 16) / 16
                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            dgbranchemployees.CurrentPageIndex = 0
                            dgbranchemployees.PagerStyle.Mode = PagerMode.NumericPages
                            dgbranchemployees.PageSize = PAGE_SIZE
                            dgbranchemployees.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call bindbranch()
                            'If ddlbranch.Items.Count = 2 Then
                            ddlbranch.ClearSelection()
                            If Not Request.QueryString("flg") = 6 Then
                                If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                            End If

                            'End If
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId"))

                            If Request.QueryString("flg") = 6 Then
                                lblsearch.Text = Session("BRANCH_IDS")
                            Else
                                lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            End If

                            Call Bindbranchemployees("fname")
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
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub
        Public Function CheckApprive(ByVal isapprove As Integer) As Boolean
            If isapprove = 0 Then
                Return True
            Else
                Return False
            End If
        End Function

        Private Overloads Sub Bindbranchemployees(ByVal ComandName As String)
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
            Try
                
                Objbranchemployees.WhereClause = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    Objbranchemployees.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    Objbranchemployees.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                Dim GetVeh As ArrayList = Objbranchemployees.GetTerminateEmpRejected

                dgbranchemployees.DataSource = GetVeh
                dgbranchemployees.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgbranchemployees.PageCount, dgbranchemployees.CurrentPageIndex, GetVeh.Count)

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objbranchemployees.Dispose()
            End Try
        End Sub 'Bindbranchemployees

        '********************************************************************
        'dgbranchemploees_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgbranch_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgbranchemployees.PageIndexChanged
            dgbranchemployees.CurrentPageIndex = e.NewPageIndex
            Call Bindbranchemployees(Nothing)
        End Sub 'dgbranchemployees_PageIndexChanged
        Private Sub dgbranch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgbranchemployees.ItemDataBound

            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit, hlapprove As HyperLink
            Dim hladd As HyperLink
            Dim employeeid As Integer

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    hladd.ToolTip = ADD_RECORD
                    hladd.Visible = False
                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirmDelete();")
                    employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "terminateemployees.aspx?flg=5&id=" & employeeid

                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirmDelete   ();")
                    employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "terminateemployees.aspx?flg=5&id=" & employeeid
            End Select

        End Sub

        '*******************************************************************************************************
        'dgbranchemployees_DeleteCommand() soubroutine delete the selected record
        '********************************************************************************************************
        Public Sub dgbranch_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgbranchemployees.DeleteCommand
            Dim employeeid As Integer
            Dim BassMst As MPBASSMain = Me.Master
            'employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            employeeid = dgbranchemployees.DataKeys(e.Item.ItemIndex)
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                'Get the Department id of the record to be deleted
                Objbranchemployees.employeeid = employeeid
                Objbranchemployees.Flg = 0
                ExceptionId = Objbranchemployees.CancelEmployee
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindbranchemployees(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjCommon.UpdateXml("BaXml/TerminateEmpReject.xml", "V_TerminateEmpRejectStatus")
                ObjCommon.UpdateXml("BaXml/TerminateEmpApprove.xml", "V_EmpTerminateApproveStatus")

                'Dim uc = CType(BassMst.FindControl("approveatm1"), UserControl)
                'uc.DisabledStatus1("hlempterminaterej")
                'uc.GetEmpTerminateApproveXml()
                'uc.GetUpdateCounter("BaXml/TerminateEmpReject.xml", "Term Emp Reject-", "hlempterminaterej")

                Dim uc As New approvalstatus
                uc.DisabledStatus1("hlempterminaterej")
                uc.GetEmpTerminateApproveXml()
                uc.GetUpdateCounter("BaXml/TerminateEmpReject.xml", "Term Emp Reject-", "hlempterminaterej")

                Objbranchemployees.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgbranchemployees_DeleteCommand
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindbranchemployees(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindbranchemployees(imgbtn.CommandName)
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
                dgbranchemployees.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))
                If Not txtempcode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'") Else strQuery.Append(" and employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'")
                End If
                If Not txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE fname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'") Else strQuery.Append(" and fname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'")
                End If
                'If Not txtlname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE lname like '%" & ObjCommon.StringHandler(txtlname.Text) & "%'") Else strQuery.Append(" and lname like '%" & ObjCommon.StringHandler(txtlname.Text) & "%'")
                'End If

                ' Search on Location
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                    'Else
                    ' If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindbranchemployees(Nothing)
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
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub dgbranchemployees_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgbranchemployees.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
