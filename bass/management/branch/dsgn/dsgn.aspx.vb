
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Imports System.Data.SqlClient


Namespace BASS

    'Public Class BranchHoliday
    Public Class dsgn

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
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents lbnext As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbprev As System.Web.UI.WebControls.HyperLink

        Protected WithEvents lblvenlocid As System.Web.UI.WebControls.Label
        Protected ModuleName As String
        Protected lnkNext As HyperLink
        Private blndetailSort As Boolean
        Private sortrequisitiondtl As String = String.Empty
        Protected lnkPrev As HyperLink
        Private bSearch As Boolean
        Private per_id As Integer
        Protected WithEvents ddlstatus As System.Web.UI.WebControls.DropDownList
        Private imgpath As String
        Private imagebtn As String = "ibdesignation"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents lbDepartmentid As LinkButton
        Protected WithEvents PagePosition As pagecount
        Private ViewFlag As Boolean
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

            Dim RetValue As Integer

            Master.Page.Title = "Designation"
            Try



                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("dsgn.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by employeetype"
                            lblsearch.Text = " where 1=2"
                            Call bindddl()
                            Call Binddesignation("employeetype")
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
        Sub bindddl()

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Obj.OrderBy = " Order by employeetype"
            Obj.WhereClause = " where parentid=0  "
            ddldesg.DataSource = Obj.Getdesignation(True)
            ddldesg.DataBind()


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
        Private Overloads Sub Binddesignation(ByVal ComandName As String)

            Dim obj As New BrinksArya.BusinessLogicLayer.Designation
            Dim objpds As New PagedDataSource
            obj.WhereClause = lblsearch.Text

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If



            objpds.AllowPaging = True
            objpds.DataSource = obj.Getdesignation(False)

            objpds.PageSize = PAGE_SIZE
            objpds.CurrentPageIndex = currpage - 1


            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If

            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;&nbsp;Of&nbsp;&nbsp;" & objpds.PageCount
            dldesg.DataSource = objpds
            dldesg.DataBind()
            ViewState("pagecount") = objpds.PageCount
            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                fillpages()
            End If
            obj.Dispose()
        End Sub
        Private Sub fillpages()
            Dim i As Integer
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub
        Private Sub dldesg_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dldesg.DeleteCommand
            Dim bcid As String = dldesg.DataKeys(e.Item.ItemIndex)
            Dim objbc As New BrinksArya.BusinessLogicLayer.Designation
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                objbc.employeetypeid = bcid

                ExceptionId = objbc.Delete
                If ExceptionId < 0 Then

                Else
                    Call Binddesignation(Nothing)
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                objbc.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
        Protected Sub Deletesubdesignation(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim obj As New BrinksArya.BusinessLogicLayer.Designation
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Dim employeetypeid As String = CType(sender, ImageButton).CommandName
            Try
                obj.employeetypeid = employeetypeid

                obj.Delete()
                If ExceptionId < 0 Then ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Call Binddesignation(Nothing)
            Catch er As Exception
                Call TrapError(er)
            Finally
                obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Private Sub dldesg_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dldesg.ItemCommand

            If TypeOf e.CommandSource Is LinkButton Then
                Dim cmd As String = CType(e.CommandSource, LinkButton).CommandName
                If cmd = "select" Then
                    CType(source, DataList).SelectedIndex = e.Item.ItemIndex
                Else
                    CType(source, DataList).SelectedIndex = -1
                End If
                Call Binddesignation(Nothing)
            End If
        End Sub

        Private Sub dldesg_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dldesg.ItemDataBound
            Dim cmddel As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim employeetypeid As Integer
            Dim ibsort As ImageButton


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
                    employeetypeid = dldesg.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editdsgn.aspx?flg=2&id=" & employeetypeid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    employeetypeid = dldesg.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editdsgn.aspx?flg=2&id=" & employeetypeid
                Case (ListItemType.SelectedItem)
                    cmddel = CType(e.Item.FindControl("cmddel1"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    employeetypeid = dldesg.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit1"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editdsgn.aspx?flg=2&id=" & employeetypeid


            End Select
        End Sub
        Protected Sub dlbc1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemDataBound
            Dim cmdel1 As ImageButton
            Dim hledit As HyperLink
            Dim ibsort As ImageButton
            Dim hladd As HyperLink
            Dim employeetypeid As Integer

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                    hladd = CType(e.Item.FindControl("hladd1"), HyperLink)
                    hladd.ToolTip = ADD_RECORD

                Case ListItemType.Item

                    cmdel1 = CType(e.Item.FindControl("ibdelete1"), ImageButton)
                    cmdel1.Attributes.Add("onclick", "return getconfirm();")
                    hledit = CType(e.Item.FindControl("hledit2"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    employeetypeid = CType(e.Item.FindControl("lblempid"), Label).Text
                    hledit.NavigateUrl = "editdsgn.aspx?status=1&flg=2&id=" & employeetypeid

                Case ListItemType.AlternatingItem
                    cmdel1 = CType(e.Item.FindControl("ibdelete1"), ImageButton)
                    cmdel1.Attributes.Add("onclick", "return getconfirm();")
                    hledit = CType(e.Item.FindControl("hledit2"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    employeetypeid = CType(e.Item.FindControl("lblempid"), Label).Text
                    hledit.NavigateUrl = "editdsgn.aspx?status=1&flg=2&id=" & employeetypeid

            End Select
        End Sub
        Public Function BindSubDesignation(ByVal parentid As Integer) As SqlDataReader
            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.Designation
            per_id = parentid
            objemp.WhereClause = " where parentid=" & parentid
            Return objemp.Getdesg


        End Function
        Public Function navigate() As String
            Dim Url As String
            Url = "editdsgn.aspx?status=2&flg=1&id=" & per_id
            Return Url
        End Function

        Protected Function Bindbrdesignation(ByVal employeetypeid As Integer) As EmpDesgMapCollection
            Dim obj As New BrinksArya.BusinessLogicLayer.EmpDesg
            Dim strQuery As New StringBuilder
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                If strQuery.Length = 0 Then strQuery.Append(" WHERE employeetypeid =" & employeetypeid) Else strQuery.Append(" and employeetypeid=" & employeetypeid)
                obj.WhereClause = strQuery.ToString
                Return obj.GetEmpDesg(False)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Function
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Binddesignation(imgbtn.CommandName)
        End Sub

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Binddesignation(imgbtn.CommandName)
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

                ViewState("currpage") = 0
                ViewState("pagecount") = 0
                ddlpages.Items.Clear()
                strQuery.Append(" where parentid=0  ")
                If Not txtdesg.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" and employeetype like '%" & ObjCommon.StringHandler(txtdesg.Text) & "%'") Else strQuery.Append(" and employeetype like '%" & ObjCommon.StringHandler(txtdesg.Text) & "%'")
                End If

                If Convert.ToInt32(ddldesg.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" and employeetypeid=" & ObjCommon.StringHandler(ddldesg.SelectedItem.Value)) Else strQuery.Append(" and employeetypeid =" & ObjCommon.StringHandler(ddldesg.SelectedItem.Value))
                End If


                lblsearch.Text = strQuery.ToString

                Call Binddesignation(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click



        Public Sub dldesg_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dldesg.ItemCreated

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
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            Binddesignation(Nothing)
        End Sub



    End Class

End Namespace
