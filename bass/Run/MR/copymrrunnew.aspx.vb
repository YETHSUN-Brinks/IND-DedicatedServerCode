Imports System.Text
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient
Imports System
Imports System.Configuration
Imports BASS
Partial Class Run_MR_copymrrunnew
    Inherits System.Web.UI.Page
    Private Editflg As String
    Private viewflag As Boolean = True
    Private countflg As String
    Private dval As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim retval As Integer

        Try
            Master.Page.Title = "Copy Master Run"
            Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
            Dim bid As String = Request.QueryString("bid")
            If Not Page.IsPostBack Then
                lbsubmit.Attributes.Add("OnClick", " return CheckD('daycheck');")
                Dim BassMst As MPBASSMain = Me.Master
                retval = BassMst.GetPermission("mr.aspx")

                RegistercloseScript()

                If retval > 0 Then
                    If Editflg = 1 Or Editflg = 3 Then
                        If (retval And 2) / 2 Then

                            lbltitle.Text = "You are adding ATM Handed Over Information"
                            txtmodifiedby.Text = Session("UserName")
                            txtmodifiedon.Text = Now
                            bindbranch()
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(bid).Selected = True
                            bindmrrun(bid)
                            Me.ddlmasterrun.ClearSelection()
                            Me.ddlmasterrun.Items.FindByValue(Request.QueryString("mid")).Selected = True
                            Call showMrrun(Request.QueryString("mid"))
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
            If (viewflag = False) Then Server.Transfer("/../../blankpage.aspx")
        End Try
    End Sub
    Public Sub bindlabel(ByVal branchid As Integer, ByVal shiftid As Integer, ByVal routeid As Integer)
        Dim i As Integer

        Dim objrun As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
        Dim itm As SqlDataReader
        Dim j As Integer
        objrun.WhereClause = " where branchid=" & branchid & " and shiftid=" & shiftid & " and routeid=" & routeid
        itm = objrun.GetMasterRunRD

        'Response.Write(itm.RecordsAffected)
        If itm.HasRows Then
            GetVisable(True)
            Do While itm.Read
                day(itm("dayno"))
                i += 1
            Loop
            If i >= 7 Then
                chckselall.Visible = False
                'lblselall.Visible = False
                lblselall.ForeColor = lblselall.ForeColor.Red
                lblselall.Text = " Master Run Completed"
            Else
                lblselall.ForeColor = lblselall.ForeColor.Black
                lblselall.Text = "New Master Run"
            End If
        Else
            GetVisable(False)
        End If
    End Sub

    Public Sub GetVisable(ByVal ispopulated As Boolean)
        chckselall.Visible = ispopulated
        lblselall.Visible = ispopulated
        daycheck1.Visible = ispopulated
        lblcheck1.Visible = ispopulated
        daycheck2.Visible = ispopulated
        lblcheck2.Visible = ispopulated
        daycheck3.Visible = ispopulated
        lblcheck3.Visible = ispopulated
        daycheck4.Visible = ispopulated
        lblcheck4.Visible = ispopulated
        daycheck5.Visible = ispopulated
        lblcheck5.Visible = ispopulated
        daycheck6.Visible = ispopulated
        lblcheck6.Visible = ispopulated
        daycheck7.Visible = ispopulated
        lblcheck7.Visible = ispopulated

        lbldow.Visible = ispopulated
    End Sub
    Public Sub getCheck(ByVal ispopulated As Boolean)
        chckselall.Checked = ispopulated
        daycheck1.Checked = ispopulated
        daycheck2.Checked = ispopulated
        daycheck3.Checked = ispopulated
        daycheck4.Checked = ispopulated
        daycheck5.Checked = ispopulated
        daycheck6.Checked = ispopulated
        daycheck7.Checked = ispopulated
    End Sub
    Public Sub day(ByVal a As Int16)
        Select Case a
            Case 1
                daycheck1.Visible = False
                lblcheck1.Visible = False
            Case 2
                daycheck2.Visible = False
                lblcheck2.Visible = False
            Case 3
                daycheck3.Visible = False
                lblcheck3.Visible = False
            Case 4
                daycheck4.Visible = False
                lblcheck4.Visible = False
            Case 5
                daycheck5.Visible = False
                lblcheck5.Visible = False
            Case 6
                daycheck6.Visible = False
                lblcheck6.Visible = False
            Case 7
                daycheck7.Visible = False
                lblcheck7.Visible = False
        End Select
    End Sub
    Public Sub bindbranch()
        Try
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub

    Public Sub bindmrrun(ByVal branchid As Integer)
        Try
            Dim Objmrrun As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
            Objmrrun.WhereClause = " where branchid=" & branchid & " and runtypeid=" & Request.QueryString("rid")
            Objmrrun.OrderBy = " order by runno"
            ddlmasterrun.DataSource = Objmrrun.GetMasterRun(True)
            ddlmasterrun.DataBind()
            Objmrrun.Dispose()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub

    Public Sub showMrrun(ByVal masterid As Integer)
        Dim objrun As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
        Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
        objrun.WhereClause = " where masterrunid=" & masterid
        itm = objrun.GetMasterRun(False)

        If itm.Count > 0 Then
            Me.txtatmoff1.Text = itm(0).atmofficer1empname
            Me.txtatmoff2.Text = itm(0).atmofficer2empname
            Me.txtesctrop.Text = itm(0).escalationno
            Me.txttimezone.Text = itm(0).timezone
            Me.txtstarttime.Text = itm(0).starttime
            Me.txtstoptime.Text = itm(0).endtime
            Me.txtvehicle.Text = itm(0).vehicleno
            Me.txtroute.Text = itm(0).routeno
            Me.txtshift.Text = itm(0).shiftname
            lblatminfo.Text = "Detail of Master Run No." & ddlmasterrun.SelectedItem.Text
            txtdvno.Value = ddlmasterrun.SelectedItem.Text.Substring(1)
            Me.routeid.Value = itm(0).routeid
            Me.shiftid.Value = itm(0).shiftid
            Call bindlabel(itm(0).branchid, itm(0).shiftid, itm(0).routeid)
        Else
            Me.txtatmoff1.Text = ""
            Me.txtatmoff2.Text = ""
            Me.txtesctrop.Text = ""
            Me.txttimezone.Text = ""
            Me.txtstarttime.Text = ""
            Me.txtstoptime.Text = ""
            Me.txtvehicle.Text = ""
            Me.txtroute.Text = ""
            Me.txtshift.Text = ""
            lblatminfo.Text = "Masterrun Info"
            GetVisable(False)
        End If
        objrun.Dispose()
    End Sub
   
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub

   
    Private Sub lbsubex_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubex.ServerClick
        Dim dval As Integer
        If Me.daycheck1.Checked = True Then dval = SubmitValue(1, True)
        If Me.daycheck2.Checked = True Then dval = SubmitValue(2, True)
        If Me.daycheck3.Checked = True Then dval = SubmitValue(3, True)
        If Me.daycheck4.Checked = True Then dval = SubmitValue(4, True)
        If Me.daycheck5.Checked = True Then dval = SubmitValue(5, True)
        If Me.daycheck6.Checked = True Then dval = SubmitValue(6, True)
        If Me.daycheck7.Checked = True Then dval = SubmitValue(7, True)

        If dval >= 0 Then
            If Request.QueryString("flg") = 3 Then
                Server.Transfer(str1)
            Else
                Server.Transfer("mr.aspx")
            End If
        End If
    End Sub
    Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim dval As Integer
        If Me.daycheck1.Checked = True Then dval = SubmitValue(1, False)
        If Me.daycheck2.Checked = True Then dval = SubmitValue(2, False)
        If Me.daycheck3.Checked = True Then dval = SubmitValue(3, False)
        If Me.daycheck4.Checked = True Then dval = SubmitValue(4, False)
        If Me.daycheck5.Checked = True Then dval = SubmitValue(5, False)
        If Me.daycheck6.Checked = True Then dval = SubmitValue(6, False)
        If Me.daycheck7.Checked = True Then dval = SubmitValue(7, False)

        If dval >= 0 Then
            Call bindmrrun(ddlbranch.SelectedItem.Value)
            ddlmasterrun.ClearSelection()
            ddlmasterrun.Items.FindByValue(dval).Selected = True
            Call showMrrun(ddlmasterrun.SelectedItem.Value)
            getCheck(False)
        End If

    End Sub
    Public Function SubmitValue(ByVal dayNo As Integer, ByVal VReturn As Boolean)
        'Dim a As String
        'Dim con As Control
        'For Each con In Page.Controls
        '    'If TypeOf con Is CheckBox Then
        '    Dim chk As CheckBox = CType(con, CheckBox)
        '    If chk.Checked = True Then
        '        a = getCase(chk.Text)
        '        Response.Write(a)
        '    End If
        '    'End If
        'Next
        Dim objmarun As New BASS.BrinksArya.BusinessLogicLayer.MasterRun
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection

        ' Try
        objmarun.masterrunid = ddlmasterrun.SelectedItem.Value
        objmarun.dayno = dayNo
        objmarun.branchid = ddlbranch.SelectedItem.Value
        objmarun.runno = dayNo & Me.txtdvno.Value
        objmarun.routeid = Me.routeid.Value
        objmarun.shiftid = Me.shiftid.Value
        objmarun.AddedBy = Session("UserId")
        lblmessage.Text = ""
        If Request.QueryString("flg") = 1 Then
            dVal = objmarun.CopySave()
            If dVal >= 0 Then
                lblmessage.Text = REC_ADDED
            ElseIf dVal = -1 Then
                lblmessage.Text = REC_EXISTS
            Else
                lblmessage.Text = CONTACT_ADMIN
            End If
        End If

        Return dVal
        'Catch ex As Exception
        '    Call TrapError(ex)
        'Finally
        '    If dVal >= 0 Then
        '        If VReturn = True Then
        '            If Request.QueryString("flg") = 3 Then
        '                Server.Transfer(str1)
        '            Else
        '                Server.Transfer("mr.aspx")
        '            End If
        '        End If
        '    End If
        '      End Try

    End Function
    Sub RegistercloseScript()
        If Request.QueryString("flg") = 3 Then
            'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
            'str1 = str.Substring(3)
            btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
        Else
            btnclose.Attributes.Add("onclick", "cancelme('mr.aspx');")
        End If
    End Sub
    Public Sub changebranch(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
    Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        Call bindmrrun(ddlbranch.SelectedItem.Value)
        Call showMrrun(ddlmasterrun.SelectedItem.Value)
        getCheck(False)
    End Sub

    Protected Sub ddlmasterrun_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlmasterrun.SelectedIndexChanged
        Call showMrrun(ddlmasterrun.SelectedItem.Value)
        getCheck(False)
    End Sub
End Class

