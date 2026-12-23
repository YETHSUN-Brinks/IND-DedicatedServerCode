Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports BASS

Partial Class REPORT_ViewIndent
    Inherits System.Web.UI.Page

    Private ViewFlag As Boolean

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("ViewIndent.aspx")
                    TextBoxReplenishment.Text = objcommon.getBritishFormatDate(Now())
                    If retval > 0 Then
                        lbltitle.Text = "Select Criteria to view the report"
                        'txtFromDate.Text = objcommon.getBritishFormatDate(Now.Date)
                        If Session("branchid") = "1" Then
                            For Each item As ListItem In rdbltype.Items
                                If item.Value = 3 Then
                                    item.Enabled = True
                                    'item.Attributes.Add("style", )
                                End If
                            Next
                        End If

                        ViewFlag = True
                        bindBranch()
                        BindBillingCust()
                        BindATMO()
						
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
                    If ddlbranch.SelectedValue <> "" Then
                        BindMasterRun(ddlbranch.SelectedValue)
                        BindDailyRun(ddlbranch.SelectedValue)
                    End If
                End If
            End If
        End If

    End Sub


    Private Sub bindBranch()
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = obj.Getbranch(True)
        ddlbranch.DataBind()
        ddlbranch.SelectedValue = Convert.ToInt32(Session("branchid"))
        obj.Dispose()
    End Sub
    Sub BindBillingCust()

        Dim ErrMsg As String = ""
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.WhereClause = " where branchid =" & ddlbranch.SelectedValue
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

    Sub BindMasterRun(ByVal branchid As Integer)

        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.WhereClause = " and branchid=" & branchid
        Me.chkMR.DataSource = obj.GetMasterRun(objcommon.GetUSFormatDate(TextBoxReplenishment.Text), objcommon.GetUSFormatDate(TextBoxReplenishment.Text))
        Me.chkMR.DataBind()
        obj.Dispose()
    End Sub
    Sub BindDailyRun(ByVal branchid As Integer)
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        Me.ChkDR.DataSource = obj.GetDailyRun(objcommon.GetUSFormatDate(TextBoxReplenishment.Text), branchid)
        Me.ChkDR.DataBind()
        obj.Dispose()
    End Sub


    Sub BindATMO()
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.WhereClause = " where branchid=" & ddlbranch.SelectedValue
        Me.ddlATMO.DataSource = obj.GetATMO(True)
        Me.ddlATMO.DataBind()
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

    Private Sub ddlbranchname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        Try
            Dim branch = ddlbranch.SelectedValue
            BindBillingCust()
            BindATMO()
            BindCustomer(-1, -1)
            If Not Me.TextBoxReplenishment.Text = Nothing Then
                Call BindMasterRun(Convert.ToInt32(ddlbranch.SelectedValue))
                Call BindDailyRun(Convert.ToInt32(ddlbranch.SelectedValue))
            End If
        Catch ex As Exception
            Call TrapError(ex)
        End Try

    End Sub


    Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBillToCust.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ddlbranch.SelectedValue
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

        Dim billToCust, ServiceCust, _MasterRun, _DailyRun, _AllRuns, WhereClause, type, routeids As String
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common


        Dim strQuery As New StringBuilder
        Try
            If ddlbranch.SelectedValue <> 0 Then
                If strQuery.Length = 0 Then
                    strQuery.Append(" where branchid = " & ddlbranch.SelectedValue)
                Else
                    strQuery.Append(" and branchid = " & ddlbranch.SelectedValue)
                End If
            End If

            If ChkAllBillToCust.Checked = True Then
                billToCust = 0
            Else
                billToCust = IIf(String.IsNullOrEmpty(objcommon.GetControlValue(Me.chkBillToCust)), "0", objcommon.GetControlValue(Me.chkBillToCust))
            End If
            If ChkAllServiceCust.Checked = True Then
                ServiceCust = 0
            Else
                ServiceCust = IIf(String.IsNullOrEmpty(objcommon.GetControlValue(Me.chkServiceCust)), "0", objcommon.GetControlValue(Me.chkServiceCust))
            End If

            _MasterRun = objcommon.GetControlValue(Me.chkMR)
            _DailyRun = objcommon.GetControlValue(Me.ChkDR)

            If Not _MasterRun.Trim.Equals("") AndAlso Not _DailyRun.Trim.Equals("") Then
                _AllRuns = _MasterRun & "," & _DailyRun
            Else
                _AllRuns = _MasterRun & _DailyRun
            End If



            If Not billToCust.Trim.Equals("") And Not billToCust.Trim.Equals("0") Then
                If strQuery.Length = 0 Then strQuery.Append(" where T_atm.billtocustomerid IN (" & billToCust & ")") Else strQuery.Append(" and T_atm.billtocustomerid IN (" & billToCust & ")")
            End If

            If Not ServiceCust.Trim.Equals("") And Not ServiceCust.Trim.Equals("0") Then
                If strQuery.Length = 0 Then strQuery.Append(" where customerid IN (" & ServiceCust & ")") Else strQuery.Append(" and customerid IN (" & ServiceCust & ")")
            End If

            If Not TextBoxReplenishment.Text = Nothing Then
                If strQuery.Length = 0 Then strQuery.Append(" where IndentX.replenishmentdate ='" & objcommon.StringHandler(objcommon.GetUSFormatDate(TextBoxReplenishment.Text)) & "'") Else strQuery.Append(" and IndentX.replenishmentdate = '" & objcommon.StringHandler(objcommon.GetUSFormatDate(TextBoxReplenishment.Text)) & "'")
            End If



            If Not _AllRuns.Trim.Equals("") Then
                routeids = _AllRuns
            End If

            'If Not _DailyRun.Trim.Equals("") Then
            '    If strQuery.Length = 0 Then strQuery.Append(" where T_Route.routeid IN (" & _DailyRun & ")") Else strQuery.Append(" and T_Route.routeid IN (" & _DailyRun & ")")
            'End If

            'If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")

            WhereClause = strQuery.ToString

            type = Convert.ToInt32(rdbltype.SelectedItem.Value())
            Dim ATMOid As Integer
            ATMOid = ddlATMO.SelectedValue
            If WhereClause <> "" Then
                HttpContext.Current.Response.Clear()
                Response.ClearHeaders()
                Response.Buffer = True
                'Response.Redirect("RPTIndent.aspx?whereclause=" & WhereClause & "&atmoid=" & ddlATMO.SelectedValue)
                'Server.Transfer("ViewRSDAnalysis.aspx")
                'Response.Redirect("IndentRPT.aspx?whereclause=" & WhereClause & "&atmoid=" & ATMOid & "&type=" & type & "&routeids=" & routeids)
                Response.Redirect("IndentRPT.aspx?whereclause=" & WhereClause & "&atmoid=" & ATMOid & "&type=" & type & "&routeids=" & routeids & "&branchid=" & ddlbranch.SelectedValue & "&billtocustids=" & billToCust & "&custids=" & ServiceCust & "&repldt=" & objcommon.StringHandler(objcommon.GetUSFormatDate(TextBoxReplenishment.Text)) & "&drids=" & IIf(String.IsNullOrEmpty(_DailyRun), "0", _DailyRun))


                Response.Flush()
                Response.Close()
            Else
                Dim jscript As String
                jscript = "<script language=JavaScript>window.open(""RPTIndent.aspx?whereclause=" & WhereClause & "&atmoid=" & ATMOid & """)<" & "/" & "script>"
                Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If
        Catch er As Exception
            TrapError(er)
        Finally
            objcommon.Dispose()
        End Try


    End Sub

    Sub Selection_Change(ByVal sender As Object, ByVal e As EventArgs)

        Call BindMasterRun(Convert.ToInt32(ddlbranch.SelectedValue))
        Call BindDailyRun(Convert.ToInt32(ddlbranch.SelectedValue))

    End Sub

  
End Class
