Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class REPORTS_CDPMISReport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        'Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rgvgun As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Button1 As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents lblsubup As System.Web.UI.HtmlControls.HtmlInputButton


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "CDP MIS Report"
                    lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPMISReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
                            Call bindbillcust(-1)
                            Call bindCust(-1, -1)
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                            txttodate.Text = objcommon.getBritishFormatDate(Now().Date)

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
        Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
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

        Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)

            'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)

            If billcust <> "" Then
                Call bindCust(billcust, branch)
            Else
                Call bindCust(-1, -1)
            End If

            ' ddlbindcustomer.SelectedIndex = 0
            If billcust <> "" Then
                Dim billcust1 = chkbillcust.SelectedValue

            End If


            ObjCommon.Dispose()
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



        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid = objcommon.GetControlValue(Me.chkbranch)
            Dim branchname = objcommon.GetControlTextValue(Me.chkbranch)
            Dim billtocustomerid = objcommon.GetControlValue(Me.chkbillcust)
            Dim customerid As String
            Dim customername As String
            customerid = objcommon.GetControlValue(Me.chkcust)
            customername = objcommon.GetControlTextValue(Me.chkcust)


            Dim MyStringBuilder As New StringBuilder("@BranchName:" + branchid)
            MyStringBuilder.Append(" ~@Billing Customer:" + billtocustomerid)
            MyStringBuilder.Append(" ~@Sevice Customer:" + customerid)
            MyStringBuilder.Append(" ~@From Date:" + txtfromdate.Text)
            MyStringBuilder.Append(" ~@To Date:" + txttodate.Text)
            MyStringBuilder.Append(" ~@Report Type:" + ddlrp.SelectedItem.Text)
            MyStringBuilder.Append(" ~@User:" + Session("UserName"))
            objcommon.audittrail = MyStringBuilder.ToString()
            objcommon.objectname = "CDPMISReport.aspx"
            objcommon.SaveAuditTrailDetails()

            If billtocustomerid = "738" Then
                Dim sb As New StringBuilder

                If Not String.IsNullOrEmpty(branchid) Then
                    sb.Append(" where dbo.t_stop.branchid in (" & branchid & ") and pickupdate between '" & objcommon.GetUSFormatDate(txtfromdate.Text) & "' and '" & objcommon.GetUSFormatDate(txttodate.Text) & "'")
                End If

                If Not String.IsNullOrEmpty(billtocustomerid) Then
                    If sb.Length > 0 Then sb.Append(" and dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")") Else sb.Append(" where dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")")
                End If

                If Not String.IsNullOrEmpty(customerid) Then
                    If sb.Length > 0 Then sb.Append(" and dbo.t_stop.customerid in (" & customerid & ")") Else sb.Append(" where dbo.t_stop.customerid in (" & customerid & ")")
                End If

                Server.Transfer("ViewCDPMIS.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&todate=" & txttodate.Text & "&billcustid=" & billtocustomerid & "&style=" & Me.ddlview.SelectedItem.Text & "&custid=" & customerid)

                'Server.Transfer("ViewCDPMIS.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & objcommon.GetUSFormatDate(txtfromdate.Text) & "&todate=" & objcommon.GetUSFormatDate(txttodate.Text) & "&brinchids=" & branchid & "&custmerid=" & customerid & "&rtype=" & 1 & "&rblShowReport=" & 1)
            End If
            Server.Transfer("ViewCDPMIS.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & branchid & "&billcustid=" & billtocustomerid & "&custid=" & customerid & "&fromdate=" & txtfromdate.Text & "&todate=" & txttodate.Text & "&rpt=" & ddlrp.SelectedItem.Value)

            '  Server.Transfer("ViewCDPMIS.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&custid=" & IIf(Me.ddlcustname.SelectedItem.Value = 0, 0, Me.ddlcustname.SelectedItem.Value) & "&fromdate=" & txtfromdate.Text & "&todate=" & txttodate.Text & "&rpt=" & ddlrp.SelectedItem.Value & "&brname=" & IIf(ddlbranch.SelectedItem.Value.Equals(0), "", ddlbranch.SelectedItem.Text))
            'Server.Transfer("ViewCDPMIS.aspx?style=" & Me.ddlview.SelectedItem.Text & "&pickupdate=" & txtfromdate.Text & "&billcustid=" & billtocustomerid & "&fromdate=" & objcommon.GetUSFormatDate(txtfromdate.Text) & "&todate=" & objcommon.GetUSFormatDate(txttodate.Text) & "&branchid=" & branchid & "&custid=" & customerid & "&rpt=" & ddlrp.SelectedItem.Value)
        End Sub

        'Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        '    Call bindCust(ddlbranch.SelectedItem.Value)
        'End Sub


    End Class
    
End Namespace
