Namespace BASS

    Partial Class HrCRM 'UserControls_HrCRM

        Inherits System.Web.UI.UserControl

        Public Class BindData
            Inherits EventArgs
        End Class

        Event BindDataAtm()


        Public checkflag As Boolean
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _atmnumber As String
        Private _sitename As String
        Private _crmoperator As String
        Private _atmoff1 As Integer
        Private _atmoff2 As Integer

        'Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        'Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")


        'LblCheck.Text = "True"

        Private _PrevDep As DateTime


        Public Property routeDep() As DateTime
            Get
                Return Convert.ToDateTime(lblRouteDp.Text)
            End Get
            Set(ByVal Value As DateTime)
                lblRouteDp.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property PrevKm() As Integer
            Get
                Return Convert.ToInt32(lblPrevKm.Text)
            End Get
            Set(ByVal Value As Integer)
                lblPrevKm.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property RouteKm() As Integer
            Get
                Return Convert.ToInt32(lblRouteKm.Text)
            End Get
            Set(ByVal Value As Integer)
                lblRouteKm.Text = Convert.ToString(Value)
            End Set
        End Property

        Public Property thisArr() As DateTime
            Get
                Return Convert.ToDateTime(lblArrive.Text)
            End Get
            Set(ByVal Value As DateTime)
                lblArrive.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property PrevDep() As DateTime
            Get
                Return Convert.ToDateTime(lblPrevDep.Text)
            End Get
            Set(ByVal Value As DateTime)
                lblPrevDep.Text = Convert.ToString(Value)
            End Set
        End Property
        Public Property cbrType() As String
            Get
                Return Me.lblcbrtype.Text
            End Get
            Set(ByVal Value As String)
                Me.lblcbrtype.Text = Value
                'If lblcbrtype.Text = "NO CBR" Then
                '    Me.ddluservice.Enabled = True
                '    'TxtSwapAmt.Enabled = True
                '    'TxtReplAmt.Enabled = True
                '    'rangid.Enabled = True
                '    'reqid.Enabled = True
                'Else
                '    Me.ddluservice.Enabled = False
                '    'If isupdate = "F" Then
                '    '    If stoptypeid <> 5 Then
                '    '        Me.ddluservice.Enabled = True
                '    '        TxtSwapAmt.Enabled = True
                '    '        TxtReplAmt.Enabled = True
                '    '        rangid.Enabled = True
                '    '        reqid.Enabled = True
                '    '    Else
                '    '        Me.ddluservice.Enabled = True
                '    '        TxtReplAmt.Enabled = False
                '    '        rangid.Enabled = False
                '    '    End If
                '    'Else
                '    '    Me.ddluservice.Enabled = False
                '    '    TxtSwapAmt.Enabled = False
                '    '    TxtReplAmt.Enabled = False
                '    '    rangid.Enabled = False
                '    '    reqid.Enabled = False
                '    'End If


                'End If
            End Set
        End Property


        Public Property Check() As String
            Get
                Return Me.LblCheck.Text
            End Get
            Set(ByVal Value As String)
                LblCheck.Text = Value
            End Set
        End Property


        Public Property isupdate() As String
            Get
                Return lblupdate.Text
            End Get
            Set(ByVal Value As String)
                lblupdate.Text = Value
            End Set
        End Property

        Public Property dailyrunatmid() As String
            Get
                Return Me.lbldratmid.Text
            End Get
            Set(ByVal Value As String)
                lbldratmid.Text = Value
            End Set
        End Property

        Public Property CRM_Operator() As String
            Get
                Return Me.lblcrmoperator.Text
            End Get
            Set(ByVal Value As String)
                Me.lblcrmoperator.Text = Value
            End Set
        End Property
        Public Property locktypeid() As String
            Get
                Return lbllocktypeid.Text
            End Get
            Set(ByVal Value As String)
                lbllocktypeid.Text = Value

                If lblupdate.Text = "T" Then
                    If locktypeid = 1 Then
                        lbltitle.Text = "You are updating CRM Information"
                    ElseIf locktypeid = 2 Then
                        lbltitle.Text = "You are updating MH Information"
                    ElseIf locktypeid = 3 Then
                        lbltitle.Text = "You are updating SNG Information"
                    Else
                        lbltitle.Text = ""
                    End If

                Else
                    If locktypeid = 1 Then
                        lbltitle.Text = "You are Adding CRM Information"
                    ElseIf locktypeid = 2 Then
                        lbltitle.Text = "You are Adding MH Information"
                    ElseIf locktypeid = 3 Then
                        lbltitle.Text = "You are Adding SNG Information"
                    Else
                        lbltitle.Text = ""
                    End If
                End If
            End Set
        End Property

        Public Property VehicleType() As String
            Get
                Return Me.lblvehicletype.Value
            End Get
            Set(ByVal Value As String)
                Me.lblvehicletype.Value = Value
                If lblvehicletype.Value = "Public Transport" Then
                    Me.txtkm.Enabled = False
                Else
                    Me.txtkm.Enabled = True
                End If
            End Set
        End Property
        Public Property stoptypeid() As Integer
            Get
                Return Me.lblstoptypeid.Text
            End Get
            Set(ByVal Value As Integer)
                lblstoptypeid.Text = Value
            End Set
        End Property
        Public Property groupid() As String
            Get
                Return Me.lblgrpid.Text
            End Get
            Set(ByVal Value As String)
                lblgrpid.Text = Value
                BindService()
                ddluservice.ClearSelection()
                If Not ddluservice.Items.FindByValue(Value) Is Nothing Then
                    ddluservice.Items.FindByValue(Value).Selected = True
                    ddluservice_SelectedIndexChanged(Nothing, Nothing)
                End If
            End Set
        End Property
        Public Property serviceid() As String
            Get
                Return Me.ddluservice.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                Me.Lblserviceid.Text = Value
                BindServiceditMode()
                ddluservice.ClearSelection()
                If Not ddluservice.Items.FindByValue(Value) Is Nothing Then
                    ddluservice.Items.FindByValue(Value).Selected = True
                    ddluservice_SelectedIndexChanged(Nothing, Nothing)
                End If
            End Set
        End Property

        Public Property sitename() As String
            Get
                Return Me.LblAtmSite.Text
            End Get
            Set(ByVal Value As String)
                Me.LblAtmSite.Text = Value
            End Set
        End Property


        Public Property atmid() As Integer
            Get
                Return Me.lblatmid.Text
            End Get
            Set(ByVal Value As Integer)
                lblatmid.Text = Value
            End Set
        End Property

        'Public Property VehicleTypeId() As Integer
        '    Get
        '        Return Me.lblvehicletypeid.Text
        '    End Get
        '    Set(ByVal Value As Integer)
        '        Me.lblvehicletypeid.Text = Value
        '    End Set
        'End Property

        Public Property Branchid() As Integer
            Get
                Return Me.LblBranchid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.LblBranchid.Text = Value
                Me.BindAtmOfficer(Me.LblBranchid.Text)
            End Set
        End Property

        Sub BindAtmOfficer(ByVal branchid As Integer)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl
            Obj.WhereClause = "where branchid=" & branchid
            Obj.OrderBy = " order by fname"

            Dim ato As ArrayList
            ato = Obj.GetEmpforMRun(True)
            ddlatmoff1.DataSource = ato
            ddlatmoff1.DataBind()
            ddlatmoff2.DataSource = ato
            ddlatmoff2.DataBind()

            Me.ddlatmoff2.Items.RemoveAt(0)
            Me.ddlatmoff2.Items.Insert(0, New ListItem("--Select--", -1))

            If Not ddlatmoff1.Items.FindByValue(atmoff1) Is Nothing Then
                ddlatmoff1.Items.FindByValue(atmoff1).Selected = True
            End If

            If Not ddlatmoff2.Items.FindByValue(atmoff2) Is Nothing Then
                ddlatmoff2.Items.FindByValue(atmoff2).Selected = True
            End If

            Obj.Dispose()
        End Sub

        Public Property atmoff1() As Integer
            Get
                Return _atmoff1
            End Get
            Set(ByVal Value As Integer)
                _atmoff1 = Value
            End Set
        End Property


        Public Property atmoff2() As Integer
            Get
                Return _atmoff2
            End Get
            Set(ByVal Value As Integer)
                _atmoff2 = Value
            End Set
        End Property


        Public Property Starttime() As String
            Get
                Return Me.txtat.Text
            End Get
            Set(ByVal Value As String)
                Me.LblStartTime.Value = Value
            End Set
        End Property

        Public Property Startdate() As String
            Get
                Return Me.LblStartDate.Value
            End Get
            Set(ByVal Value As String)
                Me.LblStartDate.Value = Value
            End Set
        End Property

        Public Property Stopdate() As String
            Get
                Return Me.LblStopDate.Value
            End Get
            Set(ByVal Value As String)
                Me.LblStopDate.Value = Value
            End Set
        End Property

        Public Property Stoptime() As String
            Get
                Return Me.LblStopTime.Value
            End Get
            Set(ByVal Value As String)
                Me.LblStopTime.Value = Value
            End Set
        End Property

        Public Property arrivaldate() As String
            Get
                Return Me.txtstartdate.Text
            End Get
            Set(ByVal Value As String)
                Me.txtstartdate.Text = Value
            End Set
        End Property

        Public Property arrivaltime() As String
            Get
                Return Me.txtat.Text
            End Get
            Set(ByVal Value As String)
                Me.txtat.Text = Value
            End Set
        End Property



        Public Property deptdate() As String
            Get
                Return Me.txtstopdate.Text
            End Get
            Set(ByVal Value As String)
                Me.txtstopdate.Text = Value
            End Set
        End Property


        Public Property depttime() As String
            Get
                Return Me.txtdepttime.Text
            End Get
            Set(ByVal Value As String)
                txtdepttime.Text = Value
                Me.LblStopTime.Value = Value
            End Set
        End Property

        Public Property atmnumber() As String
            Get
                Return Me.lblatme.Text
            End Get
            Set(ByVal Value As String)
                lblatme.Text = Value
            End Set
        End Property
        Public Property km() As String
            Get
                Return Me.txtkm.Text
            End Get
            Set(ByVal Value As String)
                txtkm.Text = Value
            End Set
        End Property
        Public Property dailyrunid() As String
            Get
                Return _dailyrunid
            End Get
            Set(ByVal Value As String)
                _dailyrunid = Value
            End Set
        End Property


        Public Property counted() As Boolean
            Get
                Return Me.cbCompleted.Checked
            End Get
            Set(ByVal Value As Boolean)
                cbCompleted.Checked = Value
            End Set
        End Property

        Public Property LibAmt() As String
            Get
                Return Me.lbldramt.Text
            End Get
            Set(ByVal Value As String)
                Me.lbldramt.Text = Value
            End Set
        End Property
        Public Property SwpAmt() As String
            Get
                Return Me.TxtSwapAmt.Text
            End Get
            Set(ByVal Value As String)
                Me.TxtSwapAmt.Text = Value
            End Set
        End Property
        Public Property RepAmt() As String
            Get
                Return Me.TxtReplAmt.Text
            End Get
            Set(ByVal Value As String)
                Me.TxtReplAmt.Text = Value
            End Set
        End Property

        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "HH:mm")
        End Function

        Function FormateTime(ByVal time As String) As String
            Dim tt(1) As String
            tt = Split(time, ":")
            If tt(1) = "" Then
                Return Now.Date & " " & tt(0) & ":00"
            Else
                Return Now.Date & " " & time
            End If

        End Function

        Sub BindServiceditMode()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            obj.WhereClause = " where servicegroupid = (select servicegroupid from v_servicetype where servicetypeid =" & Me.Lblserviceid.Text.Trim & ")"


            obj.OrderBy = " order by servicetype"
            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()

            Call SetServiceTypeParameter(Me.Lblserviceid.Text.Trim)

            'If ddluservice.SelectedValue = 5 Or ddluservice.SelectedValue = 1 Then
            '    TxtSwapAmt.Enabled = False
            '    TxtReplAmt.Enabled = False
            '    Me.rangid.Enabled = False
            'Else
            '    TxtSwapAmt.Enabled = True
            '    TxtReplAmt.Enabled = True
            'End If
        End Sub

        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            'obj.WhereClause = "where servicegroupid = (select servicegroupid from v_servicetype where servicetypeid = " & Me.lblgrpid.Text.Trim & ")"
            obj.WhereClause = "where servicegroupid = " & Me.lblgrpid.Text.Trim

            obj.OrderBy = " order by servicetype"
            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()

            If ddluservice.SelectedValue = 5 Then
                TxtSwapAmt.Enabled = False
                TxtReplAmt.Enabled = False
                rangid.Enabled = False
            Else
                If stoptypeid <> 5 Then
                    TxtSwapAmt.Enabled = True
                    TxtReplAmt.Enabled = True
                    rangid.Enabled = True
                Else
                    TxtReplAmt.Enabled = False
                    rangid.Enabled = False
                End If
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
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error pages
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError
        Private Sub SetServiceTypeParameter(ByVal servicetypeid As Integer)
            Dim objcoll As BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype

            obj.WhereClause = "where servicetypeid = " & servicetypeid & ""
            objcoll = obj.Getservicetype(True)
            If objcoll(1).iscbrrequired = True Then

                If (objcoll(1).isamtrequired = True And objcoll(1).iscbrrequired = True) Then
                    If objcoll(1).CRM_Operator = "+" Then
                        reqid.Enabled = False
                        rangid.Enabled = False
                        Me.TxtReplAmt.Enabled = False
                        Me.TxtSwapAmt.Enabled = True
                    ElseIf objcoll(1).CRM_Operator = "-" Then
                        reqid.Enabled = True
                        rangid.Enabled = True
                        Me.TxtSwapAmt.Enabled = False
                        Me.TxtReplAmt.Enabled = True
                    Else
                        reqid.Enabled = True
                        rangid.Enabled = True
                        Me.TxtSwapAmt.Enabled = True
                        Me.TxtReplAmt.Enabled = True
                    End If
                    If lblcbrtype.Text = "NO CBR" Then
                        Me.ddluservice.Enabled = True
                        'TxtSwapAmt.Enabled = True
                        'TxtReplAmt.Enabled = True
                        'rangid.Enabled = True
                        'reqid.Enabled = True
                    Else
                        If isupdate = "F" Then
                            If stoptypeid <> 5 Then
                                Me.ddluservice.Enabled = True
                                'TxtSwapAmt.Enabled = True
                                'TxtReplAmt.Enabled = True
                                'rangid.Enabled = True
                                'reqid.Enabled = True
                            Else
                                Me.ddluservice.Enabled = True
                                'TxtReplAmt.Enabled = False
                                'rangid.Enabled = False
                            End If


                        Else
                            Me.ddluservice.Enabled = False
                            'TxtSwapAmt.Enabled = False
                            'TxtReplAmt.Enabled = False
                            'rangid.Enabled = False
                            'reqid.Enabled = False
                        End If
                    End If

            ElseIf (objcoll(1).isamtrequired = False And objcoll(1).iscbrrequired = True) Then
                reqid.Enabled = False
                rangid.Enabled = False
                Me.TxtReplAmt.Enabled = False
                Me.TxtSwapAmt.Enabled = False
                If lblcbrtype.Text = "NO CBR" Then
                    'TxtSwapAmt.Text = 0
                    'TxtReplAmt.Text = 0
                    Me.ddluservice.Enabled = True
                    'TxtSwapAmt.Enabled = False
                    'TxtReplAmt.Enabled = False
                    'rangid.Enabled = False
                    'reqid.Enabled = False
                Else
                    Me.ddluservice.Enabled = False
                        If isupdate = "F" Then
                            Me.ddluservice.Enabled = True
                        Else
                            Me.ddluservice.Enabled = False
                        End If
                    'TxtSwapAmt.Text = 0
                    'TxtReplAmt.Text = 0
                    'TxtSwapAmt.Enabled = False
                    'TxtReplAmt.Enabled = False
                    'rangid.Enabled = False
                    'reqid.Enabled = False
                End If

            Else
                TxtSwapAmt.Enabled = False
                TxtReplAmt.Enabled = False
                rangid.Enabled = False
                reqid.Enabled = False
                TxtSwapAmt.Text = 0
                TxtReplAmt.Text = 0
            End If
            ElseIf objcoll(1).iscbrrequired = False Then
                Me.TxtSwapAmt.Enabled = False
                Me.TxtReplAmt.Enabled = False
            End If
            objcoll.Clear()
        End Sub


        Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
            'Dim objcoll As BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            'Dim obj As New BrinksArya.BusinessLogicLayer.servicetype

            'obj.WhereClause = "where servicetypeid = " & ddluservice.SelectedValue & ""
            'objcoll = obj.Getservicetype(True)
            'If (objcoll(1).[operator] = False And objcoll(1).isamtrequired = True) Then
            '    TxtSwapAmt.Enabled = True
            '    TxtReplAmt.Enabled = True
            '    rangid.Enabled = True
            '    reqid.Enabled = True
            'Else
            '    TxtSwapAmt.Enabled = True
            '    TxtReplAmt.Enabled = False
            '    rangid.Enabled = False
            '    reqid.Enabled = False
            'End If
            'objcoll.Clear()
            Call SetServiceTypeParameter(ddluservice.SelectedValue)
        End Sub

        Public Property startkm() As String
            Get
                Return Me.HdStartKM.Value
            End Get
            Set(ByVal Value As String)
                Me.HdStartKM.Value = Value
                If lblvehicletype.Value = "Public Transport" Then
                    Me.txtkm.Enabled = False
                Else
                    Me.txtkm.Enabled = True
                End If
            End Set
        End Property

        Public Property stopkm() As Integer
            Get
                Return Me.HdStopKM.Value
            End Get
            Set(ByVal Value As Integer)
                Me.HdStopKM.Value = Value
            End Set
        End Property



        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                ValidateValue()
            End If
            lblmesg.Text = ""
        End Sub

        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            TxtSwapAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            TxtReplAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            lbldramt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateForm();")
            Me.ddluservice.Attributes.Add("onchange", "myDropDownOnchange();")
        End Sub

        Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            SubmitValue()
        End Sub

        Private Sub SubmitValue()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim result As Integer

            Try
                If Page.IsValid = True Then

                    'obj.dailyrunatmid = Me.LibAmt
                    obj.atmid = Me.lblatmid.Text
                    obj.dailyrunatmid = lbldratmid.Text

                    obj.dailyrunid = Request.QueryString("id")
                    obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                    obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                    obj.atmofficer1id = Me.ddlatmoff1.SelectedValue

                    obj.repelAmt = TxtReplAmt.Text

                    obj.swapAmt = TxtSwapAmt.Text
                    obj.LiablityAmt = lbldramt.Text
                    obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim
                    obj.counted = Me.cbCompleted.Checked

                    obj.ModifiedBy = Session("UserId")
                    obj.AddedBy = Session("UserId")

                    'If isupdate = "T" Then
                    Dim res As Integer

                    If Me.lblvehicletype.Value = "Public Transport" Then
                        obj.km = 0
                    Else
                        obj.km = txtkm.Text
                    End If

                    If Me.lblupdate.Text = "F" Then '' INSERT 
                        'res = obj.CheckValidKmTime()
                        res = obj.CheckValidKmTimeforservice()
                    Else
                        'res = obj.CheckValidKmTimeforservice()
                        res = obj.CheckValidKmTimeforservice()
                        'res = obj.CheckValidKmTime()
                    End If
                    If isValidatePrevKM(obj.arrivaltime, obj.km) Then
                        'Dim minDiff As Integer
                        'If lblIsNotFirst.Text = "FALSE" Then
                        '    minDiff = DateDiff(DateInterval.Minute, routeDep, Convert.ToDateTime(obj.arrivaltime))
                        '    If minDiff > 0 Then
                        '        If ((obj.km - Convert.ToInt32(lblRouteKm.Text)) / minDiff) > Convert.ToInt32(lblDefKm.Text) Then
                        '            Dim jscript As String
                        '            jscript = "<script language=JavaScript>alert('You have travelled " & (obj.km - Convert.ToInt32(lblRouteKm.Text)) & " km in " & minDiff & " minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                        '            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        '            lblmesg.Text = "Please contact your administrator."
                        '            Exit Sub
                        '        End If
                        '    ElseIf minDiff = 0 Then
                        '        Dim jscript As String
                        '        jscript = "<script language=JavaScript>alert('Last departure time and current arrival time can not be same.')</script>"
                        '        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        '        lblmesg.Text = "Please contact your administrator."
                        '    End If
                        'ElseIf lblIsNotFirst.Text = "TRUE" Then
                        '    minDiff = DateDiff(DateInterval.Minute, PrevDep, Convert.ToDateTime(obj.arrivaltime))
                        '    If minDiff > 0 Then
                        '        If ((obj.km - Convert.ToInt32(lblPrevKm.Text)) / minDiff) > Convert.ToInt32(lblDefKm.Text) Then
                        '            Dim jscript As String
                        '            jscript = "<script language=JavaScript>alert('You have travelled " & (obj.km - Convert.ToInt32(lblPrevKm.Text)) & " km in " & minDiff & " minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                        '            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        '            lblmesg.Text = "Please contact your administrator."
                        '            Exit Sub
                        '        End If
                        '    ElseIf minDiff = 0 Then
                        '        Dim jscript As String
                        '        jscript = "<script language=JavaScript>alert('Last departure time and current arrival time can not be same.')</script>"
                        '        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        '        lblmesg.Text = "Please contact your administrator."
                        '    End If
                        'End If

                        If res = 0 Then
                            '''''''''''''''''''''''''''''
                            If Me.lblupdate.Text = "F" Then

                                Dim check_data_entry As Integer = obj.Check_Atm_Entry()

                                If check_data_entry = 0 Or LblCheck.Text = "False" Then
                                    result = obj.InsertAd_HocATM()
                                Else
                                    Me.lblmesg.Text = "<b><i><font color=red size=2>Atm Already Exists. Press Submit button to save.</font></i></b>"
                                    RaiseEvent BindDataAtm()
                                    LblCheck.Text = "False"
                                End If

                            ElseIf Me.lblupdate.Text = "T" Then
                                result = obj.UpdateAd_HocATM()
                            End If

                            If result > 0 Or (result = 0 And lblupdate.Text = "T") Then
                                Me.lblmesg.Text = REC_ADDED
                                RaiseEvent BindDataAtm()
                                If Request.QueryString("isch") = 1 Then
                                    Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                End If
                            ElseIf result = 0 Then
                                Me.lblmesg.Text = "<b><i><font color=red size=2>Atm Record Already Exists. Press Submit button to save.</font></i></b>"
                            ElseIf result = -3 Then
                                Me.lblmesg.Text = REC_EXISTS_TIME
                            ElseIf result = -1 Then
                                Me.lblmesg.Text = REC_EXISTS
                            ElseIf result = -4 Then
                                Dim name As String
                                name = GetAtmStatus(lblatmid.Text, Request.QueryString("id"))
                                Me.lblmesg.Text = "Atm " & lblatme.Text & "is allready added in Route By " & name & "still do you want to add ?"
                                Me.lblmesg.ForeColor = Color.Red
                            Else
                                Me.lblmesg.Text = CONTACT_ADMIN
                            End If

                        ElseIf res = 1 Then
                            ' Check Through Dailyrun Table
                            Dim jscript As String
                            jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        Else
                            ' Check Through Atm Table
                            Dim jscript As String
                            jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then prevoiush or earlier data entry date and time and Km')<" & "/" & "script>"
                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                            Exit Sub
                        End If
                    End If
                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
                objc.Dispose()
            End Try
        End Sub

        Private Function isValidatePrevKM(arrivaltime As Date, km As Integer) As Boolean
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim ds As New DataSet
            Dim prevdepttime As Date
            Dim prevkm As Integer
            Dim configKM As Integer
            Dim retflag As Boolean = True

            configKM = obj.GetKmConfig()

            obj.dailyrunatmid = lbldratmid.Text
            obj.dailyrunid = Request.QueryString("id")
            obj.arrivaltime = arrivaltime
            ds = obj.GetPrevKmReading()
            prevdepttime = Convert.ToDateTime(ds.Tables(0).Rows(0).Item("departuretime").ToString())
            prevkm = Convert.ToInt64(ds.Tables(0).Rows(0).Item("km").ToString())

            Dim minDiff As Integer
            minDiff = DateDiff(DateInterval.Minute, prevdepttime, Convert.ToDateTime(arrivaltime))
            If (km - prevkm) >= 0 Then
                If ((km - prevkm) / minDiff) > Convert.ToInt32(configKM) Then
                    obj.Dispose()
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('You have travelled " & (km - Convert.ToInt32(prevkm)) & " km in " & minDiff & " minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    retflag = False
                End If
            Else
                obj.Dispose()
                Dim jscript As String
                jscript = "<script language=JavaScript>alert('Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                retflag = False
            End If
            Return retflag
        End Function


        Private Function GetAtmStatus(ByVal atmid As Integer, ByVal dailyrunid As String) As String
            Dim qry As String
            qry = "select fname from v_user where userid = (select addedby  from t_dailyrunatm where statusid = 17  and atmid = " & atmid & " and dailyrunid = '" & dailyrunid & "')"
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 17  and atmid = " & atmid & " and dailyrunid = '" & dailyrunid & "')")
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, qry)
        End Function


        ' CHECK FOR STOP DETAIL ENTRY----------------------START---------------------------------
        Public Sub GetStopEntryDetails(_IsEDit As Integer)
            Dim _obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim dsAtm As DataSet
            lblDefKm.Text = _obj.GetKmConfig()
            _obj.dailyrunid = Request.QueryString("id")
            _obj.dailyrunatmid = lbldratmid.Text
            _obj.IsUpdate = _IsEDit
            dsAtm = _obj.CheckForStopEntryDetails()
            If dsAtm IsNot Nothing Then
                If dsAtm.Tables(0) IsNot Nothing Then
                    If dsAtm.Tables(0).Rows.Count > 0 Then

                        lblIsNotFirst.Text = "TRUE"
                        lblPrevKm.Text = dsAtm.Tables(0).Rows(0).Item("km").ToString()
                        '_PrevArr = dsAtm.Tables(0).Rows(0).Item("arrivaltime").ToString()
                        lblPrevDep.Text = dsAtm.Tables(0).Rows(0).Item("departuretime").ToString()
                    Else

                        lblIsNotFirst.Text = "FALSE"
                        lblPrevKm.Text = ""
                        lblPrevDep.Text = ""
                    End If
                End If
            End If
        End Sub
        ' CHECK FOR STOP DETAIL ENTRY-----------------------END----------------------------------


    End Class
End Namespace