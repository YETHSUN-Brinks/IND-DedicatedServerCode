'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\options\parameters\Stub_parameters_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\options\parameters\parameters.aspx' was also modified to refer to the new class name.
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


    'Public Class parameters
    Public Class parameters

        Inherits System.Web.UI.Page
        Protected WithEvents ibsearch As ImageButton
        Private ViewFlag As Boolean
        Protected WithEvents lblsearch As New Label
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


            Try
                Master.Page.Title = "Parameters"
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("parameters.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by alarmCompanyname"
                            dgparameters.CurrentPageIndex = 0
                            dgparameters.PagerStyle.Mode = PagerMode.NumericPages
                            dgparameters.PageSize = PAGE_SIZE
                            dgparameters.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call Bindparameters("paramid")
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
        Private Overloads Sub Bindparameters(ByVal ComandName As String)
            Dim Objparameters As New BrinksArya.BusinessLogicLayer.Parameters
            Objparameters.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objparameters.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objparameters.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim Getparameters As ArrayList = Objparameters.Get_parameters
            dgparameters.DataSource = Getparameters
            dgparameters.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgparameters.PageCount, dgparameters.CurrentPageIndex, Getparameters.Count)
            Objparameters.Dispose()
        End Sub 'BindalarmCompany


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgparameters_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgparameters.PageIndexChanged
            dgparameters.CurrentPageIndex = e.NewPageIndex
            Call Bindparameters(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgparameters_ItemDataBound(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgparameters.ItemDataBound
            Dim ibsort As ImageButton
            Dim txtvalue As TextBox
            Dim lblcode As String
            Dim rvland As RangeValidator
            Dim btnUpdate As Button
            Dim cbstatus As CheckBox
            Dim rfvid As RequiredFieldValidator

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    txtvalue = CType(e.Item.FindControl("txtvalue"), TextBox)
                    lblcode = CType(e.Item.FindControl("lblcode"), Label).Text
                    rvland = CType(e.Item.FindControl("rvland"), RangeValidator)
                    rfvid = CType(e.Item.FindControl("rfvid"), RequiredFieldValidator)
                    cbstatus = CType(e.Item.FindControl("cbstatus"), CheckBox)

                    If lblcode = 12 Or lblcode = 10 Or lblcode = 11 Or lblcode = 14 Or lblcode = 15 Or lblcode = 16 Then
                        txtvalue.Visible = True
                    Else
                        rvland.Visible = False
                        rfvid.Visible = False
                    End If


                    If lblcode = 10 Then
                        btnUpdate = CType(e.Item.FindControl("btnUpdate"), Button)
                        btnUpdate.Attributes.Add("OnClick", "return cpday10('" & txtvalue.ClientID & "');")
                    End If

                    If lblcode = 11 Then
                        btnUpdate = CType(e.Item.FindControl("btnUpdate"), Button)
                        btnUpdate.Attributes.Add("OnClick", "return cpday11('" & txtvalue.ClientID & "');")
                    End If

                    If lblcode = 12 Then
                        cbstatus.Enabled = False
                        btnUpdate = CType(e.Item.FindControl("btnUpdate"), Button)
                        btnUpdate.Attributes.Add("OnClick", "return cpday12('" & txtvalue.ClientID & "');")
                    End If

                Case ListItemType.AlternatingItem
                    txtvalue = CType(e.Item.FindControl("txtvalue"), TextBox)
                    lblcode = CType(e.Item.FindControl("lblcode"), Label).Text
                    rvland = CType(e.Item.FindControl("rvland"), RangeValidator)
                    rfvid = CType(e.Item.FindControl("rfvid"), RequiredFieldValidator)
                    cbstatus = CType(e.Item.FindControl("cbstatus"), CheckBox)

                    If lblcode = 12 Or lblcode = 10 Or lblcode = 11 Or lblcode = 14 Or lblcode = 15 Or lblcode = 16 Then
                        txtvalue.Visible = True
                    Else
                        rvland.Visible = False
                        rfvid.Visible = False
                    End If

                    btnUpdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    If lblcode = 10 Then
                        btnUpdate = CType(e.Item.FindControl("btnUpdate"), Button)
                        btnUpdate.Attributes.Add("OnClick", "return cpday10('" & txtvalue.ClientID & "');")
                    End If

                    If lblcode = 11 Then
                        btnUpdate = CType(e.Item.FindControl("btnUpdate"), Button)
                        btnUpdate.Attributes.Add("OnClick", "return cpday11('" & txtvalue.ClientID & "');")
                    End If

                    If lblcode = 12 Then
                        btnUpdate = CType(e.Item.FindControl("btnUpdate"), Button)
                        btnUpdate.Attributes.Add("OnClick", "return cpday12('" & txtvalue.ClientID & "');")
                    End If

            End Select
            
        End Sub

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindparameters(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindparameters(imgbtn.CommandName)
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

        Private Sub dgparameters_UpdateCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgparameters.UpdateCommand
            Dim code As Integer = dgparameters.DataKeys(e.Item.ItemIndex)
            Dim objparameters As New BrinksArya.BusinessLogicLayer.Parameters
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ErrMsg As String = ""
            Try
                objparameters.code = code
                If CType(e.Item.FindControl("cbstatus"), CheckBox).Checked = True Then objparameters.status = 1 Else objparameters.status = 0
                objparameters.ModifiedBy = Session("UserId")
                If CType(e.Item.FindControl("lblcode"), Label).Text = 12 Or CType(e.Item.FindControl("lblcode"), Label).Text = 10 Or CType(e.Item.FindControl("lblcode"), Label).Text = 11 Or CType(e.Item.FindControl("lblcode"), Label).Text = 14 Or CType(e.Item.FindControl("lblcode"), Label).Text = 15 Or CType(e.Item.FindControl("lblcode"), Label).Text = 16 Then
                    objparameters.pvalue = Convert.ToInt32(CType(e.Item.FindControl("txtvalue"), TextBox).Text)
                    objparameters.EditPass()
                    CType(e.Item.FindControl("lblmessage"), Label).Text = "Record Save Successfully."
                Else
                    objparameters.Edit()
                    CType(e.Item.FindControl("lblmessage"), Label).Text = "Record Save Successfully."
                End If
               
            Catch er As Exception
                Call TrapError(er)
            Finally
                objparameters.Dispose()
                ObjCommon.Dispose()
            End Try

        End Sub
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
    End Class

End Namespace
