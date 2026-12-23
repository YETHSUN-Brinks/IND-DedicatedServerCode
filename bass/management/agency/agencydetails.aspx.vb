Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS
    Public Class agencydetails
        Inherits System.Web.UI.Page
        Private Viewflag As Boolean = True
        Private Image As String
        Private Image_Name As String = Nothing
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim ObjAuthorize As New BASS.BrinksArya.BusinessLogicLayer.Authorize
            Try
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Agency Infomation"
                    ObjAuthorize.PageName = "agencydetails.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If RetValue <= 0 Then
                        Viewflag = False
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'SortOrder = "order by userid"
                            dgagency.CurrentPageIndex = 0
                            dgagency.PagerStyle.Mode = PagerMode.NumericPages
                            dgagency.PageSize = PAGE_SIZE
                            dgagency.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " WHERE isdeleted = 0 "
                            Call BindGrid("agencyid")
                        Else
                            Viewflag = False
                        End If
                    End If
                End If
                lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId"))
            Catch ex As Exception
                TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If Viewflag = False Then
                    Server.Transfer("../../../Blankpage.aspx")
                End If
            End Try
        End Sub
        Private Overloads Sub BindGrid(ByVal ComandName As String)
            Dim Objagency As New BrinksArya.BusinessLogicLayer.Agency
            If Not ComandName Is Nothing Then SortOrder = ComandName
            If Not SortAscending Then
                Objagency.OrderBy = " Order by " & SortOrder & " desc "
                Image = "/../images/down.gif"
            Else
                Objagency.OrderBy = " Order by " & SortOrder
                Image = "/../images/up.gif"
            End If
            Objagency.WhereClause = lblsearch.Text
            Dim tblAgency As DataTable = Objagency.GetAgency()
            dgagency.DataSource = tblAgency
            dgagency.DataBind()
            Call PagePosition.PageInfo(dgagency.PageCount, dgagency.CurrentPageIndex, tblAgency.Rows.Count)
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
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindGrid(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindGrid(imgbtn.CommandName)
        End Sub
        Protected Sub dgagency_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgagency.DeleteCommand
            Dim agencyid As Integer
            agencyid = dgagency.DataKeys(e.Item.ItemIndex)
            Dim Objagency As New Agency
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Objagency.AgencyId = agencyid
                ExceptionId = Objagency.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindGrid(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Protected Sub dgagency_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgagency.ItemDataBound
            Dim hledit As HyperLink
            Dim cmddel As ImageButton
            Dim agencyid As Integer
            Dim ibsort As ImageButton

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    agencyid = CType(e.Item.FindControl("hdnlblagencyid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editagencymas.aspx?flg=2&id=" & agencyid

                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    agencyid = CType(e.Item.FindControl("hdnlblagencyid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editagencymas.aspx?flg=2&id=" & agencyid
            End Select
        End Sub
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dgagency.CurrentPageIndex = 0
            strQuery.Append(" WHERE isdeleted = 0 ")
            Try
                If Not txtagencyname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE agencyname like '%" & ObjCommon.StringHandler(txtagencyname.Text) & "%'") Else strQuery.Append(" and agencyname like '%" & ObjCommon.StringHandler(txtagencyname.Text) & "%'")
                End If
                If Convert.ToInt32(ddlAgencyType.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE agencytype='" & ObjCommon.StringHandler(ddlAgencyType.SelectedItem.Text) & "'") Else strQuery.Append(" and agencytype ='" & ObjCommon.StringHandler(ddlAgencyType.SelectedItem.Text) & "'")
                End If
                If Not txtcode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE agencycode like '%" & ObjCommon.StringHandler(txtcode.Text) & "%'") Else strQuery.Append(" and agencycode like '%" & ObjCommon.StringHandler(txtcode.Text) & "%'")
                End If
                lblsearch.Text = strQuery.ToString

                ' Bind the data grid with filtered records
                Call BindGrid(Nothing)

            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try

        End Sub

        Protected Sub dgagency_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgagency.PageIndexChanged
            dgagency.CurrentPageIndex = e.NewPageIndex
            Call BindGrid(Nothing)
        End Sub
    End Class
End Namespace
