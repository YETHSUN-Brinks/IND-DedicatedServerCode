Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient

Namespace BASS
    Partial Class frmeodlisting

        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean



        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "EOD"
            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("FRMLFixList.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            ' txtfromdate.Attributes.Add("Onchange", "return CheckTodate();")
                            Me.txtfromeoddate.Text = objcommon.getBritishFormatDate(Now())
                            Me.txttoeoddate.Text = objcommon.getBritishFormatDate(Now())
                            Call BindBranch()
                            Call BindEODData("eoddate")

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
        End Sub
        Private Sub BindBranch()
            Dim o As New BrinksArya.BusinessLogicLayer.Branch
            o.WhereClause = Session("BRANCH_IDS")
            Me.ddlbranch.DataSource = o.Getbranch(True)
            Me.ddlbranch.DataBind()
            o.Dispose()
        End Sub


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

        '******************************
        'Binds a Data Grid '
        '******************************
        Private Overloads Sub BindEODData(ByVal ComandName As String)
            Dim ds As New DataSet

            Dim sqlParams(3) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", Me.ddlbranch.SelectedItem.Value)
            sqlParams(1) = New SqlParameter("@fromeoddate", Me.txtfromeoddate.Text)
            sqlParams(2) = New SqlParameter("@toeoddate", Me.txttoeoddate.Text)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspGetCitDiscEodData_Burial", sqlParams)

            dgeod.DataSource = ds
            dgeod.DataBind()

            ' Get and Sets the record count and page defenition

            Call PagePosition.PageInfo(dgeod.PageCount, dgeod.CurrentPageIndex, ds.Tables(0).Rows.Count)


        End Sub

        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgeod.PageIndexChanged
            dgeod.CurrentPageIndex = e.NewPageIndex
            Call BindEODData(Nothing)
        End Sub 'dgtm_PageIndexChanged
        '**********************************************************************************
        'dgatm_ItemDataBound called when Item gets bound to a datagrid
        '**********************************************************************************
        Private Sub dgeod_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgeod.ItemDataBound
            Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hldelete As HyperLink
            Dim hdnisrollbackiconvisible As HiddenField

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item



                    hdnisrollbackiconvisible = CType(e.Item.FindControl("hdnisrollbackiconvisible"), HiddenField)
                    hldelete = CType(e.Item.FindControl("hldelete"), HyperLink)
                    hldelete.ToolTip = "Rollback EOD"
                    hldelete.NavigateUrl = "frmeodrollback.aspx?flg=2&eodid=" & dgeod.DataKeys(e.Item.ItemIndex)
                    hldelete.Attributes.Add("onclick", "return getconfirm();")

                    If hdnisrollbackiconvisible.Value = "1" Then
                        If Session("IsDeleteAllowed") = "1" Then
                            hldelete.Visible = True
                        Else
                            hldelete.Visible = False
                        End If
                    Else
                        hldelete.Visible = False
                    End If


                Case (ListItemType.AlternatingItem)


                    hdnisrollbackiconvisible = CType(e.Item.FindControl("hdnisrollbackiconvisible"), HiddenField)
                    hldelete = CType(e.Item.FindControl("hldelete"), HyperLink)
                    hldelete.ToolTip = "Rollback EOD"
                    hldelete.NavigateUrl = "frmeodrollback.aspx?flg=2&eodid=" & dgeod.DataKeys(e.Item.ItemIndex)
                    hldelete.Attributes.Add("onclick", "return getconfirm();")

                    If hdnisrollbackiconvisible.Value = "1" Then
                        If Session("IsDeleteAllowed") = "1" Then
                            hldelete.Visible = True
                        Else
                            hldelete.Visible = False
                        End If
                    Else
                        hldelete.Visible = False
                    End If

            End Select

        End Sub


        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindEODData(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindEODData(imgbtn.CommandName)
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
        ' SortAscending property is tracked in ViewState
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
        '***************************************
        'bind datagrid with filtered records
        '***************************************
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                dgeod.CurrentPageIndex = 0

                Call BindEODData(Nothing)

            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub

    End Class
End Namespace