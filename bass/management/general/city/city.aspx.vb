'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\general\city\Stub_city_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\general\city\city.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/09/2005
'Modified By    : VishalSingh
'Modified On    : 09/14/2005
'Path           : /masters/state.aspx
'Version        : 1.0
'Description    : This is a source code file of UI state.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Data.SqlClient


Namespace BASS

    'Public Class city
    Public Class city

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

            Master.Page.Title = "City"
            Try
                txtcity.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("city.aspx")




                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by cityname"
                            dgcity.CurrentPageIndex = 0
                            dgcity.PagerStyle.Mode = PagerMode.NumericPages
                            dgcity.PageSize = PAGE_SIZE
                            dgcity.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call bindstate()
                            BindGSTState()
                            Call BindCity("cityname")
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

        End Sub 'Page_Load
        Sub bindstate()

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.state
            Objstate.OrderBy = " Order by statename"
            ddlstate.DataSource = Objstate.Getstate(True)
            ddlstate.DataBind()
            Objstate.Dispose()


        End Sub
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            Me.ddlstate.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad
        Private Overloads Sub BindCity(ByVal ComandName As String)
            Dim ObjCity As New BrinksArya.BusinessLogicLayer.City
            Try
                Dim strSortOrder As String = ""
                ObjCity.WhereClause = lblsearch.Text
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle sort order
                If Not SortAscending Then
                    ObjCity.OrderBy = "Order by " & SortOrder & " desc "
                    strSortOrder = "Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    ObjCity.OrderBy = "Order by " & SortOrder
                    strSortOrder = "Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                'Dim GetVeh As ArrayList = ObjCity.Getcity

                'dgcity.DataSource = GetVeh
                'dgcity.DataBind()
                ' Get and Sets the record count and page defenition

                Dim strQuery As String = ""
                Dim dtState As New DataTable
                strQuery = "SELECT cityid,stateid,cityname,citycode,statename,GSTStateName,remarks FROM v_city " & lblsearch.Text & strSortOrder
                dtState = GetDatatable(strQuery)

                dgcity.DataSource = dtState
                dgcity.DataBind()

                Call PagePosition.PageInfo(dgcity.PageCount, dgcity.CurrentPageIndex, dtState.Rows.Count)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjCity.Dispose()
            End Try
        End Sub 'BindCity


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgcity_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcity.PageIndexChanged
            dgcity.CurrentPageIndex = e.NewPageIndex
            Call BindCity(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgcity_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcity.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim cityid As Integer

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
                    cityid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editcity.aspx?flg=2&id=" & cityid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    cityid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editcity.aspx?flg=2&id=" & cityid
            End Select

        End Sub 'dgcity_ItemDataBound

        '*******************************************************************************************************
        'dgcity_DeleteCommand() soubroutine delete the selected record
        '********************************************************************************************************
        Public Sub dgcity_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcity.DeleteCommand
            Dim cityid As String
            cityid = dgcity.DataKeys(e.Item.ItemIndex)
            Dim ObjCity As New BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                ObjCity.CityId = cityid
                ExceptionId = ObjCity.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindCity(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjCity.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgcity_DeleteCommand






        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCity(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCity(imgbtn.CommandName)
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
            dgcity.CurrentPageIndex = 0
            Try

                dgcity.CurrentPageIndex = 0
                If Not txtcity.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cityname like '%" & ObjCommon.StringHandler(txtcity.Text) & "%'") Else strQuery.Append(" and cityname like '%" & ObjCommon.StringHandler(txtcity.Text) & "%'")
                End If
                If Convert.ToInt32(ddlstate.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & ObjCommon.StringHandler(ddlstate.SelectedItem.Value)) Else strQuery.Append(" and stateid =" & ObjCommon.StringHandler(ddlstate.SelectedItem.Value))
                    'Else
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid in (" & Session("stateids") & ")") Else strQuery.Append(" and stateid in (" & Session("stateids") & ")")
                End If
                If Convert.ToString(ddlGSTState.SelectedItem.Text) <> "--Select--" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE GSTStateID=" & ObjCommon.StringHandler(ddlGSTState.SelectedItem.Value)) Else strQuery.Append(" and GSTStateID =" & ObjCommon.StringHandler(ddlGSTState.SelectedItem.Value))
                    'Else
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid in (" & Session("stateids") & ")") Else strQuery.Append(" and stateid in (" & Session("stateids") & ")")
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindCity(Nothing)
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

        Private Sub Dgcity_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcity.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub

        Public Function GetDatatable(ByVal strQuery As String) As DataTable

            Dim dt As New DataTable
            'Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Dim connStr As String = ConfigurationManager.AppSettings("connectionString")
            Dim con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand(strQuery, con)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)

            Return dt
        End Function

        Public Sub BindGSTState()
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select stateid,statename from GST_StateMaster order by statename"
            dt = GetDatatable(strQuery)

            With ddlGSTState
                ddlGSTState.DataSource = dt
                ddlGSTState.DataTextField = "statename"
                ddlGSTState.DataValueField = "stateid"
                ddlGSTState.DataBind()
                ddlGSTState.Items.Insert(0, "--Select--")

            End With
        End Sub
    End Class
End Namespace
