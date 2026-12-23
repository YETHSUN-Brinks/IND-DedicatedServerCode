Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS
    Partial Class management_feeder_feederbranchname
        Inherits System.Web.UI.Page
        Private Image_Name As String = Nothing
        Private Image As String
        Private ViewFlag As Boolean
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer

            Master.Page.Title = "feeder"

            If Not Page.IsPostBack Then
                '    Dim BassMst As MPBASSMain = Me.Master
                '    RetValue = BassMst.GetPermission("feederbranchname.aspx")
                '    If RetValue <= 0 Then
                '        ViewFlag = True
                '    End If

                'Else
                '    If (RetValue And 1) / 1 Then
                dgfeeder.CurrentPageIndex = 0
                dgfeeder.PagerStyle.Mode = PagerMode.NumericPages
                dgfeeder.PageSize = PAGE_SIZE
                dgfeeder.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                lblsearch.Text = " where 1=2"
                Bindfeeder("FeederBranchName")
                bindbranch()
                BindBillingCust()
              
                'Else
                '    ViewFlag = True
            End If
            'End If
        End Sub
        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            ddlbranch.Dispose()
        End Sub
        Sub BindBillingCust()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            objbillingcust.OrderBy = " Order by billtocustomer"
            'objbillingcust.WhereClause = " where branchid=" & branchid
            ddlbillingcust.DataSource = objbillingcust.GetAtmBillToCustomer(True)
            ddlbillingcust.DataBind()
            objbillingcust.Dispose()
        End Sub
        Sub BindCustomer(ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            objcust.OrderBy = " Order by customercode"
            objcust.WhereClause = " where  billtocustomerid = " & billtocustomerid
            ddlcustomer.DataSource = objcust.GetBillToCustomer(True) 'Gets Customers Collection
            'ddlcustomer.DataSource = objcust.GetBillToCustomer(True) 'Gets Customers Collection
            ddlcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Protected Sub ddlbillingcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillingcust.SelectedIndexChanged
            Call BindCustomer(ddlbillingcust.SelectedItem.Value)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindfeeder(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindfeeder(imgbtn.CommandName)
        End Sub

        Private Overloads Sub Bindfeeder(ByVal ComandName As String)
            Dim Objfeeder As New BrinksArya.BusinessLogicLayer.FeederBranch

            Objfeeder.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objfeeder.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Objfeeder.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If
            Dim Getfeeder As ArrayList = Objfeeder.GetFeeder(True)

            dgfeeder.DataSource = Getfeeder
            dgfeeder.DataBind()

            Call PagePosition.PageInfo(dgfeeder.PageCount, dgfeeder.CurrentPageIndex, Getfeeder.Count)
            Objfeeder.Dispose()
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

        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dgfeeder.CurrentPageIndex = 0

            If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))

            End If

            If Not txtfeederbranch.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE FeederBranchName like '%" & ObjCommon.StringHandler(txtfeederbranch.Text) & "%'") Else strQuery.Append(" and FeederBranchName like '%" & ObjCommon.StringHandler(Me.txtfeederbranch.Text) & "%'")
            End If

            If Convert.ToInt32(ddlbillingcust.SelectedValue) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))

            End If

            If ddlcustomer.SelectedItem.Text <> "--Select--" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcustomer.SelectedItem.Value))
            End If

            If Not txtAccno.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE account_number like '%" & ObjCommon.StringHandler(txtAccno.Text) & "%'") Else strQuery.Append(" and account_number like '%" & ObjCommon.StringHandler(Me.txtAccno.Text) & "%'")
            End If


            lblsearch.Text = strQuery.ToString
            ' Bind the data grid with filtered records
            'If dgatmLocation.CurrentPageIndex > 0 Then dgatmLocation.CurrentPageIndex = 0
            Call Bindfeeder(Nothing)
            'Catch er As Exception
            '    TrapError(er)
            'Finally
            '    ObjCommon.Dispose()
            'End Try
        End Sub

        Protected Sub dgfeeder_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgfeeder.DeleteCommand
            Dim bcid As Integer = dgfeeder.DataKeys(e.Item.ItemIndex)
            Dim obfeeder As New BrinksArya.BusinessLogicLayer.FeederBranch
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                obfeeder.FeederBranchId = bcid
                ExceptionId = obfeeder.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindfeeder(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er.ToString)
            Finally
                obfeeder.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
        Protected Sub dgfeeder_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgfeeder.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim FeederBranchId As Integer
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
                    'e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='Green'")
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    FeederBranchId = dgfeeder.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editfeederbranchname.aspx?flg=2&id=" & FeederBranchId
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    FeederBranchId = dgfeeder.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editfeederbranchname.aspx?flg=2&id=" & FeederBranchId
            End Select
        End Sub

        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer("../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub

        Protected Sub dgfeeder_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgfeeder.PageIndexChanged
            dgfeeder.CurrentPageIndex = e.NewPageIndex
            Call Bindfeeder(Nothing)
        End Sub
    End Class

End Namespace