'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\branch\branch\Stub_branch_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\branch\branch\branch.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
'*******************************************************************'Created By     : VishalSingh
'Created On     : 
'Modified By    : Shyam Saraf
'Modified On    : 28/10/2005
'Path           : /masters/branch.aspx
'Version        : 
'Description    : 
'Copyright      : Binks Arya India Pvt. Ltd.
'*******************************************************************
Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS
    'Public Class branch
    Public Class branch

        'Inherits branch
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Image_Name As String = Nothing
        Private Image As String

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
            Master.Page.Title = "Branch Details"
            Try
                Txtbranchcode.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("branch.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by branchname"
                            dgbranch.CurrentPageIndex = 0
                            dgbranch.PagerStyle.Mode = PagerMode.NumericPages
                            dgbranch.PageSize = PAGE_SIZE
                            dgbranch.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call Bindbranch("branchname")
                            bindzonename()
                            bindcountryname()
                            ddlcountryname.ClearSelection()
                            ddlcountryname.Items.FindByValue(Session("countryid")).Selected = True
                            bindstatename()
                            bindcityname()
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
        Private Overloads Sub Bindbranch(ByVal ComandName As String)
            Dim Objbranch As New BrinksArya.BusinessLogicLayer.Branch

            If lblsearch.Text.Equals("") Then
                Objbranch.WhereClause = session("BRANCH_IDS")
            Else
                str1 = lblsearch.Text.Substring(6)
                Objbranch.WhereClause = session("BRANCH_IDS") & " and " & str1
            End If

            If Not ComandName Is Nothing Then SortOrder = ComandName

            If Not SortAscending Then
                Objbranch.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objbranch.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = Objbranch.Getbranch
            dgbranch.DataSource = GetArrya
            dgbranch.DataBind()

            Call PagePosition.PageInfo(dgbranch.PageCount, dgbranch.CurrentPageIndex, GetArrya.Count)
            Objbranch.Dispose()
        End Sub 'Bindbranch
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgbranch_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgbranch.PageIndexChanged
            dgbranch.CurrentPageIndex = e.NewPageIndex
            Call Bindbranch(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgbranch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgbranch.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim branchid As Integer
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
                    branchid = dgbranch.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranch.aspx?flg=2&id=" & branchid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    branchid = dgbranch.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranch.aspx?flg=2&id=" & branchid
            End Select
        End Sub 'dgbranch_ItemDataBound
        Public Sub dgbranch_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgbranch.DeleteCommand
            Dim branchid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            branchid = dgbranch.DataKeys(e.Item.ItemIndex)
            Dim Objbranch As New BrinksArya.BusinessLogicLayer.Branch
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objbranch.branchid = branchid
                ExceptionId = Objbranch.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindbranch(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objbranch.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgbranch_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindbranch(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindbranch(imgbtn.CommandName)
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
                dgbranch.CurrentPageIndex = 0
                strQuery.Append(session("BRANCH_IDS"))
                If Convert.ToInt32(ddlzonename.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE zoneid=" & ObjCommon.StringHandler(ddlzonename.SelectedItem.Value)) Else strQuery.Append(" and zoneid =" & ObjCommon.StringHandler(ddlzonename.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlcountryname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=" & ObjCommon.StringHandler(ddlcountryname.SelectedItem.Value)) Else strQuery.Append(" and countryid =" & ObjCommon.StringHandler(ddlcountryname.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlstatename.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value)) Else strQuery.Append(" and stateid =" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlcityname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cityid=" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value)) Else strQuery.Append(" and cityid =" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value))
                End If

                If Not Txtbranchcode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchcode like '%" & ObjCommon.StringHandler(Txtbranchcode.Text) & "%'") Else strQuery.Append(" and branchcode like '%" & ObjCommon.StringHandler(Txtbranchcode.Text) & "%'")
                End If

                If Not txtbranch.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchname like '%" & ObjCommon.StringHandler(txtbranch.Text) & "%'") Else strQuery.Append(" and branchname like '%" & ObjCommon.StringHandler(txtbranch.Text) & "%'")
                End If
                lblsearch.Text = strQuery.ToString

                'If lblsearch.Text.Equals("") Then
                '    lblsearch.Text = session("BRANCH_IDS")
                'Else
                '    lblsearch.Text = strQuery.ToString
                'End If

                ' Bind the data grid with filtered records
                Call Bindbranch("branchname")
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Sub bindzonename()
            Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
            Objzonename.OrderBy = " Order by zonename"
            ddlzonename.DataSource = Objzonename.Get_zone(True)
            ddlzonename.DataBind()
            Objzonename.Dispose()
           
        End Sub
        Sub bindcountryname()


            Dim Objcountryname As New BASS.BrinksArya.BusinessLogicLayer.country
            Objcountryname.OrderBy = " Order by countryname"
            ddlcountryname.DataSource = Objcountryname.Getcountry(True)
            ddlcountryname.DataBind()
            Objcountryname.Dispose()
            
        End Sub
        Sub bindstatename()

            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            Objstatename.OrderBy = " Order by statename"
            ddlstatename.DataSource = Objstatename.Getstate(True)
            ddlstatename.DataBind()
            Objstatename.Dispose()

        End Sub
        Sub bindcityname()

            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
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
        Private Sub dgbranch_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgbranch.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class
End Namespace
