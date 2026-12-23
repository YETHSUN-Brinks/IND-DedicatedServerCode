'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\switch\switchemp\Stub_networkemp_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\switch\switchemp\networkemp.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/26/2005
'Modified By    : VishalSingh
'Modified On    : 09/26/2005
'Path           : /masters/networkemp.aspx
'Version        : 1.0
'Description    : This is a source code file of UI networkemp.aspx.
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

    'Public Class networkemp
    Public Class networkemp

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
            Master.Page.Title = "Switch Employee Details"

            Try
                txtnetworkemp.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("networkemp.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlnetwork.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            '  SortOrder = "order by networkempname"
                            dgnetworkemp.CurrentPageIndex = 0
                            dgnetworkemp.PagerStyle.Mode = PagerMode.NumericPages
                            dgnetworkemp.PageSize = PAGE_SIZE
                            dgnetworkemp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            ' Call networkcomp()
                            Call bindnetwork()
                            Call Bindnetworkemp("networkempname")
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
            Objnetwork.WhereClause = " where networkid = -1"
            ddlnetwork.DataSource = Objnetwork.Getnetwork(True)
            ddlnetwork.DataBind()
            Objnetwork.Dispose()

        End Sub
        Private Overloads Sub Bindnetworkemp(ByVal ComandName As String)
            Dim Objnetworkemp As New BrinksArya.BusinessLogicLayer.networkemp
            Objnetworkemp.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objnetworkemp.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objnetworkemp.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = Objnetworkemp.Getnetworkemp

            dgnetworkemp.DataSource = GetVeh
            dgnetworkemp.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgnetworkemp.PageCount, dgnetworkemp.CurrentPageIndex, GetVeh.Count)
            Objnetworkemp.Dispose()
        End Sub 'Bindnetworkemp
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgnetworkemp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgnetworkemp.PageIndexChanged
            dgnetworkemp.CurrentPageIndex = e.NewPageIndex
            Call Bindnetworkemp(Nothing)
        End Sub 'dgtm_PageIndexChanged
        Private Sub dgnetworkemp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgnetworkemp.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim networkempid As Integer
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
                    'networkempid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    networkempid = dgnetworkemp.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editnetworkemp.aspx?flg=2&id=" & networkempid

                    If Me.ddlstatus.SelectedItem.Value = 1 Then
                        cmddel.Visible = False
                        hledit.Visible = False
                    Else
                        cmddel.Visible = True
                        hledit.Visible = True
                    End If
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    networkempid = dgnetworkemp.DataKeys(e.Item.ItemIndex)
                    'networkempid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editnetworkemp.aspx?flg=2&id=" & networkempid


                    If Me.ddlstatus.SelectedItem.Value = 1 Then
                        cmddel.Visible = False
                        hledit.Visible = False
                    Else
                        cmddel.Visible = True
                        hledit.Visible = True
                    End If
            End Select
        End Sub 'dgnetworkemp_ItemDataBound
        Public Sub dgnetworkemp_delete(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgnetworkemp.DeleteCommand
            Dim networkempid As Integer
            'networkempid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            networkempid = dgnetworkemp.DataKeys(e.Item.ItemIndex)
            Dim Objnetworkemp As New BrinksArya.BusinessLogicLayer.networkemp
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objnetworkemp.networkempid = networkempid
                ExceptionId = Objnetworkemp.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindnetworkemp(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objnetworkemp.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgnetworkemp_DeleteCommand
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindnetworkemp(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindnetworkemp(imgbtn.CommandName)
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
            dgnetworkemp.CurrentPageIndex = 0
            Try
                If Convert.ToInt32(ddlnetwork.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE networkid=" & ObjCommon.StringHandler(ddlnetwork.SelectedItem.Value)) Else strQuery.Append(" and networkid =" & ObjCommon.StringHandler(ddlnetwork.SelectedItem.Value))
                    'Else
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE networkempid in (" & Session("networkempid") & ")") Else strQuery.Append(" and networkempid in (" & Session("networkempid") & ")")
                End If
                ' Search on Location
                If Not txtnetworkemp.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE networkempname like '%" & ObjCommon.StringHandler(txtnetworkemp.Text) & "%'") Else strQuery.Append(" and networkempname like '%" & ObjCommon.StringHandler(txtnetworkemp.Text) & "%'")

                End If

                If strQuery.Length = 0 Then strQuery.Append(" WHERE isdeleted =" & Me.ddlstatus.SelectedItem.Value) Else strQuery.Append(" and isdeleted=" & Me.ddlstatus.SelectedItem.Value)

                If Convert.ToInt32(ddllob.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE lobtype like '%" & ObjCommon.StringHandler(Me.ddllob.SelectedItem.Text) & "%'") Else strQuery.Append(" and lobtype like '%" & ObjCommon.StringHandler(Me.ddllob.SelectedItem.Text) & "%'")
                    'If strQuery.Length = 0 Then strQuery.Append(" WHERE lobtype = " & ObjCommon.StringHandler(Me.ddllob.SelectedItem.Value) & "") Else strQuery.Append(" and lobtype=" & Me.ddllob.SelectedItem.Text)
                End If



                ' Search on Location

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindnetworkemp(Nothing)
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
        Private Sub dgnetworkemp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgnetworkemp.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        'Added on 30092022
        Private Sub ddllob_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddllob.SelectedIndexChanged
            If ddllob.SelectedItem.Text = "CIT" Then
                Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
                Dim cmd As SqlCommand = New SqlCommand("SP_GETCITBillingCustomer", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Connection = con
                Using sda As New SqlDataAdapter(cmd)
                    Dim ds As New DataSet()
                    sda.Fill(ds)
                    ddlnetwork.DataSource = ds.Tables(0)
                    ddlnetwork.DataTextField = "billtocustomer"
                    ddlnetwork.DataValueField = "billtocustomerid"
                    ddlnetwork.DataBind()
                End Using

                ddlnetwork.Items.Insert(0, New ListItem("--Select--", "0"))
            ElseIf ddllob.SelectedItem.Text = "ATM" Then
                Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Network
                Objnetwork.OrderBy = " Order by networkname"
                ddlnetwork.DataSource = Objnetwork.Getnetwork(True)
                ddlnetwork.DataTextField = "networkname"
                ddlnetwork.DataValueField = "networkid"
                ddlnetwork.DataBind()
                Objnetwork.Dispose()
            End If



        End Sub
    End Class

End Namespace
