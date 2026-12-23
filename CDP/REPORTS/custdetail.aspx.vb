Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Partial Class REPORTS_custdetail
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Dim IsCustomerReportAccess As Integer
        Dim UserID As String

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Branch wise Summary Report"
                    'lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                    tsservicecustomer.Visible = False
                    trddlcustomer.Visible = True
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPMISReport.aspx") '"StopTOReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            ' Added On 04-01-2019 Mrunmay

                            UserID = Session("UserId")
                            CheckCustomerReportAccess(UserID)

                            bindbranch()
                            Call bindbillcust(-1)
                            Call bindCust(-1, -1)
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                            txttodate.Text = objcommon.getBritishFormatDate(Now().Date)
                            'lbsubmit.Attributes.Add("onclick", "return CheckTodate();checktotime(" & ddlcutoffhr.ClientID & "," & ddlcutoffmin.ClientID & ");")
                            lbsubmit.Attributes.Add("onclick", "return CheckTodate();")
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

        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            chkbranch.DataSource = Objbranch.Getbranch(False)
            chkbranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Sub bindbillcust(ByVal branchid As String)

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.OrderBy = "order by billtocustomer"
            Objstate.WhereClause = " where branchid in(" & branchid & ")"
            chkbillcust.DataSource = Objstate.GetCdpBillCustomer2(True)
            Me.chkbillcust.DataBind()
            Objstate.Dispose()

        End Sub

        Public Sub bindCust(ByVal billtocustomerid As String, ByVal branchid As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and  branchid in(" & branchid & ")"
            chkcust.DataSource = obj.GetBillToCustomerDetailinfo(False)
            Me.chkcust.DataBind()
            obj.Dispose()

        End Sub

        Public Sub bindCustRBK(ByVal billtocustomerid As String, ByVal branchid As String, ByVal RouteType As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and CustomerTypeID=" & RouteType & "  and  branchid in(" & branchid & ")"
            chkcust.DataSource = obj.GetBillToCustomerDetailinfoRBK(False)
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

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid = ObjCommon.GetControlValue(Me.chkbranch) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
            Dim billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
            Dim customerid As String
            Dim customername As String
            Dim rtype As String
            Dim DSB As String
            Dim RepType As String
            If rdbtnbybillingcustomer.Checked Then
                rtype = "ByBill"
                customerid = ObjCommon.GetControlValue(Me.chkcust)
                customername = ObjCommon.GetControlTextValue(Me.chkcust)
                'customerid = Nothing

            Else
                rtype = "ByCust"
                customerid = Me.ddlbindcustomer.SelectedValue
                customername = Me.ddlbindcustomer.SelectedItem.Text
            End If

            If DSBRadioBtn.Checked = True Then
                DSB = "DSB"
            Else
                DSB = "CMS"
            End If
            If RTCopBtn.Checked = True Then 'added by priyanka on 09052025
                RepType = "Cooperate"
            Else
                RepType = "Retail"
            End If

            Dim branchname = ObjCommon.GetControlTextValue(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
            Dim billtocustomer = ObjCommon.GetControlTextValue(Me.chkbillcust)
            'Server.Transfer("viewcustdetail.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & branchid & "&branchname=" & branchname & "&billtocustid=" & billtocustomerid & "&billtocust=" & billtocustomer & "&custid=" & customerid & "&customername=" & customername & "&fromdate=" & txtfromdate.Text & "&todate=" & txttodate.Text)
            Dim rblShowReport = Me.rblReportList.SelectedValue

            Dim sb As New StringBuilder

            If Not String.IsNullOrEmpty(branchid) Then
                sb.Append(" where dbo.t_stop.branchid in (" & branchid & ") and pickupdate between '" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "' and '" & ObjCommon.GetUSFormatDate(txttodate.Text) & "' ")
            End If


            If Not String.IsNullOrEmpty(billtocustomerid) Then
                If sb.Length > 0 Then sb.Append(" and dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")") Else sb.Append(" where dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")")
            End If

            If Not String.IsNullOrEmpty(customerid) Then
                If sb.Length > 0 Then sb.Append(" and dbo.t_stop.customerid in (" & customerid & ")") Else sb.Append(" where dbo.t_stop.customerid in (" & customerid & ")")
            End If


            ''If Not String.IsNullOrEmpty(Me.txtfromdate.Text.ToString()) Then
            '    If sb.Length > 0 Then sb.Append(" and dbo.t_cdpstopentry.pickupdate=" & Me.txtfromdate.Text.Trim) Else sb.Append(" where dbo.t_cdpstopentry.pickupdate=" & Me.txtfromdate.Text.Trim)
            'End If

            'Server.Transfer("viewcustdetail.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&rblShowReport=" & rblShowReport & "&billcustid=" & billtocustomerid)




            Server.Transfer("viewcustdetail.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&rblShowReport=" & rblShowReport & "&billcustid=" & billtocustomerid & "&fromdate=" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "&todate=" & ObjCommon.GetUSFormatDate(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&rtype=" & rtype & "&DSB=" & DSB & "&RepType=" & RepType)
        End Sub

        Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged ' Changes on 04-01-2019 Mrunmay
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)

            UserID = Session("UserId")
            IsCustomerReportAccess = Session("IsCustomerReportAccess")

            If branch <> "" Then

                If IsCustomerReportAccess = 1 Then
                    Call bindbillcustfromCustomerAccess(branch, UserID)
                Else
                    Call bindbillcust(branch)
                End If

                'Call bindbillcust(branch)

            Else
                Call bindbillcust(-1)

            End If

            ObjCommon.Dispose()
        End Sub

        Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged 'Changes on 04-01-2018 Mrunmay

            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)

            UserID = Session("UserId")
            IsCustomerReportAccess = Session("IsCustomerReportAccess")

            If rdbtnbybillingcustomer.Checked = True Then
                If (chkbillcust.SelectedValue = 184) = True Then
                    RtStop.Visible = True

                End If
                If (chkbillcust.SelectedValue <> 184) = True Then
                    RtStop.Visible = False
                End If
                If (chkbillcust.SelectedValue = 858) = True Then
                    RtStop.Visible = True
                End If
                If (chkbillcust.SelectedValue = 4) = True Then 'added by priyanka on 09052025
                    reporttype.Visible = True
                Else
                    reporttype.Visible = False

                End If

            End If

            'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)
            If rdbtnbybillingcustomer.Checked Then
                tsservicecustomer.Visible = True
                trddlcustomer.Visible = False

                If billcust <> "" And billcust <> 184 Then

                    If IsCustomerReportAccess = 1 Then

                        Call bindCustfromCustomerAccess(billcust, UserID)

                    Else

                        Call bindCust(billcust, branch)

                    End If

                    'Call bindCust(billcust, branch)

                    'Call IF Billing Customer is Ratnakar Bank 

                ElseIf (billcust <> "" And RtStop.Visible = True And billcust = "184") Then

                    Dim RouteType As String

                    If DSBRadioBtn.Checked Then

                        RouteType = "1"

                    Else

                        RouteType = "2"

                    End If

                    Call bindCustRBK(billcust, branch, RouteType)


                Else
                    Call bindCust(-1, -1)
                End If

            ElseIf rdbtnbycustomer.Checked Then

                tsservicecustomer.Visible = False
                RtStop.Visible = False
                trddlcustomer.Visible = True
                ' ddlbindcustomer.SelectedIndex = 0
                If billcust <> "" Then

                    If IsCustomerReportAccess = 1 Then

                        Call bindCustfromCustomerAccess(billcust, UserID)

                    Else

                        Dim billcust1 = chkbillcust.SelectedValue
                        Call bindcustbasedonbillcust(billcust1)

                    End If


                    ' Dim billcust1 = chkbillcust.SelectedValue
                    'Call bindcustbasedonbillcust(billcust1)



                End If
            End If

            ObjCommon.Dispose()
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

        Protected Sub rdbtnbycustomer_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnbycustomer.CheckedChanged ' Changes on 04-01-2018 Mrunmay
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)

            UserID = Session("UserId")
            IsCustomerReportAccess = Session("IsCustomerReportAccess")

            If rdbtnbycustomer.Checked Then
                ' Call bindCust(billcust, branch)
                If billcust <> "" Then

                    If IsCustomerReportAccess = 1 Then

                        Dim billcust1 = chkbillcust.SelectedValue
                        Call bindCustfromCustomerAccess(billcust1, UserID)

                    Else

                        Dim billcust1 = chkbillcust.SelectedValue
                        Call bindcustbasedonbillcust(billcust1)

                    End If

                End If
                    tsservicecustomer.Visible = False
                    trddlcustomer.Visible = True
                    RtStop.Visible = False
					 reporttype.Visible = False
                End If
        End Sub

        Protected Sub rdbtnbybillingcustomer_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnbybillingcustomer.CheckedChanged ' Changes on 04-01-2018 Mrunmay

            If rdbtnbybillingcustomer.Checked Then
                Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
                Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
                Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)

                UserID = Session("UserId")
                IsCustomerReportAccess = Session("IsCustomerReportAccess")

                If branch <> "" Then

                    If IsCustomerReportAccess = 1 Then

                        Dim billcust1 = chkbillcust.SelectedValue
                        Call bindCustfromCustomerAccess(billcust1, UserID)
                        RtStop.Visible = True
                    Else

                        Call bindCust(billcust, branch)
                        RtStop.Visible = True

                    End If
                End If
  If (chkbillcust.SelectedValue = 4) = True Then 'added by priyanka on 09052025
      reporttype.Visible = True
  End If
                tsservicecustomer.Visible = True
                trddlcustomer.Visible = False
				RtStop.Visible = False
            End If

        End Sub

        Private Sub bindcustbasedonbillcust(ByVal billcust1 As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billcust1 & ")"
            ddlbindcustomer.DataSource = obj.GetBillToCustomerDetailinfobasedonbillcust(False)
            ddlbindcustomer.DataValueField = "customerid"
            ddlbindcustomer.DataTextField = "customername"
            Me.ddlbindcustomer.DataBind()
            obj.Dispose()
        End Sub

        Protected Sub CustomerType_CheckedChange(sender As Object, e As System.EventArgs) Handles DSBRadioBtn.CheckedChanged 'Changes on 07-01-2018 Mrunmay
            Dim RouteType As String
            If DSBRadioBtn.Checked Then
                RouteType = "1"
            Else

                RouteType = "2"
            End If
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branchIDs = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcustID = ObjCommon.GetControlValue(Me.chkbillcust)

            UserID = Session("UserId")
            IsCustomerReportAccess = Session("IsCustomerReportAccess")

            If IsCustomerReportAccess = 1 Then

                Call bindCustRBKfromCustomerAccess(billcustID, branchIDs, RouteType, UserID)

            Else

                Call bindCustRBK(billcustID, branchIDs, RouteType)

            End If

        End Sub

        Protected Sub CustomerType_CheckedChange1(sender As Object, e As System.EventArgs) Handles CMSRadionBtn.CheckedChanged 'Changes on 07-01-2018 Mrunmay
            Dim RouteType As String
            If DSBRadioBtn.Checked Then
                RouteType = "1"
            Else

                RouteType = "2"
            End If
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branchIDs = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcustID = ObjCommon.GetControlValue(Me.chkbillcust)

            UserID = Session("UserId")
            IsCustomerReportAccess = Session("IsCustomerReportAccess")

            If IsCustomerReportAccess = 1 Then

                Call bindCustRBKfromCustomerAccess(billcustID, branchIDs, RouteType, UserID)

            Else

                Call bindCustRBK(billcustID, branchIDs, RouteType)

            End If
        End Sub

        Private Sub CheckCustomerReportAccess(UserID As String) ' Added on 04-01-2019 Mrunmay
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ds As DataSet
            Dim count As Integer
            ds = obj.GetCustomerReportAccess(UserID)

            If ds.Tables(0).Rows.Count > 0 Then
                count = ds.Tables(0).Rows(0)("cnt").ToString()

                If count > 0 Then
                    IsCustomerReportAccess = 1
                Else
                    IsCustomerReportAccess = 0
                End If

            Else
                IsCustomerReportAccess = 0
            End If

            Session("IsCustomerReportAccess") = IsCustomerReportAccess

        End Sub

        Private Sub bindbillcustfromCustomerAccess(branch As String, UserID As String) ' Added On 04-01-2018 Mrunmay

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ds As DataSet
            ds = Objstate.bindbillcustfromCustomerAccess(branch, UserID)

            chkbillcust.DataSource = ds
            Me.chkbillcust.DataBind()

            'chkbillcust.Items.Insert(0, "--Select--")

            Objstate.Dispose()

        End Sub

        Private Sub bindCustfromCustomerAccess(billcust As String, UserID As String) ' Added On 04-01-2018 Mrunmay

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ds As DataSet

            ds = Objstate.bindCustfromCustomerAccess(billcust, UserID)

            chkcust.DataSource = ds
            chkcust.DataBind()

            ' Bind Customer DropDown List...
            ddlbindcustomer.DataSource = ds
            ddlbindcustomer.DataValueField = "customerid"
            ddlbindcustomer.DataTextField = "customername"
            ddlbindcustomer.DataBind()
            ' ddlbindcustomer.Items.Insert(0, "--Select--")

            Objstate.Dispose()

        End Sub

        Private Sub bindCustRBKfromCustomerAccess(billcustID As String, branchIDs As String, RouteType As String, UserID As String) 'Added On 07-01-2019 Mrunmay

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            Dim ds As DataSet

            ds = Objstate.bindCustRBKfromCustomerAccess(billcustID, RouteType, UserID)

            chkcust.DataSource = ds
            chkcust.DataBind()

            ' Bind Customer DropDown List...
            ddlbindcustomer.DataSource = ds
            ddlbindcustomer.DataValueField = "customerid"
            ddlbindcustomer.DataTextField = "customername"
            ddlbindcustomer.DataBind()
            ' ddlbindcustomer.Items.Insert(0, "--Select--")

            Objstate.Dispose()

        End Sub
        'added by priyanka on 09052025
        Protected Sub RadioButton_CheckedChanged(sender As Object, e As EventArgs)
            If RTCopBtn.Checked Then
                Dim reportType As String = "cooperate"
            ElseIf rdbretail.Checked Then
                Dim reportType As String = "retail"
            End If
        End Sub

    End Class
End Namespace

