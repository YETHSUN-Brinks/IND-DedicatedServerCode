Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System
Imports System.Configuration
Imports System.Collections

Namespace BASS
    Partial Class Run_DR_AtmTransfer
        Inherits System.Web.UI.Page
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Try
                If Not Page.IsPostBack = True Then
                    'Dim did, daid As String
                    'did = Request.QueryString("did")
                    'daid = Request.QueryString("daid")
                    lbltitle.Text = "Current Route Information"
                    bindvalues()
                    bindDrAtm(Request.QueryString("did"))
                    lbsubmit.Attributes.Add("onclick", "return CheckATM('Chklcustomer','Please Select atleast one ATM/Stop');")
                    'Me.ddlrunno.Attributes.Add("onchange", "return CheckLockStatus(" & Me.ddlrunno.ClientID & "," & Me.hdnismhlock.ClientID & "," & Me.hdnissnglock.ClientID & "," & Me.hdnmanual.ClientID & ");")
                    'Me.ddlrunno.Attributes.Add("onchange", "return ValidFunc();")
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Public Sub bindvalues()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New DailyRunColloection
            obj.WhereClause = " where dailyrunid='" & Request.QueryString("did") & "'"
            itm = obj.GetDailyRun(False)
            If itm.Count > 0 Then
                If itm(0).isclose = 0 Then
                    pnl.Visible = True
                    lblrtclose.Visible = False
                    lblrno.Text = itm(0).runno
                    lblbranch.Text = itm(0).branchname
                    lblrdate.Text = itm(0).rundate
                    lbloff1.Text = itm(0).fname & " " & itm(0).lname
                    lbloff2.Text = itm(0).atmoff2fname & " " & itm(0).atmoff2lname
                    Call GetRouteLockType(Request.QueryString("did"))
                    bindrun(itm(0).branchid, itm(0).rundate)
                Else
                    pnl.Visible = False
                    lblrtclose.Visible = True
                    lblrtclose.Text = "Routesheet for this run has closed"
                End If
            End If
            obj.Dispose()
            itm = Nothing
        End Sub

        Private Function GetRouteLockType(ByVal Dailyrunid As String) As String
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
            Me.hdnismhlock.Value = 0
            Me.hdnissnglock.Value = 0
            Me.hdnissnglock.Value = 0
            Me.hdnmanual.Value = 0
            If al.Count <> 0 Then
                For i As Integer = 0 To al.Count - 1
                    If al(i).ToString = "MH" Then
                        Me.hdnismhlock.Value = 1
                    ElseIf al(i).ToString = "SG" Then
                        Me.hdnissnglock.Value = 1
                    ElseIf al(i).ToString = "SNG" Then
                        Me.hdnissnglock.Value = 1
                    ElseIf al(i).ToString = "Fixed" Then
                        Me.hdnmanual.Value = 1
                    End If
                Next
            End If

            dr.Close()
            Return qry
        End Function
        Public Sub bindDrAtm(ByVal drrunid As String)
            Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.DailyRunList
            Try
                If Request.QueryString("flg1") = 1 Then
                    objdr.WhereClause = " where  dailyrunid='" & drrunid & "'"
                Else
                    objdr.WhereClause = " where  dailyrunid='" & drrunid & "' and isclose = 0 and iscompleted = 1 and statusid = 16"
                End If

                objdr.OrderBy = " order by atmnumber "
                Chklcustomer.DataSource = objdr.GetDailyRunAtmNotFinalised
                Chklcustomer.DataBind()
                If Request.QueryString("flg") = 2 Then
                    Chklcustomer.Items.FindByValue(Request.QueryString("daid")).Selected = True
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objdr.Dispose()
            End Try
        End Sub
        Public Sub bindrun(ByVal branchid As Integer, ByVal rundate As String)
            Dim objrslist As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Request.QueryString("flg1") = 1 Then
                objrslist.WhereClause = " where branchid =" & branchid & " and rundate='" & rundate & "' and dailyrunid <> '" & Request.QueryString("did") & "' and iscompleted = 0 and isclose=0"
            Else
                objrslist.WhereClause = " where branchid =" & branchid & " and rundate='" & rundate & "' and dailyrunid <> '" & Request.QueryString("did") & "' and iscompleted = 1 and isclose=0"
            End If
            objrslist.OrderBy = " Order by runno"
            ddlrunno.DataSource = objrslist.GetRun(True)
            ddlrunno.DataBind()
            objrslist.Dispose()
            objcommon.Dispose()
        End Sub
        Public Sub bindvaluesonrun(ByVal did As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New DailyRunColloection
            Try
                clear()
                Dim str As Array = did.Split(",")

                obj.WhereClause = " where dailyrunid='" & str(0).ToString & "'"
                itm = obj.GetDailyRun(False)
                If itm.Count > 0 Then
                    lbldivrun.Text = itm(0).runno
                    lbldivbranch.Text = itm(0).branchname
                    lbldivrundate.Text = itm(0).rundate
                    lbldivatm1.Text = itm(0).fname & " " & itm(0).lname
                    lbldivatm2.Text = itm(0).atmoff2fname & " " & itm(0).atmoff2lname
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                itm = Nothing
            End Try
        End Sub

        Public Sub clear()
            lbldivrun.Text = ""
            lbldivbranch.Text = ""
            lbldivrundate.Text = ""
            lbldivatm1.Text = ""
            lbldivatm2.Text = ""
        End Sub
        Protected Sub ddlrunno_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlrunno.SelectedIndexChanged
            bindvaluesonrun(ddlrunno.SelectedItem.Value)
        End Sub
        'Private Sub Transfer()
        '    Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        '    Dim retval As Integer
        '    Try
        '        obj.dailyrunid = ddlrunno.SelectedItem.Value
        '        obj.dailyrunatmid = Chklcustomer.SelectedItem.Value
        '        obj.ModifiedBy = Session("UserId")
        '        retval = obj.TransferATMSTOP()
        '        If retval = 1 Then
        '            lblmessage.Text = "ATM/Stop transferd to run successfully"
        '            Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
        '            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '        Else
        '            lblmessage.Text = "ATM/Stop Can not Transfered to run"
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '    End Try
        'End Sub
        Private Sub AllTransfer()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim retval As Integer
            Dim runno As String = GetId(Chklcustomer, 0)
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
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Function GetDailyrunAtmId() As String
            Dim i As Integer
            Dim str As String = Nothing

            For i = 0 To Me.Chklcustomer.Items.Count - 1
                If Me.Chklcustomer.Items(i).Selected = True Then
                    If str Is Nothing Then
                        str = "," & Me.Chklcustomer.Items(i).Value
                    Else
                        str = str & "," & Me.Chklcustomer.Items(i).Value
                    End If
                    'str = str.Substring(1, Len(str) - 1)
                End If
            Next
            Return str
        End Function
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            If Request.QueryString("flg1") = 1 Then
                Dim obj, obj1 As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
                Dim itm, itm1 As New DailyRunColloection
                Dim str As String = Nothing
                Dim ht As New Hashtable
                Dim isfinalisedfrom, isfanalisedto, isroutelockstatus As Boolean
                Try
                    ht = GetRouteLockStatus(Request.QueryString("did"), GetDailyrunAtmId())
                    obj.WhereClause = " where dailyrunid='" & Request.QueryString("did") & "'"
                    obj1.WhereClause = " where dailyrunid='" & ddlrunno.SelectedItem.Value.Split(",").GetValue(0).ToString & "'"

                    itm = obj.GetDailyRun(False)
                    itm1 = obj1.GetDailyRun(False)

                    Dim ismhlockS As String = IIf(itm1(0).ismhlock1 = "True", "MH", Nothing)
                    Dim issnglockS As String = IIf(itm1(0).issnglock1 = "True", "SNG", Nothing)
                    Dim manualS As String = IIf(itm1(0).manual1 = "True", "FIXED", Nothing)
                    Dim retval As String = CheckLockStatus(ht, ismhlockS, issnglockS, manualS)


                    If retval Is Nothing Then
                        isfinalisedfrom = itm(0).iscompleted
                        isfanalisedto = itm1(0).iscompleted
                        If itm1.Count = 0 Then
                            isroutelockstatus = True
                        End If
                    Else
                        isroutelockstatus = True
                    End If
                    obj.Dispose()

                    If isfinalisedfrom = True Then
                        lblmessage.Text = "Run No " & itm(0).runno & " is finalized. You can not transfer atm from this run. You can transfer ATM from this run from Route sheet data entry screen"
                    ElseIf isfanalisedto = True Then
                        lblmessage.Text = "Run No " & itm1(0).runno & " is finalized. You can not transfer atm to this run. You can transfer ATM to this run from Route sheet data entry screen"
                    ElseIf isroutelockstatus = True Then
                        lblmessage.Text = "You cannot transfer to this route because route atm officer do not have " & retval & " lock access."
                    Else
                        AllTransfer()
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    obj.Dispose()
                    itm = Nothing
                    itm1 = Nothing
                End Try
            ElseIf Request.QueryString("flg1") = 2 Then
                Dim obj, obj1 As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
                Dim itm, itm1 As New DailyRunColloection
                Dim isfinalisedfrom, isfanalisedto, isclose, isroutelockstatus As Boolean
                Dim ht As New Hashtable
                Try
                    ht = GetRouteLockStatus(Request.QueryString("did"), GetDailyrunAtmId())
                    obj.WhereClause = " where dailyrunid='" & Request.QueryString("did") & "'"
                    obj1.WhereClause = " where dailyrunid='" & ddlrunno.SelectedItem.Value.Split(",").GetValue(0).ToString & "'"
                    itm = obj.GetDailyRun(False)
                    itm1 = obj1.GetDailyRun(False)

                    Dim ismhlockS As String = IIf(itm1(0).ismhlock1 = "True", "MH", Nothing)
                    Dim issnglockS As String = IIf(itm1(0).issnglock1 = "True", "SNG", Nothing)
                    Dim manualS As String = IIf(itm1(0).manual1 = "True", "FIXED", Nothing)
                    Dim retval As String = CheckLockStatus(ht, ismhlockS, issnglockS, manualS)

                    If retval Is Nothing Then
                        isfinalisedfrom = itm(0).iscompleted
                        isclose = itm(0).isclose
                        If itm1.Count > 0 Then
                            isfanalisedto = itm1(0).iscompleted
                            isclose = itm1(0).isclose
                        Else
                            isroutelockstatus = True
                        End If
                    Else
                        isroutelockstatus = True
                    End If

                    obj.Dispose()

                    If isfinalisedfrom = True And isclose = True Then
                        lblmessage.Text = "Run No " & itm(0).runno & " has closed. You can not transfer atm from this run"
                    ElseIf isfanalisedto = True And isclose = True Then
                        lblmessage.Text = "Run No " & itm1(0).runno & " has closed. You can not transfer atm to this run"
                    ElseIf isroutelockstatus = True Then
                        lblmessage.Text = "You cannot transfer to this route because route atm officer do not have " & retval & " lock access."
                    Else
                        AllTransfer()
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    obj.Dispose()
                    itm = Nothing
                    itm1 = Nothing
                End Try

            End If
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
    End Class
End Namespace
