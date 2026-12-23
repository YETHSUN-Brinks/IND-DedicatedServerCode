Imports System.Data.SqlClient
Imports System.Data
Imports System
Imports System.Globalization
Imports BASS
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Partial Class Run_DR_HolidayRunAtmTransfer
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


    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            If Not Page.IsPostBack Then
                Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
                If (Request.QueryString("id") <> "") Then
                    lbltitle.Text = "ATM Transfer For HolidayRun"
                    Call bindgriddetails()
                    bindvalues()
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Public Sub bindvalues()
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim itm As New DailyRunColloection
        obj.WhereClause = " where dailyrunid='" & Request.QueryString("id") & "'"
        itm = obj.GetDailyRun(False)
        If itm.Count > 0 Then
            If itm(0).isclose = 0 Then
               

                bindrun(itm(0).branchid, itm(0).rundate)
            Else

              
            End If
        End If
        obj.Dispose()
        itm = Nothing
    End Sub

    Public Sub bindrun(ByVal branchid As Integer, ByVal rundate As String)
        Dim objrslist As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        objrslist.WhereClause = " where branchid =" & branchid & " and rundate='" & rundate & "' and dailyrunid <> '" & Request.QueryString("id") & "' and iscompleted = 1 and isclose=0 and runtypeid=6"
        objrslist.OrderBy = " Order by runno"
        ddlrunno.DataSource = objrslist.GetRun(True)
        ddlrunno.DataBind()
        objrslist.Dispose()
        objcommon.Dispose()
    End Sub

    Private Sub bindgriddetails()
        Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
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
                lblRunDate.Text = dsdata.Tables(0).Rows(0)("rundate").ToString()
                lblRouteNo.Text = dsdata.Tables(0).Rows(0)("routeid").ToString()
                lblVehicleNo.Text = dsdata.Tables(0).Rows(0)("vehicleno").ToString()
                lblVehicleType.Text = dsdata.Tables(0).Rows(0)("vehicletype").ToString()
                lblGunman.Text = dsdata.Tables(0).Rows(0)("GunmanName").ToString()
                lblDriver.Text = dsdata.Tables(0).Rows(0)("DriverName").ToString()
                lblKm.Text = dsdata.Tables(0).Rows(0)("startkm").ToString()


            End If
        End If

    End Sub

    Protected Sub cbatm_OnCheckedChanged(sender As Object, e As EventArgs)
        Dim name As String

        Dim chk As CheckBox = DirectCast(sender, CheckBox)
        Dim gr As DataGridItem = DirectCast(chk.Parent.Parent, DataGridItem)
        Dim lblatofficer1name As Label = DirectCast(gr.FindControl("lblatofficer1name"), Label)
        name = lblatofficer1name.Text
     
        For Each datalistitem In dgMagrationatm.Items
            Dim CB As CheckBox
            CB = datalistitem.FindControl("cbatm")
            If CB.Checked = True Then
            Dim atmofficername As Label = DirectCast(datalistitem.FindControl("lblatofficer1name"), Label)
            If (name = atmofficername.Text) Then
                If (CB.Checked = True) Then
                    CB.Checked = True
                Else
                    CB.Checked = False
                End If


            End If
          End If
        Next

    End Sub

    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim dt As New DataTable()
        Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        dt.Columns.AddRange(New DataColumn(4) {New DataColumn("dailyrunid", GetType(String)), New DataColumn("dailyrunatmid", GetType(Integer)), New DataColumn("newatmofficerid", GetType(Integer)), New DataColumn("atmid", GetType(Integer)), New DataColumn("reasonid", GetType(Integer))})

        For Each datalistitem In dgMagrationatm.Items

            Dim CB As CheckBox
            CB = datalistitem.FindControl("cbatm")
            If CB.Checked = True Then
                Dim dailyrunatmid As HiddenField = DirectCast(datalistitem.FindControl("hnddailyrunatmid"), HiddenField)
                Dim dailyrunid As String = ddlrunno.SelectedValue


                Dim atmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmid"), HiddenField)

                dt.Rows.Add(dailyrunid, dailyrunatmid.Value, 0, atmid.Value, 0)

            End If

        Next

        If (dt.Rows.Count > 0) Then

            Objdailyrun.AddedBy = Session("UserId")
            Objdailyrun.dt = dt
            Objdailyrun.UpdateHoildayRunATMTransfer()
            'MsgBox("ATM successfully Transfered to " & ddlrunno.SelectedValue)

        End If



        'AllTransfer()


        'If Request.QueryString("flg1") = 1 Then
        '    Dim obj, obj1 As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        '    Dim itm, itm1 As New DailyRunColloection
        '    Dim str As String = Nothing
        '    Dim ht As New Hashtable
        '    Dim isfinalisedfrom, isfanalisedto, isroutelockstatus As Boolean
        '    Try
        '        ht = GetRouteLockStatus(Request.QueryString("id"), GetDailyrunAtmId())
        '        obj.WhereClause = " where dailyrunid='" & Request.QueryString("did") & "'"
        '        obj1.WhereClause = " where dailyrunid='" & ddlrunno.SelectedItem.Value.Split(",").GetValue(0).ToString & "'"

        '        itm = obj.GetDailyRun(False)
        '        itm1 = obj1.GetDailyRun(False)

        '        Dim ismhlockS As String = IIf(itm1(0).ismhlock1 = "True", "MH", Nothing)
        '        Dim issnglockS As String = IIf(itm1(0).issnglock1 = "True", "SNG", Nothing)
        '        Dim manualS As String = IIf(itm1(0).manual1 = "True", "FIXED", Nothing)
        '        Dim retval As String = CheckLockStatus(ht, ismhlockS, issnglockS, manualS)


        '        If retval Is Nothing Then
        '            isfinalisedfrom = itm(0).iscompleted
        '            isfanalisedto = itm1(0).iscompleted
        '            If itm1.Count = 0 Then
        '                isroutelockstatus = True
        '            End If
        '        Else
        '            isroutelockstatus = True
        '        End If
        '        obj.Dispose()

        '        If isfinalisedfrom = True Then
        '            lblmessage.Text = "Run No " & itm(0).runno & " is finalized. You can not transfer atm from this run. You can transfer ATM from this run from Route sheet data entry screen"
        '        ElseIf isfanalisedto = True Then
        '            lblmessage.Text = "Run No " & itm1(0).runno & " is finalized. You can not transfer atm to this run. You can transfer ATM to this run from Route sheet data entry screen"
        '        ElseIf isroutelockstatus = True Then
        '            lblmessage.Text = "You cannot transfer to this route because route atm officer do not have " & retval & " lock access."
        '        Else
        '            AllTransfer()
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '        itm = Nothing
        '        itm1 = Nothing
        '    End Try
        'ElseIf Request.QueryString("flg1") = 2 Then
        '    Dim obj, obj1 As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        '    Dim itm, itm1 As New DailyRunColloection
        '    Dim isfinalisedfrom, isfanalisedto, isclose, isroutelockstatus As Boolean
        '    Dim ht As New Hashtable
        '    Try
        '        ht = GetRouteLockStatus(Request.QueryString("did"), GetDailyrunAtmId())
        '        obj.WhereClause = " where dailyrunid='" & Request.QueryString("did") & "'"
        '        obj1.WhereClause = " where dailyrunid='" & ddlrunno.SelectedItem.Value.Split(",").GetValue(0).ToString & "'"
        '        itm = obj.GetDailyRun(False)
        '        itm1 = obj1.GetDailyRun(False)

        '        Dim ismhlockS As String = IIf(itm1(0).ismhlock1 = "True", "MH", Nothing)
        '        Dim issnglockS As String = IIf(itm1(0).issnglock1 = "True", "SNG", Nothing)
        '        Dim manualS As String = IIf(itm1(0).manual1 = "True", "FIXED", Nothing)
        '        Dim retval As String = CheckLockStatus(ht, ismhlockS, issnglockS, manualS)

        '        If retval Is Nothing Then
        '            isfinalisedfrom = itm(0).iscompleted
        '            isclose = itm(0).isclose
        '            If itm1.Count > 0 Then
        '                isfanalisedto = itm1(0).iscompleted
        '                isclose = itm1(0).isclose
        '            Else
        '                isroutelockstatus = True
        '            End If
        '        Else
        '            isroutelockstatus = True
        '        End If

        '        obj.Dispose()

        '        If isfinalisedfrom = True And isclose = True Then
        '            lblmessage.Text = "Run No " & itm(0).runno & " has closed. You can not transfer atm from this run"
        '        ElseIf isfanalisedto = True And isclose = True Then
        '            lblmessage.Text = "Run No " & itm1(0).runno & " has closed. You can not transfer atm to this run"
        '        ElseIf isroutelockstatus = True Then
        '            lblmessage.Text = "You cannot transfer to this route because route atm officer do not have " & retval & " lock access."
        '        Else
        '            AllTransfer()
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '        itm = Nothing
        '        itm1 = Nothing
        '    End Try

        'End If
    End Sub

    Private Function GetRouteLockStatus(ByVal Dailyrunid As String, ByVal dailyrunatmids As String) As Hashtable
        Dim sql As String = Nothing
        If dailyrunatmids = Nothing Then
            sql = "select distinct upperlocktypecode from V_DailyRunAtmLockType where dailyrunid = '" & Dailyrunid & "'"
        Else
            sql = "select distinct upperlocktypecode from V_DailyRunAtmLockType where dailyrunid = '" & Dailyrunid & "'" & " and dailyrunatmid in (" & Right(dailyrunatmids, Len(dailyrunatmids) - 1) & ")"
        End If

        Dim qry As String = Nothing
        Dim dr As SqlDataReader
        Dim al As New ArrayList
        Dim ht As New Hashtable
        dr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
        If dr.HasRows Then
            While dr.Read
                al.Add(dr("upperlocktypecode"))
            End While
        End If

        If al.Count <> 0 Then
            For i As Integer = 0 To al.Count - 1
                If al(i).ToString = "MH" Then
                    ht.Add("MH", "MH")
                ElseIf al(i).ToString = "SG" Then
                    ht.Add("SNG", "SNG")
                ElseIf al(i).ToString = "SNG" Then
                    ht.Add("SNG", "SNG")
                ElseIf al(i).ToString = "Fixed" Then
                    ht.Add("FIXED", "FIXED")
                End If

                'If al(i).ToString = "MH" Then
                '    qry = qry & " and ismhlock1=1"
                'ElseIf al(i).ToString = "SG" Then
                '    qry = qry & " and issnglock1=1"
                'ElseIf al(i).ToString = "SNG" Then
                '    qry = qry & " and issnglock1=1"
                'ElseIf al(i).ToString = "Fixed" Then
                '    qry = qry & " and manual1=1"
                'End If

            Next
        End If
        dr.Close()
        Return ht
    End Function



    Private Sub AllTransfer()
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim retval As Integer
        Dim runno As String
        For Each datalistitem In dgMagrationatm.Items

            Dim atmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmid"), HiddenField)
            Dim CB As CheckBox = DirectCast(datalistitem.FindControl("cbatm"), CheckBox)

            If CB.Checked = True Then

                runno = atmid.Value + "," + runno
                'If runno <> "" Then
                '    runno = runno + runno
                'End If
            End If
        Next
        '  Dim runno As String = GetId(Chklcustomer, 0)
        Dim runnoarry As Array
        Try
            If runno <> "" Then
                runnoarry = runno.Split(",")
                Dim i As Integer = 0
                For i = 0 To runnoarry.GetUpperBound(0)
                    obj.dailyrunid = ddlrunno.SelectedItem.Value.Split(",").GetValue(0).ToString
                    obj.dailyrunatmid = Convert.ToInt64(runnoarry(i))
                    obj.ModifiedBy = Session("UserId")
                    If (Request.QueryString("isFinalized") = 1) Then
                        retval = obj.TransferATMSTOP_RouteSheet()
                    Else
                        retval = obj.TransferATMSTOP()
                    End If


                    If retval = 1 Then
                        lblmessage.Text = "ATM/Stop transferred to run successfully"
                        Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ElseIf retval = 3 Then
                        'objcommon.UpdateLockReasignXml()
                        lblmessage.Text = "ATM/Stop transferd to run successfully"
                        Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Else
                        lblmessage.Text = "ATM/STOP can not be transferred...."
                    End If
                Next

            End If
        Catch ex As Exception
            Call TrapError(ex)
        Finally
            obj.Dispose()
            objcommon.Dispose()
        End Try
    End Sub

    Private Function GetId(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
        Dim i, j As Integer
        Dim Str As String = ""
        Dim Id As String = Nothing
        Dim Id1 As String = Nothing
        For i = 0 To CheckBoxList.Items.Count - 1
            If CheckBoxList.Items(i).Selected = True Then
                Str = Str & IIf(Str.Length > 0, ",", "") & CheckBoxList.Items(i).Value
            End If
        Next
        If Str Is Nothing Then
            If flg = 1 Then
                For j = 0 To CheckBoxList.Items.Count - 1
                    Id1 = Id1 & IIf(Id1.Length > 0, ",", "") & CheckBoxList.Items(j).Value
                Next
                If Len(Id1) <= 0 Then
                    Id = 0
                Else
                    Id = Right(Id1, Len(Id1) - 1)
                End If
            Else
                Id = 0
            End If
        Else
            Id = Str
        End If

        Return Id
    End Function

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub
    Private Function CheckLockStatus(ByVal SourceHT As Hashtable, ByVal TargetMH As String, ByVal TargetSNG As String, ByVal TargetMANUAL As String) As String
        Dim retval As String = Nothing
        If SourceHT.ContainsValue("MH") = True Then
            If SourceHT.ContainsValue(TargetMH) = False Then
                retval = "MH"
            End If
        End If

        If retval = Nothing Then
            If SourceHT.ContainsValue("SNG") = True Then
                If SourceHT.ContainsValue(TargetSNG) = False Then
                    retval = "SNG"
                End If
            End If
        End If

        If retval = Nothing Then
            If SourceHT.ContainsValue("FIXED") = True Then
                If SourceHT.ContainsValue(TargetMANUAL) = False Then
                    retval = "FIXED"
                End If
            End If
        End If
        Return retval
    End Function

    Private Function GetDailyrunAtmId() As String
        Dim i As Integer
        Dim str As String = Nothing
        'For i = 0 To Me.Chklcustomer.Items.Count - 1
        '    If Me.Chklcustomer.Items(i).Selected = True Then
        '        str = str & "," & Me.Chklcustomer.Items(i).Value
        '        str = str.Substring(1, Len(str) - 1)
        '    End If
        'Next
        Return str
    End Function
End Class
