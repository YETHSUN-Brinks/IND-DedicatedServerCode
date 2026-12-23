Imports System.Data
Imports System.Text
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.GlobalValues
Imports System.Net.Mail
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Web
Imports System.IO
Imports BASS
Partial Class REPORT_ViewIndentSLA
    Inherits System.Web.UI.Page

    Private ViewFlag As Boolean


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    'retval = BassMst.GetPermission("ViewIndentSLA.aspx")
                    If 1 > 0 Then
                        lbltitle.Text = "Select Criteria to view the report"
                        'txtFromDate.Text = objcommon.getBritishFormatDate(Now.Date)
                        ViewFlag = True
                        BindRegion()
                        TextBoxReplenishment.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy")

                        'BindBillingCust()

                        'If Session("IsAddAllowed") Then
                        '    lbsubmit.Visible = True
                        'Else
                        '    lbsubmit.Visible = False
                        'End If

                    Else
                        ViewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If (ViewFlag = False) Then Server.Transfer("../blankpage.aspx")
            End Try
        Else
            Dim ControlID As String = String.Empty
            Dim ControlArgument As String = String.Empty
            If Not String.IsNullOrEmpty(Request.Form("__EVENTTARGET")) Then
                ControlID = Page.Request.Params("__EVENTTARGET")
                If ControlID = "TextBoxReplenishment" Then
                    ControlArgument = Page.Request.Params("__EVENTARGUMENT")
                    TextBoxReplenishment.Text = ControlArgument.ToString()
                    If chkbranch.SelectedValue <> "" Then
                        BindDailyRun()

                    End If
                Else
                    If TextBoxReplenishment.Text <> Nothing And chkbranch.SelectedValue <> Nothing Then
                        BindDailyRun()
                    End If
                End If
            End If

        End If

    End Sub
    Private Sub BindRegion()
        Dim obj As New Branch
        obj.OrderBy = " order by zonename"
        Dim arrList As SqlDataReader = obj.Getzone()
        Me.chkRegion.DataSource = arrList
        Me.chkRegion.DataBind()
        obj.Dispose()
    End Sub

    'Private Sub bindBranch()
    '    Dim obj As New BrinksArya.BusinessLogicLayer.Indent
    '    obj.WhereClause = Session("BRANCH_IDS")
    '    ddlbranch.DataSource = obj.Getbranch(True)
    '    ddlbranch.DataBind()
    '    ddlbranch.SelectedValue = Convert.ToInt32(Session("branchid"))
    '    obj.Dispose()
    'End Sub

    Private Sub BindBranch()
        Dim obj As New Branch
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
        obj.WhereClause = " " & Session("BRANCH_IDS") & " and zoneid  in(" & regionid & ") "
        obj.OrderBy = " Order by branchname"
        chkbranch.DataSource = obj.Getbranch(False)
        chkbranch.DataBind()
        obj.Dispose()
    End Sub

    Protected Sub chkRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkRegion.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = objcommon.GetControlValue(Me.chkRegion)

        If (regionid <> "") Then
            Call BindBranch()
            ' Me.chkRegion.Items.Clear()
            ' Me.chkbranch.Items.Clear()
            'Me.chkEmpName.Items.Clear()
            'chkAllEmployee.Checked = False
            ' Me.chkServiceCust.Items.Clear()
        Else
            Me.chkbranch.Items.Clear()
            'Me.chkEmpName.Items.Clear()
            chkallBranch.Checked = False
            'chkAllEmployee.Checked = False
            'Me.chkServiceCust.Items.Clear()
        End If
    End Sub

    Sub BindBillingCust()

        Dim ErrMsg As String = ""
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.WhereClause = " where branchid =" & chkbranch.SelectedValue
        chkBillToCust.DataSource = obj.GetBillCustomer(True)
        chkBillToCust.DataBind()
        obj.Dispose()
    End Sub


    Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As String)
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.OrderBy = " order by customername"
        obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and  branchid =" & branchid
        chkServiceCust.DataSource = obj.GetBranchCustomer(False)
        Me.chkServiceCust.DataBind()
        obj.Dispose()
    End Sub
    Sub BindDailyRun()
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent

        Dim branchid = objcommon.GetControlValue(Me.chkbranch)
        obj.WhereClause = " where branchid in (" & branchid & ") and rundate= '" & objcommon.GetUSFormatDate(TextBoxReplenishment.Text) + "'"
        'Me.ChkDR.DataSource = obj.GetDailyRun(objcommon.GetUSFormatDate(TextBoxReplenishment.Text), branchid)
        ChkDR.DataSource = obj.BindRoute()
        Me.ChkDR.DataBind()
        obj.Dispose()
    End Sub

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub

    'Private Sub ddlbranchname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
    '    Try
    '        Dim branch = ddlbranch.SelectedValue
    '        BindBillingCust()
    '        BindATMO()
    '        BindCustomer(-1, -1)
    '        If Not Me.TextBoxReplenishment.Text = Nothing Then
    '            Call BindMasterRun(Convert.ToInt32(ddlbranch.SelectedValue))
    '            Call BindDailyRun(Convert.ToInt32(ddlbranch.SelectedValue))
    '        End If
    '    Catch ex As Exception
    '        Call TrapError(ex)
    '    End Try

    'End Sub

    Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
        Call BindBillingCust()
        'Call BindDailyRun(Convert.ToInt32(chkbranch.SelectedValue))
    End Sub
    Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBillToCust.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = chkbranch.SelectedValue
        Dim billcust = ObjCommon.GetControlValue(Me.chkBillToCust)
        If billcust <> "" Then
            Call BindCustomer(branch, billcust)
        Else
            Call BindCustomer(-1, -1)
        End If
        ObjCommon.Dispose()
    End Sub


    'Protected Sub calReplenishmentDt_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles calReplenishmentDt.SelectionChanged

    'End Sub

    'Protected Sub txtFromDate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFromDate.TextChanged
    '    If String.IsNullOrEmpty(txtFromDate.Text) Then
    '        Call BindMasterRun(Convert.ToInt32(ddlbranch.SelectedValue))
    '        ' BindATMO(objcommon.getBritishFormatDate(txtFromDate.Text))
    '    End If
    'End Sub



    Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

        Dim Zone, branch, billToCust, ServiceCust, routeids As String
        Dim ReplenishmentDate As String
        Dim Type As Integer
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Type = Convert.ToInt32(rdbltype.SelectedItem.Value())

      
        If chkRegion.SelectedValue <> Nothing Then
            Zone = objcommon.GetControlValue(Me.chkRegion)
        Else
            Zone = ""
        End If
        If chkbranch.SelectedValue <> Nothing Then
            branch = objcommon.GetControlValue(Me.chkbranch)
        Else
            branch = ""
        End If
        If chkBillToCust.SelectedValue <> Nothing Then
            billToCust = objcommon.GetControlValue(Me.chkBillToCust)
        Else
            billToCust = ""
        End If
        If chkServiceCust.SelectedValue <> Nothing Then
            ServiceCust = objcommon.GetControlValue(Me.chkServiceCust)
        Else
            ServiceCust = ""
        End If
        If ChkDR.SelectedValue <> Nothing Then
            routeids = objcommon.GetControlValue(Me.ChkDR)
        Else
            routeids = ""
        End If
        If TextBoxReplenishment.Text <> "" Then
            ReplenishmentDate = TextBoxReplenishment.Text
        Else
            ReplenishmentDate = ""
        End If




        'If WhereClause <> "" Then
        HttpContext.Current.Response.Clear()
        Response.ClearHeaders()
        Response.Buffer = True
        'Response.Redirect("RPTIndent.aspx?whereclause=" & WhereClause & "&atmoid=" & ddlATMO.SelectedValue)
        'Server.Transfer("ViewRSDAnalysis.aspx")
        Response.Redirect("IndentSLARPT.aspx?Zone=" & Zone.ToString() & "&branch=" & branch.ToString() & "&billToCust=" & billToCust.ToString() & "&ServiceCust=" & ServiceCust.ToString() & "&ReplenishmentDate=" & ReplenishmentDate.ToString() & "&routeids=" & routeids.ToString() & "&Type=" & Type)

        Response.Flush()
        Response.Close()
        'Else
        'Dim jscript As String
        'jscript = "<script language=JavaScript>window.open(""RPTIndent.aspx?whereclause=" & WhereClause & "&atmoid=" & ATMOid & """)<" & "/" & "script>"
        'Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        'End If
       


    End Sub

    Sub Selection_Change(ByVal sender As Object, ByVal e As EventArgs)

        Call BindDailyRun()


    End Sub
    'Private Sub TextBoxReplenishment_OnTextChanged(sender As Object, e As EventArgs) Handles TextBoxReplenishment.TextChanged
    '    Call BindDailyRun(Convert.ToInt32(chkbranch.SelectedValue))
    'AutoPostBack ="true" OnTextChanged ="TextBoxReplenishment_OnTextChanged"
    'End Sub

End Class
