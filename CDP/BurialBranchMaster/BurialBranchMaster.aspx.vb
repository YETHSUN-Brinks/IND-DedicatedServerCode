'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\branch\bcust\Stub_branchcustomer_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\branch\bcust\branchcustomer.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS

Namespace BASS

    'Public Class BranchCustomer
    Public Class BurialBranchMaster

        Inherits System.Web.UI.Page

        Protected WithEvents dlbc1 As System.Web.UI.WebControls.DataList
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
        Protected WithEvents ddlstatus As System.Web.UI.WebControls.DropDownList
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents lbDepartmentid As LinkButton
        Protected WithEvents PagePosition As pagecount
        Private ViewFlag As Boolean
        Private currpage As Integer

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

            Master.Page.Title = "Burial Branch Master"
            'Try
            'ddlbranch.Focus()
            'lblsearch.Text = session("BRANCH_IDS")
            If Not Page.IsPostBack Then
                Dim BassMst As MPBASSMain = Me.Master
                RetValue = BassMst.GetPermission("BurialBranchMaster.aspx")

                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then
                        Call BindState()
                        Call BindBurialBank()
                        Call BindGrid()
                        ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    Else
                        ViewFlag = True
                    End If
                End If
            End If
            'Catch er As Exception
            '    Call TrapError(er)
            'Finally
            '    If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            'End Try

        End Sub

        Public Sub gvBurialBranch_RowCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvBurialBranch.RowCommand

            If e.CommandName = "btnEdit" Then
                Dim rowindex As Integer = Convert.ToInt32(e.CommandArgument)
                Dim BurialBankBranchID = CType(gvBurialBranch.Rows(rowindex).FindControl("lblburialbankbranchid"), Label).Text

                Server.Transfer("./editBurialBranchMaster.aspx?flg=2&burialBankBranchID=" + BurialBankBranchID)
            End If
        End Sub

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
            BindGrid()
        End Sub

        Public Sub BindState()

            Dim ObjBurialBankBranchMaster As New BASS.BrinksArya.BusinessLogicLayer.BurialBankBranchMaster
            ddlState.DataSource = ObjBurialBankBranchMaster.GetAllStates()
            ddlState.DataValueField = "Stateid"
            ddlState.DataTextField = "Statename"
            ddlState.DataBind()

            ddlState.Items.Insert(0, New ListItem("--select--", "0"))

        End Sub

        Private Sub BindBurialBank()

            Dim objBurialBankBranchMaster As New BrinksArya.BusinessLogicLayer.BurialBankBranchMaster

            ddlBankName.DataSource = objBurialBankBranchMaster.GetBurialBank.Tables(0)
            ddlBankName.DataTextField = "bankname"
            ddlBankName.DataValueField = "burialbankid"
            ddlBankName.DataBind()

            ddlBankName.Items.Insert(0, New ListItem("--select--", "0"))

        End Sub

        Private Sub BindGrid(Optional ByVal sortexpression As String = "")

            Dim objBurialBankBranchMaster As New BrinksArya.BusinessLogicLayer.BurialBankBranchMaster

            Dim objpds As New PagedDataSource

            If String.IsNullOrEmpty(ddlState.SelectedValue) = False Then
                objBurialBankBranchMaster.stateID = Convert.ToInt32(ddlState.SelectedValue)
            End If

            If String.IsNullOrEmpty(ddlBankName.SelectedValue) = False Then
                objBurialBankBranchMaster.burialBankID = Convert.ToInt32(ddlBankName.SelectedValue)
            End If

            objBurialBankBranchMaster.Location = txtLocation.Text
            objBurialBankBranchMaster.burialBankBranchID = 0

            Dim dt As DataTable = objBurialBankBranchMaster.GetBurialBankBranchMaster().Tables(0)
            Dim EmptyDataSourceFlag As Boolean = False

            If dt.Rows.Count = 0 Then
                dt.Rows.Add(dt.NewRow())
                EmptyDataSourceFlag = True
            End If

            If sortexpression = "" Then
                gvBurialBranch.DataSource = dt
            Else
                gvBurialBranch.DataSource = Sorting(dt, sortexpression)
            End If

            gvBurialBranch.DataBind()

            If EmptyDataSourceFlag = True Then
                gvBurialBranch.Rows(0).Visible = False
            End If

        End Sub

        Private Function Sorting(ByVal dt As DataTable, ByVal sortexpression As String) As DataView

            Dim dv As New DataView
            If String.IsNullOrEmpty(ViewState("sortdirection")) Then
                ViewState("sortdirection") = "Asc"
            ElseIf ViewState("sortdirection") = "Asc" Then
                ViewState("sortdirection") = "Desc"
            Else
                ViewState("sortdirection") = "Asc"
            End If

            If dt.Rows.Count > 0 Then
                dv = New DataView(dt)
                dv.Sort = sortexpression + " " + ViewState("sortdirection")
            End If

            Return dv

        End Function

        Protected Sub gvBurialBranch_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvBurialBranch.PageIndexChanging
            gvBurialBranch.PageIndex = e.NewPageIndex
            BindGrid()
        End Sub

        Protected Sub gvBurialBranch_Sorting(sender As Object, e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvBurialBranch.Sorting
            BindGrid(e.SortExpression)
        End Sub
    End Class

End Namespace
