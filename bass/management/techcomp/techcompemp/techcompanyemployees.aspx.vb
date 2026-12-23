'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/23/2005
'Modified By    : VishalSingh
'Modified On    : 09/23/2005
'Path           : /masters/techcompanyemployees.aspx
'Version        : 1.0
'Description    : This is a source code file of UI techcompanyemployees.aspx.
'Copyright      : Binks Arya India Pvt. Ltd.
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer


Namespace BASS

    Public Class techcompanyemployees
        Inherits System.Web.UI.Page
        Private Image_Name As String = Nothing
        Private Image As String
        Private ViewFlag As Boolean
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
            Master.Page.Title = "Technical Co.Employees  Details"
            Try
                txttechcompemp.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("techcompanyemployees.aspx")






                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddltechcompany.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            '  SortOrder = "order by techcompempname"
                            dgtechcompemp.CurrentPageIndex = 0
                            dgtechcompemp.PagerStyle.Mode = PagerMode.NumericPages
                            dgtechcompemp.PageSize = PAGE_SIZE
                            dgtechcompemp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call techcompany()
                            Call Bindtechcompemp("techcompempname")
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
        '   MyBase.OnLoad(e) ' call the base class method
        '  Me.ddltechcompany.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad

        Public sub techcompany()

            Dim Objtechcompany As New BASS.BrinksArya.BusinessLogicLayer.techCompany
            Objtechcompany.OrderBy = " Order by techcompanyname"
            ddltechcompany.DataSource = Objtechcompany.GettechCompany(True)
            ddltechcompany.DataBind()
            Objtechcompany.Dispose()
          
        End Sub
        Private Overloads Sub Bindtechcompemp(ByVal ComandName As String)
            Dim Objtechcompemp As New BrinksArya.BusinessLogicLayer.techcompemp
            Objtechcompemp.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objtechcompemp.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objtechcompemp.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = Objtechcompemp.Gettechcompemp

            dgtechcompemp.DataSource = GetVeh
            dgtechcompemp.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgtechcompemp.PageCount, dgtechcompemp.CurrentPageIndex, GetVeh.Count)
            Objtechcompemp.Dispose()
        End Sub 'Bindtechcompemp
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgtechcompemp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgtechcompemp.PageIndexChanged
            dgtechcompemp.CurrentPageIndex = e.NewPageIndex
            Call Bindtechcompemp(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgtechcompemp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgtechcompemp.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim techcompempid As Integer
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
                    'techcompempid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    techcompempid = dgtechcompemp.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "edittechcompanyemployees.aspx?flg=2&id=" & techcompempid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    techcompempid = dgtechcompemp.DataKeys(e.Item.ItemIndex)
                    'techcompempid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "edittechcompanyemployees.aspx?flg=2&id=" & techcompempid
            End Select
        End Sub 'dgtechcompemp_ItemDataBound
        Public Sub dgtechcompemp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgtechcompemp.DeleteCommand
            Dim techcompempid As Integer
            'techcompempid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            techcompempid = dgtechcompemp.DataKeys(e.Item.ItemIndex)
            Dim Objtechcompemp As New BrinksArya.BusinessLogicLayer.techcompemp
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objtechcompemp.techcompempid = techcompempid
                ExceptionId = Objtechcompemp.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindtechcompemp(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objtechcompemp.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgtechcompemp_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindtechcompemp(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindtechcompemp(imgbtn.CommandName)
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
            dgtechcompemp.CurrentPageIndex = 0
            Try

                ' Search on Location
                If Not txttechcompemp.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE techcompempname like '%" & ObjCommon.StringHandler(txttechcompemp.Text) & "%'") Else strQuery.Append(" and techcompempname like '%" & ObjCommon.StringHandler(txttechcompemp.Text) & "%'")

                End If
                ' Search on Location
                If Convert.ToInt32(ddltechcompany.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE techcompanyid=" & ObjCommon.StringHandler(ddltechcompany.SelectedItem.Value)) Else strQuery.Append(" and techcompanyid =" & ObjCommon.StringHandler(ddltechcompany.SelectedItem.Value))
                    'Else
                    '    `  If strQuery.Length = 0 Then strQuery.Append(" WHERE techcompanyid in (" & Session("techcompanyid") & ")") Else strQuery.Append(" and branchid in (" & Session("techcompanyid") & ")")
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindtechcompemp(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                'ObjCommon.Dispose()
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

        Private Sub dgtechcompemp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgtechcompemp.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
