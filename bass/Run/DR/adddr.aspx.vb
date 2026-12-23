Imports System.Data.SqlClient

Namespace BASS
    Public Class adddr
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private countflg As String

        Protected WithEvents runsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runsubex As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runclose As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents branchtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents routetype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents rwtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents atmtype As System.Web.UI.WebControls.CheckBox
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents ckshift1 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents ckshift2 As System.Web.UI.WebControls.CheckBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ''Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                    If Not Page.IsPostBack Then

                        BindPendingRouteBr()
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("drlist.aspx")

                        'If Editflg = 3 Then
                        '    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        '    str1 = str.Substring(3)
                        'End If
                        RegisterCloseScript()
                        If retval > 0 Then
                            If Editflg = 1 Or Editflg = 3 Then
                                If (retval And 2) / 2 Then
                                    lbltitle.Text = "You are adding Daily Run Information"
                                    'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                                    Me.rdalltype.Items.FindByValue("1").Selected = True
                                    Me.bwdr.Visible = True
                                    Me.atmwdr.Visible = False
                                    Me.rwdr.Visible = False
                                    txtrundate.Text = objcommon.getBritishFormatDate(Now.Date)
                                    txtcrby.Text = Session("UserName")
                                    txtcron.Text = Now
                                    Call bindshift()
                                    Call bindckbranch(Session("branchids"))
                                    Call bindbranch()

                                    If Session("IsFinalizeAllow") = 0 Then
                                        Me.lbsubfinal.Visible = False
                                    Else
                                        Me.lbsubfinal.Visible = True
                                    End If
                                    viewflag = True
                                Else
                                    viewflag = False
                                End If
                            ElseIf Editflg = 2 Then
                                If (retval And 4) / 4 Then
                                    viewflag = True
                                Else
                                    viewflag = False
                                End If
                            End If
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
                End Try
            End If
        End Sub
        Sub RegisterCloseScript()
            'If Request.QueryString("flg") = 3 Then
            ' btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            ' Else
            'Me.runclose.Attributes.Add("onclick", "cancelme('../drlist.aspx');")
            Me.btnclose.Attributes.Add("onclick", "cancelme('drlist.aspx');")
            Me.btnpendingroute.Attributes.Add("onclick", "openwindow();")
            ' End If
        End Sub
        Sub bindshift()
            Dim objshift As New BrinksArya.BusinessLogicLayer.Shift
            Dim ar As New ArrayList
            objshift.OrderBy = " order by shiftname"
            ar = objshift.Getshift(False)

            Me.branchshift.DataSource = ar
            Me.branchshift.DataBind()

            Me.shifts.DataSource = ar
            Me.shifts.DataBind()

            Me.atmshift.DataSource = ar
            Me.atmshift.DataBind()

            Me.countbranchshift.Value = branchshift.Items.Count()
            objshift.Dispose()
            ar.Clear()

        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by branchname"

            Dim dr As SqlDataReader
            dr = Objbranch.GetbranchForDR

            Me.routebranch.DataSource = dr
            Me.routebranch.DataBind()
            Objbranch.Dispose()
            dr.Close()
        End Sub
        Sub bindckbranch(ByVal branchids As String)
            Dim objbranchck As New BrinksArya.BusinessLogicLayer.DailyRunAdd
            objbranchck.WhereClause = " where branchid in(" & branchids & ")"
            objbranchck.OrderBy = " order by branchname "
            Dim dr As SqlClient.SqlDataReader
            dr = objbranchck.GetDailyRun


            Me.ckbranch.DataSource = dr
            Me.ckbranch.DataBind()
            countbranch.Value = ckbranch.Items.Count()
            objbranchck.Dispose()
            dr.Close()
        End Sub
        Sub bindroute(ByVal branchid As Integer)

            Dim objrouteck As New BrinksArya.BusinessLogicLayer.DailyRunAdd
            Dim dr As SqlClient.SqlDataReader
            objrouteck.shiftid = shifts.SelectedItem.Value.Trim
            objrouteck.branchid = branchid
            If Me.rdblRouteType.SelectedValue = "1" Then
                objrouteck.RouteType = 1
                objrouteck.Rundate = Now.Date
            End If
            If Me.rdblRouteType.SelectedValue = "2" Then
                objrouteck.RouteType = 2
                If Me.rdblRouteDay.SelectedValue = "1" Then
                    objrouteck.Rundate = Now.Date
                ElseIf Me.rdblRouteDay.SelectedValue = "2" Then
                    objrouteck.Rundate = Now.Date.AddDays(1)
                End If
            End If
            ' shakti 03.11.2016
            If Me.rdblRouteType.SelectedValue = "3" Then
                objrouteck.RouteType = 6
                objrouteck.Rundate = Now.Date
            End If
            'end
            

            objrouteck.OrderBy = " order by routeno "
            dr = objrouteck.GetMRRun
            ckroutno.DataSource = dr
            ckroutno.DataBind()
            countrouter.Value = ckroutno.Items.Count()
            dr.Close()
        End Sub
        Sub bindatmroute(ByVal branchid As Integer)
            Dim objrouteck As New BrinksArya.BusinessLogicLayer.DailyRunAdd
            objrouteck.WhereClause = " where routeid not in(select routeid from v_dailyrun where branchid=" & branchid & " and rundate='" & Now.Today & "') And branchid =" & branchid
            objrouteck.OrderBy = " order by routeno "

            Dim dr As SqlClient.SqlDataReader
            dr = objrouteck.GetDailyRoute

            Me.atmrouteno.DataSource = dr
            Me.atmrouteno.DataBind()

            If Me.atmrouteno.Items.Count() > 0 Then
                Me.atmall.Visible = True
            Else
                Me.atmall.Visible = False
            End If
            Me.counteratm.Value = atmrouteno.Items.Count()
            dr.Close()
        End Sub
        Sub bindatmno()

            Dim objrouteck As New BrinksArya.BusinessLogicLayer.DailyRunAdd
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dr As SqlClient.SqlDataReader

            objrouteck.branchid = Me.atmbranch.SelectedValue
            If Me.atmshift.SelectedValue.Equals("") Then
                objrouteck.shiftid = -1
            Else
                objrouteck.shiftid = Me.atmshift.SelectedValue
            End If
            'objrouteck.shiftid = Me.atmshift.SelectedValue
            If atmrouteno.SelectedValue.Equals("") Then
                objrouteck.routeids = "-1"
            Else
                objrouteck.routeids = objcommon.GetControlValue(atmrouteno)
            End If
            dr = objrouteck.GetDataReaderAtmRunno()
            Me.chkatmno.DataSource = dr
            Me.chkatmno.DataBind()
            If Me.chkatmno.Items.Count() > 0 Then
                Me.chkatmnoall.Visible = True
            Else
                Me.chkatmnoall.Visible = False
            End If
            Me.counteratmno.Value = Me.chkatmno.Items.Count()
            dr.Close()
            objrouteck.Dispose()
            objcommon.Dispose()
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
        Private Sub routebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles routebranch.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            'checking for sundays
            Dim today As Date = Date.Today
            Dim dayDiff As Integer = today.DayOfWeek
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            If dayDiff = 0 Then
                For Each item As ListItem In rdblRouteType.Items
                    If item.Text = "Daily Route" Or item.Text = "Flm Route" Then
                        item.Enabled = False
                    Else
                        item.Enabled = True
                    End If
                Next
                Return
            Else
                For Each item As ListItem In rdblRouteType.Items
                    If item.Text = "Daily Route" Or item.Text = "Flm Route" Then
                        item.Enabled = True
                    Else
                       'item.Enabled = False
                        item.Enabled = True
                    End If
                Next
            End If

            If rdblRouteType.Text = "Daily Route" Or rdblRouteType.Text = "Flm Route" Or ConfigurationManager.AppSettings("HolidayRunIsActive") = "0" Then

                'saturday 2nd and 4th checking
                Dim rundate As Date
                rundate = ObjCommon.GetUSFormatDate(DateTime.Now.ToString("dd/MM/yyyy"))
                Dim date1 As Boolean = IsHol(rundate)
                If (date1 = True) Then
                    For Each item As ListItem In rdblRouteType.Items
                        If item.Text = "Daily Route" Or item.Text = "Flm Route" Then
                            item.Enabled = False
                        Else
                            item.Enabled = True
                        End If
                    Next
                    Return
                Else
                    For Each item As ListItem In rdblRouteType.Items
                        If item.Text = "Daily Route" Or item.Text = "Flm Route" Then
                            item.Enabled = True
                        Else
                            item.Enabled = False
                        End If
                    Next
                End If

                'for holiday checking
                GetHoilydaydetails(routebranch.SelectedValue)
            End If
            Call bindroute(Me.routebranch.SelectedValue)
            'atmrouteno.Visible = False
        End Sub

        'CHECKING FOR 2ND AND 4TH SATURDAY
        Public Function IsHol(datThis As Date) As Boolean
            IsHol = True
            If Weekday(datThis, vbSunday) = 1 Then Exit Function
            If Weekday(datThis, vbSaturday) = 1 Then
                If Day(datThis) > 7 And Day(datThis) < 15 Then Exit Function
                If Day(datThis) > 21 And Day(datThis) < 29 Then Exit Function
            End If
            IsHol = False
        End Function

        'CHECKING THAT DATE IS HOILDAY OR NOT
        Private Sub GetHoilydaydetails(ByVal BranchId As Integer)
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Dim sqlparams(1) As SqlParameter
            sqlparams(1) = New SqlParameter("@branchid", BranchId)
            Dim dsHoliday As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetHolidayDetails", sqlparams)
            If dsHoliday.Tables.Count > 0 Then
                If dsHoliday.Tables(0).Rows.Count Then
                    For Each item As ListItem In rdblRouteType.Items
                        If item.Text = "Daily Route" Or item.Text = "Flm Route" Then
                            item.Enabled = False
                        Else
                            item.Enabled = True
                        End If
                    Next
                    Return
                Else
                    For Each item As ListItem In rdblRouteType.Items
                        If item.Text = "Daily Route" Or item.Text = "Flm Route" Then
                            item.Enabled = True
                        Else
                            item.Enabled = False
                        End If
                    Next
                End If
            End If
            Return
        End Sub

        Sub branchwiseSave(ByVal VReturn As Boolean)
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim brids, shiftids As String
            Dim iscompleted, isfinal As Integer
            If lblflag.Text = 1 Then
                iscompleted = 1
                isfinal = 1
            Else
                iscompleted = 0
                isfinal = 1
            End If
            brids = objcommon.GetControlValue(ckbranch)
            shiftids = objcommon.GetControlValue(branchshift)
            Response.Redirect("drresult.aspx?branchids=" & brids & "&shiftids=" & shiftids & "&isc=" & iscompleted & "&isf=" & isfinal)
        End Sub

        Sub routewiseSave(ByVal VReturn As Boolean)
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                Dim rotueids As String = objcommon.GetControlValue(ckroutno)
                Dim branchid As Integer = routebranch.SelectedItem.Value
                Dim branchname As String = routebranch.SelectedItem.Text
                Dim shiftid As String = shifts.SelectedItem.Value
                Dim iscompleted, isfinal As Integer
                Dim _IsTo As String = ""
                If Me.rdblRouteDay.SelectedValue = "1" Then
                    _IsTo = "YES"
                ElseIf Me.rdblRouteDay.SelectedValue = "2" Then
                    _IsTo = "NO"
                End If

                If lblflag.Text = 1 Then
                    iscompleted = 1
                    isfinal = 1
                Else
                    iscompleted = 0
                    isfinal = 1
                End If
                Response.Redirect("DRResultRoute.aspx?branchids=" & branchid & "&shiftids=" & shiftid & "&branchname=" & branchname & "&routeids=" & rotueids.Trim & "&isc=" & iscompleted & "&isf=" & isfinal & "&isToday=" & _IsTo)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcommon.Dispose()
            End Try
        End Sub

        Function val() As Boolean
            If Me.rdalltype.SelectedValue = "1" Then
                If Me.ckbranch.SelectedValue = "" Then
                    MessageBox("Please Select Branch")
                    Return False
                End If

                If Me.branchshift.SelectedValue = "" Then
                    MessageBox("Please Select Shift")
                    Return False

                End If

            End If
            If Me.rdalltype.SelectedValue = "2" Then

                If Me.routebranch.SelectedValue = "" Then
                    MessageBox("Please Select Branch")
                    Return False
                End If

                If Me.shifts.SelectedValue = "" Then
                    MessageBox("Please Select Shift")
                    Return False
                End If
                If Me.ckroutno.SelectedValue = "" Then
                    MessageBox("Please Select atleast one Route NO")
                    Return False
                End If

            End If

            Return True


        End Function
        Public Function atmwiseSave(ByVal VReturn As Boolean)

        End Function
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            Dim flag As Boolean
            flag = val()
            lblflag.Text = 0
            If flag = True Then
                If Me.rdalltype.SelectedValue = "1" Then
                    Call branchwiseSave(True)
                End If
                If Me.rdalltype.SelectedValue = "2" Then
                    Call routewiseSave(True)
                End If
                If Me.rdalltype.SelectedValue = "3" Then
                    Call atmwiseSave(True)
                End If
            End If
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim flag As Boolean
            flag = val()
            lblflag.Text = 0
            If flag = True Then
                If Me.rdalltype.SelectedValue = "1" Then
                    Call branchwiseSave(False)
                End If
                If Me.rdalltype.SelectedValue = "2" Then
                    Call routewiseSave(False)
                End If
                If Me.rdalltype.SelectedValue = "3" Then
                    Call atmwiseSave(False)
                End If
            End If
        End Sub
        Private Sub atmbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles atmbranch.SelectedIndexChanged
            Call bindatmroute(Me.atmbranch.SelectedValue)
        End Sub

        Private Sub rdalltype_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdalltype.SelectedIndexChanged
            If Me.rdalltype.SelectedValue = "1" Then
                Me.bwdr.Visible = True
                Me.atmwdr.Visible = False
                Me.rwdr.Visible = False
            End If

            If Me.rdalltype.SelectedValue = "2" Then
                Me.rwdr.Visible = True
                Me.bwdr.Visible = False
                Me.atmwdr.Visible = False
                Me.rdblRouteType.SelectedValue = "1"
                Me.shifts.Items(0).Selected = True
            End If

            If Me.rdalltype.SelectedValue = "3" Then
                Me.atmwdr.Visible = True
                Me.rwdr.Visible = False
                Me.bwdr.Visible = False
            End If
        End Sub
        Private Sub atmrouteno_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles atmrouteno.SelectedIndexChanged
            Call bindatmno()
        End Sub
        Private Sub chkatmnoall_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkatmnoall.CheckedChanged
            Call bindatmno()
        End Sub
        Private Sub shifts_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles shifts.SelectedIndexChanged
            If Not Me.routebranch.SelectedValue = "" Then
                Call bindroute(Me.routebranch.SelectedValue)
            End If
        End Sub
        Sub BindPendingRouteBr()

            'Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            'obj.WhereClause = " where rundate='" & Now.Date & "' and branchid in(" & Session("branchids") & ")  and isclose=0"
            'obj.OrderBy = " order by rundate desc "
            'Me.dgnowroute.DataSource = obj.GetDailyRun(False)
            'Me.dgnowroute.DataBind()
            'obj.Dispose()

            Dim obja As New BrinksArya.BusinessLogicLayer.DailyRun
            obja.WhereClause = " where rundate<'" & Now.Date & "' and branchid in(" & Session("branchids") & ") and isclose=0 "
            obja.OrderBy = "order by rundate desc"
            Me.dgroutebranch.DataSource = obja.GetDailyRun(False)
            Me.dgroutebranch.DataBind()
            obja.Dispose()
        End Sub

        Private Sub dgroutebranch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgroutebranch.ItemDataBound
            Dim lblrundate As Label
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Select Case e.Item.ItemType
                Case ListItemType.Item
                    lblrundate = CType(e.Item.FindControl("lblrundate"), Label)
                    lblrundate.Text = objcomm.getBritishFormatDate(lblrundate.Text)
                Case ListItemType.AlternatingItem
                    lblrundate = CType(e.Item.FindControl("lblrundate"), Label)
                    lblrundate.Text = objcomm.getBritishFormatDate(lblrundate.Text)
            End Select
            objcomm.Dispose()
        End Sub

        Private Sub dgnowroute_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgnowroute.ItemDataBound
            Dim lblrundate As Label
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Select Case e.Item.ItemType
                Case ListItemType.Item
                    lblrundate = CType(e.Item.FindControl("lblrundate1"), Label)
                    lblrundate.Text = objcomm.getBritishFormatDate(lblrundate.Text)
                Case ListItemType.AlternatingItem
                    lblrundate = CType(e.Item.FindControl("lblrundate1"), Label)
                    lblrundate.Text = objcomm.getBritishFormatDate(lblrundate.Text)
            End Select
            objcomm.Dispose()
        End Sub
        Private Sub MessageBox(ByVal strMsg As String)

            ' generate a popup message using javascript alert function
            ' dumped into a label with the string argument passed in
            ' to supply the alert box text
            Dim lbl As New Label
            lbl.Text = "<script language='javascript'>" & Environment.NewLine _
            & "window.alert(" & "'" & strMsg & "'" & ")</script>"

            ' add the label to the page to display the alert
            Page.Controls.Add(lbl)

        End Sub

        Protected Sub lbsubfinal_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubfinal.ServerClick
            Dim flag As Boolean
            flag = val()
            lblflag.Text = 1
            If flag = True Then
                If Me.rdalltype.SelectedValue = "1" Then
                    Call branchwiseSave(True)
                End If
                If Me.rdalltype.SelectedValue = "2" Then
                    Call routewiseSave(True)
                End If
            End If
        End Sub

        Protected Sub RouteType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdblRouteType.SelectedIndexChanged
            If Me.rdblRouteType.SelectedValue = "1" Then
                Me.divFlmTxt.Visible = False
                Me.divFlmRdbl.Visible = False
                Me.divFLMsel.Visible = False
                Me.lbsubfinal.Visible = True
            End If
            If Me.rdblRouteType.SelectedValue = "2" Then
                Me.divFlmTxt.Visible = True
                Me.divFlmRdbl.Visible = True
                Me.divFLMsel.Visible = True
                Me.lbsubfinal.Visible = True
            End If
            If Me.rdblRouteType.SelectedValue = "3" Then
                Me.lbsubfinal.Visible = False
            End If
            If Not Me.routebranch.SelectedValue = "" Then
                Call bindroute(Me.routebranch.SelectedValue)
            End If
            rdblRouteDay.SelectedValue = 1
        End Sub

        Protected Sub rdblRouteDay_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdblRouteDay.SelectedIndexChanged
            'If Me.rdblRouteType.SelectedValue = "1" Then
            '    If Not Me.routebranch.SelectedValue = "" Then
            '        Call bindroute(Me.routebranch.SelectedValue)
            '    End If
            'ElseIf Me.rdblRouteType.SelectedValue = "2" Then
            If Not Me.routebranch.SelectedValue = "" Then
                Call bindroute(Me.routebranch.SelectedValue)
            End If
            'End If

        End Sub
    End Class

End Namespace
