Imports System.Data.SqlClient
Imports System.Data
Imports System.Globalization

Namespace BASS

    Partial Class AmPmDelayReport
        Inherits System.Web.UI.Page
        Private viewflag As Boolean = True
        Private dVal As Integer


        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            'Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = 3 'retval = BassMst.GetPermission("APMDelayReport.aspx")
                        If retval > 0 Then
                            lbltitle.Text = "Select Criteria to view the report"
                            'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                            'txtrundate.Text = objcommon.getBritishFormatDate(Now.Date)
                            'Call bindshift()
                            Call bindregion()
                            ' Call bindbranch()
                            txtfromdt.Text = objcommon.getBritishFormatDate(Now.Date)
                            txttodt.Text = objcommon.getBritishFormatDate(Now.Date)
                            Call bindmonth()
                            Call bindyear()
                            If rdbtnattendanceregister.Checked = True Then
                                amdelayrow.Visible = False
                                pmdelayrow.Visible = False
                                dutyhoursrow.Visible = False
                                otrow.Visible = False
                                reportyyrow.Visible = False
                                rolltypeid.Visible = True
                                rdbtnAll.Checked = True
                                rdbtnoffrole.Checked = False
                                rdbtnOnrole.Checked = False
                                rowfromdate.Visible = True
                                rowtodateid.Visible = True
                                yrmonthrow.Visible = False
                            ElseIf rdbtnEmpattendance.Checked = True Then
                                amdelayrow.Visible = False
                                pmdelayrow.Visible = False
                                dutyhoursrow.Visible = False
                                otrow.Visible = False
                                reportyyrow.Visible = False
                                rolltypeid.Visible = True
                                rdbtnAll.Checked = True
                                rdbtnoffrole.Checked = False
                                rdbtnOnrole.Checked = False
                                rowfromdate.Visible = True
                                rowtodateid.Visible = True
                                yrmonthrow.Visible = True
                            Else
                                txtamdelay.Text = 0
                                txtpmdelay.Text = 0
                                txtdutyhours.Text = 0
                                txtot.Text = 0
                                rdbbyroute.Checked = True
                                txtamdelay.Enabled = False
                                txtpmdelay.Enabled = False
                                txtdutyhours.Enabled = False
                                txtot.Enabled = False
                                rowfromdate.Visible = True
                                rowtodateid.Visible = True
                                yrmonthrow.Visible = False
                            End If
                            '            Call bindbillcust()

                            '            Call Bindmonth(ddlfrommonth)
                            '            Call BindYear(ddlfromyear, 2006)
                            '            Call Bindmonth(ddltomonth)
                            '            Call BindYear(ddltoyear, 2006)

                            '            viewflag = True
                            '            'lbsubmit.Attributes.Add("onclick", "return validate();")
                            '        Else
                            '            viewflag = False
                        End If
                    End If

                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../blankpage.aspx")
                End Try
            End If
        End Sub

        Public Sub bindregion()
            Dim Objzone As New BASS.BrinksArya.BusinessLogicLayer.zone
            Objzone.OrderBy = " order by zonename "
            chkzone.DataSource = Objzone.Get_zone(False)
            chkzone.DataBind()
            Objzone.Dispose()
        End Sub
        Sub bindmonth()
            If ddlmonth.Items.Count = 0 Then
                For month As Integer = 1 To 12 Step 1
                    Dim monthName As String = DateTimeFormatInfo.CurrentInfo.GetMonthName(month)
                    ddlmonth.Items.Add(New ListItem(monthName, month.ToString().PadLeft(2, "0")))
                Next
                ddlmonth.SelectedIndex = DateTime.Now.Month - 1
            End If
            'ddlmonth.Items.FindByValue(System.DateTime.Now.Month.ToString()).Selected = True
        End Sub
        Public Sub bindyear()
            'If ddlYear.Items.Count = 0 Then
            '    For c = 2016 To 2025 Step 1
            '        ddlYear.Items.Add(c.ToString())
            '    Next
            '    ddlYear.Items.FindByValue(System.DateTime.Now.Year.ToString()).Selected = True
            'End If
            If ddlYear.Items.Count = 0 Then
                Dim currentYear As Integer = DateTime.Now.Year
                For i = 2016 To currentYear Step 1
                    ddlYear.Items.Add(i)
                Next
                ddlYear.Items.FindByValue(System.DateTime.Now.Year.ToString()).Selected = True
            End If
        End Sub


        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by branchname"

            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            dr = Objbranch.Getbranch(False)

            Me.ckbranch.DataSource = dr
            Me.ckbranch.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Private Function WhereClauseForEmployee() As String
            Dim strQuery As New StringBuilder

            If Me.ddlstatus.SelectedValue <> -1 Then
                strQuery.Append(" and statusid = " & Me.ddlstatus.SelectedValue.ToString())
            End If

            Return strQuery.ToString()
        End Function
        Protected Sub ckbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ckbranch.SelectedIndexChanged



            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            bids = objcommon.GetControlValue(ckbranch)
            Dim whereclause As String = " where branchid in (" & IIf(bids = "", 0, bids) & ") " & WhereClauseForEmployee()
            BindEmployee(whereclause)
            objcommon.Dispose()
            rdbtnAll.Checked = True
            rdbtnoffrole.Checked = False
            rdbtnOnrole.Checked = False

            If rdbtnAmPmdelay.Checked = True Then
                rdbtnAll.Checked = False
                rdbtnoffrole.Checked = True
                rdbtnOnrole.Checked = False
                bids = objcommon.GetControlValue(ckbranch)
                whereclause = " where branchid in (" & IIf(bids = "", 0, bids) & ") and EmployeeRollType='Off Role' " & WhereClauseForEmployee()
                BindEmployeerollwise(whereclause)
            End If

        End Sub



        Private Sub BindEmployee(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by fname"
            chkemployeename.DataSource = Objstate.GetEmployee(False)
            chkemployeename.DataBind()
            Objstate.Dispose()
        End Sub
        Private Sub BindEmployeerollwise(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by fname"
            chkemployeename.DataSource = Objstate.GetEmployeerollwise(False)
            chkemployeename.DataBind()
            Objstate.Dispose()
        End Sub
        Public Sub bindbranch(ByVal zoneid As String)
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.OrderBy = " order by branchname "
            Objbranch.WhereClause = Session("BRANCH_IDS") & " and zoneid in (" & zoneid & ")"
            ckbranch.DataSource = Objbranch.Getbranch(False)
            ckbranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim jscript As String = ""
            Dim ot As Integer
            Dim PMDelay As Integer
            Dim AMDelay As Integer
            Dim DutyHrs As Integer
            Dim empid As String
            Dim bids As String
            Dim zids As String
            Dim registertype As String
            Dim fromdate As String
            Dim todate As String
            Dim AMDelayCond As String
            Dim PMDelayCond As String
            Dim DutyHrCond As String
            Dim OTCond As String
            Dim reporttype As String
            Dim branchname1 As String
            Dim zonename1 As String
            Dim roll As String

            fromdate = txtfromdt.Text
            todate = txttodt.Text
            AMDelayCond = ddlAMCond.SelectedValue.ToString()
            PMDelayCond = ddlPMCond.SelectedValue.ToString()
            DutyHrCond = ddlDutycond.SelectedValue.ToString()
            OTCond = ddlOTCond.SelectedValue.ToString()
            If (rdbtnAmPmdelay.Checked = True) Then
                registertype = "AMPMDelay"
                'If chlallzone.Checked = True Then
                '    zids = ""
                'Else
                '    zids = objcommon.GetControlValue(Me.chkzone)
                'End If
                If chlallzone.Checked = True Then
                    zids = objcommon.GetControlValue(Me.chkzone)
                    'zids = ""
                    zonename1 = "ALL"
                Else
                    zids = objcommon.GetControlValue(Me.chkzone)
                    zonename1 = objcommon.GetControlTextValue(Me.chkzone)
                    If zids.Length > 2 Then
                        zonename1 = "ALL"
                    Else
                        zonename1 = objcommon.GetControlTextValue(Me.chkzone)
                    End If
                End If
            ElseIf rdbtnattendanceregister.Checked = True Then
                registertype = "AttendanceReg"
                If chlallzone.Checked = True Then
                    zids = objcommon.GetControlValue(Me.chkzone)
'zids = ""
                    zonename1 = "ALL"
                Else
                    zids = objcommon.GetControlValue(Me.chkzone)
                    zonename1 = objcommon.GetControlTextValue(Me.chkzone)
                    If zids.Length > 2 Then
                        zonename1 = "ALL"
                    Else
                        zonename1 = objcommon.GetControlTextValue(Me.chkzone)
                    End If
                End If
            Else
                registertype = "Empattendance"
                If chlallzone.Checked = True Then
                   zids = objcommon.GetControlValue(Me.chkzone)
'zids = ""
                    zonename1 = "ALL"
                Else
                    zids = objcommon.GetControlValue(Me.chkzone)
                    zonename1 = objcommon.GetControlTextValue(Me.chkzone)
                    If zids.Length > 2 Then
                        zonename1 = "ALL"
                    Else
                        zonename1 = objcommon.GetControlTextValue(Me.chkzone)
                    End If
                End If
            End If
            If (rdbByemployee.Checked = True) Then
                reporttype = "emp"
            Else
                reporttype = "route"
            End If

            If (rdbtnAmPmdelay.Checked = True) Then
                'If (objcommon.GetControlValue(ckbranch) = "") Then
                '    bids = Session("branchids")
                '    'jscript = "<script language=JavaScript>alert('Please select branch.')</script>"
                '    'RegisterClientScriptBlock("scr", jscript)
                '    'Exit Sub
                'Else
                '    bids = objcommon.GetControlValue(ckbranch)
                'End If
                If (objcommon.GetControlValue(ckbranch) = "") Then
                    bids = Session("branchids")
                    branchname1 = "ALL"
                Else
                    bids = objcommon.GetControlValue(ckbranch)
                    If bids.Length > 2 Then
                        branchname1 = "ALL"
                    Else
                        branchname1 = objcommon.GetControlTextValue(Me.ckbranch)
                    End If
                End If
            ElseIf rdbtnattendanceregister.Checked = True Then
                If (objcommon.GetControlValue(ckbranch) = "") Then
                    bids = Session("branchids")
                    branchname1 = "ALL"
                Else
                    bids = objcommon.GetControlValue(ckbranch)
                    If bids.Length > 2 Then
                        branchname1 = "ALL"
                    Else
                        branchname1 = objcommon.GetControlTextValue(Me.ckbranch)
                    End If
                End If
            Else
                If (objcommon.GetControlValue(ckbranch) = "") Then
                    bids = Session("branchids")
                    branchname1 = "ALL"
                Else
                    bids = objcommon.GetControlValue(ckbranch)
                    If bids.Length > 2 Then
                        branchname1 = "ALL"
                    Else
                        branchname1 = objcommon.GetControlTextValue(Me.ckbranch)
                    End If
                End If


            End If
            If rdbtnattendanceregister.Checked = True Or rdbtnEmpattendance.Checked = True Then
                If rdbtnAll.Checked = True Then
                    roll = ""
                    If (objcommon.GetControlValue(chkemployeename) = "") Then
                        empid = ""
                    Else
                        If (ChkallEmp.Checked = True) Then
                            empid = ""
                        Else
                            empid = objcommon.GetControlValue(chkemployeename)
                        End If
                    End If
                ElseIf rdbtnOnrole.Checked = True Then
                    roll = "On Role"
                    If (objcommon.GetControlValue(chkemployeename) = "") Then
                        empid = ""
                    Else
                        If (ChkallEmp.Checked = True) Then
                            empid = ""
                        Else
                            empid = objcommon.GetControlValue(chkemployeename)
                        End If
                    End If
                Else
                    roll = "Off Role"
                    If (objcommon.GetControlValue(chkemployeename) = "") Then
                        empid = ""
                    Else
                        If (ChkallEmp.Checked = True) Then
                            empid = ""
                        Else
                            empid = objcommon.GetControlValue(chkemployeename)
                        End If
                    End If
                End If
            Else
                If (objcommon.GetControlValue(chkemployeename) = "") Then
                    empid = String.Empty
                Else
                    If (ChkallEmp.Checked = True) Then
                        empid = ""
                    Else
                        empid = objcommon.GetControlValue(chkemployeename)
                    End If
                End If
            End If

            If (txtot.Text = "") Then
                ot = Nothing
            Else
                ot = Convert.ToInt32(txtot.Text)
            End If
            If (txtdutyhours.Text = "") Then
                DutyHrs = Nothing
            Else
                DutyHrs = Convert.ToInt32(txtdutyhours.Text)
            End If
            If (txtamdelay.Text = "") Then
                AMDelay = Nothing
            Else
                AMDelay = Convert.ToInt32(txtamdelay.Text)
            End If
            If (txtpmdelay.Text = "") Then
                PMDelay = Nothing
            Else
                PMDelay = Convert.ToInt32(txtpmdelay.Text)
            End If

            objcommon.Dispose()
            If rdbtnAmPmdelay.Checked = True Then
                fromdate = objcommon.GetUSFormatDate(fromdate)
                todate = objcommon.GetUSFormatDate(todate)
            ElseIf rdbtnattendanceregister.Checked = True Then
                fromdate = objcommon.GetUSFormatDate(fromdate)
                todate = objcommon.GetUSFormatDate(todate)
            End If
            If rdbtnAmPmdelay.Checked = True Then
                Server.Transfer("ViewAMPMDelayRpt.aspx?zoneid=" & zids & "&branchid=" & bids & "&employeeid=" & empid & "&AMDelay=" & AMDelay & " &PMDelay=" & PMDelay & "&dutyhrs=" & DutyHrs & "&ot=" & ot & "&fromdate=" & fromdate & "&todate=" & todate & "&AMDelaycond=" & AMDelayCond & "&PMDelaycond=" & PMDelayCond & "&dutyhrscond=" & DutyHrCond & "&otcond=" & OTCond & "&reporttype=" & reporttype & "&registertype=" & registertype & "&branchall=" & branchname1 & "&zoneall=" & zonename1)
            ElseIf rdbtnattendanceregister.Checked = True Then
                Server.Transfer("ViewAMPMDelayRpt.aspx?zoneid=" & zids & "&branchid=" & bids & "&employeeid=" & empid & "&fromdate=" & fromdate & "&todate=" & todate & "&branchall=" & branchname1 & "&zoneall=" & zonename1 & "&registertype=" & registertype & "&roll=" & roll)
            Else
                Dim dt1 As String
                Dim dt2 As String
                Dim dt3 As String
                dt1 = ddlmonth.SelectedItem.Value
                dt2 = ddlYear.SelectedItem.Text
                Dim dtprevmonth As Integer
                Dim asspre As Integer
                asspre = 13
                If dt1 = 12 Then
                    dtprevmonth = dt1 - 1
                    Dim dtprevmonth1 As String
                    dtprevmonth1 = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dtprevmonth)
                    fromdate = "16" + "/" + dtprevmonth1 + "/" + dt2
                Else
                    If dt1 = 1 Then
                        dtprevmonth = asspre - 1
                        dt3 = dt2 - 1
                        Dim dtprevmonth1 As String
                        dtprevmonth1 = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dtprevmonth)
                        fromdate = "16" + "/" + dtprevmonth1 + "/" + dt3
                    Else
                        dtprevmonth = dt1 - 1
                        Dim dtprevmonth1 As String
                        dtprevmonth1 = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dtprevmonth)
                        fromdate = "16" + "/" + dtprevmonth1 + "/" + dt2
                    End If
                End If

                todate = "15" + "/" + dt1 + "/" + dt2

                fromdate = objcommon.GetUSFormatDate(fromdate)
                todate = objcommon.GetUSFormatDate(todate)

                'Dim strFromdate As String = DateTime.ParseExact(fromdate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                'Dim strFromdate As String = DateTime.ParseE(fromdate).ToString("MM/dd/yyyy")
                'Dim dtFromdate As DateTime = Convert.ToDateTime(strFromdate)
                Dim dtFromdate As DateTime = Convert.ToDateTime(fromdate)
                'Dim strTodatedate As String = DateTime.ParseExact(todate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                'Dim dtTodate As DateTime = Convert.ToDateTime(strTodatedate)
                Dim dtTodate As DateTime = Convert.ToDateTime(todate)
                Dim Datedifference As Integer = (dtTodate - dtFromdate).Days
                If Datedifference > 30 Then
                    'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('The date difference between From Date & To Date should not be more than 30 days');", True)
                    lbldisplay.Visible = True
                    lbldisplay.Text = "The date difference between From Date & To Date should not be more than 30 days"
                Else
                    Server.Transfer("ViewAMPMDelayRpt.aspx?zoneid=" & zids & "&branchid=" & bids & "&employeeid=" & empid & "&fromdate=" & fromdate & "&todate=" & todate & "&branchall=" & branchname1 & "&zoneall=" & zonename1 & "&registertype=" & registertype & "&roll=" & roll)
                End If
                End If
        End Sub

        Protected Sub chkzone_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles chkzone.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim zone = ObjCommon.GetControlValue(Me.chkzone)

            'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)
            If zone <> "" Then
                Call bindbranch(zone)
                rdbtnAll.Checked = True
                rdbtnoffrole.Checked = False
                rdbtnOnrole.Checked = False
            Else
                Call bindbranch(-1)
                chkemployeename.Items.Clear()
            End If

            ObjCommon.Dispose()
        End Sub

        Protected Sub rdbtnAmPmdelay_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnAmPmdelay.CheckedChanged
            If rdbtnAmPmdelay.Checked = True Then
                amdelayrow.Visible = True
                pmdelayrow.Visible = True
                dutyhoursrow.Visible = True
                otrow.Visible = True
                reportyyrow.Visible = True
                txtamdelay.Text = 0
                txtpmdelay.Text = 0
                txtdutyhours.Text = 0
                txtot.Text = 0
                rdbbyroute.Checked = True
                rolltypeid.Visible = False
                rowfromdate.Visible = True
                rowtodateid.Visible = True
                yrmonthrow.Visible = False
            ElseIf rdbtnattendanceregister.Checked = True Then
                amdelayrow.Visible = False
                pmdelayrow.Visible = False
                dutyhoursrow.Visible = False
                otrow.Visible = False
                reportyyrow.Visible = False
                rolltypeid.Visible = True
                rdbtnAll.Checked = True
                rdbtnoffrole.Checked = False
                rdbtnOnrole.Checked = False
                rowfromdate.Visible = True
                rowtodateid.Visible = True
                yrmonthrow.Visible = False
            Else
                amdelayrow.Visible = False
                pmdelayrow.Visible = False
                dutyhoursrow.Visible = False
                otrow.Visible = False
                reportyyrow.Visible = False
                rolltypeid.Visible = True
                rdbtnAll.Checked = True
                rdbtnoffrole.Checked = False
                rdbtnOnrole.Checked = False
                rowfromdate.Visible = False
                rowtodateid.Visible = False
                yrmonthrow.Visible = True
            End If
        End Sub

        Protected Sub rdbtnattendanceregister_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnattendanceregister.CheckedChanged
            If rdbtnAmPmdelay.Checked = True Then
                amdelayrow.Visible = True
                pmdelayrow.Visible = True
                dutyhoursrow.Visible = True
                otrow.Visible = True
                reportyyrow.Visible = True
                txtamdelay.Text = 0
                txtpmdelay.Text = 0
                txtdutyhours.Text = 0
                txtot.Text = 0
                rowfromdate.Visible = True
                rowtodateid.Visible = True
                yrmonthrow.Visible = False
            ElseIf rdbtnattendanceregister.Checked = True Then
                amdelayrow.Visible = False
                pmdelayrow.Visible = False
                dutyhoursrow.Visible = False
                otrow.Visible = False
                reportyyrow.Visible = False
                rolltypeid.Visible = True
                rdbtnAll.Checked = True
                rdbtnoffrole.Checked = False
                rdbtnOnrole.Checked = False
                chkemployeename.Items.Clear()
                ckbranch.Items.Clear()
                rowfromdate.Visible = True
                rowtodateid.Visible = True
                yrmonthrow.Visible = False
                For i As Integer = 0 To chkzone.Items.Count - 1
                    chkzone.ClearSelection()
                Next

            Else
                amdelayrow.Visible = False
                pmdelayrow.Visible = False
                dutyhoursrow.Visible = False
                otrow.Visible = False
                reportyyrow.Visible = False
                rolltypeid.Visible = True
                rdbtnAll.Checked = True
                rdbtnoffrole.Checked = False
                rdbtnOnrole.Checked = False
                chkemployeename.Items.Clear()
                ckbranch.Items.Clear()
                rowfromdate.Visible = False
                rowtodateid.Visible = False
                yrmonthrow.Visible = True
                For i As Integer = 0 To chkzone.Items.Count - 1
                    chkzone.ClearSelection()
                Next

            End If
        End Sub

        Protected Sub rdbtnAll_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnAll.CheckedChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            bids = objcommon.GetControlValue(ckbranch)
            Dim whereclause As String = " where branchid in (" & IIf(bids = "", 0, bids) & ") " & WhereClauseForEmployee()
            BindEmployee(whereclause)
            objcommon.Dispose()
        End Sub
        Protected Sub rdbtnOnrole_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnOnrole.CheckedChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            bids = objcommon.GetControlValue(ckbranch)
            Dim whereclause As String = " where branchid in (" & IIf(bids = "", 0, bids) & ") and EmployeeRollType='On Role' " & WhereClauseForEmployee()
            BindEmployeerollwise(whereclause)
            objcommon.Dispose()
        End Sub
        Protected Sub rdbtnoffrole_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnoffrole.CheckedChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            bids = objcommon.GetControlValue(ckbranch)
            Dim whereclause As String = " where branchid in (" & IIf(bids = "", 0, bids) & ") and EmployeeRollType='Off Role' " & WhereClauseForEmployee()
            BindEmployeerollwise(whereclause)
            objcommon.Dispose()
        End Sub

        Protected Sub rdbtnEmpattendance_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnEmpattendance.CheckedChanged
            If rdbtnAmPmdelay.Checked = True Then
                amdelayrow.Visible = True
                pmdelayrow.Visible = True
                dutyhoursrow.Visible = True
                otrow.Visible = True
                reportyyrow.Visible = True
                txtamdelay.Text = 0
                txtpmdelay.Text = 0
                txtdutyhours.Text = 0
                txtot.Text = 0
                rowfromdate.Visible = True
                rowtodateid.Visible = True
                yrmonthrow.Visible = False

            ElseIf rdbtnattendanceregister.Checked = True Then
                amdelayrow.Visible = False
                pmdelayrow.Visible = False
                dutyhoursrow.Visible = False
                otrow.Visible = False
                reportyyrow.Visible = False
                rolltypeid.Visible = True
                rdbtnAll.Checked = True
                rdbtnoffrole.Checked = False
                rdbtnOnrole.Checked = False
                chkemployeename.Items.Clear()
                ckbranch.Items.Clear()
                rowfromdate.Visible = True
                rowtodateid.Visible = True
                yrmonthrow.Visible = False
                For i As Integer = 0 To chkzone.Items.Count - 1
                    chkzone.ClearSelection()
                Next
            ElseIf rdbtnEmpattendance.Checked = True Then
                amdelayrow.Visible = False
                pmdelayrow.Visible = False
                dutyhoursrow.Visible = False
                otrow.Visible = False
                reportyyrow.Visible = False
                rolltypeid.Visible = True
                rdbtnAll.Checked = True
                rdbtnoffrole.Checked = False
                rdbtnOnrole.Checked = False
                chkemployeename.Items.Clear()
                ckbranch.Items.Clear()
                rowfromdate.Visible = False
                rowtodateid.Visible = False
                yrmonthrow.Visible = True
                For i As Integer = 0 To chkzone.Items.Count - 1
                    chkzone.ClearSelection()
                Next
            End If
        End Sub

        Protected Sub ddlstatus_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlstatus.SelectedIndexChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            bids = objcommon.GetControlValue(ckbranch)
            Dim whereclause As String = " where branchid in (" & IIf(bids = "", 0, bids) & ") " & WhereClauseForEmployee() & IIf(rdbtnOnrole.Checked = True, " and EmployeeRollType='On Role'", "") & IIf(Me.rdbtnoffrole.Checked = True, " and EmployeeRollType='Off Role'", "")
            BindEmployee(whereclause)
            objcommon.Dispose()
        End Sub
    End Class

End Namespace
