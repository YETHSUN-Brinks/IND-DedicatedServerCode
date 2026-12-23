Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports System.Data
Imports MHOpenCencon

Namespace BASS
    Public Class OpenRouteLock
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
        Dim mp As Integer = 0



#Region " Web Form Designer Generated Code "

        'Private Property LinkButtonLockToBeOpenMH As Object

        ''This call is required by the Web Form Designer.
        '<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        'End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            'InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            lblmsg.Text = ""

            Try
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Generating Combination of MH and SG Lock"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("OpenRouteLock.aspx")
                    'RetValue = 15


                    If RetValue > 0 Then
                        If (RetValue And 2) / 2 Then


                            'ElseIf (RetValue And 1) / 1 And (RetValue And 2) / 2 And (RetValue And 4) / 4 And (RetValue And 8) / 8 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8


                            lkstatus.Visible = False
                            lbltitle.Text = "You are Generating Combination "
                            Dim obj As New BrinksArya.BusinessLogicLayer.Common
                            Me.lblrundate.Text = obj.getBritishFormatDate(Now.Date)
                            checkprocess.Value = "W"
                            'Me.idclick.Attributes.Add("onClick", "openWindow();")
                            Me.lblockstatus.Attributes.Add("OnClick", "return openLockWindow();")

                            Dim o As New BrinksArya.BusinessLogicLayer.Common

                            Me.LinkButtonLockToBeOpen.Text = o.GetOpenLockCount()
                            Me.LinkButtonErrorLockToBeOpen.Text = o.GetErrorOpenLockCount()

                            ' shakti 16.01.2017
                            Me.LinkButtonLockToBeOpenMH.Text = o.GetMHOpenLockCount()
                            Me.LinkButtonErrorLockToBeOpenMH.Text = o.GetErrorMHOpenLockCount()

                            Me.LinkButtonLockToBeOpenPerto.Text = o.GetOpenLockCountPerto()
                            Me.LinkButtonErrorLockToBeOpenPerto.Text = o.GetErrorPertoOpenLockCount()
                            mp = 0
                            Me.GridviewPerto.DataSource = o.GetErrorOpenLockCountPertodata("")
                            Me.GridviewPerto.DataBind()
                            Me.mp1.Hide()

                            ' end



                            'Else
                            viewflag = True

                            o.UpdateLockOpenXml()
                            o.UpdateLockCloseXml()
                            o.UpdateLockReasignXml()
                            o.UpdateLockNotCloseXml()
                        Else
                            viewflag = False
                        End If
                    End If
                Else

                End If
                'End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If viewflag = False Then Server.Transfer("../Blankpage.aspx")
            End Try


        End Sub

        Sub bindbranch()

            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            ' Objbranch.WhereClause = "where shift in (" & controlvalue(cblshift) & ")"
            obj.WhereClause = WhereClause(False)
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
            Else
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
            End If

            If Len(Trim(route)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE routeid in (" & route & ")") Else strQuery.Append(" and routeid in (" & route & ")")
            End If

            If Len(Trim(atmid)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE atmid in (" & atmid & ")") Else strQuery.Append(" and atmid in (" & atmid & ")")
            End If

            If Me.rdomh.Checked = True Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE upperlocktypeid = 2") Else strQuery.Append(" and upperlocktypeid=2 ")
            End If

            If Me.rdosng.Checked = True Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE upperlocktypeid = 3") Else strQuery.Append(" and upperlocktypeid=3 ")
            End If
            If Me.rdoperto.Checked = True Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE upperlocktypeid = 4") Else strQuery.Append(" and upperlocktypeid=4 ")  'javed
            End If

            If iscomplete = False Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE rundate='" & GetRunDate() & "'") Else strQuery.Append(" and rundate='" & GetRunDate() & "'")
            End If

            If rdosng.Checked Or rdoall.Checked Then
                If strQuery.Length = 0 Then strQuery.Append(" where  not exists (select * from T_OTCSNG where V_DailyRunAtmForLock.dailyrunatmid = T_OTCSNG.dailyrunatmid and T_OTCSNG.transactiondate='" & GetRunDate() & "') not exists (select * from T_OTCErrorLog where V_DailyRunAtmForLock.dailyrunatmid = T_OTCErrorLog.dailyrunatmid and T_OTCErrorLog.transactiondate='" & GetRunDate() & "')") Else strQuery.Append(" and not exists (select * from T_OTCSNG where V_DailyRunAtmForLock.dailyrunatmid = T_OTCSNG.dailyrunatmid and T_OTCSNG.transactiondate='" & GetRunDate() & "') and  not exists (select * from T_OTCErrorLog where V_DailyRunAtmForLock.dailyrunatmid = T_OTCErrorLog.dailyrunatmid and T_OTCErrorLog.transactiondate='" & GetRunDate() & "')")
            End If
            If rdoperto.Checked Or rdoall.Checked Then  'javed
                If strQuery.Length = 0 Then strQuery.Append(" where  not exists (select * from T_OTCPerto where V_DailyRunAtmForLock.dailyrunatmid = T_OTCSNG.dailyrunatmid and T_OTCPerto.transactiondate='" & GetRunDate() & "') not exists (select * from T_OTCErrorLog where V_DailyRunAtmForLock.dailyrunatmid = T_OTCErrorLog.dailyrunatmid and T_OTCErrorLog.transactiondate='" & GetRunDate() & "')") Else strQuery.Append(" and not exists (select * from T_OTCPerto where V_DailyRunAtmForLock.dailyrunatmid = T_OTCPerto.dailyrunatmid and T_OTCPerto.transactiondate='" & GetRunDate() & "') and  not exists (select * from T_OTCErrorLog where V_DailyRunAtmForLock.dailyrunatmid = T_OTCErrorLog.dailyrunatmid and T_OTCErrorLog.transactiondate='" & GetRunDate() & "')")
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
            Else
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
            End If

            If Len(Trim(route)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE routeid in (" & route & ")") Else strQuery.Append(" and routeid in (" & route & ")")
            End If

            If Len(Trim(atmid)) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE atmid in (" & atmid & ")") Else strQuery.Append(" and atmid in (" & atmid & ")")
            End If

            If Me.rdomh.Checked = True Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE upperlocktypeid = 2") Else strQuery.Append(" and upperlocktypeid=2 ")
            End If

            If Me.rdosng.Checked = True Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE upperlocktypeid = 3") Else strQuery.Append(" and upperlocktypeid=3 ")
            End If

            If iscomplete = False Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE rundate='" & GetRunDate() & "'") Else strQuery.Append(" and rundate='" & GetRunDate() & "'")
            End If

            If rdosng.Checked Or rdoall.Checked Then
                If strQuery.Length = 0 Then strQuery.Append(" where  not exists (select * from T_OTCSNG where V_GetLockDetail.dailyrunatmid = T_OTCSNG.dailyrunatmid and T_OTCSNG.transactiondate='" & GetRunDate() & "') not exists (select * from T_OTCErrorLog where V_GetLockDetail.dailyrunatmid = T_OTCErrorLog.dailyrunatmid and T_OTCErrorLog.transactiondate='" & GetRunDate() & "')") Else strQuery.Append(" and not exists (select * from T_OTCSNG where V_GetLockDetail.dailyrunatmid = T_OTCSNG.dailyrunatmid and T_OTCSNG.transactiondate='" & GetRunDate() & "') and  not exists (select * from T_OTCErrorLog where V_GetLockDetail.dailyrunatmid = T_OTCErrorLog.dailyrunatmid and T_OTCErrorLog.transactiondate='" & GetRunDate() & "')")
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
#Region "Old Submit Button Code 22-JAN-2009"
        'Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        '    Dim o As New BrinksArya.BusinessLogicLayer.Common
        '    BlankStatus()
        '    lblquery.Text = WhereClause(False)
        '    Dim cc As Integer
        '    cc = CountControlValue(cblbranch)
        '    If cc = 0 Then
        '        lblmsg.Text = "Please Select Branch"
        '    Else
        '        lkstatus.Visible = True
        '        'OpenLockSNG(lblquery.Text.Trim)
        '        OpenLockCencon(lblquery.Text.Trim)
        '        checkprocess.Value = "W"

        '        o.UpdateLockOpenXml()
        '        o.UpdateLockCloseXml()
        '        o.UpdateLockReasignXml()
        '        o.UpdateLockNotCloseXml()
        '    End If
        '    'Master.Page.Form.Target = "_blank"
        'End Sub
#End Region

        Private Sub lbauto_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbauto.ServerClick

            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim SNGDS As New DataSet
            Try
                BlankStatus()
                lblquery.Text = WhereClause(False)
                Dim cc As Integer
                cc = CountControlValue(cblbranch)
                lkstatus.Visible = True

                'If cc = 0 Then
                '    lblmsg.Text = "Please Select Branch"
                'Else
                If Me.rdomh.Checked = True Then
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) "
                ElseIf Me.rdosng.Checked = True Then
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
                ElseIf Me.rdoperto.Checked = True Then
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (4) or upperlocktypeid in (4)) " 'JAVED
                Else
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (2,3,4) or upperlocktypeid in (2,3,4)) "
                End If


                If Me.rdosng.Checked = True Then

                    Dim retval As Integer
                    Dim locktypeid As Integer

                    If Me.rdomh.Checked = True Then
                        locktypeid = 2
                    ElseIf Me.rdosng.Checked = True Then
                        locktypeid = 3
                    ElseIf Me.rdoperto.Checked = True Then  'javed
                        locktypeid = 4
                    Else
                        locktypeid = 0
                    End If

                    SNGDS = obj.GetForAutoOpenLock()
                    Session("SNGDS") = SNGDS

                    retval = obj.InsertAutoLock(Me.ddlhrs.SelectedItem.Value, locktypeid, GetRunDate())
                    'retval = 0



                    Label4.Text = "Sent to Auto Open"
                    Me.lbsgsend.Text = SNGDS.Tables(0).Rows.Count
                    Me.lbsngopen.Text = GetLockCount("flag='LO'", SNGDS)
                    Me.lbsngecall.Text = GetLockCount("flag='eCall'", SNGDS)
                    Me.lbsngerouting.Text = GetLockCount("flag='eRouting'", SNGDS)

                    Me.lbsgsend.Attributes.Add("onclick", "return openWindow('SNG',0);")
                    Me.lbsngopen.Attributes.Add("onclick", "return openWindow('SNG',1);")
                    Me.lbsngerror.Attributes.Add("onclick", "return openWindow('SNG',2);")
                    Me.lbsngecall.Attributes.Add("onclick", "return openWindow('SNG',3);")
                    Me.lbsngerouting.Attributes.Add("onclick", "return openWindow('SNG',4);")

                    Dim o As New BrinksArya.BusinessLogicLayer.Common
                    Me.LinkButtonLockToBeOpen.Text = o.GetOpenLockCount()
                    Me.LinkButtonErrorLockToBeOpen.Text = o.GetErrorOpenLockCount()

                    ' shakti 16.01.2017
                    Me.LinkButtonLockToBeOpenMH.Text = o.GetMHOpenLockCount()
                    Me.LinkButtonErrorLockToBeOpenMH.Text = o.GetErrorMHOpenLockCount()

                    Me.LinkButtonLockToBeOpenPerto.Text = o.GetOpenLockCountPerto()
                    Me.LinkButtonErrorLockToBeOpenPerto.Text = o.GetErrorOpenLockCountPerto()

                    ' end
                    o.UpdateLockOpenXml()
                    Dim uc As UserControl = Master.FindControl("approveatm1")
                    uc.DataBind()

                End If
                'End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
                SNGDS.Dispose()
            End Try
        End Sub

        Private Sub lblperto_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblperto.ServerClick

            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim PERTODS As New DataSet
            Try
                BlankStatus()
                lblquery.Text = WhereClause(False)
                Dim cc As Integer
                cc = CountControlValue(cblbranch)
                lkstatus.Visible = True

                'If cc = 0 Then
                '    lblmsg.Text = "Please Select Branch"
                'Else
                If Me.rdomh.Checked = True Then
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) "
                ElseIf Me.rdosng.Checked = True Then
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
                ElseIf Me.rdoperto.Checked = True Then
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (4) or upperlocktypeid in (4)) " 'JAVED
                Else
                    obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (2,3,4) or upperlocktypeid in (2,3,4)) "
                End If


                If Me.rdoperto.Checked = True Then
                    Dim retval As Integer
                    Dim locktypeid As Integer

                    If Me.rdomh.Checked = True Then
                        locktypeid = 2
                    ElseIf Me.rdosng.Checked = True Then
                        locktypeid = 3
                    ElseIf Me.rdoperto.Checked = True Then  'javed
                        locktypeid = 4
                    Else
                        locktypeid = 0
                    End If

                    PERTODS = obj.GetForAutoOpenLock()
                    Session("PERTODS") = PERTODS

                    retval = obj.InsertAutoLock(Me.ddlhrs.SelectedItem.Value, locktypeid, GetRunDate())
                    'retval = 0



                    Label4.Text = "Sent to Auto Open"
                    Me.lblpertosend.Text = PERTODS.Tables(0).Rows.Count
                    Me.lblpertoopen.Text = GetLockCount("flag='LO'", PERTODS)
                    Me.lblpertoecall.Text = GetLockCount("flag='eCall'", PERTODS)
                    Me.lblpertorouting.Text = GetLockCount("flag='eRouting'", PERTODS)

                    Me.lblpertosend.Attributes.Add("onclick", "return openWindow('PERTO',0);")
                    Me.lblpertoopen.Attributes.Add("onclick", "return openWindow('PERTO',1);")
                    Me.lblpertoerror.Attributes.Add("onclick", "return openWindow('PERTO',2);")
                    Me.lblpertoecall.Attributes.Add("onclick", "return openWindow('PERTO',3);")
                    Me.lblpertorouting.Attributes.Add("onclick", "return openWindow('PERTO',4);")

                    Dim o As New BrinksArya.BusinessLogicLayer.Common
                    Me.LinkButtonLockToBeOpen.Text = o.GetOpenLockCount()
                    Me.LinkButtonErrorLockToBeOpen.Text = o.GetErrorOpenLockCount()

                    ' shakti 16.01.2017
                    Me.LinkButtonLockToBeOpenMH.Text = o.GetMHOpenLockCount()
                    Me.LinkButtonErrorLockToBeOpenMH.Text = o.GetErrorMHOpenLockCount()

                    Me.LinkButtonLockToBeOpenPerto.Text = o.GetOpenLockCountPerto()
                    Me.LinkButtonErrorLockToBeOpenPerto.Text = o.GetErrorOpenLockCountPerto()

                    ' end
                    o.UpdateLockOpenXml()
                    Dim uc As UserControl = Master.FindControl("approveatm1")
                    uc.DataBind()

                End If
                'End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
                PERTODS.Dispose()
            End Try
        End Sub
