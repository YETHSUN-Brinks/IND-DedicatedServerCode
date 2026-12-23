Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class CloseRouteLock
        Inherits System.Web.UI.Page
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents Checkbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents Checkboxlist1 As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents ddlemp As System.Web.UI.WebControls.DropDownList
        Protected WithEvents lblemp As Label
        Dim viewflag As Boolean = True
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            lblmsg.Text = ""

            Try
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Close Lock of MH and SG Atm"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("CloseRouteLock.aspx")


                    If RetValue > 0 Then
                        If (RetValue And 2) / 2 Then

                            'viewflag = True
                            'Else
                            'If (RetValue And 1) / 1 And (RetValue And 2) / 2 And (RetValue And 4) / 4 And (RetValue And 8) / 8 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            lkstatus.Visible = False
                            lbltitle.Text = "You are Closing SNG/MH LocK"
                            Dim obj As New BrinksArya.BusinessLogicLayer.Common
                            Me.txtrundate.Text = obj.getBritishFormatDate(Now.Date)
                            checkprocess.Value = "W"
                            viewflag = True
                        Else
                            viewflag = False
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If viewflag = False Then Server.Transfer("../Blankpage.aspx")
            End Try


        End Sub
        Sub bindbranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
            ' Objbranch.WhereClause = "where shift in (" & controlvalue(cblshift) & ")"
            obj.WhereClause = WhereClause(False) & " and lockstatus=1"
            cblbranch.DataSource = obj.GetBranch()
            cblbranch.DataBind()
            obj.Dispose()

        End Sub
        Sub bindjsinchblist()
            Dim item As ListItem
            For Each item In cblbranch.Items
                item.Attributes.Add("onchange", "anyCheck ('cblbranch');")
            Next
        End Sub
        Function CountControlValue(ByVal cblname As CheckBoxList) As Integer
            Dim item As ListItem
            Dim mcount As Integer = 0
            For Each item In cblname.Items
                If item.Selected = True Then
                    mcount = mcount + 1
                End If
            Next
            Return mcount
        End Function
        Function GetDayWeek() As Integer
            Dim dweek, dweek1 As Integer
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            dweek1 = o.GetUSFormatDate(Me.txtrundate.Text.Trim).DayOfWeek()
            If dweek1 = 0 Then dweek = 7 Else dweek = dweek1
            o.Dispose()
            Return dweek
        End Function
        Function GetRunDate() As String
            Dim rundate As String
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            rundate = o.GetUSFormatDate(Me.txtrundate.Text.Trim)
            o.Dispose()
            Return rundate
        End Function

        Function GetCallType() As Integer
            Dim calltype As Integer
            calltype = "1"
            Return calltype
        End Function
        Function controlvalue(ByVal contname As CheckBoxList) As String
            Dim obj As New BrinksArya.BusinessLogicLayer.Common
            Dim conval As String
            conval = obj.GetControlValue(contname)
            Return conval
        End Function
        Private Function WhereClause(ByVal iscomplete As Boolean) As String
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branch As String = ""
            Dim atmid As String = ""
            Dim route As String = ""

            Dim shift As String = controlvalue(cblshift)

            If cblbranch.Visible Then branch = controlvalue(cblbranch)
            If cblatm.Visible Then atmid = controlvalue(cblatm)
            If cblroute.Visible Then route = controlvalue(cblroute)

            If Len(Trim(shift)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append("where shiftid in (" & shift & ")") Else strQuery.Append(" and shiftid in (" & shift & ")")
            End If
            If Len(Trim(branch)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & branch & ")") Else strQuery.Append(" and branchid in (" & branch & ")")
            Else
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
            End If

            If Len(Trim(route)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE routeid in (" & route & ")") Else strQuery.Append(" and routeid in (" & route & ")")
            End If

            If Len(Trim(atmid)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE atmid in (" & atmid & ")") Else strQuery.Append(" and atmid in (" & atmid & ")")
            End If

            If iscomplete = False Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE runno like '" & GetDayWeek() & "/%' and rundate='" & GetRunDate() & "'") Else strQuery.Append(" and runno like '" & GetDayWeek() & "/%' and rundate='" & GetRunDate() & "'")
            End If

            Return strQuery.ToString
        End Function
        Function DateToString(ByVal tdate As Date) As String
            Dim idate As String
            If tdate.Day > 9 Then
                idate = tdate.Day
            Else
                idate = "0" & tdate.Day
            End If
            If Now.Month > 9 Then
                idate = idate & tdate.Month
            Else
                idate = idate & "0" & tdate.Month
            End If
            idate = idate & tdate.Year
            Return idate
        End Function
#Region "Submit Old Code 21-Feb-2009"
        'Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        '    Dim o As New BrinksArya.BusinessLogicLayer.Common
        '    If Page.IsValid = True Then
        '        BlankStatus()
        '        lblquery.Text = WhereClause(False)
        '        Dim cc As Integer
        '        cc = CountControlValue(cblbranch)
        '        If cc = 0 Then
        '            lblmsg.Text = "Please Select Branch"
        '        Else
        '            lkstatus.Visible = True
        '            CloseLockSNG(lblquery.Text.Trim)
        '            CloseLockCencon(lblquery.Text.Trim)
        '            checkprocess.Value = "W"
        '            o.UpdateLockOpenXml()
        '            o.UpdateLockCloseXml()
        '            o.UpdateLockReasignXml()
        '            o.UpdateLockNotCloseXml()
        '        End If
        '    End If
        'End Sub
#End Region

#Region "Submit New Code 21-FEB-2009"
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
            Dim LockDS As New DataSet
            Dim SNGDT, CENCONDT As New DataTable
            Try
                If Page.IsValid = True Then
                    BlankStatus()
                    lblquery.Text = WhereClause(False) & " and lockstatus=1"
                    Dim cc As Integer
                    cc = CountControlValue(cblbranch)
                    If cc = 0 Then
                        lblmsg.Text = "Please Select Branch"
                    Else
                        lkstatus.Visible = True

                        obj.WhereClause = lblquery.Text
                        LockDS = obj.GetDailyRunAtmForLockNew()
                        LockDS.Tables(0).DefaultView.RowFilter = " (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
                        SNGDT = LockDS.Tables(0).DefaultView.ToTable()

                        CloseLockSNG(SNGDT)

                        LockDS.Tables(0).DefaultView.RowFilter = " (lowerlocktypeid in (2) or upperlocktypeid in (2)) and  (auditcount not in ('0','') or closeseal not in ('0','')) and statusid=17 "
                        'LockDS.Tables(0).DefaultView.RowFilter = " (lowerlocktypeid in (2) or upperlocktypeid in (2)) and  (auditcount <> '0' or closeseal <> '0') "
                        CENCONDT = LockDS.Tables(0).DefaultView.ToTable()

                        CloseLockCencon(CENCONDT)

                        checkprocess.Value = "W"
                        o.UpdateLockOpenXml()
                        o.UpdateLockCloseXml()
                        o.UpdateLockReasignXml()
                        o.UpdateLockNotCloseXml()
                    End If
                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                o.Dispose()
                obj.Dispose()
            End Try
        End Sub
#End Region


        Sub BlankStatus()
            lblsgerror.Text = ""
            lblsgopen.Text = ""
            lblsgsend.Text = ""
            lblcenconerror.Text = ""
            lblcenconopen.Text = ""
            lblsgsend.Text = ""
        End Sub

        Function CheckEmp() As String
            If ddlemp.Visible = True Then
                Return ddlemp.SelectedItem.Value.Trim()
            Else
                Return "NOEMP"
            End If
        End Function

        Function CheckHrs() As String
            If ddlhrs.Visible = True Then
                Return ddlhrs.SelectedItem.Value.Trim()
            Else
                Return ConfigurationManager.AppSettings("HOURLIMIT")
            End If
        End Function

        Private Sub cblshift_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cblshift.SelectedIndexChanged

            Dim cc As Integer
            cc = CountControlValue(cblshift)
            If cc = 0 Then
                Me.cblbranch.Visible = False
                Me.CheckAll.Visible = False
                lblbranch.Visible = False
                Me.cblroute.Visible = False
                Me.cbroute.Visible = False
                Me.lblrun.Visible = False
                Me.lblrun.Visible = False

                lblatm.Visible = False
                cbatm.Visible = False
                cblatm.Visible = False
            Else
                Me.cblbranch.Visible = True
                Me.CheckAll.Visible = True
                lblbranch.Visible = True

                Me.lblatm.Visible = False
                Me.cblatm.Visible = False
                Me.cbatm.Visible = False

                Me.cblroute.Visible = False
                Me.cbroute.Visible = False
                Me.lblrun.Visible = False

                bindbranch()

            End If

        End Sub

        Private Sub cblbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cblbranch.SelectedIndexChanged

            Dim cc As Integer
            cc = CountControlValue(cblbranch)
            If cc = 0 Then
                Me.cblroute.Visible = False
                Me.cbroute.Visible = False
                Me.lblrun.Visible = False
                Me.lblrun.Visible = False

                lblatm.Visible = False
                cbatm.Visible = False
                cblatm.Visible = False
            Else
                Me.cblroute.Visible = True
                Me.cbroute.Visible = True
                Me.lblrun.Visible = True

                Dim o As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
                o.WhereClause = WhereClause(False) & " and lockstatus=1"
                cblroute.DataSource = o.GetRunNo
                cblroute.DataBind()
                o.Dispose()
            End If

        End Sub
        Private Sub cblroute_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cblroute.SelectedIndexChanged

            Dim cc As Integer
            cc = CountControlValue(cblroute)
            If cc = 0 Then
                Me.lblatm.Visible = False
                Me.cblatm.Visible = False
                Me.cbatm.Visible = False
                ' ddlemp.Visible = False
                ' lblemp.Visible = False
                'ddlhrs.Visible = False
                'lblhrs.Visible = False
            Else
                Me.lblatm.Visible = True
                Me.cblatm.Visible = True
                Me.cbatm.Visible = True
                'ddlemp.Visible = True
                ' lblemp.Visible = True
                'ddlhrs.Visible = True
                'lblhrs.Visible = True

                Dim o As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
                o.WhereClause = WhereClause(False) & " and lockstatus=1"

                Me.cblatm.DataSource = o.GetAtm()
                Me.cblatm.DataBind()
                o.Dispose()
                'Me.GetEMPData(ddlbranch.SelectedItem.Value.ToString)
            End If

        End Sub


        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError
        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError
        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError
#Region "SNG CLOSE LOCK OLD CODE 30-JAN-2009"
        'Function CloseLockSNG(ByVal WhereClause As String) As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
        '    Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
        '    Dim ds As DataSet
        '    Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloectionC
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
        '    objsng.dispid = Session("UserName")
        '    itm = obj.GetDailyRunAtmForLockSNG()
        '    lblsgsend.Text = itm.Count
        '    If itm.Count > 0 Then
        '        ds = objsng.dsItmClose(itm)
        '        objsng.GetCloseLockNoTouchKey(ds)
        '        obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '        lblsgopen.Text = obj.GetTotalLock()
        '        obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '        obj.GetLockTooltip(lblsgerror)
        '    End If
        '    obj.Dispose()
        'End Function
#End Region

#Region "SNG CLOSE LOCK NEW CODE 30-JAN-2009"
        'OLD
        'Function CloseLockSNG(ByVal WhereClause As String) As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
        '    Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
        '    Dim ds, sngDS As DataSet
        '    Dim col_retcode As New DataColumn("ret_code", System.Type.GetType("System.Int32"))
        '    Dim col_retdesc As New DataColumn("errdesc", System.Type.GetType("System.String"))

        '    Dim sngDT As New DataTable
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
        '    objsng.dispid = Session("UserName")
        '    sngDS = obj.GetDailyRunAtmForLockSNG()
        '    lblsgsend.Text = sngDS.Tables(0).Rows.Count
        '    If sngDS.Tables(0).Rows.Count > 0 Then
        '        sngDT = sngDS.Tables(0).DefaultView.ToTable()
        '        sngDT.Columns.Add(col_retcode)
        '        sngDT.Columns.Add(col_retdesc)
        '        objsng.sngDT1 = sngDT

        '        ds = objsng.dsItmCloseMultiple(sngDS)
        '        objsng.GetCloseLockNoTouchKeyMultiple(ds)
        '        obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '        lblsgopen.Text = obj.GetTotalLock()
        '        obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '        obj.GetLockTooltip(lblsgerror)
        '    End If
        '    obj.Dispose()
        'End Function

        'NEW
        Private Sub CloseLockSNG(ByVal SNGDT As DataTable)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds, sngDS As New DataSet
            Dim col_retcode As New DataColumn("ret_code", System.Type.GetType("System.Int32"))
            Dim col_retdesc As New DataColumn("errdesc", System.Type.GetType("System.String"))


            objsng.dispid = Session("UserName")
            objsng.HRLIM = Me.ddlhrs.SelectedItem.Value
            lblsgsend.Text = SNGDT.Rows.Count
            If SNGDT.Rows.Count > 0 Then

                SNGDT.Columns.Add(col_retcode)
                SNGDT.Columns.Add(col_retdesc)

                sngDS.Tables.Add(SNGDT)

                objsng.sngDT1 = sngDS.Tables(0).DefaultView.ToTable()



                ds = objsng.dsItmCloseMultiple(sngDS)
                objsng.GetCloseLockNoTouchKeyMultiple(ds)
                obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                lblsgopen.Text = obj.GetTotalLock()
                obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                obj.GetLockTooltip(lblsgerror)
            End If
            obj.Dispose()
            objsng.Dispose()
        End Sub
#End Region

#Region "OLD CODE CLOSE LOCK CENCON 21-FEB-2009"
        'Function CloseLockCencon(ByVal WhereClause As String) As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
        '    Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
        '    Try
        '        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloectionC
        '        obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and (T_DailyRunAtm.closeseal>0 or T_DailyRunAtm.auditcount>0)"
        '        objcen.dispid = Session("UserName")
        '        itm = obj.GetDailyRunAtmForLock()
        '        lblcenconsend.Text = itm.Count
        '        If itm.Count > 0 Then
        '            Dim ret As Integer
        '            ret = objcen.dsItmClose(itm)
        '            obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '            lblcenconopen.Text = obj.GetTotalLock()
        '            obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '            obj.GetLockTooltip(lblcenconerror)
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '    End Try
        'End Function
#End Region

#Region "NEW CODE CLOSE LOCK CENCON 21-FEB-2009"
        Function CloseLockCencon(ByVal CENCONDT As DataTable) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            Dim CenconDS As New DataSet
            Try
                objcen.dispid = Session("UserName")
                lblcenconsend.Text = CENCONDT.Rows.Count
                If CENCONDT.Rows.Count > 0 Then
                    Dim ret As Integer
                    CenconDS.Tables.Add(CENCONDT)
                    ret = objcen.dsItmCloseDS(CenconDS)
                    obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                    lblcenconopen.Text = obj.GetTotalLock()
                    obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                    obj.GetLockTooltip(lblcenconerror)
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Function
#End Region
    End Class

End Namespace
