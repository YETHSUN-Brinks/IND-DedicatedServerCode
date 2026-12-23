Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class reasignatm
        Inherits System.Web.UI.Page

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents ddlrunno As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Dim viewflag As Boolean = True
        Dim IsCompleteFlag As Boolean = True
        Dim IsReassignedFlag As Boolean = False
        Dim Editflg As String
        Private dVal, offid As Integer
        Dim dailyrunid As String
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ''Put user code to initialize the page here
            Dim retval As Long
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Reasign Atm Officer"
                    Session("atm") = ""
                    Session("stop") = ""
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("rslist.aspx")

                    If retval > 0 Then
                        If (retval / 32768) / 32768 Then
                            If Editflg = 3 Then
                                str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                                str1 = str.Substring(3)
                            End If
                            'If retval > 0 Then
                            If GetRScompleteFlag(Request.QueryString("id")) = 0 Then
                                If GetRSreassignedFlag(Request.QueryString("id")) = 0 Then
                                    Me.ddlreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                    txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                                    txtmodifiedby.Text = Session("UserName")
                                    txtmodifiedon.Text = Now()
                                    dailyrunid = Request.QueryString("id")
                                    offid = Request.QueryString("atmoffid")
                                    Call DailyrunAtm(dailyrunid)
                                    Call BindRouteSheetAtm(dailyrunid)
                                    Call BindRouteSheetStop(dailyrunid)
                                    Call bindReason(0, ddlreasons)
                                    Call bindReason(-1, ddlreason)

                                    Dim atmds As DataSet = GetATMscbrentrychek(dailyrunid)
                                    Dim cbratmcount As Integer = atmds.Tables(0).Rows.Count()
                                    If cbratmcount > 0 Then
                                        lbSave.Visible = False
                                        lbsubmit.Visible = False
                                        atmdiv.Visible = True
                                        GridViewAtm.DataSource = atmds.Tables(0)
                                        GridViewAtm.DataBind()
                                    Else
                                        lbSave.Visible = True
                                        lbsubmit.Visible = True
                                        atmdiv.Visible = False
                                    End If
                                Else
                                    IsReassignedFlag = True
                                End If

                            Else
                                IsCompleteFlag = False
                            End If
                        Else
                            viewflag = False
                        End If
                    Else
                        viewflag = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If viewflag = False Then
                    Server.Transfer("../../blankpage.aspx")
                ElseIf IsCompleteFlag = False Then
                    Server.Transfer("../../blankpage.aspx?id=RS")
                ElseIf IsReassignedFlag = True Then
                    Server.Transfer("../../blankpage.aspx?id=RA")
                End If
            End Try
        End Sub
        Sub bindrunnno(ByVal dailyrunid As String)
            Dim objrunno As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            objrunno.WhereClause = " where iscompleted=1 and isclose=0 and  rundate ='" & Now.Today & "' and dailyrunid <> '" & dailyrunid & "' "
            Me.ddlrunno.DataSource = objrunno.GetDailyRun(True)
            Me.ddlrunno.DataBind()
            objrunno.Dispose()
        End Sub
        Sub bindReason(ByVal parentid As Integer, ByVal objddl As DropDownList)
            Dim objrej As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrej.WhereClause = " where parentid =" & parentid
            objrej.OrderBy = " order by rejectedreason"
            objddl.DataSource = objrej.Get_atmrejectedreason(True)
            objddl.DataBind()

            objrej.Dispose()
        End Sub
        Private Function GetRScompleteFlag(ByVal Dailyrunid As String) As Integer
            Dim sqlparam(2) As SqlParameter
            Dim RetValue As Integer
            sqlparam(0) = New SqlParameter("@dailyrunid", Dailyrunid)
            sqlparam(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRSDataEntryCompleteFlag", sqlparam)
            RetValue = sqlparam(1).Value
            Return RetValue
        End Function
        Private Function GetRSreassignedFlag(ByVal Dailyrunid As String) As Integer
            Dim sqlparam(2) As SqlParameter
            Dim RetValue As Integer
            sqlparam(0) = New SqlParameter("@dailyrunid", Dailyrunid)
            sqlparam(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRSReassignedStatus", sqlparam)
            RetValue = sqlparam(1).Value
            Return RetValue
        End Function
        Private Overloads Sub BindRouteSheetAtm(ByVal dailyrunid As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Obj.dailyrunid = dailyrunid
            Me.dlatm.DataSource = Obj.GetDataReaderAtmReasign
            Me.dlatm.DataBind()
            Obj.Dispose()
        End Sub 'Bindbranchemployees
        Private Overloads Sub BindRouteSheetAtm(ByVal dailyrunid As String, ByVal atmids As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Obj.WhereClause = " where dailyrunid='" & dailyrunid & "'  and atmnumber not in (" & atmids & ")"
            Me.dlatm.DataSource = Obj.GetDataReaderAtmReasignD
            Me.dlatm.DataBind()
            Obj.Dispose()
        End Sub 'Bindbranchemployees
        Private Overloads Sub BindRouteSheetStop(ByVal dailyrunid As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Obj.dailyrunid = dailyrunid
            Me.dlstop.DataSource = Obj.GetDataReaderStopReasign
            Me.dlstop.DataBind()
            Obj.Dispose()
        End Sub 'Bindbranchemployees
        Private Overloads Sub BindRouteSheetStop(ByVal dailyrunid As String, ByVal stopids As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Obj.WhereClause = " where dailyrunid='" & dailyrunid & "'  and atmnumber not in (" & stopids & ")"
            Me.dlstop.DataSource = Obj.GetDataReaderStopReasignD
            Me.dlstop.DataBind()
            Obj.Dispose()
        End Sub 'Bindbranchemployees

        'Private Overloads Sub BindRouteSheetAtm(ByVal dailyrunid As String)
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
        '    Obj.dailyrunid = dailyrunid
        '    Me.cblatmid.DataSource = Obj.GetDataReaderAtmReasign
        '    Me.cblatmid.DataBind()
        '    Me.countatm.Value = Me.cblatmid.Items.Count
        '    Obj.Dispose()
        'End Sub 'Bindbranchemployees
        'Private Overloads Sub BindRouteSheetAtm(ByVal dailyrunid As String, ByVal atmids As String)
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
        '    Obj.WhereClause = " where dailyrunid='" & dailyrunid & "'  and atmnumber not in (" & atmids & ")"
        '    Me.cblatmid.DataSource = Obj.GetDataReaderAtmReasignD
        '    Me.cblatmid.DataBind()
        '    Me.countatm.Value = Me.cblatmid.Items.Count
        '    Obj.Dispose()
        'End Sub 'Bindbranchemployees
        'Private Overloads Sub BindRouteSheetStop(ByVal dailyrunid As String)
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
        '    Obj.dailyrunid = dailyrunid
        '    Me.cblstop.DataSource = Obj.GetDataReaderStopReasign
        '    Me.cblstop.DataBind()
        '    Me.hidstop.Value = Me.cblstop.Items.Count
        '    Obj.Dispose()
        'End Sub 'Bindbranchemployees
        'Private Overloads Sub BindRouteSheetStop(ByVal dailyrunid As String, ByVal stopids As String)
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
        '    Obj.WhereClause = " where dailyrunid='" & dailyrunid & "'  and atmnumber not in (" & stopids & ")"
        '    Me.cblstop.DataSource = Obj.GetDataReaderStopReasignD
        '    Me.cblstop.DataBind()
        '    Me.hidstop.Value = Me.cblstop.Items.Count
        '    Obj.Dispose()
        'End Sub 'Bindbranchemployees
        Sub DailyrunAtm(ByVal dailyrunid As String)
            Dim objdratm As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim objsharedresources As New BASS.BrinksArya.BusinessLogicLayer.SharedResources
            Dim empid As Integer
            Dim ds As New DataSet
            objdratm.WhereClause = " where dailyrunid= '" & dailyrunid & "'"
            Dim objreder As SqlDataReader = objdratm.rsDailyRunDRr() 'objdratm.rsDailyRunGetDataReader()
            If objreder.HasRows Then
                Do While objreder.Read()
                    objsharedresources.WhereClause = " where t_sharedresources.branchid = " & objreder("branchid")
                    ds = objsharedresources.GetSharedBranch(False)

                    ds.Tables(0).DefaultView.RowFilter = " isatmosharing = 1"
                    Me.ddlatmo1branch.DataSource = ds.Tables(0).DefaultView.ToTable().DefaultView
                    Me.ddlatmo1branch.DataBind()
                    Me.ddlatmo1branch.Items.Insert(0, New ListItem(objreder("branchname"), objreder("branchid")))

                    If objreder("atmofficer1_branch") <> "" Then
                        If Not Me.ddlatmo1branch.Items.FindByValue(objreder("atmofficer1_branch")) Is Nothing Then
                            Me.ddlatmo1branch.Items.FindByValue(objreder("atmofficer1_branch")).Selected = True
                        Else
                            Me.ddlatmo1branch.Items.FindByValue(objreder("branchid")).Selected = True
                        End If
                    End If

                    Me.lblbranch.Text = objreder("branchname")
                    Me.lblrundate.Text = objcommon.getBritishFormatDate(objreder("rundate"))
                    Me.lblrunno.Text = objreder("runno")
                    Me.lblbranchid.Text = objreder("branchid")
                    empid = objreder("atmofficer1empid")
                Loop
            End If



            bindatmo(ddlatmo1branch.SelectedValue, empid)

            objreder.Close()
            objdratm.Dispose()
            objcommon.Dispose()
        End Sub
#Region "Bindatmo()"
#Region "Old Code"
        'Sub bindatmo(ByVal branchid As Integer)
        '    Dim objrsdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        '    Dim objreder As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
        '    objrsdailyrun.WhereClause = " where dailyrunid='" & dailyrunid & "'"
        '    objreder = objrsdailyrun.GetDailyRun

        '    Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
        '    Obj.WhereClause = "where branchid=" & branchid
        '    Dim ato As ArrayList
        '    Obj.OrderBy = " order by fname"
        '    ato = Obj.GetEmpforMRun(True)
        '    ddlatmoff1.DataSource = ato
        '    ddlatmoff1.DataBind()
        '    Obj.Dispose()
        'End Sub
#End Region
#Region "New Code"
        Sub bindatmo(ByVal branchid As Integer, ByVal empid As Integer)
            'Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            'objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            'objemp.OrderBy = " order by fname"
            'Me.ddlatmoff1.DataSource = objemp.Getbranchemployees(True)
            'Me.ddlatmoff1.DataBind()
            'objemp.Dispose()

            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid & GetEmployeeLockType(Request.QueryString("id"))
            objemp.OrderBy = " order by empname"
            Me.ddlatmoff1.DataSource = objemp.GetEmpForReassign(True)
            Me.ddlatmoff1.DataBind()

            If Not Me.ddlatmoff1.Items.FindByValue(empid) Is Nothing Then
                Me.ddlatmoff1.Items.FindByValue(empid).Selected = True
            End If

            objemp.Dispose()
        End Sub
#End Region
#End Region

        Private Function GetEmployeeLockType(ByVal Dailyrunid As String) As String
            Dim sql As String = "select distinct upperlocktypecode from V_DailyRunAtmLockType where dailyrunid = '" & Dailyrunid & "'"
            Dim qry As String = Nothing
            Dim dr As SqlDataReader
            Dim al As New ArrayList
            dr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            If dr.HasRows Then
                While dr.Read
                    al.Add(dr("upperlocktypecode"))
                End While
            End If

            If al.Count <> 0 Then
                For i As Integer = 0 To al.Count - 1
                    If al(i).ToString = "MH" Then
                        qry = qry & " and ismhlock=1"
                    ElseIf al(i).ToString = "SG" Then
                        qry = qry & " and issnglock=1"
                    ElseIf al(i).ToString = "SNG" Then
                        qry = qry & " and issnglock=1"
                    ElseIf al(i).ToString = "Fixed" Then
                        qry = qry & " and manual=1"
                    End If
                Next
            End If

            dr.Close()
            Return qry
        End Function
        Function getrspid(ByVal atmoffid As String) As String
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.EmpDetailcollection
            obj.WhereClause = "where employeeid=" & atmoffid
            itm = obj.GetV_EmpDetail(False)
            Return itm(0).rsp1
        End Function
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme(rslist.aspx);")
            Else
                btnclose.Attributes.Add("onclick", "cancelme(rslist.aspx);")
            End If
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Sub ddlreasons_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlreasons.SelectedIndexChanged
            If Me.ddlreasons.SelectedValue = 0 Then
                Call bindReason(-1, ddlreason)
            Else
                Call bindReason(Me.ddlreasons.SelectedValue, ddlreason)
            End If
        End Sub
        Private Function GetAtmIds() As String
            Dim AtmIds As String = Nothing
            If Me.dlatm.Items.Count > 0 Then
                Dim AtmId As String = Nothing
                For Each itm As DataListItem In Me.dlatm.Items
                    AtmId = AtmId & COMMA & Me.dlatm.DataKeys(itm.ItemIndex)
                Next
                AtmIds = Right(AtmId, Len(AtmId) - 1)
            End If
            Return AtmIds
        End Function
        Private Function GetAtmNumbers() As String
            Dim AtmNumbers As String = Nothing
            If Me.dlatm.Items.Count > 0 Then
                Dim AtmNumber As String = Nothing
                For Each itm As DataListItem In Me.dlatm.Items
                    AtmNumber = AtmNumber & COMMA & "'" & CType(itm.FindControl("lblatmnumber"), Label).Text & "'"
                Next
                AtmNumbers = Right(AtmNumber, Len(AtmNumber) - 1)
            End If
            Return AtmNumbers
        End Function
        Private Function GetStopIds() As String
            Dim StopIds As String = Nothing
            If Me.dlstop.Items.Count > 0 Then
                Dim StopId As String = Nothing
                For Each itm As DataListItem In Me.dlstop.Items
                    StopId = StopId & COMMA & Me.dlstop.DataKeys(itm.ItemIndex)
                Next
                StopIds = Right(StopId, Len(StopId) - 1)
            End If
            Return StopIds
        End Function
        Private Function GetStopName() As String
            Dim StopNames As String = Nothing
            If Me.dlstop.Items.Count > 0 Then
                Dim StopName As String = Nothing
                For Each itm As DataListItem In Me.dlstop.Items
                    StopName = StopName & COMMA & "'" & CType(itm.FindControl("lblstopname"), Label).Text & "'"
                Next
                StopNames = Right(StopName, Len(StopName) - 1)
            End If
            Return StopNames
        End Function
        Sub SubmitValue(ByVal VReturn As Boolean)
            Try
                If Page.IsValid = True Then
                    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                    Dim objmarun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun

                    Dim atmids As String
                    Dim stopids As String
                    Dim IsReassignFlag As Boolean = False
                    Dim IsDataEntryFlag As Boolean = False


                    atmids = GetAtmIds()
                    stopids = GetStopIds()

                    objmarun.dailyrunatmids = atmids
                    objmarun.dailyrunstopids = stopids
                    objmarun.dailyrunid = Request.QueryString("id")
                    objmarun.reasonid = Me.ddlreason.SelectedValue
                    objmarun.atmofficer1empid = Me.ddlatmoff1.SelectedItem.Value
                    objmarun.AtmOfficer1_Branch = Me.ddlatmo1branch.SelectedItem.Value
                    objmarun.remarks = Me.txtremarks.Text
                    objmarun.AddedBy = Session("UserId")
                    lblmessage.Text = ""


                    Dim DsReassign As DataSet
                    Dim atmidInProceses As String = String.Empty

                    Dim FinalAtmid As String
                    DsReassign = objmarun.ValidateReassignRoute()
                    If DsReassign.Tables(0).Rows.Count > 0 Then

                        For index = 0 To DsReassign.Tables(0).Rows.Count - 1

                            atmidInProceses += DsReassign.Tables(0).Rows(index)("atmnumber") + ","
                            ' atmidInProceses += atmidInProceses + ","

                        Next

                        FinalAtmid = atmidInProceses.Remove(atmidInProceses.Length - 1)

                        'ScriptManager.RegisterStartupScript(Me, Me.[GetType](), "alertMessage", "alert('" + FinalAtmid + " All Ready in process Please Wait');", True)
                        'ScriptManager.RegisterStartupScript(Me, Me.[GetType](), "alertMessage", "alert('All Ready in process Please Wait');", True)
                        ' ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", " " + FinalAtmid + " All Ready in process Please Wait", True)
                        lblvalidateatm.Text = "ATM Id " + FinalAtmid + " in process, cannot reassgin"
                        lblvalidateatm.Visible = True
                        Return
                    End If


                    'If objmarun.dailyrunatmids <> "" Then 
                    dVal = objmarun.RasignAtm
                    If dVal >= 0 Then
                        Me.lbsubmit.Value = "Exit"
                        Me.lbSave.Value = "Exit"
                        objcommon.UpdateLockReasignXml()
                    ElseIf dVal = -6 Then
                        IsReassignFlag = True
                    ElseIf dVal = -5 Then
                        IsDataEntryFlag = True
                    End If
                    'End If

                    If IsReassignFlag = False And IsDataEntryFlag = False Then
                        If objmarun.dailyrunstopids <> "" Then
                            dVal = objmarun.RasignStop
                            If dVal >= 0 Then
                                Me.lbsubmit.Value = "Exit"
                                Me.lbSave.Value = "Exit"
                            End If
                        End If
                    End If

                    If dVal >= 0 Then
                        lblmessage.Text = REC_ADDED
                    ElseIf dVal = -1 Then
                        lblmessage.Text = REC_EXISTS
                    ElseIf dVal = -5 Then
                        lblmessage.ForeColor = Color.Red
                        lblmessage.Text = "You cannot reassign atm because one or more atm have already been attended by atm officer.<br/> Please use ecall to reassign atm."
                    ElseIf dVal = -6 Then
                        lblmessage.ForeColor = Color.Red
                        lblmessage.Text = "You cannot reassign atm officer because previous reassign atm officer request is still not approved by CSC.<br/> Please contact CSC to approve pending reassign atm officer request and then retry."
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If
                    objcommon.Dispose()
                    objmarun.Dispose()
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If VReturn = True Then
                    Response.Redirect("rslist.aspx")
                End If

            End Try

        End Sub
        Function CloseLockSNG(ByVal dailyrunid As String, ByVal atmids As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection

            obj.WhereClause = "where (upperlocktypeid=2 or lowerlocktypeid=2) and statusid=16 and dailyrunid='" & dailyrunid & "' and dailyrunatmid in (" & atmids & ")"
            objsng.dispid = Session("UserName")
            objsng.dailyrunid = dailyrunid
            objsng.statusid = 18
            itm = obj.GetDailyRunAtmForLock
            If itm.Count > 0 Then
                ds = objsng.dsItmClose(itm)
                Return objsng.GetCloseLockWithTouchKey(ds)
            End If
        End Function
        Function CloseLockCenCon(ByVal dailyrunid As String, ByVal atmids As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            objcen.dispid = Session("UserName")
            objcen.dailyrunid = dailyrunid
            objcen.statusid = 18
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            obj.WhereClause = "where (upperlocktypeid=0 or lowerlocktypeid=0) and statusid=16 and dailyrunid='" & dailyrunid & "'  and dailyrunatmid in (" & atmids & ")"
            itm = obj.GetDailyRunAtmForLock()
            If itm.Count > 0 Then
                ds = objcen.dsItm(itm)
                Return objcen.GetCloseLock(ds)
            End If
        End Function
        'Function OpenLockSNG(ByVal dailyrunid As String, ByVal atmids As String) As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
        '    Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
        '    objsng.dailyrunid = dailyrunid
        '    Dim ds As DataSet
        '    Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
        '    obj.WhereClause = "where lowerlocktypeid=1 or upperlocktypeid=1 and dailyrunid='" & dailyrunid & "' and dailyrunatmid in (" & atmids & ")"
        '    objsng.dispid = Session("UserName")
        '    objsng.rsp1id = getrspid(ddlatmoff1.SelectedItem.Value.Trim)
        '    objsng.empid = ddlatmoff1.SelectedItem.Value.Trim
        '    itm = obj.GetDailyRun
        '    If itm.Count > 0 Then
        '        ds = objsng.dsItmReasign(itm)
        '        Return objsng.GetOpenLockNoTouchKey(ds)
        '    End If

        'End Function
        'Function OpenLockCenCon(ByVal dailyrunid As String, ByVal atmids As String) As Integer
        '    Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
        '    Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
        '    objcen.dailyrunid = dailyrunid
        '    objcen.rsp1id = getrspid(ddlatmoff1.SelectedItem.Value.Trim)
        '    objcen.empid = ddlatmoff1.SelectedItem.Value.Trim
        '    Dim ds As DataSet
        '    Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
        '    obj.WhereClause = "where lowerlocktypeid=0 or upperlocktypeid=0 and dailyrunid='" & dailyrunid & "' and dailyrunatmid in (" & atmids & ")"
        '    objcen.dispid = Session("UserName")
        '    itm = obj.GetDailyRunAtmForLock()
        '    If itm.Count > 0 Then
        '        ds = objcen.dsItmRasign(itm)
        '        Return objcen.GetOpenLockNoTouchKey(ds)
        '    End If
        'End Function

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            If lbsubmit.Value = "Exit" Then
                Server.Transfer("rslist.aspx")
            Else
                Call SubmitValue(False)
            End If
        End Sub
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            If lbSave.Value = "Exit" Then
                Server.Transfer("rslist.aspx")
            Else
                Call SubmitValue(True)
            End If
        End Sub

        Protected Sub ddlatmo1branch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatmo1branch.SelectedIndexChanged

            Call bindatmo(ddlatmo1branch.SelectedValue, -1)

        End Sub
        Private Function GetATMscbrentrychek(ByVal Dailyrunid As String) As DataSet
            Dim sqlparam(1) As SqlParameter

            sqlparam(0) = New SqlParameter("@dailyrunid", Dailyrunid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CBRDataentrychekatmoff", sqlparam)
            
        End Function
    End Class
    

End Namespace
