'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\alarmcomp\alarmcomp\Stub_alarmcompany_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\alarmcomp\alarmcomp\alarmcompany.aspx' was also modified to refer to the new class name.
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

    Public Class alarmCompany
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
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim s As String
            s = ObjCommon.Duration(600, 0)
            Master.Page.Title = "Alarm Company Details"
            Try
                If Not Page.IsPostBack Then

                    TxtalarmCompanycode.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("alarmCompany.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlzonename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            
                            dgalarmCompany.CurrentPageIndex = 0
                            dgalarmCompany.PagerStyle.Mode = PagerMode.NumericPages
                            dgalarmCompany.PageSize = PAGE_SIZE
                            dgalarmCompany.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindalarmCompany("alarmCompanyname")

                            bindcountryname()
                            ddlcountryname.ClearSelection()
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

        Private Sub bindzone()
            Try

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
                Objzonename.Dispose()

            Catch ex As Exception
                Call TrapError(ex)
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
        Private Sub bindstate()
            Try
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
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub bindcity()
            Try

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
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Overloads Sub BindalarmCompany(ByVal ComandName As String)
            Dim ObjalarmCompany As New BrinksArya.BusinessLogicLayer.alarmCompany
            ObjalarmCompany.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                ObjalarmCompany.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                ObjalarmCompany.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = ObjalarmCompany.GetalarmCompany
            dgalarmCompany.DataSource = GetArrya
            dgalarmCompany.DataBind()
            ObjalarmCompany.Dispose()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgalarmCompany.PageCount, dgalarmCompany.CurrentPageIndex, GetArrya.Count)
        End Sub 'BindalarmCompany


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgalarmCompany_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgalarmCompany.PageIndexChanged
            dgalarmCompany.CurrentPageIndex = e.NewPageIndex
            Call BindalarmCompany(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgalarmCompany_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgalarmCompany.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim alarmCompanyid As Integer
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
                    alarmCompanyid = dgalarmCompany.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editalarmCompany.aspx?flg=2&id=" & alarmCompanyid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    alarmCompanyid = dgalarmCompany.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editalarmCompany.aspx?flg=2&id=" & alarmCompanyid
            End Select
        End Sub 'dgalarmCompany_ItemDataBound
        Public Sub dgalarmCompany_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgalarmCompany.DeleteCommand
            Dim alarmCompanyid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            alarmCompanyid = dgalarmCompany.DataKeys(e.Item.ItemIndex)
            Dim ObjalarmCompany As New BrinksArya.BusinessLogicLayer.alarmCompany
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                ObjalarmCompany.alarmCompanyid = alarmCompanyid
                ExceptionId = ObjalarmCompany.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindalarmCompany(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjalarmCompany.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgalarmCompany_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindalarmCompany(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindalarmCompany(imgbtn.CommandName)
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
                dgalarmCompany.CurrentPageIndex = 0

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

                If Not TxtalarmCompanycode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE alarmCompanycode like '%" & ObjCommon.StringHandler(TxtalarmCompanycode.Text) & "%'") Else strQuery.Append(" and alarmCompanycode like '%" & ObjCommon.StringHandler(TxtalarmCompanycode.Text) & "%'")
                End If

                If Not txtalarmCompany.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE alarmCompanyname like '%" & ObjCommon.StringHandler(txtalarmCompany.Text) & "%'") Else strQuery.Append(" and alarmCompanyname like '%" & ObjCommon.StringHandler(txtalarmCompany.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindalarmCompany("alarmCompanyname")
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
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

    End Class

End Namespace
