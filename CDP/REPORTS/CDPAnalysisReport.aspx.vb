Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class CDPAnalysisReport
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
                    Master.Page.Title = "CDP Analysis Report"
                    lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPAnalysisReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
                            'Call bindCust(-1)
                            Call bindbillcust(-1)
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


        Public Sub bindbranch()
          
            Dim lstbranch As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            lstbranch = Objbranch.Getbranch(True)
            lstbranch.RemoveAt(0)
            chkbranch.DataSource = lstbranch
            chkbranch.DataBind()
            Objbranch.Dispose()

            'chkbranch.SelectedItem.Value = Session("BRANCHID")
        End Sub
        'Public Sub bindCust(ByVal branchid As Integer)
        '    Dim obj As New BrinksArya.BusinessLogicLayer.BranchCustomer
        '    obj.WhereClause = " where branchid =" & branchid
        '    ddlcustname.DataSource = obj.GetBranchCustomer(True)
        '    ddlcustname.DataBind()
        '    obj.Dispose()

        'End Sub

        Sub bindbillcust(ByVal branchid As String)

            Dim Objstate As New BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.OrderBy = "order by billtocustomer"
            Objstate.WhereClause = " where branchid in(" & branchid & ")"
            chkbillcust.DataSource = Objstate.GetATMBillCustomer2(False)

            Me.chkbillcust.DataBind()
            Objstate.Dispose()

        End Sub
        Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            'Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)
            If branch <> "" Then
                Call bindbillcust(branch)
                ' Call bindCust(-1, -1)
            Else
                Call bindbillcust(-1)
                ' Call bindCust(-1, -1)
            End If
            ObjCommon.Dispose()
        End Sub
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branchid As String
            Dim billtocustid As String = objcommon.GetControlValue(Me.chkbillcust)
            Dim whereclause As New StringBuilder
            Dim where As String
           
            Dim fromdate, todate As String
            todate = ObjCommon.GetUSFormatDate(Me.txttodate.Text.Trim)
            Dim rpttype As Integer = 0

            branchid = objcommon.GetControlValue(Me.chkbranch)
            If (branchid = "") Then
                branchid = Session("branchids")
            End If

            If (rdbilltocust.Checked) Then
                rpttype = 2
            ElseIf (rdroute.Checked) Then
                rpttype = 1
            Else
                rpttype = 3
            End If

            'If branchid = "" Then
            '    If whereclause.Length = 0 Then whereclause.Append("where branchid in (" & Session("branchids") & ")") Else whereclause.Append(" and branchid in (" & Session("branchids") & ")")
            'Else
            '    If whereclause.Length = 0 Then whereclause.Append("where branchid in (" & branchid & ")") Else whereclause.Append(" and branchid in (" & branchid & ")")
            'End If
            ''If billtocustid = "" Then
            ''    If whereclause.Length = 0 Then whereclause.Append("where billtocustid = null") Else whereclause.Append(" and billtocustid =null")
            'If billtocustid <> "" Then
            '    If whereclause.Length = 0 Then whereclause.Append("where billtocustid in (" & billtocustid & ")") Else whereclause.Append(" and billtocustid in (" & billtocustid & ")")
            'End If
            ''If Trim(todate) <> "" And Trim(todate) <> "" Then
            ''    If whereclause.Length = 0 Then whereclause.Append(" WHERE pickupdate =  '" & todate & "'") Else whereclause.Append(" and pickupdate ='" & todate & "'")
            ''End If
            'where = whereclause.ToString()
            Response.Redirect("ViewCDPAnalysis.aspx?&branchid=" & branchid & "&billtocustid=" & billtocustid & "&pickupdate=" & todate & "&rpttype=" & rpttype)
            '"&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&todate=" & txttodate.Text & "&rpt=" & "&brname=" & IIf(ddlbranch.SelectedItem.Value.Equals(0), "", ddlbranch.SelectedItem.Text))
        End Sub

        'Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        '    Call bindCust(ddlbranch.SelectedItem.Value)
        'End Sub


    End Class
    
End Namespace
