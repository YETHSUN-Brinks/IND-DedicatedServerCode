Imports System
Imports BASS
Imports System.Text
Imports System.Net.Mail
Imports System.Net
Imports System.Net.Sockets
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.Services

Namespace BASS
    Public Class editstops
        Inherits System.Web.UI.Page
        Private dVal As Integer
        Private RetVal As Integer
        Private viewflag As Boolean = True  'Its boolean flag,Changes its value based on permission   
        Dim body As String = ""
        Dim Subject As String = ""
        Dim apstatus As Boolean = False
        Dim ClientCodes As String = ""
        Dim dayno As Integer
        Dim routeid As Integer
        Dim dr As DataRow
        Dim datatable1 As New DataTable("Students")
        Dim stopServicetypeid As String = ConfigurationManager.AppSettings("stopServicetypeid").ToString()

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private Editflg As String



        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region


        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ''Put user code to initialize the page here
            Try
                ddlbranchname.Focus()
                Master.Page.Title = " Edit Stop Details"
                '?flg=2&id=31286
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))

                If Not Page.IsPostBack Then
                    Loosecashbtn.Visible = False
                    lblshopid.Visible = False
                    btnapplyroute.Enabled = True
                    lblRMsg.Text = ""
                    bindbillstoptype() 'Bind Bill Stop type drop downlist list
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("Stops.aspx")
                    txtarrangement.Text = "0"
                    If RetVal > 0 Then
                        Dim dtCharge As New DataTable()
                        dtCharge.Columns.AddRange(New DataColumn(5) {New DataColumn("ID"), New DataColumn("ruletype"), New DataColumn("Charge_Type"), New DataColumn("Rule_Name"), New DataColumn("Added_On"), New DataColumn("Added_By")})
                        ViewState("BillingChargeType") = dtCharge
                        Me.BindGrid()
                        'dtStop.Rows.Add(1, "Base Charge", "Beat Charges Axis Commercials", "21-09-2021 11.07", "Vaibhav")
                        'GridView1.DataSource = dtStop
                        'GridView1.DataBind()
                        bindChargeType()
                        'Dim stopid As String = Request.QueryString("id")
                        If Not Request.QueryString("id") Is Nothing Then
                            BindRuleGridView(Request.QueryString("id"))
                        End If


                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        BindBillingCust()
                        BindInvoiceCustomer(0)
                        BindBranch() 'Binds branch dropdownlist
                        BindTransferFromBranch()

                        bindstoptype()

                        getData()
                        BindGSTState()
                        BindSevicingBranchGSTState()
                        CTR.Visible = False
                        BindCustomerState()
                        ddlbranchname.ClearSelection()
                        ddlTransferFromBranch.ClearSelection()
                        bindBurialAccount()
                        bindBurialDeposittype()

                        txtstatusdate.Attributes.Add("onBlur", "return getdateValidationGT" + "('txtstatusdate',' Taken over Date ')")
                        If Not Me.ddlbranchname.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranchname.Items.FindByValue(Session("branchid")).Selected = True
                        End If

                        'Session("BRANCH_IDS") it contained all branchids which are assigned to that user '
                        BindCustomer(-1, -1) 'Binds Customer Dropdownlist
                        BindStatus() 'Binds Status Dropdownlist
                        bindcity() 'Binds City dropdownlist
                        BindSwitch()
                        Call bindservicegrp() 'Binds Service group drodownlist
                        Me.txtpincode.Attributes.Add("onkeypress", ONLY_NUMBER)
                        Me.txttelephone.Attributes.Add("onkeypress", ONLY_NUMBER)
                        Me.txtmobileno.Attributes.Add("onkeypress", ONLY_NUMBER)
                        Me.txtCashLimit.Attributes.Add("onkeypress", ONLY_NUMBER)
                        Me.txtdistancekm.Attributes.Add("onkeypress", ONLY_NUMBER)
                        Me.txtarrangement.Attributes.Add("onkeypress", ONLY_NUMBER)
                        If Editflg = "3" Then
                            str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                            str1 = str.Substring(3)
                        End If
                        RegisterCloseScript()

                        If Session("isApproveAllowed") = 0 Then
                            Me.btnapprove.Visible = False
                        End If

                        If Editflg = "1" Or Editflg = "3" Then

                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding STOP Information"
                                lblmodifiedby.Text = "Added by"
                                lblmodifiedon.Text = "Added on"
                                lblBranch.Text = "Branch"
                                Me.ddlstatus.ClearSelection()
                                'ConfigurationManager.AppSettings("StopActive") Gets StopActive value from Web.config file 
                                Me.ddlstatus.Items.FindByValue(ConfigurationManager.AppSettings("StopActive")).Selected = True
                                Me.ddlstatus.Enabled = False
                                Me.rbstoptype.Items.FindByValue(2).Selected = True
                                Call bindsubstoptype(2)
                                Call bindatmlocation(ddlbranchname.SelectedItem.Value) 'Binds Location Dropdownlist
                                Call bindatmlandmark(-1, -1) 'Binds Landmark dropdownlist
                                Call bindservicesubgrp(-1) 'Binds Service Sub group Drodpownlist
                                Call bindservicetype(-1, -1) 'Binds Service type Dropodwnlist
                                Call BindResZone(-1)
                                'Call Bindroute(Session("branchid")) 'Binds Route Dropdownlist
                                ' New Changes (Start )Made Site Name as on 13-02-2009
                                Call BindAtmSiteName(-1)
                                ' New Changes (Stop)Made Site Name as on 13-02-2009
                                viewflag = True
                                Labellocationid.Visible = False
                                txtlocationid.Visible = False
                                rdbMergeNo.Checked = True
                                rdbyes.Checked = False
                                rdbno.Checked = False
                                Me.trMBCRole.Visible = False
                                Me.trMBCBundelCount.Visible = False
                            Else
                                viewflag = False
                                rdbyes.Checked = False
                                rdbno.Checked = False
                            End If
                        ElseIf Editflg = "2" Or Editflg = "4" Then
                            If (RetVal And 4) / 4 Then
                                If Editflg = "2" Then
                                    rowTransferFromBranch.Visible = False
                                    lbltitle.Text = "You are modifying STOP Information"
                                    lblBranch.Text = "Branch"
                                Else
                                    rowTransferFromBranch.Visible = True
                                    lbltitle.Text = "You are Tranafering stop to another branch"
                                    lblBranch.Text = "Transfer To Branch"
                                End If

                                Labellocationid.Visible = True
                                txtlocationid.Visible = True

                                Call GetValues(IIf(Editflg = "2", "EDIT", "TRANSFER")) 'Gets values of all control from database
                                Call CheckBurialVisible()
                                viewflag = True
                                billingRuleData() 'service type Data
                                If Request.QueryString("flg") = "2" Then
                                    btnapplyroute.Enabled = False
                                ElseIf Request.QueryString("flg") = "4" Then
                                    btnapplyroute.Enabled = True
                                End If

                            Else
                                viewflag = False
                            End If
                            txtmodifiedon.Text = Now

                        Else
                            viewflag = False
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                'If viewflag = False Then Server.Transfer("../../../Blankpage.aspx")

            End Try

        End Sub

        Protected Sub BindGrid()
            GridView1.DataSource = DirectCast(ViewState("BillingChargeType"), DataTable)
            GridView1.DataBind()

        End Sub
        '*****************************
        'Binds Charge type
        '*****************************

        Protected Sub BindRuleGridView(ByVal stopID As String)
            Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("conStringCITBilling"))
            Dim cmd As SqlCommand = New SqlCommand("CITBILLING_GetStopRule", con)
            cmd.Parameters.AddWithValue("@stopid", stopID)
            cmd.CommandType = CommandType.StoredProcedure
            Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
            Dim ds As DataSet = New DataSet()
            Dim dtStop As DataTable = CType(ViewState("BillingChargeType"), DataTable)
            Try
                con.Open()
                da.Fill(ds)
                con.Close()

                For Each dr As DataRow In ds.Tables(0).Rows
                    dtStop.Rows.Add(dr("ruleid").ToString(), dr("ruletype").ToString(), dr("chargetype").ToString(), dr("rulename").ToString(), dr("addedon").ToString(), dr("addedby").ToString())
                Next
                ViewState("BillingChargeType") = dtStop
                Me.BindGrid()

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Sub bindChargeType()  'Added on Sep 2021
            Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("conStringCITBilling"))
            Dim cmd As SqlCommand = New SqlCommand("USP_GETChargeType_eBASS", con)
            cmd.CommandType = CommandType.StoredProcedure
            Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
            Dim ds As DataSet = New DataSet()
            Try
                con.Open()
                da.Fill(ds)
                ddlBillingChargeType.Items.Clear()
                ddlBillingRule.Items.Clear()
                ddlBillingChargeType.DataSource = ds.Tables(0)
                ddlBillingChargeType.DataBind()
                ddlBillingChargeType.Items.Insert(0, "Select")
                con.Close()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Sub bindBillingRuleType()   'Added on Sep 2021
            Dim ChargeType As String
            Dim billingStopType As String
            Dim billtocustomerid As Integer
            ChargeType = ddlBillingChargeType.SelectedItem.Value
            billtocustomerid = ddlbillingcust.SelectedItem.Value
            billingStopType = ddlBillingStopType.SelectedItem.Text
            Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("conStringCITBilling"))
            Dim cmd As SqlCommand = New SqlCommand("USP_GetRule_eBASS", con)
            cmd.Parameters.AddWithValue("@chargeType", ChargeType)
            cmd.Parameters.AddWithValue("@billingStopType", billingStopType)
            cmd.Parameters.AddWithValue("@billtocustomerid", billtocustomerid)
            cmd.CommandType = CommandType.StoredProcedure
            Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
            Dim ds As DataSet = New DataSet()
            Try
                con.Open()
                da.Fill(ds)
                ddlBillingRule.DataSource = ds.Tables(0)
                ddlBillingRule.DataBind()
                ddlBillingRule.Items.Insert(0, "Select")
                con.Close()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Sub billingRuleData()
            ' stopServicetypeid As String = ConfigurationManager.AppSettings("stopServicetypeid").ToString()
            Dim serviceTypeddl As String = ddlservicetype.SelectedItem.Value
            Dim strServiceType As String() = stopServicetypeid.Split(","c)
            Dim serviceType As Boolean = strServiceType.Contains(serviceTypeddl)
            'Dim serviceType As Boolean = stopServicetypeid.Split(","c).Contains(serviceTypeddl)
            If serviceType = True Then
                billingrule1.Visible = True
                billingrule2.Visible = True
                billingrule3.Visible = True
            Else
                billingrule1.Visible = False
                billingrule2.Visible = False
                billingrule3.Visible = False
            End If

        End Sub

        Sub bindMBCRole()
            Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("mbcGetRole", con)
            cmd.CommandType = CommandType.StoredProcedure
            Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
            Dim ds As DataSet = New DataSet()
            Try
                con.Open()
                da.Fill(ds)
                ddlMBCRole.Items.Clear()
                ddlMBCRole.Items.Clear()
                ddlMBCRole.DataSource = ds.Tables(0)
                ddlMBCRole.DataBind()
                ddlMBCRole.Items.Insert(0, "Select")
                con.Close()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Protected Sub ddlBillingChargeTypeIndexChanged(sender As Object, e As EventArgs)     'Added on Sep 2021
            bindBillingRuleType()
        End Sub

        Private Sub btnAddRule_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddRule.ServerClick     'Added on Sep 2021
            'Dim dtStop As DataTable = DirectCast(ViewState("BillingChargeType"), DataTable)
            Dim chargeType As String = ddlBillingChargeType.SelectedItem.Text
            Dim BillingRule As String = ddlBillingRule.SelectedItem.Text

            Dim dtStop As DataTable = CType(ViewState("BillingChargeType"), DataTable)
            Dim ifExist As Boolean = False

            If dtStop Is Nothing Then
            Else
                For Each dr As DataRow In dtStop.Rows
                    If dr("Charge_Type").ToString() = chargeType And dr("Rule_Name").ToString() = BillingRule Then
                        ifExist = True
                    End If
                Next
            End If

            If Not ifExist Then
                dtStop.Rows.Add(ddlBillingRule.SelectedItem.Value, ddlBillingStopType.SelectedItem.Text, ddlBillingChargeType.SelectedItem.Text, ddlBillingRule.SelectedItem.Text, DateTime.Now.ToString(), Session("UserName"))
                ViewState("BillingChargeType") = dtStop
                Me.BindGrid()
            Else
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Rule Alredy Exists');", True)
            End If


        End Sub

        Protected Sub GridView1_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)

            Dim ID As Integer = CType(row.Cells(0), DataControlFieldCell).Text
            Dim Charge_Type As String = CType(row.Cells(1), DataControlFieldCell).Text
            Dim Rule_Name As String = CType(row.Cells(3), DataControlFieldCell).Text

            'If e.CommandName = "Select" Then
            '    ddlBillingChargeType.SelectedItem.Text = Charge_Type
            '    ddlBillingRule.SelectedItem.Value = ID
            'End If

            'divpopup.Visible = True

            If e.CommandName = "Delete" Then
                Dim dtStop As DataTable = CType(ViewState("BillingChargeType"), DataTable)
                Dim rowCollection As DataRowCollection = dtStop.Rows

                For Each row1 As DataRow In dtStop.Rows
                    If (row1("Rule_Name")) = Rule_Name Then
                        row1.Delete()
                        Exit For
                    End If
                Next row1
                dtStop.AcceptChanges()
                'Me.BindGrid()
                GridView1.DataSource = DirectCast(ViewState("BillingChargeType"), DataTable)
                GridView1.DataBind()
            End If

        End Sub

        Protected Sub GridView1_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        End Sub

        <System.Web.Services.WebMethod()>
        Public Shared Function GetBillingRule(ByVal ruleID As String) As String
            Dim sb As StringBuilder = New StringBuilder()
            ' Dim ds As DataSet = Nothing

            Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("conStringCITBilling"))
            Dim cmd As SqlCommand = New SqlCommand("SP_CDPBilling_GetRule", con)
            cmd.Parameters.AddWithValue("@RuleID", ruleID)
            cmd.CommandType = CommandType.StoredProcedure
            Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
            Dim ds As DataSet = New DataSet()

            Try
                con.Open()
                da.Fill(ds)
                con.Close()
            Catch ex As Exception
                ' Call TrapError(ex)
            End Try

            Dim dt As DataTable = ds.Tables(0)

            sb.Append("<table style='width: 100%; font-size: .95em;'><tbody><tr><td style='width: 180px'>Rule ID :</td><td> <span class='BoldText'>" + ruleID.ToString() + "</span></td><td style='width: 110px'>Start Date :</td><td> <span class='BoldText'>" + Convert.ToDateTime(dt.Rows(0)("StartDate").ToString()).ToShortDateString() + "</span></td></tr><tr><td>Rule Type :</td><td> <span class='BoldText'>" + dt.Rows(0)("RuleType").ToString() + "</span></td>")
            sb.Append("<td>End Date :</td><td> <span class='BoldText'>" + Convert.ToDateTime(dt.Rows(0)("EndDate").ToString()).ToShortDateString() + "</span></td></tr><tr><td>Rule Name :</td><td> <span class='BoldText'>" + dt.Rows(0)("RuleName").ToString() + "</span></td><td>Approved By :</td><td> <span class='BoldText'>" + dt.Rows(0)("ApprovedBy").ToString() + "</span></td></tr>")
            sb.Append("<tr><td>Bill To Customer :</td><td> <span class='BoldText'>" + dt.Rows(0)("BillingCustomerID").ToString() + "</span></td><td>Approved On :</td><td> <span class='BoldText'>" + dt.Rows(0)("ApprovedOn").ToString() + "</span></td></tr>")
            sb.Append("<tr><td>Customer Name :</td><td> <span class='BoldText'>" + dt.Rows(0)("customername").ToString() + "</span></td><td>Status :</td><td> <span class='BoldText'>" + dt.Rows(0)("Status").ToString() + "</span></td></tr></tbody></table>")
            sb.Append("<table class='table-bordered' style='border-collapse:collapse;width:  100%; font-size: 1em; margin-top: 1em;'><thead><tr><th><b>Rule Name</b></th><th><b>Rule</b></th><th><b>Rule Desc</b></th><th><b>Apply Rule On</b></th></tr></thead><tbody>")
            Dim i As Integer
            If ds.Tables(1).Rows.Count = 0 Then
                sb.Append("<tr> <td colspan='4' valign='bottom' style='text-align: center'>No Record Found</td></tr>")
            End If
            For i = 0 To ds.Tables(1).Rows.Count - 1 Step i + 1
                sb.Append("<tr>")
                sb.Append("<td>" + Convert.ToString(ds.Tables(1).Rows(i)("RuleName") + "</td>"))
                sb.Append("<td>" + Convert.ToString(ds.Tables(1).Rows(i)("Rule") + "</td>"))
                sb.Append("<td>" + Convert.ToString(ds.Tables(1).Rows(i)("RuleDesc") + "</td>"))
                sb.Append("<td>" + Convert.ToString(ds.Tables(1).Rows(i)("ApplyRuleOn") + "</td>"))
                sb.Append("</tr>")
            Next
            sb.Append("</tbody></table>")
            Return Convert.ToString(sb)
        End Function


        '*****************************
        'Binds Stop type Dropdownlist
        '*****************************
        Sub bindstoptype()
            Dim objtype As New BASS.BrinksArya.BusinessLogicLayer.StopType
            objtype.OrderBy = " Order by stoptypename"
            rbstoptype.DataSource = objtype.GetStopType(False) 'Gets Stop type Collection
            rbstoptype.DataBind()
        End Sub
        Sub bindsubstoptype(StopTypeID As Integer)
            Dim objtype As New BASS.BrinksArya.BusinessLogicLayer.StopType
            'objtype.OrderBy = " Order by substoptypename"
            rbsubstoptype.DataSource = objtype.GetSubStopType(StopTypeID) 'Gets Stop type Collection
            rbsubstoptype.DataBind()
        End Sub
        ' 06112015 added date
        Sub bindBurialDeposittype()
            Dim ObjBurialAccount As New BrinksArya.BusinessLogicLayer.BurialAccount
            Me.ddlBurialDepositType.DataSource = ObjBurialAccount.BindBurialDepositType()
            ddlBurialDepositType.DataTextField = "deposittypename"
            ddlBurialDepositType.DataValueField = "deposittypeid"
            Me.ddlBurialDepositType.DataBind()

            ' ddlBurialDepositType.SelectedIndex = 2
        End Sub
        ' end 06112015

        Sub bindBurialAccount()
            Dim ObjBurialAccount As New BrinksArya.BusinessLogicLayer.BurialAccount
            Me.ddlBurialAccount.DataSource = ObjBurialAccount.BindBurial()
            ddlBurialAccount.DataTextField = "bankname"
            ddlBurialAccount.DataValueField = "burialaccountid"
            Me.ddlBurialAccount.DataBind()
            ddlBurialAccount.Items.Insert(0, New ListItem("--Select--", 0))
        End Sub
        Sub bindbillstoptype()
            Dim sql As String = " select billingstopid,billingstopname from dbo.T_BillingStopType"
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sql)
            ddlBillingStopType.DataSource = ds
            ddlBillingStopType.DataTextField = "billingstopname"
            ddlBillingStopType.DataValueField = "billingstopid"
            ddlBillingStopType.DataBind()
            ddlBillingStopType.Items.Insert(0, "-- Select --")
        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            Me.ddlcitcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        End Sub 'OnLoad
        '*****************************
        'Binds Status Dropdownlist
        '*****************************
        Sub BindStatus()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.status
            Try
                objmanu.OrderBy = " Order by statusname"
                objmanu.WhereClause = " where parentid=45 " 'Status 45 for inactive and active Stops
                ddlstatus.DataSource = objmanu.Getallstatus(True) 'Gets Status Collection
                ddlstatus.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objmanu.Dispose()
            End Try
        End Sub
        '*****************************
        'Binds Customer Dropdownlist
        '*****************************
        Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objcust.OrderBy = " Order by customername"
            objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid

            ddlcitcustomer.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
            ddlcitcustomer.DataBind()
            objcust.Dispose()
        End Sub
        '*****************************
        'Binds Customer Dropdownlist
        '*****************************
        Sub BindInvoiceCustomer(ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.InvoiceCust
            'objcust.OrderBy = " Order by customername"
            'objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid
            objcust.billtocustomerid = billtocustomerid
            objcust.invoicecustomerid = 0
            objcust.invoicecustomer = ""
            ddlinvoicecustomer.DataSource = objcust.GetInvoiceCustomer()
            ddlinvoicecustomer.DataBind()
            ddlinvoicecustomer.Items.Insert(0, New ListItem("--Select--", 0))
            objcust.Dispose()
        End Sub
        '*****************************
        'Binds Service type Dropdownlist
        '*****************************
        Sub bindservicetype(ByVal servicegroupid As Integer, ByVal servicesubgroupid As Integer)
            Dim Objservicetype As New BrinksArya.BusinessLogicLayer.servicetype
            Objservicetype.OrderBy = " Order by servicetype"
            Objservicetype.WhereClause = " where servicesubgroupid=" & servicesubgroupid & " and servicegroupid=" & servicegroupid
            Me.ddlservicetype.DataSource = Objservicetype.Getservicetype(True) 'Gets Service type collection
            Me.ddlservicetype.DataBind()

            Objservicetype.Dispose()
        End Sub
        Sub ddlservicetype_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlservicetype.SelectedIndexChanged
            billingRuleData()
            If rbstoptype.SelectedItem.Text = "Burial" Then
                If ddlservicetype.SelectedItem.Text = "CIT Delivery" Or ddlservicetype.SelectedItem.Text = "CIT Deposit" Then
                    ddlBurialAccount.Visible = True
                    spanBurial.Visible = True
                    Rangevalidator11.Visible = True

                    trOTP.Visible = True
                    trCountingVerification.Visible = True
                Else
                    ddlBurialAccount.Visible = False
                    spanBurial.Visible = False
                    Rangevalidator11.Visible = False

                    trOTP.Visible = False
                    trCountingVerification.Visible = False

                End If

                If ddlservicetype.SelectedItem.Text = "CIT Pickup" Or ddlservicetype.SelectedItem.Text = "CIT Pickup / Delivery / Deposit" Or ddlservicetype.SelectedItem.Text = "Kiosk  Cash Pickup" Then
                    ddlBurialDepositType.SelectedIndex = 0

                    ddlBurialAccount.Visible = True
                    spanBurial.Visible = True
                    Rangevalidator11.Visible = True

                    spanBurialDepositType.Visible = True
                    ddlBurialDepositType.Visible = True
                    Rangevalidator12.Visible = True

                    trOTP.Visible = True
                    trCountingVerification.Visible = True

                Else
                    ddlBurialDepositType.SelectedIndex = 2
                    spanBurialDepositType.Visible = False
                    ddlBurialDepositType.Visible = False
                    Rangevalidator12.Visible = False

                    trOTP.Visible = False
                    trCountingVerification.Visible = False

                End If


            Else
                If ddlservicetype.SelectedItem.Text = "CIT Delivery" Or ddlservicetype.SelectedItem.Text = "CIT Deposit" Or ddlservicetype.SelectedItem.Text = "CIT Pickup" Or ddlservicetype.SelectedItem.Text = "CIT Pickup / Delivery / Deposit" Or ddlservicetype.SelectedItem.Text = "Kiosk  Cash Pickup" Then

                    trOTP.Visible = True
                    trCountingVerification.Visible = True
                Else
                    trOTP.Visible = False
                    trCountingVerification.Visible = False

                End If

                ddlBurialAccount.Visible = False
                spanBurial.Visible = False
                Rangevalidator11.Visible = False
                '---06112015
                ddlBurialDepositType.SelectedIndex = 2
                spanBurialDepositType.Visible = False
                ddlBurialDepositType.Visible = False
                Rangevalidator12.Visible = False
                '---end 06112015
            End If

            If Me.ddlbillingcust.SelectedItem.Value = 748 Then
                If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then
                    If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                        If Me.ddlservicetype.SelectedItem.Value = 61 Then
                            Me.rfvDealerCode.Enabled = True
                            Me.spanDealCodeStar.Visible = True
                            Me.rfvcustomerBranch.Enabled = True
                            Me.spancustomerstar.Visible = True
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False
                End If
            End If


            If Me.ddlbillingcust.SelectedItem.Value = 3 Or Me.ddlbillingcust.SelectedItem.Value = 11 Then
                If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then
                    If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                        If Me.ddlservicetype.SelectedItem.Value = 61 Then
                            Me.rfvDealerCode.Enabled = True
                            Me.spanDealCodeStar.Visible = True
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False
                End If
                'Else
                '    Me.rfvDealerCode.Enabled = False
                '    Me.spanDealCodeStar.Visible = False
                '    Me.rfvcustomerBranch.Enabled = False
                '    Me.spancustomerstar.Visible = False
            End If



        End Sub

        Sub CheckBurialVisible()
            If rbstoptype.SelectedItem.Text = "Burial" Then
                If ddlservicetype.SelectedItem.Text = "CIT Delivery" Or ddlservicetype.SelectedItem.Text = "CIT Deposit" Then
                    ddlBurialAccount.Visible = True
                    spanBurial.Visible = True
                    Rangevalidator11.Visible = True
                End If
                '----06112015
                If ddlservicetype.SelectedItem.Text = "CIT Pickup" Then
                    ' ddlBurialDepositType.SelectedIndex = 0

                    ddlBurialAccount.Visible = True
                    spanBurial.Visible = True
                    Rangevalidator11.Visible = True

                    spanBurialDepositType.Visible = True
                    ddlBurialDepositType.Visible = True
                    Rangevalidator12.Visible = True
                Else
                    ddlBurialDepositType.SelectedIndex = 2
                    spanBurialDepositType.Visible = False
                    ddlBurialDepositType.Visible = False
                    Rangevalidator12.Visible = False

                End If
                '--- end 06112015
            Else
                ddlBurialAccount.Visible = False
                spanBurial.Visible = False
                Rangevalidator11.Visible = False

                '---06112015
                ddlBurialDepositType.SelectedIndex = 2
                spanBurialDepositType.Visible = False
                ddlBurialDepositType.Visible = False
                Rangevalidator12.Visible = False
                '---end 06112015
            End If
        End Sub

        Sub rbstoptype_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbstoptype.SelectedIndexChanged

            Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops
            Dim Flag As String
            Dim Flg As String
            Dim safeid As String

            Flg = Request.QueryString("flg")
            If Flg = 1 Then

                Flag = "ADD"
                safeid = 0

            ElseIf Flg = 2 Or Flg = 4 Then

                Flag = "EDIT"
                safeid = Objcit.SafeID

            End If

            Me.ddlsrgroup.Enabled = True
            Me.ddlsrsubgrp.Enabled = True
            Me.ddlservicetype.Enabled = True
            Me.trMBCBundelCount.Visible = False
            Me.trMBCRole.Visible = False
            Me.trMBCBundelCount.Visible = False


            Call bindservicegrp()
            Call bindservicesubgrp(-1) 'Binds Service Sub group Drodpownlist
            Call bindservicetype(-1, -1) 'Binds Service type Dropodwnlist
            Call bindsubstoptype(rbstoptype.SelectedItem.Value)

            Me.txtdistancekm.Text = ""
            Me.txtCashLimit.Text = ""
            Me.rdbno.Checked = False
            Me.RadioBtnType.ClearSelection()

            If rbstoptype.SelectedItem.Text = "Burial" Then
                If ddlservicetype.SelectedItem.Text = "CIT Delivery" Or ddlservicetype.SelectedItem.Text = "CIT Deposit" Then
                    ddlBurialAccount.Visible = True
                    spanBurial.Visible = True
                    Rangevalidator11.Visible = True
                Else
                    ddlBurialAccount.Visible = False
                    spanBurial.Visible = False
                    Rangevalidator11.Visible = False
                End If
                '----06112015
                If ddlservicetype.SelectedItem.Text = "CIT Pickup" Then
                    ' ddlBurialDepositType.SelectedIndex = 0

                    ddlBurialAccount.Visible = True
                    spanBurial.Visible = True
                    Rangevalidator11.Visible = True

                    spanBurialDepositType.Visible = True
                    ddlBurialDepositType.Visible = True
                    Rangevalidator12.Visible = True

                    If Me.ddlbillingcust.SelectedItem.Value = 748 Then
                        If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then
                            If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                                If Me.ddlservicetype.SelectedItem.Value = 61 Then
                                    Me.rfvDealerCode.Enabled = True
                                    Me.spanDealCodeStar.Visible = True
                                    Me.rfvcustomerBranch.Enabled = True
                                    Me.spancustomerstar.Visible = True
                                Else
                                    Me.rfvDealerCode.Enabled = False
                                    Me.spanDealCodeStar.Visible = False
                                    Me.rfvcustomerBranch.Enabled = False
                                    Me.spancustomerstar.Visible = False
                                End If
                            Else
                                Me.rfvDealerCode.Enabled = False
                                Me.spanDealCodeStar.Visible = False
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            End If
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If

                    End If


                    If Me.ddlbillingcust.SelectedItem.Value = 3 Or Me.ddlbillingcust.SelectedItem.Value = 11 Then
                        If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then
                            If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                                If Me.ddlservicetype.SelectedItem.Value = 61 Then
                                    Me.rfvDealerCode.Enabled = True
                                    Me.spanDealCodeStar.Visible = True
                                    Me.rfvcustomerBranch.Enabled = False
                                    Me.spancustomerstar.Visible = False
                                Else
                                    Me.rfvDealerCode.Enabled = False
                                    Me.spanDealCodeStar.Visible = False
                                    Me.rfvcustomerBranch.Enabled = False
                                    Me.spancustomerstar.Visible = False
                                End If
                            Else
                                Me.rfvDealerCode.Enabled = False
                                Me.spanDealCodeStar.Visible = False
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            End If
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If



                Else
                        ddlBurialDepositType.SelectedIndex = 2
                    spanBurialDepositType.Visible = False
                    ddlBurialDepositType.Visible = False
                    Rangevalidator12.Visible = False

                End If
                '--- end 06112015
            ElseIf rbstoptype.SelectedItem.Text = "CDM" Then  ' Added on 17-10-2018 Mrunmay

                Call BindSafeNo(ddlbillingcust.SelectedValue, ddlcitcustomer.SelectedValue, ddlbranchname.SelectedValue, safeid, Flag)
                trSafeNo.Visible = True
                refddlSafeNo.Enabled = True
            ElseIf rbstoptype.SelectedItem.Text = "DCV" Then
                ddlBurialAccount.Visible = False
                spanBurial.Visible = False
                Rangevalidator11.Visible = False

                ddlSafeID.Items.Clear()
                trSafeNo.Visible = False
                refddlSafeNo.Enabled = False

                Me.ddlsrgroup.ClearSelection()
                Me.ddlsrgroup.Items.FindByValue("1").Selected = True
                Me.ddlsrgroup.Enabled = False

                Call bindservicesubgrp("1")
                Me.ddlsrsubgrp.Items.FindByValue("22").Selected = True
                Me.ddlsrsubgrp.Enabled = False

                Call bindservicetype(1, 22)
                Me.ddlservicetype.Items.FindByValue("229").Selected = True
                ddlservicetype.Enabled = False
                Me.spanDealCodeStar.Visible = False
                Me.rfvDealerCode.Enabled = False
                Me.spancustomerstar.Visible = False
                Me.rfvcustomerBranch.Enabled = False
            ElseIf rbstoptype.SelectedItem.Text = "MBC" Then
                Me.trMBCBundelCount.Visible = True
                Me.trMBCRole.Visible = True
                bindMBCRole()

                Me.ddlsrgroup.ClearSelection()
                Me.ddlsrgroup.Items.FindByValue("1").Selected = True
                Me.ddlsrgroup.Enabled = False

                Call bindservicesubgrp("1")
                Me.ddlsrsubgrp.Items.FindByValue("40").Selected = True
                Me.ddlsrsubgrp.Enabled = False

                Call bindservicetype(1, 40)
                Me.ddlservicetype.Items.FindByValue("221").Selected = True
                ddlservicetype.Enabled = False

                Me.txtdistancekm.Text = 1
                Me.txtCashLimit.Text = 1

                Me.rdbno.Checked = True

                Me.ddlfrequencyType.ClearSelection()
                Me.ddlfrequencyType.Items.FindByValue(1).Selected = True

                Me.RadioBtnType.Items.FindByValue(3).Selected = True
                Me.spanDealCodeStar.Visible = False
                Me.rfvDealerCode.Enabled = False
                Me.spancustomerstar.Visible = False
                Me.rfvcustomerBranch.Enabled = False

            Else

                ddlBurialAccount.Visible = False
                spanBurial.Visible = False
                Rangevalidator11.Visible = False

                ddlSafeID.Items.Clear()
                trSafeNo.Visible = False
                refddlSafeNo.Enabled = False

                If Me.ddlbillingcust.SelectedItem.Value = 748 Then
                    If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then

                        If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                            If Me.ddlservicetype.SelectedItem.Value = 61 Then
                                Me.rfvDealerCode.Enabled = True
                                Me.spanDealCodeStar.Visible = True
                                Me.rfvcustomerBranch.Enabled = True
                                Me.spancustomerstar.Visible = True
                            Else
                                Me.rfvDealerCode.Enabled = False
                                Me.spanDealCodeStar.Visible = False
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            End If
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False
                End If


                If Me.ddlbillingcust.SelectedItem.Value = 3 Or Me.ddlbillingcust.SelectedItem.Value = 11 Then
                    If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then
                        Me.rbsubstoptype.Items.FindByText(Me.rbstoptype.SelectedItem.Text).Selected = True
                        If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                            If Me.ddlservicetype.SelectedItem.Value = 61 Then
                                Me.rfvDealerCode.Enabled = True
                                Me.spanDealCodeStar.Visible = True
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            Else
                                Me.rfvDealerCode.Enabled = False
                                Me.spanDealCodeStar.Visible = False
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            End If
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False
                End If


            End If

            'If rbstoptype.SelectedItem.Text = "CDM" Then  ' Added on 17-10-2018 Mrunmay

            '    Dim safeid As String
            '    safeid = Objcit.SafeID

            '    Call BindSafeNo(ddlbillingcust.SelectedValue, ddlcitcustomer.SelectedValue, ddlbranchname.SelectedValue, safeid, Flag)

            '    trSafeNo.Visible = True
            '    refddlSafeNo.Enabled = True

            'End If




        End Sub

        '*****************************
        'Binds Service Sub Group Dropdownlist
        '*****************************
        Sub bindservicesubgrp(ByVal servicegroupid As Integer)
            Dim Obj As New BrinksArya.BusinessLogicLayer.ServiceSubGroup
            Obj.OrderBy = " Order by servicesubgroup"
            Obj.WhereClause = " where servicegroupid =" & servicegroupid
            Me.ddlsrsubgrp.DataSource = Obj.Getservicesubgroup(True) 'Gets Service Sub Group Collection
            Me.ddlsrsubgrp.DataBind()

            Obj.Dispose()
        End Sub
        '*****************************
        'Binds Service Group Dropdownlist
        '*****************************
        Sub bindservicegrp()
            Dim Obj As New BrinksArya.BusinessLogicLayer.ServiceGroup
            Obj.OrderBy = " Order by servicegroup"
            Me.ddlsrgroup.DataSource = Obj.GetServiceGroup(True)  'Gets Service Group Collection
            Me.ddlsrgroup.DataBind()
            Obj.Dispose()
        End Sub
        '*****************************
        'Binds Location Dropdownlist
        '*****************************
        Sub bindatmlocation(ByVal branchid As Integer)
            Dim objlocation As New BrinksArya.BusinessLogicLayer.atmLocation
            objlocation.OrderBy = " Order by locationname"
            objlocation.WhereClause = " where branchid= " & branchid
            Me.ddllocationname.DataSource = objlocation.Get_atmLocation(True) 'Gets Location Dropdownlist
            Me.ddllocationname.DataBind()
            objlocation.Dispose()
        End Sub
        '*****************************
        'Binds Landmark Dropdownlist
        '*****************************
        Sub bindatmlandmark(ByVal branchid As Integer, ByVal locationid As Integer)
            Dim objlandmark As New BrinksArya.BusinessLogicLayer.atmLandmark
            objlandmark.OrderBy = " Order by landmarkname"
            objlandmark.WhereClause = " where branchid= " & branchid & "  and locationid = " & locationid
            Me.ddlloclandmark.DataSource = objlandmark.Get_atmLandmark(True) 'Gets 
            Me.ddlloclandmark.DataBind()

            objlandmark.Dispose()
        End Sub
        Sub BindTransferFromBranch()
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            objbranch.WhereClause = Session("BRANCH_IDS")
            ddlTransferFromBranch.DataSource = objbranch.Getbranch(True)
            ddlTransferFromBranch.DataBind()
            objbranch.Dispose()
        End Sub

        Sub BindBranch()
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranchname.DataSource = objbranch.Getbranch(True)
            ddlbranchname.DataBind()
            ddlservicingBranch.DataSource = objbranch.Getbranch(True)
            ddlservicingBranch.DataBind()
            objbranch.Dispose()
        End Sub
        Sub BindBranchafterlaod(ByVal servicingbranchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            objbranch.WhereClause = Session("BRANCH_IDS")
            ddlservicingBranch.DataSource = objbranch.Getbranch(True)
            ddlservicingBranch.DataBind()
            If servicingbranchid <> 0 Then
                ddlservicingBranch.SelectedValue = servicingbranchid
            End If
        End Sub

        Sub BindBillingCust()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'objbillingcust.WhereClause = " where branchid=" & branchid
            objbillingcust.OrderBy = " Order by billtocustomer"
            ddlbillingcust.DataSource = objbillingcust.GetCitCustomer(True)
            ddlbillingcust.DataBind()
            objbillingcust.Dispose()
        End Sub

        'Sub Bindroute(ByVal branchid As Integer)
        '    Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
        '    objbranch.OrderBy = " Order by routeno"
        '    objbranch.WhereClause = " where branchid= " & branchid
        '    Me.ddlroute.DataSource = objbranch.Get_BranchRoute(True)
        '    Me.ddlroute.DataBind()
        '    objbranch.Dispose()
        'End Sub
        Sub Bindroute1(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid
            Me.ddlroute1.DataSource = objbranch.Get_BranchRoute1(True)
            Me.ddlroute1.DataBind()
            objbranch.Dispose()
        End Sub
        Sub Bindroutemon(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "1"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlmon.DataSource = objbranch.Get_BranchRoutemtwtfs(True)
            Me.ddlmon.DataBind()
            objbranch.Dispose()
        End Sub
        Sub Bindroutetue(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "2"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddltue.DataSource = objbranch.Get_BranchRoutemtwtfs(True)
            Me.ddltue.DataBind()
            objbranch.Dispose()
        End Sub
        Sub Bindroutewed(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "3"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlwed.DataSource = objbranch.Get_BranchRoutemtwtfs(True)
            Me.ddlwed.DataBind()
            objbranch.Dispose()
        End Sub
        Sub Bindroutethur(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "4"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlthur.DataSource = objbranch.Get_BranchRoutemtwtfs(True)
            Me.ddlthur.DataBind()
            objbranch.Dispose()
        End Sub
        Sub Bindroutefri(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "5"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlfri.DataSource = objbranch.Get_BranchRoutemtwtfs(True)
            Me.ddlfri.DataBind()
            objbranch.Dispose()
        End Sub
        Sub Bindroutesat(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "6"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = "where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlsat.DataSource = objbranch.Get_BranchRoutemtwtfs(True)
            Me.ddlsat.DataBind()
            objbranch.Dispose()
        End Sub
        Sub BindResZone(ByVal custid As Integer)
            Dim objrzone As New BASS.BrinksArya.BusinessLogicLayer.custresponsezone
            objrzone.OrderBy = " Order by responsezone"
            objrzone.WhereClause = " where customerid =" & custid
            ddlrzone.DataSource = objrzone.GetCustResponseZone(True)
            ddlrzone.DataBind()
            objrzone.Dispose()
        End Sub
        Sub BindSwitch()
            Dim objswt As New BASS.BrinksArya.BusinessLogicLayer.Network
            objswt.OrderBy = " Order by networkname"
            ddlnetwork.DataSource = objswt.Getnetwork(True)
            ddlnetwork.DataBind()
            Me.ddlnetwork.Items.FindByValue(21).Selected = True
            objswt.Dispose()
        End Sub

        Private Sub GetValues(ByVal Editflg As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.Stops
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim objClientCode As New ClientCode

            Try


                obj.WhereClause = " where t1.stopid = " & Request.QueryString("id")

                itm = obj.GetCitLocation(False)


                If itm(0).isCountingVerificationMandatory = 1 Then
                    Me.rdoCVYes.Checked = True
                Else
                    Me.rdoCVNo.Checked = True
                End If



                If Editflg = "TRANSFER" Then
                    ddlTransferFromBranch.ClearSelection()

                    If Not ddlTransferFromBranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                        ddlTransferFromBranch.Items.FindByValue(itm(0).branchid).Selected = True
                    End If
                    Me.txtstatusdate.Enabled = False
                Else
                    ddlbranchname.Enabled = False
                    Me.txtstatusdate.Enabled = True
                End If

                Dim strQuery As String = ""
                Dim dtState As New DataTable
                strQuery = "select isnull(GSTStateID,0) GSTStateID,isnull(StateID,0) StateID,isnull(CustomerStateId,0) CustomerStateId from t_Stop where stopid=" & Request.QueryString("id") & ""
                dtState = GetDatatable(strQuery)
                If dtState.Rows.Count > 0 Then
                    If dtState.Rows(0)("GSTStateID") > 0 Then
                        ddlGSTState.SelectedValue = dtState.Rows(0)("GSTStateID")
                    End If
                    If dtState.Rows(0)("CustomerStateId") > 0 Then
                        ddlCustomerState.SelectedValue = dtState.Rows(0)("CustomerStateId")
                    End If
                End If


                '---------------- Update on 21-Aug-2017---------------------

                If Not ddlbillingcust.Items.FindByValue(itm(0).billtocustomerid) Is Nothing Then
                    ddlbillingcust.Items.FindByValue(itm(0).billtocustomerid).Selected = True
                End If
                If Not ddlBurialAccount.Items.FindByValue(itm(0).BurialID) Is Nothing Then
                    ddlBurialAccount.Items.FindByValue(itm(0).BurialID).Selected = True
                End If

                If Not ddlBurialDepositType.Items.FindByValue(itm(0).Burialdeposittypeid) Is Nothing Then
                    ddlBurialDepositType.Items.FindByValue(itm(0).Burialdeposittypeid).Selected = True

                End If
                ddlbranchname.ClearSelection()
                If Not ddlbranchname.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranchname.Items.FindByValue(itm(0).branchid).Selected = True
                End If
                fillservicingbranchgst(itm(0).branchid)

                If Not ddlnetwork.Items.FindByValue(itm(0).networkid) Is Nothing Then
                    ddlnetwork.Items.FindByValue(itm(0).networkid).Selected = True
                End If
                Call BindCustomer(itm(0).branchid, itm(0).billtocustomerid)
                If Not ddlcitcustomer.Items.FindByValue(itm(0).customerid) Is Nothing Then
                    ddlcitcustomer.Items.FindByValue(itm(0).customerid).Selected = True
                End If
                Call BindInvoiceCustomer(itm(0).billtocustomerid)
                If Not ddlinvoicecustomer.Items.FindByValue(itm(0).invoicecustomerid) Is Nothing Then
                    ddlinvoicecustomer.Items.FindByValue(itm(0).invoicecustomerid).Selected = True
                End If
                Call bindatmlocation(itm(0).branchid)
                If Not Me.ddllocationname.Items.FindByValue(itm(0).locationid) Is Nothing Then
                    Me.ddllocationname.Items.FindByValue(itm(0).locationid).Selected = True
                End If
                Call bindatmlandmark(itm(0).branchid, itm(0).locationid)
                If Not Me.ddlloclandmark.Items.FindByValue(itm(0).landmarkid) Is Nothing Then
                    Me.ddlloclandmark.Items.FindByValue(itm(0).landmarkid).Selected = True
                End If

                ''' New Change Start as on 13-02-2009 for Atm Site Name

                Call BindAtmSiteName(itm(0).landmarkid)
                If Not Me.ddlSiteName.Items.FindByValue(itm(0).atmsitenameid) Is Nothing Then
                    Me.ddlSiteName.Items.FindByValue(itm(0).atmsitenameid).Selected = True
                End If

                ''' New Change End as on 13-02-2009 for Atm Site Name

                rbstoptype.Items.FindByValue(itm(0).stoptypeid).Selected = True
                Call bindsubstoptype(itm(0).stoptypeid)
                If itm(0).substoptypeid <> 0 Then
                    Me.rbsubstoptype.Items.FindByValue(itm(0).substoptypeid).Selected = True
                End If

                If itm(0).stoptypeid = 11 Then
                    Me.ddlsrgroup.Enabled = False
                    Me.ddlsrsubgrp.Enabled = False
                    Me.ddlservicetype.Enabled = False

                    'Me.trMBCBundelCount.Visible = False
                    'Me.ddlMBCRole.Visible = False
                    'Me.rvMBCRole.Visible = False
                    trMBCBundelCount.Visible = False
                    trMBCRole.Visible = False

                ElseIf itm(0).stoptypeid = 12 Then
                    'Me.trMBCBundelCount.Visible = True
                    'Me.ddlMBCRole.Visible = True
                    'Me.rvMBCRole.Visible = True
                    trMBCRole.Visible = True
                    trMBCBundelCount.Visible = True
                    Me.ddlsrgroup.Enabled = False
                    Me.ddlsrsubgrp.Enabled = False
                    Me.ddlservicetype.Enabled = False
                    Call bindMBCRole()
                    If Not Me.ddlMBCRole.Items.FindByValue(itm(0).MBCroleid) Is Nothing Then
                        Me.ddlMBCRole.Items.FindByValue(itm(0).MBCroleid).Selected = True
                    End If

                    If itm(0).isMBCBudelCountRequired = 1 Then
                        rboMBCBundelYES.Checked = True
                        rboMBCBundelNO.Checked = False
                    End If

                    If itm(0).isMBCBudelCountRequired = 0 Then
                        rboMBCBundelYES.Checked = False
                        rboMBCBundelNO.Checked = True
                    End If


                Else
                    'If Me.rbsubstoptype.SelectedItem.Text = "Remitance" Or Me.rbsubstoptype.SelectedItem.Text = "Home Banking" Then
                    If itm(0).substoptypeid = 2 Or itm(0).substoptypeid = 3 Then

                        Me.ddlsrgroup.Enabled = False

                        Me.ddlsrsubgrp.Enabled = False

                        Me.ddlservicetype.Enabled = False
                    Else
                        Me.ddlsrgroup.Enabled = True
                        Me.ddlsrsubgrp.Enabled = True
                        Me.ddlservicetype.Enabled = True
                    End If
                    Me.trMBCBundelCount.Visible = False
                    Me.trMBCRole.Visible = False

                End If

                Call bindservicegrp()
                If Not Me.ddlsrgroup.Items.FindByValue(itm(0).servicegroupid) Is Nothing Then
                    Me.ddlsrgroup.Items.FindByValue(itm(0).servicegroupid).Selected = True
                End If

                Call bindservicesubgrp(itm(0).servicegroupid)
                If Not Me.ddlsrsubgrp.Items.FindByValue(itm(0).servicesubgroupid) Is Nothing Then
                    Me.ddlsrsubgrp.Items.FindByValue(itm(0).servicesubgroupid).Selected = True
                End If

                Call bindservicetype(itm(0).servicegroupid, itm(0).servicesubgroupid)
                If Not Me.ddlservicetype.Items.FindByValue(itm(0).srvicetypeid) Is Nothing Then
                    Me.ddlservicetype.Items.FindByValue(itm(0).srvicetypeid).Selected = True
                End If

                If ddlservicetype.SelectedItem.Text = "CIT Delivery" Or ddlservicetype.SelectedItem.Text = "CIT Deposit" Or ddlservicetype.SelectedItem.Text = "CIT Pickup" Or ddlservicetype.SelectedItem.Text = "CIT Pickup / Delivery / Deposit" Or ddlservicetype.SelectedItem.Text = "Kiosk  Cash Pickup" Then

                    trOTP.Visible = True
                    trCountingVerification.Visible = True

                    If itm(0).isOTPSMSMandatory = "NA" Then
                        Me.rdoOTPNA.Checked = True
                    ElseIf itm(0).isOTPSMSMandatory = "YES" Then
                        Me.rdoOTPYes.Checked = True
                    Else
                        Me.rdoOTPNo.Checked = True
                    End If

                Else
                    trOTP.Visible = False
                    trCountingVerification.Visible = False

                End If

                'Call Bindroute(itm(0).branchid)
                'If Not Me.ddlroute.Items.FindByValue(itm(0).routeid) Is Nothing Then
                '    Me.ddlroute.Items.FindByValue(itm(0).routeid).Selected = True
                'End If


                Call BindResZone(itm(0).customerid)
                If Not Me.ddlrzone.Items.FindByValue(itm(0).responsezoneid) Is Nothing Then
                    Me.ddlrzone.Items.FindByValue(itm(0).responsezoneid).Selected = True
                End If
                If Not Me.ddlstatus.Items.FindByValue(itm(0).statusid) Is Nothing Then
                    Me.ddlstatus.Items.FindByValue(itm(0).statusid).Selected = True
                End If



                txtdistancekm.Text = itm(0).distencekm
                txtstopname.Text = itm(0).stopdesc
                txtcustomerid.Text = itm(0).customerunid
                txtstatusdate.Text = objcommon.getBritishFormatDate(itm(0).takeoverdate)
                Me.txtlocationid.Text = itm(0).stopname
                txtlocationaddr.Text = itm(0).locationaddres
                ddlcityname.Items.FindByValue(itm(0).cityid).Selected = True
                If Not ddlBillingStopType.Items.FindByValue(itm(0).billstopid) Is Nothing Then
                    Me.ddlBillingStopType.Items.FindByValue(itm(0).billstopid).Selected = True
                End If


                If itm(0).billtocustomerid = 4 Then
                    Dim dt As New DataTable()
                    Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
                    Dim con As New SqlConnection(connStr)
                    Dim sqlCmd As New SqlCommand("select id,CustomerType from Tbl_CustomerType where ID in (3,5,6)", con)
                    Dim sqlDa As New SqlDataAdapter()

                    sqlDa.SelectCommand = sqlCmd
                    sqlDa.Fill(dt)
                    If dt.Rows.Count > 0 Then
                        RadioBtnType.DataSource = dt
                        RadioBtnType.DataTextField = "CustomerType"
                        RadioBtnType.DataValueField = "ID"
                        RadioBtnType.DataBind()
                    End If
                    lblshopid.Visible = True

                    con.Close()

                Else
                    getData()
                    lblshopid.Visible = False
                End If

                textboxshopid.Text = itm(0).shopid



                If itm(0).customertypeid = Nothing Then
                    RadioBtnType.SelectedValue = 3
                Else
                    RadioBtnType.Items.FindByValue(itm(0).customertypeid).Selected = True
                End If
                'Added On 17-10-2018 Mrunmay 

                If itm(0).stoptypeid = 8 Then

                    trSafeNo.Visible = True
                    refddlSafeNo.Enabled = True

                Else

                    trSafeNo.Visible = False
                    refddlSafeNo.Enabled = False

                End If

                Dim Flag As String
                Dim Flg As String
                Dim safeid As String
                Flg = Request.QueryString("flg")
                If Flg = 1 Then
                    Flag = "ADD"
                    safeid = 0
                ElseIf Flg = 2 Or Flg = 4 Then
                    Flag = "EDIT"

                    If itm(0).SafeID = "--Select--" Then

                        itm(0).SafeID = "0"
                    End If

                    safeid = itm(0).SafeID

                End If

                Call BindSafeNo(itm(0).billtocustomerid, itm(0).customerid, itm(0).branchid, safeid, Flag)
                If Not Me.ddlSafeID.Items.FindByValue(itm(0).safeid) Is Nothing Then
                    Me.ddlSafeID.Items.FindByValue(itm(0).safeid).Selected = True
                End If

                'Added On 17-10-2018 Mrunmay 

                txtpincode.Text = itm(0).pincode
                txttelephone.Text = itm(0).phone
                txtmobileno.Text = itm(0).mobile
                txtremarks.Text = itm(0).remarks
                txtacno.Text = itm(0).accountno
                txthrcode.Text = itm(0).hierarchycode
                txtdealercode.Text = itm(0).dealercode
                txtaddnInfo1.Text = itm(0).additionalInfo1
                txtaddnInfo2.Text = itm(0).additionalInfo2
                txtaddnInfo3.Text = itm(0).additionalInfo3
                txtaddnInfo4.Text = itm(0).additionalInfo4
                txtaddnInfo5.Text = itm(0).additionalInfo5
                txtCashLimit.Text = itm(0).cashLimit
				txtCashLimit.Enabled = false
                Me.txtdepdivisioncode.Text = itm(0).depdivisioncode
                Me.txtcustsubcode.Text = itm(0).custsubcode
                Me.txtCustomerBranch.Text = itm(0).customerBranch
                txtarrangement.Text = itm(0).clientarrangement
                If (itm(0).merging = True) Then
                    rdbMergeYes.Checked = True
                Else
                    rdbMergeNo.Checked = True
                End If
                If (itm(0).citylimt = True) Then

                    rdbwithin.Checked = True
                Else
                    rdbbeyond.Checked = True
                End If
                'Added By Javed Zerdi on 28 Feb 2019
                If (itm(0).QrCodeEnable = True) Then
                    rdbyes.Checked = True
                    Me.rowQRCodeType.Visible = True

                    If (itm(0).QrCodeType = "Static") Then
                        Me.rdoStaticQRCode.Checked = True
                    ElseIf (itm(0).QrCodeType = "Dynamic") Then
                        Me.rdoDynamicQRCode.Checked = True
                    ElseIf (itm(0).QrCodeType = "NA") Then
                        Me.rdoNAQRCode.Checked = True
                    End If
                Else
                    Me.rowQRCodeType.Visible = False
                    rdbno.Checked = True
                End If
                ddlPlevel.SelectedValue = itm(0).PLevel
                txtdepositbank.Text = itm(0).DepositBank

                '---client code binding
                BindClientCode()
                BindClientCodeStop(itm(0).StopID)

                ' --added on 24/08/2016
                If ddlcitcustomer.SelectedItem.Value = "3707" Then
                    Label1.Text = "RMPL Sale Code"
                    Label2.Text = "RMPL Sale Sub Code"

                    Label3.Text = "RIL Load Code"
                    Label4.Text = "RIL Load Sub Code"
                Else
                    Label1.Text = "Additional Info 1"
                    Label2.Text = "Additional Info 2"

                    Label3.Text = "Additional Info 3"
                    Label4.Text = "Additional Info 4"
                End If
                If itm(0).billstopid = "1" Then
                    daynorow.Visible = True
                    routerow.Visible = True
                    Dim stid As Integer = itm(0).StopID
                    Dim brid As Integer = itm(0).branchid
                    Binddayrouteno(stid, brid)
                    ddlfrequencyType.SelectedValue = 1 ' updated by Mrunmay 22-Aug-2017
                    ddlfrequencyType.Enabled = False  'updated by Mrunmay 22-Aug-2017
                Else
                    daynorow.Visible = False
                    routerow.Visible = False
                    ddlfrequencyType.SelectedValue = 2 ' updated by Mrunmay 22-Aug-2017
                    ddlfrequencyType.Enabled = False  'updated by Mrunmay 22-Aug-2017
                End If

                If ddlbillingcust.SelectedItem.Text = "YES BANK" Then
                    CTR.Visible = True
                End If


                '---------------- Update on 21-Aug-2017---------------------
                Dim strQuery1 As String = ""
                Dim dt5 As New DataTable
                strQuery1 = "select t1.branchid,servicingbranchid,branchname from  T_ServicingBranchMapping t1 join V_Branch t2 on t1.branchid=t2.branchid where t2.branchid=" + (itm(0).branchid).ToString()
                '  strQuery1 = "select isnull(ServicingBranchID,0) ServicingBranchID,isnull(ServiceingBranchGSTStateID,0) ServiceingBranchGSTStateID from t_Stop where stopid=" & Request.QueryString("id") & ""
                dt5 = GetDatatable(strQuery1)
                If dt5.Rows.Count > 0 Then
                    If dt5.Rows(0)("servicingbranchid") > 0 Then
                        ddlservicingBranch.SelectedValue = dt5.Rows(0)("servicingbranchid")
                    End If
                    'If dt5.Rows(0)("ServiceingBranchGSTStateID") > 0 Then
                    '    ddlservicingbranchGSTState.SelectedValue = dt5.Rows(0)("ServiceingBranchGSTStateID")
                    'End If
                End If
                BindBranchafterlaod(dt5.Rows(0)("servicingbranchid"))

                If itm(0).MHA_nonMHA = "MHA" Then
                    Me.rdoMHA.Checked = True
                End If

                If itm(0).MHA_nonMHA = "NON MHA" Then
                    Me.rdoNONMHA.Checked = True
                End If

                If itm(0).MHA_nonMHA = "NA" Then
                    Me.rdoMHA_NA.Checked = True
                End If

                If itm(0).commodityType = "Cash" Then
                    Me.rdoCommodityCash.Checked = True
                End If

                If itm(0).commodityType = "Cheque" Then
                    Me.rdoCommodityCheque.Checked = True
                End If

                If itm(0).commodityType = "Cash/Cheque" Then
                    Me.rdoCommodityBoth.Checked = True
                End If

                If itm(0).commodityType = "Other" Then
                    Me.rdoCommodityOther.Checked = True
                End If

                If itm(0).billtocustomerid = 748 Then
                    If itm(0).stoptypeid = 2 Or itm(0).stoptypeid = 7 Then
                        If itm(0).substoptypeid = 1 Or itm(0).substoptypeid = 9 Then
                            If itm(0).srvicetypeid = 61 Then
                                Me.rfvDealerCode.Enabled = True
                                Me.spanDealCodeStar.Visible = True
                                Me.rfvcustomerBranch.Enabled = True
                                Me.spancustomerstar.Visible = True
                            Else
                                Me.rfvDealerCode.Enabled = False
                                Me.spanDealCodeStar.Visible = False
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            End If
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False
                End If


                If itm(0).billtocustomerid = 3 Or itm(0).billtocustomerid = 11 Then
                    If itm(0).stoptypeid = 2 Or itm(0).stoptypeid = 7 Then
                        If itm(0).substoptypeid = 1 Or itm(0).substoptypeid = 9 Then
                            If itm(0).srvicetypeid = 61 Then
                                Me.rfvDealerCode.Enabled = True
                                Me.spanDealCodeStar.Visible = True
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            Else
                                Me.rfvDealerCode.Enabled = False
                                Me.spanDealCodeStar.Visible = False
                                Me.rfvcustomerBranch.Enabled = False
                                Me.spancustomerstar.Visible = False
                            End If
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                    'Else
                    '    Me.rfvDealerCode.Enabled = False
                    '    Me.spanDealCodeStar.Visible = False
                    '    Me.rfvcustomerBranch.Enabled = False
                    '    Me.spancustomerstar.Visible = False
                End If

                If itm(0).billtocustomerid = 3 Then
                    Loosecashbtn.Visible = True
                    custLooseCashValidator.Visible = True
                    custLooseCashValidator.Enabled = True
                    If itm(0).loosecash = "1" Then
                        Me.Rbloosecashyes.Checked = True
                    End If
                    If itm(0).loosecash = "0" Then
                        Me.RbloosecashNo.Checked = True
                    End If

                End If


            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj = Nothing
                itm = Nothing
            End Try

        End Sub


        Private Sub BindClientCode()
            Dim objClientCode As New ClientCode

            objClientCode.BillToCustomerID = ddlbillingcust.SelectedValue
            objClientCode.CustomerID = ddlcitcustomer.SelectedValue
            Dim dtClientCode As DataTable = objClientCode.GetClientCodes().Tables(0)
            If dtClientCode.Rows.Count > 0 Then
                lstclientcode.DataSource = dtClientCode
                lstclientcode.DataTextField = "ClientCode"
                lstclientcode.DataValueField = "ClientCodeID"
                lstclientcode.DataBind()
            Else
                lblClientCode.Visible = False


            End If


        End Sub
        Private Sub Binddayrouteno(ByVal stid As Integer, ByVal brid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.Stops
            obj.branchid = brid
            obj.stopid = stid
            Dim dtstoproute As DataTable = obj.Getroutestop().Tables(0)
            If dtstoproute.Rows.Count > 0 Then
                For Each dr As DataRow In dtstoproute.Rows

                    Dim dayno As Integer = dr("dayno")
                    Dim routeid As String = dr("routeid")
                    Dim routeno As String = dr("routeno")
                    If dayno = 1 Then
                        Dim dtstoproutemon As DataSet = obj.Getroutemon(brid, stid, dayno, routeid)
                        ddlmon.DataSource = dtstoproutemon.Tables(0)
                        ddlmon.DataTextField = "routeno"
                        ddlmon.DataValueField = "routeid"
                        ddlmon.DataBind()
                        ddlmon.Width = 80
                        If Request.QueryString("flg") = "2" Then
                            ddlmon.Enabled = False
                        ElseIf Request.QueryString("flg") = "4" Then
                            ddlmon.Enabled = True
                        End If
                    End If
                    If dayno = 2 Then
                        Dim dtstoproutethu As DataSet = obj.Getroutemon(brid, stid, dayno, routeid)
                        ddltue.DataSource = dtstoproutethu
                        ddltue.DataTextField = "routeno"
                        ddltue.DataValueField = "routeid"
                        ddltue.DataBind()
                        ddltue.Width = 80
                        If Request.QueryString("flg") = "2" Then
                            ddltue.Enabled = False
                        ElseIf Request.QueryString("flg") = "4" Then
                            ddltue.Enabled = True
                        End If
                    End If
                    If dayno = 3 Then
                        Dim dtstoproutewed As DataSet = obj.Getroutemon(brid, stid, dayno, routeid)
                        ddlwed.DataSource = dtstoproutewed
                        ddlwed.DataTextField = "routeno"
                        ddlwed.DataValueField = "routeid"
                        ddlwed.DataBind()
                        ddlwed.Width = 80
                        If Request.QueryString("flg") = "2" Then
                            ddlwed.Enabled = False
                        ElseIf Request.QueryString("flg") = "4" Then
                            ddlwed.Enabled = True
                        End If
                    End If
                    If dayno = 4 Then
                        Dim dtstoproutethur As DataSet = obj.Getroutemon(brid, stid, dayno, routeid)
                        ddlthur.DataSource = dtstoproutethur
                        ddlthur.DataTextField = "routeno"
                        ddlthur.DataValueField = "routeid"
                        ddlthur.Width = 80
                        ddlthur.DataBind()
                        If Request.QueryString("flg") = "2" Then
                            ddlthur.Enabled = False
                        ElseIf Request.QueryString("flg") = "4" Then
                            ddlthur.Enabled = True
                        End If
                    End If
                    If dayno = 5 Then
                        Dim dtstoproutefri As DataSet = obj.Getroutemon(brid, stid, dayno, routeid)
                        ddlfri.DataSource = dtstoproutefri
                        ddlfri.DataTextField = "routeno"
                        ddlfri.DataValueField = "routeid"
                        ddlfri.DataBind()
                        ddlfri.Width = 80
                        If Request.QueryString("flg") = "2" Then
                            ddlfri.Enabled = False
                        ElseIf Request.QueryString("flg") = "4" Then
                            ddlfri.Enabled = True
                        End If
                    End If
                    If dayno = 6 Then
                        Dim dtstoproutesat As DataSet = obj.Getroutemon(brid, stid, dayno, routeid)
                        ddlsat.DataSource = dtstoproutesat
                        ddlsat.DataTextField = "routeno"
                        ddlsat.DataValueField = "routeid"
                        ddlsat.Width = 80
                        ddlsat.DataBind()
                        If Request.QueryString("flg") = "2" Then
                            ddlsat.Enabled = False
                        ElseIf Request.QueryString("flg") = "4" Then
                            ddlsat.Enabled = True
                        End If
                    End If
                    ddlroute1.Enabled = False
                Next

            Else
                lblClientCode.Visible = False
            End If


        End Sub


        Private Sub BindClientCodeStop(ByVal StopID As Integer)
            Dim objClientCode As New ClientCode

            objClientCode.StopID = StopID
            Dim dtStopClientCode As DataTable = objClientCode.GetClientCodesByStop().Tables(0)
            If dtStopClientCode.Rows.Count > 0 Then
                For Each dr As DataRow In dtStopClientCode.Rows
                    For Each item As ListItem In lstclientcode.Items
                        If item.Value = dr("ClientCodeID") Then
                            item.Selected = True
                        End If
                    Next
                Next
            End If
        End Sub

        Private Sub bindcity()
            Dim strQuery As New StringBuilder
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
            ObjCommon.Dispose()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            ' Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

            SubmitValue(False)
        End Sub

        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Dim takeoverdate As String
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common




            Dim path As String = ""
            Dim filename As String = ""
            Dim stopTypeVal As String = ""
            Dim ifExist As Boolean = False
            Dim stopType As String = ddlBillingStopType.SelectedItem.Text
            'Dim StopType As String = ""
            Dim ruleID_list As New List(Of String)()
            Dim serviceTypeddl As String = ddlservicetype.SelectedItem.Value
            Dim strServiceType As String() = stopServicetypeid.Split(","c)
            Dim serviceType As Boolean = strServiceType.Contains(serviceTypeddl)
            'If serviceType = True Then
            lblBillingRule.Text = String.Empty
            Dim dtStop As DataTable = CType(ViewState("BillingChargeType"), DataTable)
            If serviceType = False Then
                dtStop.Rows.Clear()
                dtStop.AcceptChanges()
                GridView1.DataSource = DirectCast(ViewState("BillingChargeType"), DataTable)
                GridView1.DataBind()
            End If
            'End If



            If dtStop.Rows.Count = 0 And serviceType = True Then
                stopTypeVal = "Billing Rule can't be empty for this service type - " + ddlservicetype.SelectedItem.Text
                ifExist = True
            Else
                For Each dr As DataRow In dtStop.Rows
                    Dim ruleID As String = dr("ID").ToString()
                    ruleID_list.Add(ruleID)
                    If stopType = "Beat" Then
                        If dr("ruletype").ToString() = "Oncall" Then
                            ifExist = True
                            stopTypeVal = "Please delete Oncall Type from Billing Rule"
                        End If

                    ElseIf stopType = "Oncall" Then
                        'ifExist = True
                        If dr("ruletype").ToString() = "Beat" Then
                            ifExist = True
                            stopTypeVal = "Please delete Beat Type from Billing Rule"
                        End If
                    End If
                Next
            End If

            Dim ruleids As String = String.Join(",", ruleID_list)

            '-------------------------------------------
            'If (ddlbillingcust.SelectedValue = "748" Or ddlbillingcust.SelectedValue = "3" Or ddlbillingcust.SelectedValue = "11") Then
            '    If ddlservicetype.SelectedItem.Text = "CIT Pickup" Then

            '        Dim message As String = "Please enter Dealer Code "
            '        Dim sb As New System.Text.StringBuilder()
            '        sb.Append("<script type = 'text/javascript'>")
            '        sb.Append("window.onload=function(){")
            '        sb.Append("alert('")
            '        sb.Append(message)
            '        sb.Append("')};")
            '        sb.Append("</script>")
            '        ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())

            '        Return
            '    End If

            'End If

            If 1 = 1 Then 'If Not ifExist Then


                Try

                    If (ddlservicetype.SelectedValue = "61" Or ddlservicetype.SelectedValue = "62") And (ddlbillingcust.SelectedValue <> "14" And
                                                                                                         ddlbillingcust.SelectedValue <> "217" And
                                                                                                         ddlbillingcust.SelectedValue <> "224" And
                                                                                                         ddlbillingcust.SelectedValue <> "322" And
                                                                                                         ddlbillingcust.SelectedValue <> "323" And
                                                                                                         ddlbillingcust.SelectedValue <> "328" And
                                                                                                         ddlbillingcust.SelectedValue <> "496" And
                                                                                                         ddlbillingcust.SelectedValue <> "773") Then


                        rvinvoicecustomer.Enabled = True

                        '' Update on 17-10-2017 --- Mrunmay

                        If Request.QueryString("flg") = 1 Then  '' mendatory only when new stop added.

                            If fuUploadSLA.HasFile = False Then
                                ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), UniqueID,
                                "javascript:alert('The LOI Document is Compulsary,Please Upload the LOI.')", True)
                                Return
                            End If

                        End If

                        '' Update on 17-10-2017 --- Mrunmay
                    Else
                        rvinvoicecustomer.Enabled = False
                    End If
                    Dim fileExt As String
                    If fuUploadSLA.HasFile Then

                        '' Update on 17-10-2017 --- Mrunmay
                        fileExt = System.IO.Path.GetExtension(fuUploadSLA.FileName)

                        If fileExt = ".PNG" Or fileExt = ".png" Or fileExt = ".pdf" Or fileExt = ".PDF" Or fileExt = ".word" Or fileExt = ".WORD" Or fileExt = ".xlsx" Or fileExt = ".XLSX" Or fileExt = ".msg" Or fileExt = ".MSG" Then

                            filename = System.IO.Path.GetFileName(fuUploadSLA.PostedFile.FileName)
                            path = ConfigurationManager.AppSettings("SLAPath")
                            Dim filesize As Integer
                            filesize = (fuUploadSLA.PostedFile.ContentLength / 1024)

                            If filesize < 2000 Then
                                Dim FilePath As String = ""

                                If Not Directory.Exists(path) Then
                                    Directory.CreateDirectory(path)
                                    FilePath = path + "//"
                                Else
                                    FilePath = path + "//"
                                End If
                                Dim FullPath As String = String.Format("{0}\{1}", path, filename)
                                Dim file As HttpPostedFile = fuUploadSLA.PostedFile

                                file.SaveAs(FullPath)
                            Else
                                ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), UniqueID,
                   "javascript:alert('File size exceeds the maximum limit. Please use file size not greater than 2MB.')", True)
                                Return
                            End If

                        Else

                            ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), UniqueID,
                 "javascript:alert('Please Select only .PNG,.PDF,.WORD and .XLSX files')", True)
                            Return

                        End If

                    End If


                    If Request.QueryString("flg") = 4 Then
                        If Me.ddlTransferFromBranch.SelectedItem.Value = Me.ddlbranchname.SelectedItem.Value Then
                            ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), UniqueID,
                            "javascript:alert('Transfer from Branch & Transfer to Branch cannot be same.')", True)
                            Return
                        End If
                    End If

                    btnapplyroute.Enabled = True

                    If Page.IsValid = True Then

                        Objcit.Loi_name = filename
                        Objcit.Loi_path = path

                        Objcit.stopid = Request.QueryString("id")

                        '06112015

                        Objcit.Burialdeposittypeid = ddlBurialDepositType.SelectedValue
                        Objcit.BurialID = ddlBurialAccount.SelectedValue
                        Objcit.CustomerType = RadioBtnType.SelectedItem.Value
                        Objcit.ShopID = If(String.IsNullOrWhiteSpace(textboxshopid.Text), "NA", textboxshopid.Text.Trim())

                        '--end 06112015

                        Objcit.branchid = ddlbranchname.SelectedItem.Value

                        If Request.QueryString("flg") = 4 Then
                            Objcit.TransferFromBranchID = ddlTransferFromBranch.SelectedItem.Value
                            Objcit.TransferToBranchID = ddlbranchname.SelectedItem.Value
                            Objcit.SaveType = "TRANSFER"
                        ElseIf Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            Objcit.TransferFromBranchID = 0
                            Objcit.TransferToBranchID = 0
                            Objcit.SaveType = "ADD"

                        ElseIf Request.QueryString("flg") = 2 Then
                            Objcit.TransferFromBranchID = 0
                            Objcit.TransferToBranchID = 0
                            Objcit.SaveType = "EDIT"
                        End If




                        Objcit.billtocustomerid = ddlbillingcust.SelectedItem.Value
                        '  If ddlbillingcust.SelectedValue = 170 Then
                        '   If DSBRadioBtn.Checked = True Then
                        '  CustomerType = 1
                        'Else
                        '  CustomerType = 2
                        '  End If
                        'End If
                        'Objcit.CustomerType = CustomerType
                        Objcit.invoicecustomerid = ddlinvoicecustomer.SelectedItem.Value
                        Objcit.customerid = ddlcitcustomer.SelectedItem.Value
                        'Objcit.routeid = Me.ddlroute.SelectedValue
                        Objcit.routeid = 0
                        Objcit.distencekm = txtdistancekm.Text

                        'Objcit.stopname = Me.txtlocationid.Text

                        Objcit.stopdesc = Me.txtstopname.Text
                        Objcit.locationaddres = txtlocationaddr.Text

                        ' New Change Start as on 13-02-2009 for Atm Site Name

                        Objcit.AtmSiteName = Me.ddlSiteName.SelectedItem.Text
                        Objcit.AtmSiteNameId = Me.ddlSiteName.SelectedItem.Value

                        'New Change End as on 13-02-2009 for Atm Site Name

                        Objcit.landmarkid = Me.ddlloclandmark.SelectedValue
                        Objcit.cityid = ddlcityname.SelectedValue.ToString
                        Objcit.srvicetypeid = Me.ddlservicetype.SelectedValue
                        If txtarrangement.Text = "" Then
                            Objcit.clientarrangement = 0
                        Else
                            Objcit.clientarrangement = Convert.ToInt32(txtarrangement.Text)
                        End If

                        If apstatus = True Then
                            Objcit.statusid = 46
                        Else
							if Request.QueryString("flg") = 2 then
								Objcit.statusid = 100							
							else
								Objcit.statusid = Me.ddlstatus.SelectedValue							
							end if
                        End If


                        Objcit.pincode = txtpincode.Text
                        Objcit.phone = txttelephone.Text
                        Objcit.mobile = txtmobileno.Text
                        Objcit.stoptypeid = rbstoptype.SelectedItem.Value
                        If lstclientcode.SelectedValue <> "" Then
                            Objcit.customerunid = txtcustomerid.Text
                        Else
                            Objcit.customerunid = ""
                        End If


                        Objcit.takeoverdate = objcommon.GetUSFormatDate(txtstatusdate.Text)
                        Objcit.accountno = txtacno.Text.Trim
                        Objcit.hierarchycode = txthrcode.Text.Trim
                        Objcit.dealercode = txtdealercode.Text.Trim
                        Objcit.responsezoneid = ddlrzone.SelectedItem.Value
                        Objcit.networkid = ddlnetwork.SelectedItem.Value
                        Objcit.remarks = txtremarks.Text
                        Objcit.AddedBy = Session("UserId")
                        Objcit.ModifiedBy = Session("UserId")
                        Objcit.CustSubCode = Me.txtcustsubcode.Text
                        Objcit.billstopid = ddlBillingStopType.SelectedItem.Value
                        Objcit.customerBranch = txtCustomerBranch.Text
                        Objcit.additionalInfo1 = txtaddnInfo1.Text
                        Objcit.additionalInfo2 = txtaddnInfo2.Text
                        Objcit.additionalInfo3 = txtaddnInfo3.Text
                        Objcit.additionalInfo4 = txtaddnInfo4.Text
                        Objcit.additionalInfo5 = txtaddnInfo5.Text
                        Objcit.cashLimit = Convert.ToInt32(txtCashLimit.Text)
                        Objcit.DepDivisionCode = Me.txtdepdivisioncode.Text


                        Objcit.ClientCodes = GetSelectedClientCode()

                        Objcit.PickupLocationCode = txtPickupLocationCode.Text
                        Objcit.EnrichmentCode1 = Me.txtEnrichmentCode1.Text
                        Objcit.EnrichmentCode2 = Me.txtEnrichmentCode2.Text
                        Objcit.EnrichmentCode3 = Me.txtEnrichmentCode3.Text

                        'Objcit.stateid = ddlstate.SelectedItem.Value
                        Objcit.GSTStateid = ddlGSTState.SelectedItem.Value
                        Objcit.CustomerStateId = ddlCustomerState.SelectedItem.Value

                        Objcit.ServicingBranchId = ddlservicingBranch.SelectedItem.Value
                        Objcit.ServicingBranchGSTStateId = ddlservicingbranchGSTState.SelectedItem.Value

                        If (rdbMergeYes.Checked = True) Then
                            Objcit.Merging = True
                        Else
                            Objcit.Merging = False
                        End If
                        If (rdbwithin.Checked = True) Then
                            Objcit.Citylimt = True
                        ElseIf (rdbbeyond.Checked = True) Then
                            Objcit.Citylimt = False
                        End If

                        If (rdbyes.Checked = True) Then
                            Objcit.QrCodeEnable = True
                            If rdoDynamicQRCode.Checked = True Then
                                Objcit.QRCodeType = "Dynamic"
                            ElseIf rdoStaticQRCode.Checked = True Then
                                Objcit.QRCodeType = "Static"
                            ElseIf rdoNAQRCode.Checked = True Then
                                Objcit.QRCodeType = "NA"
                            End If
                        ElseIf (rdbno.Checked = True) Then
                            Objcit.QrCodeEnable = False
                            Objcit.QRCodeType = ""
                        End If

                        lblmessage.Text = ""

                        takeoverdate = objcommon.GetUSFormatDate(txtstatusdate.Text)
                        Objcit.pLevel = ddlPlevel.SelectedValue
                        Objcit.DepositBank = txtdepositbank.Text

                        Objcit.SafeID = ddlSafeID.SelectedValue  'Added On 17-10-2018 Mrunmay

                        If rbstoptype.SelectedItem.Text = "CDM" Then
                            If ddlSafeID.SelectedItem.Text.Trim = "" Then
                                lblRMsg.Text = "Please select safe no"
                                Exit Sub
                            End If
                        End If

                        If rbstoptype.SelectedItem.Text = "CDM" Then
                            Try
                                If ddlSafeID.SelectedValue <> "" Then

                                    Dim safeNo As String() = ddlSafeID.SelectedItem.Text.Split("-")
                                    Objcit.SafeNo = safeNo(0).Trim
                                End If
                            Catch ex As Exception

                            End Try
                        End If

                        ' If (ddlmon.SelectedValue <> "0" And ddltue.SelectedValue <> "0" And ddlwed.SelectedValue <> "0" And ddlthur.SelectedValue <> "0" And ddlfri.SelectedValue <> "0") Then
                        'Dim ds As dataset
                        'Dim datatable1 As datatable
                        If ddlBillingStopType.SelectedItem.Value = 1 Then

                            datatable1.Columns.Add("routeid")
                            datatable1.Columns.Add("dayno")
                            Objcit.objDatatable = datatable1

                            'datatable1.Columns.Add("routeid") ' Type.GetType("System.int"
                            'datatable1.Columns.Add("dayno") ', Type.GetType("System.int")
                            'datatable1.Columns.Add(New DataColumn("dayno"))
                            ' datatable1.Columns.Add(New DataColumn("Routeid"))

                            If (ddlmon.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlmon.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 1
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddltue.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddltue.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 2
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlwed.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlwed.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 3
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlthur.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlthur.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 4
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlfri.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlfri.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 5
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlsat.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlsat.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 6
                                datatable1.Rows.Add(dr)
                            End If
                            Objcit.objDatatable = datatable1
                        Else

                            'datatable1.Columns.Add("routeid")
                            'datatable1.Columns.Add("dayno")
                            'Objcit.objDatatable = datatable1
                        End If

                        ' ------------------ Update on 21-Aug-2017  --addeed frequency  for oncall stops End -------------------

                        If ddlBillingStopType.SelectedItem.Value = 2 And Me.rbstoptype.SelectedItem.Value <> 11 And Me.rbstoptype.SelectedItem.Value <> 12 Then

                            datatable1.Columns.Add("routeid")
                            datatable1.Columns.Add("dayno")
                            Objcit.objDatatable = datatable1

                            If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Or Request.QueryString("flg") = 4 Then
                                If ddlBillingStopType.SelectedItem.Text = "Oncall" Then
                                    If ddlfrequencyType.SelectedItem.Text = "Daily" Then
                                        If ddlmon.SelectedItem.Text = "--Select--" Then
                                            lblRMsg.Text = "Please select route for Monday"
                                            Exit Sub
                                        End If
                                        If ddltue.SelectedItem.Text = "--Select--" Then
                                            lblRMsg.Text = "Please select route for Tuesday"
                                            Exit Sub
                                        End If
                                        If ddlwed.SelectedItem.Text = "--Select--" Then
                                            lblRMsg.Text = "Please select route for Wednesday"
                                            Exit Sub
                                        End If
                                        If ddlthur.SelectedItem.Text = "--Select--" Then
                                            lblRMsg.Text = "Please select route for Thursday"
                                            Exit Sub
                                        End If
                                        If ddlfri.SelectedItem.Text = "--Select--" Then
                                            lblRMsg.Text = "Please select route for Friday"
                                            Exit Sub
                                        End If
                                        If ddlsat.SelectedItem.Text = "--Select--" Then
                                            lblRMsg.Text = "Please select route for Saturday"
                                            Exit Sub
                                        End If

                                        'ElseIf ddlfrequencyType.SelectedItem.Text = "Weekly" Then
                                        '   If ddlmon.SelectedItem.Text = "--Select--" And ddltue.SelectedItem.Text = "--Select--" And 'ddlwed.SelectedItem.Text = "--Select--" And ddlthur.SelectedItem.Text = "--Select--" And 'ddlfri.SelectedItem.Text = "--Select--" And ddlsat.SelectedItem.Text = "--Select--" Then
                                        '       lblRMsg.Text = "Please select atleast one route"
                                        '       Exit Sub
                                        '  End If
                                    End If
                                End If
                            End If


                            'datatable1.Columns.Add("routeid")
                            'datatable1.Columns.Add("dayno")

                            If (ddlmon.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlmon.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 1
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddltue.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddltue.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 2
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlwed.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlwed.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 3
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlthur.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlthur.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 4
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlfri.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlfri.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 5
                                datatable1.Rows.Add(dr)
                            End If
                            If (ddlsat.SelectedValue <> "0") Then
                                dr = datatable1.NewRow()
                                routeid = ddlsat.SelectedValue

                                dr("Routeid") = routeid
                                dr("dayno") = 6
                                datatable1.Rows.Add(dr)
                            End If
                            Objcit.objDatatable = datatable1
                        Else

                            If ddlBillingStopType.SelectedItem.Value <> 1 Then
                                datatable1.Columns.Add("routeid")
                                datatable1.Columns.Add("dayno")
                                Objcit.objDatatable = datatable1
                            End If
                        End If

                        ' ------------------ Update on 21-Aug-2017  --addeed frequency  for oncall stops End -------------------

                        If Session("UserId") = 2910 Then
                            If txtPickupLocationCode.Text = "" Then

                                Dim message As String = "Plese enter pickup location point "
                                Dim sb As New System.Text.StringBuilder()
                                sb.Append("<script type = 'text/javascript'>")
                                sb.Append("window.onload=function(){")
                                sb.Append("alert('")
                                sb.Append(message)
                                sb.Append("')};")
                                sb.Append("</script>")
                                ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", sb.ToString())

                                Return
                            End If

                        End If


                        If ddlservicetype.SelectedItem.Text = "CIT Delivery" Or ddlservicetype.SelectedItem.Text = "CIT Deposit" Or ddlservicetype.SelectedItem.Text = "CIT Pickup" Or ddlservicetype.SelectedItem.Text = "CIT Pickup / Delivery / Deposit" Or ddlservicetype.SelectedItem.Text = "Kiosk  Cash Pickup" Then

                            If Me.rdoOTPNA.Checked = True Then
                                Objcit.isOTPSMSMandatory = "NA"
                            End If

                            If Me.rdoOTPYes.Checked = True Then
                                Objcit.isOTPSMSMandatory = "YES"
                            End If

                            If Me.rdoOTPNo.Checked = True Then
                                Objcit.isOTPSMSMandatory = "NO"
                            End If

                            If rdoCVYes.Checked = True Then
                                Objcit.isCountingVerificationMandatory = 1
                            End If

                            If rdoCVNo.Checked = True Then
                                Objcit.isCountingVerificationMandatory = 0
                            End If
                        Else
                            Objcit.isOTPSMSMandatory = "NA"
                            Objcit.isCountingVerificationMandatory = 0
                        End If

                        If rbstoptype.SelectedItem.Value = 12 Then 'MBC

                            Objcit.MBCRoleid = Me.ddlMBCRole.SelectedItem.Value

                            If Me.rboMBCBundelYES.Checked = True And Me.rboMBCBundelNO.Checked = False Then
                                Objcit.isMBCBudelCountRequired = 1
                            End If

                            If Me.rboMBCBundelYES.Checked = False And Me.rboMBCBundelNO.Checked = True Then
                                Objcit.isMBCBudelCountRequired = 0
                            End If
                        Else
                            Objcit.MBCRoleid = 0
                            Objcit.isMBCBudelCountRequired = 0
                        End If

                        Objcit.SubStopTypeID = Me.rbsubstoptype.SelectedItem.Value

                        If rdoMHA.Checked = True Then
                            Objcit.MHA_NONMHA = "MHA"
                        End If
                        If rdoNONMHA.Checked = True Then
                            Objcit.MHA_NONMHA = "NON MHA"
                        End If
                        If Me.rdoMHA_NA.Checked = True Then
                            Objcit.MHA_NONMHA = "NA"
                        End If

                        If Me.rdoCommodityCash.Checked = True Then
                            Objcit.CommodityType = "Cash"
                        End If
                        If Me.rdoCommodityCheque.Checked = True Then
                            Objcit.CommodityType = "Cheque"
                        End If
                        If Me.rdoCommodityBoth.Checked = True Then
                            Objcit.CommodityType = "Cash/Cheque"
                        End If
                        If Me.rdoCommodityOther.Checked = True Then
                            Objcit.CommodityType = "Other"
                        End If


                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            If ddlBillingStopType.SelectedItem.Text = "Beat" And Me.rbstoptype.SelectedItem.Value <> 11 And Me.rbstoptype.SelectedItem.Value <> 12 Then
                                If ddlmon.SelectedItem.Text = "--Select--" Then
                                    lblRMsg.Text = "Please select route for Monday"
                                    Exit Sub
                                End If
                                If ddltue.SelectedItem.Text = "--Select--" Then
                                    lblRMsg.Text = "Please select route for Tuesday"
                                    Exit Sub
                                End If
                                If ddlwed.SelectedItem.Text = "--Select--" Then
                                    lblRMsg.Text = "Please select route for Wednesday"
                                    Exit Sub
                                End If
                                If ddlthur.SelectedItem.Text = "--Select--" Then
                                    lblRMsg.Text = "Please select route for Thursday"
                                    Exit Sub
                                End If
                                If ddlfri.SelectedItem.Text = "--Select--" Then
                                    lblRMsg.Text = "Please select route for Friday"
                                    Exit Sub
                                End If
                                If ddlsat.SelectedItem.Text = "--Select--" Then
                                    lblRMsg.Text = "Please select route for Saturday"
                                    Exit Sub
                                End If

                            End If



                            If ddlbillingcust.SelectedItem.Value = "3" Then
                                If Rbloosecashyes.Checked Then
                                    Objcit.loosecash = "1"
                                ElseIf RbloosecashNo.Checked Then
                                    Objcit.loosecash = "0"
                                End If
                            Else
                                Objcit.loosecash = "NA"
                            End If





                            dVal = Objcit.Save()


                            If dVal >= 0 Then

                                ''rule- stopid - dVal

                                Dim ruleRetStatus As String = SubmitStopRule(ruleids, dVal.ToString())
                                If ruleRetStatus = "retSuccess" Then
                                    'ruleRetStatus = retMessage
                                    lblmessage.Text = REC_ADDED
                                Else
                                    lblmessage.Text = ruleRetStatus.ToString()
                                End If


                                'lblmessage.Text = REC_ADDED
                                lblstopnamemsg.Text = "Stop Name :- " & Objcit.NewStopName
                                objcommon.UpdateStopForXml()
                                If apstatus = False Then
                                    body = "Dear Team, <br/><br/> " & Environment.NewLine & " " & "Please be informed that the " & Objcit.NewStopName & " stop  has been  Added in Route,If you want approve/Reject please click bellow.  <br/><br/>" & Environment.NewLine & "<a href=""http://103.13.98.87/BASS/management/cit/STOPS/SingleStopApprove.aspx?statusid=" & Me.ddlstatus.SelectedValue & "&takeoverdate=" & takeoverdate & "&newstopname=" & Objcit.NewStopName & "&userid=" & Session("UserId") & """> click here </a>" & Environment.NewLine & "<br/><br/> Note : This is an auto generated mail. please DO NOT reply to this E-mail. <br/><br/>" & Environment.NewLine & "Regards, <br/>" & Environment.NewLine & "Team <br/>" & Environment.NewLine & "Brinks India Pvt Ltd """
                                    Subject = "New Stop Added In Route (Stop Name is:" & Objcit.NewStopName & ")"
                                    Emailsending()
                                End If


                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 4 Then
                            dVal = Objcit.Edit()
                            If dVal >= 0 Then
                                Dim ruleRetStatus As String = SubmitStopRule(ruleids, dVal)
                                If ruleRetStatus = "retSuccess" Then
                                    'ruleRetStatus = retMessage
                                    lblmessage.Text = REC_ADDED
                                Else
                                    lblmessage.Text = ruleRetStatus.ToString()
                                End If
                                'rule
                                If Request.QueryString("flg") = 2 Then
                                    lblmessage.Text = REC_ADDED
                                Else
                                    lblmessage.Text = "<b><i><font color=black size=2>Stop transfer successfully</i></b>"
                                End If
                                lblstopnamemsg.Text = "Stop Name :- " & Objcit.NewStopName
                                objcommon.UpdateStopForXml()
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        End If
                    End If
                    lblRMsg.Text = ""
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    If dVal >= 0 Then
                        If VReturn = True Then
                            If Request.QueryString("flg") = 3 Then
                                Server.Transfer(str1)
                            Else
                                Server.Transfer("stops.aspx")
                            End If
                        End If
                    End If
                    Objcit.Dispose()
                End Try
            Else
                'ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert(" + stopTypeVal + ");", True)
                lblBillingRule.Text = stopTypeVal
                ClientScript.RegisterClientScriptBlock(Me.GetType(), "alert", stopTypeVal.ToString())
            End If
        End Sub

        Public Function SubmitStopRule(ruleids As String, stopid As String) As String   'Added on Sep 2021
            'Dim stopid As String = Request.QueryString("id")
            Dim billtocustomerid As Integer
            Dim ruleRetStatus As String = ""
            billtocustomerid = ddlbillingcust.SelectedItem.Value
            Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("CITBILLING_InsertStopRule", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@stopid", stopid)
            cmd.Parameters.AddWithValue("@billtocustomerid", billtocustomerid)
            cmd.Parameters.AddWithValue("@customerid", ddlbillingcust.SelectedValue)
            cmd.Parameters.AddWithValue("@ruleids", ruleids)
            cmd.Parameters.AddWithValue("@addedby", Session("UserId"))

            Dim retStatus1 As SqlParameter = New SqlParameter("@retStatus", SqlDbType.VarChar, 50)
            retStatus1.Direction = ParameterDirection.Output
            cmd.Parameters.Add(retStatus1)

            Dim retMessage1 As SqlParameter = New SqlParameter("@retMessage", SqlDbType.VarChar, 1000)
            retMessage1.Direction = ParameterDirection.Output
            cmd.Parameters.Add(retMessage1)

            Try
                con.Open()
                cmd.ExecuteNonQuery()
                Dim retStatus As String = cmd.Parameters("@retStatus").Value
                Dim retMessage As String = cmd.Parameters("@retMessage").Value
                If retStatus = "Failed" Then
                    ruleRetStatus = retMessage
                Else
                    ruleRetStatus = "retSuccess"
                End If
                '    con.Open()
                '    da.Fill(ds)
                '    ddlBillingRule.DataSource = ds.Tables(0)
                '    ddlBillingRule.DataBind()
                '    ddlBillingRule.Items.Insert(0, "Select")
                con.Close()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
            Return ruleRetStatus
        End Function

        Public Sub ddlbranchname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranchname.SelectedIndexChanged
            Try
                Call BindCustomer(ddlbranchname.SelectedItem.Value, ddlbillingcust.SelectedItem.Value)
                Call bindatmlocation(ddlbranchname.SelectedItem.Value)
                Call bindatmlandmark(Me.ddlbranchname.SelectedItem.Value, Me.ddllocationname.SelectedItem.Value)
                'Call Bindroute(ddlbranchname.SelectedValue)
                Call Bindroute1(ddlbranchname.SelectedValue)
                Call Bindroutemon(ddlbranchname.SelectedValue)
                Call Bindroutetue(ddlbranchname.SelectedValue)
                Call Bindroutewed(ddlbranchname.SelectedValue)
                Call Bindroutethur(ddlbranchname.SelectedValue)
                Call Bindroutefri(ddlbranchname.SelectedValue)
                Call Bindroutesat(ddlbranchname.SelectedValue)

                Dim dt As New DataTable
                Dim strQuery As String = "select t1.branchid,servicingbranchid,branchname from  T_ServicingBranchMapping t1 join V_Branch t2 on t1.branchid=t2.branchid where t2.branchid= " & ddlbranchname.SelectedItem.Value & ""

                dt = GetDatatable(strQuery)
                Dim brnchid As String
                brnchid = Convert.ToString(dt.Rows(0)("ServicingBranchID"))

                If dt.Rows.Count > 0 Then
                    ddlservicingBranch.SelectedValue = brnchid
                Else
                    ddlservicingBranch.SelectedIndex = 0
                End If

                ' If Not ddlservicingBranch.SelectedValue = "" Then

                ' fillservicingbranchgst(ddlservicingBranch.SelectedItem.Value)

                fillservicingbranchgst(brnchid)

                '  End If

                Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops    ' Added on 17-10-2018 Mrunmay
                Dim Flag As String
                Dim Flg As String
                Dim safeid As String
                Flg = Request.QueryString("flg")
                If Flg = 1 Then
                    Flag = "ADD"
                    safeid = 0
                ElseIf Flg = 2 Or Flg = 4 Then
                    Flag = "EDIT"
                    safeid = Objcit.SafeID
                End If

                Call BindSafeNo(ddlbillingcust.SelectedValue, ddlcitcustomer.SelectedValue, ddlbranchname.SelectedValue, safeid, Flag)

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('stops.aspx');")
            End If
        End Sub
        Private Sub ddlsrgroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlsrgroup.SelectedIndexChanged
            Call bindservicesubgrp(Me.ddlsrgroup.SelectedValue)
            Call bindservicetype(Me.ddlsrgroup.SelectedValue, Me.ddlsrsubgrp.SelectedValue)
        End Sub
        Private Sub ddlsrsubgrp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlsrsubgrp.SelectedIndexChanged
            Call bindservicetype(Me.ddlsrgroup.SelectedValue, Me.ddlsrsubgrp.SelectedValue)
        End Sub
        Private Sub ddllocationname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddllocationname.SelectedIndexChanged
            Call bindatmlandmark(Me.ddlbranchname.SelectedItem.Value, Me.ddllocationname.SelectedItem.Value)
        End Sub

        Protected Sub ddlcitcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcitcustomer.SelectedIndexChanged
            If ddlcitcustomer.SelectedItem.Value = "3707" Then
                Label1.Text = "RMPL Sale Code"
                Label2.Text = "RMPL Sale Sub Code"

                Label3.Text = "RIL Load Code"
                Label4.Text = "RIL Load Sub Code"
            Else
                Label1.Text = "Additional Info 1"
                Label2.Text = "Additional Info 2"

                Label3.Text = "Additional Info 3"
                Label4.Text = "Additional Info 4"
            End If


            Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops    ' Added on 17-10-2018 Mrunmay
            Dim Flag As String
            Dim Flg As String
            Dim safeid As String
            Flg = Request.QueryString("flg")
            If Flg = 1 Then
                Flag = "ADD"
                safeid = 0
            ElseIf Flg = 2 Or Flg = 4 Then
                Flag = "EDIT"
                safeid = Objcit.SafeID
            End If

            Call BindSafeNo(ddlbillingcust.SelectedValue, ddlcitcustomer.SelectedValue, ddlbranchname.SelectedValue, safeid, Flag)



            BindResZone(ddlcitcustomer.SelectedItem.Value)
            BindClientCode()
        End Sub

        Protected Sub ddlbillingcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillingcust.SelectedIndexChanged
            'BindCustomer(Me.ddlbillingcust.SelectedValue, Me.ddlbillingcust.SelectedValue)
            BindInvoiceCustomer(ddlbillingcust.SelectedItem.Value)


            If ddlbillingcust.SelectedItem.Value = "4" Then
                Dim dt As New DataTable()
                Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
                Dim con As New SqlConnection(connStr)
                Dim sqlCmd As New SqlCommand("select id,CustomerType from Tbl_CustomerType where ID in (3,5,6)", con)
                Dim sqlDa As New SqlDataAdapter()

                sqlDa.SelectCommand = sqlCmd
                sqlDa.Fill(dt)
                If dt.Rows.Count > 0 Then
                    RadioBtnType.DataSource = dt
                    RadioBtnType.DataTextField = "CustomerType"
                    RadioBtnType.DataValueField = "ID"
                    RadioBtnType.DataBind()
                End If
                lblshopid.Visible = True
                con.Close()

            Else
                getData()
                lblshopid.Visible = False
            End If


            If ddlbillingcust.SelectedItem.Value = "3" Then
                custLooseCashValidator.Visible = True
                custLooseCashValidator.Enabled = True
                Loosecashbtn.Visible = True
            Else
                custLooseCashValidator.Enabled = False
                custLooseCashValidator.Visible = False
                Loosecashbtn.Visible = False
            End If

            If ddlbillingcust.SelectedValue = 23 Then
                RequiredfieldvalidatorArrangement.Enabled = True
                RequiredfieldvalidatorArrangement.EnableClientScript = True
            Else
                RequiredfieldvalidatorArrangement.Enabled = False
                RequiredfieldvalidatorArrangement.EnableClientScript = False
            End If
            If ddlbillingcust.SelectedItem.Text = "YES BANK" Then
                CTR.Visible = True
            Else
                CTR.Visible = False
                ' End If
                'If ddlbillingcust.SelectedValue = 170 Then
                '    RtStop.Visible = True

                'Else
                '    RtStop.Visible = False


                Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops    ' Added on 17-10-2018 Mrunmay
                Dim Flag As String
                Dim Flg As String
                Dim safeid As String
                Flg = Request.QueryString("flg")
                If Flg = 1 Then
                    Flag = "ADD"
                    safeid = 0
                ElseIf Flg = 2 Or Flg = 4 Then
                    Flag = "EDIT"
                    safeid = Objcit.SafeID
                End If

                Call BindSafeNo(ddlbillingcust.SelectedValue, ddlcitcustomer.SelectedValue, ddlbranchname.SelectedValue, safeid, Flag)

                If Me.ddlbillingcust.SelectedItem.Value = 748 Or Me.ddlbillingcust.SelectedItem.Value = 3 Or Me.ddlbillingcust.SelectedItem.Value = 11 Then

                    Me.rfvDealerCode.Enabled = True
                    Me.spanDealCodeStar.Visible = True
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False

                End If
                If Me.ddlbillingcust.SelectedItem.Value = 748 Then

                    Me.rfvcustomerBranch.Enabled = True
                    Me.spancustomerstar.Visible = True
                Else
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False

                End If

            End If
        End Sub


        '' New Change Start as on 13-02-2009 for Atm Site Name


        Protected Sub ddlloclandmark_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloclandmark.SelectedIndexChanged
            Call BindAtmSiteName(ddlloclandmark.SelectedItem.Value)
        End Sub

        Public Sub BindAtmSiteName(ByVal locationid As Integer)
            Dim objSite As New BrinksArya.BusinessLogicLayer.atmsite
            objSite.OrderBy = " Order by atmsite"
            objSite.WhereClause = " where landmarkid= " & locationid
            Me.ddlSiteName.DataSource = objSite.Getatmsite(True) 'Gets Location Dropdownlist
            Me.ddlSiteName.DataBind()
            objSite.Dispose()
        End Sub
        Dim customeremailid, brinksccemailid As String
        Public Sub stopsemail()
            Dim objSite As New BrinksArya.BusinessLogicLayer.StopDetail
            objSite.WhereClause = " where billtocustomerid= " & ddlbillingcust.SelectedItem.Value
            Dim ds As DataSet = objSite.Stopsemail()
            customeremailid = ds.Tables(0).Rows(0)("toemailid").ToString()
            brinksccemailid = ds.Tables(0).Rows(0)("ccemailid").ToString()

        End Sub



        '' New Change End as on 13-02-2009 for Atm Site Name
        Dim emailvalue As String
        Private Sub Emailsending()
            Try

                Dim Smtp_Server As New SmtpClient
                Dim e_mail As New MailMessage
                Dim emailpermision As String = ""
                Smtp_Server.UseDefaultCredentials = False
                Smtp_Server.Host = ConfigurationManager.AppSettings("emailhost").ToString()
                Smtp_Server.Credentials = New Net.NetworkCredential(ConfigurationManager.AppSettings("emailusername").ToString(), ConfigurationManager.AppSettings("pwd").ToString())
                e_mail = New Mail.MailMessage()
                Dim Maildata As DataSet = GetMailAccess()
                If Maildata.Tables(0).Rows.Count > 0 Then
                    emailvalue = Maildata.Tables(0).Rows(0)("pvalue").ToString()
                    emailpermision = Maildata.Tables(0).Rows(1)("pvalue").ToString()
                End If
                If emailpermision = 1 Then
                    Call stopsemail()

                    If emailvalue = 0 Then
                        e_mail.From = New MailAddress(ConfigurationManager.AppSettings("FromEmail").ToString())
                        e_mail.To.Add(New MailAddress(ConfigurationManager.AppSettings("FromEmail").ToString()))
                        e_mail.CC.Add(New MailAddress(ConfigurationManager.AppSettings("FromEmail").ToString()))
                    Else
                        e_mail.From = New MailAddress(ConfigurationManager.AppSettings("FromEmail").ToString())

                        If Not String.IsNullOrEmpty(customeremailid) Then
                            For Each customeremail As String In customeremailid.Split(";")
                                e_mail.To.Add(New MailAddress(customeremail))
                            Next

                        End If
                        If Not String.IsNullOrEmpty(brinksccemailid) Then
                            For Each brinksccemail As String In brinksccemailid.Split(";")
                                e_mail.CC.Add(New MailAddress(brinksccemail))
                            Next
                        End If

                    End If


                    e_mail.IsBodyHtml = True
                    e_mail.Body = body
                    e_mail.Subject = Subject
                    Smtp_Server.Send(e_mail)

                End If

            Catch ex As Exception


            End Try


        End Sub

        Public Function GetMailAccess() As DataSet
            Dim SqlQuery As String = "Select * from T_Parameters where code in(30,31)"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function

        Protected Sub btnapprove_Click(sender As Object, e As System.EventArgs) Handles btnapprove.Click
            apstatus = True
            Call SubmitValue(False)
        End Sub


        Private Function GetSelectedClientCode() As String
            ClientCodes = ""
            For Each item As ListItem In lstclientcode.Items
                If item.Selected = True Then
                    ClientCodes = ClientCodes & "," & item.Value
                End If
            Next
            Return ClientCodes
        End Function

        Protected Sub lstclientcode_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles lstclientcode.SelectedIndexChanged
            Dim sCheckedValue As String = ""
            For Each oItem As ListItem In lstclientcode.Items
                If oItem.Selected Then
                    If sCheckedValue = "" Then

                        sCheckedValue = oItem.Text + " / "
                    Else
                        sCheckedValue += oItem.Text + " / "
                    End If
                End If
            Next

            If sCheckedValue.Length <> 0 Then
                sCheckedValue = sCheckedValue.Remove(sCheckedValue.Length - 2)
            End If
            txtcustomerid.Text = sCheckedValue
        End Sub



        Protected Sub btnapplyroute_Click(sender As Object, e As System.EventArgs) Handles btnapplyroute.Click
            If ddlroute1.SelectedIndex <> "0" Then
                'Dim routeid1 As String = ddlroute1.SelectedValue
                'Call Bindroutemon(ddlbranchname.SelectedValue)
                'ddlmon.SelectedValue = routeid1
                'Call Bindroutetue(ddlbranchname.SelectedValue)
                'ddltue.SelectedValue = routeid1
                'Call Bindroutewed(ddlbranchname.SelectedValue)
                'ddlwed.SelectedValue = routeid1
                'Call Bindroutethur(ddlbranchname.SelectedValue)
                'ddlthur.SelectedValue = routeid1
                'Call Bindroutefri(ddlbranchname.SelectedValue)
                'ddlfri.SelectedValue = routeid1
                'Call Bindroutesat(ddlbranchname.SelectedValue)
                'ddlsat.SelectedValue = routeid1

                Dim routeid1 As String = ddlroute1.SelectedValue
                Call Bindroutemon(ddlbranchname.SelectedValue)
                'ddlmon.SelectedValue = routeid1
                Dim item As ListItem = ddlmon.Items.FindByValue(ddlroute1.SelectedValue)
                If item IsNot Nothing Then
                    ddlmon.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutetue(ddlbranchname.SelectedValue)
                'ddltue.SelectedValue = routeid1
                Dim item1 As ListItem = ddltue.Items.FindByValue(ddlroute1.SelectedValue)
                If item1 IsNot Nothing Then
                    ddltue.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutewed(ddlbranchname.SelectedValue)
                'ddlwed.SelectedValue = routeid1
                Dim item2 As ListItem = ddlwed.Items.FindByValue(ddlroute1.SelectedValue)
                If item2 IsNot Nothing Then
                    ddlwed.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutethur(ddlbranchname.SelectedValue)
                'ddlthur.SelectedValue = routeid1
                Dim item3 As ListItem = ddlthur.Items.FindByValue(ddlroute1.SelectedValue)
                If item3 IsNot Nothing Then
                    ddlthur.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutefri(ddlbranchname.SelectedValue)
                'ddlfri.SelectedValue = routeid1
                Dim item4 As ListItem = ddlfri.Items.FindByValue(ddlroute1.SelectedValue)
                If item4 IsNot Nothing Then
                    ddlfri.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutesat(ddlbranchname.SelectedValue)
                'ddlsat.SelectedValue = routeid1
                Dim item5 As ListItem = ddlsat.Items.FindByValue(ddlroute1.SelectedValue)
                If item5 IsNot Nothing Then
                    ddlsat.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
            Else
                Call Bindroutemon(ddlbranchname.SelectedValue)
                Call Bindroutetue(ddlbranchname.SelectedValue)
                Call Bindroutewed(ddlbranchname.SelectedValue)
                Call Bindroutethur(ddlbranchname.SelectedValue)
                Call Bindroutefri(ddlbranchname.SelectedValue)
                Call Bindroutesat(ddlbranchname.SelectedValue)
            End If
        End Sub

        Protected Sub ddlBillingStopType_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBillingStopType.SelectedIndexChanged
            If ddlBillingStopType.SelectedItem.Text = "Beat" Then
                daynorow.Visible = True
                routerow.Visible = True
                ddlfrequencyType.SelectedValue = 1 ' updated by Mrunmay 22-Aug-2017
                ddlfrequencyType.Enabled = False  'updated by Mrunmay 22-Aug-2017
                bindBillingRuleType() 'Updated on 29Sep
            Else
                daynorow.Visible = True ' updated by Mrunmay 22-Aug-2017
                routerow.Visible = True ' updated by Mrunmay 22-Aug-2017
                ddlfrequencyType.Enabled = True ' updated by Mrunmay 22-Aug-2017
                bindBillingRuleType() 'Updated on 29Sep
            End If

        End Sub

        Public Function GetDatatable(ByVal strQuery As String) As DataTable

            Dim dt As New DataTable
            ' Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Dim connStr As String = ConfigurationManager.AppSettings("connectionString")
            Dim con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand(strQuery, con)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)

            Return dt
        End Function

        Public Sub BindGSTState()
            Dim dt As New DataTable, strQuery As String = ""


            strQuery = "select stateid,statename from bamdb.dbo.GST_StateMaster order by statename"
            dt = GetDatatable(strQuery)

            With ddlGSTState
                ddlGSTState.DataSource = dt
                ddlGSTState.DataTextField = "statename"
                ddlGSTState.DataValueField = "stateid"
                ddlGSTState.DataBind()
                ddlGSTState.Items.Insert(0, New ListItem("--Select--", "0"))

            End With
        End Sub

        Public Sub BindSevicingBranchGSTState()
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select stateid,statename+' - '+statecode as statename from bamdb.dbo.GST_StateMaster order by statename"
            dt = GetDatatable(strQuery)

            With ddlservicingbranchGSTState
                ddlservicingbranchGSTState.DataSource = dt
                ddlservicingbranchGSTState.DataTextField = "statename"
                ddlservicingbranchGSTState.DataValueField = "stateid"
                ddlservicingbranchGSTState.DataBind()
                ddlservicingbranchGSTState.Items.Insert(0, New ListItem("--Select--", "0"))

            End With
        End Sub


        Public Sub BindCustomerState()
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select customerstateid, statename+' - '+statecode as statename from t_customerstate"
            dt = GetDatatable(strQuery)
            With ddlCustomerState
                ddlCustomerState.DataSource = dt
                ddlCustomerState.DataTextField = "statename"
                ddlCustomerState.DataValueField = "customerstateid"
                ddlCustomerState.DataBind()
                ddlCustomerState.Items.Insert(0, New ListItem("--Select--", "0"))

            End With
        End Sub
        'Public Sub BindState()
        '    Dim dt As New DataTable, strQuery As String = ""

        '    strQuery = "select stateid,statename from v_state order by statename"
        '    dt = GetDatatable(strQuery)

        '    With ddlstate
        '        ddlstate.DataSource = dt
        '        ddlstate.DataTextField = "statename"
        '        ddlstate.DataValueField = "stateid"
        '        ddlstate.DataBind()
        '        ddlstate.Items.Insert(0, New ListItem("--Select--", "0"))

        '    End With
        'End Sub

        Protected Sub ddlcityname_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlcityname.SelectedIndexChanged
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select isnull(GSTStateID,0) as GSTStateID,stateid from  V_city where cityid=" & ddlcityname.SelectedItem.Value & "" ' update by Mrunmay
            dt = GetDatatable(strQuery)
            If dt.Rows.Count > 0 Then
                ddlGSTState.SelectedValue = dt.Rows(0)("GSTStateID")
                'ddlstate.SelectedValue = dt.Rows(0)("stateid")
            End If

            strQuery = ""
            dt.Clear()
            If ddlbillingcust.SelectedItem.Text = "YES BANK" Then
                CTR.Visible = True
                strQuery = "select B.customerstateid,statename+' - '+statecode as statename from T_BrinksCustomerStateMapping B inner join t_customerstate C on B.customerstateid=C.customerstateid "
                strQuery += " where brinkscityid=" & ddlcityname.SelectedItem.Value & ""
                dt = GetDatatable(strQuery)
                If dt.Rows.Count > 0 Then
                    ddlCustomerState.SelectedValue = dt.Rows(0)("customerstateid")
                End If
            End If
        End Sub

        Protected Sub ddlservicingBranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlservicingBranch.SelectedIndexChanged

            fillservicingbranchgst(ddlservicingBranch.SelectedItem.Value)


        End Sub

        Public Sub fillservicingbranchgst(ByVal servicingbranchid As Integer)
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select isnull(GSTStateID,0) as GSTStateID,t2.stateid from  v_branch t1 inner join v_city t2 on t2.cityid=t1.cityid where t1.branchid=" & servicingbranchid & ""
            dt = GetDatatable(strQuery)
            If dt.Rows.Count > 0 Then
                ddlservicingbranchGSTState.SelectedValue = dt.Rows(0)("GSTStateID")
            Else
                ddlservicingbranchGSTState.SelectedIndex = 0
            End If
        End Sub

        Private Sub getData()
            Dim dt As New DataTable()
            Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Dim con As New SqlConnection(connStr)
            Dim sqlCmd As New SqlCommand("select id,CustomerType from Tbl_CustomerType where ID in (1,2,3,4)", con)
            Dim sqlDa As New SqlDataAdapter()

            sqlDa.SelectCommand = sqlCmd
            sqlDa.Fill(dt)
            If dt.Rows.Count > 0 Then
                RadioBtnType.DataSource = dt
                RadioBtnType.DataTextField = "CustomerType"
                RadioBtnType.DataValueField = "ID"
                RadioBtnType.DataBind()
            End If
            con.Close()
        End Sub

        Private Sub BindSafeNo(billtocustomerID As String, custermorID As String, branchID As String, safeid As String, Flag As String) ' Added on 17-10-2018 Mrunmay
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Stops

            Dim ds As DataSet
            Try
                ds = obj.GeSafeDetail(billtocustomerID, custermorID, branchID, safeid, Flag) 'Gets Safe Details

                ddlSafeID.DataSource = ds
                ddlSafeID.DataBind()

                ''ddlSafeID.Items.Insert(0, "--Select--")

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try

        End Sub

        Private Sub rdbyes_CheckedChanged(sender As Object, e As EventArgs) Handles rdbyes.CheckedChanged
            If rdbyes.Checked = True Then
                Me.rowQRCodeType.Visible = True
            End If
        End Sub

        Private Sub rdbno_CheckedChanged(sender As Object, e As EventArgs) Handles rdbno.CheckedChanged
            If rdbno.Checked = True Then
                Me.rowQRCodeType.Visible = False
            End If
        End Sub

        Private Sub rbsubstoptype_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbsubstoptype.SelectedIndexChanged
            If Me.rbsubstoptype.SelectedItem.Text = "Remitance" Or Me.rbsubstoptype.SelectedItem.Text = "Home Banking" Then
                Call bindservicesubgrp(1) 'Binds Service Sub group Drodpownlist
                Call bindservicetype(1, 6) 'Binds Service type Dropodwnlist

                Me.ddlsrgroup.ClearSelection()
                Me.ddlsrgroup.Items.FindByValue(1).Selected = True
                Me.ddlsrgroup.Enabled = False
                Me.ddlsrsubgrp.ClearSelection()
                Me.ddlsrsubgrp.Items.FindByValue(6).Selected = True
                Me.ddlsrsubgrp.Enabled = False
                Me.ddlservicetype.ClearSelection()
                Me.ddlservicetype.Items.FindByValue(225).Selected = True
                Me.ddlservicetype.Enabled = False
            Else
                Me.ddlsrgroup.ClearSelection()
                Me.ddlsrgroup.Enabled = True
                Me.ddlsrsubgrp.ClearSelection()
                Me.ddlsrsubgrp.Enabled = True
                Me.ddlservicetype.ClearSelection()
                Me.ddlservicetype.Enabled = True


            End If
            If Me.ddlbillingcust.SelectedItem.Value = 748 Then
                If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then
                    If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                        If Me.ddlservicetype.SelectedItem.Value = 61 Then
                            Me.rfvDealerCode.Enabled = True
                            Me.spanDealCodeStar.Visible = True
                            Me.rfvcustomerBranch.Enabled = True
                            Me.spancustomerstar.Visible = True
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False
                End If
            Else
                Me.rfvDealerCode.Enabled = False
                Me.spanDealCodeStar.Visible = False
                Me.rfvcustomerBranch.Enabled = False
                Me.spancustomerstar.Visible = False
            End If


            If Me.ddlbillingcust.SelectedItem.Value = 3 Or Me.ddlbillingcust.SelectedItem.Value = 11 Then
                If Me.rbstoptype.SelectedItem.Text = "Stop" Or Me.rbstoptype.SelectedItem.Text = "Burial" Then
                    If Me.rbsubstoptype.SelectedItem.Text = "Stop" Or Me.rbsubstoptype.SelectedItem.Text = "Burial" Then
                        If Me.ddlservicetype.SelectedItem.Value = 61 Then
                            Me.rfvDealerCode.Enabled = True
                            Me.spanDealCodeStar.Visible = True
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        Else
                            Me.rfvDealerCode.Enabled = False
                            Me.spanDealCodeStar.Visible = False
                            Me.rfvcustomerBranch.Enabled = False
                            Me.spancustomerstar.Visible = False
                        End If
                    Else
                        Me.rfvDealerCode.Enabled = False
                        Me.spanDealCodeStar.Visible = False
                        Me.rfvcustomerBranch.Enabled = False
                        Me.spancustomerstar.Visible = False
                    End If
                Else
                    Me.rfvDealerCode.Enabled = False
                    Me.spanDealCodeStar.Visible = False
                    Me.rfvcustomerBranch.Enabled = False
                    Me.spancustomerstar.Visible = False
                End If
            Else
                Me.rfvDealerCode.Enabled = False
                Me.spanDealCodeStar.Visible = False
                Me.rfvcustomerBranch.Enabled = False
                Me.spancustomerstar.Visible = False
            End If
        End Sub

        Private Sub RadioBtnType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RadioBtnType.SelectedIndexChanged
            If RadioBtnType.SelectedItem.Text = "Corporate" Then
                rfvShopId.Visible = False
            Else
                rfvShopId.Visible = False
            End If
        End Sub

  Protected Sub rfvShopId_ServerValidate(source As Object, args As ServerValidateEventArgs)
      Dim selectedStopTypeId As String = rbstoptype.SelectedValue

      If selectedStopTypeId = "2" OrElse selectedStopTypeId = "3" OrElse selectedStopTypeId = "7" Then
          args.IsValid = Not String.IsNullOrWhiteSpace(textboxshopid.Text)
      Else
          args.IsValid = True
      End If
  End Sub


    End Class
End Namespace
