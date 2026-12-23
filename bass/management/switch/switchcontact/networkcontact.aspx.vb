'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\switch\switchcontact\Stub_networkcontact_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\switch\switchcontact\networkcontact.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
'*******************************************************************
'Created By     : VishalSingh
'Created On     : 10/26/2005
'Modified By    : VishalSingh
'Modified On    : 10/26/2005
'Path           : /masters/networkcontact.aspx
'Version        : 1.0
'Description    : This is a source code file of UI networkcontact.aspx.
'Copyright      : Binks Arya India Pvt. Ltd.
'*******************************************************************
Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS

Namespace BASS

    'Public Class NetworkContact
    Public Class NetworkContact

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
            Master.Page.Title = "Switch Contact Details"
            Try
                txtnetworkcontact.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("networkcontact.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlnetwork.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            '  SortOrder = "order by contactperson"
                            Dgnetworkcontact.CurrentPageIndex = 0
                            Dgnetworkcontact.PagerStyle.Mode = PagerMode.NumericPages
                            Dgnetworkcontact.PageSize = PAGE_SIZE
                            Dgnetworkcontact.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            ' Call networkcomp()
                            Call bindnetwork()
                            Call Bindnetworkcontact("networkname")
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
        Sub bindnetwork()
            Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Network
            Objnetwork.OrderBy = " Order by networkname"
            ddlnetwork.DataSource = Objnetwork.Getnetwork(True)
            ddlnetwork.DataBind()
            Objnetwork.Dispose()

        End Sub
        Private Overloads Sub Bindnetworkcontact(ByVal ComandName As String)
            Dim Objnetworkcontact As New BrinksArya.BusinessLogicLayer.NetworkContact
            Objnetworkcontact.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objnetworkcontact.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objnetworkcontact.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = Objnetworkcontact.Getnetworkcontact

            Dgnetworkcontact.DataSource = GetVeh
            Dgnetworkcontact.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Dgnetworkcontact.PageCount, Dgnetworkcontact.CurrentPageIndex, GetVeh.Count)
        End Sub 'Bindnetworkcontact
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgnetworkcontact_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgnetworkcontact.PageIndexChanged
            dgnetworkcontact.CurrentPageIndex = e.NewPageIndex
            Call Bindnetworkcontact(Nothing)
        End Sub 'dgtm_PageIndexChanged
        Private Sub dgnetworkcontact_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles Dgnetworkcontact.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim networkcontactid As Integer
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
                    'networkcontactid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    networkcontactid = Dgnetworkcontact.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editnetworkcontact.aspx?flg=2&id=" & networkcontactid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    networkcontactid = Dgnetworkcontact.DataKeys(e.Item.ItemIndex)
                    'networkcontactid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editnetworkcontact.aspx?flg=2&id=" & networkcontactid
            End Select
        End Sub 'dgnetworkcontact_ItemDataBound
        Public Sub dgnetworkcontact_delete(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgnetworkcontact.DeleteCommand
            Dim networkcontactid As Integer
            'networkcontactid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            networkcontactid = dgnetworkcontact.DataKeys(e.Item.ItemIndex)
            Dim Objnetworkcontact As New BrinksArya.BusinessLogicLayer.NetworkContact
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objnetworkcontact.networkcontactid = networkcontactid
                ExceptionId = Objnetworkcontact.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindnetworkcontact(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objnetworkcontact.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgnetworkcontact_DeleteCommand
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindnetworkcontact(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindnetworkcontact(imgbtn.CommandName)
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
                Dgnetworkcontact.CurrentPageIndex = 0
                If Convert.ToInt32(ddlnetwork.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE networkid=" & ObjCommon.StringHandler(ddlnetwork.SelectedItem.Value)) Else strQuery.Append(" and networkid =" & ObjCommon.StringHandler(ddlnetwork.SelectedItem.Value))
                    'Else
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE networkcontactid in (" & Session("networkcontactid") & ")") Else strQuery.Append(" and networkcontactid in (" & Session("networkcontactid") & ")")
                End If
                ' Search on Location
                If Not txtnetworkcontact.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE contactperson like '%" & ObjCommon.StringHandler(txtnetworkcontact.Text) & "%'") Else strQuery.Append(" and contactperson like '%" & ObjCommon.StringHandler(txtnetworkcontact.Text) & "%'")

                End If
                ' Search on Location

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindnetworkcontact(Nothing)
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
        Private Sub dgnetworkcontact_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles Dgnetworkcontact.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
