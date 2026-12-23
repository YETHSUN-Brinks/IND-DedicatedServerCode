'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\branch\bemp\Stub_branchemployees_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\branch\bemp\branchemployees.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================


Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.IO
Imports System.Data.SqlClient

Namespace BASS
    'Public Class branchemployees


    Public Class branchemployees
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
        Private flg As Integer = 0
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
            Dim RetValue As Int64
            Master.Page.Title = "Employee Details"
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize

            If Convert.ToInt32(Session("IsDeleteAllowed")) = 1 Then
                Dim IsDeleteAllowed As String = "1"
            Else

                Dim IsDeleteAllowed1 As String = "1"
            End If

            Try
                txtempcode.Focus()
                'Call Bindbranchemployees("firstname")
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("branchemployees.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            '/\/\/\/\/\/\\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\'
                            ' Modified By Chetan 11-May-2007
                            flg = Convert.ToInt16(Request.QueryString("flg"))
                            ''''''''''''''''''''''''''''''''''''''''''''''''''''''
                            'Session("IsEditAllowed") = 0
                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            dgbranchemployees.CurrentPageIndex = 0
                            dgbranchemployees.PagerStyle.Mode = PagerMode.NumericPages
                            dgbranchemployees.PageSize = 20 'PAGE_SIZE
                            dgbranchemployees.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call bindagency()
                            Call bindbranch()
                            Call bindstatus()
                            Call BindDesg()
                            Call BindSubDesg(-1)
                            Call BindEmpRoleType()
                            'If ddlbranch.Items.Count = 2 Then
                            ddlbranch.ClearSelection()
                            ' Modified By Chetan 11-May-2007
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not flg = 5 And Not flg = 6 Then
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                            End If
                            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

                            'End If
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId"))
                            If Convert.ToInt16(Request.QueryString("flg")) = 5 Then
                                lblsearch.Text = Session("BRANCH_IDS") & " and isapproved=0 "
                            ElseIf Convert.ToInt16(Request.QueryString("flg")) = 6 Then
                                lblsearch.Text = Session("BRANCH_IDS") & " and isterminate=1 "
                            Else
                                lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            End If


                            Call Bindbranchemployees("firstname")
                        Else
                            ViewFlag = True
                        End If
                    End If

                End If
                If Session("Enable") = 1 Then
                    Bindbranchemployees(Nothing)
                End If

            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub 'Page_Load
        Public Sub BindEmpRoleType()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Dim strRoleType = ""
            If Convert.ToInt32(Session("IsOnRoll")) = 1 Then
                strRoleType = "On Roll"
            Else
                strRoleType = "Off Roll"
            End If
            If Convert.ToInt32(Session("IsOffRoll")) = 1 Then
                strRoleType = "Off Roll"
            Else
                strRoleType = "On Roll"
            End If
            If Convert.ToInt32(Session("IsOnRoll")) = 1 And Convert.ToInt32(Session("IsOffRoll")) = 1 Then
                strRoleType = ""
            Else
                'strRoleType = ""
            End If
            Obj.Emproletype = strRoleType
            Ddlroletype.DataSource = Obj.BindEmpRoleType()
            Ddlroletype.DataTextField = "emproletype"
            Ddlroletype.DataValueField = "emproletype"
            Ddlroletype.DataBind()
            Ddlroletype.Items.Insert(0, New ListItem("--Select--", "0"))
        End Sub
        Public Sub BindDesg()

            'Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            'Obj.WhereClause = " where parentid=0  "
            'Obj.OrderBy = " Order by employeetype"
            'ddldesg.DataSource = Obj.Getdesignation(True)
            'ddldesg.DataBind()

            Dim strQuery As String = ""
            Dim dt1 As New DataTable
            strQuery = "select 0 as ID,'--Select--' as [Role] union select ID,[Role] from T_EmpRole order by ID"
            dt1 = GetDatatable(strQuery)
            If dt1.Rows.Count > 0 Then
                With ddldesg
                    ddldesg.DataSource = dt1
                    .DataTextField = "Role"
                    .DataValueField = "ID"
                    ddldesg.DataBind()

                End With
            End If

        End Sub
        Public Sub BindSubDesg(ByVal employeetypeid As Integer)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Obj.WhereClause = "where parentid=" & employeetypeid
            Obj.OrderBy = " Order by employeetype"
            ddlsubdesg.DataSource = Obj.Getdesignation(True)
            ddlsubdesg.DataBind()
        End Sub
        Public Sub bindagency()
            Dim Objagency As New BASS.BrinksArya.BusinessLogicLayer.Agency
            Objagency.WhereClause = " WHERE isdeleted = 0"
            ddlAgency.DataTextField = "agencyname"
            ddlAgency.DataValueField = "agencyid"
            ddlAgency.DataSource = Objagency.GetAgency()
            ddlAgency.DataBind()
            ddlAgency.Items.Insert(0, New ListItem("--Select--", 0))
            Objagency.Dispose()
        End Sub
        Public Sub bindbranch()
            Dim Objbranch As New Branch
            If ddlAgency.SelectedItem.Value = 1 Then
                Objbranch.WhereClause = " WHERE branchid in (" & Session("branchids") & ")"
            Else
                'Objbranch.WhereClause = "  WHERE branchid in (" & Session("branchids") & ") and agencyid = " & ddlAgency.SelectedItem.Value
                Objbranch.WhereClause = "  WHERE branchid in (" & Session("branchids") & ")"
                Objbranch.OrderBy = " order by branchname"
                ddlbranch.DataSource = Objbranch.GetbranchAgency(True)
                ddlbranch.DataBind()
                Objbranch.Dispose()
                Return
            End If
            Objbranch.OrderBy = " order by branchname"
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindstatus()
            Dim objStatus As New BASS.BrinksArya.BusinessLogicLayer.status
            objStatus.WhereClause = " where parentid=35"
            objStatus.OrderBy = " Order by statusname"
            Me.ddlstatus.DataSource = objStatus.Getallstatus(True)
            Me.ddlstatus.DataBind()


            Me.ddlstatus.Items.FindByText("Terminated").Text = "Resigned"


            objStatus.Dispose()
        End Sub
        Public Function CheckApprive(ByVal isapprove As Integer) As Boolean
            If isapprove = 0 Then
                If Session("IsApproveAllowed") Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        End Function

        Private Overloads Sub Bindbranchemployees(ByVal ComandName As String)
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees

            ' Modified By Chetan 11-May-2007
            Objbranchemployees.WhereClause = lblsearch.Text

            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objbranchemployees.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objbranchemployees.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            'Dim ds As New DataSet
            'ds = Objbranchemployees.GetEmpdetails()
            Dim GetEmp As ArrayList = Objbranchemployees.Getbranchemployees
            dgbranchemployees.DataSource = GetEmp
            dgbranchemployees.DataBind()

            'If ds.Tables(0).Rows.Count > 0 Then
            '    ViewState("dsBindEmpDetails") = ds.Tables(0)
            'Else
            '    ViewState("dsBindEmpDetails") = ""
            'End If

            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgbranchemployees.PageCount, dgbranchemployees.CurrentPageIndex, GetEmp.Count)
            GetEmp.Clear()

            Objbranchemployees.Dispose()

            'For i As Integer = 0 To dgbranchemployees.Items.Count - 1
            '    Dim Button1 As ImageButton = dgbranchemployees.Items(i).FindControl("Button1")
            '    'Dim Button1 As HtmlButton = dgbranchemployees.Items(i).FindControl("Button1")
            '    Dim lblstatusname As Label = dgbranchemployees.Items(i).FindControl("lblstatusname")
            '    If lblstatusname.Text = "Disabled" Then
            '        Button1.Visible = True
            '    Else
            '        Button1.Visible = False
            '    End If
            'Next
            Session("Enable") = 0
        End Sub

        'Protected Sub dgbranchemployees_ItemCommand(source As Object, e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgbranchemployees.ItemCommand
        '    'Dim btn As ImageButton = CType(sender, ImageButton)
        '    Dim CommandName As String = e.CommandName
        '    Dim id As Integer = e.CommandArgument.ToString

        '    Dim url As String = "EmployeeEnableReason.aspx?ID=" & id
        '    Dim s As String = "window.open('" & url + "', 'popup_window', 'width=500,height=200,left=200,top=300,resizable=1');"
        '    ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)

        'End Sub
        Protected Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs)
            Dim btn As ImageButton = CType(sender, ImageButton)
            Dim CommandName As String = btn.CommandName
            Dim id As Integer = btn.CommandArgument.ToString

            Dim url As String = "EmployeeEnableReason.aspx?ID=" & id
            Dim s As String = "window.open('" & url + "', 'popup_window', 'width=500,height=200,left=200,top=300,resizable=1');"
            ClientScript.RegisterStartupScript(Me.GetType(), "script", s, True)
            'ibsearch_Click(sender, e)
           
        End Sub
        'Bindbranchemployees

        '********************************************************************
        'dgbranchemploees_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgbranch_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgbranchemployees.PageIndexChanged
            dgbranchemployees.CurrentPageIndex = e.NewPageIndex
            Call Bindbranchemployees(Nothing)
        End Sub 'dgbranchemployees_PageIndexChanged
       
        Private Sub dgbranch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgbranchemployees.ItemDataBound

            'Dim cmddel As ImageButton
            Dim cmddel As Button
            Dim ibsort, ibenabled As ImageButton
            Dim hledit, hlapprove As HyperLink
            Dim hladd As HyperLink
            Dim employeeid As Integer

            Dim hlterminate As HyperLink
            Dim hlapproveterminate, hleditterminate As HyperLink
			Dim hltransferemp As HyperLink
			 
			 
            Dim lbtnstatus As Label
            lbtnstatus = CType(e.Item.FindControl("lblstatusname"), Label)
            If lbtnstatus Is Nothing Then

                'lbtnstatus.Text = "Resigned"
            Else

                If lbtnstatus.Text = "Terminated" Then
                    lbtnstatus.Text = "Resigned"
                End If

            End If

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
                    cmddel = CType(e.Item.FindControl("cmddel"), Button)

                    'If Convert.ToInt32(Session("IsDeleteAllowed")) = 1 Then
                    '    cmddel.Visible = True
                    'Else
                    '    cmddel.Visible = False
                    'End If
                    'cmddel.Attributes.Add("onclick", "return getconfirm();")
                    employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
					
					
					'Transfer Employee from 1 branch to another Branch 
                    'Added by Aakash Sakpal

                    hltransferemp = CType(e.Item.FindControl("hltransferemp"), HyperLink)
                    hltransferemp.NavigateUrl = "EmployeeTransferDetails.aspx?flg=5&id=" & employeeid

                    'End
					
					
					
					
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranchemployees.aspx?flg=2&id=" & employeeid
                    hlapprove = CType(e.Item.FindControl("hlapprove"), HyperLink)
                    hlapprove.NavigateUrl = "editbranchemployees.aspx?flg=4&id=" & employeeid
                    hlapprove.ToolTip = APPROVE_RECORD

                    hlterminate = CType(e.Item.FindControl("hlterminate"), HyperLink)
                    'hlterminate.Attributes.Add("onclick", "return getconfirmTerminate();")
                    hlterminate.NavigateUrl = "terminateemployees.aspx?flg=1&id=" & employeeid

                    hlapproveterminate = CType(e.Item.FindControl("hlapproveterminate"), HyperLink)
                    'hlapproveterminate.Attributes.Add("onclick", "return getconfirmTerminate();")
                    hlapproveterminate.NavigateUrl = "terminateemployees.aspx?flg=4&id=" & employeeid

                    hleditterminate = CType(e.Item.FindControl("hleditterminate"), HyperLink)
                    hleditterminate.NavigateUrl = "terminateemployees.aspx?flg=2&id=" & employeeid
                    'ibenabled = CType(e.Item.FindControl("Button1"), ImageButton)

                    'Dim url As String = "EmployeeEnableReason.aspx?ID=" & employeeid
                    'Dim s As String = "window.open('" & url + "', 'popup_window', 'width=500,height=200,left=200,top=300,resizable=1');"

                    'ibenabled.Attributes.Add("onclick", s)

                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), Button)
                    'If Convert.ToInt32(Session("IsDeleteAllowed")) = 1 Then
                    '    cmddel.Visible = True
                    'Else
                    '    cmddel.Visible = False
                    'End If
                    'cmddel.Attributes.Add("onclick", "return getconfirm();")
                    employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranchemployees.aspx?flg=2&id=" & employeeid
                    hlapprove = CType(e.Item.FindControl("hlapprove"), HyperLink)
                    hlapprove.NavigateUrl = "editbranchemployees.aspx?flg=4&id=" & employeeid
                    hlapprove.ToolTip = APPROVE_RECORD
					
					 'Transfer Employee from 1 branch to another Branch

                    hltransferemp = CType(e.Item.FindControl("hltransferemp"), HyperLink)
                    hltransferemp.NavigateUrl = "EmployeeTransferDetails.aspx?flg=5&id=" & employeeid

                    'End
					

                    hlterminate = CType(e.Item.FindControl("hlterminate"), HyperLink)
                    ' hlterminate.Attributes.Add("onclick", "return getconfirmTerminate();")
                    hlterminate.NavigateUrl = "terminateemployees.aspx?flg=1&id=" & employeeid

                    hlapproveterminate = CType(e.Item.FindControl("hlapproveterminate"), HyperLink)
                    hlapproveterminate.NavigateUrl = "terminateemployees.aspx?flg=4&id=" & employeeid

                    hleditterminate = CType(e.Item.FindControl("hleditterminate"), HyperLink)
                    hleditterminate.NavigateUrl = "terminateemployees.aspx?flg=2&id=" & employeeid
                    'ibenabled = CType(e.Item.FindControl("Button1"), ImageButton)
                    'Dim url As String = "EmployeeEnableReason.aspx?ID=" & employeeid
                    'Dim s As String = "window.open('" & url + "', 'popup_window', 'width=500,height=200,left=200,top=300,resizable=1');"

                    'ibenabled.Attributes.Add("onclick", s)
            End Select

        End Sub
        'Protected Sub btnCancel_Click(sender As Object, e As System.EventArgs) Handles btnCancel.Click
        '    Call Bindbranchemployees("firstname")
        '    Page.ClientScript.RegisterStartupScript(Me.[GetType](), "CallMyFunction", "HidePopup();", True)
        'End Sub
        'Protected Sub btnDelete_Click(sender As Object, e As System.EventArgs) Handles btnDelete.Click
        '    Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
        '    If txtReason.Text <> [String].Empty Then
        '        'Dim empid As Integer = Convert.ToInt32(Request.QueryString("ID"))
        '        Objbranchemployees.employeeid = hdnEmpid.Value
        '        Objbranchemployees.Reason = txtReason.Text
        '        Objbranchemployees.AddedBy = Session("UserId")
        '        Dim i As Integer = Objbranchemployees.Delete
        '        If (i > 0) Then
        '            Call Bindbranchemployees("firstname")
        '            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), "alertMessage", "alert('Data Deleted Successfully');", True)
        '            'lblMsg.Text = "Data is deleted"
        '        End If
        '    Else
        '        ScriptManager.RegisterStartupScript(Me, Me.[GetType](), "alertMessage", "alert('Please insert Reason');", True)
        '    End If
        'End Sub

        '*******************************************************************************************************
        'dgbranchemployees_DeleteCommand() soubroutine delete the selected record
        '********************************************************************************************************
        Public Sub dgbranch_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgbranchemployees.DeleteCommand
            Dim employeeid As Integer
            'employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            employeeid = dgbranchemployees.DataKeys(e.Item.ItemIndex)

            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Dim cmddel As ImageButton
            Try
                Objbranchemployees.WhereClause = lblsearch.Text
                Dim ds As New DataSet()
                Call Bindbranchemployees(Nothing)
                'ScriptManager.RegisterStartupScript(Me, GetType(String), "New_Window", "window.open('EmployeeDeleteReason.aspx?ID=" + employeeid.ToString() & "', null, 'height=150,width=500,left=400,top=300,status=yes,toolbar=yes,menubar=yes,location=no' );", True)
                'ScriptManager.RegisterStartupScript(Me, GetType(String), "New_Window", "window.open('EmployeeDeleteReason.aspx?ID=" + employeeid.ToString() & "','sdf','height=150,width=500,left=400,top=300,status=yes,toolbar=yes,menubar=yes,location=no' ).focus();", True)
                'ScriptManager.RegisterStartupScript(Me, GetType(String), "New_Window", "openWindow('" + employeeid.ToString() + "')", True)
                'cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                'cmddel.Attributes.Add("OnClientClick", "return OpenWindow('" & employeeid & "');")
                'Dim GetEmp As ArrayList = Objbranchemployees.Getbranchemployees
                'dgbranchemployees.DataSource = GetEmp
                'dgbranchemployees.DataBind()
                'Get the Department id of the record to be deleted
                Objbranchemployees.employeeid = employeeid
                'hdnEmpid.Value = employeeid
                'Page.ClientScript.RegisterStartupScript(Me.[GetType](), "CallMyFunction", "ShowPopup();", True)

                'ExceptionId = Objbranchemployees.Delete
                'If ExceptionId < 0 Then
                '    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                'Else
                '    Call Bindbranchemployees(Nothing) ' Binds the datagrid with remainig record
                'End If
            Catch er As Exception
                Call TrapError(er)
            Finally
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
            btnExporttoexcel.Visible = True
            Try
                'Modofied By Chetan 11-May-2007
                flg = -5
                '''''''''''''''''''''''''''''''''''''''''''

                dgbranchemployees.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))

                If Convert.ToString(Ddlroletype.SelectedItem.Value) <> "0" Then
                    If Ddlroletype.SelectedItem.Value = "On Roll" Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE EmployeeRollType=" & ObjCommon.StringHandler("On Role")) Else strQuery.Append(" and EmployeeRollType like '%" & ObjCommon.StringHandler("On Role") & "%'")
                    ElseIf Ddlroletype.SelectedItem.Value = "Off Roll" Then
                        If strQuery.Length = 0 Then strQuery.Append(" WHERE EmployeeRollType=" & ObjCommon.StringHandler("Off Role")) Else strQuery.Append(" and EmployeeRollType like '%" & ObjCommon.StringHandler("Off Role") & "%'")
                    End If
                End If
                If Not txtempcode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'") Else strQuery.Append(" and employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'")
                End If
                If Not txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE firstname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'") Else strQuery.Append(" and firstname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'")
                End If
                'If Not txtlname.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE lname like '%" & ObjCommon.StringHandler(txtlname.Text) & "%'") Else strQuery.Append(" and lname like '%" & ObjCommon.StringHandler(txtlname.Text) & "%'")
                'End If
                If Convert.ToInt32(ddlAgency.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE V_Employee.agencyid=" & ObjCommon.StringHandler(ddlAgency.SelectedItem.Value)) Else strQuery.Append(" and V_Employee.agencyid =" & ObjCommon.StringHandler(ddlAgency.SelectedItem.Value))
                End If
                ' Search on Location
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                    'Else
                    ' If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
                End If
                If Convert.ToInt32(ddldesg.SelectedItem.Value) > 0 Then
                    'If strQuery.Length = 0 Then strQuery.Append(" where parentid=" & ObjCommon.StringHandler(ddldesg.SelectedItem.Value)) Else strQuery.Append(" and parentid=" & ObjCommon.StringHandler(ddldesg.SelectedItem.Value))

                    If ddldesg.SelectedItem.Text = "N/A" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isnarole=" & 1) Else strQuery.Append(" and isnarole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "Atm Officer" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isatmorole=" & 1) Else strQuery.Append(" and isatmorole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "Loader" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isloaderrole=" & 1) Else strQuery.Append(" and isloaderrole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "Gunman" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isgunmanrole=" & 1) Else strQuery.Append(" and isgunmanrole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "Driver" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isdriverrole=" & 1) Else strQuery.Append(" and isdriverrole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "Sorter" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isSorterrole=" & 1) Else strQuery.Append(" and isSorterrole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "MIS" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isMISrole=" & 1) Else strQuery.Append(" and isMISrole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "Unarmed Guard" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where IsUnArmedRole=" & 1) Else strQuery.Append(" and IsUnArmedRole=" & 1)
                    ElseIf ddldesg.SelectedItem.Text = "Back Office" Then
                        If strQuery.Length = 0 Then strQuery.Append(" where isOthersrole=" & 1) Else strQuery.Append(" and isOthersrole=" & 1)
                    End If

                End If
                If Convert.ToInt32(ddlsubdesg.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where employeetypeid=" & ObjCommon.StringHandler(ddlsubdesg.SelectedItem.Value)) Else strQuery.Append(" and employeetypeid=" & ObjCommon.StringHandler(ddlsubdesg.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlstatus.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where statusid=" & ObjCommon.StringHandler(ddlstatus.SelectedItem.Value)) Else strQuery.Append(" and statusid=" & ObjCommon.StringHandler(ddlstatus.SelectedItem.Value))
                End If

                Dim strRoleType = ""

                If Convert.ToInt32(Session("IsOnRoll")) = 1 And Convert.ToInt32(Session("IsOffRoll")) = 1 Then

                Else
                    If Convert.ToInt32(Session("IsOnRoll")) = 1 Then
                        strRoleType = "On Role"
                        If strQuery.Length = 0 Then strQuery.Append(" where EmployeeRollType=" & ObjCommon.StringHandler(strRoleType)) Else strQuery.Append(" and EmployeeRollType='" & ObjCommon.StringHandler(strRoleType) & "'")
                    Else
                        strRoleType = "Off Role"
                        If strQuery.Length = 0 Then strQuery.Append(" where EmployeeRollType=" & ObjCommon.StringHandler(strRoleType)) Else strQuery.Append(" and EmployeeRollType='" & ObjCommon.StringHandler(strRoleType) & "'")
                    End If
                    'If Convert.ToInt32(Session("IsOffRoll")) = 1 Then
                    '    strRoleType = "Off Role"
                    'Else
                    '    strRoleType = "On Role"
                    'End If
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
        Public Function ChkIsTerminate(ByVal VisibleFlag As Boolean, ByVal statusid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal isapproved As Integer, ByVal isapprovedterminate As Integer) As Boolean
            Dim chk As Boolean
            If VisibleFlag Then
                If statusid = ConfigurationManager.AppSettings("EmpActive") Then
                    If isapproved = 1 Then
                        If isterminate = 0 Then
                            If isapprovedterminate = 0 Then
                                If isterminatereject = 0 Then
                                    chk = True
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If chk = True Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Function ChkIsTerminateApprove(ByVal VisibleFlag As Boolean, ByVal statusid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal isapproved As Integer, ByVal isapprovedterminate As Integer) As Boolean
            Dim chk As Boolean
            If VisibleFlag Then
                If statusid = ConfigurationManager.AppSettings("EmpActive") Then
                    If isapproved = 1 Then
                        If isterminate = 1 Then
                            If isapprovedterminate = 0 Then
                                If isterminatereject = 0 Then
                                    chk = True
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If chk = True Then
                Return True
            Else
                Return False
            End If
        End Function

        Public Function ChkIsApprovedTerminate(ByVal VisibleFlag As Boolean, ByVal isapprovedterminate As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer) As Boolean
            Dim chk As Boolean
            If VisibleFlag Then
                If isterminate = 0 And isterminatereject = 0 Then
                    If isapprovedterminate = 0 Then
                        chk = True
                    End If
                End If
            End If

            If chk = True Then
                Return True
            Else
                Return False
            End If
        End Function
        Protected Sub ddldesg_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddldesg.SelectedIndexChanged
            Call BindSubDesg(ddldesg.SelectedValue)
        End Sub

        Protected Sub ddlAgency_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAgency.SelectedIndexChanged
            'Call bindbranch()
        End Sub

        Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
            ' Verifies that the control is rendered

        End Sub

        Protected Sub btnExporttoexcel_Click(sender As Object, e As System.EventArgs) Handles btnExporttoexcel.Click
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
            'Dim GetEmp As ArrayList = Objbranchemployees.Getbranchemployees


            'If Convert.ToString(ViewState("dsBindEmpDetails")).Length > 0 Then

            Response.ClearContent()
            Response.Buffer = True
            Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "EmployeeDetails.xls"))
            Response.ContentType = "application/ms-excel"
            Dim sw As New StringWriter()
            Dim htw As New HtmlTextWriter(sw)

            Dim dgbranchemployees As New DataGrid()
            dgbranchemployees.AllowPaging = False
            'dgbranchemployees.AllowPaging = False

            Objbranchemployees.WhereClause = lblsearch.Text
            Dim ds As New DataSet()
            ds = Objbranchemployees.GetEmpdetails()
            dgbranchemployees.DataSource = ds
            dgbranchemployees.DataBind()
            'dgbranchemployees.DataSource = GetEmp
            'dgbranchemployees.DataBind()

            'dgbranchemployees.Columns(0).Visible = False
            'For Each row As DataGridItem In dgbranchemployees.Items
            '    row.Cells(0).Visible = False
            'Next
            dgbranchemployees.RenderControl(htw)
            Response.Write(sw.ToString())
            Response.[End]()
            'Else
            'ScriptManager.RegisterClientScriptBlock(Me, Me.[GetType](), "alertMessage", "alert('No Records Found');", True)
            'End If
        End Sub

        Public Function GetDatatable(ByVal strQuery As String) As DataTable

            Dim dt As New DataTable
            Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            'Dim connStr As String = ConfigurationManager.AppSettings("connectionString")

            Dim con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand(strQuery, con)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)

            Return dt
        End Function

        'Public Function ChkViewEnable(ByVal isEditAllowed As Integer, ByVal statusid As Integer) As Boolean
        '    Dim chk As Boolean
        '    If isEditAllowed = 1 And statusid = 102 Then
        '        chk = True
        '    End If

        '    If chk = True Then
        '        Return True
        '    Else
        '        Return False
        '    End If
        'End Function
    End Class
End Namespace
