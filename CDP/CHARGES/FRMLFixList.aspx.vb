Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class FRMLFixList

        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean



        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "CDP Rule "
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
                            Call BindBranch()
                            Call BindCustomer(-1)
                            Call BindBillCustomer()
                            Call BindCDP("billtocustomer,customername,stopname")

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
        Private Sub BindBillCustomer()
            Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
            O.OrderBy = "order by billtocustomer"
            ddlbilltocust.DataSource = O.GetCitCustomer(True)
            ddlbilltocust.DataBind()
        End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.Customer
            'objbank.WhereClause = " where branchid =" & branchid
            objbank.OrderBy = " Order by customername"
            ddlcustname.DataSource = objbank.GetCustomer(True)
            'ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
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
        Private Overloads Sub BindCDP(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.FixVariableRule
            Dim ds As New DataSet


            If Not lblsearch.Text.Equals("") Then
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

            ds = Obj.GetRuleForListing()
            dgcdp.DataSource = ds
            dgcdp.DataBind()

            ' Get and Sets the record count and page defenition

            Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, ds.Tables(0).Rows.Count)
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
        Private Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound
            Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hdnBillCutId As HiddenField
            Dim hdnCustId As HiddenField
            Dim hdnBranchId As HiddenField
            Dim hdnStopId As HiddenField

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'

                    hdnBillCutId = CType(e.Item.FindControl("hdnBillCutId"), HiddenField)
                    hdnCustId = CType(e.Item.FindControl("hdnCustId"), HiddenField)
                    hdnBranchId = CType(e.Item.FindControl("hdnBranchId"), HiddenField)
                    hdnStopId = CType(e.Item.FindControl("hdnStopId"), HiddenField)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = "Edit Information"
                    hledit.NavigateUrl = "FRMFix.aspx?flg=2&billcustid=" & hdnBillCutId.Value & "&custid=" & hdnCustId.Value & "&branchid=" & hdnBranchId.Value & "&stopid=" & hdnStopId.Value

                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                    
                    hdnBillCutId = CType(e.Item.FindControl("hdnBillCutId"), HiddenField)
                    hdnCustId = CType(e.Item.FindControl("hdnCustId"), HiddenField)
                    hdnBranchId = CType(e.Item.FindControl("hdnBranchId"), HiddenField)
                    hdnStopId = CType(e.Item.FindControl("hdnStopId"), HiddenField)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = "Edit Information"
                    hledit.NavigateUrl = "FRMFix.aspx?flg=2&billcustid=" & hdnBillCutId.Value & "&custid=" & hdnCustId.Value & "&branchid=" & hdnBranchId.Value & "&stopid=" & hdnStopId.Value

            End Select

        End Sub
        '**********************************************************************************************************************
        ''Gets key value (i.e.atmid )of Seletecd record from DataGrid and Delete atm from Database 
        '**********************************************************************************************************************
        Public Sub dgcdp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcdp.DeleteCommand
            Dim stopid As String
            Dim Obj As New BrinksArya.BusinessLogicLayer.FixVariableRule

            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            stopid = dgcdp.DataKeys(e.Item.ItemIndex)

            Try
                Obj.stopid = stopid
                ExceptionId = Obj.DeleteRule
                If ExceptionId = 1 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('Rule has been deleted successfully.')</script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Call BindCDP(Nothing) ' Binds the datagrid with remainig record
                ElseIf ExceptionId = -1 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('Rule Not Exists.')</script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                ElseIf ExceptionId = -2 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('Contact Admin.')</script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                Else

                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Dim objc As New BrinksArya.BusinessLogicLayer.Common

                objc.Dispose()
                Obj.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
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
                If Convert.ToInt32(ddlbilltocust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE CDPRule.billtocustomerid=" & ObjCommon.StringHandler(ddlbilltocust.SelectedItem.Value)) Else strQuery.Append(" and CDPRule.billtocustomerid=" & ObjCommon.StringHandler(ddlbilltocust.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlcustname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE CDPRule.customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and CDPRule.customerid =" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE T_Stop.branchid=" & ObjCommon.StringHandler(Me.ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and T_Stop.branchid =" & ObjCommon.StringHandler(Me.ddlbranch.SelectedItem.Value))
                End If

                If Not Me.txtstopname.Text.Trim.ToString().Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE T_Stop.stopname like '%" & ObjCommon.StringHandler(Me.txtstopname.Text.Trim) & "%'") Else strQuery.Append(" and T_Stop.stopname like '%" & ObjCommon.StringHandler(Me.txtstopname.Text.Trim) & "%'")
                End If

                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
       
    End Class
End Namespace