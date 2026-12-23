Imports System.Data.SqlClient
Imports System.Text
Imports System.Globalization


Namespace BASS


    Public Class ReassignRouteLock
        Inherits System.Web.UI.Page
        Protected WithEvents txtrundate As System.Web.UI.WebControls.TextBox
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents Checkbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents Checkboxlist1 As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents cblatm As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents Div1 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents ddlemp As System.Web.UI.WebControls.DropDownList
        Protected WithEvents lblemp As Label
        Dim viewflag As Boolean = True

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            lblmsg.Text = ""

            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Reassign Atm Officer To Atm "
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("ReassignRouteLock.aspx")

                    If RetValue > 0 Then
                        If (RetValue And 2) / 2 Then
                            lkstatus.Visible = False
                            lbltitle.Text = "You are Reassigning Atm Officer to Atm "
                            Dim obj As New BrinksArya.BusinessLogicLayer.Common
                            Me.lblrundate.Text = obj.getBritishFormatDate(Now.Date)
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
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            ' Objbranch.WhereClause = "where shift in (" & controlvalue(cblshift) & ")"
            'obj.WhereClause = WhereClause(False)
            'cblbranch.DataSource = obj.GetBranchReassign()
            Dim wherequery As String = WhereClause1(False) & " and t_dailyrunatm.islockclose=0 and statusid=20"
            Dim wherequery1 As String = WhereClause1(False) & " and t_dailyrunatm.islockclose=0 and statusid=21"
            cblbranch.DataSource = obj.GetReassignData(wherequery, wherequery1, "BRANCH")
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
            Dim dweek As Integer
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            dweek = o.GetUSFormatDate(lblrundate.Text.Trim).DayOfWeek()

            o.Dispose()
            Return dweek
        End Function
        Function GetRunDate() As String
            Dim rundate As String
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            rundate = o.GetUSFormatDate(lblrundate.Text.Trim)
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
        Function GetCheckBoxValues(ByVal dg As DataList) As String
            Dim StrBuilder As StringBuilder = New StringBuilder
            Dim ChkBxIndex As String = ""
            Dim atmid As Label
            Dim CB As CheckBox
            Dim dgItem As DataListItem

            StrBuilder.Append("")
            For Each dgItem In dg.Items
                atmid = dgItem.FindControl("lblgan")
                CB = dgItem.FindControl("cbatm1")
                If CB.Checked = True Then
                    If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + "'" & atmid.Text.Trim & "'") Else StrBuilder.Append("'" & atmid.Text.Trim & "'")
                End If
            Next
            Return StrBuilder.ToString

        End Function
        Private Function WhereClause(ByVal iscomplete As Boolean) As String
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branch As String = ""
            Dim atmid As String = ""
            Dim route As String = ""

            Dim shift As String = controlvalue(cblshift)

            If cblbranch.Visible Then branch = controlvalue(cblbranch)
            If dlatm.Visible Then atmid = GetCheckBoxValues(dlatm)
            If cblroute.Visible Then route = controlvalue(cblroute)

            If Len(Trim(shift)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append("where shiftid in (" & shift & ")") Else strQuery.Append(" and shiftid in (" & shift & ")")
            End If
            If Len(Trim(branch)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & branch & ")") Else strQuery.Append(" and branchid in (" & branch & ")")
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

        Private Function WhereClause1(ByVal iscomplete As Boolean) As String
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branch As String = ""
            Dim atmid As String = ""
            Dim route As String = ""

            Dim shift As String = controlvalue(cblshift)

            If cblbranch.Visible Then branch = controlvalue(cblbranch)
            If dlatm.Visible Then atmid = GetCheckBoxValues(dlatm)
            If cblroute.Visible Then route = controlvalue(cblroute)

            If Len(Trim(shift)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append("where shiftid in (" & shift & ")") Else strQuery.Append(" and shiftid in (" & shift & ")")
            End If
            If Len(Trim(branch)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & branch & ")") Else strQuery.Append(" and branchid in (" & branch & ")")
            End If

            If Len(Trim(route)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE routeid in (" & route & ")") Else strQuery.Append(" and routeid in (" & route & ")")
            End If

            If Len(Trim(atmid)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE atmid in (" & atmid & ")") Else strQuery.Append(" and atmid in (" & atmid & ")")
            End If

            If iscomplete = False Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE  t_dailyrun.rundate='" & GetRunDate() & "'") Else strQuery.Append(" and t_dailyrun.rundate='" & GetRunDate() & "'")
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
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            Try
                BlankStatus()
                lblquery.Text = WhereClause(False)
                Dim cc As Integer
                cc = CountControlValue(cblbranch)
                If cc = 0 Then
                    lblmsg.Text = "Please Select Branch"
                Else
                    lkstatus.Visible = True
                    ReassignLockSNG(lblquery.Text.Trim)
                    OpenLockCencon(lblquery.Text.Trim)
                    checkprocess.Value = "W"

                    o.UpdateLockOpenXml()
                    o.UpdateLockCloseXml()
                    o.UpdateLockReasignXml()
                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                o.Dispose()
            End Try
        End Sub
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
                dlatm.Visible = False


                ' ddlhrs.Visible = False
                ' lblhrs.Visible = False

            Else
                Me.cblbranch.Visible = True
                Me.CheckAll.Visible = True
                lblbranch.Visible = True

                Me.lblatm.Visible = False
                Me.dlatm.Visible = False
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
            If cc > 1 Or cc = 0 Then
                Me.cblroute.Visible = False
                Me.cbroute.Visible = False
                Me.lblrun.Visible = False
                Me.lblrun.Visible = False

                lblatm.Visible = False
                cbatm.Visible = False
                dlatm.Visible = False

                ' ddlhrs.Visible = False
                ' lblhrs.Visible = False
            Else
                Me.cblroute.Visible = True
                Me.cbroute.Visible = True
                Me.lblrun.Visible = True

                Dim o As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
                'o.WhereClause = WhereClause(False)
                Dim wherequery As String = WhereClause1(False) & " and t_dailyrunatm.islockclose=0 and statusid=20"
                Dim wherequery1 As String = WhereClause1(False) & " and t_dailyrunatm.islockclose=0 and statusid=21"
                cblroute.DataSource = o.GetReassignData(wherequery, wherequery1, "ROUTE")
                cblroute.DataBind()
                o.Dispose()
            End If
        End Sub
        Private Sub cblroute_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cblroute.SelectedIndexChanged
            Dim cc As Integer
            cc = CountControlValue(cblroute)
            If cc > 1 Or cc = 0 Then
                Me.lblatm.Visible = False
                Me.dlatm.Visible = False
                Me.cbatm.Visible = False
                ' ddlemp.Visible = False
                ' lblemp.Visible = False
                'ddlhrs.Visible = False
                'lblhrs.Visible = False
            Else
                Me.lblatm.Visible = True
                Me.dlatm.Visible = True
                Me.cbatm.Visible = True
                'ddlemp.Visible = True
                ' lblemp.Visible = True
                'ddlhrs.Visible = True
                'lblhrs.Visible = True

                Dim o As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
                o.WhereClause = WhereClause(False)

                Dim wherequery As String = WhereClause1(False) & " and t_dailyrunatm.islockclose=0 and statusid=20"
                Dim wherequery1 As String = WhereClause1(False) & " and t_dailyrunatm.islockclose=0 and statusid=21"
                dlatm.DataSource = o.GetReassignData(wherequery, wherequery1, "ATM")
                dlatm.DataBind()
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
        End Sub 'TrapErrord

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError

        Private Function ReassignLockSNG(ByVal WhereClause As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim sngDS As DataSet

            obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
            objsng.dispid = Session("UserName")
            sngDS = obj.GetDailyRunAtmForReassignSNG()
            lblsgsend.Text = sngDS.Tables(0).Rows.Count
            If sngDS.Tables(0).Rows.Count > 0 Then
                If CloseLockSNG(sngDS) = 0 Then
                    OpenLockSNG(sngDS)
                End If
            End If
            obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
            lblsgopen.Text = obj.GetTotalLock()
            obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
            obj.GetLockTooltip(lblsgerror)
            obj.Dispose()
        End Function
#Region "NEW CODE FOR REASSIGN LOCK SNG 30-JAN-2009"
        Private Sub OpenLockSNG(ByVal openSNGDS As DataSet)
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim sngOpenDT As New DataTable
            Dim col_retcode As New DataColumn("ret_code", System.Type.GetType("System.Int32"))
            Dim col_retdesc As New DataColumn("errdesc", System.Type.GetType("System.String"))
            Dim retval As Integer
            objsng.dispid = Session("UserName")
            objsng.HRLIM = Me.ddlhrs.SelectedItem.Value
            lblsgsend.Text = openSNGDS.Tables(0).Rows.Count
            sngOpenDT = openSNGDS.Tables(0).DefaultView.ToTable()
            sngOpenDT.Columns.Add(col_retcode)
            sngOpenDT.Columns.Add(col_retdesc)
            objsng.sngDT1 = sngOpenDT


            ds = objsng.dsItmReasign(openSNGDS)
            retval = objsng.GetOpenLockNoTouchKeyMultiple(ds)
            objsng.Dispose()
        End Sub

        Private Function CloseLockSNG(ByVal closeSNGDS As DataSet) As Integer
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim col_retcode As New DataColumn("ret_code", System.Type.GetType("System.Int32"))
            Dim col_retdesc As New DataColumn("errdesc", System.Type.GetType("System.String"))
            Dim ds As DataSet
            Dim sngCloseDT As New DataTable
            Dim retval As Integer
            objsng.dispid = Session("UserName")
            objsng.HRLIM = Me.ddlhrs.SelectedItem.Value
            sngCloseDT = closeSNGDS.Tables(0).DefaultView.ToTable()
            sngCloseDT.Columns.Add(col_retcode)
            sngCloseDT.Columns.Add(col_retdesc)
            sngCloseDT.Columns("dailyrunatmid").ColumnName = "newdailyrunatmid"
            sngCloseDT.Columns("olddailyrunatmid").ColumnName = "dailyrunatmid"
            objsng.sngDT1 = sngCloseDT

            ''Dummy
            'objsng.Flag = "CLOSE"
            ' ''

            ds = objsng.dsItmCloseMultiple(closeSNGDS)
            retval = objsng.GetCloseLockNoTouchKeyMultiple(ds)
            objsng.Dispose()
            Return retval
        End Function
#End Region

#Region "OLD CODE FOR REASSIGN LOCK SNG 30-JAN-2009"
        'Function OpenLockSNG(ByVal WhereClause As String) As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
        '    Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
        '    Dim ds As DataSet
        '    Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
        '    objsng.dispid = Session("UserName")
        '    itm = obj.GetDailyRunAtmForLock()
        '    lblsgsend.Text = itm.Count
        '    If itm.Count > 0 Then
        '        ds = objsng.dsItmReasign(itm)
        '        objsng.GetOpenLockNoTouchKey(ds)
        '    End If
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '    lblsgopen.Text = obj.GetTotalLock()
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '    obj.GetLockTooltip(lblsgerror)
        '    obj.Dispose()
        'End Function
#End Region

        Function OpenLockCencon(ByVal WhereClause As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objNew As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            Try

                'New Line of code added for cencon updation in t_otcmh table

                Dim rundate As String = DateTime.ParseExact(lblrundate.Text,
                                  "d/M/yyyy",
                                   CultureInfo.InvariantCulture).ToString("M/d/yyyy")

                Dim CB As CheckBox
                For Each itm1 As DataListItem In dlatm.Items
                    If itm1.ItemType = ListItemType.Item OrElse itm1.ItemType = ListItemType.AlternatingItem Then 'This line will only consider Items and AlternatingItems and not Header and Footer
                        Dim lblText As String = DirectCast(itm1.FindControl("lblgan"), Label).Text 'This line will try to find a Label control with ID LableID in the item or alternating item. here i use direct cast because FindControl will return an object and in order to take the value i have to cast it in the correct type.
                        CB = itm1.FindControl("cbatm1")
                        If CB.Checked = True Then
                            Dim itmval As String
                            obj.WhereClause = " Where rundate= '" & rundate + "'" + " and atmid = '" + lblText.ToString + "'" + "and islockclose=0"
                            obj.OrderBy = "order by statusid desc"
                            itmval = obj.GetCenconDetails()
                        End If
                    End If

                Next
              
                'obj.WhereClause = ""
                'obj.OrderBy = ""


                'Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
                'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) "

                'objcen.dispid = Session("UserName")
                'itm = obj.GetDailyRunAtmForReassign()
                'lblcenconsend.Text = itm.Count
                'If itm.Count > 0 Then
                '    objcen.dsReassignItm(itm)
                'End If
                'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                'lblcenconopen.Text = obj.GetTotalLock()
                'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                'obj.GetLockTooltip(lblcenconerror)
                



            Catch ex As Exception
                TrapError(ex)
            Finally
                objcen.Dispose()
                obj.Dispose()
            End Try
        End Function



        Private Sub dlatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlatm.ItemDataBound
            Dim lbllockid As Label
            Dim lbgan, lbloldatmoffB, lblnewatmoffB, lblhrlimitB As Label

            Select Case e.Item.ItemType
                Case ListItemType.Item

                    lbllockid = CType(e.Item.FindControl("lbllockid"), Label)
                    lbgan = CType(e.Item.FindControl("lbgan"), Label)

                    lbloldatmoffB = CType(e.Item.FindControl("lbloldatmoffB"), Label)
                    lblnewatmoffB = CType(e.Item.FindControl("lblnewatmoffB"), Label)

                    lblhrlimitB = CType(e.Item.FindControl("lblhrlimitB"), Label)


                    If lbllockid.Text = "2" Then
                        lbgan.ForeColor = System.Drawing.Color.Brown
                        lbloldatmoffB.ForeColor = System.Drawing.Color.Brown
                        lblnewatmoffB.ForeColor = System.Drawing.Color.Brown
                        lblhrlimitB.ForeColor = System.Drawing.Color.Brown
                    ElseIf lbllockid.Text = "1" Then
                        lbgan.ForeColor = System.Drawing.Color.Blue
                    Else
                        lbgan.ForeColor = System.Drawing.Color.Blue
                        lbloldatmoffB.ForeColor = System.Drawing.Color.Blue
                        lblnewatmoffB.ForeColor = System.Drawing.Color.Blue
                        lblhrlimitB.ForeColor = System.Drawing.Color.Blue
                    End If

                Case ListItemType.AlternatingItem
                    lbllockid = CType(e.Item.FindControl("lbllockid"), Label)
                    lbgan = CType(e.Item.FindControl("lbgan"), Label)

                    lbloldatmoffB = CType(e.Item.FindControl("lbloldatmoffB"), Label)
                    lblnewatmoffB = CType(e.Item.FindControl("lblnewatmoffB"), Label)

                    lblhrlimitB = CType(e.Item.FindControl("lblhrlimitB"), Label)

                    If lbllockid.Text = "2" Then
                        lbgan.ForeColor = System.Drawing.Color.Brown
                        lbloldatmoffB.ForeColor = System.Drawing.Color.Brown
                        lblnewatmoffB.ForeColor = System.Drawing.Color.Brown
                        lblhrlimitB.ForeColor = System.Drawing.Color.Brown
                    ElseIf lbllockid.Text = "1" Then
                        lbgan.ForeColor = System.Drawing.Color.Blue
                    Else
                        lbgan.ForeColor = System.Drawing.Color.Blue
                        lbloldatmoffB.ForeColor = System.Drawing.Color.Blue
                        lblnewatmoffB.ForeColor = System.Drawing.Color.Blue
                        lblhrlimitB.ForeColor = System.Drawing.Color.Blue
                    End If
            End Select
        End Sub
    End Class

End Namespace