#Region "New Submit Button Code 22-JAN-2009"
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim col_retcode As New DataColumn("ret_code", System.Type.GetType("System.Int32"))
            Dim col_retdesc As New DataColumn("errdesc", System.Type.GetType("System.String"))
            Try



                BlankStatus()
                lblquery.Text = WhereClause(False)

                If rdosng.Checked Or rdoall.Checked Then
                    lblquery.Text = " and not exists (select * from T_OTCSNG where V_GetLockDetail.dailyrunatmid = T_OTCSNG.dailyrunatmid and T_OTCSNG.transactiondate='" & GetRunDate() & "') and  not exists (select * from T_OTCErrorLog where V_GetLockDetail.dailyrunatmid = T_OTCErrorLog.dailyrunatmid and T_OTCErrorLog.transactiondate='" & GetRunDate() & "')"
                End If

                Dim cc As Integer
                cc = CountControlValue(cblbranch)
                If cc = 0 Then
                    lblmsg.Text = "Please Select Branch"
                Else

                    Dim LockDS As New DataSet
                    If Me.rdomh.Checked = True Then
                        obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) "
                    ElseIf Me.rdosng.Checked = True Then
                        obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
                    ElseIf Me.rdoperto.Checked = True Then
                        obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (4) or upperlocktypeid in (4)) "
                    Else
                        obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (2,3,4) or upperlocktypeid in (2,3,4)) "  'JAVED
                    End If

                    LockDS = obj.GetOpenLockAtm()
                    lkstatus.Visible = True

                    If Me.rdosng.Checked = True Or Me.rdoall.Checked = True Then

                        Dim sngDT As New DataTable
                        LockDS.Tables(0).DefaultView.RowFilter = " (lowerlocktypeid = 3 or upperlocktypeid=3) "
                        sngDT = LockDS.Tables(0).DefaultView.ToTable()
                        sngDT.Columns.Add(col_retcode)
                        sngDT.Columns.Add(col_retdesc)

                        If ConfigurationManager.AppSettings("isSingleSNG") = "0" Then
                            OpenLockSNG(sngDT)
                        Else
                            OpenLockSNG_Single(sngDT)
                        End If

                    End If

                    If Me.rdomh.Checked = True Or Me.rdoall.Checked = True Then
                        Dim cenconDT As New DataTable
                        LockDS.Tables(0).DefaultView.RowFilter = " (lowerlocktypeid = 2 or upperlocktypeid=2) "
                        cenconDT = LockDS.Tables(0).DefaultView.ToTable()

                        'OpenLockCencon(cenconDT)

                    End If

                    checkprocess.Value = "W"

                    o.UpdateLockOpenXml()
                    o.UpdateLockCloseXml()
                    o.UpdateLockReasignXml()
                    o.UpdateLockNotCloseXml()
                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
                o.Dispose()
            End Try
        End Sub
