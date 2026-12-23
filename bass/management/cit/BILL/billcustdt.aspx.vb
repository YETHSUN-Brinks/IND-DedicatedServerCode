Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS

    Public Class billcustdt
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private bSearch As Boolean
        Private Image As String
        Private Image_Name As String = Nothing
        Private drid As String
        Private currpage As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Protected WithEvents dgbill As DataGrid
        Protected WithEvents PagePosition As pagecount
        Protected WithEvents lbprev As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbnext As System.Web.UI.WebControls.HyperLink
        Protected WithEvents dlbc1 As System.Web.UI.WebControls.DataList
        Protected WithEvents cmddel As System.Web.UI.WebControls.ImageButton




        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Master.Page.Title = "Service Customer Allocation"
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                ddlbillcust.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("billcustdt.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Me.ddlbillcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Call bindbillcust()
                            lblsearch.Text = " where 1=2"
                            'lblsearch.Text = " where branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"
                            Call bindbillcustdt("BillToCustomer")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../../../blankpage.aspx")
            End Try


        End Sub
        Private Sub bindbillcustdt(ByVal ComandName As String)
            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim objpds As New PagedDataSource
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

            objMr.WhereClause = lblsearch.Text
            objpds.DataSource = objMr.GetBillToCustomer(False)
            objpds.AllowPaging = True
            objpds.PageSize = PAGE_SIZE
            objpds.CurrentPageIndex = currpage - 1

            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If

            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount
            dlbc.DataSource = objpds
            dlbc.DataBind()
            dlbc.Dispose()
            ViewState("pagecount") = objpds.PageCount
            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                fillpages()
            End If

            'Call bindrunno(Me.ddlbranch.SelectedValue)
        End Sub
        Private Sub fillpages()
            Dim i As Integer
            For i = 1 To viewstate("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub

        Sub bindbillcust()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            ' Objbranch.WhereClause = session("BRANCH_IDS")
            Objbranch.OrderBy = " Order by billtocustomer"
            Me.ddlbillcust.DataSource = Objbranch.GetCitCustomer(True)
            Me.ddlbillcust.DataBind()

            
        End Sub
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

        Public Function bindBillToCustDt(ByVal billtocustomerid As Integer) As SqlDataReader
            Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            objdr.WhereClause = " where  billtocustomerid=" & billtocustomerid
            Return objdr.GetBillToCustomerDt
        End Function

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call bindbillcustdt(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call bindbillcustdt(imgbtn.CommandName)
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

        Protected Sub BillSrDelete(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)

            Dim Obj As New BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Dim btcdtlid As Integer = CType(sender, ImageButton).CommandName
                Obj.btcdtlid = btcdtlid
                Obj.flag = 1
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call bindbillcustdt(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
        Protected Sub BillToDelete(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs)

            Dim Obj As New BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Dim btcdtlid As Integer = dlbc.DataKeys(e.Item.ItemIndex)
                Obj.btcdtlid = btcdtlid
                Obj.flag = 0
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call bindbillcustdt(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
        Public Sub dlbc1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemDataBound
            Dim cmddel2 As ImageButton

            Select Case e.Item.ItemType

                Case ListItemType.Item
                    cmddel2 = CType(e.Item.FindControl("cmddel2"), ImageButton)
                    cmddel2.Attributes.Add("onclick", "return getconfirm();")
                Case ListItemType.AlternatingItem
                    cmddel2 = CType(e.Item.FindControl("cmddel2"), ImageButton)
                    cmddel2.Attributes.Add("onclick", "return getconfirm();")
            End Select
            
        End Sub

        Private Sub dlbc_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc.ItemCommand
            Try
                If TypeOf e.CommandSource Is ImageButton Then
                    Dim cmd As String = CType(e.CommandSource, ImageButton).AlternateText
                    If cmd = "Delete" Then
                        Call BillToDelete(source, e)
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                viewstate("currpage") = 0
                viewstate("pagecount") = 0
                ddlpages.Items.Clear()
                'Me.dgbill.CurrentPageIndex = 0
                If Convert.ToInt32(Me.ddlbillcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid='" & Objcommon.StringHandler(Me.ddlbillcust.SelectedItem.Value) & "'") Else strQuery.Append(" and billtocustomerid='" & Objcommon.StringHandler(ddlbillcust.SelectedItem.Value) & "'")
                End If
                lblsearch.Text = strQuery.ToString

                Call bindbillcustdt(Nothing)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objcommon.Dispose()
            End Try
        End Sub
        Private Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound
            Dim cmddel As ImageButton

            Dim ibsort As ImageButton


            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")

                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")

            End Select
            
        End Sub
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            viewstate("currpage") = ddlpages.SelectedItem.Text
            bindbillcustdt(Nothing)
        End Sub
    End Class

End Namespace
