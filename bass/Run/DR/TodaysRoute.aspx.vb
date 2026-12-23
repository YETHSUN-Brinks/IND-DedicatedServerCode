Imports System
Imports System.Data.SqlClient
Namespace BASS
    Partial Class TodaysRoute
        'On Live Server Remove Comment 10.195.22.150
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Not Page.IsPostBack Then
                Try

                    dgnowroute.CurrentPageIndex = 0
                    dgnowroute.PagerStyle.Mode = PagerMode.NumericPages
                    'dgnowroute.PageSize = PAGE_SIZE
                    dgnowroute.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                    txtrundate.Text = objcommon.getBritishFormatDate(Now())
                    Call bindbranch()
                    Call BindPendingRouteBr("rundate")
                Catch ex As Exception
                    TrapError(ex.Message())
                Finally
                    objcommon.Dispose()
                End Try
            End If
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub BindPendingRouteBr(ByVal ComandName As String)
            Dim getroute As ArrayList
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            If lblsearch.Text = "" Then
                obj.WhereClause = " where rundate='" & Now.Date & "' and isfinalised = 1 and branchid in(" & Session("branchids") & ")"
            Else
                obj.WhereClause = lblsearch.Text & " and isfinalised = 1"
            End If
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            'obj.OrderBy = " order by rundate desc "
            getroute = obj.GetDailyRun(False)
            Me.dgnowroute.DataSource = getroute
            Me.dgnowroute.DataBind()
            obj.Dispose()

            Call PagePosition.PageInfo(dgnowroute.PageCount, dgnowroute.CurrentPageIndex, getroute.Count)
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Public Function ConvertFormatDate(ByVal Dte As DateTime) As String
            Return Format(Dte, "dd/MM/yyyy")
        End Function
        Protected Sub dgnowroute_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgnowroute.ItemDataBound
            Dim isclose As Label
            Dim ibsort As ImageButton
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    isclose = CType(e.Item.FindControl("lblisclose"), Label)
                    If isclose.Text = 0 Then
                        isclose.Text = "No"
                    ElseIf isclose.Text = 1 Then
                        isclose.Text = "Yes"
                    End If
                Case ListItemType.AlternatingItem
                    isclose = CType(e.Item.FindControl("lblisclose"), Label)
                    If isclose.Text = 0 Then
                        isclose.Text = "No"
                    ElseIf isclose.Text = 1 Then
                        isclose.Text = "Yes"
                    End If
            End Select
        End Sub
        Protected Sub dgnowroute_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgnowroute.PageIndexChanged
            dgnowroute.CurrentPageIndex = e.NewPageIndex
            Call BindPendingRouteBr(Nothing)
        End Sub


        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try

                dgnowroute.CurrentPageIndex = 0
                dgnowroute.PagerStyle.Mode = PagerMode.NumericPages
                'dgnowroute.PageSize = PAGE_SIZE
                dgnowroute.PagerStyle.HorizontalAlign = HorizontalAlign.Right

                'strQuery.Append(Session("BRANCH_IDS"))

                If Not Me.txtrundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE rundate= '" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'") Else strQuery.Append(" and rundate='" & Objcommon.StringHandler(Objcommon.GetUSFormatDate(txtrundate.Text)) & "'")
                End If
                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid = " & Objcommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & Objcommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If
                If Convert.ToInt32(Me.ddlcompleted.SelectedItem.Value) >= 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE isclose = " & Objcommon.StringHandler(ddlcompleted.SelectedItem.Value)) Else strQuery.Append(" and isclose =" & Objcommon.StringHandler(ddlcompleted.SelectedItem.Value))
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno = " & Objcommon.StringHandler(txtroute.Text.Trim)) Else strQuery.Append(" and routeno =" & Objcommon.StringHandler(txtroute.Text.Trim))
                End If

                lblsearch.Text = strQuery.ToString
                Call BindPendingRouteBr(Nothing)
                'bindrunno(ddlbranch.SelectedValue)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objcommon.Dispose()
            End Try
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindPendingRouteBr(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindPendingRouteBr(imgbtn.CommandName)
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
    End Class
End Namespace