#End Region


        Sub BlankStatus()
            Me.lbsgsend.Text = 0
            Me.lbsngerror.Text = 0
            Me.lbsngopen.Text = 0
            Me.lbcenconerror.Text = 0
            Me.lbcenconopen.Text = 0
            Me.lbcenconsend.Text = 0
            Me.lbcenconecall.Text = 0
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
                o.WhereClause = WhereClause(False)
                cblroute.DataSource = o.GetRunNo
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

                dlatm.DataSource = o.GetAtm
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
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************

        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError

#Region "Old S&G Lock Open Code 23-OCT-2008"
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
        '        ds = objsng.dsItmOpen(itm)
        '        objsng.GetOpenLockNoTouchKey(ds)
        '        'objsng.GetOpenLockWithTouchKey(ds)

        '    End If
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '    lblsgopen.Text = obj.GetTotalLock()
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '    obj.GetLockTooltip(lblsgerror)
        '    obj.Dispose()
        'End Function
#End Region

#Region "New S&G Lock Open Code 23-OCT-2008"
        Function OpenLockSNG(ByVal sngDT1 As DataTable) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim SNGDS, sngDS1 As New DataSet
            Dim sngDTForOpen, MyDT As New DataTable

            sngDS1.Tables.Add(sngDT1)

            MyDT = sngDS1.Tables(0).DefaultView.ToTable()

            objsng.sngDT1 = sngDS1.Tables(0).DefaultView.ToTable()

            sngDS1.Tables(0).DefaultView.RowFilter = " flag='LO'"

            sngDTForOpen = sngDS1.Tables(0).DefaultView.ToTable()

            'Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection

            objsng.dispid = Session("UserName")
            objsng.HRLIM = Me.ddlhrs.SelectedItem.Value
            'itm = obj.GetDailyRunAtmForLock()

            If sngDTForOpen.Rows.Count > 0 Then
                ds = objsng.dsItmOpen(sngDTForOpen)

                objsng.GetOpenLockNoTouchKeyMultiple(ds)
                SNGDS.Tables.Add(objsng.SngMSGdt)
            Else
                SNGDS.Tables.Add(MyDT)
            End If

            'obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
            'SNGDS = obj.GetTotalSNGLock()

            Session("SNGDS") = SNGDS

            Me.lbsgsend.Text = SNGDS.Tables(0).Rows.Count
            Me.lbsngopen.Text = GetLockCount("ret_code=0", SNGDS)
            Me.lbsngerror.Text = GetLockCount("ret_code>0", SNGDS)
            Me.lbsngecall.Text = GetLockCount("flag='eCall'", SNGDS)
            Me.lbsngerouting.Text = GetLockCount("flag='eRouting'", SNGDS)

            Me.lbsgsend.Attributes.Add("onclick", "return openWindow('SNG',0);")
            Me.lbsngopen.Attributes.Add("onclick", "return openWindow('SNG',1);")
            Me.lbsngerror.Attributes.Add("onclick", "return openWindow('SNG',2);")
            Me.lbsngecall.Attributes.Add("onclick", "return openWindow('SNG',3);")
            Me.lbsngerouting.Attributes.Add("onclick", "return openWindow('SNG',4);")

            objsng.Dispose()
            obj.Dispose()
        End Function
        Function OpenLockSNG_Single(ByVal sngDT1 As DataTable) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim SNGDS, sngDS1 As New DataSet
            Dim sngDTForOpen, MyDT As New DataTable

            sngDS1.Tables.Add(sngDT1)

            MyDT = sngDS1.Tables(0).DefaultView.ToTable()

            sngDS1.Tables(0).DefaultView.RowFilter = " flag='LO'"

            sngDTForOpen = sngDS1.Tables(0).DefaultView.ToTable()

            'Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection

            objsng.dispid = Session("UserName")
            objsng.HRLIM = Me.ddlhrs.SelectedItem.Value
            'itm = obj.GetDailyRunAtmForLock()

            If sngDTForOpen.Rows.Count > 0 Then
                Dim i As Integer = 0
                For i = 0 To sngDTForOpen.Rows.Count - 1
                    If sngDTForOpen.Rows(i).Item("flag").ToString = "LO" Then
                        'objsng.sngDT1 = sngDTForOpen.DefaultView.ToTable()
                        Dim dt123 As DataTable = sngDTForOpen.Clone
                        dt123.ImportRow(sngDTForOpen.Rows(i))
                        objsng.sngDT1 = dt123.DefaultView.ToTable()

                        Dim DT As New DataTable
                        sngDTForOpen.DefaultView.RowFilter = " dailyrunatmid='" & sngDTForOpen.Rows(i).Item("dailyrunatmid").ToString & "'"
                        ds = objsng.dsItmOpen(sngDTForOpen.DefaultView.ToTable())

                        objsng.DailyRunAtmid = sngDTForOpen.Rows(i).Item("dailyrunatmid").ToString

                        objsng.GetOpenLockNoTouchKeySingle(ds)
                        If SNGDS.Tables.Count = 0 Then
                            Dim dt1 As DataTable = objsng.SngMSGdt.Copy
                            SNGDS.Tables.Add(dt1)
                            objsng.SngMSGdt.Dispose()
                            objsng.sngDT1.Dispose()
                        Else
                            SNGDS.Tables(0).ImportRow(objsng.SngMSGdt.Rows(0))
                            objsng.SngMSGdt.Dispose()
                            objsng.sngDT1.Dispose()
                        End If

                        DT.Dispose()
                    End If

                Next

            Else
                SNGDS.Tables.Add(MyDT)
            End If

            'obj.WhereClause = WhereClause(False) & " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
            'SNGDS = obj.GetTotalSNGLock()

            Session("SNGDS") = SNGDS

            Me.lbsgsend.Text = SNGDS.Tables(0).Rows.Count
            Me.lbsngopen.Text = GetLockCount("ret_code=0", SNGDS)
            Me.lbsngerror.Text = GetLockCount("ret_code>0", SNGDS)
            Me.lbsngecall.Text = GetLockCount("flag='eCall'", SNGDS)
            Me.lbsngerouting.Text = GetLockCount("flag='eRouting'", SNGDS)

            Me.lbsgsend.Attributes.Add("onclick", "return openWindow('SNG',0);")
            Me.lbsngopen.Attributes.Add("onclick", "return openWindow('SNG',1);")
            Me.lbsngerror.Attributes.Add("onclick", "return openWindow('SNG',2);")
            Me.lbsngecall.Attributes.Add("onclick", "return openWindow('SNG',3);")
            Me.lbsngerouting.Attributes.Add("onclick", "return openWindow('SNG',4);")

            objsng.Dispose()
            obj.Dispose()
        End Function
