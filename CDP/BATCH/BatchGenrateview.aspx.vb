

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class StopEntry
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "Batch Details Screen"

            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("StopEntry.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            ' txtfromdate.Attributes.Add("Onchange", "return CheckTodate();")
                            ibsearch.Attributes.Add("onClick", "return CheckTodate(); ")
                            txtfromdate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txtfromdate.ClientID & "','From ');")
                            txttodate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txttodate.ClientID & "','To ');")
                            SortOrder = "order by TotalAmtPC"
                            Me.dgcdp.CurrentPageIndex = 0
                            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                            dgcdp.PageSize = 16 'PAGE_SIZE
                            dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            BindBranch()
                            BindCustomer(-1)
                            'BindBillCustomer()
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(0).Selected = True
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            'BindCDP("branchname")
                            binddata()
                            'lbPending.Visible = Session("ISViewPending")
                            'lbcomplete.Visible = Session("ISViewCompleted")
                            'lbcomplete.visible = Session("ISViewCompleted")
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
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
        'Private Sub BindBillCustomer()
        '    Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
        '    O.OrderBy = "order by billtocustomer"
        '    ddlbilltocust.DataSource = O.GetCitCustomer(True)
        '    ddlbilltocust.DataBind()
        'End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
        '******************************
        'Binds a Data Grid '
        '******************************
        Private Overloads Sub BindCDP(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing

            If lblsearch.Text.Equals("") Then
                Obj.WhereClause = Session("BRANCH_IDS")
            Else
                Obj.WhereClause = lblsearch.Text
            End If
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            Dim GetAtm As ArrayList = Obj.GetCdpStopEntry(False)

            dgcdp.DataSource = GetAtm
            dgcdp.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, GetAtm.Count)
            Obj.Dispose()

        End Sub 'BindATM
        '******************************
        'Binds a Branch dropdownlist'
        '******************************
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub

    
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub 'dgtm_PageIndexChanged
        '**********************************************************************************
        'dgatm_ItemDataBound called when Item gets bound to a datagrid
        '**********************************************************************************
        Private Sub binddata()
            Dim DataTable1 As DataTable
            Dim DataRow1, DataRow2, DataRow3, DataRow4, DataRow5 As DataRow
            DataTable1 = New DataTable
            'Adding columns to the DataTable object
            DataTable1.Columns.Add(New DataColumn("Customer", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("BAIPL Stop ID", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("Cust Stop ID", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("Hierarchy code", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("Customer code", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("Account Number", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("Pick up date", GetType(String)))

            DataRow1 = DataTable1.NewRow()
            DataRow1("Customer") = "ICICI Bank"
            DataRow1("BAIPL Stop ID") = "6325"
            DataRow1("Cust Stop ID") = "5485"
            DataRow1("Hierarchy code") = "5000"
            DataRow1("Customer code") = "5000"
            DataRow1("Account Number") = "5000"
            DataRow1("Pick up date") = "01/01/2007"

            DataRow2 = DataTable1.NewRow()
            DataRow2("Customer") = "ICICI Bank"
            DataRow2("BAIPL Stop ID") = "6325"
            DataRow2("Cust Stop ID") = "5485"
            DataRow2("Hierarchy code") = "5000"
            DataRow2("Customer code") = "5000"
            DataRow2("Account Number") = "5000"
            DataRow2("Pick up date") = "01/01/2007"

            DataRow3 = DataTable1.NewRow()
            DataRow3("Customer") = "ICICI Bank"
            DataRow3("BAIPL Stop ID") = "6325"
            DataRow3("Cust Stop ID") = "5485"
            DataRow3("Hierarchy code") = "5000"
            DataRow3("Customer code") = "5000"
            DataRow3("Account Number") = "5000"
            DataRow3("Pick up date") = "01/01/2007"

            DataRow4 = DataTable1.NewRow()
            DataRow4("Customer") = "ICICI Bank"
            DataRow4("BAIPL Stop ID") = "6325"
            DataRow4("Cust Stop ID") = "5485"
            DataRow4("Hierarchy code") = "5000"
            DataRow4("Customer code") = "5000"
            DataRow4("Account Number") = "5000"
            DataRow4("Pick up date") = "01/01/2007"

            DataRow5 = DataTable1.NewRow()
            DataRow5("Customer") = "ICICI Bank"
            DataRow5("BAIPL Stop ID") = "6325"
            DataRow5("Cust Stop ID") = "5485"
            DataRow5("Hierarchy code") = "5000"
            DataRow5("Customer code") = "5000"
            DataRow5("Account Number") = "5000"
            DataRow5("Pick up date") = "01/01/2007"

            DataTable1.Rows.Add(DataRow1)
            DataTable1.Rows.Add(DataRow2)
            DataTable1.Rows.Add(DataRow3)
            DataTable1.Rows.Add(DataRow4)
            DataTable1.Rows.Add(DataRow5)

            dgcdp.DataSource = New DataView(DataTable1)

            dgcdp.DataBind()
        End Sub
    
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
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
                dgcdp.CurrentPageIndex = 0
                If Convert.ToInt32(ddlbranch.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                Else
                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid=" & Session("branchid"))
                End If

                If Convert.ToInt32(ddlcustname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                End If

                If Not txtfromdate.Text.Trim.Equals("") And Not txttodate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE pickupdate between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'") Else strQuery.Append(" and pickupdate between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'")
                End If
                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        Public Function GetDate(ByVal Date1 As Date) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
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
        Private Sub dgcdp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindCustomer(ddlbranch.SelectedItem.Value)
        End Sub
    End Class
End Namespace

