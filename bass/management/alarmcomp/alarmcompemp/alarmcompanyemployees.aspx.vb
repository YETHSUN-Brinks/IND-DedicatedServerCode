'*******************************************************************
'Created By     : VishalSingh
'Created On     : 10/25/2005
'Modified By    : VishalSingh
'Modified On    : 10/25/2005
'Path           : /masters/techcompanyemployees.aspx
'Version        : 1.0
'Description    : This is a source code file of UI techcompanyemployees.aspx.
'Copyright      : Binks Arya India Pvt. Ltd.
'*******************************************************************

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Public Class alarmcompanyemployees
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txtdepartmentid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranch As System.Web.UI.WebControls.TextBox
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

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            Dim RetValue As Integer
            Master.Page.Title = "Alarm Company Employees"
            Try
                If Not Page.IsPostBack Then

                    txtalarmcompanyemp.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("alarmcompanyemployees.aspx")

                    
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlalarmcompany.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            

                            SortOrder = "order by alarmcompanyemp"
                            dgalarmcompemp.CurrentPageIndex = 0
                            dgalarmcompemp.PagerStyle.Mode = PagerMode.NumericPages
                            dgalarmcompemp.PageSize = PAGE_SIZE
                            dgalarmcompemp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call alarmcompany()
                            Call BindAlarmCompEmp("alarmcompanyemp")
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

        Private Overloads Sub BindAlarmCompEmp(ByVal ComandName As String)
            Dim ObjAlarmCompEmp As New BrinksArya.BusinessLogicLayer.AlarmCompEmp
            ObjAlarmCompEmp.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                ObjAlarmCompEmp.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                ObjAlarmCompEmp.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetVeh As ArrayList = ObjAlarmCompEmp.GetAlarmCompanyEmp
            dgalarmcompemp.DataSource = GetVeh
            dgalarmcompemp.DataBind()
            ObjAlarmCompEmp.Dispose()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgalarmcompemp.PageCount, dgalarmcompemp.CurrentPageIndex, GetVeh.Count)
        End Sub 'BindAlarmCompEmp
        Public Sub alarmcompany()

            Dim Objalarmcompany As New BASS.BrinksArya.BusinessLogicLayer.alarmCompany
            ddlalarmcompany.DataSource = Objalarmcompany.GetalarmCompany(True)
            ddlalarmcompany.DataBind()
            Objalarmcompany.Dispose()
            
        End Sub

        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgalarmcompemp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgalarmcompemp.PageIndexChanged
            dgalarmcompemp.CurrentPageIndex = e.NewPageIndex
            Call BindAlarmCompEmp(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgalarmcompemp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgalarmcompemp.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim AlarmCompEmpid As Integer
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
                    'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    AlarmCompEmpid = dgalarmcompemp.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editalarmcompanyemployees.aspx?flg=2&id=" & AlarmCompEmpid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    AlarmCompEmpid = dgalarmcompemp.DataKeys(e.Item.ItemIndex)
                    'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editalarmcompanyemployees.aspx?flg=2&id=" & AlarmCompEmpid
            End Select
        End Sub 'dgalarmcompemp_ItemDataBound
        Public Sub dgalarmcompemp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgalarmcompemp.DeleteCommand
            Dim AlarmCompEmpid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            AlarmCompEmpid = dgalarmcompemp.DataKeys(e.Item.ItemIndex)
            Dim ObjAlarmCompEmp As New BrinksArya.BusinessLogicLayer.AlarmCompEmp
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                ObjAlarmCompEmp.alarmcompanyempid = AlarmCompEmpid
                ExceptionId = ObjAlarmCompEmp.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindAlarmCompEmp(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjAlarmCompEmp.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgalarmcompemp_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAlarmCompEmp(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAlarmCompEmp(imgbtn.CommandName)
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
                dgalarmcompemp.CurrentPageIndex = 0
                ' Search on Location
                If Not Me.txtalarmcompanyemp.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE alarmcompanyemp like '%" & ObjCommon.StringHandler(Me.txtalarmcompanyemp.Text) & "%'") Else strQuery.Append(" and AlarmCompEmp like '%" & ObjCommon.StringHandler(Me.txtalarmcompanyemp.Text) & "%'")
                End If


                ' Search on Location
                If Convert.ToInt32(ddlalarmcompany.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE alarmcompanyid=" & ObjCommon.StringHandler(ddlalarmcompany.SelectedItem.Value)) Else strQuery.Append(" and alarmcompanyid =" & ObjCommon.StringHandler(ddlalarmcompany.SelectedItem.Value))
                    
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindAlarmCompEmp(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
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
    End Class
End Namespace
