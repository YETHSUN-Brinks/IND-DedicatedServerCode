'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/20/2005
'Modified By    : VishalSingh
'Modified On    : 09/20/2005
'Path           : /masters/problemcode.aspx
'Version        : 1.0
'Description    : This is a source code file of UI problemcode.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer


Namespace BASS

    Public Class custproblemcode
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
            Master.Page.Title = "Customer Problem Decription"
            Try
                Txtproblem.Focus()


                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("CustProblemCode.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            dgcustprobcode.CurrentPageIndex = 0
                            dgcustprobcode.PagerStyle.Mode = PagerMode.NumericPages
                            dgcustprobcode.PageSize = PAGE_SIZE
                            dgcustprobcode.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            bindnetwork()
                            Call Bindproblemcode("problem")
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
        Public Sub bindnetwork()

            Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Customer
            Objnetwork.OrderBy = " Order by customername"
            ddlcust.DataSource = Objnetwork.GetCustomer(True)
            ddlcust.DataBind()
            Objnetwork.Dispose()
            
        End Sub
        Private Overloads Sub Bindproblemcode(ByVal ComandName As String)
            Dim Objproblemcode As New BrinksArya.BusinessLogicLayer.customerproblemcode
            Objproblemcode.WhereClause = lblsearch.Text
            Try
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    Objproblemcode.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    Objproblemcode.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                Dim GetVeh As ArrayList = Objproblemcode.GetCustomerProblemcode

                dgcustprobcode.DataSource = GetVeh
                dgcustprobcode.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgcustprobcode.PageCount, dgcustprobcode.CurrentPageIndex, GetVeh.Count)
                Objproblemcode.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'Bindproblemcode
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgcustprobcode_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcustprobcode.PageIndexChanged
            dgcustprobcode.CurrentPageIndex = e.NewPageIndex
            Call Bindproblemcode(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgcustprobcode_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcustprobcode.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim problemcodeid As Integer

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
                    'problemcodeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    problemcodeid = dgcustprobcode.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editcustprobc.aspx?flg=2&id=" & problemcodeid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    problemcodeid = dgcustprobcode.DataKeys(e.Item.ItemIndex)
                    'problemcodeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editcustprobc.aspx?flg=2&id=" & problemcodeid
            End Select
          
        End Sub 'dgcustprobcode_ItemDataBound
        Public Sub dgcustprobcode_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcustprobcode.DeleteCommand
            Dim custproblemid As Integer
            'problemcodeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            custproblemid = dgcustprobcode.DataKeys(e.Item.ItemIndex)
            Dim Objcustcode As New BrinksArya.BusinessLogicLayer.customerproblemcode
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Objcustcode.customerproblemid = custproblemid
                ExceptionId = Objcustcode.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindproblemcode(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objcustcode.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgcustprobcode_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindproblemcode(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindproblemcode(imgbtn.CommandName)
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
        'SortAscending property is tracked in ViewState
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
            dgcustprobcode.CurrentPageIndex = 0
            Try

                ' Search on Location
                If Not txtproblem.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE problemcode like '%" & ObjCommon.StringHandler(txtproblem.Text) & "%'") Else strQuery.Append(" and problemcode like '%" & ObjCommon.StringHandler(txtproblem.Text) & "%'")
                End If

                If Not txtproblemname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE problem like '%" & ObjCommon.StringHandler(txtproblemname.Text) & "%'") Else strQuery.Append(" and problem like '%" & ObjCommon.StringHandler(txtproblemname.Text) & "%'")
                End If

                If Convert.ToInt32(ddlcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid =" & ObjCommon.StringHandler(ddlcust.SelectedItem.Value)) Else strQuery.Append("  and customerid =" & ObjCommon.StringHandler(ddlcust.SelectedItem.Value))
                End If
                lblsearch.Text = strQuery.ToString

                ' Bind the data grid with filtered records
                Call Bindproblemcode(Nothing)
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

        Private Sub dgcustprobcode_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcustprobcode.ItemCreated
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If
        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        'End Sub 'OnLoad

    End Class

End Namespace
