Imports System
Imports System.Text
Imports System.Data.SqlClient
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS


    Public Class atmRejReason
        Inherits System.Web.UI.Page
        Protected WithEvents ddlbranch As DropDownList
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Private imgpath As String
        Private imagebtn As String = "ibatmReason"
        Protected WithEvents dgatmReason1 As DataList

        Private bSearch As Boolean
        Private Image As String
        Private Image_Name As String = Nothing
        Protected WithEvents PagePosition As pagecount
        Private ViewFlag As Boolean
        Private per_id As Integer
        Protected WithEvents lbnext As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbprev As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents hdnEmailId As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents lblid As System.Web.UI.WebControls.Label
        Private currpage As Integer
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
            Master.Page.Title = "Reject Reason"
            Try
                If Not Page.IsPostBack Then

                    Me.txtatmReason.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmRejReason.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by rejectedreason"
                            lblsearch.Text = " where 1=2"
                            Call BindATMRejReason("rejectedreason")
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
        Private Overloads Sub BindATMRejReason(ByVal ComandName As String)

            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            Dim objpds As New PagedDataSource

            objMr.WhereClause = lblsearch.Text

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objMr.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objMr.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If

            objpds.DataSource = objMr.Get_atmrejectedreason(False)
            objpds.AllowPaging = True

            objpds.PageSize = PAGE_SIZE

            objpds.CurrentPageIndex = currpage - 1
            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If

            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount
            dgatmReason.DataSource = objpds
            dgatmReason.DataBind()

            ViewState("pagecount") = objpds.PageCount

            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                fillpages()
            End If

            dgatmReason.Dispose()
        End Sub
        Private Sub fillpages()
            Dim i As Integer
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub


        'BindATM
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        'Private Sub dgatmReason_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatmReason.PageIndexChanged
        '    'dgatmReason.CurrentPageIndex = e.NewPageIndex
        '    Call BindATMRejReason(Nothing)
        'End Sub 'dgtm_PageIndexChanged

        'Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dgatmReason.DeleteCommand
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.RejectedReason
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Dim ExceptionId As Integer
        '    Dim ErrMsg As String = ""
        '    Try
        '        Obj.rejectedreasonid = dgatmReason.DataKeys(e.Item.ItemIndex)
        '        ExceptionId = Obj.Delete
        '        If ExceptionId < 0 Then
        '            ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
        '        Else
        '            Call BindATMRejReason(Nothing)  ' Binds the datagrid with remainig record
        '        End If
        '    Catch er As Exception
        '        Call TrapError(er)
        '    Finally
        '        Obj.Dispose()
        '        ObjCommon.Dispose()
        '        If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
        '    End Try
        'End Sub      'dgatm_DeleteCommand


        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATMRejReason(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATMRejReason(imgbtn.CommandName)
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
                strQuery.Append("where parentid=0")
                If Not txtatmReason.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" and rejectedreason like '%" & ObjCommon.StringHandler(txtatmReason.Text) & "%'") Else strQuery.Append(" and rejectedreason like '%" & ObjCommon.StringHandler(Me.txtatmReason.Text) & "%'")
                End If
                lblsearch.Text = strQuery.ToString
                Call BindATMRejReason(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Sub bindbranch()
            Try
                Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
                ddlbranch.DataSource = Objbranch.Getbranch(True)
                ddlbranch.DataBind()
                Objbranch.Dispose()

            Catch ex As Exception
                Call TrapError(ex)
            End Try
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

        Private Sub dgatmReason_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dgatmReason.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim atmReasonid As Integer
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
                        atmReasonid = dgatmReason.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmRejReason.aspx?flg=2&id=" & atmReasonid
                    Case (ListItemType.AlternatingItem)
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmReasonid = dgatmReason.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmRejReason.aspx?flg=2&id=" & atmReasonid
                    Case (ListItemType.SelectedItem)
                        cmddel = CType(e.Item.FindControl("cmddel1"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmReasonid = dgatmReason.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit1"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmRejReason.aspx?flg=2&id=" & atmReasonid
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Public Sub dgatmReason1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dgatmReason1.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim atmReasonid As Integer
            Dim lblid As Integer

            Try
                Select Case e.Item.ItemType
                    Case ListItemType.Header
                        If Not Image_Name Is Nothing Then
                            ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                            ibsort.ImageUrl = ".." & Image
                            ibsort.Visible = True
                        End If
                        hladd = CType(e.Item.FindControl("hladd1"), HyperLink)
                        hladd.ToolTip = ADD_RECORD
                        'lblid = CType(e.Item.FindControl("lblid"), Label).Text()
                        ' hladd.NavigateUrl = "editatmRejReason.aspx?status=1&flg=1&id=" & lblid
                    Case ListItemType.Item
                        cmddel = CType(e.Item.FindControl("cmddel2"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmReasonid = CType(e.Item.FindControl("lblrejectedid"), Label).Text
                        hledit = CType(e.Item.FindControl("hledit2"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmRejReason.aspx?status=1&flg=2&id=" & atmReasonid
                    Case (ListItemType.AlternatingItem)
                        cmddel = CType(e.Item.FindControl("cmddel2"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmReasonid = CType(e.Item.FindControl("lblrejectedid"), Label).Text
                        hledit = CType(e.Item.FindControl("hledit2"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmRejReason.aspx?status=1&flg=2&id=" & atmReasonid
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Public Function bindReject(ByVal parentid As Integer) As SqlDataReader
            Dim objatmMr As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            per_id = parentid
            objatmMr.WhereClause = " where parentid=" & parentid
            Return objatmMr.GetRejectReason()
            'dlbc1.DataBind()2543080
            'dlbc1.Dispose()
        End Function
        Public Function navigate() As String
            Dim Url As String
            Url = "editatmRejReason.aspx?status=2&flg=1&id=" & per_id
            Return Url
        End Function
        Private Sub dgatmReason_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dgatmReason.ItemCommand
            If TypeOf e.CommandSource Is LinkButton Then
                Dim cmd As String = CType(e.CommandSource, LinkButton).CommandName
                If cmd = "select" Then
                    CType(source, DataList).SelectedIndex = e.Item.ItemIndex
                Else
                    CType(source, DataList).SelectedIndex = -1
                End If
                Call BindATMRejReason(Nothing)
            End If
            'If TypeOf e.CommandSource Is ImageButton Then
            '    Call mrDelete(e)
            'End If
        End Sub

        Private Sub dgatmReason_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dgatmReason.DeleteCommand
            Dim rejectedreasonid As Integer

            rejectedreasonid = dgatmReason.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RejectedReason
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.rejectedreasonid = rejectedreasonid
                ExceptionId = Obj.Deletes()
                If ExceptionId < 0 Then
                    'Call TrapError(e)
                Else
                    Call BindATMRejReason(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception

            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
            End Try
        End Sub
        Public Sub RejectDelete(ByVal source As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim rejectedreasonid As String

            rejectedreasonid = CType(source, ImageButton).CommandName
            Dim Obj As New BrinksArya.BusinessLogicLayer.RejectedReason
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.rejectedreasonid = rejectedreasonid
                ExceptionId = Obj.Delete()
                If ExceptionId < 0 Then
                    'Call TrapError(e)
                Else
                    Call BindATMRejReason(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception

            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
            End Try

        End Sub
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            BindATMRejReason(Nothing)
        End Sub

    End Class

End Namespace
