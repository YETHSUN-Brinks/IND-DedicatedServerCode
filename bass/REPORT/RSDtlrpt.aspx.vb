Imports System.Data.SqlClient

Namespace BASS
    Public Class adddr
        Inherits System.Web.UI.Page

        Private viewflag As Boolean = True
        Private countflg As String

        Protected WithEvents runsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runsubex As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runclose As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents branchtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents routetype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents rwtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents atmtype As System.Web.UI.WebControls.CheckBox
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents ckshift1 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents ckshift2 As System.Web.UI.WebControls.CheckBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("Recon.aspx")
                        If retval > 0 Then
                            lbltitle.Text = "Select Criteria to view the report"
                            'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                            txtrundate.Text = objcommon.getBritishFormatDate(Now.Date)
                            'Call bindshift()
                            Call bindbranch()
                            Call bindroute(-1)
                            Call bindbillcust(-1)
                            Call BindService()
                            viewflag = True
                            'lbsubmit.Attributes.Add("onclick", "return validate();")
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../blankpage.aspx")
                End Try
            End If
        End Sub
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.ServiceGroup
            'obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            obj.OrderBy = " order by servicegroup"
            Me.chklservicegroup.DataSource = obj.GetServiceGroup(False)
            Me.chklservicegroup.DataBind()
            obj.Dispose()
        End Sub
        Sub bindroute(ByVal branchid As Integer)
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim objrouteck As New BrinksArya.BusinessLogicLayer.DailyRunAdd
            Dim dr As SqlClient.SqlDataReader
            'objrouteck.shiftid = shiftid
            objrouteck.branchid = branchid
            objrouteck.OrderBy = " order by addedon "
            dr = objrouteck.GetRoutenofordrpt(objcommon.GetUSFormatDate(txtrundate.Text))
            ckroutno.DataSource = dr
            ckroutno.DataBind()
            countrouter.Value = ckroutno.Items.Count()
            dr.Close()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by branchname"

            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            dr = Objbranch.Getbranch(True)

            Me.routebranch.DataSource = dr
            Me.routebranch.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub
        Sub bindbillcust(ByVal branchid As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.WhereClause = " where branchid in (" & branchid & ")"
            Objstate.OrderBy = " order by billtocustomer "
            Me.ckcustomer.DataSource = Objstate.GetCdpBillCustomer1(False)
            Me.ckcustomer.DataBind()
            Objstate.Dispose()
        End Sub

        Private Sub BindCustomer(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by customername"
            Chkservicecust.DataSource = Objstate.GetBillToCustomerDetailinfo(False)
            Chkservicecust.DataBind()
            Objstate.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

            Dim routeno, branchname, rundate, style, type, bcust, scust, sgroup As String
            Dim branchid As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            'routeno = IIf(ckroutno.Text = "", "", objcommon.GetControlValue(ckroutno))

            routeno = objcommon.GetControlValue(ckroutno)
            branchid = routebranch.SelectedItem.Value
            branchname = routebranch.SelectedItem.Text
            style = ddlstyle.SelectedItem.Text
            rundate = txtrundate.Text
            type = rdbltype.SelectedItem.Value
            bcust = objcommon.GetControlValue(ckcustomer)
            scust = objcommon.GetControlValue(Chkservicecust)
            sgroup = objcommon.GetControlValue(chklservicegroup)

            If style = "EXCEL" Then
                Server.Transfer("ViewRsdrpt.aspx?branchid=" & branchid & "&routeno=" & routeno & "&bname=" & branchname & "&rundate=" & rundate & "&style=" & style & "&bcust=" & bcust & "&scust=" & scust & "&sgroup=" & sgroup & "&type=" & type)
            Else
                Dim jscript As String
                jscript = "<script language=JavaScript>window.open(""ViewRsdrpt.aspx?branchid=" & branchid & "&routeno=" & routeno & "&bname=" & branchname & "&rundate=" & rundate & "&style=" & style & "&bcust=" & bcust & "&scust=" & scust & "&sgroup=" & sgroup & "&type=" & type & """)<" & "/" & "script>"
                Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If
        End Sub

        'Protected Sub shifts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles shifts.SelectedIndexChanged
        '    bindroute(routebranch.SelectedItem.Value, shifts.SelectedItem.Value)
        'End Sub

        Protected Sub routebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles routebranch.SelectedIndexChanged
            Call bindbillcust(routebranch.SelectedItem.Value)
            Call bindroute(routebranch.SelectedItem.Value)
            Call BindCustomer(" where billtocustomerid in (" & -1 & ")")
        End Sub

        Protected Sub ckcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ckcustomer.SelectedIndexChanged
            Call bindbillingcst()
        End Sub
        Private Sub bindbillingcst()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Customer
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim billtocustomerid As String = objcommon.GetControlValue(Me.ckcustomer)
            Dim branchid As String = Me.routebranch.SelectedItem.Value
            Dim whereclause As String

            If branchid <> "" Then
                If billtocustomerid <> "" Then
                    whereclause = " where billtocustomerid in (" & billtocustomerid & ") and branchid in( " & branchid & ")"
                Else
                    whereclause = " where billtocustomerid in (" & -1 & ")"
                End If
            Else
                whereclause = " where billtocustomerid in (" & -1 & ")"
            End If

            Call BindCustomer(whereclause)

            'If Me.ckcustomer.Items.Count() > 0 Then
            '    Me.ckcustall.Visible = True
            'Else
            '    Me.ckcustall.Visible = False
            'End If
            obj.Dispose()
            objcommon.Dispose()
        End Sub
        Protected Sub chkallbillcst_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkallbillcst.CheckedChanged
            Call bindbillingcst()
        End Sub
    End Class

End Namespace
