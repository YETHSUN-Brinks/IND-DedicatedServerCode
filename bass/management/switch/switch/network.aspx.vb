'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\switch\switch\Stub_network_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\switch\switch\network.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer


Namespace BASS


    'Public Class network
    Public Class network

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
            Master.Page.Title = "Switch Details"

            Try
                Txtnetworkcode.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("Network.aspx")





                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlzonename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            ' Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by networkname"
                            dgnetwork.CurrentPageIndex = 0
                            dgnetwork.PagerStyle.Mode = PagerMode.NumericPages
                            dgnetwork.PageSize = PAGE_SIZE
                            dgnetwork.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindNetwork("networkname")

                            bindcountryname()
                            ddlcountryname.Items.FindByValue(Session("countryid")).Selected = True
                            bindzone()
                            bindstate()
                            bindcity()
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
        Private Sub ddlzonename_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlzonename.SelectedIndexChanged
            bindstate()
        End Sub

        Private Sub ddlcountryname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcountryname.SelectedIndexChanged
            bindzone()
        End Sub

        Private Sub ddlstatename_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlstatename.SelectedIndexChanged
            bindcity()
        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlzonename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad
        Private Sub bindzone()


            Dim strQuery As New StringBuilder
            Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            If Convert.ToInt32(ddlcountryname.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=" & ObjCommon.StringHandler(ddlcountryname.SelectedValue.ToString)) Else strQuery.Append(" and countryid =" & ObjCommon.StringHandler(ddlcountryname.SelectedValue.ToString))
                ddlzonename.ClearSelection()
                ddlstatename.ClearSelection()
                ddlcityname.ClearSelection()
            Else
                If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=  " & -1) Else strQuery.Append(" and countryid =" & -1)
            End If

            Objzonename.WhereClause = strQuery.ToString
            Objzonename.OrderBy = " Order by zonename"
            ddlzonename.DataSource = Objzonename.Get_zone(True)
            ddlzonename.DataBind()
            Objzonename.Dispose()
            ObjCommon.Dispose()

           
        End Sub
        Private Sub bindstate()

            'ddlzonename.ClearSelection()

            Dim strQuery As New StringBuilder
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            If Convert.ToInt32(ddlcountryname.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=" & ObjCommon.StringHandler(ddlcountryname.SelectedValue.ToString)) Else strQuery.Append(" and countryid =" & ObjCommon.StringHandler(ddlcountryname.SelectedValue.ToString))
                ddlstatename.ClearSelection()
                ddlcityname.ClearSelection()
            End If

            If Convert.ToInt32(ddlzonename.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE zoneid=" & ObjCommon.StringHandler(ddlzonename.SelectedValue.ToString)) Else strQuery.Append(" and zoneid =" & ObjCommon.StringHandler(ddlzonename.SelectedValue.ToString))

            Else
                If strQuery.Length = 0 Then strQuery.Append(" WHERE zoneid=" & -1) Else strQuery.Append(" and zoneid =" & -1)
            End If


            Objstatename.WhereClause = strQuery.ToString
            Objstatename.OrderBy = " Order by statename"
            ddlstatename.DataSource = Objstatename.Getstate(True)
            ddlstatename.DataBind()
            Objstatename.Dispose()
            ObjCommon.Dispose()
           
        End Sub
        Private Sub bindcity()


            Dim strQuery As New StringBuilder
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            If Convert.ToInt32(ddlstatename.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & ObjCommon.StringHandler(ddlstatename.SelectedValue.ToString)) Else strQuery.Append(" and stateid =" & ObjCommon.StringHandler(ddlstatename.SelectedValue.ToString))
                ddlcityname.ClearSelection()
            Else
                If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & -1) Else strQuery.Append(" and stateid =" & -1)
            End If

            Objcityname.WhereClause = strQuery.ToString
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
            ObjCommon.Dispose()
            
        End Sub
        Private Overloads Sub BindNetwork(ByVal ComandName As String)
            Dim ObjNetwork As New BrinksArya.BusinessLogicLayer.Network
            ObjNetwork.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                ObjNetwork.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                ObjNetwork.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = ObjNetwork.Getnetwork
            dgnetwork.DataSource = GetArrya
            dgnetwork.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgnetwork.PageCount, dgnetwork.CurrentPageIndex, GetArrya.Count)
            ObjNetwork.Dispose()
        End Sub 'BindNetwork


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgnetwork_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgnetwork.PageIndexChanged
            dgnetwork.CurrentPageIndex = e.NewPageIndex
            Call BindNetwork(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgnetwork_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgnetwork.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim Networkid As Integer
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
                    Networkid = dgnetwork.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editNetwork.aspx?flg=2&id=" & Networkid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    Networkid = dgnetwork.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editNetwork.aspx?flg=2&id=" & Networkid
            End Select
        End Sub 'dgnetwork_ItemDataBound
        Public Sub dgnetwork_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgnetwork.DeleteCommand
            Dim Networkid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            Networkid = dgnetwork.DataKeys(e.Item.ItemIndex)
            Dim ObjNetwork As New BrinksArya.BusinessLogicLayer.Network
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                ObjNetwork.networkid = Networkid
                ExceptionId = ObjNetwork.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindNetwork(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjNetwork.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgnetwork_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindNetwork(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindNetwork(imgbtn.CommandName)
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
                Me.dgnetwork.CurrentPageIndex = 0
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

                If Not txtnetworkcode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE Networkcode like '%" & ObjCommon.StringHandler(txtnetworkcode.Text) & "%'") Else strQuery.Append(" and Networkcode like '%" & ObjCommon.StringHandler(txtnetworkcode.Text) & "%'")
                End If

                If Not txtnetwork.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE Networkname like '%" & ObjCommon.StringHandler(txtnetwork.Text) & "%'") Else strQuery.Append(" and Networkname like '%" & ObjCommon.StringHandler(txtnetwork.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindNetwork("networkname")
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
        'Public Function bindzonename()
        '    Try
        '        Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
        '        ddlzonename.DataSource = Objzonename.Get_zone(True)
        '        ddlzonename.DataBind()

        '        Objzonename.Dispose()
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    End Try
        'End Function
        Sub bindcountryname()
            Try
                Dim Objcountryname As New BASS.BrinksArya.BusinessLogicLayer.country
                Objcountryname.OrderBy = " Order by countryname"
                ddlcountryname.DataSource = Objcountryname.Getcountry(True)
                ddlcountryname.DataBind()
                Objcountryname.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        'Public Function bindstatename()
        '    Try
        '        Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
        '        ddlstatename.DataSource = Objstatename.Getstate(True)
        '        ddlstatename.DataBind()

        '        Objstatename.Dispose()
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    End Try
        'End Function
        Sub bindcityname()

            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()

            Objcityname.Dispose()
           
        End Sub

        Private Sub dgnetwork_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgnetwork.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
