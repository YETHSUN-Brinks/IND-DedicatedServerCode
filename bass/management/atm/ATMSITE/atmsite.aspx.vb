Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS

    Public Class atmsite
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
            Master.Page.Title = "Atm Site"
            Try
                If Not Page.IsPostBack Then

                    Me.txtatmsite.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmsite.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            BindBranch()
                            Binndlocation(ddlbranch.SelectedItem.Value)
                            ddlbranch.ClearSelection()
                            If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            BindLandmark(ddlbranch.SelectedItem.Value, ddllocation.SelectedItem.Value)


                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by atmsite"
                            dgatmsite.CurrentPageIndex = 0
                            dgatmsite.PagerStyle.Mode = PagerMode.NumericPages
                            dgatmsite.PageSize = PAGE_SIZE
                            dgatmsite.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call Bindatmsite("atmsite")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../../../blankpage.aspx")
            End Try


        End Sub
        Private Overloads Sub Bindatmsite(ByVal ComandName As String)
            Dim Objatmsite As New BrinksArya.BusinessLogicLayer.atmsite
            Objatmsite.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objatmsite.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objatmsite.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = Objatmsite.Getatmsite
            dgatmsite.DataSource = GetArrya
            dgatmsite.DataBind()
            Objatmsite.Dispose()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatmsite.PageCount, dgatmsite.CurrentPageIndex, GetArrya.Count)
        End Sub 'Bindatmsite


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatmsite_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatmsite.PageIndexChanged
            dgatmsite.CurrentPageIndex = e.NewPageIndex
            Call Bindatmsite(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatmsite_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmsite.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim atmsiteid As Integer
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
                    atmsiteid = dgatmsite.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editatmsite.aspx?flg=2&id=" & atmsiteid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    atmsiteid = dgatmsite.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editatmsite.aspx?flg=2&id=" & atmsiteid
            End Select
        End Sub 'dgatmsite_ItemDataBound
        Public Sub dgatmsite_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatmsite.DeleteCommand
            Dim atmsiteid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            atmsiteid = dgatmsite.DataKeys(e.Item.ItemIndex)
            Dim Objatmsite As New BrinksArya.BusinessLogicLayer.atmsite
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objatmsite.atmsiteid = atmsiteid
                ExceptionId = Objatmsite.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindatmsite(Nothing) ' Binds the datagrid with remainig record
                    ObjCommon.UpdateAtmSiteForXml()
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objatmsite.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatmsite_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindatmsite(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindatmsite(imgbtn.CommandName)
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

                dgatmsite.CurrentPageIndex = 0

                strQuery.Append(session("BRANCH_IDS"))

                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlland.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE landmarkid=" & ObjCommon.StringHandler(ddlland.SelectedItem.Value)) Else strQuery.Append(" and landmarkid =" & ObjCommon.StringHandler(ddlland.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddllocation.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE locationid=" & ObjCommon.StringHandler(ddllocation.SelectedItem.Value)) Else strQuery.Append(" and locationid =" & ObjCommon.StringHandler(ddllocation.SelectedItem.Value))
                End If
                If Not Me.txtatmsite.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmsite like '%" & ObjCommon.StringHandler(Me.txtatmsite.Text) & "%'") Else strQuery.Append(" and atmsite like '%" & ObjCommon.StringHandler(Me.txtatmsite.Text) & "%'")
                End If
                If Not Me.Txtatmsitecode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmsitecode like '%" & ObjCommon.StringHandler(Me.Txtatmsitecode.Text) & "%'") Else strQuery.Append(" and atmsitecode like '%" & ObjCommon.StringHandler(Me.Txtatmsitecode.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindatmsite("atmsite")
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

        Private Sub dgatmsite_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmsite.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Private Sub Binndlocation(ByVal branchid As Integer)
            Dim objlocation As New BASS.BrinksArya.BusinessLogicLayer.atmLocation
            objlocation.OrderBy = " Order by locationname"
            objlocation.WhereClause = " where branchid = " & branchid
            ddllocation.DataSource = objlocation.Get_atmLocation(True)
            ddllocation.DataBind()
            objlocation.Dispose()
        End Sub
        Sub BindLandmark(ByVal branchid As Integer, ByVal locationid As Integer)
            Dim objland As New BASS.BrinksArya.BusinessLogicLayer.atmLandmark
            objland.OrderBy = " Order by landmarkname"
            objland.WhereClause = " where branchid = " & branchid & " and locationid = " & locationid
            ddlland.DataSource = objland.Get_atmLandmark(True)
            ddlland.DataBind()
            objland.Dispose()
        End Sub
        Sub BindBranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            obj.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub
        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Binndlocation(ddlbranch.SelectedItem.Value)
            BindLandmark(ddlbranch.SelectedItem.Value, ddllocation.SelectedItem.Value)
        End Sub

        Protected Sub ddllocation_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddllocation.SelectedIndexChanged
            BindLandmark(ddlbranch.SelectedItem.Value, ddllocation.SelectedItem.Value)
        End Sub
    End Class
End Namespace
