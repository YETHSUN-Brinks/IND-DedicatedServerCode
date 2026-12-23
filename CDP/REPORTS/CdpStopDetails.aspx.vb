Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer

Partial Class REPORTS_CdpStopDetails
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
      
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        ScriptManager1.RegisterPostBackControl(btnShow)
        If Not Page.IsPostBack Then
            'FillBranch()
            ''bindbillcust(-1)
            'FillBillToCustomer()
        End If
    End Sub

    Private Sub FillBranch()
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.WhereClause = Session("BRANCH_IDS")
        chkbranch.DataSource = Objbranch.Getbranch(False)
        chkbranch.DataBind()
        Objbranch.Dispose()
    End Sub
    Private Function GetText(ByVal chkl As CheckBoxList)
        Dim i As Integer
        Dim str, name As String
        For i = 0 To chkl.Items.Count - 1
            If chkl.Items(i).Selected = True Then
                str = str & "," & chkl.Items(i).Text
            End If
        Next
        If str Is Nothing Then
            name = ""
        Else
            name = Right(str, Len(str) - 1)
            name = name.Replace("&", " and ")
        End If
        Return name
    End Function
    'Function GetValueUncheck(ByVal cbl As CheckBoxList) As String
    '    Dim objItem As ListItem
    '    Dim StrBuilder As StringBuilder = New StringBuilder
    '    StrBuilder.Append("")
    '    For Each objItem In CType(cbl, CheckBoxList).Items
    '        If objItem.Selected = False Then
    '            If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Value)
    '        End If
    '    Next
    '    Return StrBuilder.ToString

    'End Function
    'Function GetTextUncheck(ByVal cbl As CheckBoxList) As String
    '    Dim objItem As ListItem
    '    Dim StrBuilder As StringBuilder = New StringBuilder
    '    StrBuilder.Append("")
    '    For Each objItem In CType(cbl, CheckBoxList).Items
    '        If objItem.Selected = False Then
    '            If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Text) Else StrBuilder.Append(objItem.Text)
    '        End If
    '    Next
    '    Return StrBuilder.ToString
    'End Function
    Private Sub FillBillToCustomer()
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim objBillingCustomer As New BillToCustDt
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        If branch <> "" Then
            'objBillingCustomer.WhereClause = " where branchid in(" & branch & ")"
            objBillingCustomer.WhereClause = " WHERE exists(select items from dbo.Split('" & branch & "',',') where items=branchid)"
        Else
            'objBillingCustomer.WhereClause = " WHERE branchid in (" + Session("branchids") + ")"
            objBillingCustomer.WhereClause = " WHERE exists(select items from dbo.Split('" & Session("branchids") & "',',') where items=branchid)"
        End If
        chkbillcust.DataSource = objBillingCustomer.GetBillToCustomer(False)
        Me.chkbillcust.DataBind()
        objBillingCustomer.Dispose()
    End Sub

    'Private Sub FillCustomer()
    '    Dim objBillingCustomer As New BillToCustDt

    '    If ddlBilltocustomer.SelectedValue > 0 Then
    '        objBillingCustomer.WhereClause = " WHERE billtocustomerid=" + ddlBilltocustomer.SelectedValue
    '        ddlCustomer.DataSource = objBillingCustomer.GetdistBillCust()
    '        ddlCustomer.DataTextField = "customername"
    '        ddlCustomer.DataValueField = "customerid"
    '        ddlCustomer.DataBind()
    '        ddlCustomer.Items.Insert(0, New ListItem("--Select--", "0"))
    '    Else
    '        ddlCustomer.DataSource = Nothing
    '        ddlCustomer.DataBind()
    '        ddlCustomer.Items.Insert(0, New ListItem("--Select--", "0"))
    '    End If


    'End Sub

    'Protected Sub ddlBranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBranch.SelectedIndexChanged
    '    FillBillToCustomer()
    'End Sub

    'Protected Sub ddlBilltocustomer_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBilltocustomer.SelectedIndexChanged
    '    FillCustomer()
    'End Sub

    Protected Sub btnShow_Click(sender As Object, e As System.EventArgs) Handles btnShow.Click
        'Dim branchids As String = "0"
        'Dim billtocustomerid As String = "0"
        'Dim customerid As String = "0"
        'Dim statusid As String = ddlStatus.SelectedValue

        'If ddlBranch.SelectedValue > 0 Then
        '    branchids = ddlBranch.SelectedValue
        'Else
        '    branchids = Session("branchids")
        'End If

        'If ddlBilltocustomer.SelectedValue > 0 Then
        '    billtocustomerid = ddlBilltocustomer.SelectedValue
        'End If

        'If ddlCustomer.SelectedValue > 0 Then
        '    customerid = ddlCustomer.SelectedValue
        'End If
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branchids = ObjCommon.GetControlValue(Me.chkbranch) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
        Dim billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
        Dim billtocustomer = ObjCommon.GetControlTextValue(Me.chkbillcust)
        Dim customerid = ObjCommon.GetControlValue(Me.chkcust)
        Dim customername = ObjCommon.GetControlTextValue(Me.chkcust)
        Dim statusid As String = ddlStatus.SelectedValue
        Dim sb As New StringBuilder

        If Not String.IsNullOrEmpty(branchids) Then
            If sb.Length > 0 Then sb.Append(" where dbo.V_Stop.branchid in (" & branchids & ") ") Else sb.Append(" where dbo.V_Stop.branchid in (" & branchids & ")")
        End If

        If Not String.IsNullOrEmpty(billtocustomerid) Then
            If sb.Length > 0 Then sb.Append(" and dbo.V_Stop.billtocustomerid in (" & billtocustomerid & ")") Else sb.Append(" where dbo.V_Stop.billtocustomerid in (" & billtocustomerid & ")")
        End If

        If Not String.IsNullOrEmpty(customerid) Then
            If sb.Length > 0 Then sb.Append(" and dbo.V_Stop.customerid in (" & customerid & ")") Else sb.Append(" where dbo.V_Stop.customerid in (" & customerid & ")")
        End If
        Server.Transfer("ViewStopDetails.aspx?branchids=" + branchids + "&billcustid=" + billtocustomerid + "&customerid=" + customerid + "&statusid=" + statusid)
    End Sub

    Protected Sub btnExit_Click(sender As Object, e As System.EventArgs) Handles btnExit.Click
        Response.Redirect("~/default.aspx")
    End Sub

    Protected Sub chkbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)
        If branch <> "" Then
            Call bindbillcust(branch)
        Else
            Call bindbillcust(-1)
        End If
        ObjCommon.Dispose()
    End Sub
    Sub bindbillcust(ByVal branchids As String)
        Dim objBillingCustomer As New BillToCustDt
        'Dim objBillingCustomer As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        objBillingCustomer.OrderBy = "order by billtocustomer"
        objBillingCustomer.WhereClause = " WHERE exists(select items from dbo.Split('" & branchids & "',',') where items=branchid)"
        chkbillcust.DataSource = objBillingCustomer.GetBillToCustomer(False)
        Me.chkbillcust.DataBind()
        objBillingCustomer.Dispose()
    End Sub

    Protected Sub chkbillcust_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged
        Dim objBillingCustomer As New BillToCustDt
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        Dim billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
        Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)
        If branch <> "" And billtocustomerid <> "" Then
            Call bindCust(branch, billtocustomerid)
        ElseIf branch = "" And billtocustomerid <> "" Then
            Call bindCust(billtocustomerid)
        Else
            Call bindCust(-1, -1)
        End If
    End Sub
    Public Sub bindCust(ByVal branchids As String, ByVal billtocustomerid As String)
        Dim objBillingCustomer As New BillToCustDt
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        objBillingCustomer.WhereClause = " where branchid in(" & branchids & ") and billtocustomerid in(" & billtocustomerid & ")"
        ' objBillingCustomer.WhereClause = " WHERE exists(select items from dbo.Split('" & billtocustomerid & "',',') where items=billtocustomerid)"
        chkcust.DataSource = objBillingCustomer.GetdistBillCust()
        ' chkcust.DataSource = objBillingCustomer.GetBillToCustomerDetailinfo(False)
        Me.chkcust.DataBind()
        objBillingCustomer.Dispose()
    End Sub
    Public Sub bindCust(ByVal billtocustomerid As String)
        Dim objBillingCustomer As New BillToCustDt
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        'objBillingCustomer.WhereClause = " where branchid in(" & branchids & ") and billtocustomerid in(" & billtocustomerid & ")"
        objBillingCustomer.WhereClause = " WHERE exists(select items from dbo.Split('" & billtocustomerid & "',',') where items=billtocustomerid)"
        chkcust.DataSource = objBillingCustomer.GetdistBillCust()
        ' chkcust.DataSource = objBillingCustomer.GetBillToCustomerDetailinfo(False)
        Me.chkcust.DataBind()
        objBillingCustomer.Dispose()
    End Sub
   

    Protected Sub Timer1_Tick(sender As Object, e As System.EventArgs) Handles Timer1.Tick
        FillBranch()
        FillBillToCustomer()
        Timer1.Enabled = False
    End Sub
End Class