#End Region

#Region "Old CENCON Lock OPEN Code 22-OCt-2008"
        'Function OpenLockCencon(ByVal WhereClause As String) As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
        '    Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon

        '    Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) "
        '    objcen.dispid = Session("UserName")
        '    itm = obj.GetDailyRunAtmForLock()
        '    lblcenconsend.Text = itm.Count
        '    If itm.Count > 0 Then
        '        'objcen.dsItmOpen(itm)
        '    End If
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '    lblcenconopen.Text = obj.GetTotalLock()
        '    obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
        '    obj.GetLockTooltip(lblcenconerror)
        '    obj.Dispose()
        'End Function
#End Region

#Region "New CENCON Lock Open Code 22-OCT-2008"
        Function OpenLockCencon(ByVal cenconDT As DataTable) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon

            Dim ColErrcode As New DataColumn("errcode", System.Type.GetType("System.Int64"))
            Dim ColErrDesc As New DataColumn("errdesc", System.Type.GetType("System.String"))


            'Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            Dim LockDS As New DataSet
            LockDS.Tables.Add(cenconDT)
            'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) "
            'LockDS = obj.GetOpenLockAtm()
            LockDS.Tables(0).Columns.Add(ColErrcode)
            LockDS.Tables(0).Columns.Add(ColErrDesc)
            'Create Lock Error Description Dataset
            Dim objErrLock As New BrinksArya.BusinessLogicLayer.LockErrorDesc
            Dim LockErrDS As New DataSet
            LockErrDS = objErrLock.GetCenConErrorDesc()
            'End

            If LockDS.Tables(0).Rows.Count > 0 Then
                Dim reqcount As Integer
                reqcount = LockDS.Tables(0).Rows.Count

                If reqcount > 0 Then

                    Dim i As Integer
                    For i = 0 To reqcount - 1
                        Dim retcode As Integer
                        If LockDS.Tables(0).Rows(i).Item("flag").ToString = "LO" Then ' Reassign & New Combination
                            Dim dsobj As New Cencon.CenconTransTables
                            Dim ds As DataSet
                            Dim dt As New DataTable

                            objcen.DailyRunAtmid = Trim(LockDS.Tables(0).Rows(i).Item("dailyrunatmid").ToString)
                            objcen.EmployeeID = Trim(LockDS.Tables(0).Rows(i).Item("atmofficer1empid").ToString)

                            ds = dsobj.CenconTransactionTable
                            dt = ds.Tables("dtCenconTransTransReqInfo")

                            Dim rrow As DataRow = dt.NewRow()
                            rrow("transCode") = "0" ' 0
                            rrow("rc") = "0" '0
                            rrow("posted") = "0"
                            rrow("lMode") = "2"
                            rrow("seq") = "0"
                            rrow("callType") = "0"
                            rrow("audit") = "0"
                            rrow("lockname") = Trim(LockDS.Tables(0).Rows(i).Item("atmnumber").ToString)   '"DEMOLOCK111" 
                            rrow("route") = ""
                            rrow("coverCe") = ""
                            rrow("lockSer") = ""
                            rrow("id") = Trim(Session("UserName").ToString)   '"123456789123456789111" 
                            rrow("flmid") = Trim(LockDS.Tables(0).Rows(i).Item("rsp1").ToString)
                            rrow("flm2id") = ""
                            rrow("combo") = ""
                            rrow("combo2") = ""
                            rrow("seal") = ""
                            rrow("newFlmId") = ""
                            rrow("newFlm2Id") = ""
                            rrow("nickName") = ""
                            rrow("subAuth") = ""
                            rrow("subOpen") = ""
                            rrow("subClosed") = ""
                            rrow("numSub") = ""
                            rrow("sealExpansion") = ""
                            rrow("expand") = "1"
                            dt.Rows.Add(rrow)
                            retcode = objcen.GetOpenLock(ds)
                            'Dim retcode As Integer = 0
                            If retcode = 16 Then
                                retcode = objcen.GetLastCombo(ds)
                                If retcode = 0 Then
                                    objcen.DailyRunAtmid = Trim(LockDS.Tables(0).Rows(i).Item("dailyrunatmid").ToString)
                                    objcen.EmployeeID = Trim(LockDS.Tables(0).Rows(i).Item("atmofficer1empid").ToString)
                                    objcen.atmid = Trim(LockDS.Tables(0).Rows(i).Item("atmid").ToString)

                                    Dim objemp As SqlDataReader = objcen.GetEmployeePin(" where employeeid=" & Trim(LockDS.Tables(0).Rows(i).Item("atmofficer1empid").ToString) & " and locktypeid=2")

                                    If objemp.HasRows Then
                                        While objemp.Read
                                            objcen.Pin1 = objcen.GetPin1(objcen.OperCode, objemp("pin1"))
                                            objcen.Pin2 = objcen.GetPin2(objcen.OperCode, objemp("pin2"))
                                            objcen.Pin3 = objcen.GetPin3(objcen.OperCode, objemp("pin3"))
                                            objcen.Pin4 = "00"
                                        End While
                                    End If
                                    objemp.Close()
                                    Dim ret As Integer = objcen.InsertLastCombination()
                                End If
                                Dim ErrDesc As String = GetCenConErrorDesc(retcode, LockErrDS)
                                LockDS.Tables(0).Rows(i).Item("errcode") = retcode
                                LockDS.Tables(0).Rows(i).Item("errdesc") = ErrDesc

                            ElseIf retcode = -1 Then
                                LockDS.Tables(0).Rows(i).Item("errcode") = retcode
                                LockDS.Tables(0).Rows(i).Item("errdesc") = "TimeOut"
                                Exit For
                            Else
                                Dim ErrDesc As String = GetCenConErrorDesc(retcode, LockErrDS)
                                LockDS.Tables(0).Rows(i).Item("errcode") = retcode
                                LockDS.Tables(0).Rows(i).Item("errdesc") = ErrDesc
                            End If

                            'If retcode = -1 Then
                            '    LockDS.Tables(0).Rows(i).Item("errcode") = retcode
                            '    LockDS.Tables(0).Rows(i).Item("errdesc") = "TimeOut"
                            '    Exit For
                            'Else
                            '    Dim ErrDesc As String = GetCenConErrorDesc(retcode, LockErrDS)
                            '    LockDS.Tables(0).Rows(i).Item("errcode") = retcode
                            '    LockDS.Tables(0).Rows(i).Item("errdesc") = ErrDesc
                            'End If
                        ElseIf LockDS.Tables(0).Rows(i).Item("flag").ToString = "RA" Then
                            Dim dsobj As New Cencon.CenconTransTables
                            Dim ds As DataSet
                            Dim dt As New DataTable

                            ds = dsobj.CenconTransactionTable
                            dt = ds.Tables("dtCenconTransTransReqInfo")
                            Dim rrow As DataRow = dt.NewRow()
                            rrow("transCode") = "0" ' 0
                            rrow("rc") = "0" '0
                            rrow("posted") = "0"
                            rrow("lMode") = "2"
                            rrow("seq") = "0"
                            rrow("callType") = "0"
                            rrow("audit") = "0"
                            rrow("lockname") = Trim(LockDS.Tables(0).Rows(i).Item("atmnumber").ToString)  '"DEMOLOCK111" 
                            rrow("route") = ""
                            rrow("coverCe") = ""
                            rrow("lockSer") = ""
                            rrow("id") = Trim(Session("UserName").ToString)   '"123456789123456789111" 
                            rrow("flmid") = Trim(LockDS.Tables(0).Rows(i).Item("oldrsp2").ToString)
                            rrow("flm2id") = ""
                            rrow("combo") = ""
                            rrow("combo2") = ""
                            rrow("seal") = ""
                            rrow("newFlmId") = Trim(LockDS.Tables(0).Rows(i).Item("rsp1").ToString)
                            rrow("newFlm2Id") = ""
                            rrow("nickName") = ""
                            rrow("subAuth") = ""
                            rrow("subOpen") = ""
                            rrow("subClosed") = ""
                            rrow("numSub") = ""
                            rrow("sealExpansion") = ""
                            rrow("expand") = "1"
                            objcen.DailyRunAtmid = Trim(LockDS.Tables(0).Rows(i).Item("dailyrunatmid").ToString)
                            objcen.EmployeeID = LockDS.Tables(0).Rows(i).Item("atmofficer1empid").ToString
                            dt.Rows.Add(rrow)

                            retcode = objcen.GetReasignLock(ds)
                            ''retcode = 0

                            If retcode = -1 Then
                                LockDS.Tables(0).Rows(i).Item("errcode") = retcode
                                LockDS.Tables(0).Rows(i).Item("errdesc") = "TimeOut"
                                Exit For
                            Else
                                Dim ErrDesc As String = GetCenConErrorDesc(retcode, LockErrDS)
                                LockDS.Tables(0).Rows(i).Item("errcode") = retcode
                                LockDS.Tables(0).Rows(i).Item("errdesc") = ErrDesc
                            End If
                        ElseIf LockDS.Tables(0).Rows(i).Item("flag").ToString = "LC" Then 'Last Combination
                            objcen.OldDailyRunAtmId = Trim(LockDS.Tables(0).Rows(i).Item("olddailyrunatmid").ToString)
                            objcen.NewDailyRunAtmId = Trim(LockDS.Tables(0).Rows(i).Item("dailyrunatmid").ToString)
                            objcen.OldAtmOfficerId = Trim(LockDS.Tables(0).Rows(i).Item("oldatmofficerid").ToString)
                            objcen.NewAtmOfficerId = Trim(LockDS.Tables(0).Rows(i).Item("atmofficer1empid").ToString)
                            Dim ret As Integer = objcen.UpdateLastCombination()
                            LockDS.Tables(0).Rows(i).Item("errcode") = 0
                            LockDS.Tables(0).Rows(i).Item("errdesc") = "Sucessfully Retrived Last Combination"
                        ElseIf LockDS.Tables(0).Rows(i).Item("flag").ToString = "eCall" Then 'Lock Open in eCall
                            LockDS.Tables(0).Rows(i).Item("errcode") = 3
                            LockDS.Tables(0).Rows(i).Item("errdesc") = "Lock Open In eCall System. Please Close Lock & Retry."
                        End If
                    Next
                End If
            End If


            'Dim oStringWriter As New System.IO.StringWriter()
            'LockDS.WriteXml(oStringWriter)
            'ViewState("lockds") = oStringWriter.ToString
            Session("CENCONDS") = LockDS


            'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
            'lblcenconopen.Text = obj.GetTotalLock()
            'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
            'obj.GetLockTooltip(lblcenconerror)

            Me.lbcenconsend.Text = GetLockCount("flag in ('LO','LC','RA')", LockDS)
            Me.lbcenconopen.Text = GetLockCount("flag in ('LO','LC','RA') and errcode=0", LockDS)
            Me.lbcenconerror.Text = GetLockCount("flag in ('LO','LC','RA') and errcode>=8", LockDS)
            Me.lbcenconecall.Text = GetLockCount("flag='eCall' and errcode=3", LockDS)

            Me.lbcenconsend.Attributes.Add("OnClick", "return openWindow('CENCON',0);")
            Me.lbcenconopen.Attributes.Add("OnClick", "return openWindow('CENCON',1);")
            Me.lbcenconerror.Attributes.Add("OnClick", "return openWindow('CENCON',2);")
            Me.lbcenconecall.Attributes.Add("OnClick", "return openWindow('CENCON',3);")


            objErrLock.Dispose()
            obj.Dispose()
            objcen.Dispose()
        End Function
