
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS
    Partial Class spokelocation
        Inherits System.Web.UI.Page

        Protected WithEvents dgSpLoc1 As System.Web.UI.WebControls.DataList
        Private Image As String
        Private Image_Name As String = Nothing

        Protected WithEvents lbrequisition As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txtGAN As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtFreight As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtClearing As System.Web.UI.WebControls.TextBox

        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents vsmessage As System.Web.UI.WebControls.ValidationSummary
        Protected WithEvents txtdepartmentid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents lbnext As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbprev As System.Web.UI.WebControls.HyperLink

        Protected WithEvents lblvenlocid As System.Web.UI.WebControls.Label

        Protected ModuleName As String
        Protected lnkNext As HyperLink
        Private blndetailSort As Boolean
        Private sortrequisitiondtl As String = String.Empty
        Protected lnkPrev As HyperLink
        Private bSearch As Boolean

        Private imgpath As String
        Private imagebtn As String = "ibBranchid"


        Private ViewFlag As Boolean
        Private currpage As Integer

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Master.Page.Title = "Branch SpokeLocation Allocation"

            Try
                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("branchroute.aspx")

                    'RetValue = 15


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by branchname"

                            Call bindbranch()
                            ddlbranch.ClearSelection()
                            dgSpLoc.PagerStyle.Mode = PagerMode.NumericPages
                            dgSpLoc.PageSize = PAGE_SIZE
                            dgSpLoc.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call BindSpokeLocation("branchname")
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


        Private Overloads Sub BindSpokeLocation(ByVal ComandName As String)

            Dim objSpokeLocation As New BrinksArya.BusinessLogicLayer.SpokeLocation

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objSpokeLocation.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objSpokeLocation.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            'Dim objpds As New PagedDataSource
            Dim currpage As Integer
            objSpokeLocation.WhereClause = lblsearch.Text

            'If (ViewState("currpage") = 0) Then
            '    currpage = 1
            '    ViewState("currpage") = 1
            'Else
            '    currpage = ViewState("currpage")
            'End If

           
            Dim GetSpoke As ArrayList = objSpokeLocation.Get_SpokelocationDist(False)
            dgSpLoc.DataSource = GetSpoke
            dgSpLoc.DataBind()

            Call PagePosition.PageInfo(dgSpLoc.PageCount, dgSpLoc.CurrentPageIndex, GetSpoke.Count)

            objSpokeLocation.Dispose()
        End Sub
        

     

    

     
        Protected Function BindSpokeLocationColl(ByVal Branchid As Integer) As SpokeLocationCollection
            Dim obj As New BrinksArya.BusinessLogicLayer.SpokeLocation
            Dim strQuery As New StringBuilder
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid =" & Branchid) Else strQuery.Append(" and branchid=" & Branchid)
            obj.WhereClause = strQuery.ToString
            Return obj.Get_SpokelocationDist(False)
        End Function

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindSpokeLocation(imgbtn.CommandName)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindSpokeLocation(imgbtn.CommandName)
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

                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property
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
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                'viewstate("currpage") = 0
                'viewstate("pagecount") = 0
                dgSpLoc.CurrentPageIndex = 0

                strQuery.Append(session("BRANCH_IDS"))
                If Not txtspokeloc.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE spokelocation Like '%" & (txtspokeloc.Text) & "%'") Else strQuery.Append(" and spokelocation Like '%" & (txtspokeloc.Text) & "%'")
                End If

                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If

                lblsearch.Text = strQuery.ToString

                Call BindSpokeLocation(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click

       
        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub

     

      
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgSpLoc_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgSpLoc.PageIndexChanged
            dgSpLoc.CurrentPageIndex = e.NewPageIndex
            Call BindSpokeLocation(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgSpLoc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgSpLoc.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim Spokeid As Integer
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
                    Spokeid = dgSpLoc.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editspokelocation.aspx?flg=2&id=" & Spokeid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    Spokeid = dgSpLoc.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editspokelocation.aspx?flg=2&id=" & Spokeid
            End Select
        End Sub 'dgatm_ItemDataBound
        Public Sub dgSpLoc_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgSpLoc.DeleteCommand
            Dim Obj As New BrinksArya.BusinessLogicLayer.SpokeLocation
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.spokelocationid = dgSpLoc.DataKeys(e.Item.ItemIndex)
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindSpokeLocation(Nothing)  ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatm_DeleteCommand

    End Class
End Namespace
