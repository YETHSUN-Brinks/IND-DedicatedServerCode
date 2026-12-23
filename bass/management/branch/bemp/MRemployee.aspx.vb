Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Public Class MRemployee
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txtdepartmentid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtcode As System.Web.UI.WebControls.TextBox
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents lbDepartmentid As LinkButton
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents hdnEmailId As System.Web.UI.HtmlControls.HtmlInputHidden
        Private dval As Integer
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
            Master.Page.Title = "Update Master Run Employee "
            Try

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    'RetValue = BassMst.GetPermission("MRemployee.aspx")
                    RetValue = 15

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                           
                            Me.lbltitle.Text = "Update Employee Name In Master Run"
                            Session("IsApproveAllowed") = (RetValue And 16) / 16
                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            dgmr.CurrentPageIndex = 0
                            dgmr.PagerStyle.Mode = PagerMode.NumericPages
                            dgmr.PageSize = PAGE_SIZE
                            dgmr.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            RegisterCloseScript()
                            If Not Request.QueryString("flg") = 6 Then
                                Me.pnlmr.Visible = True
                                Me.pnl1.Visible = False
                                Call bindbranch()
                                ddlbranch.ClearSelection()
                                If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                'lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                                lblsearch.Text = "-1"
                                Call BindTerminateEmployee(Convert.ToInt32(Me.ddlbranch.SelectedItem.Value))
                            Else
                                Me.pnl1.Visible = True
                                Me.pnlmr.Visible = False
                                lblsearch.Text = Request.QueryString("eid")
                                Call GetValues()
                                Call BindNewEmployee()
                            End If
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId"))
                            Call BindMR(Nothing)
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
        Sub BindNewEmployee()
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            obj.WhereClause = " where statusid=36 and branchid=" & Me.hdnbranchid.Value
            Me.ddlnewemployee.DataSource = obj.Getbranchemployees(True)
            Me.ddlnewemployee.DataBind()
            obj.Dispose()
        End Sub
        Sub BindTerminateEmployee(ByVal branchid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            obj.WhereClause = " where statusid=38 and branchid=" & branchid
            Me.ddlterminateemployee.DataSource = obj.Getbranchemployees(True)
            Me.ddlterminateemployee.DataBind()
            obj.Dispose()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
       
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Try
                obj.WhereClause = " where employeeid = " & lblsearch.Text
                itm = obj.Getbranchemployees()
                Me.lblempcode.Text = itm(0).employeecode
                Me.lblempname.Text = itm(0).fname
                Me.lblbranch.Text = itm(0).branchname
                Me.hdnbranchid.Value = itm(0).branchid
            Finally
                obj.Dispose()
                itm = Nothing
            End Try
        End Sub

        Private Overloads Sub BindMR(ByVal ComandName As String)
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim GetVeh As New ArrayList
            Try

                Objbranchemployees.employeeid = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    Objbranchemployees.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    Objbranchemployees.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                GetVeh = Objbranchemployees.GetMRemployee

                dgmr.DataSource = GetVeh
                dgmr.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgmr.PageCount, dgmr.CurrentPageIndex, GetVeh.Count)
                Me.hdnmrcount.Value = GetVeh.Count
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objbranchemployees.Dispose()
            End Try
        End Sub 'Bindbranchemployees

        '********************************************************************
        'dgbranchemploees_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgbranch_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgmr.PageIndexChanged
            Me.dgmr.CurrentPageIndex = e.NewPageIndex
            Call BindMR(Nothing)
        End Sub 'dgbranchemployees_PageIndexChanged
        'Private Sub dgbranch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgmr.ItemDataBound

        '    Dim cmddel As ImageButton
        '    Dim ibsort As ImageButton
        '    Dim hledit, hlapprove As HyperLink
        '    Dim hladd As HyperLink
        '    Dim employeeid As Integer

        '    Select Case e.Item.ItemType
        '        Case ListItemType.Header
        '            If Not Image_Name Is Nothing Then
        '                ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
        '                ibsort.ImageUrl = ".." & Image
        '                ibsort.Visible = True
        '            End If
        '            hladd = CType(e.Item.FindControl("hladd"), HyperLink)
        '            hladd.ToolTip = ADD_RECORD
        '            hladd.Visible = False
        '        Case ListItemType.Item
        '            cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
        '            cmddel.Attributes.Add("onclick", "return getconfirmDelete();")
        '            employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
        '            hledit = CType(e.Item.FindControl("hledit"), HyperLink)
        '            hledit.ToolTip = EDIT_RECORD
        '            hledit.NavigateUrl = "terminateemployees.aspx?flg=5&id=" & employeeid

        '        Case (ListItemType.AlternatingItem)
        '            cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
        '            cmddel.Attributes.Add("onclick", "return getconfirmDelete   ();")
        '            employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
        '            hledit = CType(e.Item.FindControl("hledit"), HyperLink)
        '            hledit.ToolTip = EDIT_RECORD
        '            hledit.NavigateUrl = "terminateemployees.aspx?flg=5&id=" & employeeid
        '    End Select

        'End Sub

        '*******************************************************************************************************
        'dgbranchemployees_DeleteCommand() soubroutine delete the selected record
        '********************************************************************************************************
        'Public Sub dgbranch_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgbranchemployees.DeleteCommand
        '    Dim employeeid As Integer
        '    Dim BassMst As MPBASSMain = Me.Master
        '    'employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
        '    employeeid = dgbranchemployees.DataKeys(e.Item.ItemIndex)
        '    Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Dim ExceptionId As Integer
        '    Dim ErrMsg As String = ""
        '    Try
        '        'Get the Department id of the record to be deleted
        '        Objbranchemployees.employeeid = employeeid
        '        Objbranchemployees.Flg = 0
        '        ExceptionId = Objbranchemployees.CancelEmployee
        '        If ExceptionId < 0 Then
        '            ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
        '        Else
        '            Call Bindbranchemployees(Nothing) ' Binds the datagrid with remainig record
        '        End If
        '    Catch er As Exception
        '        Call TrapError(er)
        '    Finally
        '        ObjCommon.UpdateXml("BaXml/TerminateEmpReject.xml", "V_TerminateEmpRejectStatus")
        '        ObjCommon.UpdateXml("BaXml/TerminateEmpApprove.xml", "V_EmpTerminateApproveStatus")

        '        Dim uc = CType(BassMst.FindControl("approveatm1"), UserControl)
        '        uc.DisabledStatus1("hlempterminaterej")
        '        uc.GetEmpTerminateApproveXml()
        '        uc.GetUpdateCounter("BaXml/TerminateEmpReject.xml", "Term Emp Reject-", "hlempterminaterej")

        '        Objbranchemployees.Dispose()
        '        ObjCommon.Dispose()
        '        If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
        '    End Try
        'End Sub      'dgbranchemployees_DeleteCommand
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindMR(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindMR(imgbtn.CommandName)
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
                dgmr.CurrentPageIndex = 0
                lblsearch.Text = Me.ddlterminateemployee.SelectedItem.Value
                Me.pnl1.Visible = True
                Call GetValues()
                Call BindNewEmployee()
                ' Bind the data grid with filtered records
                Call BindMR(Nothing)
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
            dval = -1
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
        Private Sub dgbranchemployees_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgmr.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Sub SubmitValue()
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Try
                obj.OldAtmOfficerId = Request.QueryString("eid")
                obj.NewAtmOfficerId = Me.ddlnewemployee.SelectedItem.Value
                dval = obj.UpdateMRemployee()
                If dval = 0 Then
                    lblmessage.Text = REC_MODIDIED
                    Me.lbsave.Disabled = True
                ElseIf dval = -1 Then
                    lblmessage.Text = CONTACT_ADMIN
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Protected Sub lbsave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsave.ServerClick
            Call SubmitValue()
        End Sub
        Sub RegisterCloseScript()
            'Dim btncancel As System.Web.UI.HtmlControls.HtmlInputButton
            Me.lbsave.Attributes.Add("OnClick", "return getConfirm();")
            If Not Request.QueryString("flg") = 6 Then
                btncancel.Attributes.Add("onclick", "cancelme('default.aspx');")
            Else
                btncancel.Attributes.Add("onclick", "cancelme('branchemployees.aspx');")
            End If
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindTerminateEmployee(Convert.ToInt32(Me.ddlbranch.SelectedItem.Value))
        End Sub
    End Class

End Namespace
