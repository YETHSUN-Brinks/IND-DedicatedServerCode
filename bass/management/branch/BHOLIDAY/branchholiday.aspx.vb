'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\branch\bholiday\Stub_branchholiday_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\branch\bholiday\branchholiday.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS

Namespace BASS

    'Public Class BranchHoliday
    Public Class BranchHoliday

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
        Protected WithEvents ddlstatus As System.Web.UI.WebControls.DropDownList
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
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
            Master.Page.Title = "Holiday Allocation"

            Try
                ddlbranch.Focus()


                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("BranchHoliday.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by branchname"

                            Call bindbranch()
                            ddlbranch.ClearSelection()
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call BindBrHoliday("branchname")
                            Call BindYear()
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

        Function SortArray() As String
            If Not SortAscending Then
                Image = IMAGE_DOWN
                Return "Order by " & SortOrder & " desc "
            Else
                Image = IMAGE_UP
                Return "Order by " & SortOrder
            End If
        End Function

        Private Sub BindYear()
            Dim BaseYear As Integer = 2010

            For i As Integer = BaseYear To Date.Now().Year()
                Me.ddlyear.Items.Insert(0, New ListItem(i, i))
            Next

        End Sub
        Private Overloads Sub BindBrHoliday(ByVal ComandName As String)

            Dim objbrholiday As New BrinksArya.BusinessLogicLayer.BranchHoliday
            Dim objpds As New PagedDataSource

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objbrholiday.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objbrholiday.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            If (viewstate("currpage") = 0) Then
                currpage = 1
                viewstate("currpage") = 1
            Else
                currpage = viewstate("currpage")
            End If


            objbrholiday.WhereClause = lblsearch.Text
            objpds.AllowPaging = True
            objpds.DataSource = objbrholiday.GetHolidayDist

            objpds.PageSize = PAGE_SIZE
            objpds.CurrentPageIndex = currpage - 1


            If (objpds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If

            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;&nbsp;Of&nbsp;&nbsp;" & objpds.PageCount
            dlbc.DataSource = objpds
            dlbc.DataBind()
            viewstate("pagecount") = objpds.PageCount
            If (viewstate("currpage") = 1) Then
                ddlpages.Items.Clear()
                fillpages()
            End If
            objbrholiday.Dispose()
        End Sub
        Private Sub fillpages()
            Dim i As Integer
            For i = 1 To viewstate("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub
        Private Sub dlbc_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc.DeleteCommand
            Dim bcid As String = dlbc.DataKeys(e.Item.ItemIndex)
            Dim objbc As New BrinksArya.BusinessLogicLayer.BranchCustomer
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                objbc.branchcustomerid = bcid

                ExceptionId = objbc.Delete
                If ExceptionId < 0 Then

                Else
                    Call BindBrHoliday(Nothing)
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                objbc.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
        Protected Sub DeleteBranchHoliday(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim obj As New BrinksArya.BusinessLogicLayer.BranchHoliday
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Dim branchholidayid As String = CType(sender, ImageButton).CommandName
            Try
                obj.branchholidayid = branchholidayid

                obj.Delete()
                If ExceptionId < 0 Then ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Call BindBrHoliday(Nothing)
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

                Call BindBrHoliday(Nothing)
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
        Protected Function BindBranchHoliday(ByVal Branchid As Integer) As BranchHolidayColloection
            Try
                Dim obj As New BrinksArya.BusinessLogicLayer.BranchHoliday
                Dim strQuery As New StringBuilder
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid =" & Branchid) Else strQuery.Append(" and branchid=" & Branchid)
                If strQuery.Length = 0 Then strQuery.Append(" WHERE datepart(year,hdate) =" & Me.hdnyear.value) Else strQuery.Append(" and datepart(year,hdate) =" & Me.hdnyear.value)
                obj.OrderBy = " order by hdate"
                obj.WhereClause = strQuery.ToString
                Return obj.GetHoliday(False)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Function

        Public Function ConvertToDate(ByVal dt As String) As String
            Dim obj As New BrinksArya.BusinessLogicLayer.Common
            Return obj.getBritishFormatDate(dt)
            obj.Dispose()
        End Function
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindBrHoliday(imgbtn.CommandName)
        End Sub

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindBrHoliday(imgbtn.CommandName)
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
                strQuery.Append(session("BRANCH_IDS"))
                viewstate("currpage") = 0
                viewstate("pagecount") = 0
                ddlpages.Items.Clear()

                If Not txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE holiday like '%" & ObjCommon.StringHandler(txtfname.Text) & "%'") Else strQuery.Append(" and holiday like '%" & ObjCommon.StringHandler(txtfname.Text) & "%'")
                End If


                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If

                If strQuery.Length = 0 Then strQuery.Append(" where datepart(year,hdate) = " & Me.ddlyear.SelectedItem.Value) Else strQuery.Append(" and datepart(year,hdate) = " & Me.ddlyear.SelectedItem.Value)

                Me.hdnyear.value = Me.ddlyear.SelectedItem.Value

                lblsearch.Text = strQuery.ToString

                Call BindBrHoliday(Nothing)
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
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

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
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            viewstate("currpage") = ddlpages.SelectedItem.Text
            BindBrHoliday(Nothing)
        End Sub



    End Class

End Namespace