#End Region

        Private Function GetCenConErrorDesc(ByVal errorcode As Integer, ByVal Ds As DataSet) As String
            Dim ErrDesc As String = Nothing
            'Dim dv As New DataView
            'dv = Ds.Tables(0).DefaultView
            'dv.RowFilter = "returncode=" & errorcode
            Dim dr() As DataRow = Ds.Tables(0).Select("returncode=" & errorcode)
            Return dr(0).Item("returndesc").ToString

        End Function

        Private Function GetLockCount(ByVal WhereClause As String, ByVal Ds As DataSet) As Integer
            'Dim dv As New DataView
            'dv = Ds.Tables(0).DefaultView
            'dv.RowFilter = WhereClause
            Return Ds.Tables(0).Select(WhereClause).Length
        End Function

        Private Sub dlatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlatm.ItemDataBound
            Dim lbllockid As Label
            Dim lbgan As Label

            Select Case e.Item.ItemType
                Case ListItemType.Item
                    lbllockid = CType(e.Item.FindControl("lbllockid"), Label)
                    lbgan = CType(e.Item.FindControl("lbgan"), Label)

                    If lbllockid.Text = "4" Then
                        lbgan.ForeColor = System.Drawing.Color.Green   'javed
                    ElseIf lbllockid.Text = "2" Then
                        lbgan.ForeColor = System.Drawing.Color.Brown
                    ElseIf lbllockid.Text = "1" Then
                        lbgan.ForeColor = System.Drawing.Color.Blue
                    Else
                        lbgan.ForeColor = System.Drawing.Color.CornflowerBlue
                    End If

                Case ListItemType.AlternatingItem
                    lbllockid = CType(e.Item.FindControl("lbllockid"), Label)
                    lbgan = CType(e.Item.FindControl("lbgan"), Label)

                    If lbllockid.Text = "4" Then
                        lbgan.ForeColor = System.Drawing.Color.Green   'javed
                    ElseIf lbllockid.Text = "2" Then
                        lbgan.ForeColor = System.Drawing.Color.Brown
                    ElseIf lbllockid.Text = "1" Then
                        lbgan.ForeColor = System.Drawing.Color.Blue
                    Else
                        lbgan.ForeColor = System.Drawing.Color.CornflowerBlue
                    End If
            End Select
        End Sub

        'Protected Sub idclick_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles idclick.Click
        '    Context.Items.Add("myval", ViewState("lockds"))
        '    Server.Transfer("displayatmmsg.aspx")
        'End Sub

        Protected Sub rdomh_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdomh.CheckedChanged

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
            Dim cb As Integer
            For cb = 0 To cblshift.Items.Count - 1
                cblshift.Items(cb).Selected = False 'javed
                cblshift.Items(cb).Selected = False
            Next
        End Sub

        Protected Sub rdosng_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdosng.CheckedChanged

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

            For cb = 0 To cblshift.Items.Count - 1
                cblshift.Items(cb).Selected = False 'javed
                cblshift.Items(cb).Selected = False
            Next

        End Sub
        Protected Sub rdoperto_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoperto.CheckedChanged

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
            Dim cb As Integer
            For cb = 0 To cblshift.Items.Count - 1
                cblshift.Items(cb).Selected = False 'javed
                cblshift.Items(cb).Selected = False
            Next

        End Sub

        Protected Sub rdoall_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdoall.CheckedChanged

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
            Dim cb As Integer
            For cb = 0 To cblshift.Items.Count - 1
                cblshift.Items(cb).Selected = False 'javed
                cblshift.Items(cb).Selected = False
            Next
        End Sub

        Private Sub lblmhsumbit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblmhsumbit.ServerClick

            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim LockDS As New DataSet
            Dim TransCodeDs As New DataSet
            Try
                BlankStatus()
                lblquery.Text = WhereClause(False)
                Dim cc As Integer
                cc = CountControlValue(cblbranch)
                lkstatus.Visible = True
                Dim strWhere As String

                If Me.rdomh.Checked = True Then

                    Dim branch As String = ""
                    Dim atmid As String = ""
                    Dim route As String = ""
                    Dim PRundate As String = ""
                    Dim TransCode As String = ""
                    Dim shift As String = controlvalue(cblshift)

                    If cblbranch.Visible Then branch = controlvalue(cblbranch)
                    If dlatm.Visible Then atmid = GetCheckBoxValues(dlatm)
                    If cblroute.Visible Then route = controlvalue(cblroute)
                    PRundate = GetRunDate()

                    atmid = atmid.Replace("'", "")
                    branch = branch.Replace("'", "")
                    ''atmid =

                    LockDS = obj.GetE_RouteMHLockDetail(shift, route, branch, atmid, PRundate)

                    If LockDS.Tables.Count > 0 Then

                        If (LockDS.Tables(0).Rows.Count > 0) Then
                            TransCode = LockDS.Tables(0).Rows(0)("transactioncode").ToString()
                        Else
                            TransCode = ""
                        End If

                    Else
                        TransCode = ""
                    End If
                    'ElseIf Me.rdosng.Checked = True Then
                    '    obj.WhereClause = WhereClause1(False) '& " and (lowerlocktypeid in (3) or upperlocktypeid in (3)) "
                    'Else
                    '    obj.WhereClause = WhereClause1(False) ' & " and (lowerlocktypeid in (2,3) or upperlocktypeid in (2,3)) "
                    'End If
                    Dim objcencon As New CenconOpenLock

                    ' objcencon.GET_TRANSACTION_DISPATCH_LOCK("", "", "")

                    If Me.rdosng.Checked = True Then

                        Dim retval As Integer
                        Dim locktypeid As Integer

                        If Me.rdomh.Checked = True Then
                            locktypeid = 2
                        ElseIf Me.rdosng.Checked = True Then
                            locktypeid = 3
                        Else
                            locktypeid = 0
                        End If
                    End If




                    'LockDS = obj.GetOpenLockCENCONAtm(shift, route, branch, atmid, PRundate, TransCode)



                    Session("CENCONDS") = LockDS


                    'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid  in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                    'lblcenconopen.Text = obj.GetTotalLock()
                    'obj.WhereClause = WhereClause & " and (lowerlocktypeid in (2) or upperlocktypeid in (2)) and dailyrunatmid not in (select dailyrunatmid from T_DailyRunAtmLockCombo)"
                    'obj.GetLockTooltip(lblcenconerror)

                    Me.lbcenconsend.Text = GetLockCount("errdesc in ('LO','LC','RA')", LockDS)
                    Me.lbcenconopen.Text = GetLockCount("errdesc in ('LO','LC','RA')", LockDS)
                    'Me.lbcenconerror.Text = GetLockCount("flag in ('LO','LC','RA') and errdesc>=8", LockDS)
                    Me.lbcenconecall.Text = GetLockCount("errdesc like '%Call Open at eCall%'", LockDS)


                    Me.lbcenconsend.Attributes.Add("OnClick", "return openMHWindow('CENCON',0);")
                    Me.lbcenconopen.Attributes.Add("OnClick", "return openMHWindow('CENCON',1);")
                    ' Me.lbcenconerror.Attributes.Add("OnClick", "return openWindow('CENCON',2);")
                    Me.lbcenconecall.Attributes.Add("OnClick", "return openMHWindow('CENCON',3);")

                    'Dim o As New BrinksArya.BusinessLogicLayer.Common
                    'Me.LinkButtonLockToBeOpen.Text = o.GetOpenLockCount()
                    'Me.LinkButtonErrorLockToBeOpen.Text = o.GetErrorOpenLockCount()
                    'o.UpdateLockOpenXml()
                    'Dim uc As UserControl = Master.FindControl("approveatm1")
                    'uc.DataBind()

                End If
                'End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
                LockDS.Dispose()
            End Try
        End Sub

        Protected Sub GridviewPerto_ItemDataBound(sender As Object, e As DataGridItemEventArgs) Handles GridviewPerto.ItemDataBound
            Try
                If e.Item.ItemType = ListItemType.Item OrElse e.Item.ItemType = ListItemType.AlternatingItem Then
                    Dim lblmsg As Label = CType(e.Item.FindControl("lbldataErrorMessage"), Label)
                    Dim lblotchour As DropDownList = CType(e.Item.FindControl("lbldataOtc_Hour"), DropDownList)
                    Dim lblcheck As CheckBox = CType(e.Item.FindControl("chkcheck"), CheckBox)
                    If lblmsg.Text = "Password generation blocked by the time block!" Then
                        lblotchour.Enabled = True
                        lblcheck.Enabled = True
                    Else
                        lblotchour.Enabled = False
                        lblcheck.Enabled = False
                    End If
                End If
            Catch ex As Exception
            End Try
        End Sub
        Protected Sub InsertPertodetail()
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim PERTODS As New DataSet
            Try
                Dim retval As Integer
                Dim locktypeid As Integer
                locktypeid = 4
                retval = obj.InsertAutoLock(Me.ddlhrs.SelectedItem.Value, locktypeid, GetRunDate())
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
            Try
                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
                'BlankStatus()
                'lblquery.Text = "WHERE upperlocktypeid = 4"
                'obj.WhereClause = WhereClause1(False) & " and (lowerlocktypeid in (4) or upperlocktypeid in (4)) " 'JAVED		
                'Dim cc As Integer
                'cc = CountControlValue(cblbranch)
                'lkstatus.Visible = True
                For Each item As DataGridItem In GridviewPerto.Items
                    If (TryCast(item.FindControl("chkcheck"), CheckBox)).Checked Then
                        Dim retval As Integer
                        'Dim locktypeid As Integer
                        Dim lblDailyRunAtmID As Label = CType(item.FindControl("lbldataDailyRunatmid"), Label)
                        Dim lblcheck As DropDownList = CType(item.FindControl("lbldataOtc_Hour"), DropDownList)
                        retval = obj.InsertPerto(lblcheck.SelectedValue.ToString, lblDailyRunAtmID.Text.ToString(), GetRunDate())
                    End If
                Next
            Catch ex As Exception
                TrapError(ex)
            Finally
            End Try
        End Sub
        Protected Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            Try
                If txtatmsearch.Text <> "" And txterrorsearch.Text <> "" Then
                    obj.WhereClause = "and atmnumber ='" & txtatmsearch.Text.Trim & "' and ErrorMessage like '%" & txterrorsearch.Text.Trim & "%'"
                End If
                If txtatmsearch.Text <> "" And txterrorsearch.Text.Trim = "" Then
                    obj.WhereClause = "and atmnumber ='" & txtatmsearch.Text.Trim & "'"
                End If
                If txtatmsearch.Text.Trim = "" And txterrorsearch.Text <> "" Then
                    obj.WhereClause = "And ErrorMessage Like '%" & txterrorsearch.Text.Trim & "%'"
                End If
                Me.GridviewPerto.DataSource = o.GetErrorOpenLockCountPertodata(obj.WhereClause)
                Me.GridviewPerto.DataBind()
                If mp = 0 Then
                    Me.mp1.Hide()
                Else
                    Me.mp1.Show()
                End If
            Catch ex As Exception
            End Try
        End Sub


    End Class

End Namespace
