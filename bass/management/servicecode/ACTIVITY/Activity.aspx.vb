
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS


    Public Class Activity
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Private imgpath As String
        'Private imagebtn As String = "ibBranchid"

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
            Master.Page.Title = "Activity"

            Try
                'txtservicegroup.Focus()
                txtActivityName.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("servicegrp.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "activityid"
                            dgservicegroup.CurrentPageIndex = 0
                            dgservicegroup.PagerStyle.Mode = PagerMode.NumericPages
                            dgservicegroup.PageSize = PAGE_SIZE
                            dgservicegroup.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = "where 1=2 "
                            'Call BindLob()
                            Call BindActivity(Nothing)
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
        Private Overloads Sub BindActivity(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Activity
            Try
                Obj.WhereClause = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    SortOrder = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    SortOrder = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If



                Dim GetActivity As ArrayList = Obj.GetActivity(False)
                dgservicegroup.DataSource = GetActivity
                dgservicegroup.DataBind()
                
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgservicegroup.PageCount, dgservicegroup.CurrentPageIndex, GetActivity.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Obj.Dispose()
            End Try
        End Sub 'BindATM
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgservicegroup_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgservicegroup.PageIndexChanged
            dgservicegroup.CurrentPageIndex = e.NewPageIndex
            Call BindActivity(Nothing)
        End Sub 'dgtm_PageIndexChanged
        'Public Sub BindLob()
        '    Dim OjbSG As New BASS.BrinksArya.BusinessLogicLayer.Lob
        '    '  ddllob.DataSource = OjbSG.GetLob(True)
        '    'ddllob.DataBind()
        '    OjbSG.Dispose()

        'End Sub
        Private Sub dgservicegroup_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgservicegroup.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim activityid As Integer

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
                    activityid = dgservicegroup.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "EditActivity.aspx?flg=2&id=" & activityid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    activityid = dgservicegroup.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "EditActivity.aspx?flg=2&id=" & activityid
            End Select

        End Sub 'dgatm_ItemDataBound
        Public Sub dgservicegroup_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgservicegroup.DeleteCommand
            Dim Obj As New BrinksArya.BusinessLogicLayer.Activity
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.Activityid = dgservicegroup.DataKeys(e.Item.ItemIndex)


                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindActivity(Nothing)  ' Binds the datagrid with remainig record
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
            Call BindActivity(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindActivity(imgbtn.CommandName)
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

                Me.dgservicegroup.CurrentPageIndex = 0

                If Not txtActivityName.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE activityname like '%" & ObjCommon.StringHandler(txtActivityName.Text) & "%'") Else strQuery.Append(" and activityname like '%" & ObjCommon.StringHandler(Me.txtActivityName.Text) & "%'")
                End If

                If Not txtActivityCode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE activitycode like '%" & ObjCommon.StringHandler(txtActivityCode.Text) & "%'") Else strQuery.Append(" and activitycode like '%" & ObjCommon.StringHandler(Me.txtActivityCode.Text) & "%'")
                End If

                If Not txtremarks.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE remarks like '%" & ObjCommon.StringHandler(txtremarks.Text) & "%'") Else strQuery.Append(" and remarks like '%" & ObjCommon.StringHandler(Me.txtremarks.Text) & "%'")
                End If

                'If Convert.ToInt32(ddllob.SelectedItem.Value) > 0 Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE lobid=" & ObjCommon.StringHandler(ddllob.SelectedItem.Value)) Else strQuery.Append(" and lobid =" & ObjCommon.StringHandler(ddllob.SelectedItem.Value))
                'End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                If dgservicegroup.CurrentPageIndex > 0 Then dgservicegroup.CurrentPageIndex = 0
                Call BindActivity(Nothing)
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

        Private Sub dgservicegroup_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgservicegroup.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
