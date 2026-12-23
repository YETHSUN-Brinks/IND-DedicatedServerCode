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
    Public Class BurialBranchMapping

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

            Master.Page.Title = "Burial Branch Mapping"
            'Try
            ddlbranch.Focus()


            'lblsearch.Text = session("BRANCH_IDS")
            If Not Page.IsPostBack Then
                Dim BassMst As MPBASSMain = Me.Master
                RetValue = BassMst.GetPermission("BurialBranchMapping.aspx")



                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then

                        'SortOrder = "order by branchname"
                        'ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Call bindbranch()
                        'ddlbranch.ClearSelection()
                        'If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                        '    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        'End If
                        '' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        'lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                        Call BindBurialBank()
                        Call BindGrid()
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

        Function SortArray() As String
            If Not SortAscending Then
                Image = IMAGE_DOWN
                Return "Order by " & SortOrder & " desc "
            Else
                Image = IMAGE_UP
                Return "Order by " & SortOrder
            End If
        End Function


        Private Sub BindBurialBank()

            Dim objBurialBankBranch As New BrinksArya.BusinessLogicLayer.BurialBankBranch

            Dim dt As DataTable = objBurialBankBranch.GetBurialBank().Tables(0)
            ddlBankName.DataSource = dt
            ddlBankName.DataTextField = "bankname"
            ddlBankName.DataValueField = "burialbankid"
            ddlBankName.DataBind()

            ddlBankName.Items.Insert(0, New ListItem("--select--", "0"))

        End Sub

        Private Sub BindGrid(Optional ByVal command As String = "")

            Dim objBurialBankBranch As New BrinksArya.BusinessLogicLayer.BurialBankBranch

            Dim objpds As New PagedDataSource

            If String.IsNullOrEmpty(ddlbranch.SelectedValue) = False Then
                objBurialBankBranch.branchID = Convert.ToInt32(ddlbranch.SelectedValue)
            End If

            If String.IsNullOrEmpty(ddlBankName.SelectedValue) = False Then
                objBurialBankBranch.burialBankID = Convert.ToInt32(ddlBankName.SelectedValue)
            End If

            Dim dt As DataTable = objBurialBankBranch.GetBurialBranchMappingSummary().Tables(0)
            Dim EmptyDataSourceFlag As Boolean = False

            If dt.Rows.Count = 0 Then
                dt.Rows.Add(dt.NewRow())
                EmptyDataSourceFlag = True
            End If

            gvBurialBranch.DataSource = dt
            gvBurialBranch.DataBind()

            If EmptyDataSourceFlag = True Then
                gvBurialBranch.Rows(0).Visible = False
            End If

        End Sub

        Public Sub gvBurialBranch_RowCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvBurialBranch.RowCommand
            If e.CommandName = "btnEdit" Then
                Dim rowindex As Integer = Convert.ToInt32(e.CommandArgument)
                lblBankIDselected.Text = CType(gvBurialBranch.Rows(rowindex).FindControl("lblBankNameid"), Label).Text
                lblBranchIDselected.Text = CType(gvBurialBranch.Rows(rowindex).FindControl("lblBranchid"), Label).Text



                Server.Transfer("./editBurialBranchMapping.aspx?BankID=" + lblBankIDselected.Text + "&BranchID=" + lblBranchIDselected.Text)
            End If
        End Sub

        Private Sub gvBurialBranch_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvBurialBranch.RowDataBound

        End Sub

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindGrid(imgbtn.CommandName)
        End Sub

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindGrid(imgbtn.CommandName)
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
            BindGrid()
        End Sub

        Public Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub

        Protected Sub gvBurialBranch_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvBurialBranch.PageIndexChanging
            gvBurialBranch.PageIndex = e.NewPageIndex
            BindGrid()
        End Sub
    End Class

End Namespace
