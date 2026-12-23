
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports BASS
Partial Class REPORT_ViewIndentUploaded
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("ViewIndentUploaded.aspx")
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
                        'BindBillingCust()

                        If Session("IsAddAllowed") Then
                            lbsubmit.Visible = True
                        Else
                            lbsubmit.Visible = False
                        End If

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


    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub


    Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBillToCust.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        ' Dim branch = ddlbranch.SelectedValue
        Dim branch = ObjCommon.GetControlValue(Me.ddlbranch)
        Dim billcust = ObjCommon.GetControlValue(Me.chkBillToCust)
        If billcust <> "" Then
            Call BindCustomer(branch, billcust)
        Else
            Call BindCustomer(-1, -1)
        End If
        ObjCommon.Dispose()
    End Sub

    Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ddlbranch.SelectedValue
        Dim ListBranch = ObjCommon.GetControlValue(Me.ddlbranch)

        If ListBranch <> "" Then
            Call BindBILLCustomer(ListBranch)
        Else
            Call BindBILLCustomer(-1)
        End If
        ObjCommon.Dispose()
    End Sub

    Sub BindCustomer(ByVal branchid As String, ByVal billtocustomerid As String)
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.OrderBy = " order by customername"
        obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and  branchid in(" & branchid & ")"
        chkServiceCust.DataSource = obj.GetBranchCustomer(False)
        Me.chkServiceCust.DataBind()
        obj.Dispose()
    End Sub

    Sub BindBILLCustomer(ByVal branchids As String)
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent

        obj.WhereClause = " where branchid in(" & branchids & ")"

        chkBillToCust.DataSource = obj.GetBillToCustomer(branchids)
        Me.chkBillToCust.DataBind()
        'chkBillToCust.Items.Insert(0, "--Select--")
        obj.Dispose()
    End Sub

    Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

        Dim branchid, billToCust, ServiceCust, _MasterRun, _DailyRun, _AllRuns, WhereClause, type, routeids, billtocustomername, branchname As String
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

        If chkBillToCust.SelectedIndex = "-1" Then
            ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), UniqueID, "javascript:alert('Please select Billing Customer');", True)
            ' ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), vbNull, "javascript:alert('Please select Billing Customer');", True)
            Exit Sub


        End If




        Dim strQuery As New StringBuilder
        Try
            'If ddlbranch.SelectedValue <> 0 Then
            '    If strQuery.Length = 0 Then
            '        strQuery.Append(" where branchid = " & ddlbranch.SelectedValue)
            '    Else
            '        strQuery.Append(" and branchid = " & ddlbranch.SelectedValue)
            '    End If
            ' End If

            branchid = IIf(String.IsNullOrEmpty(objcommon.GetControlValue(Me.ddlbranch)), "0", objcommon.GetControlValue(Me.ddlbranch))
            'branchname = IIf(String.IsNullOrEmpty(objcommon.GetControlTextValue(Me.ddlbranch)), "0", objcommon.GetControlTextValue(Me.ddlbranch))
            If ChkAllBillToCust.Checked = True Then
                billToCust = 0
            Else
                billToCust = IIf(String.IsNullOrEmpty(objcommon.GetControlValue(Me.chkBillToCust)), "0", objcommon.GetControlValue(Me.chkBillToCust))
            End If
            If ChkAllBillToCust.Checked = True Then
                ServiceCust = 0
            Else
                ServiceCust = IIf(String.IsNullOrEmpty(objcommon.GetControlValue(Me.chkServiceCust)), "0", objcommon.GetControlValue(Me.chkServiceCust))
            End If
            'billtocustomername = Me.chkBillToCust.SelectedItem.Text()

            If Not billToCust.Trim.Equals("") And Not billToCust.Trim.Equals("0") Then
                If strQuery.Length = 0 Then strQuery.Append(" where T_atm.billtocustomerid IN (" & billToCust & ")") Else strQuery.Append(" and T_atm.billtocustomerid IN (" & billToCust & ")")
            End If

            If Not ServiceCust.Trim.Equals("") And Not ServiceCust.Trim.Equals("0") Then
                If strQuery.Length = 0 Then strQuery.Append(" where customerid IN (" & ServiceCust & ")") Else strQuery.Append(" and customerid IN (" & ServiceCust & ")")
            End If

            If Not TextBoxReplenishment.Text = Nothing Then
                If strQuery.Length = 0 Then strQuery.Append(" where rundate ='" & objcommon.StringHandler(objcommon.GetUSFormatDate(TextBoxReplenishment.Text)) & "'") Else strQuery.Append(" and rundate = '" & objcommon.StringHandler(objcommon.GetUSFormatDate(TextBoxReplenishment.Text)) & "'")
            End If



            WhereClause = strQuery.ToString

            type = Convert.ToInt32(rdbltype.SelectedItem.Value())


            Dim ATMOid As Integer

            If WhereClause <> "" Then
                HttpContext.Current.Response.Clear()
                Response.ClearHeaders()
                Response.Buffer = True

                Response.Redirect("IndentUploadedRPT.aspx?whereclause=" & WhereClause & "&atmoid=" & ATMOid & "&type=" & type & "&branchname=" & branchname & "&=billtocustomername" & billtocustomername & "&routeids=" & routeids & "&branchid=" & branchid & "&billtocustids=" & billToCust & "&custids=" & ServiceCust & "&repldt=" & objcommon.StringHandler(objcommon.GetUSFormatDate(TextBoxReplenishment.Text)) & "&drids=" & IIf(String.IsNullOrEmpty(_DailyRun), "0", _DailyRun))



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


End Class
