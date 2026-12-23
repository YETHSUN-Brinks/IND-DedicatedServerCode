Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Partial Class REPORTS_BillingcustrouteDetails
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Branchwise Bags Handover Report"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("CDPMISReport.aspx") '"StopTOReport.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
                            'Call bindbillcust(-1)
                            'Call bindbilltocust()
                            'Call bindCust(-1, -1)
                            'Call BindRoute()
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                'Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub bindbillcust(ByVal branchid As String)
            'Dim Objstate As New BrinksArya.BusinessLogicLayer.BiilToCust
            'Objstate.OrderBy = "order by billtocustomer"
            'Objstate.WhereClause = " where branchid in(" & branchid & ")"
            'chkbillcust.DataSource = Objstate.GetATMBillCustomer2(False)
            'Me.chkbillcust.DataBind()
            'Objstate.Dispose()

            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            chkbillcust.DataSource = obj.Getbilltocusbybranch(branchid)
            Me.chkbillcust.DataBind()
            obj.Dispose()

        End Sub
        'Sub bindbilltocust()
        '    'Dim Objstate As New BrinksArya.BusinessLogicLayer.BiilToCust
        '    'Objstate.OrderBy = "order by billtocustomer"
        '    'Objstate.WhereClause = " where branchid in(" & branchid & ")"
        '    'chkbillcust.DataSource = Objstate.GetATMBillCustomer2(False)
        '    'Me.chkbillcust.DataBind()
        '    'Objstate.Dispose()

        '    Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    chkbillcust.DataSource = obj.bindtobillcustomer1()
        '    Me.chkbillcust.DataBind()
        '    obj.Dispose()

        'End Sub
        Public Sub bindbranch()
            Dim Objbranch As New Bass.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindCust(ByVal branchid As String, ByVal billtocustomerid As String)
            'Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            'obj.OrderBy = " order by customername"
            'obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and  branchid in(" & branchid & ")"
            'chkcust.DataSource = obj.GetBillToCustomerDetailinfo3(False)
            'Me.chkcust.DataBind()
            'obj.Dispose()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            chkcust.DataSource = obj.Getcustomerbybranchbill(branchid, billtocustomerid)
            Me.chkcust.DataBind()
            obj.Dispose()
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
        Function GetValueUncheck(ByVal cbl As CheckBoxList) As String
            Dim objItem As ListItem
            Dim StrBuilder As StringBuilder = New StringBuilder
            StrBuilder.Append("")
            For Each objItem In CType(cbl, CheckBoxList).Items
                If objItem.Selected = False Then
                    If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Value)
                End If
            Next
            Return StrBuilder.ToString

        End Function
        Function GetTextUncheck(ByVal cbl As CheckBoxList) As String
            Dim objItem As ListItem
            Dim StrBuilder As StringBuilder = New StringBuilder
            StrBuilder.Append("")
            For Each objItem In CType(cbl, CheckBoxList).Items
                If objItem.Selected = False Then
                    If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Text) Else StrBuilder.Append(objItem.Text)
                End If
            Next
            Return StrBuilder.ToString

        End Function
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
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid = ddlbranch.SelectedValue.ToString
            Dim billtocustomerid = IIf(chkallBilltocust.Checked = True, "", ObjCommon.GetControlValue(Me.chkbillcust))
            Dim routeid = ObjCommon.GetControlValue(Me.chkroute)
            Dim customerid As String
            Dim customername As String
            customerid = IIf(chkallBilltocust.Checked = True, "", ObjCommon.GetControlValue(Me.chkcust))
            customername = IIf(Me.CheckBox1.Checked = True, "ALL", ObjCommon.GetControlTextValue(Me.chkcust))


            Dim branchname = Me.ddlbranch.SelectedItem.Text.ToString 'ObjCommon.GetControlTextValue(Me.chkbranch)
            Dim billtocustomer = IIf(chkallBilltocust.Checked = True, "ALL", ObjCommon.GetControlTextValue(Me.chkbillcust))

            Dim rblShowReport = Me.rblReportList.SelectedValue

            Dim sb As New StringBuilder

            If Not String.IsNullOrEmpty(branchid) Then
                sb.Append(" where dbo.t_stop.branchid in (" & branchid & ") and pickupdate='" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "'")
            End If

            If Not String.IsNullOrEmpty(billtocustomerid) Then
                If sb.Length > 0 Then sb.Append(" and dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")") Else sb.Append(" where dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")")
            End If

            If Not String.IsNullOrEmpty(customerid) Then
                If sb.Length > 0 Then sb.Append(" and dbo.t_stop.customerid in (" & customerid & ")") Else sb.Append(" where dbo.t_stop.customerid in (" & customerid & ")")
            End If
            If Not String.IsNullOrEmpty(routeid) Then
                If sb.Length > 0 Then sb.Append(" and dbo.t_route.routeid in (" & routeid & ")") Else sb.Append(" where dbo.t_route.routeid in (" & routeid & ")")
            End If
          

            ''If Not String.IsNullOrEmpty(Me.txtfromdate.Text.ToString()) Then
            '    If sb.Length > 0 Then sb.Append(" and dbo.t_cdpstopentry.pickupdate=" & Me.txtfromdate.Text.Trim) Else sb.Append(" where dbo.t_cdpstopentry.pickupdate=" & Me.txtfromdate.Text.Trim)
            'End If

            'Server.Transfer("viewcustdetail.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&rblShowReport=" & rblShowReport & "&billcustid=" & billtocustomerid)

            Server.Transfer("ViewHandoverBagDetails.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&rblShowReport=" & rblShowReport & "&billcustid=" & billtocustomerid & "&fromdate=" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & " &brinchids=" & branchid & "&custmerid=" & customerid & "&routeid=" & routeid)
        End Sub
        Public Sub BindRoute(ByVal branchid As String, ByVal dtfrom As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dt = DateTime.ParseExact(dtfrom, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            'Dim dt = ObjCommon.GetUSFormatDate("dtfrom")
            'obj.OrderBy = " order by customername"
            'obj.WhereClause = " where  branchid in(" & branchid & ")"
            chkroute.DataSource = obj.Getrouteforbranch(branchid, dt)
            Me.chkroute.DataBind()
            obj.Dispose()
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ddlbranch.SelectedValue.ToString
            Dim dtfrom = txtfromdate.Text
            If branch <> "" Then
                Call bindbillcust(branch)
                Call BindRoute(branch, dtfrom)
            Else
                Call bindbillcust(-1)
            End If
            ObjCommon.Dispose()
        End Sub
        Public Sub bindCust(ByVal branchid As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where branchid in(" & branchid & ")"
            chkcust.DataSource = obj.GetBillToCustomerDetailinfo(False)
            Me.chkcust.DataBind()
            obj.Dispose()
        End Sub

        Protected Sub chkbillcust_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged

            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ddlbranch.SelectedValue.ToString
            Dim billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
            Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)
            If branch <> "" And billtocustomerid <> "" Then
                Call bindCust(branch, billcust)
            Else
                Call bindCust(-1, -1)
            End If
        End Sub
    End Class
End Namespace
