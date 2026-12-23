Imports System.Data.SqlClient
Imports System.Data
Imports System
Imports System.Globalization
Imports BASS

Partial Class Run_RS_ReassignATMOfficerHoildayRun
    Inherits System.Web.UI.Page
    Private Editflg As String
    Private viewFlag As Boolean = True
    Protected WithEvents cvetime As System.Web.UI.WebControls.CompareValidator

    Private dVal As Integer
    Private G_routeid As Integer = 0
    Dim ds As New DataSet
    Dim edit As New Integer
    Dim Isdeleteeditallow As Integer
    Dim chkcount As Integer = 0
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer("../../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try

            Isdeleteeditallow = Request.QueryString("Isdeleteeditallow")
            If Not Page.IsPostBack Then

                lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" & _
                              "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" & _
                              "<font size=5 color=#ffffff face=Impact>Routing</font>&nbsp;" & _
                              "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                              "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                              "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " Server</font>"
                imglogo.ImageUrl = "~/Images/logo.gif"
                lblusername.Text = " " & Session("UserName")

                Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
                If (Request.QueryString("id") <> "") Then
                    lbltitle.Text = "Reassign ATM Officer For HolidayRun"
                    Call bindgriddetails()

                End If


            End If


        Catch ex As Exception

        End Try

    End Sub

    Protected Sub dgMagrationatm_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgMagrationatm.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim ddl As DropDownList = CType(e.Item.Cells(3).FindControl("ddlgrdAtmOfficer"), DropDownList)
            Dim ddl2 As DropDownList = CType(e.Item.Cells(4).FindControl("ddlReason"), DropDownList)
            Dim lbllocktype As Label = DirectCast(e.Item.FindControl("lbllocktype"), Label)
            Dim hndAtmOfficer As HiddenField = DirectCast(e.Item.FindControl("hndAtmoffid"), HiddenField)
            Dim hdnstatus As HiddenField = DirectCast(e.Item.FindControl("hdnstatus"), HiddenField)
            Dim cbatm As CheckBox = DirectCast(e.Item.FindControl("cbatm"), CheckBox)
            Dim btnUpdate As Button = DirectCast(e.Item.FindControl("btnUpdate"), Button)

            If hdnstatus.Value = "InProcess" Then
                cbatm.Visible = False
                btnUpdate.Visible = False
            End If

            If lbllocktype.Text = "MH" Then

                ddl.DataSource = bindAtmOfficerinDDL(2)
                ddl.DataBind()
                ddl.Items.Insert(0, "--Select--")
                Dim ListItem As ListItem
                ListItem = ddl.Items.FindByValue(hndAtmOfficer.Value)


                If (ListItem.Value <> Nothing) Then

                    ddl.Items.Remove(ListItem)
                End If


            ElseIf lbllocktype.Text = "SNG" Then

                ddl.DataSource = bindAtmOfficerinDDL(3)
                ddl.DataBind()
                ddl.Items.Insert(0, "--Select--")
                Dim ListItem As ListItem
                ListItem = ddl.Items.FindByValue(hndAtmOfficer.Value)


                If (ListItem.Value <> Nothing) Then

                    ddl.Items.Remove(ListItem)
                End If

            Else

                ddl.DataSource = bindAtmOfficerinDDL(4)
                ddl.DataBind()
                ddl.Items.Insert(0, "--Select--")
                Dim ListItem As ListItem
                ListItem = ddl.Items.FindByValue(hndAtmOfficer.Value)


                If (ListItem.Value <> Nothing) Then

                    ddl.Items.Remove(ListItem)
                End If

            End If

            bindReason(0, ddl2)
        End If

    End Sub

    Sub bindReason(ByVal parentid As Integer, ByVal objddl As DropDownList)
        Dim objrej As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
        objrej.WhereClause = " where parentid =" & parentid
        objrej.OrderBy = " order by rejectedreason"
        objddl.DataSource = objrej.Get_atmrejectedreason(True)
        objddl.DataBind()

        objrej.Dispose()
    End Sub

    Private Function bindAtmOfficerinDDL(ByVal locktypeid As Integer) As DataView

        Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
        Dim branchid As Integer
        If (Request.QueryString("Branchid") <> "") Then
            branchid = Request.QueryString("Branchid")
        End If
        objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
        objemp.OrderBy = " order by fname"
        ds = objemp.Getbranchemployees_dataset()
        Dim dv As New DataView
        dv = New DataView(ds.Tables(0))
        If locktypeid = 2 Then
            dv.RowFilter = "ismhlock = 1"

        ElseIf locktypeid = 3 Then

            dv.RowFilter = "issnglock = 1"
        End If

        Return dv
        dv.Dispose()


    End Function

    Private Sub bindgriddetails()
        Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Objdailyrun.dailyrunid = Request.QueryString("id")
        Dim ds As DataSet = Objdailyrun.GetATMOfficerForHoildayRun()
        If (ds.Tables.Count > 0) Then
            If (ds.Tables(0).Rows.Count > 0) Then
                dgMagrationatm.DataSource = ds.Tables(0)
                dgMagrationatm.DataBind()
            End If
        End If

        Dim dsdata As DataSet = Objdailyrun.GetHolidayRunDetailsRun()
        If (dsdata.Tables.Count > 0) Then
            If (dsdata.Tables(0).Rows.Count > 0) Then
                lblRunNo.Text = dsdata.Tables(0).Rows(0)("runno").ToString()
                lblRunDate.Text = objcommon.getBritishFormatDate(dsdata.Tables(0).Rows(0)("rundate").ToString())
                lblRouteNo.Text = dsdata.Tables(0).Rows(0)("routeid").ToString()
                lblVehicleNo.Text = dsdata.Tables(0).Rows(0)("vehicleno").ToString()
                lblVehicleType.Text = dsdata.Tables(0).Rows(0)("vehicletype").ToString()
                lblGunman.Text = dsdata.Tables(0).Rows(0)("GunmanName").ToString()
                lblDriver.Text = dsdata.Tables(0).Rows(0)("DriverName").ToString()
                lblKm.Text = dsdata.Tables(0).Rows(0)("startkm").ToString()


            End If
        End If

    End Sub



    Protected Sub lbsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.Click

        Call UpdateATMOfficer()
        'Dim message As String = "alert('Record Updated Sucessfully..')"
        'ScriptManager.RegisterClientScriptBlock(TryCast(sender, Control), Me.GetType(), "alert", message, True)

    End Sub
    Private Function CheckATMOfficerExistence(AtmOff As Integer, ATMOffNo As Integer, Name As String) As String
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim ds As DataSet
        Dim ATMOffva As Integer
        obj.rundate = lblRunDate.Text
        obj.atmofficer1empid = AtmOff


        ATMOffva = ATMOffNo
        ds = obj.GetATMOfficerCountForRunATMAssign()
        If (ds.Tables.Count > 0) Then

            If (ds.Tables(0).Rows.Count > 0) Then
                Dim activityGuids As New List(Of String)()
                For Each row As DataRow In ds.Tables(0).Rows

                    activityGuids.Add(Convert.ToString(row.Item("routeid")))

                Next
                Dim routids As String = [String].Join(",", activityGuids.ToArray())
                Dim massage As String = Name & " is already assign to Route " + routids
                ScriptManager.RegisterStartupScript(Page, Page.GetType, Guid.NewGuid().ToString(), "alert('" & massage & "')", True)
                Return routids
            End If

        End If
    End Function

    Private Function UpdateATMToAlreadyAssignRoute(AtmOff1 As Integer, runno As String, rundate As String) As String
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim dsatm As DataSet
        obj.runno = lblRunNo.Text
        obj.atmofficer1empid = AtmOff1
        'obj.atmofficer2empid = AtmOff2
        obj.rundate = lblRunDate.Text

        dsatm = obj.UpdateATMtoAlreadyAssignRoute()
        If (dsatm.Tables.Count > 0) Then
            If (dsatm.Tables(0).Rows.Count > 0) Then
                Dim activityGuids As New List(Of String)()
                For Each row As DataRow In dsatm.Tables(0).Rows

                    activityGuids.Add(Convert.ToString(row.Item("routeid")))

                Next
                Dim routid As String = [String].Join(",", activityGuids.ToArray())
                Return routid
            End If
        End If
    End Function
    Private Sub UpdateATMOfficer()
        Try
            Dim dt As New DataTable()
            Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            dt.Columns.AddRange(New DataColumn(4) {New DataColumn("dailyrunid", GetType(String)), New DataColumn("dailyrunatmid", GetType(Integer)), New DataColumn("newatmofficerid", GetType(Integer)), New DataColumn("atmid", GetType(Integer)), New DataColumn("reasonid", GetType(Integer))})

            For Each datalistitem In dgMagrationatm.Items

                Dim CB As CheckBox
                CB = datalistitem.FindControl("cbatm")
                If CB.Checked = True Then
                    Dim dailyrunatmid As HiddenField = DirectCast(datalistitem.FindControl("hnddailyrunatmid"), HiddenField)
                    Dim dailyrunid As HiddenField = DirectCast(datalistitem.FindControl("hnddailyrunid"), HiddenField)
                    Dim ddlNewOff As DropDownList = DirectCast(datalistitem.FindControl("ddlgrdAtmOfficer"), DropDownList)
                    Dim ddlReasonId As DropDownList = DirectCast(datalistitem.FindControl("ddlReason"), DropDownList)
                    Dim atmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmid"), HiddenField)

                    If ddlNewOff.SelectedItem.Text <> "" Then
                        Dim strrouteatm As String = UpdateATMToAlreadyAssignRoute(ddlNewOff.SelectedValue, lblRunNo.Text, lblRunDate.Text)
                        If strrouteatm = "" Then
                            Dim strroute As String = CheckATMOfficerExistence(ddlNewOff.SelectedValue, 1, ddlNewOff.SelectedItem.Text)
                            If strroute <> "" Then
                                Return


                            End If
                            If strroute = "" Then

                            End If

                        End If

                    End If
                    dt.Rows.Add(dailyrunid.Value, dailyrunatmid.Value, ddlNewOff.SelectedValue, atmid.Value, ddlReasonId.SelectedValue)


                End If
            Next

            If (dt.Rows.Count > 0) Then

                Dim retval As Integer = 1
                Objdailyrun.AddedBy = Session("UserId")
                Objdailyrun.dt = dt
                retval = Objdailyrun.UpdateAtmOfficerForHoildayRun()

                If retval = 0 Then
                    Me.lblmessage.Text = "<b><i><font color=black size=2>Record Reassigned Successfully</i></b>"
                    Call bindgriddetails()
                Else
                    Me.lblmessage.Text = CONTACT_ADMIN
                End If

            End If
        Catch ex As Exception
            TrapError(ex)
        End Try
    End Sub

    Protected Sub dgMagrationatm_UpdateCommand(source As Object, e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMagrationatm.UpdateCommand

        Call UpdateATMOfficer()
        'Dim message As String = "alert('Record Updated Sucessfully..')"

    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As System.EventArgs) Handles btnCancel.Click
        Server.Transfer("rslist.aspx")
    End Sub
End Class
