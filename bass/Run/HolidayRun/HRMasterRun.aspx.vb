Imports System.Data.SqlClient
Imports System.Data
Imports System
Imports System.Globalization
Imports BASS

Partial Class Run_HolidayRun_HRMasterRun
    Inherits System.Web.UI.Page
    Private Editflg As String
    Private viewFlag As Boolean = True
    Protected WithEvents cvetime As System.Web.UI.WebControls.CompareValidator

    Private dVal As Integer
    Private G_routeid As Integer = 0
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            'Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
            'ddlcustomer.Items.Insert(-1, "--Select--")
            If Not Page.IsPostBack Then
                lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" & _
                              "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" & _
                              "<font size=5 color=#ffffff face=Impact>Routing</font>&nbsp;" & _
                              "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                              "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                              "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " Server</font>"
                imglogo.ImageUrl = "~/Images/logo.gif"
                lblusername.Text = " " & Session("UserName")
                bindbranch()
                binBilltoCustomer()
                bindRunType()

                ddlcustomer.Items.Add("--Select--")
                ddlRunNo.Items.Add("--Select--")
                ddlDailyrun.Items.Add("--Select--")



                Dim objcomm As New BrinksArya.BusinessLogicLayer.Common

                Dim mrid As Integer = Request.QueryString("mid")
                GetMasterRunInfo(mrid)
                Dim dt As New DataTable
                dgMagrationatm.DataSource = dt
                dgMagrationatm.DataBind()
                ' bindSearchResult()
                BindMergedViewData()

            End If
        Catch ex As Exception
        End Try
    End Sub

    Sub GetMasterRunInfo(ByVal mrid As Integer)

        Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun

        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
        obj.WhereClause = " WHERE MR.masterrunid = " & mrid
        itm = obj.GetMasterRun_Holiday()
        Dim dayno As String = itm(0).dayno
        ddlday.Items.FindByValue(itm(0).dayno).Selected = True
        ddlBranch.Items.FindByValue(itm(0).branchid).Selected = True
        bindRunNo()
        ddlRunNo.Items.FindByText(itm(0).runno).Selected = True

    End Sub

    Sub bindbranch()
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.WhereClause = Session("BRANCH_IDS")
        ddlBranch.DataSource = Objbranch.Getbranch(True)
        ddlBranch.DataBind()
        Objbranch.Dispose()
    End Sub

    Protected Sub ddlBranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBranch.SelectedIndexChanged
        bindRunNo()
    End Sub

    Sub bindRunNo()
        Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Objdailyrun.runtypeid = 6
        Objdailyrun.branchid = ddlBranch.SelectedValue
        Objdailyrun.dayno = ddlday.SelectedValue

        ddlRunNo.DataSource = Objdailyrun.GetMergeRunNoDetails_Holiday() 'filteration of branch only
        ddlRunNo.Items.Remove("--Select--")
        ddlRunNo.DataValueField = "masterrunid"
        ddlRunNo.DataTextField = "runno"
        ddlRunNo.DataBind()
        ddlRunNo.Items.Insert(0, "--Select--")
    End Sub

    Sub binBilltoCustomer()
        Dim Objbillcustomer As New BASS.BrinksArya.BusinessLogicLayer.Customer
        ddlbillingcust.DataSource = Objbillcustomer.GetMergeBillToCustomerDetail()
        ddlbillingcust.DataBind()
        ddlbillingcust.Items.Insert(0, "--Select--")
    End Sub

    Protected Sub ddlbillingcust_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbillingcust.SelectedIndexChanged
        Dim Objcustomer As New BASS.BrinksArya.BusinessLogicLayer.Customer
        Objcustomer.WhereClause = "where branchid = " & ddlBranch.SelectedValue & "and billtocustomerid = " & ddlbillingcust.SelectedValue
        Dim ds As New DataSet
        ds = Objcustomer.GetMergeCustomerDetail()
        If ds.Tables.Count > 0 Then
            ddlcustomer.Items.Remove("--Select--")
            ddlcustomer.DataSource = ds
            ddlcustomer.DataBind()
            ddlcustomer.Items.Insert(0, "--Select--")
        End If
    End Sub

    Sub bindRunType()
        Dim Objruntype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        ddlRunType.DataSource = Objruntype.BindMergeRunType()
        ddlRunType.DataBind()
        'ddlRunType.Items.Insert(0, "--Select--")
    End Sub
    Sub bindmasterRunatm()
        Dim Objruntype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        If ddlBranch.SelectedIndex = 0 Then
            Objruntype.branchid = ddlBranch.SelectedIndex
        Else
            Objruntype.branchid = ddlBranch.SelectedValue
        End If

        If ddlRunType.SelectedIndex = 0 Then
            Objruntype.runtypeid = ddlRunType.SelectedValue
        Else
            Objruntype.runtypeid = ddlRunType.SelectedValue
        End If

        If ddlRunNo.SelectedIndex = 0 Then
            Objruntype.runno = ddlRunNo.SelectedIndex
        Else
            Objruntype.runno = ddlRunNo.SelectedValue
        End If

        If ddlDayNo.SelectedIndex = 0 Then
            Objruntype.dayno = ddlDayNo.SelectedIndex
        Else
            Objruntype.dayno = ddlDayNo.SelectedValue
        End If

        ddlDailyrun.DataSource = Objruntype.Getmasterrunatm()
        ddlDailyrun.DataBind()
        ddlDailyrun.Items.Insert(0, "--Select--")
    End Sub


    Sub bindServiceType(ByVal drop As DropDownList, ByVal servicegroupid As Integer, ByVal servicesubgroupid As Integer, ByVal ServiceTypeid As Integer)
        Dim ObjServicetype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        drop.DataSource = ObjServicetype.BindMergeServiceType(servicegroupid, servicesubgroupid)
        drop.DataBind()
        If ServiceTypeid = 9 Then
            drop.Items.FindByValue("9").Selected = True
        ElseIf ServiceTypeid = 169 Then
            drop.Items.FindByValue("169").Selected = True
        ElseIf ServiceTypeid = 205 Then
            drop.Items.FindByValue("205").Selected = True
        End If
        drop.Enabled = False

    End Sub

    Protected Sub ibsearch_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        bindSearchResult()
    End Sub

    Sub bindSearchResult()
        Dim ObjSearch As New BrinksArya.BusinessLogicLayer.AtmForMasterRun
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

        If ddlRunType.SelectedIndex = 0 Then
            ObjSearch.runtypeid = ddlRunType.SelectedIndex
        Else
            ObjSearch.runtypeid = ddlRunType.SelectedValue
        End If


        If ddlBranch.SelectedIndex = 0 Then
            ObjSearch.branchid = ddlBranch.SelectedIndex
        Else
            ObjSearch.branchid = ddlBranch.SelectedValue
        End If

        If ddlbillingcust.SelectedIndex = 0 Then
            ObjSearch.billtocustomer = ddlbillingcust.SelectedIndex
        Else
            ObjSearch.billtocustomer = ddlbillingcust.SelectedValue
        End If

        If ddlcustomer.SelectedIndex = 0 Then
            ObjSearch.customerid = ddlcustomer.SelectedIndex
        ElseIf ddlcustomer.SelectedIndex = -1 Then
            ObjSearch.customerid = 0
        Else
            ObjSearch.customerid = ddlcustomer.SelectedValue
        End If

        If ddlDailyrun.SelectedIndex = 0 Then
            ObjSearch.dailyrunid = ddlDailyrun.SelectedIndex
            Hdnmasterrunid.Value = 0
        Else
            ObjSearch.dailyrunid = ddlDailyrun.SelectedValue
            Hdnmasterrunid.Value = ddlDailyrun.SelectedValue
        End If

        If ddlmachinetype.SelectedIndex = 0 Then

            ObjSearch.AddedBy = ddlmachinetype.SelectedIndex
        Else

            ObjSearch.AddedBy = ddlmachinetype.SelectedValue

        End If


        ObjSearch.atmnumber = IIf(txtatmid.Text = "", "", txtatmid.Text)
        ObjSearch.customername = IIf(txtCustatm.Text = "", "", txtCustatm.Text)
        ' ObjSearch.runtypeid = 6
        ObjSearch.dayno = Me.ddlday.SelectedValue
        ObjSearch.routeid = 0
        Dim dt As DataTable
        dt = ObjSearch.BindMergeBranchSearch_Holiday()
        
        'If dt IsNot Nothing Then
        '    If dt.Rows.Count > 0 Then
        dgMagrationatm.DataSource = dt
        dgMagrationatm.DataBind()
        btnsubmit.Visible = True
        Button1.Visible = True
        '    End If


        'End If
    End Sub

    Sub BindMergedViewData()
        Dim ObjSearchView As New BrinksArya.BusinessLogicLayer.DailyRun
        Dim dtview As DataSet
        ObjSearchView.dailyrunid = ddlRunNo.SelectedValue
        dtview = ObjSearchView.BindMergeBranchSearchView_Holiday()

        If dtview.Tables.Count > 0 Then
            If dtview.Tables(0).Rows.Count Then
                dgMagrationViewatm.DataSource = dtview.Tables(0)
                dgMagrationViewatm.DataBind()
            Else
                dgMagrationViewatm.DataSource = Nothing
                dgMagrationViewatm.DataBind()
            End If
        Else
            dgMagrationViewatm.DataSource = Nothing
            dgMagrationViewatm.DataBind()
        End If
    End Sub

    Protected Sub dgMagrationatm_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgMagrationatm.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim ddlService As DropDownList = CType(e.Item.Cells(6).FindControl("ddlServicetype"), DropDownList)
            Dim Hdnmachinetype As HiddenField = CType(e.Item.FindControl("HdnMachinetype"), HiddenField)

            If Hdnmachinetype.Value = "1" Then
                bindServiceType(ddlService, 5, 3, 9)
            ElseIf Hdnmachinetype.Value = "5" Then
                bindServiceType(ddlService, 19, 34, 169)
            ElseIf Hdnmachinetype.Value = "6" Then
                bindServiceType(ddlService, 20, 37, 205)

            End If


        End If
    End Sub

    'Protected Sub btnApplytoAll_Click(sender As Object, e As System.EventArgs) Handles btnApplytoAll.Click
    '    Try
    '        If dgMagrationatm.Items.Count > 0 Then
    '            Dim item As DataGridItem

    '            For Each item In dgMagrationatm.Items
    '                Dim ddl As DropDownList = item.FindControl("ddlgrdAtmOfficer")
    '                ddl.SelectedValue = ddlATMOfficer.SelectedValue
    '            Next
    '        End If
    '    Catch ex As Exception
    '    End Try
    'End Sub

    'Protected Sub ddlATMOfficer_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlATMOfficer.SelectedIndexChanged
    '    If ddlATMOfficer.SelectedIndex = 0 Then
    '        btnApplytoAll.Enabled = False

    '    Else
    '        btnApplytoAll.Enabled = True
    '    End If
    'End Sub

    Protected Sub btnsubmit_Click(sender As Object, e As System.EventArgs) Handles btnsubmit.Click

        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(2) {New DataColumn("MasterRunId", GetType(String)), New DataColumn("AtmId", GetType(String)), New DataColumn("servicetypeid", GetType(Integer))})
        For Each datalistitem In dgMagrationatm.Items

            Dim CB As CheckBox
            CB = datalistitem.FindControl("cbatm")
            If CB.Checked = True Then
                Dim ddlServicetype As DropDownList = datalistitem.FindControl("ddlServicetype")
                
                ddlServicetype.SelectedValue = ddlServicetype.SelectedValue
                Dim hndAtmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmid"), HiddenField)

                Dim servicetypeid, atmid As Integer
                Dim masterrunid As String

                servicetypeid = ddlServicetype.SelectedValue
                atmid = hndAtmid.Value
                masterrunid = ddlRunNo.SelectedValue
                dt.Rows.Add(masterrunid, atmid, servicetypeid)
            End If
        Next
        If dt.Rows.Count = 0 Then
            ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Atleast select 1 ATM');", True)
        End If

        Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        If (dt.Rows.Count > 0) Then
            If btnsubmit.Text = "Submit" Then
                Objdailyrun.AddedBy = Session("UserId")
                Objdailyrun.dt = dt
                Objdailyrun.iscompleted = 1
                Objdailyrun.dailyrunid = ddlRunNo.SelectedValue
                Objdailyrun.oldmasterrunatmid = Hdnmasterrunid.Value
                Objdailyrun.InsertAtmInMergedRoute_HolidayRun()
            End If
        End If

        bindSearchResult()
        BindMergedViewData()
    End Sub

    Protected Sub ddlRunNo_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlRunNo.SelectedIndexChanged
        ' bindSearchResult()
        ' BindMergedViewData()
        Dim dt As New DataTable
        dgMagrationatm.DataSource = dt
        dgMagrationatm.DataBind()

        dgMagrationViewatm.DataSource = dt
        dgMagrationViewatm.DataBind()



    End Sub

    Protected Sub dgMagrationViewatm_ItemCommand(source As Object, e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMagrationViewatm.ItemCommand
        If e.CommandName = "Delete" Then
            Dim Atmid As HiddenField = CType(e.Item.FindControl("hndAtmidView"), HiddenField)
            Dim MasterRunId As HiddenField = CType(e.Item.FindControl("hndDailyRunId"), HiddenField)
            Dim masterrunatmid As HiddenField = CType(e.Item.FindControl("hndDailyRunAtmId"), HiddenField)

            Dim ObjServicetype As New BASS.BrinksArya.BusinessLogicLayer.MasterRun

            ObjServicetype.runtypeid = masterrunatmid.Value
            ObjServicetype.atmids = Atmid.Value
            ObjServicetype.masterrunid = MasterRunId.Value
            ObjServicetype.AddedBy = Session("UserId")

            ObjServicetype.DeleteAtmFromMasterRun_Holiday()
            bindSearchResult()
            BindMergedViewData()
        End If
        
    End Sub

    Protected Sub ddlday_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlday.SelectedIndexChanged


        bindRunNo()

    End Sub

    Protected Sub ddlDayNo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDayNo.SelectedIndexChanged


        bindmasterRunatm()

    End Sub
End Class
