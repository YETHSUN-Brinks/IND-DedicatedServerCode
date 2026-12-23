Imports BASS
Imports System.Data.SqlClient

Partial Class REPORTS_CDP
    Inherits System.Web.UI.Page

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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then

                'If Request.QueryString("style").Equals("HTML") Then
                '    ShowReport()
                'ElseIf Request.QueryString("style").Equals("PDF") Then
                '    ShowReport()
                '    showPDF()
                'ElseIf Request.QueryString("style").Equals("Excel") Then
                '    ShowReport()
                '    showEXL()
                'End If
                Dim oComman As New BrinksArya.BusinessLogicLayer.Common
                txtdate.Text = oComman.getBritishFormatDate(Now.Date)
                Call bindCMSData()
            End If
        Catch ex As Exception


        End Try
    End Sub
   
    Sub bindCMSData()
        Dim oComman As New BrinksArya.BusinessLogicLayer.Common
        Dim o As New BrinksArya.BusinessLogicLayer.Stops
        Dim param(2) As SqlClient.SqlParameter

        param(0) = New SqlClient.SqlParameter("@whereclause", "")
        param(1) = New SqlClient.SqlParameter("@pickupdate", oComman.GetUSFormatDate(txtdate.Text))
        param(2) = New SqlClient.SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

        Dim dsSummary As New DataSet
        dsSummary = o.GetDataForCmsCustomer(param, "SP_Get_CDP_DATA_MIS_Summary")
        If dsSummary.Tables(0).Rows.Count > 0 Then
            lbltotalpickup.Text = dsSummary.Tables(0).Rows(0).Item("TotalStop") & ""
            lblPendingPickUp.Text = dsSummary.Tables(0).Rows(0).Item("Pending") & ""
            lblpickupcompleted.Text = dsSummary.Tables(0).Rows(0).Item("completed") & ""
            'lblPickUpAmount.Text = FormatCurrency(Val(dsSummary.Tables(0).Rows(0).Item("PickupAmount") & ""), 2)
            lblPickUpAmount.Text = Format(Val(dsSummary.Tables(0).Rows(0).Item("PickupAmount") & ""), "00,00.00")
        Else
            lbltotalpickup.Text = "0"
            lblPendingPickUp.Text = "0"
            lblpickupcompleted.Text = "0"
            lblPickUpAmount.Text = "0"
        End If






    End Sub

   
    Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        bindCMSData()
    End Sub

    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Dim rblShowReport = Me.rblReportList.SelectedValue

        Dim sb As New StringBuilder

        'If Not String.IsNullOrEmpty(branchid) Then
        '    sb.Append(" where dbo.t_stop.branchid in (" & branchid & ")")
        'End If

        'If Not String.IsNullOrEmpty(billtocustomerid) Then
        '    If sb.Length > 0 Then sb.Append(" and dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")") Else sb.Append(" where dbo.t_stop.billtocustomerid in (" & billtocustomerid & ")")
        'End If

        'If Not String.IsNullOrEmpty(customerid) Then
        '    If sb.Length > 0 Then sb.Append(" and dbo.t_stop.customerid in (" & customerid & ")") Else sb.Append(" where dbo.t_stop.customerid in (" & customerid & ")")
        'End If

        ''If Not String.IsNullOrEmpty(Me.txtfromdate.Text.ToString()) Then
        '    If sb.Length > 0 Then sb.Append(" and dbo.t_cdpstopentry.pickupdate=" & Me.txtfromdate.Text.Trim) Else sb.Append(" where dbo.t_cdpstopentry.pickupdate=" & Me.txtfromdate.Text.Trim)
        'End If
        If rblShowReport = 1 Then
            sb.Append(" where T_CdpStopEntry.stopid is not null ")
        ElseIf rblShowReport = 2 Then
            sb.Append(" where T_CdpStopEntry.stopid is  null ")
        End If

        Server.Transfer("viewCDP.aspx?whereclause=" & sb.ToString() & "&pickupdate=" & ObjCommon.GetUSFormatDate(txtdate.Text) & "&rblShowReport=" & rblShowReport)
    End Sub
End Class
