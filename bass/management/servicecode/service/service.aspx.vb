'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/28/2005
'Modified By    : VishalSingh
'Modified On    : 09/28/2005
'Path           : /masters/servicetype.aspx
'Version        : 1.0
'Description    : This is a source code file of UI servicetype.aspx.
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

    Public Class service
        Inherits System.Web.UI.Page

        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Private imgpath As String
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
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
            Master.Page.Title = "Service Offered"

            Try
                Txtservicetype.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("service.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            '  SortOrder = "order by servicetypename"
                            dgservicetype.CurrentPageIndex = 0
                            dgservicetype.PagerStyle.Mode = PagerMode.NumericPages
                            dgservicetype.PageSize = PAGE_SIZE
                            dgservicetype.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindServiceGroup()
                            Call BindServiceSubGroup()
                            Call Bindservicetype("servicetype")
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
        Public Sub BindServiceGroup()
            Try
                Dim OjbSG As New BASS.BrinksArya.BusinessLogicLayer.ServiceGroup
                OjbSG.OrderBy = " Order by servicegroup"
                ddlsg.DataSource = OjbSG.GetServiceGroup(True)
                ddlsg.DataBind()
                OjbSG.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Public Sub BindServiceSubGroup()
            Try
                Dim OjbSSG As New BASS.BrinksArya.BusinessLogicLayer.ServiceSubGroup
                OjbSSG.OrderBy = " Order by servicesubgroup"
                ddlssg.DataSource = OjbSSG.Getservicesubgroup(True)
                ddlssg.DataBind()
                OjbSSG.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Overloads Sub Bindservicetype(ByVal ComandName As String)
            Dim Objservicetype As New BrinksArya.BusinessLogicLayer.servicetype
            Objservicetype.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objservicetype.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objservicetype.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = Objservicetype.Getservicetype

            dgservicetype.DataSource = GetVeh
            dgservicetype.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgservicetype.PageCount, dgservicetype.CurrentPageIndex, GetVeh.Count)
            Objservicetype.Dispose()
        End Sub 'Bindservicetype
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgservicetype_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgservicetype.PageIndexChanged
            dgservicetype.CurrentPageIndex = e.NewPageIndex
            Call Bindservicetype(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgservicetype_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgservicetype.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim servicetypeid As Integer
            Dim lboperator As Boolean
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
                    'servicetypeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    servicetypeid = dgservicetype.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editservice.aspx?flg=2&id=" & servicetypeid
                    lboperator = CType(e.Item.FindControl("lboperator"), Label).Text
                    If lboperator Then
                        CType(e.Item.FindControl("lbloperator"), Label).Text = "(+)"
                    Else
                        CType(e.Item.FindControl("lbloperator"), Label).Text = "(-)"
                    End If
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    servicetypeid = dgservicetype.DataKeys(e.Item.ItemIndex)
                    'servicetypeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editservice.aspx?flg=2&id=" & servicetypeid
                    lboperator = CType(e.Item.FindControl("lboperator"), Label).Text
                    If lboperator Then
                        CType(e.Item.FindControl("lbloperator"), Label).Text = "(+)"
                    Else
                        CType(e.Item.FindControl("lbloperator"), Label).Text = "(-)"
                    End If
            End Select
        End Sub 'dgservicetype_ItemDataBound
        Public Sub dgservicetype_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgservicetype.DeleteCommand
            Dim servicetypeid As Integer
            'servicetypeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            servicetypeid = dgservicetype.DataKeys(e.Item.ItemIndex)
            Dim Objservicetype As New BrinksArya.BusinessLogicLayer.servicetype
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objservicetype.servicetypeid = servicetypeid
                ExceptionId = Objservicetype.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindservicetype(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objservicetype.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgservicetype_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindservicetype(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindservicetype(imgbtn.CommandName)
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
            dgservicetype.CurrentPageIndex = 0
            Try

                If Convert.ToInt32(ddlsg.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE servicegroupid=" & ObjCommon.StringHandler(ddlsg.SelectedItem.Value)) Else strQuery.Append(" and servicegroupid =" & ObjCommon.StringHandler(ddlsg.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlssg.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE servicesubgroupid=" & ObjCommon.StringHandler(ddlssg.SelectedItem.Value)) Else strQuery.Append(" and servicesubgroupid =" & ObjCommon.StringHandler(ddlssg.SelectedItem.Value))
                End If


                If Not txtservicetype.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE servicetype like '%" & ObjCommon.StringHandler(txtservicetype.Text) & "%'") Else strQuery.Append(" and servicetype like '%" & ObjCommon.StringHandler(txtservicetype.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindservicetype(Nothing)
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

        Private Sub dgservicetype_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgservicetype.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace





