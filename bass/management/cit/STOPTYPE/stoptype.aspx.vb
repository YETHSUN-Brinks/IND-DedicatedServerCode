Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class Stoptype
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
            'Put user code to initialize the page here
            Dim RetValue As Integer

            Try
                txtstoptype.Focus()
                Master.Page.Title = "Stop Type"
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("stoptype.aspx")

                   

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by stoptypename"
                            dgstoptype.CurrentPageIndex = 0
                            dgstoptype.PagerStyle.Mode = PagerMode.NumericPages
                            dgstoptype.PageSize = PAGE_SIZE
                            dgstoptype.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"

                            Call Bindstoptype("stoptypename")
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
        Private Overloads Sub Bindstoptype(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.StopType
            'Try
            Obj.WhereClause = lblsearch.Text

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = Obj.GetStopType(False)
            dgstoptype.DataSource = GetArrya
            dgstoptype.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgstoptype.PageCount, dgstoptype.CurrentPageIndex, GetArrya.Count)
            Obj.Dispose()
            'Catch ex As Exception
            '    Call TrapError(ex)
            'End Try
        End Sub 'BindCitLoc
     

        Private Sub dgstoptype_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgstoptype.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim stoptypeid As Integer
           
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
                    stoptypeid = dgstoptype.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editstoptype.aspx?flg=2&id=" & stoptypeid

                   
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    stoptypeid = dgstoptype.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editstoptype.aspx?flg=2&id=" & stoptypeid
                   
            End Select
        End Sub 'dgcitloc_ItemDataBound
        Public Sub dgstoptype_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgstoptype.DeleteCommand
            Dim stoptypeid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            stoptypeid = dgstoptype.DataKeys(e.Item.ItemIndex)
            Dim obj As New BrinksArya.BusinessLogicLayer.StopType
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                obj.stoptypeid = stoptypeid
                ExceptionId = obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindstoptype(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgcitloc_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindstoptype(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindstoptype(imgbtn.CommandName)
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


                If Not txtstoptype.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stoptypename like '%" & ObjCommon.StringHandler(txtstoptype.Text.Trim) & "%'") Else strQuery.Append(" and stoptypename like '%" & ObjCommon.StringHandler(txtstoptype.Text.Trim) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindstoptype(Nothing)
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
        
       
    End Class
End Namespace
