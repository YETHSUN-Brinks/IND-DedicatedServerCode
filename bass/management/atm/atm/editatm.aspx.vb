Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class editatm
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean = True
        Private dval, approve_flg As Integer
        Shared atmsiteidnew As Integer
        Protected WithEvents rfdist As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents ddlbillcust As System.Web.UI.WebControls.DropDownList
        Shared objSelAtm As BASS.BrinksArya.BusinessLogicLayer.Atm
        Private VReturnFlag As Boolean = False

#Region " Web Form Designer Generated Code "

        Private Property updrpl As Object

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
        Protected WithEvents rfvatm As System.Web.UI.WebControls.RequiredFieldValidator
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
        ' Protected WithEvents Radiobutton1 As System.Web.UI.WebControls.RadioButton
        ' Protected WithEvents Radiobutton2 As System.Web.UI.WebControls.RadioButton
        'Protected WithEvents Radiobutton3 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton9 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton10 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton11 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton12 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Textbox4 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Dropdownlist8 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents rvreszone As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rvatm As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rfvsdt As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rvpincode As System.Web.UI.WebControls.RangeValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()


        End Sub

#End Region


        'Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init

        'End Sub

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            ''Put user code to initialize the page here


            Dim RetVal As Long
            Master.Page.Title = "Edit Machine Details"
            Try
                If Not Page.IsPostBack Then
                    btnapplyroute.Enabled = True
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atm.aspx")
                    fillDrp()

                    'Page.MaintainScrollPositionOnPostBack = True
                    Me.ddlbranch.Focus()

                    If Request.QueryString("flg") = 3 Or Request.QueryString("flg") = 5 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)

                    End If
                    RegistercloseScript()
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME

                    'default av. date and time
                    txtAF.Text = "00:01"
                    txtAT.Text = "23:59"
                    drpTime2.Items.FindByValue(2).Selected = True
                    chkAllDays.Checked = True
                    divTime.Style.Add("display", "none")


                    'Session("IsApproveAllowed") = (RetVal And 16) / 16
                    If Session("IsApproveAllowed") = 0 Then
                        lbapprove.Visible = False
                    End If
                    If RetVal > 0 Then
                        bindbillcust()
                        GetGSTstateservice() ' shakti 22.08.2017 

                        BindBranch()
                        BindRejectReason()
                        'ddlAvreason.Items.FindByValue(50).Selected = True
                        BindCust(-1, -1)
                        bindcity()

                        bindstate()
                        BindGSTState()
                        bindUPSMAke()

                        bindstoptype()
                        bindatmmodel()
                        BindSwitch()
                        BindManu()
                        BindTechCo()
                        BindAlarmCo()
                        BindStatus()
                        BindService()
                        BindTimeZone()
                        BindMachine()
                        BindReason()
                        BindFeederBranch(-1, -1, -1)
                        bindTransxModel()

                        If Not ddlstatus.Items.FindByValue(ConfigurationManager.AppSettings("TakenOver")) Is Nothing Then
                            ddlstatus.Items.FindByValue(ConfigurationManager.AppSettings("TakenOver")).Selected = True
                        End If

                        ' txtstatusdate.Attributes.Add("onBlur", DATE_CHECK + "('txtstatusdate','Taken Over');")
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        'Me.lbsubmit.Attributes.Add("onclick", "javascript:alert('hi');")
                        Me.lbsubmit.Attributes.Add("onclick", "return validate();")
                        Me.lbapprove.Attributes.Add("onclick", "return validate();")
                        Me.lbSave.Attributes.Add("onclick", "return validate();")
                        getDDlValue()
                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                Me.rbonsite.Checked = True
                                Me.rbstoptype.Items.FindByValue(1).Selected = True
                                BindLocation(-1)
                                BindLandmark(-1)
                                BindSite(-1)
                                BindRoute(-1)
                                BindAtm(-1)
                                BindResZone(-1)
                                BindAtmSeries(-1)
                                BindSpokelocation(-1)
                                Me.RadioButton6.Checked = True
                                'rowbnahide.Visible = False
                                'rowcrmhide.Visible = False
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 5 Then
                            If (RetVal And 4) / 4 Then
                                'rowbnahide.Visible = False
                                'rowcrmhide.Visible = False
                                lbltitle.Text = "You are modifying ATM Information"
                                GetValues()
                                If Request.QueryString("flg") = 5 Then
                                    lbapprove.Visible = False
                                End If
                                ViewFlag = True
                                btnapplyroute.Enabled = False
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Request.QueryString("flg") = 4 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are adding ATM which is transfered from another Branch "
                                GetValues()
                                lbapprove.Visible = False

                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        End If

                        txtmodifiedon.Text = Now
                    Else
                        ViewFlag = False
                    End If
                Else
                    Dim ControlID As String = String.Empty
                    Dim ControlArgument As String = String.Empty
                    If Not String.IsNullOrEmpty(Request.Form("__EVENTTARGET")) Then
                        ControlID = Page.Request.Params("__EVENTTARGET")
                        If ControlID = "btnrplyes" Then

                        End If
                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try

        End Sub

        'Sub BindFeederBranch(ByVal branchid As Integer)
        '    Dim objtype As New BASS.BrinksArya.BusinessLogicLayer.FeederBranch
        '    objtype.OrderBy = " Order by FeederBranchName"
        '    objtype.WhereClause = "where branchid in (0," & branchid & " )"
        '    DdlFeederBranch.DataSource = objtype.GetFeederBranch(True)
        '    DdlFeederBranch.DataBind()

        'End Sub

        'Private Sub ScriptManager_Navigate(sender As Object, e As HistoryEventArgs)

        '    If Not String.IsNullOrEmpty(e.State("LinkSearchKey")) Then
        '        ' txtTitleSearch.Text = e.State("LinkSearchKey")
        '    End If

        'End Sub

        Sub BindFeederBranch(ByVal branchid As Integer, ByVal billtocustomerid As Integer, ByVal customerid As Integer)
            Dim objtype As New BASS.BrinksArya.BusinessLogicLayer.FeederBranch
            objtype.OrderBy = " Order by FeederBranchName"
            objtype.WhereClause = "where branchid in (0," & branchid & " )"
            objtype.WhereClause = objtype.WhereClause & " and billtocustomerid = " & billtocustomerid & " "
            objtype.WhereClause = objtype.WhereClause & " and customerid = " & customerid & " "
            DdlFeederBranch.DataSource = objtype.GetFeederBranch(True)
            DdlFeederBranch.DataBind()

        End Sub
        Sub bindstoptype()
            Dim objtype As New BASS.BrinksArya.BusinessLogicLayer.StopType
            objtype.OrderBy = " Order by stoptypename"
            'rbstoptype.DataSource = objtype.GetStopType(False)
            rbstoptype.DataSource = objtype.GetStopTypeNew(False)
            rbstoptype.DataBind()
            'rbstoptype.Items(2).Attributes.CssStyle(HtmlTextWriterStyle.Display) = "none"
            'rbstoptype.Items(5).Attributes.CssStyle(HtmlTextWriterStyle.Display) = "none"
            'rbstoptype.Items(4).Attributes.CssStyle(HtmlTextWriterStyle.Display) = "none"
            'rbstoptype.Items(6).Attributes.CssStyle(HtmlTextWriterStyle.Display) = "none"
            'rbstoptype.Items(2).Enabled = False
            'rbstoptype.Items(5).Enabled = False
            'rbstoptype.Items(4).Enabled = False
            'rbstoptype.Items(6).Enabled = False

        End Sub
        Sub BindReason()
            Dim objreason As New BASS.BrinksArya.BusinessLogicLayer.atmReason
            objreason.OrderBy = " Order by reason"
            ddlreason.DataSource = objreason.Get_atmReason(True)
            ddlreason.DataBind()
        End Sub
        Sub BindRejectReason()
            Dim objreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objreason.OrderBy = " Order by rejectedreasonid"
            objreason.WhereClause = "where parentid=" & ConfigurationManager.AppSettings("accessreasonid")
            ddlAvreason.DataSource = objreason.Get_atmrejectedreason(True)
            ddlAvreason.DataBind()
        End Sub
        Sub getDDlValue()
            ddlcachbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlSpokeLoc.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlloc.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            ddlland.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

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
            Me.txtwithindays.Attributes.Add("OnKeypress", ONLY_NUMBER)
            Me.txtAlertMonitoredCall.Attributes.Add("OnKeypress", ONLY_NUMBER)
        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Or Request.QueryString("flg") = 5 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atm.aspx');")
            End If
        End Sub
        Sub hiderow()
            Label2.Visible = False
            txtAF.Visible = False
            txtAT.Visible = False
            drptime.Visible = False
            drpTime2.Visible = False

        End Sub
        Private Sub GetValues()
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.AtmCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            If Request.QueryString("flg") = 5 Then
                objatm.WhereClause = " where atmid=" & Request.QueryString("atmid")
            Else
                objatm.WhereClause = " where atmid=" & Request.QueryString("id")
            End If
            itm = objatm.GetAtmNw()
            objatm.atmid = itm(0).atmid
            atmsiteidnew = itm(0).atmsiteid

            BindGSTState()
            Dim strQuery As String = ""
            Dim dtState As New DataTable
            strQuery = "select isnull(GST_StateID,0) GSTStateID from t_Atm where atmid=" & itm(0).atmid & ""
            dtState = GetDatatable(strQuery)

            If dtState.Rows(0)("GSTStateID") > 0 Then
                ddlGSTState.SelectedValue = dtState.Rows(0)("GSTStateID")
            End If


            Dim atmlevel As DataSet = objatm.Atmllevel()

            If atmlevel.Tables(0).Rows.Count = 0 Then
                lblatmlevel.Text = 1
            Else
                lblatmlevel.Text = atmlevel.Tables(0).Rows(0).Item(2).ToString
            End If


            If Request.QueryString("flg") = 4 Then
                If Not ddlbilltocustomer.Items.FindByValue(itm(0).billtocustomerid) Is Nothing Then
                    ddlbilltocustomer.Items.FindByValue(itm(0).billtocustomerid).Selected = True
                End If
                If Not ddlbranch.Items.FindByValue(Request.QueryString("tobid")) Is Nothing Then
                    ddlbranch.Items.FindByValue(Request.QueryString("tobid")).Selected = True

                    Call Bindroutemon(ddlbranch.SelectedValue)
                    Call Bindroutetue(ddlbranch.SelectedValue)
                    Call Bindroutewed(ddlbranch.SelectedValue)
                    Call Bindroutethur(ddlbranch.SelectedValue)
                    Call Bindroutefri(ddlbranch.SelectedValue)
                    Call Bindroutesat(ddlbranch.SelectedValue)
                    Call Bindroutesun(ddlbranch.SelectedValue)

                End If

                If Not ddlcachbranch.Items.FindByValue(Request.QueryString("tobid")) Is Nothing Then
                    ddlcachbranch.Items.FindByValue(Request.QueryString("tobid")).Selected = True
                End If

                BindCust(Request.QueryString("tobid"), itm(0).billtocustomerid)

                If Not Me.ddlcust.Items.FindByValue(itm(0).customerid) Is Nothing Then
                    Me.ddlcust.Items.FindByValue(itm(0).customerid).Selected = True
                End If

                Call BindFeederBranch(ddlcachbranch.SelectedItem.Value, ddlbilltocustomer.SelectedItem.Value, itm(0).customerid)

                If Not DdlFeederBranch.Items.FindByValue(itm(0).FeederBranchId) Is Nothing Then
                    DdlFeederBranch.Items.FindByValue(itm(0).FeederBranchId).Selected = True
                End If

                BindLocation(Request.QueryString("tobid"))
                BindLandmark(Me.ddlloc.SelectedItem.Value.Trim)
                Call BindRoute(Request.QueryString("tobid"))
                txtatmcode.Text = itm(0).atmnumber
                txtaddress.Text = itm(0).atmaddress.ToString.Trim
                Call BindAtm(Request.QueryString("tobid"))
                Call BindSpokelocation(itm(0).branchid)
                ddlSpokeLoc.ClearSelection()
                ddlIsVaulting.ClearSelection()
                If Not ddlSpokeLoc.Items.FindByValue(itm(0).SpokeLocid) Is Nothing Then
                    ddlSpokeLoc.Items.FindByValue(itm(0).SpokeLocid).Selected = True
                End If
            Else


                If Not ddlbilltocustomer.Items.FindByValue(itm(0).billtocustomerid) Is Nothing Then
                    ddlbilltocustomer.Items.FindByValue(itm(0).billtocustomerid).Selected = True
                End If

                If Not ddlbranch.Items.FindByValue(itm(0).flmbranchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(itm(0).flmbranchid).Selected = True
                End If

               'added by Priyanka 04102023
                If itm(0).Cassettype = "NON SWAP" Then
                    rdbcasset.Checked = True
                    rdbcassetswap.Checked = False
                ElseIf itm(0).Cassettype = "SWAP" Then
                    rdbcasset.Checked = False
                    rdbcassetswap.Checked = True
                End If


                If Not ddlserviceingbranch.Items.FindByValue(itm(0).ServiceingBranchID) Is Nothing Then
                    ddlserviceingbranch.Items.FindByValue(itm(0).ServiceingBranchID).Selected = True
                End If


                If Not ddlserviceingbranchGst.Items.FindByValue(itm(0).ServiceingBranchGSTStateID) Is Nothing Then
                    ddlserviceingbranchGst.Items.FindByValue(itm(0).ServiceingBranchGSTStateID).Selected = True
                End If
                'end



                Me.txtcustatmnumber.Text = itm(0).custatmnumber

                If Not ddlcachbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlcachbranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
                'Call BindFeederBranch(ddlcachbranch.SelectedItem.Value)

                'If Not DdlFeederBranch.Items.FindByValue(itm(0).FeederBranchId) Is Nothing Then
                '    DdlFeederBranch.Items.FindByValue(itm(0).FeederBranchId).Selected = True
                'End If

                Me.ddlcust.ClearSelection()
                BindCust(itm(0).branchid, itm(0).billtocustomerid)
                If Not Me.ddlcust.Items.FindByValue(itm(0).customerid) Is Nothing Then
                    Me.ddlcust.Items.FindByValue(itm(0).customerid).Selected = True
                End If
                txtatmcode.Text = itm(0).atmnumber
                txtaddress.Text = itm(0).atmaddress

                Call BindFeederBranch(ddlcachbranch.SelectedItem.Value, ddlbilltocustomer.SelectedItem.Value, itm(0).customerid)

                If Not DdlFeederBranch.Items.FindByValue(itm(0).FeederBranchId) Is Nothing Then
                    DdlFeederBranch.Items.FindByValue(itm(0).FeederBranchId).Selected = True
                End If

                BindLocation(itm(0).branchid)
                If Not ddlloc.Items.FindByValue(itm(0).locationid) Is Nothing Then
                    ddlloc.Items.FindByValue(itm(0).locationid).Selected = True
                End If

                BindLandmark(itm(0).locationid)

                ddlland.ClearSelection()
                If Not ddlland.Items.FindByValue(itm(0).landmarkid) Is Nothing Then
                    ddlland.Items.FindByValue(itm(0).landmarkid).Selected = True
                End If


                ddlcity.Items.FindByValue(itm(0).cityid).Selected = True

                ddlstate.Items.FindByValue(itm(0).stateid).Selected = True

                ddlUpsMake.Items.FindByValue(itm(0).upsmakeid).Selected = True


                Call BindRoute(itm(0).branchid)
                If Not ddlroute.Items.FindByValue(itm(0).routeid) Is Nothing Then
                    ddlroute.Items.FindByValue(itm(0).routeid).Selected = True
                End If
                Call BindAtm(itm(0).branchid)
                If Not ddlatm.Items.FindByValue(itm(0).nearestatmid) Is Nothing Then
                    ddlatm.Items.FindByValue(itm(0).nearestatmid).Selected = True
                End If
                Call BindSpokelocation(itm(0).branchid)
                ddlSpokeLoc.ClearSelection()
                If Not ddlSpokeLoc.Items.FindByValue(itm(0).SpokeLocid) Is Nothing Then
                    ddlSpokeLoc.Items.FindByValue(itm(0).SpokeLocid).Selected = True
                End If
                txtMspAcno.Text = itm(0).MSPAcno
                ddlIsVaulting.Items.FindByValue(itm(0).isvaulting).Selected = True


                If (itm(0).isVIP = 1 Or itm(0).isVIP = -1) Then

                    rblVipsite.SelectedValue = 1
                Else
                    rblVipsite.SelectedValue = 0
                End If

                'rblVipsite.SelectedValue = itm(0).isVIP
                Dim slacode As String = itm(0).Slacode

                If slacode = "Daily" Then
                    RadioButton1.Checked = True
                Else
                    RadioButton2.Checked = True
                End If

                rdbGroutingStatus.SelectedValue = itm(0).groutingstatus

                rdbmunciplelimit.SelectedValue = itm(0).withinmunclimit
                rdbUpsatsite.SelectedValue = itm(0).upsatsite
                rdbAcatsite.SelectedValue = itm(0).acatsite
                rdbRibbon.SelectedValue = itm(0).ribbon
                rdbDepository.SelectedValue = itm(0).depositoryoption


                txtUPS_SERIAL_NO.Text = itm(0).upssrno
                txtNo_OF_AC.Text = itm(0).noofac

                Dim journalprintertype As String = itm(0).journalprintertype

                If journalprintertype = "DMP" Then
                    JPDMP.Checked = True
                ElseIf journalprintertype = "THERMAL" Then
                    JPThermal.Checked = True
                Else
                    JPDisable.Checked = True
                End If

                Dim recieptprinttype As String = itm(0).recieptprinttype

                If recieptprinttype = "DMP" Then
                    RPTDMP.Checked = True
                ElseIf recieptprinttype = "THERMAL" Then
                    RPTThermal.Checked = True
                Else
                    RPTDisable.Checked = True
                End If


				Dim Cassettype As String = itm(0).Cassettype

                'If (itm(0).isVaulting = 0) Then
                '    ddlIsVaulting.Items.FindByValue(0).Selected = True
                'ElseIf (itm(0).isVaulting = 1) Then
                '    ddlIsVaulting.Items.FindByValue(1).Selected = True
                'Else
                '    ddlIsVaulting.SelectedValue = "--Select--"
                'End If
            End If

            If Not ddlreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                ddlreason.Items.FindByValue(itm(0).reasonid).Selected = True
            End If
            'BindCust(itm(0).branchid)
            'ddlcust.ClearSelection()
            Call BindResZone(itm(0).customerid)
            If Not ddlrzone.Items.FindByValue(itm(0).responsezoneid) Is Nothing Then
                ddlrzone.Items.FindByValue(itm(0).responsezoneid).Selected = True
            End If

            ddltimezone.ClearSelection()
            If ddltimezone.Items.Count > 1 Then ddltimezone.SelectedValue = itm(0).timezoneid

            txtpincode.Text = itm(0).pincode
            txttelephone.Text = itm(0).telephone
            txtfaxno.Text = itm(0).faxno



            txtbrdist.Text = itm(0).distkmfrombranch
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
                alarmn.Checked = True
                alarmy.Checked = False

            Else
                alarmn.Checked = False
                alarmy.Checked = True
            End If

            txtmsrno.Text = itm(0).machinesrno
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
            BindSite(ddlland.SelectedItem.Value)
            If Not ddlsite.Items.FindByValue(itm(0).atmsiteid) Is Nothing Then
                ddlsite.Items.FindByValue(itm(0).atmsiteid).Selected = True
            End If
            txtAlertMonitoredCall.Text = itm(0).alert_monitored_cell
            txtwithindays.Text = itm(0).within_days
            txtstatusdate.Text = objcommon.getBritishFormatDate(itm(0).takeoverdate)
            txtremarks.Text = itm(0).remarks
            txttatremaks.Text = itm(0).TATRemarks
            'rblVipsite.SelectedValue = itm(0).isVIP
            'RadioButton5.Checked = itm(0).DBCheque

            If (itm(0).DBCheque = 1 Or itm(0).DBCheque = -1) Then

                RadioButton5.Checked = 1

            Else

                RadioButton6.Checked = 1


            End If

            If itm(0).onoffsite = True Then
                Me.rbonsite.Checked = True
                Me.rboffsite.Checked = False
            Else
                Me.rbonsite.Checked = False
                Me.rboffsite.Checked = True
            End If
            Dim isOpen = itm(0).IsOpen
            If isOpen = 0 Then
                divTime.Style.Add("display", "block")
                chkAllDays.Checked = False
                Dim dt As DateTime = "01/01/1900" + " " + itm(0).availableFrom

                drptime.ClearSelection()
                If dt.Hour < 12 Then
                    drptime.Items.FindByValue(1).Selected = True

                Else : drptime.Items.FindByValue(2).Selected = True
                End If
                drpTime2.ClearSelection()
                dt = "01/01/1900" + " " + itm(0).availableTo
                Dim toTime = itm(0).availableTo
                If dt.Hour < 12 Then
                    drpTime2.Items.FindByValue(1).Selected = True

                Else
                    drpTime2.Items.FindByValue(2).Selected = True
                    'toTime = toTime - 12
                End If
                txtAF.Text = itm(0).availableFrom
                'txtAF.Text = txtAF.Text.Substring(0, txtAF.Text.LastIndexOf(":"))

                txtAT.Text = Convert.ToDateTime("01/01/1900 " & itm(0).availableTo.ToString).ToString("hh:mm")
                If itm(0).IsRuleEnable Then
                    chkRuleEnabled.Checked = True 'IsRuleEnable
                ElseIf itm(0).IsRuleEnable Then
                    chkRuleEnabled.Checked = False 'isruleEnable
                End If
                'txtAT.Text = txtAT.Text.Substring(0, txtAT.Text.LastIndexOf(":"))

            Else
                chkAllDays.Checked = True
                divTime.Style.Add("display", "none")
                txtAF.Text = "00:01"
                txtAT.Text = "00:01"
            End If
            ddlAvreason.ClearSelection()

            If Not ddlTranxModel.Items.FindByValue(itm(0).TranxModelid) Is Nothing Then
                ddlTranxModel.Items.FindByValue(itm(0).TranxModelid).Selected = True
            End If

            Me.txtglhead.Text = itm(0).glhead

            If Not ddlAvreason.Items.FindByValue(itm(0).accessreasonid) Is Nothing Then
                ddlAvreason.Items.FindByValue(itm(0).accessreasonid).Selected = True
            End If

            rbstoptype.Items.FindByValue(itm(0).stoptypeid).Selected = True
            Dim stoptypeid As Integer = itm(0).stoptypeid
            Dim bnacrmmachintype As String = itm(0).bnacrmmachintype

            '' Update on 20/04/2017 Add new Radiobutton 10C-11SR counter by Mrunmay churi Start

            If stoptypeid = 5 Then

                Call BindCRMBNAMachineType(ddlbilltocustomer.SelectedValue, ddlcust.SelectedValue, rbstoptype.SelectedItem.ToString())
                Rblmachinetype.Items.FindByValue(itm(0).bnacrmmachintype).Selected = True


                'rowcrmhide.Visible = False
                'rowbnahide.Visible = True
                'If bnacrmmachintype = "45SR" Then
                '    rdbtnBNAtype1.Checked = True
                'ElseIf bnacrmmachintype = "45V" Then
                '    rdbtnBNAtype2.Checked = True
                'ElseIf bnacrmmachintype = "11SR" Then
                '    rdbtnBNAtype3.Checked = True
                'End If
            ElseIf stoptypeid = 6 Then

                Call BindCRMBNAMachineType(ddlbilltocustomer.SelectedValue, ddlcust.SelectedValue, rbstoptype.SelectedItem.ToString())
                Rblmachinetype.Items.FindByValue(itm(0).bnacrmmachintype).Selected = True
                'rowcrmhide.Visible = True
                'rowbnahide.Visible = False
                'If bnacrmmachintype = "7C" Then
                '    rdbtnCRMtyp1.Checked = True
                'ElseIf bnacrmmachintype = "8C" Then
                '    rdbtnCRMtyp2.Checked = True
                'ElseIf bnacrmmachintype = "6C" Then
                '    rdbtnCRMtyp3.Checked = True
                'ElseIf bnacrmmachintype = "7C" Then
                '    rdbtnCRMtyp4.Checked = True
                'ElseIf bnacrmmachintype = "10C" Then
                '    rdbtnCRMtyp5.Checked = True
                'End If
            Else

                '' Update on 20/04/2017 Add new Radiobutton 10C-11SR counter by Mrunmay churi End

                rbstoptype.Items.FindByValue(itm(0).stoptypeid).Selected = True
                ' rowbnahide.Visible = False
                'rowcrmhide.Visible = False
            End If


            If txtcashlimit.Text = "" Then
                txtcashlimit.Text = 0
            Else
                txtcashlimit.Text = itm(0).insurancelimit
            End If

            Dim atid As Integer = itm(0).atmid
            Dim brid As Integer = itm(0).branchid
            Binddayrouteno(atid, brid)

            objatm.Dispose()
            objcommon.Dispose()
        End Sub

        Private Sub fillDrp()
            drptime.Items.Add(New ListItem("AM", 1))
            drptime.Items.Add(New ListItem("PM", 2))

            drpTime2.Items.Add(New ListItem("AM", 1))
            drpTime2.Items.Add(New ListItem("PM", 2))
        End Sub
        Sub BindSite(ByVal landmarkid As Integer)
            Dim objsite As New BASS.BrinksArya.BusinessLogicLayer.atmsite
            objsite.OrderBy = " Order by atmsite"
            objsite.WhereClause = " where landmarkid = " & landmarkid
            ddlsite.DataSource = objsite.Getatmsite(True)
            ddlsite.DataBind()
            objsite.Dispose()
        End Sub
        Sub BindStatus()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.status
            objmanu.OrderBy = " Order by statusname"
            'ddlstatus.DataSource = objmanu.Getstatus(True)
            ddlstatus.DataSource = objmanu.Getallstatus(True)
            ddlstatus.DataBind()
            objmanu.Dispose()
        End Sub
        Sub BindMachine()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.atmMachineType
            'ddlstatus.DataSource = objmanu.Getstatus(True)
            objmanu.OrderBy = " Order by atmMachineType"
            ddlmac.DataSource = objmanu.GetatmMachineType(True)
            ddlmac.DataBind()
            objmanu.Dispose()
        End Sub
        Sub BindTimeZone()
            Dim objtzone As New BASS.BrinksArya.BusinessLogicLayer.timezone
            objtzone.OrderBy = " Order by timezone"
            ddltimezone.DataSource = objtzone.Gettimezone(True)
            ddltimezone.DataBind()
            objtzone.Dispose()
        End Sub
        Sub BindService()
            Dim objserv As New BASS.BrinksArya.BusinessLogicLayer.ServiceGroup
            ' objserv.WhereClause = " where servicegroupid in (" & ConfigurationManager.AppSettings("servicesgroupid") & ")"
            objserv.OrderBy = " Order by servicegroup"
            ddlservice.DataSource = objserv.GetServiceGroup(True)
            ddlservice.DataBind()
            objserv.Dispose()
        End Sub
        Sub BindManu()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.AtmManufacturer
            objmanu.OrderBy = " Order by atmManufacturer"
            ddlmanu.DataSource = objmanu.GetatmManufacturer(True)
            ddlmanu.DataBind()
            objmanu.Dispose()
        End Sub
        Sub BindSwitch()
            Dim objswt As New BASS.BrinksArya.BusinessLogicLayer.Network
            objswt.OrderBy = " Order by networkname"
            ddlnetwork.DataSource = objswt.Getnetwork(True)
            ddlnetwork.DataBind()
            objswt.Dispose()
        End Sub
        Sub BindTechCo()
            Dim objtech As New BASS.BrinksArya.BusinessLogicLayer.techCompany
            objtech.OrderBy = " Order by techCompanyName"
            ddltech.DataSource = objtech.GettechCompany(True)
            ddltech.DataBind()
            objtech.Dispose()
        End Sub
        Sub BindAlarmCo()
            Dim objalarm As New BASS.BrinksArya.BusinessLogicLayer.alarmCompany
            objalarm.OrderBy = " Order by alarmCompanyName"
            ddlalarmcompany.DataSource = objalarm.GetalarmCompany(True)
            ddlalarmcompany.DataBind()
            objalarm.Dispose()
        End Sub
        Sub BindBranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            obj.OrderBy = " Order by branchname"
            obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlcachbranch.DataSource = obj.Getbranch(True)
            ddlserviceingbranch.DataSource = obj.Getservicestatebranch(True) ' shakti 22.08.2017
            ddlcachbranch.DataBind()
            ddlbranch.DataBind()
            ddlserviceingbranch.DataBind() 'shakti 22.08.2017  
            obj.Dispose()
        End Sub
        Sub BindAtm(ByVal branchid As Integer)
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            objatm.OrderBy = " Order by atmnumber"
            If (ddlland.SelectedIndex > 0) Then
                objatm.WhereClause = " where branchid = " & branchid & " and statusid = 2" & " and locationid=" & ddlloc.SelectedItem.Value & " and landmarkid=" & ddlland.SelectedItem.Value
            Else
                objatm.WhereClause = " where branchid = " & branchid & " and statusid = 2" & " and locationid=" & ddlloc.SelectedItem.Value
            End If

            ddlatm.DataSource = objatm.GetAtm(True)
            ddlatm.DataBind()
            objatm.Dispose()
        End Sub
        Sub BindResZone(ByVal custid As Integer)
            Dim objrzone As New BASS.BrinksArya.BusinessLogicLayer.custresponsezone
            objrzone.OrderBy = " Order by responsezone"
            objrzone.WhereClause = " where customerid =" & custid
            ddlrzone.DataSource = objrzone.GetCustResponseZone(True)
            ddlrzone.DataBind()
            objrzone.Dispose()
        End Sub
        Sub BindDaily()
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            'Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            ' If Page.IsValid = True Then
            'If objcommon.ValidateControl(Page.Validators) = True Then
            objatm.billtocustomerid = Me.ddlbilltocustomer.SelectedValue
            objatm.customerids = Me.ddlcust.SelectedValue
            Dim dsDaily As DataSet = objatm.GetSlaCode()
            If dsDaily.Tables(0).Rows.Count > 0 Then
                Dim strSlacode As String = dsDaily.Tables(0).Rows(0).Item("SLAtype")
                If strSlacode = "Daily" Then
                    RadioButton1.Checked = True


                Else
                    RadioButton2.Checked = True



                End If
            Else
                RadioButton2.Checked = True

            End If

            'End If
            'End If

            'Dim strDaily As String = "select SLAtype from T_SLAmaster where billtocustomerid=" & ddlbilltocustomer.SelectedValue & " and servicecustomrid=" & ddlcust.SelectedValue & ""
            'Dim cmd As New SqlCommand
            'cmd.CommandType = CommandType.Text
            'Dim dr As SqlDataReader = cmd.ExecuteReader()
            'While dr.Read()
            '    hdnIsDaily.Value = dr("SLAtype").ToString()
            'End While

        End Sub
        Sub bindatmmodel()
            Dim objmodel As New BASS.BrinksArya.BusinessLogicLayer.atmModelC
            objmodel.OrderBy = " Order by atmmodel"
            ddlatmmodel.DataSource = objmodel.Get_AtmModelData(True)
            ddlatmmodel.DataBind()
            objmodel.Dispose()
        End Sub
        Sub BindAtmSeries(ByVal modelid As Integer)
            Dim objser As New BASS.BrinksArya.BusinessLogicLayer.atmModelSeries
            objser.OrderBy = " Order by atmseries"
            objser.WhereClause = " where atmmodelid =" & modelid
            ddlmseries.DataSource = objser.Get_atmseriesData(True)
            ddlmseries.DataBind()
            objser.Dispose()
        End Sub
        Sub BindRoute(ByVal cashbranchid As Integer)
            'Dim objroute As New BASS.BrinksArya.BusinessLogicLayer.Route
            Dim objroute As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            objroute.OrderBy = " Order by routeno"
            objroute.WhereClause = " where branchid = " & cashbranchid
            'ddlroute.DataSource = objroute.Get_Route(True)
            ddlroute.DataSource = objroute.Get_BranchRoute(True)
            ddlroute.DataBind()
            objroute.Dispose()
        End Sub
        Sub bindcityname()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Objcityname.OrderBy = " Order by cityname"
            ddlcity.DataSource = Objcityname.Getcity(True)
            ddlcity.DataBind()
            Objcityname.Dispose()

        End Sub
        Sub bindcity()
            Dim strQuery As New StringBuilder
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objcityname.OrderBy = " Order by cityname"
            ddlcity.DataSource = Objcityname.Getcity(True)
            ddlcity.DataBind()
        End Sub

        Sub bindstate()
            Dim strQuery As New StringBuilder
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objstatename.OrderBy = " Order by statename"
            ddlstate.DataSource = Objstatename.Getstate(True)
            ddlstate.DataBind()
        End Sub


        Sub bindUPSMAke()
            Dim strQuery As New StringBuilder
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.UPSMake
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objstatename.OrderBy = " Order by upsmakename"
            ddlUpsMake.DataSource = Objstatename.GetUPSMake(True)
            ddlUpsMake.DataBind()
        End Sub
        Sub BindCust(ByVal branchid As Integer, ByVal bcustid As Integer)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.WhereClause = " where branchid = " & branchid & " and billtocustomerid = " & bcustid
            Objstate.OrderBy = " order by customername"
            ddlcust.DataSource = Objstate.GetBillToCustomerDetailinfo(True)
            ddlcust.DataBind()
            Objstate.Dispose()
        End Sub
        Sub bindbillcust()
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'Objstate.WhereClause = " where branchid in (" & branchid & ")"
            Objstate.OrderBy = " order by billtocustomer"
            Me.ddlbilltocustomer.DataSource = Objstate.GetCdpBillCustomer1(True)
            Me.ddlbilltocustomer.DataBind()
            Objstate.Dispose()
        End Sub
        Sub BindLocation(ByVal cashbranchid As Integer)
            Dim objloc As New BASS.BrinksArya.BusinessLogicLayer.atmLocation
            objloc.OrderBy = " Order by locationname"
            objloc.WhereClause = " where branchid = " & cashbranchid
            '  ddlloc.DataSource = objloc.GetCitLocation(True)
            ddlloc.DataSource = objloc.Get_atmLocation(True)
            ddlloc.DataBind()
        End Sub
        Sub BindLandmark(ByVal locationid As Integer)
            Dim objland As New BASS.BrinksArya.BusinessLogicLayer.atmLandmark
            objland.OrderBy = " Order by landmarkname"
            objland.WhereClause = " where locationid = " & locationid
            ddlland.DataSource = objland.Get_atmLandmark(True)
            ddlland.DataBind()
            objland.Dispose()
        End Sub
        Sub BindSpokelocation(ByVal branchid As Integer)
            Dim objSpokeLoc As New BASS.BrinksArya.BusinessLogicLayer.SpokeLocation
            objSpokeLoc.OrderBy = " Order by spokelocation"
            objSpokeLoc.WhereClause = " where branchid = " & branchid
            ddlSpokeLoc.DataSource = objSpokeLoc.Get_SpokelocationDist(True)
            ddlSpokeLoc.DataBind()
            objSpokeLoc.Dispose()
        End Sub
        Protected Sub ServerVal(ByVal source As Object, ByVal args As ServerValidateEventArgs)

            Dim avFrTime As DateTime = "01/01/1900" + " " + txtAF.Text
            Dim avToTime As DateTime = "01/01/1900" + " " + txtAT.Text

            If (drptime.SelectedValue = 1) Then
                avFrTime = "01/01/1900" + " " + txtAF.Text + "AM"

            Else
                avFrTime = "01/01/1900" + " " + txtAF.Text + "PM"
                'dt = dt.ToString("dd/mm/yyyy HH:MM")

            End If
            If (drpTime2.SelectedValue = 1) Then
                avToTime = "01/01/1900" + " " + txtAT.Text + "AM"

            Else
                avToTime = "01/01/1900" + " " + txtAT.Text + "PM"
                'dt = dt.ToString("dd/mm/yyyy HH:MM")

            End If
            If (avFrTime > avToTime) Then
                args.IsValid = False
            Else
                args.IsValid = True

            End If

        End Sub
        Protected Sub ServerVal2(ByVal source As Object, ByVal args As ServerValidateEventArgs)

            Dim avFrTime As DateTime = "01/01/1900" + " " + txtAF.Text
            Dim avToTime As DateTime = "01/01/1900" + " " + txtAT.Text
            If (txtAF.Text <> "") Then


                Dim totFromMin As DateTime = Convert.ToDateTime(txtAF.Text)
                Dim timeFrom = totFromMin.Hour * 60 + totFromMin.Minute




                If (drptime.SelectedValue = 1 And timeFrom > 720) Then
                    args.IsValid = False


                    'Else
                    '    avFrTime = "01/01/1900" + " " + txtAF.Text + "PM"
                    '    'dt = dt.ToString("dd/mm/yyyy HH:MM")

                End If
            End If


        End Sub
        Protected Sub ServerVal3(ByVal source As Object, ByVal args As ServerValidateEventArgs)

            Dim avFrTime As DateTime = "01/01/1900" + " " + txtAF.Text
            Dim avToTime As DateTime = "01/01/1900" + " " + txtAT.Text

            If (txtAT.Text <> "") Then
                Dim totToMin As DateTime = Convert.ToDateTime(txtAT.Text)
                Dim timeTo = totToMin.Hour * 60 + totToMin.Minute




                If (drpTime2.SelectedValue = 1 And timeTo > 720) Then
                    'avToTime = "01/01/1900" + " " + txtAT.Text + "AM"
                    args.IsValid = False
                    'Else
                    '    avToTime = "01/01/1900" + " " + txtAT.Text + "PM"
                    '    'dt = dt.ToString("dd/mm/yyyy HH:MM")

                End If


            End If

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
                    btnapplyroute.Enabled = True
                    If objcommon.ValidateControl(Page.Validators) = True Then

                        objatm.bankid = ddlcust.SelectedItem.Value
                        objatm.billtocustomerid = Me.ddlbilltocustomer.SelectedValue
                        objatm.customerids = Me.ddlcust.SelectedValue
                        objatm.atmnumber = txtatmcode.Text
                        objatm.custatmnumber = Me.txtcustatmnumber.Text
                        objatm.atmaddress = txtaddress.Text.Trim
                        objatm.locationid = ddlloc.SelectedItem.Value
                        objatm.landmarkid = ddlland.SelectedItem.Value
                        objatm.cityid = ddlcity.SelectedItem.Value
                        objatm.FeederBranchId = DdlFeederBranch.SelectedItem.Value
                        objatm.Tranxmodelid = ddlTranxModel.SelectedItem.Value
                        objatm.GLHead = Me.txtglhead.Text.Trim()
                        If chkAllDays.Checked = True Then
                            objatm.AvailableFrom = ""
                            objatm.AvailableTo = ""
                            objatm.IsOpen = 1 'open
                            divTime.Style.Add("display", "none")
                        Else
                            divTime.Style.Add("display", "block")
                            objatm.IsOpen = 0
                            If (drptime.SelectedValue = 1) Then
                                Dim dt As DateTime = "01/01/1900" + " " + txtAF.Text + "AM"
                                objatm.AvailableFrom = dt
                            Else
                                Dim dt As DateTime = "01/01/1900" + " " + txtAF.Text + "PM"
                                'dt = dt.ToString("dd/mm/yyyy HH:MM")
                                objatm.AvailableFrom = dt
                            End If
                            If (drpTime2.SelectedValue = 1) Then
                                Dim dt As DateTime = "01/01/1900" + " " + txtAT.Text + "AM"
                                objatm.AvailableTo = dt
                            Else
                                Dim dt As DateTime = "01/01/1900" + " " + txtAT.Text + "PM"
                                'dt = dt.ToString("dd/mm/yyyy HH:MM")
                                objatm.AvailableTo = dt
                            End If
                            If chkRuleEnabled.Checked = True Then
                                objatm.IsRuleEnable = 1 'IsRuleEnable
                            Else
                                objatm.IsRuleEnable = 0 'isruleEnable
                            End If

                        End If

                        objatm.AccessReasonId = ddlAvreason.SelectedValue



                        If approve_flg = 1 Then
                            objatm.statusid = 2
                        Else
                            If Request.QueryString("flg") = 4 Then
                                objatm.statusid = 3
                                objatm.IsTransferedAtm = 1
                                objatm.tratmid = Request.QueryString("atmtrid")
                            Else
                                objatm.statusid = 3
                                objatm.IsTransferedAtm = 0
                                objatm.tratmid = 0
                            End If
                        End If
                        objatm.pincode = txtpincode.Text
                        objatm.telephone = txttelephone.Text
                        objatm.faxno = txtfaxno.Text
                        objatm.flmbranchid = ddlbranch.SelectedItem.Value



                        objatm.cashbranchid = ddlcachbranch.SelectedItem.Value
                        objatm.SpokeLocid = ddlSpokeLoc.SelectedItem.Value
                        'objatm.responseareaid = 1 ' not in table
                        objatm.routeid = ddlroute.SelectedItem.Value
                        objatm.responsezoneid = ddlrzone.SelectedItem.Value
                        objatm.distkmfrombranch = txtbrdist.Text
                        objatm.nearestatmid = ddlatm.SelectedItem.Value
                        objatm.nearestatmiddistkm = IIf(txtdist.Text.Trim = "", 0, txtdist.Text.Trim)
                        'objatm.atmmodelid = ddlatmmodel.SelectedItem.Value
                        objatm.atmmodelseriesid = ddlmseries.SelectedItem.Value
                        objatm.atmmachinetypeid = ddlmac.SelectedItem.Value
                        objatm.networkid = ddlnetwork.SelectedItem.Value
                        objatm.atmmanufacturerid = ddlmanu.SelectedItem.Value
                        objatm.techcompanyid = ddltech.SelectedItem.Value
                        objatm.alarmcompanyid = ddlalarmcompany.SelectedItem.Value

                        objatm.IsVaulting = ddlIsVaulting.SelectedValue
                        objatm.isVIP = rblVipsite.SelectedValue
                        objatm.DBCheque = RadioButton5.Checked
                        If RadioButton1.Checked = True Then
                            objatm.SlaCode = "Daily"
                        Else
                            objatm.SlaCode = "NONDaily"
                        End If
                        'new column
                        objatm.stateid = ddlstate.SelectedItem.Value

                        objatm.upsmakeid = ddlUpsMake.SelectedValue



                        objatm.groutingstatus = rdbGroutingStatus.SelectedValue

                        objatm.withinmunclimit = rdbmunciplelimit.SelectedValue
                        objatm.upsatsite = rdbUpsatsite.SelectedValue
                        objatm.acatsite = rdbAcatsite.SelectedValue
                        objatm.ribbon = rdbRibbon.SelectedValue
                        objatm.depositoryoption = rdbDepository.SelectedValue


                        If txtNo_OF_AC.Text = "" Then
                            objatm.noofac = 0

                        Else
                            objatm.noofac = Convert.ToInt32(txtNo_OF_AC.Text)
                        End If
                        objatm.upssrno = txtUPS_SERIAL_NO.Text


                        If JPDMP.Checked = True Then
                            objatm.journalprintertype = "DMP"
                        ElseIf JPThermal.Checked = True Then
                            objatm.journalprintertype = "THERMAL"
                        Else
                            objatm.journalprintertype = "DISABLED"
                        End If



                        If RPTDMP.Checked = True Then
                            objatm.recieptprinttype = "DMP"
                        ElseIf RPTThermal.Checked = True Then
                            objatm.recieptprinttype = "THERMAL"
                        Else
                            objatm.recieptprinttype = "DISABLED"
                        End If

                       'added by priyanka 04102023

                        If rdbcasset.Checked = True Then
                            objatm.Cassettype = "NON SWAP"

                        ElseIf rdbcassetswap.Checked = True Then

                            objatm.Cassettype = "SWAP"
                        End If
                        'If (ddlIsVaulting.SelectedValue = 0) Then
                        '    objatm.IsVaulting = 0
                        'ElseIf (ddlIsVaulting.SelectedValue = 1) Then
                        '    objatm.IsVaulting = 1
                        'Else
                        '    objatm.IsVaulting = Nothing
                        'End If



                        objatm.MSPAcno = txtMspAcno.Text
                        If alarmy.Checked = True Then
                            objatm.alarm = 1 'alarm
                        Else
                            objatm.alarm = 0 'alarm
                        End If
                        objatm.machinesrno = txtmsrno.Text
                        objatm.atmsiteid = ddlsite.SelectedItem.Value
                        objatm.serviceid = ddlservice.SelectedItem.Value
                        objatm.timezoneid = ddltimezone.SelectedItem.Value
                        objatm.alert_monitored_cell = IIf(txtAlertMonitoredCall.Text = "", 0, txtAlertMonitoredCall.Text)
                        objatm.within_days = IIf(txtwithindays.Text = "", 0, txtwithindays.Text)
                        objatm.takeoverdate = objcommon.GetUSFormatDate(txtstatusdate.Text)
                        objatm.effectivedate = objcommon.GetUSFormatDate(txtstatusdate.Text) 'not on the screen
                        objatm.remarks = txtremarks.Text.Trim
                        objatm.AddedBy = Session("UserId")
                        objatm.ModifiedBy = Session("UserId")

                        objatm.isapproved = approve_flg
                        objatm.reasonid = ddlreason.SelectedItem.Value
                        objatm.TATRemarks = txttatremaks.Text.Trim

                        objatm.GSTStateID = ddlGSTState.SelectedItem.Value
                        objatm.ServiceingBranchID = ddlserviceingbranch.SelectedItem.Value ' SHAKTI 22.08.2017
                        objatm.ServiceingBranchGSTStateID = ddlserviceingbranchGst.SelectedItem.Value  ' SHAKTI 22.08.2017
                        'If rbstoptype.SelectedValue = 1 Then
                        '    objatm.stoptypeid = 1
                        'Else
                        '    objatm.stoptypeid = 2
                        'End If

                        ' Update on 20/04/2017 add new radiobutton 10C-11SR counter by Mrunmay Churi Start
                        objatm.stoptypeid = rbstoptype.SelectedItem.Value


 If (RblCommonCounter.SelectedValue = "N/A") Then

                            objatm.bnacrmmachineType_PDA = Rblmachinetype.SelectedValue.ToString()
                        Else
                            objatm.bnacrmmachineType_PDA = RblCommonCounter.SelectedValue.ToString()

                        End If

                        Dim machineTypeValue As String = Rblmachinetype.SelectedValue.ToString()
                        Dim numberPart As String = New String(machineTypeValue.Where(Function(ch) Char.IsDigit(ch)).ToArray())

                        If Not String.IsNullOrEmpty(numberPart) Then
                            objatm.bnacrmmachintype_display = "CNT-" & numberPart
                        Else
                            objatm.bnacrmmachintype_display = String.Empty
                        End If


                        objatm.noofmachinecounter_CRM = numberPart




  



                        If objatm.stoptypeid = 5 Then


                            'If rdbtnBNAtype1.Checked = True Then
                            '    objatm.bnacrmmachintype = "45SR"
                            'ElseIf rdbtnBNAtype2.Checked = True Then
                            '    objatm.bnacrmmachintype = "45V"
                            'ElseIf rdbtnBNAtype3.Checked = True Then
                            '    objatm.bnacrmmachintype = "11SR"
                            'End If


                            If Rblmachinetype.SelectedValue.Length = 0 Then

                                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Please select at lest one MachineType.');", True)
                                Return

                            Else

                                objatm.bnacrmmachintype = Rblmachinetype.SelectedValue.ToString()
                            End If


                        ElseIf objatm.stoptypeid = 6 Then


                            'If rdbtnCRMtyp1.Checked = True Then
                            '    objatm.bnacrmmachintype = "7C"
                            'ElseIf rdbtnCRMtyp2.Checked = True Then
                            '    objatm.bnacrmmachintype = "8C"
                            'ElseIf rdbtnCRMtyp3.Checked = True Then
                            '    objatm.bnacrmmachintype = "6C"
                            'ElseIf rdbtnCRMtyp4.Checked = True Then
                            '    objatm.bnacrmmachintype = "7C"
                            'ElseIf rdbtnCRMtyp5.Checked = True Then
                            '    objatm.bnacrmmachintype = "10C"
                            'End If

                            If Rblmachinetype.SelectedValue.Length = 0 Then

                                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Please select at lest one MachineType.');", True)
                                Return

                            Else

                                objatm.bnacrmmachintype = Rblmachinetype.SelectedValue.ToString()

                            End If



                        End If
                        ' Update on 20/04/2017 add new radiobutton 10C-11SR counter by Mrunmay Churi End

                        If rbonsite.Checked = True Then
                            objatm.onoffsite = True
                        Else
                            objatm.onoffsite = False
                        End If
                        ' objatm.insurancelimit = txtcashlimit.Text
                        If objatm.insurancelimit = 0 Then
                            objatm.insurancelimit = 0
                        Else
                            objatm.insurancelimit = txtcashlimit.Text
                        End If

                        '''''''''''''''''''''''''''''''''''''''''''''''''RouteID'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                        Dim dayno As Integer
                        Dim routeid As Integer
                        Dim datatable1 As New DataTable
                        Dim dr As DataRow


                        datatable1.Columns.Add("routeid")
                        datatable1.Columns.Add("dayno")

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
                        If (ddlSun.SelectedValue <> "0") Then
                            dr = datatable1.NewRow()
                            routeid = ddlSun.SelectedValue

                            dr("Routeid") = routeid
                            dr("dayno") = 7
                            datatable1.Rows.Add(dr)
                        Else

                            'datatable1.Columns.Add("routeid")
                            'datatable1.Columns.Add("dayno")
                            'objatm.objDatatable = datatable1
                        End If
                        objatm.objDatatable = datatable1

                        '''''''''''''''''''''''''''''''''''''''''''''''''End''''''''''''''''''''''''''''''''''''''''''''''''''''''


                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Or Request.QueryString("flg") = 4 Then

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
                            If ddlSun.SelectedItem.Text = "--Select--" Then
                                lblRMsg.Text = "Please select route for Sunday"
                                Exit Sub
                            End If




                            dval = objatm.Save()
                            If dval >= 0 Then
                                lblmessage.Text = REC_ADDED
                                objcommon.UpdateAtmForXml()
                            ElseIf dval = -1 Then
                                lblmessage.Text = REC_EXISTS
                            ElseIf dval = -3 Then
                                lblmessage.Text = "Take Over date cannot be less than hand over date."
                                lblmessage.ForeColor = Color.FromName("Red")
                            End If
                        ElseIf Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 5 Then
                            If Request.QueryString("flg") = 5 Then
                                objatm.atmid = Request.QueryString("atmid")
                            Else
                                objatm.atmid = Request.QueryString("id")
                            End If

                            Dim retVal As Integer
                            retVal = objatm.CheckFeederBranchUpdate
                            Dim ErrMsg As String = ""
                            If retVal = 0 Or retVal = -3 Then
                                dval = objatm.Edit
                                If dval >= 0 Then
                                    lblmessage.Text = REC_MODIDIED
                                    objcommon.UpdateAtmForXml()
                                ElseIf dval = -4 Then
                                    lblmessage.Text = "Take Over date cannot be less than hand over date."
                                    lblmessage.ForeColor = Color.FromName("Red")
                                Else
                                    lblmessage.Text = REC_EXISTS
                                End If
                                If dval >= 0 Then
                                    Dim obj1 As New BrinksArya.BusinessLogicLayer.Common
                                    obj1.UpdateXml()
                                    obj1.Dispose()
                                    If VReturn = True Then
                                        If Request.QueryString("flg") = 3 Then
                                            Server.Transfer(str1)
                                        Else
                                            'Server.Transfer("atm.aspx")
                                            Response.Redirect("atm.aspx")
                                        End If
                                    End If
                                End If
                            ElseIf retVal = -1 Then
                                MaintainScrollPositionOnPostBack = False
                                objSelAtm = objatm
                                VReturnFlag = VReturn

                                lblPopMessage.Text = " Selected ATM is already assigned to route. </br> Do you still want to update the feederbranch?"

                                PopMessageControl1.ImageUrl = "~/Images/User_Male_Information.png"
                                PopMessageControl1.Title = "Information"
                                PopMessageControl1.PopupButtonSet = PopupButtonSet.OkPostback Or PopupButtonSet.Close
                                PopMessageControl1.Show()

                            ElseIf retVal = -2 Then
                                MaintainScrollPositionOnPostBack = False
                                objSelAtm = objatm
                                VReturnFlag = VReturn

                                lblPopMessage.Text = " Selected ATM is already assigned to route.</br> Do you still want to update the feederbranch? "

                                PopMessageControl1.Title = "Information"
                                PopMessageControl1.ImageUrl = "~/Images/User_Male_Information.png"
                                PopMessageControl1.PopupButtonSet = PopupButtonSet.OkPostback Or PopupButtonSet.Close
                                PopMessageControl1.Show()

                            End If
                        End If
                    End If

                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally


            End Try
        End Sub


        'Protected Sub btnrplno_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnrplno.Click

        '    'updrpl.Update()
        '    'ConfrplMsgbox.Hide()
        '    Return
        '    'Searchcriteria()
        '    'GetRouteInfoForCBR(ddlatm.SelectedValue, parseDateTime)
        'End Sub

        Public Sub TakenOver()
            Application.Lock()
            Application("TakenOver") += 1
            Application.UnLock()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -1
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -1
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub

        Private Sub ddlloc_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlloc.SelectedIndexChanged
            BindLandmark(ddlloc.SelectedItem.Value)
        End Sub

        Private Sub ddlatmmodel_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmmodel.SelectedIndexChanged
            Call BindAtmSeries(ddlatmmodel.SelectedItem.Value)
        End Sub
        Private Sub ddlcachbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcachbranch.SelectedIndexChanged
            'Call BindLocation(ddlcachbranch.SelectedItem.Value)
            'Call BindRoute(ddlcachbranch.SelectedItem.Value)
            'Call BindAtm(ddlcachbranch.SelectedItem.Value)
            'Call BindCust(ddlcachbranch.SelectedItem.Value, ddlbilltocustomer.SelectedItem.Value)
            'Call BindSpokelocation(ddlcachbranch.SelectedItem.Value)
            GetGSTstateservice()

        End Sub

        Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.ServerClick
            SubmitValue(False, 1)
        End Sub
        Private Sub lbSave_ServerClick1(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, 0)
        End Sub
        Private Sub ddlcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcust.SelectedIndexChanged
            BindResZone(ddlcust.SelectedItem.Value)
            BindDaily()
            Call BindFeederBranch(ddlcachbranch.SelectedItem.Value, ddlbilltocustomer.SelectedItem.Value, ddlcust.SelectedItem.Value)
            'shakti 22.08.2017


            Call BindCRMBNAMachineType(ddlbilltocustomer.SelectedValue, ddlcust.SelectedValue, rbstoptype.SelectedItem.ToString())

            'end



        End Sub
        Private Sub ddlland_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlland.SelectedIndexChanged
            Call BindAtm(ddlcachbranch.SelectedItem.Value)
            Call BindSite(ddlland.SelectedItem.Value)
        End Sub

        Protected Sub ddlbilltocustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbilltocustomer.SelectedIndexChanged
            'Me.ddlcachbranch.ClearSelection()
            ' Me.ddlbranch.ClearSelection()
            Call BindCust(ddlbranch.SelectedItem.Value, ddlbilltocustomer.SelectedItem.Value)
            'shakti 22.08.2017
            Rblmachinetype.DataSource = ""
            Rblmachinetype.DataBind()
            'end


            ' Call BindCust(-1, -1)
        End Sub
        Sub bindTransxModel()
            Dim sql As String

            sql = "select transxModelid,tranxModel from T_ATM_TransxMode"

            Me.ddlTranxModel.DataSource = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            Me.ddlTranxModel.DataBind()
            Me.ddlTranxModel.Items.Insert(0, New ListItem("--Select--", 0))

        End Sub

        Private Sub ddlsite_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlsite.SelectedIndexChanged

            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm


            If Request.QueryString("flg") = 2 Then
                'If atmsiteidnew = ddlsite.SelectedValue Then


                '    atmleveladd()

                objatm.atmsiteid = ddlsite.SelectedValue
                objatm.atmid = Request.QueryString("id")
                objatm.action = "Modify"
                Dim atmlevel As Integer = objatm.GetAtmLevel()
                lblatmlevel.Text = atmlevel.ToString()
            ElseIf Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then

                objatm.atmsiteid = ddlsite.SelectedValue
                objatm.atmid = 0
                objatm.action = "ADD"
                Dim atmlevel As Integer = objatm.GetAtmLevel()
                lblatmlevel.Text = atmlevel.ToString()

            End If



        End Sub


        Sub atmleveladd()

            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            objatm.atmsiteid = ddlsite.SelectedValue
            objatm.atmid = 0
            objatm.action = "ADD"
            Dim atmlevel As Integer = objatm.GetAtmLevel()
            lblatmlevel.Text = atmlevel.ToString()

        End Sub

        Protected Sub PopMessageControl1_OkClicked(ByVal sender As Object, ByVal e As System.EventArgs)

            MaintainScrollPositionOnPostBack = True
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            Try
                objSelAtm.flag = "YES"
                dval = objSelAtm.Edit()
                If dval >= 0 Then
                    lblmessage.Text = REC_MODIDIED
                    objcommon.UpdateAtmForXml()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), UniqueID, "$('#" + PopMessageControl1.PopUpId + "').dialog('close');", True)

                    'Me.Page.ClientScript.RegisterStartupScript(Me.GetType(), "popUpMessage", "$('#messageDialog').dialog("close");", True)
                    Return
                ElseIf dval = -4 Then
                    lblmessage.Text = "Take Over date cannot be less than hand over date."
                    lblmessage.ForeColor = Color.FromName("Red")
                    'updrpl.Update()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), UniqueID, "$('#" + PopMessageControl1.PopUpId + "').dialog('close');", True)

                    Return

                ElseIf dval = -5 Then
                    lblmessage.Text = "Please contact your administrator."
                    lblmessage.ForeColor = Color.FromName("Red")
                    'updrpl.Update()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), UniqueID, "$('#" + PopMessageControl1.PopUpId + "').dialog('close');", True)

                    Return
                Else
                    lblmessage.Text = REC_EXISTS
                    'updrpl.Update()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), UniqueID, "$('#" + PopMessageControl1.PopUpId + "').dialog('close');", True)

                    Return
                End If
                If dval >= 0 Then
                    Dim obj1 As New BrinksArya.BusinessLogicLayer.Common
                    obj1.UpdateXml()
                    obj1.Dispose()
                    If VReturnFlag = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            'Server.Transfer("atm.aspx")
                            Response.Redirect("atm.aspx")
                        End If
                    End If
                End If
                'If retVal < 0 Then
                '    ScriptManager.RegisterStartupScript(Me, Me.GetType, UniqueID, " alert('Error occur while editing atm information.');", True)
                '    RegisterClientScriptBlock("scr", "<script language=JavaScript>alert('Error occur while deleting CBR.')</script>")
                'Else
                '    ScriptManager.RegisterStartupScript(Me, Me.GetType, UniqueID, " alert('ATM modified successfully.');", True)
                '    RegisterClientScriptBlock("scr", "<script language=JavaScript>alert('CBR deleted successfully.')</script>")

                '    ConfrplMsgbox.Hide()

                'End If
                ' PopMessageControl1.Hide()

            Catch er As Exception
                Call TrapError(er)
            Finally

                objcommon.Dispose()
            End Try
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindLocation(ddlbranch.SelectedItem.Value)
            Call BindRoute(ddlbranch.SelectedItem.Value)
            Call BindAtm(ddlbranch.SelectedItem.Value)
            Call BindCust(ddlbranch.SelectedItem.Value, ddlbilltocustomer.SelectedItem.Value)
            Call BindSpokelocation(ddlbranch.SelectedItem.Value)

            ddlcachbranch.SelectedValue = ddlbranch.SelectedItem.Value

            Call BindRoute(ddlbranch.SelectedValue)
            Call Bindroute1(ddlbranch.SelectedValue)
            Call Bindroutemon(ddlbranch.SelectedValue)
            Call Bindroutetue(ddlbranch.SelectedValue)
            Call Bindroutewed(ddlbranch.SelectedValue)
            Call Bindroutethur(ddlbranch.SelectedValue)
            Call Bindroutefri(ddlbranch.SelectedValue)
            Call Bindroutesat(ddlbranch.SelectedValue)
            Call Bindroutesun(ddlbranch.SelectedValue)

            GetGSTServicingBranch(ddlbranch.SelectedValue)
            GetGSTstateservicebind(ddlserviceingbranch.SelectedValue)

        End Sub

        ' added by shakti on 21.08.2017 for bind BNA CRM Machine type 
        Public Sub BindCRMBNAMachineType(ByVal Billtocustomerid As Integer, ByVal servicecustomerid As Integer, ByVal STOPTYPENAME As String)

            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()
            'Dim sqlquery As String = "SELECT *  from Tbl_BranchwiseImage where  IsallowedHoildayRoute=1 and brnachid = " + HdnBranchid.Value + ""
            Dim sqlquery As String = "select CounterTypeDisplay,CounterTypeValue  from Tbl_CrmBnaCountertype  WHERE Isdeleted<>1 and billtocustomerid=" & Billtocustomerid & "   and servicecustomerid=" & servicecustomerid & " and  stoptype='" & STOPTYPENAME & "'"


            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                Rblmachinetype.DataSource = dt
                Rblmachinetype.DataBind()


            Else


                Rblmachinetype.DataSource = ""
                Rblmachinetype.DataBind()

            End If




        End Sub


        ' shakti 22.08.2017

        Public Sub GetGSTstateservice()


            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()

            'Dim sqlquery As String = "select stateid, statename+' - '+statecode as statename from bamdb.dbo.GST_StateMaster order by statename"

            Dim sqlquery As String = "select stateid, statename+' - '+statecode as statename from bamdb.dbo.GST_StateMaster order by statename"

            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                ddlserviceingbranchGst.DataSource = dt
                ddlserviceingbranchGst.DataBind()
                ddlserviceingbranchGst.Items.Insert(0, "--select--")



            End If

        End Sub

        Public Sub GetGSTServicingBranch(ByVal Branchid As Integer)

            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()

            Dim sqlquery As String = "select t1.branchid,servicingbranchid,branchname from  T_ServicingBranchMapping t1 join V_Branch t2 on t1.branchid=t2.branchid where t2.branchid= " & Branchid & ""

            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                ddlserviceingbranch.SelectedValue = dt.Rows(0)("ServicingBranchID")
				else	
				
                   ddlserviceingbranch.SelectedIndex = 0
            End If


        End Sub


        Public Sub GetGSTstateservicebind(ByVal Branchid As Integer)

            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()

            Dim sqlquery As String = "select isnull(GSTStateID,0) as GSTStateID,t2.stateid from  v_branch t1 inner join v_city t2 on t2.cityid=t1.cityid where t1.branchid=" & Branchid & ""



            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                ddlserviceingbranchGst.SelectedValue = dt.Rows(0)("GSTStateID")
				else
				
                 ddlserviceingbranchGst.SelectedIndex = 0
            End If


        End Sub





        Protected Sub rbstoptype_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles rbstoptype.SelectedIndexChanged
            BindService()
            If rbstoptype.SelectedItem.Value = 5 Then
                ddlservice.Items.FindByValue(19).Selected = True
                ddlservice.Enabled = False

                BindCRMBNAMachineType(ddlbilltocustomer.SelectedValue, ddlcust.SelectedValue, rbstoptype.SelectedItem.ToString())




            ElseIf rbstoptype.SelectedItem.Value = 6 Then
                ddlservice.Items.FindByValue(20).Selected = True
                ddlservice.Enabled = False
                BindCRMBNAMachineType(ddlbilltocustomer.SelectedValue, ddlcust.SelectedValue, rbstoptype.SelectedItem.ToString())



            Else
                ddlservice.Enabled = True

                Rblmachinetype.DataSource = ""
                Rblmachinetype.DataBind()


            End If
            'If Me.rbstoptype.Items.FindByValue(5).Selected = True Then
            '    rowbnahide.Visible = True
            '    rowcrmhide.Visible = False

            'ElseIf Me.rbstoptype.Items.FindByValue(6).Selected = True Then
            '    rowbnahide.Visible = False
            '    rowcrmhide.Visible = True



            'Else
            '    rowbnahide.Visible = False
            '    rowcrmhide.Visible = False

            'End If
        End Sub

        Public Function GetDatatable(ByVal strQuery As String) As DataTable

            Dim dt As New DataTable
            Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            'Dim connStr As String = ConfigurationManager.AppSettings("connectionString")

            Dim con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand(strQuery, con)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)

            Return dt
        End Function

        Public Sub BindGSTState()
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select stateid,statename from GST_StateMaster order by statename"
            dt = GetDatatable(strQuery)

            With ddlGSTState
                ddlGSTState.DataSource = dt
                ddlGSTState.DataTextField = "statename"
                ddlGSTState.DataValueField = "stateid"
                ddlGSTState.DataBind()
                'ddlGSTState.Items.Insert(0, "--Select--")
                ddlGSTState.Items.Insert(0, New ListItem("--Select--", "0"))
            End With
        End Sub

        Protected Sub ddlcity_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlcity.SelectedIndexChanged
            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select isnull(GSTStateID,0) as GSTStateID,stateid from V_city where cityid=" & ddlcity.SelectedItem.Value & ""
            dt = GetDatatable(strQuery)
            If dt.Rows.Count > 0 Then
                ddlGSTState.SelectedValue = dt.Rows(0)("GSTStateID")
                ddlstate.SelectedValue = dt.Rows(0)("stateid")
            End If
        End Sub

        Sub Bindroute1(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            'objbranch.OrderBy = " Order by routeno"
            'objbranch.WhereClause = " where branchid= " & branchid
            Me.ddlroute1.DataSource = Get_BranchRoute1(branchid)
            Me.ddlroute1.DataBind()
            ddlroute1.Items.Insert(0, New ListItem("--Select--", 0, True))
            objbranch.Dispose()
        End Sub
        Sub Bindroutemon(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "1"
            'objbranch.OrderBy = " Order by routeno"
            'objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlmon.DataSource = Get_BranchRoutemtwtfs(branchid, dayno)
            Me.ddlmon.DataBind()
            ddlmon.Items.Insert(0, New ListItem("--Select--", 0, True))

            objbranch.Dispose()
        End Sub
        Sub Bindroutetue(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "2"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddltue.DataSource = Get_BranchRoutemtwtfs(branchid, dayno)
            Me.ddltue.DataBind()
            ddltue.Items.Insert(0, New ListItem("--Select--", 0, True))
            objbranch.Dispose()
        End Sub
        Sub Bindroutewed(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "3"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlwed.DataSource = Get_BranchRoutemtwtfs(branchid, dayno)
            Me.ddlwed.DataBind()
            ddlwed.Items.Insert(0, New ListItem("--Select--", 0, True))
            objbranch.Dispose()
        End Sub
        Sub Bindroutethur(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "4"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlthur.DataSource = Get_BranchRoutemtwtfs(branchid, dayno)
            Me.ddlthur.DataBind()
            ddlthur.Items.Insert(0, New ListItem("--Select--", 0, True))
            objbranch.Dispose()
        End Sub
        Sub Bindroutefri(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "5"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = " where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlfri.DataSource = Get_BranchRoutemtwtfs(branchid, dayno)
            Me.ddlfri.DataBind()
            ddlfri.Items.Insert(0, New ListItem("--Select--", 0, True))
            objbranch.Dispose()
        End Sub
        Sub Bindroutesat(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "6"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = "where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlsat.DataSource = Get_BranchRoutemtwtfs(branchid, dayno)
            Me.ddlsat.DataBind()
            ddlsat.Items.Insert(0, New ListItem("--Select--", 0, True))
            objbranch.Dispose()
        End Sub
        Sub Bindroutesun(ByVal branchid As Integer)
            Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.BranchRoute
            Dim dayno As String = "7"
            objbranch.OrderBy = " Order by routeno"
            objbranch.WhereClause = "where branchid= " & branchid & "  and dayno = " + dayno
            Me.ddlSun.DataSource = Get_BranchRoutemtwtfs(branchid, dayno)
            Me.ddlSun.DataBind()
            ddlSun.Items.Insert(0, New ListItem("--Select--", 0, True))
            objbranch.Dispose()
        End Sub

        Private Sub Binddayrouteno(ByVal atid As Integer, ByVal brid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.Stops

            'Call BindRoute(ddlbranch.SelectedValue)
            'Call Bindroute1(ddlbranch.SelectedValue)
            'Call Bindroutemon(ddlbranch.SelectedValue)
            'Call Bindroutetue(ddlbranch.SelectedValue)
            'Call Bindroutewed(ddlbranch.SelectedValue)
            'Call Bindroutethur(ddlbranch.SelectedValue)
            'Call Bindroutefri(ddlbranch.SelectedValue)
            'Call Bindroutesat(ddlbranch.SelectedValue)

            Dim dtstoproute As DataTable = Getrouteatm(brid, atid)
            If dtstoproute.Rows.Count > 0 Then
                For Each dr As DataRow In dtstoproute.Rows

                    Dim dayno As Integer = dr("dayno")
                    Dim routeid As String = dr("routeid")
                    Dim routeno As String = dr("routeno")
                    If dayno = 1 Then
                        Dim dtstoproutemon As DataTable = Getroutemon(brid, atid, dayno, routeid)
                        ddlmon.DataSource = dtstoproutemon
                        ddlmon.DataTextField = "routeno"
                        ddlmon.DataValueField = "routeid"
                        ddlmon.DataBind()
                        ddlmon.Width = 80
                        ddlmon.Enabled = False
                    End If
                    If dayno = 2 Then
                        Dim dtstoproutethu As DataTable = Getroutemon(brid, atid, dayno, routeid)
                        ddltue.DataSource = dtstoproutethu
                        ddltue.DataTextField = "routeno"
                        ddltue.DataValueField = "routeid"
                        ddltue.DataBind()
                        ddltue.Width = 80
                        ddltue.Enabled = False
                    End If
                    If dayno = 3 Then
                        Dim dtstoproutewed As DataTable = Getroutemon(brid, atid, dayno, routeid)
                        ddlwed.DataSource = dtstoproutewed
                        ddlwed.DataTextField = "routeno"
                        ddlwed.DataValueField = "routeid"
                        ddlwed.DataBind()
                        ddlwed.Width = 80
                        ddlwed.Enabled = False
                    End If
                    If dayno = 4 Then
                        Dim dtstoproutethur As DataTable = Getroutemon(brid, atid, dayno, routeid)
                        ddlthur.DataSource = dtstoproutethur
                        ddlthur.DataTextField = "routeno"
                        ddlthur.DataValueField = "routeid"
                        ddlthur.Width = 80
                        ddlthur.DataBind()
                        ddlthur.Enabled = False
                    End If
                    If dayno = 5 Then
                        Dim dtstoproutefri As DataTable = Getroutemon(brid, atid, dayno, routeid)
                        ddlfri.DataSource = dtstoproutefri
                        ddlfri.DataTextField = "routeno"
                        ddlfri.DataValueField = "routeid"
                        ddlfri.DataBind()
                        ddlfri.Width = 80
                        ddlfri.Enabled = False
                    End If
                    If dayno = 6 Then
                        Dim dtstoproutesat As DataTable = Getroutemon(brid, atid, dayno, routeid)
                        ddlsat.DataSource = dtstoproutesat
                        ddlsat.DataTextField = "routeno"
                        ddlsat.DataValueField = "routeid"
                        ddlsat.Width = 80
                        ddlsat.DataBind()
                        ddlsat.Enabled = False
                    End If
                    If dayno = 7 Then
                        Dim dtstoproutesat As DataTable = Getroutemon(brid, atid, dayno, routeid)
                        ddlSun.DataSource = dtstoproutesat
                        ddlSun.DataTextField = "routeno"
                        ddlSun.DataValueField = "routeid"
                        ddlSun.Width = 80
                        ddlSun.DataBind()
                        ddlSun.Enabled = False
                    End If
                    ddlroute1.Enabled = False
                Next

            Else
                'lblClientCode.Visible = False
            End If


        End Sub
        Public Function Getrouteatm(ByVal branchid As Integer, ByVal atmid As Integer) As DataTable

            Dim dt As DataTable, strQuery As String = ""
            strQuery = "exec SP_GetATMroutedays " & branchid & "," & atmid & ""
            dt = GetDatatable(strQuery)
            Return dt
        End Function

        Public Function Getroutemon(ByVal branchid As Integer, ByVal atmid As Integer, ByVal dayno As Integer, ByVal routeid As Integer) As DataTable
            Dim dt As DataTable, strQuery As String = ""
            strQuery = "exec SP_GetATMrouteupdatemon " & branchid & "," & atmid & "," & dayno & "," & routeid & ""
            dt = GetDatatable(strQuery)
            Return dt

        End Function
        Public Function Get_BranchRoutemtwtfs(ByVal branchid As Integer, ByVal dayno As Integer) As DataTable
            Dim dt As DataTable, strQuery As String = ""
            strQuery = "select routeid,routeno from V_BranchRoutedaywiseForATM   where branchid= " & branchid & "  and dayno = " & dayno & " Order by routeno"
            dt = GetDatatable(strQuery)
            Return dt

        End Function
        Public Function Get_BranchRoute1(ByVal branchid As Integer) As DataTable
            Dim dt As DataTable, strQuery As String = ""
            strQuery = "select Routeid,RouteNo from vw_distinctrouteroutenoForATM where branchid= " & branchid & "  Order by routeno"
            dt = GetDatatable(strQuery)
            Return dt

        End Function

        Protected Sub btnapplyroute_Click(sender As Object, e As System.EventArgs) Handles btnapplyroute.Click
            If ddlroute1.SelectedIndex <> "0" Then
                Dim routeid1 As String = ddlroute1.SelectedValue
                Call Bindroutemon(ddlbranch.SelectedValue)
                'ddlmon.SelectedValue = routeid1
                Dim item As ListItem = ddlmon.Items.FindByValue(ddlroute1.SelectedValue)
                If item IsNot Nothing Then
                    ddlmon.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutetue(ddlbranch.SelectedValue)
                'ddltue.SelectedValue = routeid1
                Dim item1 As ListItem = ddltue.Items.FindByValue(ddlroute1.SelectedValue)
                If item1 IsNot Nothing Then
                    ddltue.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutewed(ddlbranch.SelectedValue)
                'ddlwed.SelectedValue = routeid1
                Dim item2 As ListItem = ddlwed.Items.FindByValue(ddlroute1.SelectedValue)
                If item2 IsNot Nothing Then
                    ddlwed.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutethur(ddlbranch.SelectedValue)
                'ddlthur.SelectedValue = routeid1
                Dim item3 As ListItem = ddlthur.Items.FindByValue(ddlroute1.SelectedValue)
                If item3 IsNot Nothing Then
                    ddlthur.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutefri(ddlbranch.SelectedValue)
                'ddlfri.SelectedValue = routeid1
                Dim item4 As ListItem = ddlfri.Items.FindByValue(ddlroute1.SelectedValue)
                If item4 IsNot Nothing Then
                    ddlfri.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
                Call Bindroutesat(ddlbranch.SelectedValue)
                'ddlsat.SelectedValue = routeid1
                Dim item5 As ListItem = ddlsat.Items.FindByValue(ddlroute1.SelectedValue)
                If item5 IsNot Nothing Then
                    ddlsat.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If

                Call Bindroutesun(ddlbranch.SelectedValue)
                'ddlsat.SelectedValue = routeid1
                Dim item6 As ListItem = ddlSun.Items.FindByValue(ddlroute1.SelectedValue)
                If item6 IsNot Nothing Then
                    ddlSun.Items.FindByValue(ddlroute1.SelectedValue).Selected = True
                End If
            Else

                Call Bindroutemon(ddlbranch.SelectedValue)
                Call Bindroutetue(ddlbranch.SelectedValue)
                Call Bindroutewed(ddlbranch.SelectedValue)
                Call Bindroutethur(ddlbranch.SelectedValue)
                Call Bindroutefri(ddlbranch.SelectedValue)
                Call Bindroutesat(ddlbranch.SelectedValue)
                Call Bindroutesun(ddlbranch.SelectedValue)
            End If
        End Sub
        ' shakti 22.08.2017
        Protected Sub ddlserviceingbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlserviceingbranch.SelectedIndexChanged


            ' GetGSTstateservicebind(ddlserviceingbranch.SelectedValue)

        End Sub
    End Class


End Namespace


