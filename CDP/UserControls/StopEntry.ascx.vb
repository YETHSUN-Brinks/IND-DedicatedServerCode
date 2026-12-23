Imports BASS
Imports System.Data.SqlClient

Public Class UserControls_StopEntry
    Inherits System.Web.UI.UserControl
    Implements System.Web.UI.ICallbackEventHandler, ICallbackContainer
    Private lookupData As DataSet = Nothing
    Public Property IsEdit() As String
        Get
            Return txtisedit.Text
        End Get
        Set(ByVal Value As String)
            txtisedit.Text = Value
            If IsEdit = 2 Or IsEdit = 4 Then
                lbsubmit.Visible = True
                btntoadd.Visible = True
                If Value = 4 Then
                    btnnull.Visible = False
                    lbltitle.Text = "You are Converting Not Attended Stop to Attended Stop."
                    'Me.ddlbillcust.Enabled = False
                    'Me.ddlcitcustomer.Enabled = False
                    'Me.ddlbranchname.Enabled = False
                    'Me.txtstop.Enabled = False
                    'Me.ddlstop.Enabled = False
                ElseIf Value = 2 Then
                    btnnull.Visible = True
                    lbltitle.Text = "You are Modifying Stop Entry"
                End If
                btnno.Visible = False
                lbsubmitdup.Visible = False
                GetValues()
            ElseIf IsEdit = 1 Then
                Dim oComman As New BrinksArya.BusinessLogicLayer.Common
                lbltitle.Text = "You are Adding Stop Entry"
                lbsubmit.Visible = True
                btntoadd.Visible = False
                btnno.Visible = False
                lbsubmitdup.Visible = False
                txtdate.Text = oComman.getBritishFormatDate(Now.Date)
                oComman.Dispose()
                BindBranch()
                'BindCurrency()
                ' BindStops(-1, -1, -1, False)
                ' BindCustomers(-1)
                oComman.Dispose()
            Else
                Dim oComman As New BrinksArya.BusinessLogicLayer.Common
                lbltitle.Text = "You are Adding Stop Entry"
                lbsubmit.Visible = True
                btntoadd.Visible = False
                btnno.Visible = False
                lbsubmitdup.Visible = False
                '  txtdate.Text = oComman.getBritishFormatDate(Now.Date)
                oComman.Dispose()
                BindBranch()
                If Not ddlbranchname.Items.FindByValue(Branchid) Is Nothing Then
                    ddlbranchname.Items.FindByValue(Branchid).Selected = True
                End If
                Call BindBillToCustomer(Branchid)

                If Not ddlbillcust.Items.FindByValue(BillCustid) Is Nothing Then
                    ddlbillcust.Items.FindByValue(BillCustid).Selected = True
                End If
                BindCustomers(Branchid, BillCustid)
                If Not ddlcitcustomer.Items.FindByValue(CustomerID) Is Nothing Then
                    ddlcitcustomer.Items.FindByValue(CustomerID).Selected = True
                End If
                BindStops(Branchid, CustomerID, BillCustid, "", False)
                If Not ddlstop.Items.FindByValue(StopId) Is Nothing Then
                    ddlstop.Items.FindByValue(StopId).Selected = True
                End If
                If BillCustid = 3 Then
                    txtremarks.Text = "CP Done"
                    txtremarks.ReadOnly = True
                Else
                    txtremarks.Text = " "
                    txtremarks.ReadOnly = False
                End If
                'BindCurrency(Branchid, CustomerID, BillCustid, "", False)
                'If Not ddlCurrency.Items.FindByValue(Currencyid) Is Nothing Then
                '    ddlstop.Items.FindByValue(StopId).Selected = True
                'End If
                oComman.Dispose()

            End If
        End Set
    End Property
    Public Property CpdId() As String
        Get
            Return txtcdpid.Text
        End Get
        Set(ByVal Value As String)
            txtcdpid.Text = Value
        End Set
    End Property
    Public Property BillCustid() As String
        Get
            Return txtbillcustid.Text
        End Get
        Set(ByVal Value As String)
            txtbillcustid.Text = Value
        End Set
    End Property
    Public Property Branchid() As String
        Get
            Return txtbranchid.Text
        End Get
        Set(ByVal Value As String)
            txtbranchid.Text = Value
        End Set
    End Property
    Public Property StopId() As String
        Get
            Return txtstopid.Text
        End Get
        Set(ByVal Value As String)
            txtstopid.Text = Value
        End Set
    End Property
    Public Property CustomerID() As String
        Get
            Return txtcustomerid.Text
        End Get
        Set(ByVal Value As String)
            txtcustomerid.Text = Value
        End Set
    End Property
    'Public Property Currencyid() As String
    '    Get
    '        Return txtcurrency.Text
    '    End Get
    '    Set(ByVal Value As String)
    '        txtcustomerid.Text = Value
    '    End Set
    'End Property
    Public Property PickupDate() As String
        Get
            Return txtdate.Text
        End Get
        Set(ByVal Value As String)
            txtdate.Text = Value
        End Set
    End Property
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim js As String = Page.ClientScript.GetCallbackEventReference(Me, "arg", "OnServerCallComplete", "ctx")
        Dim newFunction As New StringBuilder()
        newFunction.Append("function StartAsyncCall(arg, ctx) ")
        newFunction.Append("{ ")
        newFunction.Append(js)
        newFunction.Append(" } ")
        Page.ClientScript.RegisterClientScriptBlock(Me.GetType(), "StartAsyncCall", newFunction.ToString(), True)

        If Not Page.IsPostBack Then
            If IsEdit = 2 Or IsEdit = 4 Then
                Dim cnt As Integer = 0
                cnt = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select count(1) cnt from t_cdpstopentry where isattended = 0 and cdpid = " & Request.QueryString("id"))
                If IsEdit = 4 Then
                    Requiredfieldvalidator1.Enabled = False
                    Requiredfieldvalidator2.Enabled = False
                    If cnt = 0 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Stop is already converted.');window.close();</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Else
                        Me.cbcoins.Checked = True
                    End If
                Else
                    Requiredfieldvalidator1.Enabled = True
                    Requiredfieldvalidator2.Enabled = True
                End If

                If IsEdit = 2 Then
                    If cnt = 1 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Stop is already converted.');window.close();</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Else
                        Me.cbcoins.Checked = True
                    End If
                End If
            Else
                Me.cbcoins.Checked = True
                Requiredfieldvalidator1.Enabled = True
                Requiredfieldvalidator2.Enabled = True
                BindCurrency()
            End If

            btnsubmit.Visible = Session("ISViewPending")
            lbncomplted.Visible = Session("ISViewCompleted")
            ValidateTextBox()
            lbsubmit.Attributes.Add("onclick", "return validateform();")
            lbsubmitdup.Attributes.Add("onclick", "return validateform();")
            btnnull.Attributes.Add("onclick", "return validateformnull();")
            'BindCurrency()
        End If

    End Sub
    Public Function GetCallbackResult() _
      As String Implements _
      System.Web.UI.ICallbackEventHandler.GetCallbackResult

        Dim ids As New StringBuilder()
        Dim names As New StringBuilder()

        Dim rowCnt As Integer = 0
        Dim numRows As Integer = lookupData.Tables(0).Rows.Count

        For Each row As DataRow In lookupData.Tables(0).Rows
            rowCnt += 1

            ids.Append(row("ID").ToString())
            If rowCnt < numRows Then
                ids.Append("|")
                ' Only append a separator if its NOT the last element 
            End If
            ' Include a data element separator character 
            names.Append(row("Name").ToString())
            If rowCnt < numRows Then
                names.Append("|")
                ' Only append a separator if its NOT the last element 
                ' Include a data element separator character 
            End If
        Next

        ' Make one big string, separating the sets of data with a tilde '~' 
        Dim returnData As String = String.Format("{0}~{1}", ids.ToString(), names.ToString())
        Return returnData
    End Function
    Public Sub RaiseCallbackEvent(ByVal eventArgument As String) _
    Implements System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent
        '  System.Threading.Thread.Sleep(2000)
        ' Simulate a delay   
        lookupData = GetLookupValuesFromDatabase(eventArgument)
    End Sub
    Private Function GetCallbackScript(ByVal buttonControl As IButtonControl, ByVal argument As String) As String Implements ICallbackContainer.GetCallbackScript
        Dim arg As String = "ControlArgument"
        Dim js As String = [String].Format("javascript:{0};{1};{2}; return false;", "__theFormPostData = ''", "WebForm_InitCallback()", Page.ClientScript.GetCallbackEventReference(Me, arg, "MyControl_Callback", "null"))
        Return js
    End Function
    Private Function GetLookupValuesFromDatabase(ByVal gpid As String) As DataSet
        Dim DS As New DataSet
        Dim SqlQuery As String
        Dim Type, Id As String
        Type = gpid.Substring(0, 1)
        Id = gpid.Substring(1, gpid.Length - 1)
        If Type = "B" Then
            SqlQuery = "select distinct billtocustomerid as id, billtocustomer as name from V_CDPBillCustomer where branchid='" & Id & "' order by billtocustomer"
        ElseIf Type = "C" Then
            Dim wc, branchid, billcustid As String
            Dim ar As Array
            ar = gpid.Split("Z")
            branchid = ar(0).Substring(1, (ar(0).ToString).Length - 1)
            billcustid = ar(1).ToString
            wc = " where branchid=" & branchid & " and billtocustomerid =" & billcustid

            SqlQuery = "select distinct servicecustomerid as id, servicecustomer  as name from V_CDPBillToCustomer " & wc & " order by servicecustomer"
            'SqlQuery = "select distinct servicecustomerid as id, servicecustomer  as name from V_BillToCustomerDetail where billtocustomerid='" & Id & "'"
        ElseIf Type = "D" Then
            Dim wherec, stopid As String
            Dim ar As Array
            ar = gpid.Split("Z")
            stopid = (ar(4).ToString).Substring(0, (ar(4).ToString).Length - 1).ToString
            Id = ar(0).Substring(1, (ar(0).ToString).Length - 1)
            wherec = BuildWhereClause(Id, ar(2), ar(1).ToString, stopid, ar(3))
            SqlQuery = "select distinct stopid as id, stopname  as name from v_stopcdpn " & wherec

        ElseIf Type = "E" Then
            Me.mytxtstopid.Text = Id
        End If

        DS = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        Return DS
    End Function
    Private Sub BindBranch()
        Dim obj As New BrinksArya.BusinessLogicLayer.Branch
        obj.WhereClause = Session("BRANCH_IDS")
        ddlbranchname.DataSource = obj.Getbranch(True)
        ddlbranchname.DataBind()
        obj.Dispose()
    End Sub
    Private Sub BindStops(ByVal branchid As Integer, ByVal customerid As Integer, ByVal billtocustomerid As Integer, ByVal stopname As String, ByVal IsBrinksId As String)
        Dim obj As New BrinksArya.BusinessLogicLayer.Stops
        Dim strQuery As New StringBuilder

        If branchid = "-1" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & -1)
        End If

        If branchid > 0 Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & branchid) Else strQuery.Append(" and branchid =" & branchid)
        End If

        If branchid = "0" Then
            If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid=" & Session("branchid"))
        End If

        If customerid > 0 Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & customerid) Else strQuery.Append(" and customerid =" & customerid)
        End If

        If billtocustomerid > 0 Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & billtocustomerid) Else strQuery.Append(" and billtocustomerid =" & billtocustomerid)
        End If

        If IsBrinksId = "A" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE stopname like '%" & stopname & "%'") Else strQuery.Append(" and stopname like '%" & stopname & "%'")
        ElseIf IsBrinksId = "B" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE customerunid like '%" & stopname & "%'") Else strQuery.Append(" and customerunid like '%" & stopname & "%'")
        ElseIf IsBrinksId = "C" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE stopdesc like '%" & stopname & "%'") Else strQuery.Append(" and stopdesc like '%" & stopname & "%'")
        ElseIf IsBrinksId = "D" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE accountno like '%" & stopname & "%'") Else strQuery.Append(" and accountno like '%" & stopname & "%'")
        ElseIf IsBrinksId = "E" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE hierarchycode like '%" & stopname & "%'") Else strQuery.Append(" and hierarchycode like '%" & stopname & "%'")
        ElseIf IsBrinksId = "F" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE dealercode like '%" & stopname & "%'") Else strQuery.Append(" and dealercode like '%" & stopname & "%'")
        End If


        obj.WhereClause = strQuery.ToString

        ddlstop.DataSource = obj.GetStops(True)
        ddlstop.DataBind()
        obj.Dispose()
    End Sub

    Private Sub BindCurrency(ByVal branchid As Integer, ByVal customerid As Integer, ByVal billtocustomerid As Integer, ByVal stopname As String, ByVal IsBrinksId As String)
        Dim obj As New BrinksArya.BusinessLogicLayer.Currency
        Dim strQuery As New StringBuilder

        If branchid = "-1" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & -1)
        End If

        If branchid > 0 Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & branchid) Else strQuery.Append(" and branchid =" & branchid)
        End If

        If branchid = "0" Then
            If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid=" & Session("branchid"))
        End If

        If customerid > 0 Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & customerid) Else strQuery.Append(" and customerid =" & customerid)
        End If

        If billtocustomerid > 0 Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & billtocustomerid) Else strQuery.Append(" and billtocustomerid =" & billtocustomerid)
        End If

        If IsBrinksId = "A" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE stopname like '%" & stopname & "%'") Else strQuery.Append(" and stopname like '%" & stopname & "%'")
        ElseIf IsBrinksId = "B" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE customerunid like '%" & stopname & "%'") Else strQuery.Append(" and customerunid like '%" & stopname & "%'")
        ElseIf IsBrinksId = "C" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE stopdesc like '%" & stopname & "%'") Else strQuery.Append(" and stopdesc like '%" & stopname & "%'")
        ElseIf IsBrinksId = "D" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE accountno like '%" & stopname & "%'") Else strQuery.Append(" and accountno like '%" & stopname & "%'")
        ElseIf IsBrinksId = "E" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE hierarchycode like '%" & stopname & "%'") Else strQuery.Append(" and hierarchycode like '%" & stopname & "%'")
        ElseIf IsBrinksId = "F" Then
            If strQuery.Length = 0 Then strQuery.Append(" WHERE dealercode like '%" & stopname & "%'") Else strQuery.Append(" and dealercode like '%" & stopname & "%'")
        End If


        obj.WhereClause = strQuery.ToString

        ''ddlCurrency.DataSource = obj.GetCurrency(True)
        'ddlCurrency.DataBind()
        'ddlCurrency.Items.FindByValue("1").Selected = True
        obj.Dispose()
    End Sub

    Function BuildWhereClause(ByVal branchid As String, ByVal customerid As String, ByVal billtocustomerid As String, ByVal stopname As String, ByVal IsBrinksId As String) As String
        Dim obj As New BrinksArya.BusinessLogicLayer.Stops
        Dim strQuery As New StringBuilder

        If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & customerid) Else strQuery.Append(" and customerid =" & customerid)

        If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & branchid) Else strQuery.Append(" and branchid =" & branchid)

        If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & billtocustomerid) Else strQuery.Append(" and billtocustomerid =" & billtocustomerid)

        If Not stopname = "0" Then
            If IsBrinksId = "A" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE stopname like '%" & stopname & "%'") Else strQuery.Append(" and stopname like '%" & stopname & "%'")
            ElseIf IsBrinksId = "B" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE customerunid like '%" & stopname & "%'") Else strQuery.Append(" and customerunid like '%" & stopname & "%'")
            ElseIf IsBrinksId = "C" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE stopdesc like '%" & stopname & "%'") Else strQuery.Append(" and stopdesc like '%" & stopname & "%'")
            ElseIf IsBrinksId = "D" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE accountno like '%" & stopname & "%'") Else strQuery.Append(" and accountno like '%" & stopname & "%'")
            ElseIf IsBrinksId = "E" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE hierarchycode like '%" & stopname & "%'") Else strQuery.Append(" and hierarchycode like '%" & stopname & "%'")
            ElseIf IsBrinksId = "F" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE dealercode like '%" & stopname & "%'") Else strQuery.Append(" and dealercode like '%" & stopname & "%'")
            End If
        End If
        Return strQuery.ToString
    End Function
    Sub BindCustomers(ByVal branchid As Integer, ByVal billcust As Integer)
        Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
        objcust.WhereClause = " where branchid = " & branchid & " and billtocustomerid=" & billcust
        ddlcitcustomer.DataSource = objcust.GetBillToCustomerDt(True)
        ddlcitcustomer.DataBind()
        objcust.Dispose()
    End Sub
    Sub BindBillToCustomer(ByVal branchid As Integer)
        Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
        objcust.WhereClause = " where branchid = " & branchid

        ddlbillcust.DataSource = objcust.GetBillToCustomer(True)
        ddlbillcust.DataBind()
        objcust.Dispose()
    End Sub
    Sub BindCurrency()
        ' Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.Currency
        Dim SqlQuery As String = "select currencyid,currency,currencycode,addedon,addedby,isNull(modifiedon,'') modifiedon,isnull(modifiedby,0) modifiedby ,isdeleted from t_currency "
        Dim ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        ddlCurrency.DataSource = ds 'objcust.GetCurrency(True)
        ddlCurrency.DataBind()
        ds.Dispose()
        '  objcust.Dispose()
    End Sub
    Protected Sub ddlbranchname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranchname.SelectedIndexChanged
        '     BindCustomers(ddlbranchname.SelectedItem.Value)
    End Sub
    'Protected Sub cbcoins_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbcoins.CheckedChanged
    '    Call UpdateValue()
    '    If cbcoins.Checked = True Then
    '        Me.divcoins.Visible = True
    '        CalculateNote()
    '        CalculateCoin()
    '    Else
    '        CalculateNote()
    '        Me.divcoins.Visible = False
    '    End If
    'End Sub
    ' Protected Sub ibstop_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibstop.Click
    '  BindStops(ddlbranchname.SelectedItem.Value, Me.ddlcitcustomer.SelectedItem.Value, txtstop.Text.Trim, rdbrinksid.SelectedValue)
    ' End Sub
    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        If cbcoins.Checked = True Then
            Me.divcoins.Visible = True
        ElseIf cbcoins.Checked = False Then
            Me.divcoins.Visible = False
        End If

        SaveStop(True)
    End Sub
    Sub SaveStop(ByVal CheckDuplicate As Boolean)
        Dim o As New BrinksArya.BusinessLogicLayer.StopEntry
        Dim oComman As New BrinksArya.BusinessLogicLayer.Common
        Dim ival As Integer
        Dim pdate As String
        Try
            o.challanno = txtchallanno.Text
            o.cdpid = txtcdpid.Text
            o.stopid = hdnnewstopid.Value
            'pdate = oComman.getBritishFormatDate(txtdate.Text)
            o.pickupdate = oComman.GetUSFormatDate(txtdate.Text)
            o.depslipno = txtdslipno.Text.Trim
            o.sealno = txtsealno.Text
            o.scratchcardno = txtscratchcno.Text
            o.dsn1000 = IIf(txtdsn1000.Text.Trim = "", 0, txtdsn1000.Text.Trim)
            o.pcn1000 = IIf(txtpcn1000.Text.Trim = "", 0, txtpcn1000.Text.Trim)
            o.dsn500 = IIf(txtdsn500.Text.Trim = "", 0, txtdsn500.Text.Trim)
            o.pcn500 = IIf(txtpcn500.Text.Trim = "", 0, txtpcn500.Text.Trim)
            o.dsn100 = IIf(txtdsn100.Text.Trim = "", 0, txtdsn100.Text.Trim)
            o.pcn100 = IIf(txtpcn100.Text.Trim = "", 0, txtpcn100.Text.Trim)
            o.dsn50 = IIf(txtdsn50.Text.Trim = "", 0, txtdsn50.Text.Trim)
            o.pcn50 = IIf(txtpcn50.Text.Trim = "", 0, txtpcn50.Text.Trim)
            o.dsn20 = IIf(txtdsn20.Text.Trim = "", 0, txtdsn20.Text.Trim)
            o.pcn20 = IIf(txtpcn20.Text.Trim = "", 0, txtpcn20.Text.Trim)
            o.dsn10 = IIf(txtdsn10.Text.Trim = "", 0, txtdsn10.Text.Trim)
            o.pcn10 = IIf(txtpcn10.Text.Trim = "", 0, txtpcn10.Text.Trim)
            o.dsn5 = IIf(txtdsn5.Text.Trim = "", 0, txtdsn5.Text.Trim)
            o.pcn5 = IIf(txtpcn5.Text.Trim = "", 0, txtpcn5.Text.Trim)
            o.dsn2 = IIf(txtdsn2.Text.Trim = "", 0, txtdsn2.Text.Trim)
            o.pcn2 = IIf(txtpcn2.Text.Trim = "", 0, txtpcn2.Text.Trim)
            o.dsn1 = IIf(txtdsn1.Text.Trim = "", 0, txtdsn1.Text.Trim)
            o.pcn1 = IIf(txtpcn1.Text.Trim = "", 0, txtpcn1.Text.Trim)
            o.dsc5 = IIf(txtdsc5.Text.Trim = "", 0, txtdsc5.Text.Trim)
            o.pcc5 = IIf(txtpcc5.Text.Trim = "", 0, txtpcc5.Text.Trim)
            o.dsc2 = IIf(txtdsc2.Text.Trim = "", 0, txtdsc2.Text.Trim)
            o.pcc2 = IIf(txtpcc2.Text.Trim = "", 0, txtpcc2.Text.Trim)
            o.dsc1 = IIf(txtdsc1.Text.Trim = "", 0, txtdsc1.Text.Trim)
            o.pcc1 = IIf(txtpcc1.Text.Trim = "", 0, txtpcc1.Text.Trim)
            o.dsc50 = IIf(txtdsc50.Text.Trim = "", 0, txtdsc50.Text.Trim)
            o.pcc50 = IIf(txtpcc50.Text.Trim = "", 0, txtpcc50.Text.Trim)
            o.dsc25 = IIf(txtdsc25.Text.Trim = "", 0, txtdsc25.Text.Trim)
            o.pcc25 = IIf(txtpcc25.Text.Trim = "", 0, txtpcc25.Text.Trim)

            o.dsc010 = IIf(txtdsc010.Text.Trim = "", 0, txtdsc010.Text.Trim)
            o.pcc010 = IIf(txtpcc010.Text.Trim = "", 0, txtpcc010.Text.Trim)
            o.dsc05 = IIf(txtdsc05.Text.Trim = "", 0, txtdsc05.Text.Trim)
            o.pcc05 = IIf(txtpcc05.Text.Trim = "", 0, txtpcc05.Text.Trim)
            o.dsc01 = IIf(txtdsc01.Text.Trim = "", 0, txtdsc01.Text.Trim)
            o.pcc01 = IIf(txtpcc01.Text.Trim = "", 0, txtpcc01.Text.Trim)
            o.dsc020 = IIf(txtdsc020.Text.Trim = "", 0, txtdsc020.Text.Trim)
            o.pcc020 = IIf(txtpcc020.Text.Trim = "", 0, txtpcc020.Text.Trim)
            o.branchid = ddlbranchname.SelectedItem.Value

            o.iscoinentry = cbcoins.Checked
            o.AddedBy = Session("userid")
            o.ModifiedBy = Session("userid")
            o.IsCounted = cbcounted.Checked
            o.isAttended = 1
            o.ReasonID = ConfigurationManager.AppSettings("AttendedReasonid")
            o.Remarks = Me.txtremarks.Text.Trim
            'o.additionalInfo1 = IIf(txtAddnInfo1.Text.Trim = "", "", txtAddnInfo1.Text)
            'o.additionalInfo2 = IIf(txtAddnInfo2.Text.Trim = "", "", txtAddnInfo2.Text)
            'o.additionalInfo3 = IIf(txtAddnInfo3.Text.Trim = "", "", txtAddnInfo3.Text)
            'o.additionalInfo4 = IIf(txtAddnInfo4.Text.Trim = "", "", txtAddnInfo4.Text)
            'o.additionalInfo5 = IIf(txtAddnInfo5.Text.Trim = "", "", txtAddnInfo5.Text)
            o.currencyid = ddlCurrency.SelectedItem.Value
            If IsEdit = 1 Or IsEdit = 3 Then
                ival = o.Save(CheckDuplicate)
                If ival >= 0 Then
                    lblmessage.Text = REC_ADDED
                    lbsubmit.Visible = True
                    lbsubmitdup.Visible = False
                    btnno.Visible = False
                    SwitchToAddMode(False)

                ElseIf ival = -1 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lbsubmit.Visible = False
                    lbsubmitdup.Visible = True
                    btnno.Visible = True
                    lblmessage.Text = REC_EXISTS_DUP
                ElseIf ival = -3 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = REC_EXISTS_SLIP
                ElseIf ival = -4 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = REC_EXISTS_SEAL
                ElseIf ival = -5 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = REC_EXISTS_SLIP_SEAL
                ElseIf ival = -7 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = "<b><i><font color=Red size=1>Deposit Slip No :- " & o.depslipno & " already exist  </i></b>"

                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
                UpdateValue()
            ElseIf IsEdit = 2 Then
                ival = o.Update(CheckDuplicate)
                If ival >= 0 Then

                    lblmessage.Text = REC_MODIDIED

                    lbsubmit.Visible = True
                    btntoadd.Visible = True
                    lbsubmitdup.Visible = False
                    btnno.Visible = False

                ElseIf ival = -1 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lbsubmit.Visible = False
                    lbsubmitdup.Visible = True
                    btnno.Visible = True
                    lblmessage.Text = REC_EXISTS_DUP
                ElseIf ival = -3 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = REC_EXISTS_SLIP
                ElseIf ival = -4 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = REC_EXISTS_SEAL
                ElseIf ival = -5 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = REC_EXISTS_SLIP_SEAL
                ElseIf ival = -7 Then
                    Call CalculateNote()
                    Call CalculateCoin()
                    lblmessage.Text = "<b><i><font color=Red size=1>Deposit Slip No :- " & o.depslipno & " already exist  </i></b>"
                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
            ElseIf IsEdit = 4 Then
                ival = o.ConvertToAttended(CheckDuplicate)
                If ival >= 0 Then

                    lblmessage.Text = "<b><i>Stop Converted Successfully.</i></b>"

                    lbsubmit.Visible = True
                    btntoadd.Visible = True
                    lbsubmitdup.Visible = False
                    btnno.Visible = False

                ElseIf ival = -3 Then

                    lblmessage.Text = "<b><i><font color=Red size=1>Deposit Slip No :- " & o.depslipno & " already exist  </i></b>"
                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
            End If
        Catch ex As Exception
            Call TrapError(ex)
        Finally
            o.Dispose()
            oComman.UpdateAllXml()
            oComman.Dispose()

        End Try
    End Sub
    Sub UpdateValue()
        If Not ddlbranchname.Items.FindByValue(Convert.ToInt16(hdnnewbranchid.Value)) Is Nothing Then
            ddlbranchname.Items.FindByValue(Convert.ToInt16(hdnnewbranchid.Value)).Selected = True
        End If
        BindBillToCustomer(Convert.ToInt16(hdnnewbranchid.Value))

        If Not ddlbillcust.Items.FindByValue(Convert.ToInt16(hdnnewbillcustid.Value)) Is Nothing Then
            ddlbillcust.Items.FindByValue(Convert.ToInt16(hdnnewbillcustid.Value)).Selected = True
        End If

        BindCustomers(Convert.ToInt16(hdnnewbranchid.Value), Convert.ToInt16(hdnnewbillcustid.Value))
        If Not ddlcitcustomer.Items.FindByValue(Convert.ToInt16(hdnnewcustomerid.Value)) Is Nothing Then
            ddlcitcustomer.Items.FindByValue(Convert.ToInt16(hdnnewcustomerid.Value)).Selected = True
        End If
        BindStops(hdnnewbranchid.Value, hdnnewcustomerid.Value, hdnnewbillcustid.Value, txtstop.Text.Trim, "F")
        If Not ddlstop.Items.FindByValue(hdnnewstopid.Value) Is Nothing Then
            ddlstop.Items.FindByValue(hdnnewstopid.Value).Selected = True
        End If
    End Sub

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Sub ValidateTextBox()
        txtdsn1000.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn1000.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn500.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn500.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn100.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn100.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn50.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn50.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn20.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn20.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn10.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn10.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn5.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn5.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn2.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn2.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsn1.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcn1.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc5.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc5.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc2.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc2.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc1.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc1.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc50.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc50.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc25.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc25.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc020.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc020.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc010.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc010.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc05.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc05.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtdsc01.Attributes.Add("OnKeypress", ONLY_NUMBER)
        txtpcc01.Attributes.Add("OnKeypress", ONLY_NUMBER)


        cbcoins.Attributes.Add("Onclick", "ctside(" & cbcoins.ClientID & ");")

        'txtdsn1000.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn1000.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn500.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn500.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn100.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn100.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn50.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn50.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn20.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn20.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn10.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn10.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn5.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn5.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn2.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn2.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsn1.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcn1.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsc5.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcc5.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsc2.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcc2.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsc1.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcc1.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsc50.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcc50.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtdsc25.Attributes.Add("OnBlur", ONLY_NUMBER)
        'txtpcc25.Attributes.Add("OnBlur", ONLY_NUMBER)

        txtdsn1000.Attributes.Add("onchange", "return updateds('" & txtdsn1000.ClientID & "','" & txtpcn1000.ClientID & "','" & txtdiff1000.ClientID & "');")
        txtdsn500.Attributes.Add("onchange", "return updateds('" & txtdsn500.ClientID & "','" & txtpcn500.ClientID & "','" & txtdiff500.ClientID & "');")
        txtdsn100.Attributes.Add("onchange", "return updateds('" & txtdsn100.ClientID & "','" & txtpcn100.ClientID & "','" & txtdiff100.ClientID & "');")
        txtdsn50.Attributes.Add("onchange", "return updateds('" & txtdsn50.ClientID & "','" & txtpcn50.ClientID & "','" & txtdiff50.ClientID & "');")
        txtdsn20.Attributes.Add("onchange", "return updateds('" & txtdsn20.ClientID & "','" & txtpcn20.ClientID & "','" & txtdiff20.ClientID & "');")
        txtdsn10.Attributes.Add("onchange", "return updateds('" & txtdsn10.ClientID & "','" & txtpcn10.ClientID & "','" & txtdiff10.ClientID & "');")
        txtdsn5.Attributes.Add("onchange", "return updateds('" & txtdsn5.ClientID & "','" & txtpcn5.ClientID & "','" & txtdiff5.ClientID & "');")
        txtdsn2.Attributes.Add("onchange", "return updateds('" & txtdsn2.ClientID & "','" & txtpcn2.ClientID & "','" & txtdiff2.ClientID & "');")
        txtdsn1.Attributes.Add("onchange", "return updateds('" & txtdsn1.ClientID & "','" & txtpcn1.ClientID & "','" & txtdiff1.ClientID & "');")
        txtdsc5.Attributes.Add("onchange", "return updateds('" & txtdsc5.ClientID & "','" & txtpcc5.ClientID & "','" & txtdiffc5.ClientID & "');")
        txtdsc2.Attributes.Add("onchange", "return updateds('" & txtdsc2.ClientID & "','" & txtpcc2.ClientID & "','" & txtdiffc2.ClientID & "');")
        txtdsc1.Attributes.Add("onchange", "return updateds('" & txtdsc1.ClientID & "','" & txtpcc1.ClientID & "','" & txtdiffc1.ClientID & "');")
        txtdsc50.Attributes.Add("onchange", "return updateds('" & txtdsc50.ClientID & "','" & txtpcc50.ClientID & "','" & txtdiffc50.ClientID & "');")
        txtdsc25.Attributes.Add("onchange", "return updateds('" & txtdsc25.ClientID & "','" & txtpcc25.ClientID & "','" & txtdiffc25.ClientID & "');")
        txtdsc010.Attributes.Add("onchange", "return updateds('" & txtdsc010.ClientID & "','" & txtpcc010.ClientID & "','" & txtdiffc010.ClientID & "');")
        txtdsc05.Attributes.Add("onchange", "return updateds('" & txtdsc05.ClientID & "','" & txtpcc05.ClientID & "','" & txtdiffc05.ClientID & "');")
        txtdsc01.Attributes.Add("onchange", "return updateds('" & txtdsc01.ClientID & "','" & txtpcc01.ClientID & "','" & txtdiffc01.ClientID & "');")
        txtdsc020.Attributes.Add("onchange", "return updateds('" & txtdsc020.ClientID & "','" & txtpcc020.ClientID & "','" & txtdiff020.ClientID & "');")


        txtpcn1000.Attributes.Add("onchange", "return updatepc('" & txtdsn1000.ClientID & "','" & txtpcn1000.ClientID & "','" & txtdiff1000.ClientID & "');")
        txtpcn500.Attributes.Add("onchange", "return updatepc('" & txtdsn500.ClientID & "','" & txtpcn500.ClientID & "','" & txtdiff500.ClientID & "');")
        txtpcn100.Attributes.Add("onchange", "return updatepc('" & txtdsn100.ClientID & "','" & txtpcn100.ClientID & "','" & txtdiff100.ClientID & "');")
        txtpcn50.Attributes.Add("onchange", "return updatepc('" & txtdsn50.ClientID & "','" & txtpcn50.ClientID & "','" & txtdiff50.ClientID & "');")
        txtpcn20.Attributes.Add("onchange", "return updatepc('" & txtdsn20.ClientID & "','" & txtpcn20.ClientID & "','" & txtdiff20.ClientID & "');")
        txtpcn10.Attributes.Add("onchange", "return updatepc('" & txtdsn10.ClientID & "','" & txtpcn10.ClientID & "','" & txtdiff10.ClientID & "');")
        txtpcn5.Attributes.Add("onchange", "return updatepc('" & txtdsn5.ClientID & "','" & txtpcn5.ClientID & "','" & txtdiff5.ClientID & "');")
        txtpcn2.Attributes.Add("onchange", "return updatepc('" & txtdsn2.ClientID & "','" & txtpcn2.ClientID & "','" & txtdiff2.ClientID & "');")
        txtpcn1.Attributes.Add("onchange", "return updatepc('" & txtdsn1.ClientID & "','" & txtpcn1.ClientID & "','" & txtdiff1.ClientID & "');")
        txtpcc5.Attributes.Add("onchange", "return updatepc('" & txtdsc5.ClientID & "','" & txtpcc5.ClientID & "','" & txtdiffc5.ClientID & "');")
        txtpcc2.Attributes.Add("onchange", "return updatepc('" & txtdsc2.ClientID & "','" & txtpcc2.ClientID & "','" & txtdiffc2.ClientID & "');")
        txtpcc1.Attributes.Add("onchange", "return updatepc('" & txtdsc1.ClientID & "','" & txtpcc1.ClientID & "','" & txtdiffc1.ClientID & "');")
        txtpcc50.Attributes.Add("onchange", "return updatepc('" & txtdsc50.ClientID & "','" & txtpcc50.ClientID & "','" & txtdiffc50.ClientID & "');")
        txtpcc25.Attributes.Add("onchange", "return updatepc('" & txtdsc25.ClientID & "','" & txtpcc25.ClientID & "','" & txtdiffc25.ClientID & "');")
        txtpcc010.Attributes.Add("onchange", "return updatepc('" & txtdsc010.ClientID & "','" & txtpcc010.ClientID & "','" & txtdiffc010.ClientID & "');")
        txtpcc05.Attributes.Add("onchange", "return updatepc('" & txtdsc05.ClientID & "','" & txtpcc05.ClientID & "','" & txtdiffc05.ClientID & "');")
        txtpcc01.Attributes.Add("onchange", "return updatepc('" & txtdsc01.ClientID & "','" & txtpcc01.ClientID & "','" & txtdiffc01.ClientID & "');")
        txtpcc020.Attributes.Add("onchange", "return updatepc('" & txtdsc020.ClientID & "','" & txtpcc020.ClientID & "','" & txtdiff020.ClientID & "');")

    End Sub
    Private Sub GetValues()
        Dim obj As New BrinksArya.BusinessLogicLayer.StopEntry
        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CDPStopColloection
        Dim ocomman As New BrinksArya.BusinessLogicLayer.Common
        Try
            obj.WhereClause = " where cdpid =" & CpdId & ""
            itm = obj.GetCDPStop(False)
            txtcdpid.Text = itm(0).cdpid
            Me.txtremarks.Text = itm(0).remarks
            'txtAddnInfo1.Text = itm(0).additionalinfo1
            'txtAddnInfo2.Text = itm(0).additionalinfo2
            'txtAddnInfo3.Text = itm(0).additionalinfo3
            'txtAddnInfo4.Text = itm(0).additionalinfo4
            'txtAddnInfo5.Text = itm(0).additionalinfo5
            Call BindBranch()
            ddlbranchname.ClearSelection()
            If Not ddlbranchname.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranchname.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            Call BindBillToCustomer(itm(0).branchid)

            If Not ddlbillcust.Items.FindByValue(itm(0).billtocustomerid) Is Nothing Then
                ddlbillcust.Items.FindByValue(itm(0).billtocustomerid).Selected = True
            End If
            Call BindCustomers(itm(0).branchid, itm(0).billtocustomerid)
            If Not ddlcitcustomer.Items.FindByValue(itm(0).customerid) Is Nothing Then
                ddlcitcustomer.Items.FindByValue(itm(0).customerid).Selected = True
            End If
            Call BindStops(itm(0).branchid, itm(0).customerid, itm(0).billtocustomerid, "", True)

            If Not Me.ddlstop.Items.FindByValue(itm(0).stopid) Is Nothing Then
                Me.ddlstop.Items.FindByValue(itm(0).stopid).Selected = True
            End If

            Call BindCurrency()
            If Not Me.ddlCurrency.Items.FindByText(itm(0).currency) Is Nothing Then
                Me.ddlCurrency.Items.FindByText(itm(0).currency).Selected = True
            End If
            txtdate.Text = ocomman.getBritishFormatDate(itm(0).pickupdate)
            txtsealno.Text = itm(0).sealno
            txtchallanno.Text = itm(0).challanno
            txtscratchcno.Text = itm(0).scratchcardno
            txtdslipno.Text = itm(0).depslipno
            txtdsn1000.Text = itm(0).dsn1000
            txtdsn500.Text = itm(0).dsn500
            txtdsn100.Text = itm(0).dsn100
            txtdsn50.Text = itm(0).dsn50
            txtdsn20.Text = itm(0).dsn20
            txtdsn10.Text = itm(0).dsn10
            txtdsn5.Text = itm(0).dsn5
            txtdsn2.Text = itm(0).dsn2
            txtdsn1.Text = itm(0).dsn1
            txtpcn1000.Text = itm(0).pcn1000
            txtpcn500.Text = itm(0).pcn500
            txtpcn100.Text = itm(0).pcn100
            txtpcn50.Text = itm(0).pcn50
            txtpcn20.Text = itm(0).pcn20
            txtpcn10.Text = itm(0).pcn10
            txtpcn5.Text = itm(0).pcn5
            txtpcn2.Text = itm(0).pcn2
            txtpcn1.Text = itm(0).pcn1
            cbcounted.Checked = itm(0).iscounted

            Call CalculateNote()

            cbcoins.Checked = itm(0).iscoinentry

            If cbcoins.Checked = True Then
                'Me.divcoins.Visible = True

                txtdsc5.Text = itm(0).dsc5
                txtdsc2.Text = itm(0).dsc2
                txtdsc1.Text = itm(0).dsc1
                txtdsc50.Text = itm(0).dsc50
                txtdsc25.Text = itm(0).dsc25
                txtdsc010.Text = itm(0).dsc010
                txtdsc05.Text = itm(0).dsc05
                txtdsc01.Text = itm(0).dsc01
                txtdsc020.Text = itm(0).dsc020

                txtpcc5.Text = itm(0).pcc5
                txtpcc2.Text = itm(0).pcc2
                txtpcc1.Text = itm(0).pcc1
                txtpcc50.Text = itm(0).pcc50
                txtpcc25.Text = itm(0).pcc25
                txtpcc010.Text = itm(0).pcc010
                txtpcc05.Text = itm(0).pcc05
                txtpcc01.Text = itm(0).pcc01
                txtpcc020.Text = itm(0).pcc020

                Call CalculateCoin()
            Else
                'Me.divcoins.Visible = False
            End If

        Catch ex As Exception
            Call TrapError(ex)
        Finally
            obj = Nothing
            itm = Nothing
        End Try
    End Sub

    Sub CalculateDiff(ByVal ds As TextBox, ByVal pc As TextBox, ByVal diff As TextBox)
        diff.Text = IIf(pc.Text.Trim = "", 0, pc.Text.Trim) - IIf(ds.Text.Trim = "", 0, ds.Text.Trim)
    End Sub
    Sub CalculateNote()
        CalculateDiff(txtdsn1000, txtpcn1000, txtdiff1000)
        CalculateDiff(txtdsn500, txtpcn500, txtdiff500)
        CalculateDiff(txtdsn100, txtpcn100, txtdiff100)
        CalculateDiff(txtdsn50, txtpcn50, txtdiff50)
        CalculateDiff(txtdsn20, txtpcn20, txtdiff20)
        CalculateDiff(txtdsn10, txtpcn10, txtdiff10)
        CalculateDiff(txtdsn5, txtpcn5, txtdiff5)
        CalculateDiff(txtdsn2, txtpcn2, txtdiff2)
        CalculateDiff(txtdsn1, txtpcn1, txtdiff1)

        txtdsnote.Text = (Convert.ToInt64(IIf(txtdsn1000.Text.Trim = "", 0, txtdsn1000.Text.Trim)) + Convert.ToInt64(IIf(txtdsn500.Text.Trim = "", 0, txtdsn500.Text.Trim)) + Convert.ToInt64(IIf(txtdsn100.Text = "", 0, txtdsn100.Text.Trim)) + Convert.ToInt64(IIf(txtdsn50.Text.Trim = "", 0, txtdsn50.Text.Trim)) + Convert.ToInt64(IIf(txtpcn20.Text.Trim = "", 0, txtpcn20.Text.Trim)) + Convert.ToInt64(IIf(txtdsn10.Text.Trim = "", 0, txtdsn10.Text.Trim)) + Convert.ToInt64(IIf(txtdsn5.Text.Trim = "", 0, txtdsn5.Text.Trim)) + Convert.ToInt64(IIf(txtdsn2.Text.Trim = "", 0, txtdsn2.Text.Trim)) + Convert.ToInt64(IIf(txtdsn1.Text.Trim = "", 0, txtdsn1.Text.Trim)))
        txtpcnote.Text = (Convert.ToInt64(IIf(txtpcn1000.Text.Trim = "", 0, txtpcn1000.Text.Trim)) + Convert.ToInt64(IIf(txtpcn500.Text.Trim = "", 0, txtpcn500.Text.Trim)) + Convert.ToInt64(IIf(txtpcn100.Text.Trim = "", 0, txtpcn100.Text.Trim)) + Convert.ToInt64(IIf(txtpcn50.Text.Trim = "", 0, txtpcn50.Text.Trim)) + Convert.ToInt64(IIf(txtpcn20.Text.Trim = "", 0, txtpcn20.Text.Trim)) + Convert.ToInt64(IIf(txtpcn10.Text.Trim = "", 0, txtpcn10.Text.Trim)) + Convert.ToInt64(IIf(txtpcn5.Text.Trim = "", 0, txtpcn5.Text.Trim)) + Convert.ToInt64(IIf(txtpcn2.Text.Trim = "", 0, txtpcn2.Text.Trim)) + Convert.ToInt64(IIf(txtpcn1.Text.Trim = "", 0, txtpcn1.Text.Trim)))
        txtdiffnote.Text = Convert.ToDouble(IIf(txtpcnote.Text.Trim = "", 0, txtpcnote.Text.Trim)) - Convert.ToDouble(IIf(txtdsnote.Text.Trim = "", 0, txtdsnote.Text.Trim))

        txtdsnoteamt.Text = (IIf(txtdsn1000.Text.Trim = "", 0, txtdsn1000.Text.Trim) * 1000 + IIf(txtdsn500.Text.Trim = "", 0, txtdsn500.Text.Trim) * 500 + IIf(txtdsn100.Text.Trim = "", 0, txtdsn100.Text.Trim) * 100 + IIf(txtdsn50.Text.Trim = "", 0, txtdsn50.Text.Trim) * 50 + IIf(txtdsn20.Text.Trim = "", 0, txtdsn20.Text.Trim) * 20 + IIf(txtdsn10.Text.Trim = "", 0, txtdsn10.Text.Trim) * 10 + IIf(txtdsn5.Text.Trim = "", 0, txtdsn5.Text.Trim) * 5 + IIf(txtdsn2.Text.Trim = "", 0, txtdsn2.Text.Trim) * 2 + IIf(txtdsn1.Text.Trim = "", 0, txtdsn1.Text.Trim) * 1)
        txtpcnoteamt.Text = (IIf(txtpcn1000.Text.Trim = "", 0, txtpcn1000.Text.Trim) * 1000 + IIf(txtpcn500.Text.Trim = "", 0, txtpcn500.Text.Trim) * 500 + IIf(txtpcn100.Text.Trim = "", 0, txtpcn100.Text.Trim) * 100 + IIf(txtpcn50.Text.Trim = "", 0, txtpcn50.Text.Trim) * 50 + IIf(txtpcn20.Text.Trim = "", 0, txtpcn20.Text.Trim) * 20 + IIf(txtpcn10.Text.Trim = "", 0, txtpcn10.Text.Trim) * 10 + IIf(txtpcn5.Text.Trim = "", 0, txtpcn5.Text.Trim) * 5 + IIf(txtpcn2.Text.Trim = "", 0, txtpcn2.Text.Trim) * 2 + IIf(txtpcn1.Text.Trim = "", 0, txtpcn1.Text.Trim) * 1)
        txtdiffnoteamt.Text = Convert.ToDouble(IIf(txtpcnoteamt.Text.Trim = "", 0, txtpcnoteamt.Text.Trim)) - Convert.ToDouble(IIf(txtdsnoteamt.Text.Trim = "", 0, txtdsnoteamt.Text.Trim))

        txtdstotalamt.Text = IIf(txtdsnoteamt.Text.Trim = "", 0, txtdsnoteamt.Text.Trim)
        txtpctotalamt.Text = IIf(txtpcnoteamt.Text.Trim = "", 0, txtpcnoteamt.Text.Trim)
        txtdifftotal.Text = IIf(txtdiffnoteamt.Text.Trim = "", 0, txtdiffnoteamt.Text.Trim)
    End Sub
    Sub CalculateCoin()
        CalculateDiff(txtdsc5, txtpcc5, txtdiffc5)
        CalculateDiff(txtdsc2, txtpcc2, txtdiffc2)
        CalculateDiff(txtdsc1, txtpcc1, txtdiffc1)
        CalculateDiff(txtdsc50, txtpcc50, txtdiffc50)
        CalculateDiff(txtdsc25, txtpcc25, txtdiffc25)
        CalculateDiff(txtdsc020, txtpcc020, txtdiff020)
        CalculateDiff(txtdsc010, txtpcc010, txtdiffc010)
        CalculateDiff(txtdsc05, txtpcc05, txtdiffc05)
        CalculateDiff(txtdsc01, txtpcc01, txtdiffc01)

        txtdscoins.Text = (Convert.ToInt64(IIf(txtdsc5.Text.Trim = "", 0, txtdsc5.Text.Trim)) + Convert.ToInt64(IIf(txtdsc2.Text.Trim = "", 0, txtdsc2.Text.Trim)) + Convert.ToInt64(IIf(txtdsc1.Text.Trim = "", 0, txtdsc1.Text.Trim)) + Convert.ToInt64(IIf(txtdsc50.Text.Trim = "", 0, txtdsc50.Text.Trim)) + Convert.ToInt64(IIf(txtdsc25.Text.Trim = "", 0, txtdsc25.Text.Trim)) + Convert.ToInt64(IIf(txtdsc010.Text.Trim = "", 0, txtdsc010.Text.Trim)) + Convert.ToInt64(IIf(txtdsc05.Text.Trim = "", 0, txtdsc05.Text.Trim)) + Convert.ToInt64(IIf(txtdsc01.Text.Trim = "", 0, txtdsc01.Text.Trim)) + Convert.ToInt64(IIf(txtdsc020.Text.Trim = "", 0, txtdsc020.Text.Trim)))
        txtpccoins.Text = (Convert.ToInt64(IIf(txtpcc5.Text.Trim = "", 0, txtpcc5.Text.Trim)) + Convert.ToInt64(IIf(txtpcc2.Text.Trim = "", 0, txtpcc2.Text.Trim)) + Convert.ToInt64(IIf(txtpcc1.Text.Trim = "", 0, txtpcc1.Text.Trim)) + Convert.ToInt64(IIf(txtpcc50.Text.Trim = "", 0, txtpcc50.Text.Trim)) + Convert.ToInt64(IIf(txtpcc25.Text.Trim = "", 0, txtpcc25.Text.Trim)) + Convert.ToInt64(IIf(txtpcc010.Text.Trim = "", 0, txtpcc010.Text.Trim)) + Convert.ToInt64(IIf(txtpcc05.Text.Trim = "", 0, txtpcc05.Text.Trim)) + Convert.ToInt64(IIf(txtpcc01.Text.Trim = "", 0, txtpcc01.Text.Trim)) + Convert.ToInt64(IIf(txtpcc020.Text.Trim = "", 0, txtpcc020.Text.Trim)))
        txtdiffcoins.Text = Convert.ToDouble(IIf(txtpccoins.Text.Trim = "", 0, txtpccoins.Text.Trim)) - Convert.ToDouble(IIf(txtdscoins.Text.Trim = "", 0, txtdscoins.Text.Trim))

        txtdscoinsamt.Text = (IIf(txtdsc5.Text.Trim = "", 0, txtdsc5.Text.Trim) * 5 + IIf(txtdsc2.Text.Trim = "", 0, txtdsc2.Text.Trim) * 2 + IIf(txtdsc1.Text.Trim = "", 0, txtdsc1.Text.Trim) * 1 + IIf(txtdsc50.Text.Trim = "", 0, txtdsc50.Text.Trim) * 0.5 + IIf(txtdsc25.Text.Trim = "", 0, txtdsc25.Text.Trim) * 0.25 + IIf(txtdsc010.Text.Trim = "", 0, txtdsc010.Text.Trim) * 0.1 + IIf(txtdsc05.Text.Trim = "", 0, txtdsc05.Text.Trim) * 0.05 + IIf(txtdsc01.Text.Trim = "", 0, txtdsc01.Text.Trim) * 0.01 + IIf(txtdsc020.Text.Trim = "", 0, txtdsc020.Text.Trim) * 0.2)
        txtpccoinsamt.Text = (IIf(txtpcc5.Text.Trim = "", 0, txtpcc5.Text.Trim) * 5 + IIf(txtpcc2.Text.Trim = "", 0, txtpcc2.Text.Trim) * 2 + IIf(txtpcc1.Text.Trim = "", 0, txtpcc1.Text.Trim) * 1 + IIf(txtpcc50.Text.Trim = "", 0, txtpcc50.Text.Trim) * 0.5 + IIf(txtpcc25.Text.Trim = "", 0, txtpcc25.Text.Trim) * 0.25 + IIf(txtpcc010.Text.Trim = "", 0, txtpcc010.Text.Trim) * 0.1 + IIf(txtpcc05.Text.Trim = "", 0, txtpcc05.Text.Trim) * 0.05 + IIf(txtpcc01.Text.Trim = "", 0, txtpcc01.Text.Trim) * 0.01 + IIf(txtpcc020.Text.Trim = "", 0, txtpcc020.Text.Trim) * 0.2)
        txtdiffcoinsamt.Text = Convert.ToDouble(IIf(txtpccoinsamt.Text.Trim = "", 0, txtpccoinsamt.Text.Trim)) - Convert.ToDouble(IIf(txtdscoinsamt.Text.Trim = "", 0, txtdscoinsamt.Text.Trim))

        txtdstotalamt.Text = Convert.ToDouble(IIf(txtdsnoteamt.Text.Trim = "", 0, txtdsnoteamt.Text.Trim)) + Convert.ToDouble(IIf(txtdscoinsamt.Text.Trim = "", 0, txtdscoinsamt.Text.Trim))
        txtpctotalamt.Text = Convert.ToDouble(IIf(txtpcnoteamt.Text.Trim = "", 0, txtpcnoteamt.Text.Trim)) + Convert.ToDouble(IIf(txtpccoinsamt.Text.Trim = "", 0, txtpccoinsamt.Text.Trim))
        txtdifftotal.Text = Convert.ToDouble(IIf(txtdiffnoteamt.Text.Trim = "", 0, txtdiffnoteamt.Text.Trim)) + Convert.ToDouble(IIf(txtdiffcoinsamt.Text.Trim = "", 0, txtdiffcoinsamt.Text.Trim))
    End Sub
    Protected Sub lbsubmitdup_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmitdup.ServerClick
        SaveStop(False)
    End Sub
    Protected Sub btnno_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnno.ServerClick
        lbsubmit.Visible = True
        lbsubmitdup.Visible = False
        btnno.Visible = False
        If IsEdit = 2 Then
            btntoadd.Visible = True
        Else
            btntoadd.Visible = False
        End If
    End Sub
    Protected Sub btntoadd_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btntoadd.ServerClick
        txtisedit.Text = "0"
        lbltitle.Text = "You are Adding Stop Entry"
        btntoadd.Visible = False
        btnno.Visible = False
        lbsubmitdup.Visible = False
        SwitchToAddMode(True)
    End Sub
    Sub SwitchToAddMode(ByVal branch As Boolean)
        Dim ocomman As New BrinksArya.BusinessLogicLayer.Common
        If branch = True Then
            BindBranch()
            BindCustomers(-1, -1)
            BindStops(-1, -1, -1, -1, False)
        End If

        txtdate.Text = ocomman.getBritishFormatDate(Now.Date)
        txtsealno.Text = ""
        txtchallanno.Text = ""
        txtdslipno.Text = ""
        txtdsn1000.Text = ""
        txtdsn500.Text = ""
        txtdsn100.Text = ""
        txtdsn50.Text = ""
        txtdsn20.Text = ""
        txtdsn10.Text = ""
        txtdsn5.Text = ""
        txtdsn2.Text = ""
        txtdsn1.Text = ""
        txtpcn1000.Text = ""
        txtpcn500.Text = ""
        txtpcn100.Text = ""
        txtpcn50.Text = ""
        txtpcn20.Text = ""
        txtpcn10.Text = ""
        txtpcn5.Text = ""
        txtpcn2.Text = ""
        txtpcn1.Text = ""
        txtdsc5.Text = ""
        txtdsc2.Text = ""
        txtdsc1.Text = ""
        txtdsc50.Text = ""
        txtdsc25.Text = ""
        txtdsc25.Text = ""
        txtdsc25.Text = ""
        txtpcc5.Text = ""
        txtpcc2.Text = ""
        txtpcc1.Text = ""
        txtpcc50.Text = ""
        txtpcc25.Text = ""
        txtdiff1000.Text = ""
        txtdiff500.Text = ""
        txtdiff100.Text = ""
        txtdiff50.Text = ""
        txtdiff20.Text = ""
        txtdiff10.Text = ""
        txtdiff5.Text = ""
        txtdiff2.Text = ""
        txtdiff1.Text = ""
        txtdiffc5.Text = ""
        txtdiffc2.Text = ""
        txtdiffc1.Text = ""
        txtdiffc50.Text = ""
        txtdiffc25.Text = ""



        txtdsnote.Text = ""
        txtpcnote.Text = ""
        txtdiffnote.Text = ""

        txtdsnoteamt.Text = ""
        txtpcnoteamt.Text = ""
        txtdiffnoteamt.Text = ""

        txtdstotalamt.Text = ""
        txtpctotalamt.Text = ""
        txtdifftotal.Text = ""

        txtdscoins.Text = ""
        txtpccoins.Text = ""
        txtdiffcoins.Text = ""

        txtdscoinsamt.Text = ""
        txtpccoinsamt.Text = ""
        txtdiffcoinsamt.Text = ""

        txtdsc010.Text = ""
        txtpcc010.Text = ""
        txtdsc05.Text = ""
        txtpcc05.Text = ""
        txtdsc01.Text = ""
        txtpcc01.Text = ""
        txtdsc020.Text = ""
        txtpcc020.Text = ""
        'txtAddnInfo1.Text = ""
        'txtAddnInfo2.Text = ""
        'txtAddnInfo3.Text = ""
        'txtAddnInfo4.Text = ""
        'txtAddnInfo5.Text = ""


    End Sub
    Protected Sub btnnull_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnnull.Click
        SaveStop(False)
    End Sub
    Sub BindBilltoCustomer()
        Dim o As New BrinksArya.BusinessLogicLayer.BiilToCust
        ddlbillcust.DataSource = o.GetCdpBillCustomer(True)
        ddlbillcust.DataBind()
        o.Dispose()
    End Sub

    'Protected Sub ddlbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillcust.SelectedIndexChanged
    '    'BindCurrency(Branchid, CustomerID, BillCustid, "", False)
    'End Sub

    'Protected Sub ddlcitcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcitcustomer.SelectedIndexChanged
    '    BindCurrency(Branchid, CustomerID, BillCustid, "", False)
    'End Sub
End Class
