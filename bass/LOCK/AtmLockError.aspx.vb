Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS
Partial Class LOCK_AtmLockError
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean
    Private Image_Name As String = Nothing
    Private Image As String
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim RetValue As Integer

        Try
            If Not Page.IsPostBack Then
                Master.Page.Title = "ATM Lock Error"
                Dim BassMst As MPBASSMain = Me.Master
                RetValue = BassMst.GetPermission("branch.aspx")


                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then
                        'Session("IsAddAllowed") = (RetValue And 2) / 2
                        'Session("IsEditAllowed") = (RetValue And 4) / 4
                        'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                        SortOrder = "order by branchname"
                        dgatm.CurrentPageIndex = 0
                        dgatm.PagerStyle.Mode = PagerMode.NumericPages
                        dgatm.PageSize = PAGE_SIZE
                        dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                        BindBranchDDL()
                        lblsearch.Text = Session("BRANCH_IDS") '& " and branchid = " & Session("branchid")
                        Call Bindbranch("branchname")

                    Else
                        ViewFlag = True
                    End If
                End If
            End If

        Catch er As Exception
            Call TrapError(er)
        Finally

            If ViewFlag Then Server.Transfer("../../Blankpage.aspx")
        End Try
    End Sub
    Private Overloads Sub Bindbranch(ByVal ComandName As String)
        Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm

        If lblsearch.Text.Equals("") Then
            Obj.WhereClause = Session("BRANCH_IDS")
        Else
            str1 = lblsearch.Text.Substring(6)
            Obj.WhereClause = Session("BRANCH_IDS") & " and " & str1
        End If

        If Not ComandName Is Nothing Then SortOrder = ComandName

        If Not SortAscending Then
            Obj.OrderBy = "Order by " & SortOrder & " desc "
            Image = IMAGE_DOWN1
        Else
            Obj.OrderBy = "Order by " & SortOrder
            Image = IMAGE_UP1
        End If

        dgatm.DataSource = Obj.GetAtmLockError
        dgatm.DataBind()

        Obj.Dispose()
    End Sub 'Bindbranch
    '********************************************************************
    'dgdepartment_PageIndexChanged()  when user navigates the data
    '********************************************************************
    Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
        Dim ibsort As ImageButton
        Select Case e.Item.ItemType
            Case ListItemType.Header
                If Not Image_Name Is Nothing Then
                    ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                    ibsort.ImageUrl = ".." & Image
                    ibsort.Visible = True
                End If

            Case ListItemType.Item

            Case (ListItemType.AlternatingItem)

        End Select
    End Sub 'dgatm_ItemDataBound
    Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.DeleteCommand
        Dim branchid As Integer
        'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
        branchid = dgatm.DataKeys(e.Item.ItemIndex)
        Dim Objbranch As New BrinksArya.BusinessLogicLayer.DRAtmNotOpen
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Dim ExceptionId As Integer
        Dim ErrMsg As String = ""
        Try

            Objbranch.branchid = branchid
            ExceptionId = Objbranch.Delete
            If ExceptionId < 0 Then
                ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
            Else
                Call Bindbranch(Nothing) ' Binds the datagrid with remainig record
            End If
        Catch er As Exception
            Call TrapError(er)
        Finally
            Objbranch.Dispose()
            ObjCommon.Dispose()
            If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
        End Try
    End Sub      'dgatm_DeleteCommand

    Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Dim imgbtn As ImageButton = CType(sender, ImageButton)
        Image_Name = imgbtn.CommandArgument
        Call Bindbranch(imgbtn.CommandName)
    End Sub

    '*****************************************************************************************
    'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
    '*****************************************************************************************
    Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim imgbtn As LinkButton = CType(sender, LinkButton)
        Image_Name = imgbtn.CommandArgument
        Call Bindbranch(imgbtn.CommandName)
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

        Try

            If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ddlbranch.SelectedItem.Value) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
            End If


            If Not txtatmid.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE atmid like '%" & ObjCommon.StringHandler(txtatmid.Text) & "%'") Else strQuery.Append(" and atmid like '%" & ObjCommon.StringHandler(txtatmid.Text) & "%'")
            End If

            lblsearch.Text = strQuery.ToString

            Call Bindbranch("branchname")
        Catch er As Exception
            TrapError(er)
        Finally
            ObjCommon.Dispose()
        End Try
    End Sub 'ibsearch_Click
    Sub BindBranchDDL()
        Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Obj.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = Obj.Getbranch(True)
        ddlbranch.DataBind()
        Obj.Dispose()
    End Sub


    '*****************************************************************************
    'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub

    Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
        GlobelFunction.SetGridColour(e)
    End Sub
End Class
