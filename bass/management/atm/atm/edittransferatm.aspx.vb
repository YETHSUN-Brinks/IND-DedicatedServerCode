Imports System.Text
Namespace BASS
    Public Class edittransferatm
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean = True
        Private dval, approve_flg As Integer
        Private bid, atmid As Integer
        Private atmno As String
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents panel2 As System.Web.UI.WebControls.Panel
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtcostctr As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlcustomer As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlcompany As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtmhlocknumber As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator21 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlsecurity As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlstatus1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Textbox1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtatmndescr As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtsystem As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator27 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rbmhlock As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbsnglock As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbfixed As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbroute As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton1 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton2 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton3 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton9 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton10 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton11 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton12 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Textbox4 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Dropdownlist8 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents rvreszone As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rfvsdt As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetVal As Long
            Master.Page.Title = "Edit Transfer Atm"
            Try
                If Not Page.IsPostBack Then

                    Me.ddlbranch.Focus()
                    BindBranch()
                    BindCust(-1)
                    BindLocation(-1)
                    BindLandmark(-1)
                    BindCountry()
                    bindzone()
                    bindstate()
                    bindcity()
                    BindRoute(-1)
                    BindAtm(-1)
                    bindatmmodel()
                    BindResZone(-1)
                    BindAtmSeries(-1)
                    BindSwitch()
                    BindSite()
                    BindManu()
                    BindTechCo()
                    BindAlarmCo()
                    BindStatus()
                    BindService()
                    BindTimeZone()
                    BindMachine()
                    BindReason()
                    'disablelock()
                    ddlcountry.ClearSelection()
                    If Not ddlcountry.Items.FindByValue(Session("countryid")) Is Nothing Then
                        ddlcountry.Items.FindByValue(Session("countryid")).Selected = True
                    End If

                    If Not ddlstatus.Items.FindByValue(ConfigurationManager.AppSettings("TakenOver")) Is Nothing Then
                        ddlstatus.Items.FindByValue(ConfigurationManager.AppSettings("TakenOver")).Selected = True
                    End If

                    If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                        lbapprove.Visible = False
                    End If
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegistercloseScript()
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atm.aspx")


                    If RetVal > 0 Then
                        txtstatusdate.Attributes.Add("onBlur", DATE_CHECK + "('txtstatusdate','Taken Over');")
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        getDDlValue()
                        Me.rbumhlock.Attributes.Add("onClick", "getLock();")
                        Me.rbufixed.Attributes.Add("onClick", "getLock();")
                        Me.rbusnglock.Attributes.Add("onClick", "getLock();")
                        Me.rbrouter.Attributes.Add("onClick", "getLock();")
                        Me.rbroutef.Attributes.Add("onClick", "getLock();")
                        Me.cbislower.Attributes.Add("onClick", "getLowerLock();")
                        Me.rblmhlock.Attributes.Add("onClick", "getLower();")
                        Me.rblsnglock.Attributes.Add("onClick", "getLower();")
                        Me.rblfixed.Attributes.Add("onClick", "getLower();")
                        Me.rblroutef.Attributes.Add("onClick", "getLower();")
                        Me.rblrouter.Attributes.Add("onClick", "getLower();")
                        Me.lbsubmit.Attributes.Add("onClick", "return getLowerNumber();")
                        Me.lbSave.Attributes.Add("onClick", "return getLowerNumber();")
                        Me.lbapprove.Attributes.Add("onClick", "return getLowerNumber();")
                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                'bid = Request.QueryString("bid")
                                'atmno = Request.QueryString("atmno")
                                ''atmid = Request.QueryString("atmid")
                                'Me.txtatmcode.Text = atmno
                                'Me.ddlcachbranch.Items.FindByValue(bid).Selected = True
                                'Me.ddlbranch.Items.FindByValue(bid).Selected = True
                                bindzone()
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying ATM Information"
                                bindzone()
                                GetValues()
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else

                        ViewFlag = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try

        End Sub
        Sub BindReason()
            Dim objreason As New BASS.BrinksArya.BusinessLogicLayer.atmReason
            ddlreason.DataSource = objreason.Get_atmReason(True)
            ddlreason.DataBind()
            objreason.Dispose()
        End Sub
        Sub getDDlValue()
            ddlcachbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlloc.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlland.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlcountry.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlzone.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlstate.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlcity.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlroute.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlrzone.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlatm.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlatmmodel.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

            ddlmseries.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlmac.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlnetwork.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

            ddlmanu.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddltech.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlalarmcompany.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

            ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlsite.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

            ddlservice.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddltimezone.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

            ddlreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('../../atm/atr/atmtransfer.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.AtmCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                objatm.WhereClause = " where atmid=" & Request.QueryString("id")
                itm = objatm.GetAtm()

                'If Not ddlbranch.Items.FindByValue(itm(0).flmbranchid) Is Nothing Then
                '    ddlbranch.Items.FindByValue(itm(0).flmbranchid).Selected = True
                'End If
                If Not ddlbranch.Items.FindByValue(Request.QueryString("tobid")) Is Nothing Then
                    ddlbranch.Items.FindByValue(Request.QueryString("tobid")).Selected = True
                End If

                If Not ddlcachbranch.Items.FindByValue(Request.QueryString("tobid")) Is Nothing Then
                    ddlcachbranch.Items.FindByValue(Request.QueryString("tobid")).Selected = True
                End If

                If Not ddlreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                    ddlreason.Items.FindByValue(itm(0).reasonid).Selected = True
                End If
                BindCust(Request.QueryString("tobid"))
                ddlcust.ClearSelection()
                If Not ddlcust.Items.FindByValue(itm(0).customerid) Is Nothing Then
                    ddlcust.Items.FindByValue(itm(0).customerid).Selected = True
                End If

                txtatmcode.Text = itm(0).atmnumber
                txtaddress.Text = itm(0).atmaddress

                BindLocation(Request.QueryString("tobid"))
                If Not ddlloc.Items.FindByValue(itm(0).locationid) Is Nothing Then
                    ddlloc.Items.FindByValue(itm(0).locationid).Selected = True
                End If

                BindLandmark(itm(0).locationid)
                ddlland.ClearSelection()
                If Not ddlland.Items.FindByValue(itm(0).landmarkid) Is Nothing Then
                    ddlland.Items.FindByValue(itm(0).landmarkid).Selected = True
                End If

                ddlcountry.ClearSelection()
                If Not ddlcountry.Items.FindByValue(itm(0).countryid) Is Nothing Then
                    ddlcountry.Items.FindByValue(itm(0).countryid).Selected = True
                End If

                If ddlcountry.Items.Count > 1 Then
                    bindzone()
                    'ddlzone.SelectedValue = itm(0).zoneid
                    ddlzone.ClearSelection()
                    If Not ddlzone.Items.FindByValue(itm(0).zoneid) Is Nothing Then
                        ddlzone.Items.FindByValue(itm(0).zoneid).Selected = True
                    End If
                    If ddlzone.Items.Count > 1 Then
                        bindstate()
                        ddlstate.ClearSelection()
                        If Not ddlstate.Items.FindByValue(itm(0).stateid) Is Nothing Then
                            ddlstate.Items.FindByValue(itm(0).stateid).Selected = True
                        End If
                        'ddlstate.SelectedValue = itm(0).stateid
                        If ddlstate.Items.Count > 1 Then
                            bindcity()
                            ddlcity.ClearSelection()
                            If Not ddlcity.Items.FindByValue(itm(0).cityid) Is Nothing Then
                                ddlcity.Items.FindByValue(itm(0).cityid).Selected = True
                            End If
                            'ddlcity.SelectedValue = itm(0).cityid
                        End If
                    End If
                End If
                ddltimezone.ClearSelection()
                If ddltimezone.Items.Count > 1 Then ddltimezone.SelectedValue = itm(0).timezoneid

                txtpincode.Text = itm(0).pincode
                txttelephone.Text = itm(0).telephone
                txtfaxno.Text = itm(0).faxno

                Call BindRoute(Request.QueryString("tobid"))
                If Not ddlroute.Items.FindByValue(itm(0).routeid) Is Nothing Then
                    ddlroute.Items.FindByValue(itm(0).routeid).Selected = True
                End If

                Call BindResZone(itm(0).customerid)
                If Not ddlrzone.Items.FindByValue(itm(0).responsezoneid) Is Nothing Then
                    ddlrzone.Items.FindByValue(itm(0).responsezoneid).Selected = True
                End If

                txtbrdist.Text = itm(0).distkmfrombranch
                Call BindAtm(Request.QueryString("tobid"))
                'If Not ddlatm.Items.FindByValue(itm(0).nearestatmid) Is Nothing Then
                '    ddlatm.Items.FindByValue(itm(0).nearestatmid).Selected = True
                'End If
                If Not ddlatm.Items.FindByValue(Request.QueryString("oaid")) Is Nothing Then
                    ddlatm.Items.FindByValue(Request.QueryString("oaid")).Selected = True
                End If
                txtdist.Text = itm(0).nearestatmiddistkm

                If Not ddlatmmodel.Items.FindByValue(itm(0).atmmodelid) Is Nothing Then
                    ddlatmmodel.Items.FindByValue(itm(0).atmmodelid).Selected = True
                End If

                BindAtmSeries(itm(0).atmmodelid)
                ddlmseries.ClearSelection()
                If Not ddlmseries.Items.FindByValue(itm(0).atmmodelseriesid) Is Nothing Then
                    ddlmseries.Items.FindByValue(itm(0).atmmodelseriesid).Selected = True
                End If

                If Not ddlmac.Items.FindByValue(itm(0).atmmachinetypeid) Is Nothing Then
                    ddlmac.Items.FindByValue(itm(0).atmmachinetypeid).Selected = True
                End If

                If Not ddlnetwork.Items.FindByValue(itm(0).networkid) Is Nothing Then
                    ddlnetwork.Items.FindByValue(itm(0).networkid).Selected = True
                End If

                If Not ddlmanu.Items.FindByValue(itm(0).atmmanufacturerid) Is Nothing Then
                    ddlmanu.Items.FindByValue(itm(0).atmmanufacturerid).Selected = True
                End If

                If Not ddltech.Items.FindByValue(itm(0).techcompanyid) Is Nothing Then
                    ddltech.Items.FindByValue(itm(0).techcompanyid).Selected = True
                End If

                If Not ddlalarmcompany.Items.FindByValue(itm(0).alarmcompanyid) Is Nothing Then
                    ddlalarmcompany.Items.FindByValue(itm(0).alarmcompanyid).Selected = True
                End If

                If itm(0).alarm = 0 Then
                    alarmy.Checked = True
                Else
                    alarmn.Checked = True
                End If

                txtmsrno.Text = itm(0).machinesrno

                If Not ddlsite.Items.FindByValue(itm(0).atmsiteid) Is Nothing Then
                    ddlsite.Items.FindByValue(itm(0).atmsiteid).Selected = True
                End If

                If Not ddlservice.Items.FindByValue(itm(0).serviceid) Is Nothing Then
                    ddlservice.Items.FindByValue(itm(0).serviceid).Selected = True
                End If

                If Not ddltimezone.Items.FindByValue(itm(0).timezoneid) Is Nothing Then
                    ddltimezone.Items.FindByValue(itm(0).timezoneid).Selected = True
                End If

                ddlstatus.ClearSelection()
                If Not ddlstatus.Items.FindByValue(itm(0).statusid) Is Nothing Then
                    ddlstatus.Items.FindByValue(itm(0).statusid).Selected = True
                End If

                txtAlertMonitoredCall.Text = itm(0).alert_monitored_cell
                txtwithindays.Text = itm(0).within_days
                txtstatusdate.Text = objcommon.getBritishFormatDate(itm(0).takeoverdate)
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objatm.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        Sub BindSite()
            Dim objsite As New BASS.BrinksArya.BusinessLogicLayer.atmsite
            ddlsite.DataSource = objsite.Getatmsite(True)
            ddlsite.DataBind()
            objsite.Dispose()
        End Sub
        Sub BindStatus()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.status
            'ddlstatus.DataSource = objmanu.Getstatus(True)
            ddlstatus.DataSource = objmanu.Getallstatus(True)
            ddlstatus.DataBind()
            objmanu.Dispose()
        End Sub
        Sub BindMachine()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.atmMachineType
            'ddlstatus.DataSource = objmanu.Getstatus(True)
            ddlmac.DataSource = objmanu.GetatmMachineType(True)
            ddlmac.DataBind()
            objmanu.Dispose()
        End Sub
        Sub BindTimeZone()
            Dim objtzone As New BASS.BrinksArya.BusinessLogicLayer.timezone
            ddltimezone.DataSource = objtzone.Gettimezone(True)
            ddltimezone.DataBind()
            objtzone.Dispose()
        End Sub
        Sub BindService()
            Dim objserv As New BASS.BrinksArya.BusinessLogicLayer.servicetype
            ddlservice.DataSource = objserv.Getservicetype(True)
            ddlservice.DataBind()
            objserv.Dispose()
        End Sub
        Sub BindManu()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.AtmManufacturer
            ddlmanu.DataSource = objmanu.GetatmManufacturer(True)
            ddlmanu.DataBind()
            objmanu.Dispose()
        End Sub
        Sub BindSwitch()
            Dim objswt As New BASS.BrinksArya.BusinessLogicLayer.Network
            ddlnetwork.DataSource = objswt.Getnetwork(True)
            ddlnetwork.DataBind()
            objswt.Dispose()
        End Sub
        Sub BindTechCo()
            Dim objtech As New BASS.BrinksArya.BusinessLogicLayer.techCompany
            ddltech.DataSource = objtech.GettechCompany(True)
            ddltech.DataBind()
            objtech.Dispose()
        End Sub
        Sub BindAlarmCo()
            Dim objalarm As New BASS.BrinksArya.BusinessLogicLayer.alarmCompany
            ddlalarmcompany.DataSource = objalarm.GetalarmCompany(True)
            ddlalarmcompany.DataBind()
            objalarm.Dispose()
        End Sub
        Sub BindBranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            obj.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlcachbranch.DataSource = obj.Getbranch(True)
            ddlcachbranch.DataBind()
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub
        Sub BindAtm(ByVal branchid As Integer)
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            objatm.WhereClause = " where branchid = " & branchid '& " and statusid = 25" 'statusid=1
            ddlatm.DataSource = objatm.GetAtm(True)
            ddlatm.DataBind()
            objatm.Dispose()
        End Sub
        Sub BindResZone(ByVal custid As Integer)
            Dim objrzone As New BASS.BrinksArya.BusinessLogicLayer.custresponsezone

            objrzone.WhereClause = " where customerid =" & custid
            ddlrzone.DataSource = objrzone.GetCustResponseZone(True)
            ddlrzone.DataBind()
            objrzone.Dispose()
        End Sub
        Sub bindatmmodel()
            Dim objmodel As New BASS.BrinksArya.BusinessLogicLayer.atmModelC
            ddlatmmodel.DataSource = objmodel.Get_AtmModelData(True)
            ddlatmmodel.DataBind()
            objmodel.Dispose()
        End Sub
        Sub BindAtmSeries(ByVal modelid As Integer)
            Dim objser As New BASS.BrinksArya.BusinessLogicLayer.atmModelSeries
            objser.WhereClause = " where atmmodelid =" & modelid
            ddlmseries.DataSource = objser.Get_atmseriesData(True)
            ddlmseries.DataBind()
            objser.Dispose()
        End Sub
        Sub BindRoute(ByVal cashbranchid As Integer)
            'Dim objroute As New BASS.BrinksArya.BusinessLogicLayer.Route
            Dim objroute As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Try
                objroute.WhereClause = " where branchid = " & cashbranchid
                'ddlroute.DataSource = objroute.Get_Route(True)
                ddlroute.DataSource = objroute.Get_BranchRoute(True)
                ddlroute.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objroute.Dispose()
            End Try
        End Sub
        Private Sub bindzone()
            Dim strQuery As New StringBuilder
            Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'ddlzonename.ClearSelection()
                'ddlstatename.ClearSelection()
                'ddlcityname.ClearSelection()
                If Convert.ToInt32(ddlcountry.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=" & ObjCommon.StringHandler(ddlcountry.SelectedValue.ToString)) Else strQuery.Append(" and countryid =" & ObjCommon.StringHandler(ddlcountry.SelectedValue.ToString))
                    ddlzone.ClearSelection()
                    ddlstate.ClearSelection()
                    ddlcity.ClearSelection()
                Else
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=  " & -1) Else strQuery.Append(" and countryid =" & -1)
                End If

                Objzonename.WhereClause = strQuery.ToString
                ddlzone.DataSource = Objzonename.Get_zone(True)
                ddlzone.DataBind()

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objzonename.Dispose()
                ObjCommon.Dispose()
            End Try
        End Sub
        Private Sub ddlzone_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlzone.SelectedIndexChanged
            bindstate()
        End Sub

        Private Sub ddlcountry_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcountry.SelectedIndexChanged
            bindzone()
        End Sub

        Private Sub ddlstate_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlstate.SelectedIndexChanged
            bindcity()
        End Sub
        Sub bindzonename()
            Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
            Try
                ddlzone.DataSource = Objzonename.Get_zone(True)
                ddlzone.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objzonename.Dispose()
            End Try
        End Sub
        Sub bindcountryname()
            Dim Objcountryname As New BASS.BrinksArya.BusinessLogicLayer.country
            Try

                ddlcountry.DataSource = Objcountryname.Getcountry(True)
                ddlcountry.DataBind()

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objcountryname.Dispose()
            End Try
        End Sub
        Sub bindstatename()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            ddlstate.DataSource = Objstatename.Getstate(True)
            ddlstate.DataBind()
            Objstatename.Dispose()

        End Sub
        Sub bindcityname()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City

            ddlcity.DataSource = Objcityname.Getcity(True)
            ddlcity.DataBind()
            
            Objcityname.Dispose()

        End Sub
        Private Sub bindstate()
            Dim strQuery As New StringBuilder
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'ddlzonename.ClearSelection()

                If Convert.ToInt32(ddlcountry.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=" & ObjCommon.StringHandler(ddlcountry.SelectedValue.ToString)) Else strQuery.Append(" and countryid =" & ObjCommon.StringHandler(ddlcountry.SelectedValue.ToString))
                    ddlstate.ClearSelection()
                    ddlcity.ClearSelection()
                End If

                If Convert.ToInt32(ddlzone.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE zoneid=" & ObjCommon.StringHandler(ddlzone.SelectedValue.ToString)) Else strQuery.Append(" and zoneid =" & ObjCommon.StringHandler(ddlzone.SelectedValue.ToString))

                Else
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE zoneid=" & -1) Else strQuery.Append(" and zoneid =" & -1)
                End If

                Objstatename.WhereClause = strQuery.ToString
                ddlstate.DataSource = Objstatename.Getstate(True)
                ddlstate.DataBind()

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objstatename.Dispose()
                ObjCommon.Dispose()
            End Try
        End Sub
        Private Sub bindcity()
            Dim strQuery As New StringBuilder
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Convert.ToInt32(ddlstate.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & ObjCommon.StringHandler(ddlstate.SelectedValue.ToString)) Else strQuery.Append(" and stateid =" & ObjCommon.StringHandler(ddlstate.SelectedValue.ToString))
                    ddlcity.ClearSelection()
                Else
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & -1) Else strQuery.Append(" and stateid =" & -1)
                End If

                Objcityname.WhereClause = strQuery.ToString
                ddlcity.DataSource = Objcityname.Getcity(True)
                ddlcity.DataBind()

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objcityname.Dispose()
                ObjCommon.Dispose()
            End Try
        End Sub
        Sub BindCust(ByVal cashbranchid As Integer)
            'Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.Customer
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Try
                objcust.WhereClause = " where branchid =" & cashbranchid
                'ddlcust.DataSource = objcust.GetCustomer(True)
                ddlcust.DataSource = objcust.GetBranchCustomer(True)
                ddlcust.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcust.Dispose()
            End Try
        End Sub
        Sub BindCountry()
            Dim objcountry As New BASS.BrinksArya.BusinessLogicLayer.country
            ddlcountry.DataSource = objcountry.Getcountry(True)
            ddlcountry.DataBind()
            objcountry.Dispose()
        End Sub
        Sub BindLocation(ByVal cashbranchid As Integer)
            Dim objloc As New BASS.BrinksArya.BusinessLogicLayer.atmLocation
            objloc.WhereClause = " where branchid = " & cashbranchid
            '  ddlloc.DataSource = objloc.GetCitLocation(True)
            ddlloc.DataSource = objloc.Get_atmLocation(True)
            ddlloc.DataBind()
        End Sub
        Sub BindLandmark(ByVal locationid As Integer)
            Dim objland As New BASS.BrinksArya.BusinessLogicLayer.atmLandmark
            objland.WhereClause = " where locationid = " & locationid
            ddlland.DataSource = objland.Get_atmLandmark(True)
            ddlland.DataBind()
            objland.Dispose()
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)
            lbapprove.Visible = False
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approve_flg As Integer)

            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        objatm.bankid = ddlcust.SelectedItem.Value
                        objatm.atmnumber = txtatmcode.Text
                        objatm.atmaddress = txtaddress.Text
                        objatm.locationid = ddlloc.SelectedItem.Value
                        objatm.landmarkid = ddlland.SelectedItem.Value
                        objatm.cityid = ddlcity.SelectedItem.Value
                        If approve_flg = 1 Then
                            objatm.statusid = 2
                        Else
                            objatm.statusid = ddlstatus.SelectedItem.Value
                        End If
                        objatm.pincode = txtpincode.Text
                        objatm.telephone = txttelephone.Text
                        objatm.faxno = txtfaxno.Text
                        objatm.flmbranchid = ddlbranch.SelectedItem.Value
                        objatm.cashbranchid = ddlcachbranch.SelectedItem.Value
                        'objatm.responseareaid = 1 ' not in table
                        objatm.routeid = ddlroute.SelectedItem.Value
                        objatm.responsezoneid = ddlrzone.SelectedItem.Value
                        objatm.distkmfrombranch = txtbrdist.Text
                        objatm.nearestatmid = ddlatm.SelectedItem.Value
                        objatm.nearestatmiddistkm = txtdist.Text
                        'objatm.atmmodelid = ddlatmmodel.SelectedItem.Value
                        objatm.atmmodelseriesid = ddlmseries.SelectedItem.Value
                        objatm.atmmachinetypeid = ddlmac.SelectedItem.Value
                        objatm.networkid = ddlnetwork.SelectedItem.Value
                        objatm.atmmanufacturerid = ddlmanu.SelectedItem.Value
                        objatm.techcompanyid = ddltech.SelectedItem.Value
                        objatm.alarmcompanyid = ddlalarmcompany.SelectedItem.Value

                        If alarmy.Checked = True Then
                            objatm.alarm = 0 'alarm
                        ElseIf alarmn.Checked = True Then
                            objatm.alarm = 1 'alarm
                        End If
                        objatm.machinesrno = txtmsrno.Text
                        objatm.atmsiteid = ddlsite.SelectedItem.Value
                        objatm.serviceid = ddlservice.SelectedItem.Value
                        objatm.timezoneid = ddltimezone.SelectedItem.Value
                        objatm.alert_monitored_cell = txtAlertMonitoredCall.Text
                        objatm.within_days = txtwithindays.Text
                        objatm.takeoverdate = objcommon.GetUSFormatDate(txtstatusdate.Text)
                        objatm.effectivedate = objcommon.GetUSFormatDate(txtstatusdate.Text) 'not on the screen
                        objatm.remarks = txtremarks.Text
                        objatm.AddedBy = Session("UserId")
                        objatm.ModifiedBy = Session("UserId")
                        objatm.lowerlock = 1 'to be checked in the db
                        objatm.uisupper = 1
                        If rbumhlock.Checked Then
                            objatm.ulocktypeid = 0
                            objatm.ulocktypecode = rbumhlock.Text
                            objatm.userial = txtupperlocksrno.Text
                        ElseIf rbusnglock.Checked Then
                            objatm.ulocktypeid = 1
                            objatm.ulocktypecode = rbusnglock.Text
                            objatm.userial = txtupperlocksrno.Text
                        Else
                            objatm.ulocktypeid = 2
                            objatm.ulocktypecode = rbufixed.Text
                            objatm.userial = String.Empty
                        End If

                        If rbroutef.Checked Then       'to be checked from table
                            objatm.uroute = 0
                        Else
                            objatm.uroute = 1
                        End If

                        If rbflmf.Checked Then
                            objatm.uflm = 0
                        Else
                            objatm.uflm = 1
                        End If

                        If cbislower.Checked Then
                            objatm.lisupper = 0
                        Else
                            objatm.lisupper = 1
                        End If

                        If rblmhlock.Checked Then
                            objatm.llocktypeid = 0
                            objatm.llocktypecode = rblmhlock.Text
                            objatm.lserial = txtlowerlocksrno.Text
                        ElseIf rblsnglock.Checked Then
                            objatm.llocktypeid = 1
                            objatm.llocktypecode = rblsnglock.Text
                            objatm.lserial = txtlowerlocksrno.Text
                        Else
                            objatm.llocktypeid = 2
                            objatm.llocktypecode = rblfixed.Text
                            objatm.lserial = String.Empty
                        End If

                        If rblroutef.Checked Then       'to be checked from table
                            objatm.lroute = 0
                        Else
                            objatm.lroute = 1
                        End If

                        If rblflmf.Checked Then
                            objatm.lflm = 0
                        Else
                            objatm.lflm = 1
                        End If

                        objatm.isapproved = approve_flg
                        objatm.reasonid = ddlreason.SelectedItem.Value

                        objatm.oldatmid = Request.QueryString("id")

                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            dval = objatm.Save()
                            'dval = objatm.AtmTransfer()
                            If dval >= 0 Then
                                lblmessage.Text = REC_ADDED
                                If approve_flg = 0 Then
                                    TakenOver()
                                End If
                            Else
                                lblmessage.Text = REC_EXISTS
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            objatm.atmid = Request.QueryString("id")
                            'dval = objatm.Edit
                            dval = objatm.AtmTransfer()
                            If dval >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                                'If VReturn = True Then
                                '    Server.Transfer("atm.aspx")
                                'End If
                            Else
                                lblmessage.Text = REC_EXISTS
                            End If
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        objatm.Dispose()
                        objcommon.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atm.aspx")
                        End If
                    End If
                End If

            End Try

        End Sub
        Public Sub TakenOver()
            Application.Lock()
            Application("TakenOver") += 1
            Application.UnLock()
        End Sub

        'Private Sub ddlstatus1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlstatus1.SelectedIndexChanged
        '    Select Case ddlstatus1.SelectedItem.Text
        '        Case "TakenOver"
        '            lblstatusdate.Text = "Taken Over Date"

        '        Case "HandedOver"
        '            lblstatusdate.Text = "Handed Over Date"

        '        Case "OnHold"
        '            lblstatusdate.Text = "On Hold Date"

        '        Case "Resume"
        '            lblstatusdate.Text = "Resume Date"
        '    End Select
        'End Sub

        Private Sub cbislower_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbislower.CheckedChanged
            Try
                'If cbislower.Checked = True Then
                '    enablelock()
                '    panel2.Visible = True
                '    rfvllock.Enabled = True
                'Else
                '    panel2.Visible = False
                '    disablelock()
                '    rfvllock.Enabled = False
                'End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Sub disablelock()
            rblmhlock.Visible = False
            rblsnglock.Visible = False
            rblfixed.Visible = False
            rblroutef.Visible = False
            rblrouter.Visible = False
            rblflmf.Visible = False
            rblflmr.Visible = False
            txtlowerlocksrno.Visible = False

        End Sub
        Sub enablelock()
            rblmhlock.Visible = True
            rblsnglock.Visible = True
            rblfixed.Visible = True
            rblroutef.Visible = True
            rblrouter.Visible = True
            rblflmf.Visible = True
            rblflmr.Visible = True
            txtlowerlocksrno.Visible = True
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub ddlloc_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloc.SelectedIndexChanged
            BindLandmark(ddlloc.SelectedItem.Value)
        End Sub

        Private Sub ddlatmmodel_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmmodel.SelectedIndexChanged
            Call BindAtmSeries(ddlatmmodel.SelectedItem.Value)
        End Sub

        Private Sub rbumhlock_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbumhlock.CheckedChanged
            'panel1.Visible = True
        End Sub

        Private Sub rbufixed_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbufixed.CheckedChanged
            'panel1.Visible = False
        End Sub

        Private Sub rbsnglock_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbsnglock.CheckedChanged
            'panel1.Visible = True
        End Sub

        Private Sub rbroutef_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbroutef.CheckedChanged
            'rbflmr.Checked = True
        End Sub

        Private Sub rbrouter_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbrouter.CheckedChanged
            'rbflmr.Checked = False
            'rbflmf.Checked = True
        End Sub
        Private Sub rblfixed_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rblfixed.CheckedChanged
            'If rblfixed.Checked = True Then
            '    panel2.Visible = False
            '    'disablelock()
            'End If
        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            'BindRoute(ddlbranch.SelectedItem.Value)
        End Sub

        Private Sub ddlcachbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcachbranch.SelectedIndexChanged
            Call BindCust(ddlcachbranch.SelectedItem.Value)
            Call BindLocation(ddlcachbranch.SelectedItem.Value)
            Call BindRoute(ddlcachbranch.SelectedItem.Value)
            Call BindAtm(ddlcachbranch.SelectedItem.Value)
        End Sub

        Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.ServerClick
            SubmitValue(False, 1)
        End Sub

        Private Sub lbSave_ServerClick1(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, 0)
        End Sub

        Private Sub ddlcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcust.SelectedIndexChanged
            BindResZone(ddlcust.SelectedItem.Value)
        End Sub
    End Class

End Namespace


