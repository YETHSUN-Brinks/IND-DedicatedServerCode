'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\servicecode\servicelock\Stub_servicelock_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\servicecode\servicelock\servicelock.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Data.SqlClient
Imports BASS
Namespace BASS

    'Public Class servicelock
    Public Class servicelock

        Inherits System.Web.UI.Page

        Protected WithEvents dlbc1 As System.Web.UI.WebControls.DataList
        Private Image As String
        Private Image_Name As String = Nothing

        Protected WithEvents lbrequisition As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txtGAN As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtFreight As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtClearing As System.Web.UI.WebControls.TextBox

        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents vsmessage As System.Web.UI.WebControls.ValidationSummary
        Protected WithEvents txtdepartmentid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtfname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtcode As System.Web.UI.WebControls.TextBox

        Protected WithEvents lblvenlocid As System.Web.UI.WebControls.Label
        Protected ModuleName As String
        Protected lnkNext As HyperLink
        Private blndetailSort As Boolean
        Private sortrequisitiondtl As String = String.Empty
        Protected lnkPrev As HyperLink
        Private bSearch As Boolean
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton

        Protected WithEvents lbDepartmentid As LinkButton

        Protected WithEvents PagePosition As pagecount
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

            Try
                Master.Page.Title = "Service Lock"
                ddlinterface.Focus()
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("branchcustomer.aspx")

                   


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            'SortOrder = "order by branchname"

                            Call bindInterface()
                            Call BindServicetype()

                            Call BindServiceLock()
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer(BLANK_PAGE)
            End Try

        End Sub
        Function SortArray() As String
            If Not SortAscending Then
                Image = IMAGE_DOWN
                Return "Order by " & SortOrder & " desc "
            Else
                Image = IMAGE_UP
                Return "Order by " & SortOrder
            End If
        End Function

        Function GetDataReader(ByVal id As Integer) As DataSet
            Dim Query As String
            Query = "select * from v_servicelock"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Sub BindServicetype()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.servicetype
            ddlservice.DataSource = Obj.Getservicetype(True)
            ddlservice.DataBind()
            Obj.Dispose()
        End Sub


        Private Overloads Sub BindServiceLock()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicelock
            lbnext.NavigateUrl = Nothing
            lbprev.NavigateUrl = Nothing

            Dim objpds As New PagedDataSource
            Dim currpage As Integer
            obj.WhereClause = lblsearch.Text

            objpds.DataSource = obj.GetDistServiceLock(False)
            objpds.AllowPaging = True
            objpds.PageSize = PAGE_SIZE

            If Not Request.QueryString("Page") Is Nothing Then
                currpage = Convert.ToInt32(Request.QueryString("Page"))
            Else
                currpage = 1
            End If

            objpds.CurrentPageIndex = currpage - 1
            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1

            End If
            If Not objpds.IsFirstPage Then
                Dim nSearch As Integer
                If bSearch = False Then
                    nSearch = 0
                    lbprev.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage - 1) + "&bSearch=" + nSearch.ToString
                Else
                    nSearch = 1
                    lbprev.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage - 1) + "&bSearch=" + nSearch.ToString
                End If
            End If
            If Not objpds.IsLastPage Then
                Dim nSearch As Integer
                If bSearch = False Then
                    nSearch = 0
                    lbnext.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage + 1) + "&bSearch=" + nSearch.ToString
                Else
                    nSearch = 1
                    lbnext.NavigateUrl = Request.CurrentExecutionFilePath + "?Page=" + Convert.ToString(currpage + 1) + "&bSearch=" + nSearch.ToString
                End If

            End If
            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;&nbsp;Of&nbsp;&nbsp;" & objpds.PageCount
            dlbc.DataSource = objpds
            dlbc.DataBind()
            obj.Dispose()
        End Sub
        Protected Sub DeleteBranchHoliday(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim obj As New BrinksArya.BusinessLogicLayer.servicelock
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Dim servicelockid As String = CType(sender, ImageButton).CommandName
            Try
                obj.servicelockid = servicelockid
                obj.Delete()
                If ExceptionId < 0 Then ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Call BindServiceLock()
            Catch er As Exception
                Call TrapError(er)
            Finally
                obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Private Sub dlbc_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc.ItemCommand
            If e.CommandSource.GetType.ToString = "System.Web.UI.WebControls.LinkButton" Then
                Dim cmd As String = CType(e.CommandSource, LinkButton).CommandName
                Dim senderlist As DataList = CType(source, DataList)
                If cmd = "select" Then
                    senderlist.SelectedIndex = e.Item.ItemIndex
                End If

                Call BindServiceLock()
            End If
            If e.CommandSource.GetType.ToString = "System.Web.UI.WebControls.ImageButton" Then
            End If
        End Sub

        Private Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound
            Dim ibsort As ImageButton
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

            End Select
        End Sub
        Function BindServiceInterFace(ByVal interfaceid As Integer) As ServiceLockCollections
            Dim obj As New BrinksArya.BusinessLogicLayer.servicelock
            Dim strQuery As New StringBuilder
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            obj.WhereClause = " where interfaceid=" & interfaceid
            Return obj.GetServiceLock(False)
        End Function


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

                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property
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
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Convert.ToInt32(ddlinterface.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE interfaceid=" & ddlinterface.SelectedItem.Value) Else strQuery.Append(" and interfaceid =" & ddlinterface.SelectedItem.Value)
                End If

                If Convert.ToInt32(ddlservice.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE servicetypeid=" & ddlservice.SelectedItem.Value) Else strQuery.Append(" and servicetypeid =" & ddlservice.SelectedItem.Value)
                End If

                lblsearch.Text = strQuery.ToString

                Call BindServiceLock()
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click

        Protected Sub dlbc1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemDataBound
            Dim cmdel1 As ImageButton
            Select Case e.Item.ItemType
                Case ListItemType.Item
                    cmdel1 = CType(e.Item.FindControl("ibdelete1"), ImageButton)
                    cmdel1.Attributes.Add("onclick", "return getconfirm();")

                Case ListItemType.AlternatingItem
                    cmdel1 = CType(e.Item.FindControl("ibdelete1"), ImageButton)
                    cmdel1.Attributes.Add("onclick", "return getconfirm();")

            End Select
        End Sub
        Sub bindInterface()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.PrgInterface
            ddlinterface.DataSource = Obj.GetInterface(True)
            ddlinterface.DataBind()
            Obj.Dispose()
        End Sub

        Public Sub dlbc_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemCreated

            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If

        End Sub

        Public Sub dlbc1_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemCreated
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If
        End Sub
    End Class
End Namespace
