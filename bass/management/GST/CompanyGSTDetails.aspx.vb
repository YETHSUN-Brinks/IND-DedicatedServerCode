 Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS

Partial Class CompanyGSTDetails
    Inherits System.Web.UI.Page
    Protected WithEvents txtnetworkcode As TextBox
    Private ViewFlag As Boolean
    Private Image_Name As String = Nothing
    Private Image As String

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            dgcomapnystateGST.CurrentPageIndex = 0
            dgcomapnystateGST.PagerStyle.Mode = PagerMode.NumericPages
            dgcomapnystateGST.PageSize = PAGE_SIZE
            dgcomapnystateGST.PagerStyle.HorizontalAlign = HorizontalAlign.Right
            bindstate()
        End If

    End Sub
    Private Sub bindstate()
        Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.GSTSate

        ddlstatename.DataSource = Objstatename.Getstate()
        ddlstatename.DataBind()
        ddlstatename.Dispose()


        Objstatename.Dispose()
    End Sub
    Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        Dim strQuery As New StringBuilder
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

        Try
            dgcomapnystateGST.CurrentPageIndex = 0
            If Convert.ToInt32(ddlstatename.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append("COMP.stateid=" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value)) Else strQuery.Append(" and COMP.stateid =" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value) & "%'")
            End If

            If Not txtCompanyName.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append("  CompanyName like '%" & ObjCommon.StringHandler(txtCompanyName.Text) & "%'") Else strQuery.Append(" and  CompanyName like '%" & ObjCommon.StringHandler(txtCompanyName.Text) & "%'")
            End If
            If Not txtgstin.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append("  GSTIN like '%" & ObjCommon.StringHandler(txtgstin.Text) & "%'") Else strQuery.Append(" and GSTIN like '%" & ObjCommon.StringHandler(txtgstin.Text) & "%'")
            End If
            If Not txtpan.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append("  PAN like '%" & ObjCommon.StringHandler(txtpan.Text) & "%'") Else strQuery.Append(" and  PAN like '%" & ObjCommon.StringHandler(txtpan.Text) & "%'")
            End If
            If Not txtaccountno.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append("  AccountNo like '%" & ObjCommon.StringHandler(txtaccountno.Text) & "%'") Else strQuery.Append(" and  AccountNo like '%" & ObjCommon.StringHandler(txtaccountno.Text) & "%'")
            End If
            'If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
         

            lblsearch.Text = strQuery.ToString
            ' Bind the data grid with filtered records
            Call BindCompanyGST("CompanyGST")
        Catch er As Exception
            TrapError(er)
        Finally
            ObjCommon.Dispose()
        End Try
    End Sub
    Private Overloads Sub BindCompanyGST(ByVal ComandName As String)
        Dim Objcit As New BrinksArya.BusinessLogicLayer.CompanyGST

        Objcit.WhereClause = lblsearch.Text
        'If Not ComandName Is Nothing Then SortOrder = ComandName
        '' Toggle sort order
        'If Not SortAscending Then
        '    Objcit.OrderBy = "Order by " & SortOrder & " desc "
        '    Image = IMAGE_DOWN
        'Else
        '    Objcit.OrderBy = "Order by " & SortOrder
        '    Image = IMAGE_UP
        'End If

        ' Dim GetArrya As ArrayList = Objcit.GetCitCustomer(False)
        dgcomapnystateGST.DataSource = Objcit.GetData(False)
        dgcomapnystateGST.DataBind()
        ' Get and Sets the record count and page defenition
        Call PagePosition.PageInfo(dgcomapnystateGST.PageCount, dgcomapnystateGST.CurrentPageIndex, dgcomapnystateGST.Items.Count)
        Objcit.Dispose()

    End Sub
    Public Sub dgcomapnystateGST_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcomapnystateGST.DeleteCommand
        Dim companyid As Integer
        'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
        companyid = dgcomapnystateGST.DataKeys(e.Item.ItemIndex)
        Dim objGST As New BrinksArya.BusinessLogicLayer.CompanyGST
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Dim ExceptionId As Integer
        Dim ErrMsg As String = ""
        Try
            Dim confirmValue As String = Request.Form("confirm_value")
            If confirmValue = "Yes" Then
                objGST.companyid = companyid
                ExceptionId = objGST.Delete
                ' ObjCommon.UpdateBillToCustomerForXml()
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindCompanyGST(Nothing) ' Binds the datagrid with remainig record
                End If
            Else

            End If
        
        Catch er As Exception
            Call TrapError(er)
        Finally
            objGST.Dispose()
            ObjCommon.Dispose()
            If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
        End Try
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        '  Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        '   Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        '   Session("Message") = traperror.TrapError(ex)
        '   Server.Transfer(ERROR_PAGE)
        '    traperror.Dispose()
    End Sub
    Private Sub dgcomapnystateGST_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcomapnystateGST.ItemDataBound
        'Dim cmddel As ImageButton
        'Dim ibsort As ImageButton
        'Dim hledit As HyperLink
        'Dim hladd As HyperLink
        'Dim Networkid As Integer

        'Select Case e.Item.ItemType
        '    Case ListItemType.Header
        '        If Not Image_Name Is Nothing Then
        '            ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
        '            ibsort.ImageUrl = ".." & Image
        '            ibsort.Visible = True
        '        End If
        '        hladd = CType(e.Item.FindControl("hladd"), HyperLink)
        '        hladd.ToolTip = ADD_RECORD
        '    Case ListItemType.Item
        '        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
        '        cmddel.Attributes.Add("onclick", "return getconfirm();")
        '        Networkid = dgcomapnystateGST.DataKeys(e.Item.ItemIndex)
        '        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
        '        hledit.ToolTip = EDIT_RECORD
        '        hledit.NavigateUrl = "CompanyMaster.aspx?flg=2&id=" & Networkid
        '    Case (ListItemType.AlternatingItem)
        '        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
        '        cmddel.Attributes.Add("onclick", "return getconfirm();")
        '        Networkid = dgcomapnystateGST.DataKeys(e.Item.ItemIndex)
        '        hledit = CType(e.Item.FindControl("hledit"), HyperLink)
        '        hledit.ToolTip = EDIT_RECORD
        '        hledit.NavigateUrl = "CompanyMaster.aspx?flg=2&id=" & Networkid
        'End Select

    End Sub

    Protected Sub dgcomapnystateGST_PageIndexChanged(source As Object, e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcomapnystateGST.PageIndexChanged

        dgcomapnystateGST.CurrentPageIndex = e.NewPageIndex
        Call BindCompanyGST(Nothing)
    End Sub 'dgtm_PageIndexChanged
    
    Protected Sub dgcomapnystateGST_ItemCreated(sender As Object, e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcomapnystateGST.ItemCreated
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
            e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
            e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
        End If
        If e.Item.ItemType = ListItemType.AlternatingItem Then
            e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
            e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
        End If
    End Sub

End Class