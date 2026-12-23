Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Partial Class REPORTS_burialReport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common



            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Branch wise Summary Report"

                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPMISReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
                            Call bindbillcust(-1)
                            Call bindCust(-1, -1)

                            txtfromdate.Text = DateTime.Now().ToString("MM/dd/yyyy") 'objcommon.GetUSFormatDate(Now().Date)
                            txttodate.Text = DateTime.Now().ToString("MM/dd/yyyy") 'objcommon.GetUSFormatDate(Now().Date) 


                            'lbsubmit.Attributes.Add("onclick", "return CheckTodate();")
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
     Dim customerid = ObjCommon.GetControlValue(Me.chkcust)
     Dim customername = ObjCommon.GetControlTextValue(Me.chkcust)
     Dim branchname = ObjCommon.GetControlTextValue(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
     'Dim billtocustomer = ObjCommon.GetControlTextValue(Me.chkbillcust)
     Dim billtocustomer = Me.chkbillcust.SelectedItem
     ' Dim rblShowReport = Me.rblReportList.SelectedValue

     Dim sb As New StringBuilder
	 
	 
	  If RBICICIBURIAlMIS.Checked Then

     If chlallbranch.Checked = True Then
         branchid = "ALL"
         branchname = "All"

     Else

     End If

     If CheckBox1.Checked = True Then
         customerid = "ALL"
         customername = "All"

     Else


     End If

 End If

     If chlallbranch.Checked = True Then
        branchname = "All"

     Else

     End If

     If CheckBox1.Checked = True Then
        customername = "All"

     Else


     End If

     If Not String.IsNullOrEmpty(branchid) Then
         sb.Append(" where dbo.t_stop.branchid in (" & branchid & ") and pickupdate between '" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "' and '" & ObjCommon.GetUSFormatDate(txttodate.Text) & "'")

     End If

     If Not String.IsNullOrEmpty(billtocustomerid) Then
         If sb.Length > 0 Then sb.Append(" and dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")") Else sb.Append(" where dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")")
     End If

     If Not String.IsNullOrEmpty(customerid) Then
         If sb.Length > 0 Then sb.Append(" and dbo.t_stop.customerid in (" & customerid & ")") Else sb.Append(" where dbo.t_stop.customerid in (" & customerid & ")")
     End If

     Dim rptname As String

     If RBBurialReport.Checked = True Then

         rptname = "Burial_MIS_Report"
         Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & Convert.ToDateTime(txtfromdate.Text) & "&todate=" & Convert.ToDateTime(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&branchname=" & branchname & "&CustomerName=" & customername & "&billtocustomer=" & billtocustomer.ToString() & "&rptname=" & rptname)
     End If

     If RBYesBank.Checked = True Then
         If billtocustomerid = 858 Then
             rptname = "CDP_CustomerMIS_IDFC"
             Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & Convert.ToDateTime(txtfromdate.Text) & "&todate=" & Convert.ToDateTime(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&branchname=" & branchname & "&CustomerName=" & customername & "&billtocustomer=" & billtocustomer.ToString() & "&rptname=" & rptname)

         End If

         If billtocustomerid = 738 Then
             rptname = "CDP_CustomerMIS_Deutsche_Bank"
             Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & Convert.ToDateTime(txtfromdate.Text) & "&todate=" & Convert.ToDateTime(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&branchname=" & branchname & "&CustomerName=" & customername & "&billtocustomer=" & billtocustomer.ToString() & "&rptname=" & rptname)

         End If

        End If

     If RBICICIBURIAlMIS.Checked = True Then
         Dim UserId As Integer = Session("UserId")
         rptname = "EZCASH_MIS_FORMAT"
         Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & Convert.ToDateTime(txtfromdate.Text) & "&todate=" & Convert.ToDateTime(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&userid=" & UserID & "&rptname=" & rptname)
	 Else
         rptname = "Burial_Yes_Rpt"
         Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & Convert.ToDateTime(txtfromdate.Text) & "&todate=" & Convert.ToDateTime(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&branchname=" & branchname & "&CustomerName=" & customername & "&billtocustomer=" & billtocustomer.ToString() & "&rptname=" & rptname)
     
     End If






     ' If RBBurialReport.Checked = True Then

     ' rptname = "Burial_MIS_Report"
     ' Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & Convert.ToDateTime(txtfromdate.Text) & "&todate=" & Convert.ToDateTime(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&branchname=" & branchname & "&CustomerName=" & customername & "&billtocustomer=" & billtocustomer.ToString() & "&rptname=" & rptname)
     ' Else
     ' rptname = "Burial_Yes_Rpt"
     ' Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & Convert.ToDateTime(txtfromdate.Text) & "&todate=" & Convert.ToDateTime(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&branchname=" & branchname & "&CustomerName=" & customername & "&billtocustomer=" & billtocustomer.ToString() & "&rptname=" & rptname)
     ' End If



     'Server.Transfer("viewburialReport.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "&todate=" & ObjCommon.GetUSFormatDate(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&branchname=" & branchname & "&CustomerName=" & customername & "&billtocustomer=" & billtocustomer.ToString())
 End Sub

        Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)

            If branch <> "" Then
                Call bindbillcust(branch)
            Else
                Call bindbillcust(-1)
            End If
            ObjCommon.Dispose()
        End Sub


        Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)

            If billcust <> "" Then
                Call bindCust(billcust, branch)
            Else
                Call bindCust(-1, -1)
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
    End Class
End Namespace

