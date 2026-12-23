
Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports BASS
Imports System.IO

Partial Class REPORTS_CDPDiscrepancyReport
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean
#Region " Web Form Designer Generated Code "

    'This call is required by the Web Form Designer.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

    End Sub
    'Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
    'Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
    'Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
    ''Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
    'Protected WithEvents rgvgun As System.Web.UI.WebControls.RangeValidator
    'Protected WithEvents Button1 As System.Web.UI.HtmlControls.HtmlInputButton
    'Protected WithEvents lblsubup As System.Web.UI.HtmlControls.HtmlInputButton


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
                Master.Page.Title = "CDP Discrepancy  Report"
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
            ''Call TrapError(er)
        Finally

            If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
        End Try
    End Sub


    Public Sub bindbranch()
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = Objbranch.Getbranch(True)
        ddlbranch.DataBind()
        Objbranch.Dispose()
    End Sub
    Sub bindbillcust(ByVal branchid As Integer)

        Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        Objstate.WhereClause = " where branchid =" & branchid
        Objstate.OrderBy = " order by billtocustomer"
        Me.ddlbillcust.DataSource = Objstate.GetCdpBillCustomer1(True)
        Me.ddlbillcust.DataBind()
        Objstate.Dispose()
        ' ddlbillcust.SelectedItem.Text = "ICICI Bank"

    End Sub
    Public Sub bindCust(ByVal billtocustomerid As Integer, ByVal branchid As Integer)
        Dim obj As New BrinksArya.BusinessLogicLayer.BranchCustomer
        'obj.WhereClause = " where branchid =" & branchid & " and  billtocustomerid =" & billtocustomerid
        obj.WhereClause = " where branchid =" & branchid & " and  billtocustomerid =" & 3
        ddlcustname.DataSource = obj.GetBranchCustomer(True)
        ddlcustname.DataBind()
        obj.Dispose()

    End Sub


    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common


        If rdannx1.Checked = True Or rdannx2.Checked = True Or rdannx3.Checked = True Or rdannx4.Checked = True Or rdannx5.Checked = True Or rdannx6.Checked = True Or rdannx7.Checked = True Or rdannx8.Checked = True Or rdannx9.Checked = True Or rdannx10.Checked = True Or rdannx11.Checked = True Or rdannx12.Checked = True Or rdannx13.Checked = True Then
            Lblrd.Visible = False



            Dim Query As String
            Query = "Where"

            Dim ToDate As String
            Dim FromDate As String
            'FromDate = txtfromdate.Text
            'ToDate = txttodate.Text

            FromDate = objcommon.GetUSFormatDate(txtfromdate.Text)
            ToDate = objcommon.GetUSFormatDate(txttodate.Text)
            Session("fromdate") = FromDate
            Session("todate") = ToDate

            If rdannx2.Checked = True Then
                'Query += " b.billtocustomerid=3 and (se.pickupdate between '" & FromDate & "' and '" & ToDate & "' or se.pickupdate  is null ) "
                Query += " b.billtocustomerid=3 "
                'Session("fromdate") = FromDate
                'Session("todate") = ToDate
            ElseIf rdannx7.Checked = True Then
                Query += " billtocustomerid=3"
            Else
                Query += " b.billtocustomerid=" + ddlbillcust.SelectedValue + " and se.pickupdate between '" & FromDate & "' and '" & ToDate & "'"
            End If

            If Not rdannx7.Checked = True Then
                'Query += " and  s.stopname like 'DSB%'"
            End If



            Dim BranchId As String
            BranchId = ddlbranch.SelectedValue.ToString()


            If (BranchId <> "0") Then
                If rdannx7.Checked = True Then
                    Query += " and  branchid=" & BranchId
                Else
                    Query += " and  bh.branchid=" & BranchId
                End If
            End If


            Dim SrvCustId As String
            SrvCustId = ddlcustname.SelectedValue.ToString()

            If (SrvCustId <> "0") Then
                If rdannx7.Checked = True Then
                    Query += " and  STP.customerid=" & SrvCustId
                Else
                    Query += " and  c.customerid=" & SrvCustId
                End If


            End If


            'If rdannx4.Checked = True Then





            'Dim sb As StringBuilder
            'sb.Append("<script language='javascript'>")
            'sb.Append("window.open('AnnxReport.aspx?Annx4=" + Query + ",")
            'sb.Append("top=0, left=0, width=500, height=500, menubar=yes,toolbar=yes,status=1,resizable=yes');")
            'sb.Append("</script>")
            'ClientScript.RegisterStartupScript(Me.GetType(), "abc", sb.ToString())



            'Dim sb As StringBuilder
            'sb.Append("window.open('AnnxReport.aspx?Annx4=" + str + "', '_blank',")
            'sb.Append("'top=0, left=0, width=500, height=500, menubar=yes,toolbar=yes,status=1,resizable=yes');")


            '    Response.Redirect("AnnxReport.aspx?Annx4=" & str)
            'ElseIf rdannx5.Checked = True Then
            '    Response.Redirect("AnnxReport.aspx?Annx5=" & str)
            'ElseIf rdannx9.Checked = True Then
            '    Response.Redirect("AnnxReport.aspx?Annx9=" & str)
            'End If


            Session("QuertStr") = Query
            If rdannx1.Checked = True Then
                Session("ReportName") = "ICICIAnnx1"
            ElseIf rdannx2.Checked = True Then
                'Session("ReportName") = "ICICIAnnx2"

                Dim sqlParams(2) As SqlParameter
                Dim dsAnnex2 As New DataSet
                Dim intRptRow As Integer
                Dim attachment As String = "attachment; filename=Annex2.CSV"
                Dim strLine As String = ""

                Response.ClearContent()
                Response.AddHeader("content-disposition", attachment)
                Response.ContentType = "text/plain"

                sqlParams(0) = New SqlParameter("@whereclause", Query)
                sqlParams(1) = New SqlParameter("@fromdate", objcommon.GetUSFormatDate(txtfromdate.Text))
                sqlParams(2) = New SqlParameter("@todate", objcommon.GetUSFormatDate(txttodate.Text))
                dsAnnex2 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_CDPAnnx2TextFile", sqlParams)

                For intRptRow = 0 To dsAnnex2.Tables(0).Rows.Count - 1

                    strLine = ""

                    For Each col As DataColumn In dsAnnex2.Tables(0).Columns
                        'strLine = strLine + """" + Convert.ToString(dsAnnex2.Tables(0).Rows(intRptRow)(col.ColumnName)).Replace("""", "").Trim + ""","
                        strLine = strLine + Convert.ToString(dsAnnex2.Tables(0).Rows(intRptRow)(col.ColumnName)).Replace("|", " ") + "|"
                    Next
                    strLine = strLine.Substring(0, strLine.Length - 1)

                    strLine = Replace(strLine, vbCrLf, " ")
                    strLine = strLine + Environment.NewLine

                    Response.Write(strLine)
                    'Response.Write(Replace(strLine, vbCrLf, " ") & vbCrLf)
                Next
                Response.[End]()

                Exit Sub
            ElseIf rdannx3.Checked = True Then
                Session("ReportName") = "ICICIAnnx3"
            ElseIf rdannx4.Checked = True Then
                Session("ReportName") = "ICICIAnnx4"
            ElseIf rdannx6.Checked = True Then
                Session("ReportName") = "ICICIAnnx6"
            ElseIf rdannx7.Checked = True Then
                Session("ReportName") = "ICICIAnnx7"
            ElseIf rdannx8.Checked = True Then
                Session("ReportName") = "ICICIAnnx8"
            ElseIf rdannx9.Checked = True Then
                Session("ReportName") = "DescrepancyReport"
            ElseIf rdannx10.Checked = True Then
                Session("ReportName") = "CDPNillCashPickup"
            ElseIf rdannx12.Checked = True Then
                Session("ReportName") = "CDPDailyPickupRpt"
            ElseIf rdannx5.Checked = True Then
                Dim tab As String = ""
                Dim sqlParams(1) As SqlParameter
                Dim RetValue As Integer
                Dim dsAnnex5 As New DataSet
                Dim intRptRow As Integer
                Dim attachment As String = "attachment; filename=Annex5.txt"

                Response.ClearContent()
                Response.AddHeader("content-disposition", attachment)
                Response.ContentType = "text/plain"

                sqlParams(0) = New SqlParameter("@whereclause", Query)
                sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
                dsAnnex5 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_CDPAnnx5TextFile", sqlParams)
                'RetValue = sqlParams(0).Value
                For intRptRow = 0 To dsAnnex5.Tables(0).Rows.Count - 1
                    Response.Write(Replace(dsAnnex5.Tables(0).Rows(intRptRow).Item(0).ToString, vbCrLf, " ") & vbCrLf)
                Next
                Response.[End]()
                'Response.TransmitFile(Server.MapPath("~/REPORTS/txtexample.txt"))
                'Response.End()
                'OpenFile(Server.MapPath("~/REPORTS/txtexample.txt"))

                Exit Sub
            ElseIf rdannx11.Checked = True Then
                Dim tab As String = ""
                Dim sqlParams(1) As SqlParameter
                Dim RetValue As Integer
                Dim dsAnnex11 As New DataSet
                Dim intRptRow As Integer
                Dim attachment As String = "attachment; filename=Annex11.txt"

                Response.ClearContent()
                Response.AddHeader("content-disposition", attachment)
                Response.ContentType = "text/plain"

                sqlParams(0) = New SqlParameter("@whereclause", Query)
                sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
                dsAnnex11 = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_CDPAnnx11After6TextFile", sqlParams)
                'RetValue = sqlParams(0).Value
                For intRptRow = 0 To dsAnnex11.Tables(0).Rows.Count - 1
                    Response.Write(Replace(dsAnnex11.Tables(0).Rows(intRptRow).Item(0).ToString, vbCrLf, " ") & vbCrLf)
                Next
                Response.[End]()
                'Response.TransmitFile(Server.MapPath("~/REPORTS/txtexample.txt"))
                'Response.End()
                'OpenFile(Server.MapPath("~/REPORTS/txtexample.txt"))

                Exit Sub
            ElseIf rdannx13.Checked = True Then
                Session("ReportName") = "rdpCITModifiedReport"
            End If
            ClientScript.RegisterStartupScript(GetType(Page), "test", "load();", True)

        Else
            Lblrd.Visible = True

        End If



    End Sub





    Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        Call bindbillcust(ddlbranch.SelectedItem.Value)
        bindCust(ddlbillcust.SelectedItem.Value, ddlbranch.SelectedItem.Value)


    End Sub


    Protected Sub ddlbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillcust.SelectedIndexChanged
        Call bindCust(ddlbillcust.SelectedItem.Value, ddlbranch.SelectedItem.Value)
    End Sub



End Class
