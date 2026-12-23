Imports System.Data
Imports System.Data.SqlClient
Imports BASS

Partial Class Run_RS_VehiclekilometerChange
    Inherits System.Web.UI.Page
    'Dim txtStartTime1 As New TextBox, txtEndTime1 As New TextBox

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            lbltitle.Text = "Vehicle And Kilometer Edit"
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Me.rundate.Text = objcommon.getBritishFormatDate(Now())

            Call bindbranch()
            rundate.Enabled = True
            ddlbranch.Enabled = True
            ddlroute.Enabled = True
            ibsearch.Enabled = True
            txtkmin.Enabled = True
            txtkmout.Enabled = True
            ddlvehiclebranch.Enabled = True
            btnclose.Visible = True

            DDatmoff1.Enabled = False
            DDatmoff2.Enabled = True
            ddlgunman1.Enabled = True
            ddlgunman2.Enabled = True
            ddlloader1.Enabled = True
            ddlloader2.Enabled = True
            ddldriver.Enabled = True
            txtStartTime.Enabled = True
            txtEndTime.Enabled = True
            txtStartTime1.Enabled = True
            txtEndTime1.Enabled = True

            ddlatmo1branch.Enabled = True
            ddlatmo2branch.Enabled = True
            ddlgunman1branch.Enabled = True
            ddlgunman2branch.Enabled = True
            ddlloader1branch.Enabled = True
            ddlloader2branch.Enabled = True
            ddldriverbranch.Enabled = True

            btnBack.Visible = False
            If Not Request.QueryString("flg") Is Nothing Then
                Dim Flg As Integer, BranchId As Integer, RouteID As Integer, dailyrunid As String = ""
                Flg = Request.QueryString("flg").ToString
                BranchId = Request.QueryString("brid").ToString
                RouteID = Request.QueryString("rid").ToString
                'RunDate = Request.QueryString("RunDate")
                rundate.Text = Request.QueryString("RunDate").ToString
                dailyrunid = Request.QueryString("drid").ToString
                ddlbranch.SelectedValue = BranchId
                ddlbranch_SelectedIndexChanged(sender, e)
                ddlroute.SelectedValue = RouteID

                rundate.Enabled = False
                ddlbranch.Enabled = False
                ddlroute.Enabled = False
                ibsearch.Enabled = False
                txtkmin.Enabled = False
                txtkmout.Enabled = False
                ddlvehiclebranch.Enabled = False
                btnclose.Visible = False
                btnBack.Visible = True

                DDatmoff1.Enabled = False
                DDatmoff2.Enabled = False
                ddlgunman1.Enabled = False
                ddlgunman2.Enabled = False
                ddlloader1.Enabled = False
                ddlloader2.Enabled = False
                ddldriver.Enabled = False
                txtStartTime.Enabled = False
                txtEndTime.Enabled = False
                txtStartTime1.Enabled = False
                txtEndTime1.Enabled = False

                ddlatmo1branch.Enabled = False
                ddlatmo2branch.Enabled = False
                ddlgunman1branch.Enabled = False
                ddlgunman2branch.Enabled = False
                ddlloader1branch.Enabled = False
                ddlloader2branch.Enabled = False
                ddldriverbranch.Enabled = False

                ddlatmo1branch.SelectedValue = BranchId
                ddlatmo2branch.SelectedValue = BranchId
                ddlgunman1branch.SelectedValue = BranchId
                ddlgunman2branch.SelectedValue = BranchId
                ddlloader1branch.SelectedValue = BranchId
                ddlloader2branch.SelectedValue = BranchId
                ddldriverbranch.SelectedValue = BranchId

                ddlatmo1branch_OnSelectedIndexChanged(sender, e)
                ddlatmo2branch_OnSelectedIndexChanged(sender, e)
                ddlgunman1branch_OnSelectedIndexChanged(sender, e)
                ddlgunman2branch_OnSelectedIndexChanged(sender, e)
                ddlloader1branch_OnSelectedIndexChanged(sender, e)
                ddlloader2branch_OnSelectedIndexChanged(sender, e)
                ddldriverbranch_OnSelectedIndexChanged(sender, e)

                'Call BindDropdown()
                GetRouteDetails(dailyrunid)
                Call ibsearch_Click(sender, e:=Nothing)
            Else
                If Not dgkilomter.Items.Count > 0 Then
                    Dim Dtnew As New DataTable()

                    Dtnew.Columns.AddRange(New DataColumn(13) {New DataColumn("atmnumber", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("Service Customer", GetType(String)), New DataColumn("km", GetType(String)), New DataColumn("arrivaltime", GetType(String)), New DataColumn("departuretime", GetType(String)), New DataColumn("Flag", GetType(String)), New DataColumn("Dailyrunatmid", GetType(String)), New DataColumn("KMIN", GetType(String)), New DataColumn("KMOUT", GetType(String)), New DataColumn("DAILYID", GetType(String)), New DataColumn("arrivalDate", GetType(String)), New DataColumn("departureDate", GetType(String))})
                    dgkilomter.DataSource = Dtnew
                    dgkilomter.DataBind()
                End If
            End If
            Call BindDropdown()

        End If

        'If Not IsPostBack Then
        '    If ddlbranch.SelectedItem.Text <> "--Select--" Then
        '        ddlatmo1branch.SelectedValue = ddlbranch.SelectedValue
        '        ddlatmo2branch.SelectedValue = ddlbranch.SelectedValue
        '        ddlgunman1branch.SelectedValue = ddlbranch.SelectedValue
        '        ddlgunman2branch.SelectedValue = ddlbranch.SelectedValue
        '        ddlloader1branch.SelectedValue = ddlbranch.SelectedValue
        '        ddlloader2branch.SelectedValue = ddlbranch.SelectedValue
        '        ddldriverbranch.SelectedValue = ddlbranch.SelectedValue

        '        ddlatmo1branch_OnSelectedIndexChanged(sender, e)
        '        ddlatmo2branch_OnSelectedIndexChanged(sender, e)
        '        ddlgunman1branch_OnSelectedIndexChanged(sender, e)
        '        ddlgunman2branch_OnSelectedIndexChanged(sender, e)
        '        ddlloader1branch_OnSelectedIndexChanged(sender, e)
        '        ddlloader2branch_OnSelectedIndexChanged(sender, e)
        '        ddldriverbranch_OnSelectedIndexChanged(sender, e)
        '        vehicleByBranchId()
        '    End If
        'End If
    End Sub
    Protected Sub GetRouteDetails(ByVal drid As String)
        Dim dt As New DataTable, strQuery As String = ""

        strQuery = "select isnull(atmofficer1empid,0)atmofficer1empid,isnull(atmofficer2empid,0)atmofficer2empid,isnull(driver,0)driver,convert(varchar(5), T_DAILYRUN.starttime, 108)as starttime1,convert(varchar(5), T_DAILYRUN.endtime, 108)as endtime1, "
        strQuery += "isnull(gunman1,0)gunman1,isnull(gunman2,0)gunman2,isnull(loader1id,0)loader1id,isnull(loader2id,0)loader2id,CONVERT(VARCHAR(10), T_DAILYRUN.starttime, 103)starttime,CONVERT(VARCHAR(10), T_DAILYRUN.endtime, 103)endtime from T_DailyRun where dailyrunid='" & drid & "'"
        dt = GetDatatable(strQuery)
        If dt.Rows.Count > 0 Then
            DDatmoff1.SelectedValue = dt.Rows(0)("atmofficer1empid")
            DDatmoff2.SelectedValue = dt.Rows(0)("atmofficer2empid")
            ddlgunman1.SelectedValue = dt.Rows(0)("gunman1")
            ddlgunman2.SelectedValue = dt.Rows(0)("gunman2")
            ddlloader1.SelectedValue = dt.Rows(0)("loader1id")
            ddlloader2.SelectedValue = dt.Rows(0)("loader2id")
            ddldriver.SelectedValue = dt.Rows(0)("driver")
            txtStartTime.Text = dt.Rows(0)("starttime")
            txtEndTime.Text = dt.Rows(0)("endtime")
            txtStartTime1.Text = dt.Rows(0)("starttime1")
            txtEndTime1.Text = dt.Rows(0)("endtime1")

        End If
    End Sub
    Sub bindbranch()
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = Objbranch.Getbranch(True)
        ddlbranch.DataBind()

        ddlatmo1branch.DataSource = Objbranch.Getbranch(True)
        ddlatmo1branch.DataBind()

        ddlatmo2branch.DataSource = Objbranch.Getbranch(True)
        ddlatmo2branch.DataBind()

        ddlgunman1branch.DataSource = Objbranch.Getbranch(True)
        ddlgunman1branch.DataBind()

        ddlgunman2branch.DataSource = Objbranch.Getbranch(True)
        ddlgunman2branch.DataBind()

        ddlloader1branch.DataSource = Objbranch.Getbranch(True)
        ddlloader1branch.DataBind()

        ddlloader2branch.DataSource = Objbranch.Getbranch(True)
        ddlloader2branch.DataBind()

        ddldriverbranch.DataSource = Objbranch.Getbranch(True)
        ddldriverbranch.DataBind()

        Objbranch.Dispose()
    End Sub
    Protected Sub ddlbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        bindroute(ddlbranch.SelectedValue)
        ' bindvehicle(ddlroute.SelectedValue)

    End Sub
    Sub bindroute(ByVal branchid As Integer)
        Dim objrunno As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim ScriptString As StringBuilder = New StringBuilder
        Dim i As Integer = 0
        If Not Request.QueryString("flg") Is Nothing Then
            objrunno.WhereClause = " where rundate='" & objcommon.GetUSFormatDate(rundate.Text) & "' and branchid=" & branchid
        ElseIf Not rundate.Text = "" Then
            objrunno.WhereClause = " where isclose=1 and rundate='" & objcommon.GetUSFormatDate(rundate.Text) & "' and branchid=" & branchid
        Else
            objrunno.WhereClause = " where isclose=1 and branchid=" & branchid
        End If
        objrunno.OrderBy = " order by runno"
        Me.ddlroute.DataSource = objrunno.GetDailyRun(True)
        Me.ddlroute.DataBind()
        objrunno.Dispose()
        objcommon.Dispose()

    End Sub
    Protected Sub ibsearch_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        Dim strQuery As New StringBuilder
        Dim jscript As String
        If rundate.Text = "" Then
            jscript = "<script language=JavaScript>alert('Please select Run Date')<" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            Exit Sub
        ElseIf ddlbranch.SelectedItem.Text = "--Select--" Then
            jscript = "<script language=JavaScript>alert('Please select Branch')<" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            Exit Sub
        ElseIf ddlroute.SelectedIndex = 0 Or ddlroute.SelectedIndex = -1 Then
            jscript = "<script language=JavaScript>alert('Please select Route No.')<" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            Exit Sub
        End If

        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Try
            If Not Me.rundate.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" where rundate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'") Else strQuery.Append(" and rundate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'")
            End If

            If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                'Else
                ' If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
            End If

            If Convert.ToInt32(ddlroute.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE routeid = " & ObjCommon.StringHandler(ddlroute.SelectedItem.Value)) Else strQuery.Append(" and routeid =" & ObjCommon.StringHandler(ddlroute.SelectedItem.Value))
            End If
            'If (ddlvehiclebranch.SelectedItem.Value) > 0 Then

            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE vehicleid=" & ObjCommon.StringHandler(ddlvehiclebranch.SelectedItem.Value)) Else strQuery.Append(" and vehicleid =" & ObjCommon.StringHandler(ddlvehiclebranch.SelectedItem.Value))

            'End If

            lblsearch.Text = strQuery.ToString

            If ddlbranch.SelectedItem.Text <> "--Select--" Then
                ddlatmo1branch.SelectedValue = ddlbranch.SelectedValue
                ddlatmo2branch.SelectedValue = ddlbranch.SelectedValue
                ddlgunman1branch.SelectedValue = ddlbranch.SelectedValue
                ddlgunman2branch.SelectedValue = ddlbranch.SelectedValue
                ddlloader1branch.SelectedValue = ddlbranch.SelectedValue
                ddlloader2branch.SelectedValue = ddlbranch.SelectedValue
                ddldriverbranch.SelectedValue = ddlbranch.SelectedValue

                ddlatmo1branch_OnSelectedIndexChanged(sender, e)
                ddlatmo2branch_OnSelectedIndexChanged(sender, e)
                ddlgunman1branch_OnSelectedIndexChanged(sender, e)
                ddlgunman2branch_OnSelectedIndexChanged(sender, e)
                ddlloader1branch_OnSelectedIndexChanged(sender, e)
                ddlloader2branch_OnSelectedIndexChanged(sender, e)
                ddldriverbranch_OnSelectedIndexChanged(sender, e)
                vehicleByBranchId()
            End If

            Call Bindbranchemployees()


        Catch er As Exception
            TrapError(er)
        Finally
            ObjCommon.Dispose()
        End Try
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Overloads Sub Bindbranchemployees()
        Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        ' Modified By Chetan 11-May-2007
        Objbranchemployees.WhereClause = lblsearch.Text

        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Dim Ds As DataSet = New DataSet()
        Dim RUNDATEa As String
        Dim BrId As String
        Dim RoootId As String
        Dim VehNo As String
        Dim blChkFalse As Boolean = False

        RUNDATEa = objcommon.GetUSFormatDate(rundate.Text)
        BrId = ddlbranch.SelectedItem.Value
        RoootId = ddlroute.SelectedItem.Value
        'VehNo = ddlvehiclebranch.SelectedItem.Value
        'Dim GetEmp As ArrayList = Objbranchemployees.
        If Not Request.QueryString("flg") Is Nothing Then
            Ds = Objbranchemployees.kiloEdit1(RUNDATEa, BrId, RoootId)
        Else
            Ds = Objbranchemployees.kiloEdit(RUNDATEa, BrId, RoootId)

            GetRouteDetails(Ds.Tables(0).Rows(0)("dailyrunid").ToString)
        End If

        If Ds.Tables(0).Rows.Count > 0 Then
            Call vehicleByBranchId()
            ' ddlvehiclebranch.SelectedValue = Ds.Tables(0).Rows(0).Item(3)

            txtkmin.Text = Ds.Tables(0).Rows(0).Item(3)
            txtkmout.Text = Ds.Tables(0).Rows(0).Item(4)
            ddlvehiclebranch.SelectedValue = Ds.Tables(0).Rows(0).Item(5)
            dgkilomter.DataSource = Ds
            dgkilomter.DataBind()

            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim Objupdatekilometer As New BrinksArya.BusinessLogicLayer.branchemployees
            'Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Dim objdrrs As New BrinksArya.BusinessLogicLayer.DailyRun

            Dim Dtnew As New DataTable()

            Dtnew.Columns.AddRange(New DataColumn(13) {New DataColumn("atmnumber", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("Service Customer", GetType(String)), New DataColumn("km", GetType(String)), New DataColumn("arrivaltime", GetType(String)), New DataColumn("departuretime", GetType(String)), New DataColumn("Flag", GetType(String)), New DataColumn("Dailyrunatmid", GetType(String)), New DataColumn("KMIN", GetType(String)), New DataColumn("KMOUT", GetType(String)), New DataColumn("DAILYID", GetType(String)), New DataColumn("arrivalDate", GetType(String)), New DataColumn("departureDate", GetType(String))})

            For Each datalistitem In dgkilomter.Items


                Dim lblAtm As Label
                Dim lblCustAtm As Label
                Dim LblBillCus As Label
                Dim LblSercust As Label
                Dim txtKM As TextBox
                Dim LblArrT As TextBox
                Dim lblDeptT As TextBox
                Dim lblflag As Label
                Dim lbldailyrunatmid As Label
                Dim lbldailyrunstopmid As Label
                Dim lbldailyid As Label

                Dim txtarrivalDate As TextBox
                Dim txtdeptDate As TextBox
                Dim lblEntryFrom As Label
                '*********************************
                Dim Atm As String
                Dim CustAtm As String
                Dim BillCus As String
                Dim Sercust As String
                Dim KM As String
                Dim ArrT As String
                Dim DeptT As String
                Dim Flag As String
                Dim atmid As String
                Dim stopid As String
                Dim dailyid As String

                Dim arrivalDate As String
                Dim deptDate As String
                Dim EntryFrom As String

                '*********************************
                lblAtm = datalistitem.FindControl("Lblatmnumber")
                lblCustAtm = datalistitem.FindControl("lblcusname1")
                LblBillCus = datalistitem.FindControl("lblbilltocus")
                LblSercust = datalistitem.FindControl("Lblcustname")

                txtKM = datalistitem.FindControl("txtkilomiter")
                LblArrT = datalistitem.FindControl("txtarrivaltime1")
                lblDeptT = datalistitem.FindControl("txtdepttime1")
                lblflag = datalistitem.FindControl("lblflag")
                lbldailyrunatmid = datalistitem.FindControl("lbldailyrunatmid")
                lbldailyrunstopmid = datalistitem.FindControl("lbldailyrunstopid")
                lbldailyid = datalistitem.FindControl("lbldailyid")

                txtarrivalDate = datalistitem.FindControl("txtarrivalDate")
                txtdeptDate = datalistitem.FindControl("txtdeptDate")
                lblEntryFrom = datalistitem.FindControl("lblEntryFrom")
              
                '*********************************

                Atm = lblAtm.Text
                CustAtm = lblCustAtm.Text
                BillCus = LblBillCus.Text
                Sercust = LblSercust.Text
                KM = txtKM.Text
                ArrT = LblArrT.Text
                DeptT = lblDeptT.Text
                Flag = lblflag.Text
                atmid = lbldailyrunatmid.Text
                stopid = lbldailyrunstopmid.Text
                dailyid = lbldailyid.Text

                arrivalDate = txtarrivalDate.Text
                deptDate = txtdeptDate.Text
                EntryFrom = lblEntryFrom.Text

                Dtnew.Rows.Add(Atm, CustAtm, LblBillCus.Text, LblSercust.Text, KM, ArrT, DeptT, Flag, atmid, txtkmin.Text, txtkmout.Text, dailyid, arrivalDate, deptDate)

                

                'If (KM < txtkmin.Text) Then
                '    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Enter Value is Less Than Start kilometer');", True)
                '    Return

                'End If

                'If (KM > txtkmout.Text) Then
                '    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Enter Value is Greater then End kilometer');", True)
                '    Return

                'End If

                ' Dtnew.Rows.Add(Atm, CustAtm, BillCus, Sercust, KM, ArrT, DeptT,Flag,atmid)

            Next
            Dim Dt2 As New DataTable()
            Dt2.Merge(Dtnew)

            Dim i As Integer
            i = 0
            Dim minutes As Double, km1 As Double = 0, strarrivalDatetime As String = "", strdepartureDatetime As String = "", strarrivalDatetime1 As String = "", strdepartureDatetime1 As String = ""
            Dim arrivalDatetime As DateTime, departureDatetime As DateTime
            Dim arrivalDatetime1 As DateTime, departureDatetime1 As DateTime

            strarrivalDatetime1 = objcommon.GetUSFormatDate(txtStartTime.Text)
            strarrivalDatetime1 = strarrivalDatetime1 + " " + txtStartTime1.Text
            arrivalDatetime1 = Convert.ToDateTime(strarrivalDatetime1)

            strdepartureDatetime1 = objcommon.GetUSFormatDate(txtEndTime.Text)
            strdepartureDatetime1 = strdepartureDatetime1 + " " + txtEndTime1.Text
            departureDatetime1 = Convert.ToDateTime(strdepartureDatetime1)

            For Each dr As DataRow In Dtnew.Rows

                strarrivalDatetime = objcommon.GetUSFormatDate(dr("arrivalDate"))
                strarrivalDatetime = strarrivalDatetime + " " + dr("arrivaltime")
                arrivalDatetime = Convert.ToDateTime(strarrivalDatetime)

                strdepartureDatetime = objcommon.GetUSFormatDate(dr("departureDate"))
                strdepartureDatetime = strdepartureDatetime + " " + dr("departuretime")
                departureDatetime = Convert.ToDateTime(strdepartureDatetime)

                If i = 0 Then
                    If Convert.ToInt32(dr("km")) < Convert.ToInt32(txtkmin.Text) Then ' And Convert.ToInt32(dr("km")) >= Convert.ToInt32(txtkmout.Text) Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Value Is Less Than Start Km');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows. Entered Value Is Less Than Start Km."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        'Return
                        blChkFalse = True
                    End If

                    If Convert.ToInt32(dr("km")) > Convert.ToInt32(txtkmout.Text) Then ' And Convert.ToInt32(dr("km")) <= Convert.ToInt32(txtkmout.Text) Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Value Is Greater Than End Km ');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red
                        'Return
                        blChkFalse = True
                    End If
                    'dgkilomter.Items(i).BackColor = Color.Red

                    'Dim dtTable As New DataTable, strQuery As String = ""
                    'strQuery = "select arrivaltime,departuretime from T_Dailyrunatm where dailyrunatmid=" & dr("Dailyrunatmid") & ""
                    'dtTable = GetDatatable(strQuery)

                    'Dim dttime As DateTime, dttime1 As DateTime
                    'dttime = Convert.ToDateTime(dr("arrivaltime"))
                    'dttime1 = Convert.ToDateTime(txtStartTime.Text)

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dr("arrivaltime")) Then
                    If departureDatetime < arrivalDatetime Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If arrivalDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If arrivalDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If departureDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If departureDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If
                Else

                    If dr("km") < Dtnew.Rows(i - 1)(4).ToString() Or Convert.ToInt32(dr("km")) > Convert.ToInt32(txtkmout.Text) Or Convert.ToInt32(dr("km")) < Convert.ToInt32(txtkmin.Text) Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Value Is Less Then Previous Record');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows. Entered Value Is Less Then Previous Record."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue

                        'Return
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    minutes = DateDiff("n", Convert.ToDateTime(Dtnew.Rows(i - 1)(6).ToString()), Convert.ToDateTime(dr("arrivaltime")))
                    km1 = minutes * 2

                    If (dr("km") - Dtnew.Rows(i - 1)(4).ToString()) > km1 Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Km Is Exceeded');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows. Entered Km Is Exceeded."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red
                        'Return
                        blChkFalse = True

                    End If

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dr("arrivaltime")) Then
                    If departureDatetime < arrivalDatetime Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If arrivalDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If arrivalDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If departureDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If departureDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                End If
                i = i + 1
            Next
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Objbranchemployees.Dispose()
        Else
            ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('No Record Found');", True)
            Return

        End If

        For i As Integer = 0 To dgkilomter.Items.Count - 1
            Dim lblEntryFrom As Label = dgkilomter.Items(i).FindControl("lblEntryFrom")

            If lblEntryFrom.Text = "PDA" Then
                'dgkilomter.Items(i).Enabled = False
                dgkilomter.Items(i).Cells(5).Enabled = True
                dgkilomter.Items(i).Cells(6).Enabled = False
                dgkilomter.Items(i).Cells(7).Enabled = False
                dgkilomter.Items(i).Cells(8).Enabled = False
                dgkilomter.Items(i).Cells(9).Enabled = False
            End If
        Next

        

        If blChkFalse = True Then
            lblShwMsg.Text = "Please check the highlighted rows. Mismatch in Km, arrival time and departure time."
            Exit Sub
        End If

    End Sub
    Private Sub vehicleByBranchId()
        Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

        Objbranchemployees.branchid = ddlbranch.SelectedValue
        Objbranchemployees.RouteId = ddlroute.SelectedValue

        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

        Dim newdt1 As New DataTable
        Dim cmd As SqlDataAdapter
        cmd = New SqlDataAdapter("Sp_VehicleByBranch", con)
        cmd.SelectCommand.CommandType = CommandType.StoredProcedure
        cmd.SelectCommand.Parameters.AddWithValue("@BranchId", ddlbranch.SelectedValue)
        cmd.SelectCommand.Parameters.AddWithValue("@RouteId", ddlroute.SelectedValue)
        cmd.Fill(newdt1)
        ddlvehiclebranch.DataSource = newdt1
        ddlvehiclebranch.DataBind()
        ddlvehiclebranch.DataValueField = "vehicleid"
        ddlvehiclebranch.DataTextField = "vehicleno"

    End Sub

    Protected Sub ddlroute_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlroute.SelectedIndexChanged
        'Dim objvehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
        'Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
        'Me.ddlvehiclebranch.DataSource = Objbranchemployees.VehicleByBranch(ddlbranch.SelectedValue, ddlroute.SelectedValue)
        'Me.ddlvehiclebranch.DataBind()
        'objvehicle.Dispose()

    End Sub
    'Protected Sub goBack(sender As Object, e As EventArgs)
    '    Dim script As String = "window.onload = function() { goBack(); };"
    '    ClientScript.RegisterStartupScript(Me.GetType(), "goBack", script, True)

    'End Sub
    Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Try

            Dim Objupdatekilometer As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Dim objdrrs As New BrinksArya.BusinessLogicLayer.DailyRun

            Dim Dtnew As New DataTable()

            Dtnew.Columns.AddRange(New DataColumn(15) {New DataColumn("atmnumber", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("Service Customer", GetType(String)), New DataColumn("km", GetType(String)), New DataColumn("arrivaltime", GetType(String)), New DataColumn("departuretime", GetType(String)), New DataColumn("Flag", GetType(String)), New DataColumn("Dailyrunatmid", GetType(String)), New DataColumn("KMIN", GetType(String)), New DataColumn("KMOUT", GetType(String)), New DataColumn("dailyrunid", GetType(String)), New DataColumn("EntryFrom", GetType(String)), New DataColumn("arrivalDate", GetType(String)), New DataColumn("departureDate", GetType(String)), New DataColumn("servicetype", GetType(String))})

            For Each datalistitem In dgkilomter.Items


                Dim lblAtm As Label
                Dim lblCustAtm As Label
                Dim LblBillCus As Label
                Dim LblSercust As Label
                Dim txtKM As TextBox
                Dim LblArrT As TextBox
                Dim lblDeptT As TextBox
                Dim lblflag As Label
                Dim lbldailyrunatmid As Label
                Dim lbldailyrunstopmid As Label
                Dim lbldailyid As Label
                Dim lblEntryFrom As Label

                Dim txtarrivalDate As TextBox
                Dim txtdeptDate As TextBox
                '*********************************
                Dim Atm As String
                Dim CustAtm As String
                Dim BillCus As String
                Dim Sercust As String
                Dim KM As String
                Dim ArrT As String
                Dim DeptT As String
                Dim Flag As String
                Dim atmid As String
                Dim stopid As String
                Dim dailyid As String
                Dim entryfrom As String


                Dim servicetype As String
                Dim lblservicetype As Label

                Dim arrivalDate As String
                Dim deptDate As String
                '*********************************
                lblAtm = datalistitem.FindControl("Lblatmnumber")
                lblCustAtm = datalistitem.FindControl("lblcusname1")
                LblBillCus = datalistitem.FindControl("lblbilltocus")
                LblSercust = datalistitem.FindControl("Lblcustname")

                txtKM = datalistitem.FindControl("txtkilomiter")
                LblArrT = datalistitem.FindControl("txtarrivaltime")
                lblDeptT = datalistitem.FindControl("txtdepttime")
                lblflag = datalistitem.FindControl("lblflag")
                lbldailyrunatmid = datalistitem.FindControl("lbldailyrunatmid")
                lbldailyrunstopmid = datalistitem.FindControl("lbldailyrunstopid")
                lbldailyid = datalistitem.FindControl("lbldailyid")

                lblEntryFrom = datalistitem.FindControl("lblEntryFrom")

                txtarrivalDate = datalistitem.FindControl("txtarrivalDate")
                txtdeptDate = datalistitem.FindControl("txtdeptDate")
                lblservicetype = datalistitem.FindControl("Lblsertype")
                '*********************************

                Atm = lblAtm.Text
                CustAtm = lblCustAtm.Text
                BillCus = LblBillCus.Text
                Sercust = LblSercust.Text
                KM = txtKM.Text
                ArrT = LblArrT.Text
                DeptT = lblDeptT.Text
                Flag = lblflag.Text
                atmid = lbldailyrunatmid.Text
                stopid = lbldailyrunstopmid.Text
                dailyid = lbldailyid.Text
                entryfrom = lblEntryFrom.Text
                servicetype = lblservicetype.Text
                'arrivalDate = objcommon.GetUSFormatDate(txtarrivalDate.Text)
                'deptDate = objcommon.GetUSFormatDate(txtdeptDate.Text)

                arrivalDate = txtarrivalDate.Text
                deptDate = txtdeptDate.Text

                Dtnew.Rows.Add(Atm, CustAtm, LblBillCus.Text, LblSercust.Text, KM, ArrT, DeptT, Flag, atmid, txtkmin.Text, txtkmout.Text, dailyid, entryfrom, arrivalDate, deptDate, servicetype)

                'If (KM < txtkmin.Text) Then
                '    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Enter Value is Less Than Start kilometer');", True)
                '    Return

                'End If

                'If (KM > txtkmout.Text) Then
                '    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Enter Value is Greater then End kilometer');", True)
                '    Return

                'End If

                ' Dtnew.Rows.Add(Atm, CustAtm, BillCus, Sercust, KM, ArrT, DeptT,Flag,atmid)

            Next
            Dim Dt2 As New DataTable()
            Dt2.Merge(Dtnew)

            Dim dataView As New DataView(Dt2)

            dataView.Sort = "arrivaltime,departuretime asc "

            Dim dataTable As DataTable = dataView.ToTable()

            Dtnew.Clear()
            Dtnew = dataTable

            dgkilomter.DataSource = Nothing
            dgkilomter.DataSource = Dtnew
            dgkilomter.DataBind()



            'Exit Sub
            Dim i As Integer
            i = 0
            Dim minutes As Double, km1 As Double = 0
            Dim blChkFalse As Boolean = False

            Dim strarrivalDatetime As String = "", strdepartureDatetime As String = "", strarrivalDatetime1 As String = "", strdepartureDatetime1 As String = "", strdepartureDatetimePrev As String = ""
            Dim arrivalDatetime As DateTime, departureDatetime As DateTime
            Dim arrivalDatetime1 As DateTime, departureDatetime1 As DateTime, departureDatetimePrev As DateTime

            strarrivalDatetime1 = objcommon.GetUSFormatDate(txtStartTime.Text)
            strarrivalDatetime1 = strarrivalDatetime1 + " " + txtStartTime1.Text
            arrivalDatetime1 = Convert.ToDateTime(strarrivalDatetime1)

            strdepartureDatetime1 = objcommon.GetUSFormatDate(txtEndTime.Text)
            strdepartureDatetime1 = strdepartureDatetime1 + " " + txtEndTime1.Text
            departureDatetime1 = Convert.ToDateTime(strdepartureDatetime1)

            For Each dr As DataRow In Dtnew.Rows

                strarrivalDatetime = objcommon.GetUSFormatDate(dr("arrivalDate"))
                'strarrivalDatetime = dr("arrivalDate")
                strarrivalDatetime = strarrivalDatetime + " " + dr("arrivaltime")
                arrivalDatetime = Convert.ToDateTime(strarrivalDatetime)

                strdepartureDatetime = objcommon.GetUSFormatDate(dr("departureDate"))
                'strdepartureDatetime = dr("departureDate")
                strdepartureDatetime = strdepartureDatetime + " " + dr("departuretime")
                departureDatetime = Convert.ToDateTime(strdepartureDatetime)

                If i = 0 Then
                    If Convert.ToInt32(dr("km")) < Convert.ToInt32(txtkmin.Text) Then ' And Convert.ToInt32(dr("km")) >= Convert.ToInt32(txtkmout.Text) Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Value Is Less Than Start Km');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows. Entered Value Is Less Than Start Km."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red
                        'Return
                        blChkFalse = True
                    End If
                    'dgkilomter.Items(i).BackColor = Color.Red

                    If Convert.ToInt32(dr("km")) > Convert.ToInt32(txtkmout.Text) Then ' And Convert.ToInt32(dr("km")) <= Convert.ToInt32(txtkmout.Text) Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Value Is Greater Than End Km ');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows. Entered Value Is Greater Than End Km."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red
                        'Return
                        blChkFalse = True
                    End If
                    'dgkilomter.Items(i).BackColor = Color.Red
                    'Dim dttime As DateTime, dttime1 As DateTime
                    'dttime = Convert.ToDateTime(dr("arrivaltime"))
                    'dttime1 = Convert.ToDateTime(txtStartTime.Text)

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dr("arrivaltime")) Then
                    If departureDatetime < arrivalDatetime Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If arrivalDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If arrivalDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If departureDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If departureDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If
                Else

                    strdepartureDatetimePrev = objcommon.GetUSFormatDate(Dtnew.Rows(i - 1)(14).ToString())
                    strdepartureDatetimePrev = strdepartureDatetimePrev + " " + Dtnew.Rows(i - 1)(6).ToString()
                    departureDatetimePrev = Convert.ToDateTime(strdepartureDatetimePrev)

                    If Convert.ToInt32(dr("km")) < Convert.ToInt32(Dtnew.Rows(i - 1)(4).ToString()) Or Convert.ToInt32(dr("km")) > Convert.ToInt32(txtkmout.Text) Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Value Is Less Then Previous Record');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows. Entered Value Is Less Then Previous Record."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red
                        'Return
                        blChkFalse = True
                    End If


                    minutes = DateDiff("n", Convert.ToDateTime(Dtnew.Rows(i - 1)(6).ToString()), Convert.ToDateTime(dr("arrivaltime")))
                    km1 = minutes * 2

                    If (Convert.ToInt32(dr("km")) - Convert.ToInt32(Dtnew.Rows(i - 1)(4).ToString())) > km1 Then

                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Entered Km Is Exceeded');", True)
                        'lblShwMsg.Text = "Please check the highlighted rows. Entered Km Is Exceeded."
                        'dgkilomter.Items(i).BackColor = Color.SteelBlue
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red
                        'Return
                        blChkFalse = True
                    End If

                    If arrivalDatetime < departureDatetimePrev Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dr("arrivaltime")) Then
                    If departureDatetime < arrivalDatetime Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If arrivalDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("arrivaltime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If arrivalDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(txtStartTime1.Text) Then
                    If departureDatetime < arrivalDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If

                    'If Convert.ToDateTime(dr("departuretime")) > Convert.ToDateTime(txtEndTime1.Text) Then
                    If departureDatetime > departureDatetime1 Then
                        CType(dgkilomter.Items(i).FindControl("Lblatmnumber1"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblcusname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblbilltocus"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("Lblcustname"), Label).ForeColor = Color.Red
                        CType(dgkilomter.Items(i).FindControl("lblEntryFrom"), Label).ForeColor = Color.Red

                        blChkFalse = True
                    End If
                End If
                i = i + 1
            Next

            If blChkFalse = True Then
                lblShwMsg.Text = "Please check the highlighted rows. Mismatch in Km, arrival time and departure time."
                Exit Sub
            Else
                Dtnew.Clear()
                For Each datalistitem In dgkilomter.Items


                    Dim lblAtm As Label
                    Dim lblCustAtm As Label
                    Dim LblBillCus As Label
                    Dim LblSercust As Label
                    Dim txtKM As TextBox
                    Dim LblArrT As TextBox
                    Dim lblDeptT As TextBox
                    Dim lblflag As Label
                    Dim lbldailyrunatmid As Label
                    Dim lbldailyrunstopmid As Label
                    Dim lbldailyid As Label
                    Dim lblEntryFrom As Label

                    Dim txtarrivalDate As TextBox
                    Dim txtdeptDate As TextBox
                    '*********************************
                    Dim Atm As String
                    Dim CustAtm As String
                    Dim BillCus As String
                    Dim Sercust As String
                    Dim KM As String
                    Dim ArrT As String
                    Dim DeptT As String
                    Dim Flag As String
                    Dim atmid As String
                    Dim stopid As String
                    Dim dailyid As String
                    Dim entryfrom As String

                    Dim arrivalDate As String
                    Dim deptDate As String
                    '*********************************
                    lblAtm = datalistitem.FindControl("Lblatmnumber")
                    lblCustAtm = datalistitem.FindControl("lblcusname1")
                    LblBillCus = datalistitem.FindControl("lblbilltocus")
                    LblSercust = datalistitem.FindControl("Lblcustname")

                    txtKM = datalistitem.FindControl("txtkilomiter")
                    LblArrT = datalistitem.FindControl("txtarrivaltime")
                    lblDeptT = datalistitem.FindControl("txtdepttime")
                    lblflag = datalistitem.FindControl("lblflag")
                    lbldailyrunatmid = datalistitem.FindControl("lbldailyrunatmid")
                    lbldailyrunstopmid = datalistitem.FindControl("lbldailyrunstopid")
                    lbldailyid = datalistitem.FindControl("lbldailyid")

                    lblEntryFrom = datalistitem.FindControl("lblEntryFrom")

                    txtarrivalDate = datalistitem.FindControl("txtarrivalDate")
                    txtdeptDate = datalistitem.FindControl("txtdeptDate")
                    '*********************************

                    Atm = lblAtm.Text
                    CustAtm = lblCustAtm.Text
                    BillCus = LblBillCus.Text
                    Sercust = LblSercust.Text
                    KM = txtKM.Text
                    ArrT = LblArrT.Text
                    DeptT = lblDeptT.Text
                    Flag = lblflag.Text
                    atmid = lbldailyrunatmid.Text
                    stopid = lbldailyrunstopmid.Text
                    dailyid = lbldailyid.Text
                    entryfrom = lblEntryFrom.Text

                    arrivalDate = objcommon.GetUSFormatDate(txtarrivalDate.Text)
                    deptDate = objcommon.GetUSFormatDate(txtdeptDate.Text)

                    'arrivalDate = txtarrivalDate.Text
                    'deptDate = txtdeptDate.Text

                    Dtnew.Rows.Add(Atm, CustAtm, LblBillCus.Text, LblSercust.Text, KM, ArrT, DeptT, Flag, atmid, txtkmin.Text, txtkmout.Text, dailyid, entryfrom, arrivalDate, deptDate)


                Next
            End If

            Dim rundt As Date = objcommon.GetUSFormatDate(rundate.Text)
            Dim strsql As String = "", dt1 As New DataTable
            Dim jscript As String

            strsql = "select top 1 dailyrunid,kmout from t_dailyrun where branchid=" & ddlbranch.SelectedValue & " and vehicleid=" & ddlvehiclebranch.SelectedValue & "  and isclose=1 and rundate < '" & objcommon.GetUSFormatDate(rundate.Text) & "' order by rundate desc"
            dt1 = GetDatatable(strsql)
            If dt1.Rows.Count > 0 Then
                If txtkmin.Text < dt1.Rows(0)("kmout") Then
                    jscript = "<script language=JavaScript>alert('Start Km is less than End Km of previous route.')<" & "/" & "script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Exit Sub
                End If
            End If

            dt1.Clear()
            strsql = "select top 1 dailyrunid,Kmin from t_dailyrun where branchid=" & ddlbranch.SelectedValue & " and vehicleid=" & ddlvehiclebranch.SelectedValue & " and isclose=1 and rundate > '" & objcommon.GetUSFormatDate(rundate.Text) & "' order by rundate asc"
            dt1 = GetDatatable(strsql)
            If dt1.Rows.Count > 0 Then
                If txtkmout.Text > dt1.Rows(0)("Kmin") Then
                    jscript = "<script language=JavaScript>alert('End Km is greater than Start Km of next route.')<" & "/" & "script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Exit Sub
                End If
            End If

            Dim userid As Integer
            Dim Num As Integer
            objdrrs.dt = (Dtnew)
            objdrrs.branchid = ddlbranch.SelectedValue
            objdrrs.rundate = rundt
            objdrrs.routeid = ddlroute.SelectedValue
            objdrrs.vehicleid = ddlvehiclebranch.SelectedValue
            userid = Session("UserId")

            If Not Request.QueryString("flg") Is Nothing Then
                Num = objdrrs.SubmitUpdatekilometer(Dtnew, ddlbranch.SelectedValue, rundt, ddlroute.SelectedValue, ddlvehiclebranch.SelectedValue, userid, 2)

            Else
                Num = objdrrs.SubmitUpdatekilometer(Dtnew, ddlbranch.SelectedValue, rundt, ddlroute.SelectedValue, ddlvehiclebranch.SelectedValue, userid, 0)

                Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
                con.Open()

                Dim cmd As SqlCommand
                cmd = New SqlCommand("sp_UpdateRouteHeaderInfo", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@dailyrunid", Dtnew.Rows(0)("dailyrunid"))
                cmd.Parameters.AddWithValue("@atmofficer1empid", DDatmoff1.SelectedValue)
                cmd.Parameters.AddWithValue("@atmofficer2empid", DDatmoff2.SelectedValue)
                cmd.Parameters.AddWithValue("@driver", ddldriver.SelectedValue)
                cmd.Parameters.AddWithValue("@gunman1", ddlgunman1.SelectedValue)
                cmd.Parameters.AddWithValue("@gunman2", ddlgunman2.SelectedValue)
                cmd.Parameters.AddWithValue("@loader1id", ddlloader1.SelectedValue)
                cmd.Parameters.AddWithValue("@loader2id", ddlloader2.SelectedValue)
                cmd.Parameters.AddWithValue("@starttime", txtStartTime1.Text)
                cmd.Parameters.AddWithValue("@endtime", txtEndTime1.Text)
                cmd.Parameters.AddWithValue("@startKm", txtkmin.Text)
                cmd.Parameters.AddWithValue("@endKm", txtkmout.Text)
                cmd.Parameters.AddWithValue("@vehicleId", ddlvehiclebranch.SelectedValue)
                cmd.Parameters.AddWithValue("@endDate", objcommon.GetUSFormatDate(txtEndTime.Text))
                cmd.ExecuteScalar()
                con.Close()
            End If
            If (Num = 0) Then

                'Dim Mes As String
                'Mes = "Details Updated"
                'lblmessage.Text = Mes

                jscript = "<script language=JavaScript>alert('Data updated successfully')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)

            End If

            'Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
            'con.Open()

            'Dim newdt1 As New DataTable
            'Dim cmd As SqlCommand
            'cmd = New SqlCommand("Sp_Updatekilometerveh", con)
            'cmd.CommandType = CommandType.StoredProcedure
            'cmd.Parameters.AddWithValue("@updatedata", Dtnew)
            'cmd.Parameters.AddWithValue("@branchid", ddlbranch.SelectedValue)
            'cmd.Parameters.AddWithValue("@rundate", rundt)
            'cmd.Parameters.AddWithValue("@RouteId", ddlroute.SelectedValue)
            'cmd.Parameters.AddWithValue("@VehicleId", ddlvehiclebranch.SelectedValue)
            'cmd.Parameters.AddWithValue("@modifiedby", userid)
            'cmd.ExecuteNonQuery()
        Catch ex As Exception

        End Try


        'objdrrs.branchid = ddlbranch.SelectedValue


    End Sub

    Private Function RemoveDuplicate(dtInput As DataTable) As DataTable


        Dim dtTemp As DataTable = dtInput.Clone()

        For Each drInput As DataRow In dtInput.Rows


            If dtTemp.Rows.Count = 0 Then


                Dim dr As DataRow = dtTemp.NewRow()

                dr("km") = drInput("km").ToString()

                ' dr("arrivaltime") = drInput("arrivaltime").ToString()

                'dr("departuretime") = drInput("departuretime").ToString()

                'dr("Address") = drInput("Address").ToString()

                'dr("DOB") = drInput("DOB").ToString()

                'dr("Dept") = drInput("Dept").ToString()


                dtTemp.Rows.Add(dr)
            Else



                Dim xIsExist As Boolean = False

                For idxT As Integer = 0 To dtTemp.Rows.Count - 1



                    If drInput("km").ToString().Equals(dtTemp.Rows(idxT)("km").ToString()) Then 'AndAlso drInput("arrivaltime").ToString().Equals(dtTemp.Rows(idxT)("departuretime").ToString()) Then 'AndAlso drInput("DOB").ToString().Equals(dtTemp.Rows(idxT)("DOB").ToString()) Then

                        xIsExist = True

                    End If
                    If drInput("arrivaltime").ToString().Equals(dtTemp.Rows(idxT)("arrivaltime").ToString()) Then
                        xIsExist = True

                    End If
                Next

                If Not xIsExist Then


                    Dim dr As DataRow = dtTemp.NewRow()

                    dr("km") = drInput("km").ToString()

                    ' dr("arrivaltime") = drInput("arrivaltime").ToString()

                    'dr("departuretime") = drInput("departuretime").ToString()

                    'dr("Address") = drInput("Address").ToString()

                    'dr("DOB") = drInput("DOB").ToString()

                    'dr("Dept") = drInput("Dept").ToString()


                    dtTemp.Rows.Add(dr)

                End If

            End If
        Next



        Return dtTemp



    End Function
    Private Sub txtkilomiter_TextChanged(sender As Object, e As EventArgs) ' Handles txtkilomiter.TextChanged

    End Sub
    Protected Sub dgkilomter_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgkilomter.ItemDataBound

    End Sub
    Protected Sub ddlatmo1branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim ddlatmo2branch As DropDownList = CType(frmheader.FindControl("ddlatmo2branch"), DropDownList)
        Dim ddlatmo1branchid As Integer = ddlatmo1branch.SelectedValue
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isatmorole=1 and statusid=36 and branchid=" & ddlatmo1branchid
        'DDatmoff2.DataSource = objemp.GetBranchEmpAtmOff(True)
        'Dim DDatmoff2 As DropDownList = CType(frmheader.FindControl("DDatmoff2"), DropDownList)
        DDatmoff1.DataSource = objemp.Getbranchemployees(True)
        DDatmoff1.DataBind()


    End Sub
    Protected Sub ddlatmo2branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim ddlatmo2branch As DropDownList = CType(frmheader.FindControl("ddlatmo2branch"), DropDownList)
        Dim ddlatmo2branchid As Integer = ddlatmo2branch.SelectedValue
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isatmorole=1 and statusid=36 and branchid=" & ddlatmo2branchid
        'DDatmoff2.DataSource = objemp.GetBranchEmpAtmOff(True)
        'Dim DDatmoff2 As DropDownList = CType(frmheader.FindControl("DDatmoff2"), DropDownList)
        DDatmoff2.DataSource = objemp.Getbranchemployees(True)
        DDatmoff2.DataBind()


    End Sub
    
    Protected Sub ddldriverbranch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        ' Dim ddldriverbranch As DropDownList = CType(frmheader.FindControl("ddldriverbranch"), DropDownList)
        ' Dim ddldriver As DropDownList = CType(frmheader.FindControl("ddldriver"), DropDownList)
        Dim ddldriverbranchid As Integer = ddldriverbranch.SelectedValue
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isdriverrole=1 and statusid=36 and branchid=" & ddldriverbranchid
        objemp.OrderBy = " order by fname"
        'ddldriver.DataSource = objemp.GetEmpDriver(True)
        ddldriver.DataSource = objemp.Getbranchemployees(True)
        ddldriver.DataBind()


    End Sub

    Protected Sub ddlgunman1branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim ddlgunman1branch As DropDownList = CType(frmheader.FindControl("ddlgunman1branch"), DropDownList)
        'Dim ddlgunman1 As DropDownList = CType(frmheader.FindControl("ddlgunman1"), DropDownList)
        Dim ddlgunman1branchid As Integer = ddlgunman1branch.SelectedValue
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isgunmanrole=1 and statusid=36 and branchid=" & ddlgunman1branchid
        'aremp = objemp.GetEmpGunman(True)
        objemp.OrderBy = " order by fname"
        ddlgunman1.DataSource = objemp.Getbranchemployees(True)
        ddlgunman1.DataBind()


    End Sub

    Protected Sub ddlgunman2branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim ddlgunman2branch As DropDownList = CType(frmheader.FindControl("ddlgunman2branch"), DropDownList)
        'Dim ddlgunman2 As DropDownList = CType(frmheader.FindControl("ddlgunman2"), DropDownList)
        Dim ddlgunman2branchid As Integer = ddlgunman2branch.SelectedValue
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isgunmanrole=1 and statusid=36 and branchid=" & ddlgunman2branchid
        'aremp = objemp.GetEmpGunman(True)
        objemp.OrderBy = " order by fname"
        ddlgunman2.DataSource = objemp.Getbranchemployees(True)
        ddlgunman2.DataBind()


    End Sub

    Protected Sub ddlloader1branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim ddlloader1branch As DropDownList = CType(frmheader.FindControl("ddlloader1branch"), DropDownList)
        'Dim ddlloader1 As DropDownList = CType(frmheader.FindControl("ddlloader1"), DropDownList)
        Dim ddlloader1branchid As Integer = ddlloader1branch.SelectedValue
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isloaderrole=1 and statusid=36 and branchid=" & ddlloader1branchid
        objemp.OrderBy = " order by fname"
        'arloader = objemp.GetEmpLoader(True)
        ddlloader1.DataSource = objemp.Getbranchemployees(True)
        ddlloader1.DataBind()


    End Sub

    Protected Sub ddlloader2branch_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim ddlloader2branch As DropDownList = CType(frmheader.FindControl("ddlloader2branch"), DropDownList)
        'Dim ddlloader2 As DropDownList = CType(frmheader.FindControl("ddlloader2"), DropDownList)
        Dim ddlloader2branchid As Integer = ddlloader2branch.SelectedValue
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isloaderrole=1 and statusid=36 and branchid=" & ddlloader2branchid
        objemp.OrderBy = " order by fname"
        'arloader = objemp.GetEmpLoader(True)
        ddlloader2.DataSource = objemp.Getbranchemployees(True)
        ddlloader2.DataBind()


    End Sub
    Protected Sub BindDropdown()
        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        objemp.WhereClause = "where isdriverrole=1 and statusid=36 and branchid=" & ddldriverbranch.SelectedValue
        objemp.OrderBy = " order by fname"

        Dim aremp, arloader As New ArrayList
        'ddldriver.DataSource = objemp.GetEmpDriver(True)
        ddldriver.DataSource = objemp.Getbranchemployees(True)
        ddldriver.DataBind()
       

        objemp.WhereClause = "where isgunmanrole=1 and statusid=36 and branchid=" & ddlgunman1branch.SelectedValue
        'aremp = objemp.GetEmpGunman(True)
        objemp.OrderBy = " order by fname"
        aremp = objemp.Getbranchemployees(True)
        ddlgunman1.DataSource = aremp
        ddlgunman1.DataBind()

        ddlgunman2.DataSource = aremp
        ddlgunman2.DataBind()

        '''' Changes Made By Santosh For Adding ATm Officer 2 in Drop Down (Start)
        objemp.WhereClause = "where isatmorole=1 and statusid=36 and branchid=" & ddlatmo2branch.SelectedValue
        'DDatmoff2.DataSource = objemp.GetBranchEmpAtmOff(True)
        DDatmoff2.DataSource = objemp.Getbranchemployees(True)
        DDatmoff2.DataBind()

        DDatmoff1.DataSource = objemp.Getbranchemployees(True)
        DDatmoff1.DataBind()
       
        objemp.WhereClause = "where isloaderrole=1 and statusid=36 and branchid=" & ddlloader1branch.SelectedValue
        objemp.OrderBy = " order by fname"
        'arloader = objemp.GetEmpLoader(True)
        arloader = objemp.Getbranchemployees(True)
        ddlloader1.DataSource = arloader
        ddlloader1.DataBind()

        ddlloader2.DataSource = arloader
        ddlloader2.DataBind()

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


End Class
