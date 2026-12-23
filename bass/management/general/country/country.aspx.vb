'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\general\country\Stub_country_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\general\country\country.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/12/2005
'Modified By    : VishalSingh
'Modified On    : 09/14/2005
'Path           : /masters/country.aspx
'Version        : 1.0
'Description    : This is a source code file of UI country.aspx.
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

    'Public Class country
    Public Class country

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
            Master.Page.Title = "Country"
            Try
                Txtcountrycode.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("country.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            '  SortOrder = "order by countryname"
                            Dgcountry.CurrentPageIndex = 0
                            Dgcountry.PagerStyle.Mode = PagerMode.NumericPages
                            Dgcountry.PageSize = PAGE_SIZE
                            Dgcountry.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call Bindcountry("countryname")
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
        Private Overloads Sub Bindcountry(ByVal ComandName As String)
            Dim ObjCountry As New BrinksArya.BusinessLogicLayer.country

            ObjCountry.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                ObjCountry.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                ObjCountry.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = ObjCountry.Getcountry

            Dgcountry.DataSource = GetVeh
            Dgcountry.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Dgcountry.PageCount, Dgcountry.CurrentPageIndex, GetVeh.Count)
            ObjCountry.Dispose()
           
        End Sub 'BindCountry
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgcountry_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcountry.PageIndexChanged
            dgcountry.CurrentPageIndex = e.NewPageIndex
            Call Bindcountry(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgcountry_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcountry.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim countryid As Integer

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
                    countryid = Dgcountry.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editcountry.aspx?flg=2&id=" & countryid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    countryid = Dgcountry.DataKeys(e.Item.ItemIndex)
                    'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editcountry.aspx?flg=2&id=" & countryid
            End Select
           
        End Sub 'dgcountry_ItemDataBound
        Public Sub dgcountry_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcountry.DeleteCommand
            Dim countryid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            countryid = dgcountry.DataKeys(e.Item.ItemIndex)
            Dim ObjCountry As New BrinksArya.BusinessLogicLayer.country
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                ObjCountry.countryId = countryid
                ExceptionId = ObjCountry.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindcountry(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjCountry.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgcountry_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindcountry(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindcountry(imgbtn.CommandName)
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



        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dgcountry.CurrentPageIndex = 0
            Try
                Me.Dgcountry.CurrentPageIndex = 0
                If Not txtcountry.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countryname like '%" & ObjCommon.StringHandler(txtcountry.Text) & "%'") Else strQuery.Append(" and countryname like '%" & ObjCommon.StringHandler(txtcountry.Text) & "%'")
                End If
                If Not txtcountrycode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countrycode like '%" & ObjCommon.StringHandler(txtcountrycode.Text) & "%'") Else strQuery.Append(" and countrycode like '%" & ObjCommon.StringHandler(txtcountrycode.Text) & "%'")
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindcountry(Nothing)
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

        Private Sub dgcountry_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcountry.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
