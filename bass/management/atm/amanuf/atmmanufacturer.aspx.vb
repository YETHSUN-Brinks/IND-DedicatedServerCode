Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS
    'Public Class atmManufacturer
    Public Class atmManufacturer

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
            Master.Page.Title = "Atm Manufacturer"
            Try
                If Not Page.IsPostBack Then

                    Me.TxtatmManufacturercode.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmManufacturer.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlzonename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            ' Session("IsEditAllowed") = (RetValue And 4) / 4
                            ' Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by atmManufacturer"
                            dgatmManufacturer.CurrentPageIndex = 0
                            dgatmManufacturer.PagerStyle.Mode = PagerMode.NumericPages
                            dgatmManufacturer.PageSize = PAGE_SIZE
                            dgatmManufacturer.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindatmManufacturer("atmManufacturer")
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
        Private Overloads Sub BindatmManufacturer(ByVal ComandName As String)
            Dim ObjatmManufacturer As New BrinksArya.BusinessLogicLayer.AtmManufacturer
            Try
                ObjatmManufacturer.WhereClause = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    ObjatmManufacturer.OrderBy = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    ObjatmManufacturer.OrderBy = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If

                Dim GetArrya As ArrayList = ObjatmManufacturer.GetatmManufacturer
                dgatmManufacturer.DataSource = GetArrya
                dgatmManufacturer.DataBind()
                ' Get and Sets the record count and page defenition
                Call PagePosition.PageInfo(dgatmManufacturer.PageCount, dgatmManufacturer.CurrentPageIndex, GetArrya.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjatmManufacturer.Dispose()
            End Try
        End Sub 'BindatmManufacturer
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatmManufacturer_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatmManufacturer.PageIndexChanged
            dgatmManufacturer.CurrentPageIndex = e.NewPageIndex
            Call BindatmManufacturer(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatmManufacturer_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmManufacturer.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim atmManufacturerid As Integer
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
                        atmManufacturerid = dgatmManufacturer.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmManufacturer.aspx?flg=2&id=" & atmManufacturerid
                    Case (ListItemType.AlternatingItem)
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                        atmManufacturerid = dgatmManufacturer.DataKeys(e.Item.ItemIndex)
                        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                        hledit.ToolTip = EDIT_RECORD
                        hledit.NavigateUrl = "editatmManufacturer.aspx?flg=2&id=" & atmManufacturerid
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgatmManufacturer_ItemDataBound
        Public Sub dgatmManufacturer_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatmManufacturer.DeleteCommand
            Dim atmManufacturerid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            atmManufacturerid = dgatmManufacturer.DataKeys(e.Item.ItemIndex)
            Dim ObjatmManufacturer As New BrinksArya.BusinessLogicLayer.AtmManufacturer
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                ObjatmManufacturer.atmManufacturerid = atmManufacturerid
                ExceptionId = ObjatmManufacturer.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindatmManufacturer(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjatmManufacturer.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatmManufacturer_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindatmManufacturer(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindatmManufacturer(imgbtn.CommandName)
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

            Try
                dgatmManufacturer.CurrentPageIndex = 0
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

                If Not TxtatmManufacturercode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmManufacturercode like '%" & ObjCommon.StringHandler(TxtatmManufacturercode.Text) & "%'") Else strQuery.Append(" and atmManufacturercode like '%" & ObjCommon.StringHandler(TxtatmManufacturercode.Text) & "%'")
                End If

                If Not txtatmManufacturer.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmManufacturer like '%" & ObjCommon.StringHandler(txtatmManufacturer.Text) & "%'") Else strQuery.Append(" and atmManufacturer like '%" & ObjCommon.StringHandler(txtatmManufacturer.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindatmManufacturer("atmManufacturer")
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
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            'Server.Transfer(ERROR_PAGE)
			Server.Transfer("../../../Blankpage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer("../../../Blankpage.aspx")
			'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Public Sub bindzonename()

            Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
            Objzonename.OrderBy = " Order by zonename"
            ddlzonename.DataSource = Objzonename.Get_zone(True)
            ddlzonename.DataBind()

            Objzonename.Dispose()
          
        End Sub
        Public Sub bindcountryname()

            Dim Objcountryname As New BASS.BrinksArya.BusinessLogicLayer.country
            Objcountryname.OrderBy = " Order by countryname"
            ddlcountryname.DataSource = Objcountryname.Getcountry(True)
            ddlcountryname.DataBind()
            Objcountryname.Dispose()
           
        End Sub
        Public Sub bindstatename()

            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            Objstatename.OrderBy = " Order by statename"
            ddlstatename.DataSource = Objstatename.Getstate(True)
            ddlstatename.DataBind()

            Objstatename.Dispose()
           
        End Sub
        Public Sub bindcityname()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()

            Objcityname.Dispose()
            
        End Sub

        Private Sub dgatmManufacturer_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmManufacturer.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
