Namespace BASS
    Public Class atmCRM
        Inherits System.Web.UI.UserControl
        Public Class BindData
            Inherits EventArgs
        End Class
        Event BindDataAtm()
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _arrivaltime As String
        Private _atmnumber As String
        Private _atmofficer1name As String
        Private _val As Boolean
        Private _iscbrrequired As Boolean
        Private _iscbrreq As Boolean
        Private _billtocustomer As String
        Private _crmoperator As String
        Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")

         Private _PrevDep As DateTime
        'Private _IsNotFirst As Boolean = False


        'Public Property IsNotFirst() As Boolean
        '    Get
        '        Return Convert.ToInt32(lblF.Text)
        '    End Get
        '    Set(ByVal Value As Integer)
        '        lblPrevKm.Text = Convert.ToString(Value)
        '    End Set
        'End Property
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
        Public Property StoptypeID() As Integer
            Get
                Return Me.lblstoptypeid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblstoptypeid.Text = Value
            End Set
        End Property
        Public Property iscbrrequired() As String
            Get
                Return Me.lbliscbrreq.Text
            End Get
            Set(ByVal Value As String)
                Me.lbliscbrreq.Text = Value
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
        Public Property isAmtRequired() As String
            Get
                Return Me.lblisamtrequired.Text
            End Get
            Set(ByVal Value As String)
                Me.lblisamtrequired.Text = Value
            End Set
        End Property

        Public Property billtocustomer() As String
            Get
                Return Me.txtbilltocust.Text
            End Get
            Set(ByVal Value As String)
                Me.txtbilltocust.Text = Value
            End Set
        End Property
        Public Property VehicleTypeId() As Integer
            Get
                Return Me.lblvehicletypeid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblvehicletypeid.Text = Value
            End Set
        End Property

        Public Property dramt() As String
            Get
                Return Me.lbldramt.Text
            End Get
            Set(ByVal Value As String)
                lbldramt.Text = Value
            End Set
        End Property
        Public Property groupid() As String
            Get
                Return Me.lblgrpid.Text
            End Get
            Set(ByVal Value As String)
                lblgrpid.Text = Value
            End Set
        End Property

        Public Property closeseal() As String
            Get
                Return Me.txtcloseseal.Text
            End Get
            Set(ByVal Value As String)
                txtcloseseal.Text = Value
            End Set
        End Property
        Public Property auditcount() As String
            Get
                Return Me.txtac.Text
            End Get
            Set(ByVal Value As String)
                txtac.Text = Value
            End Set
        End Property


        Public Property serviceid() As String
            Get
                Return Me.ddluservice.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                BindService()
                ddluservice.ClearSelection()
                If Not ddluservice.Items.FindByValue(Value) Is Nothing Then
                    ddluservice.Items.FindByValue(Value).Selected = True
                End If
                If Me.lblstoptypeid.Text = "6" Then
                    If cbrType = "NORMAL CBR" Or cbrType = "BLANK CBR" Then
                        Me.ddluservice.Enabled = False
                        Me.TxtReplAmt.Enabled = False
                        Me.TxtSwapAmt.Enabled = False
                    Else
                        'If Me.lblisamtrequired.Text = "False" Then
                        Me.ddluservice.Enabled = True
                        'Me.TxtReplAmt.Enabled = False
                        'Me.TxtSwapAmt.Enabled = False
                        'Else
                        'Me.ddluservice.Enabled = True
                        'Me.TxtReplAmt.Enabled = True
                        'Me.TxtSwapAmt.Enabled = True
                        'End If

                    End If
                Else
                    TxtSwapAmt.Enabled = True
                    TxtReplAmt.Enabled = True
                    End If
            End Set
        End Property
        Public Property oprresult() As String
            Get
                Return ddloprresult.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                ddloprresult.ClearSelection()
                If Not ddloprresult.Items.FindByValue(Value) Is Nothing Then
                    ddloprresult.Items.FindByValue(Value).Selected = True
                    If Me.lblstoptypeid.Text = "6" Then
                        If cbrType = "NORMAL CBR" Or cbrType = "BLANK CBR" Then
                            Me.ddluservice.Enabled = False
                            Me.TxtReplAmt.Enabled = False
                            Me.TxtSwapAmt.Enabled = False
                        Else
                            'If Me.lblisamtrequired.Text = "False" Then
                            Me.ddluservice.Enabled = True
                            'Me.TxtReplAmt.Enabled = False
                            'Me.TxtSwapAmt.Enabled = False
                            'Else
                            'Me.ddluservice.Enabled = True
                            ' Me.TxtReplAmt.Enabled = True
                            ' Me.TxtSwapAmt.Enabled = True
                            'End If
                        End If
                    'If ddluservice.SelectedValue = 5 Then
                    '    TxtSwapAmt.Enabled = False
                    '    TxtReplAmt.Enabled = False
                    'Else
                    '    TxtSwapAmt.Enabled = True
                    '    TxtReplAmt.Enabled = True
                    'End If
                Else
                    TxtSwapAmt.Enabled = True
                    TxtReplAmt.Enabled = True
                End If

                End If
            End Set
        End Property
        Public Property atmofficer1name() As String
            Get
                Return Me.lblatmoff1.Text
            End Get
            Set(ByVal Value As String)
                lblatmoff1.Text = Value
            End Set
        End Property

        Public Property dailyrunatmid() As String
            Get
                Return Me.lbldratmid.Text
            End Get
            Set(ByVal Value As String)
                lbldratmid.Text = Value
                CheckLocktype(Value) ' shakti 29.09.2017
                If VehicleTypeId = PublicTransport Then
                    Me.txtkm.Enabled = False
                Else
                    Me.txtkm.Enabled = True
                End If
            End Set
        End Property
      


        Public Property cbrType() As String
            Get
                Return Me.lblcbrtype.Text
            End Get
            Set(ByVal Value As String)
                Me.lblcbrtype.Text = Value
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
        Public Property arrivaldate() As String
            Get
                Return Me.txtstartdate.Text
            End Get
            Set(ByVal Value As String)
                Me.txtstartdate.Text = Value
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
        Public Property atmnumber() As String
            Get
                Return Me.lblatme.Text
            End Get
            Set(ByVal Value As String)
                lblatme.Text = Value
            End Set
        End Property
        Public Property dt() As String
            Get
                Return Me.txtdepttime.Text
            End Get
            Set(ByVal Value As String)
                txtdepttime.Text = Value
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
        Public Property routesheetid() As String
            Get
                Return lblrsid.Text
            End Get
            Set(ByVal Value As String)
                lblrsid.Text = Value
            End Set
        End Property

        Public Property service() As String
            Get
                Return lbltitle.Text
            End Get
            Set(ByVal Value As String)
                lbltitle.Text = Value
            End Set
        End Property

        Public Property isupdate() As String
            Get
                Return lblupdate.Text
            End Get
            Set(ByVal Value As String)
                lblupdate.Text = Value
                lbltitle.Text = ""
                If isupdate = "T" Then
                    If lbllocktypeid.Text = 3 Then
                        lbltitle.Text = "You are updating CRM Atm Information"
                    Else
                        'lbltitle.Text = "You are updating Fixed Atm Information"
                        lbltitle.Text = "You are updating CRM Atm Information"
                    End If
                Else
                    If lbllocktypeid.Text = 3 Then
                        lbltitle.Text = "You are adding CRM Atm Information"
                    Else
                        'lbltitle.Text = "You are adding Fixed Atm Information"
                        lbltitle.Text = "You are adding CRM Atm Information"
                    End If
                End If
            End Set
        End Property
        Public Property locktypeid() As String
            Get
                Return lbllocktypeid.Text
            End Get
            Set(ByVal Value As String)
                lbllocktypeid.Text = Value
                If Value = 3 Then ' SNG LOCK
                    Me.lbloprresult.Visible = True
                    Me.ddloprresult.Visible = True
                    Me.Trcloseseal.Visible = False
                    Me.TrAuditCount.Visible = False

                ElseIf Value = 2 Then ' MH LOCK

                    Me.Trcloseseal.Visible = True
                    Me.TrAuditCount.Visible = True
                    Me.lbloprresult.Visible = False
                    Me.ddloprresult.Visible = False

                ElseIf Value = 1 Then 'FIXED LOCK

                    Me.lbloprresult.Visible = False
                    Me.ddloprresult.Visible = False
                    Me.Trcloseseal.Visible = False
                    Me.TrAuditCount.Visible = False

                End If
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

        '' Changes Made By Santosh R Dube (Start)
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
        '' Changes Made sBy Santosh R Dube (End)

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
            If Not Page.IsPostBack Then

                ValidateValue()



            End If
            lblmesg.Text = ""
        End Sub

        Sub CheckLocktype(ByVal dratmid As Integer)

            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oi As Integer


            o.dailyrunatmid = dratmid
            oi = o.IslockOpen
            If oi = 1 Then 'Lock Not Open

              
                txtcloseseal.Visible = False
                txtac.Visible = False

                lblcloseseal.Visible = True
                lblac.Visible = True
                lblcloseseal.Text = "N/A Lock Not Open"
                lblac.Text = "N/A Lock Not Open"


                Me.regexpac.Enabled = False
                Me.regexpcloseseal.Enabled = False
                Me.regexpcloseseal2.Enabled = False
                lockopen.Value = 0


            ElseIf oi = 2 Then  ' Lock Open

                

                Me.txtkm.Enabled = True
                txtcloseseal.Visible = True


                txtac.Visible = True
                txtcloseseal.Enabled = True


                txtac.Enabled = True
                lblcloseseal.Visible = False
                lblac.Visible = False

                Me.regexpac.Enabled = True
                Me.regexpcloseseal.Enabled = True
                Me.regexpcloseseal2.Enabled = True

                reqfcloseseal.Enabled = False
                reqfac.Enabled = False
                lockopen.Value = 1


                Dim ds As DataSet
                Dim lockgenration As String
                o.dailyrunatmid = dratmid
                ds = o.GetLockGenration()
                If ds.Tables(0).Rows.Count > 0 Then

                    lockgenration = ds.Tables(0).Rows(0)("Genration").ToString()


                    If lockgenration = "1" Then
                        txtcloseseal.MaxLength = "2"
                        regexpcloseseal.Visible = True
                        regexpcloseseal2.Visible = False

                    ElseIf lockgenration = "2" Then
                        txtcloseseal.MaxLength = "4"
                        regexpcloseseal2.Visible = True
                        regexpcloseseal.Visible = False

                    End If


                End If


            Else  ' Lock Closed

                txtcloseseal.Enabled = False
                txtac.Enabled = False
                lblcloseseal.Visible = True
                lblac.Visible = True
                lblcloseseal.Text = "N/A Lock Closed"
                lblac.Text = "N/A Lock Closed"

                Me.regexpac.Enabled = False
                Me.regexpcloseseal.Enabled = False
                Me.regexpcloseseal2.Enabled = False
                lockopen.Value = 0




            End If


        End Sub

        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "HH:mm")
        End Function
        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            TxtSwapAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            TxtReplAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            lbldramt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateFormSNG();")
            Me.ddluservice.Attributes.Add("onchange", "myDropDownOnchange();")
        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common

            Dim repl As String
            repl = TxtReplAmt.Text
            If repl = "" Then repl = 0
            Dim result As Integer
            Try
                If Page.IsValid = True Then

                    Getvalidsubmit()
                    'If (_val = False) Or (_val = True And repl > 0) Then
                    'If isAcceptZeroReplAmount(_val, cbrType, repl) = True Then

                    obj.dailyrunatmid = lbldratmid.Text
                    obj.dailyrunid = Request.QueryString("id")
                    obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                    obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                    obj.closeseal = txtcloseseal.Text
                    obj.auditcount = txtac.Text
                    'obj.closeseal = "0" txtcloseseal
                    'obj.auditcount = "0" txtac
                    obj.swapAmt = TxtSwapAmt.Text
                    obj.repelAmt = TxtReplAmt.Text
                    obj.LiablityAmt = IIf(lbldramt.Text = "", 0, lbldramt.Text)
                    obj.VehicleTypeId = VehicleTypeId

                    If VehicleTypeId = PublicTransport Then
                        obj.km = 0
                    Else
                        obj.km = txtkm.Text
                    End If

                    obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim
                    obj.counted = Me.cbCompleted.Checked
                    obj.comodityid = 0
                    obj.routesheetid = routesheetid
                    If ddloprresult.Visible = True Then
                        obj.oprresult = ddloprresult.SelectedItem.Value
                    Else
                        obj.oprresult = ""
                    End If
                    obj.ModifiedBy = Session("UserId")
                    obj.AddedBy = Session("UserId")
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


                        If isupdate = "T" Then
                            'Changes Made By Santosh as on 19-1-2009 (Start)
                            Dim res As Integer
                            res = obj.CheckValidKmTimeforservice()
                            If res = 0 Then
                                'Changes Made By Santosh as on 19-1-2009 (End)
                                result = obj.UpdateATM()
                                If result = 0 Then
                                    Me.lblmesg.Text = REC_MODIDIED
                                    RaiseEvent BindDataAtm()
                                ElseIf result = -3 Then
                                    Me.lblmesg.Text = REC_EXISTS_TIME
                                ElseIf result = -1 Then
                                    Me.lblmesg.Text = REC_EXISTS
                                Else
                                    Me.lblmesg.Text = CONTACT_ADMIN
                                End If
                                ' Changes Made By Santosh as on 19-1-2009 (Start)
                            ElseIf res = 1 Then
                                ' Check Through Dailyrun Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                Exit Sub
                            Else
                                ' Check Through Atm Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater or less then prevoiush or earlier data entry date and time and Km')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                Exit Sub
                            End If
                            'Changes Made By Santosh as on 19-1-2009 (End)
                        Else
                            'Changes Made By Santosh as on 19-1-2009 (Start)
                            Dim res As Integer
                            res = obj.CheckValidKmTimeforservice()
                            If res = 0 Then
                                'Changes Made By Santosh as on 19-1-2009 (End)
                                result = obj.InsertATM()
                                If result = 0 Then
                                    Me.lblmesg.Text = REC_ADDED
                                    RaiseEvent BindDataAtm()
                                    objc.UpdateLockCloseXml()
                                ElseIf result = -3 Then
                                    Me.lblmesg.Text = REC_EXISTS_TIME
                                ElseIf result = -1 Then
                                    Me.lblmesg.Text = REC_EXISTS
                                    ' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                ElseIf result = -4 Then
                                    Dim name As String
                                    name = GetAtmStatus(lbldratmid.Text)
                                    'Me.lblmesg.Text = "Atm is Cancelled By : " & name
                                    Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is Cancelled By " & name
                                    Me.lblmesg.ForeColor = Color.Red
                                    ' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                Else
                                    Me.lblmesg.Text = CONTACT_ADMIN
                                End If

                                'Changes Made By Santosh as on 19-1-2009 (Start)
                            ElseIf res = 1 Then
                                'Check Through Dailyrun Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                Exit Sub
                            Else
                                'Check Through Atm Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Detarure Date and Time and Km can not be greater or less then previoush or earlier data entry date and time and Km')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                Exit Sub
                            End If
                            'Changes Made By Santosh as on 19-1-2009 (End)
                        End If
                    End If

                    'Else
                    'lblmesg.Text = "Replenishment amount should be greater than 0"
                    'End If 'by anand

                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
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
        Private Function isAcceptZeroReplAmount(isamtrequired As Boolean, cbrtype As String, repl As String) As Boolean
            Dim ret As Boolean = True
            If cbrtype = "NO CBR" Then
                If isamtrequired = True And repl = "0" Then
                    ret = False
                Else
                    ret = True
                End If
            Else
                ret = True
            End If
            Return ret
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
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            'obj.WhereClause = "where servicegroupid in " & ConfigurationManager.AppSettings("atmservicesgroupid")
            obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            obj.OrderBy = " order by servicetype"
            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()
            'If ddluservice.SelectedValue = 5 Then
            '    TxtSwapAmt.Enabled = False
            '    TxtReplAmt.Enabled = False
            'Else
            '    'TxtSwapAmt.Enabled = True
            '    'TxtReplAmt.Enabled = True
            'End If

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


        Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
            'If ddluservice.SelectedValue = 5 Then
            '    TxtSwapAmt.Enabled = False
            '    TxtReplAmt.Enabled = False
            '    TxtReplAmt.Text = 0
            '    TxtSwapAmt.Text = 0
            'Else
            '    TxtSwapAmt.Enabled = True
            '    TxtReplAmt.Enabled = True
            '    TxtReplAmt.Text = 0
            '    TxtSwapAmt.Text = 0
            'End If
            Getvalid()
        End Sub
        Sub Getvalid()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            lblcrmoperator.Text = itm(0).[CRM_Operator]
            lbliscbrreq.Text = itm(0).[iscbrrequired]
            SetRequiredfield(itm(0).[isamtrequired])
            _val = itm(0).[isamtrequired]
            obj.Dispose()
        End Sub
        Sub Getvalidsubmit()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            'SetRequiredfield(itm(0).[isamtrequired])
            _val = itm(0).[isamtrequired]
            obj.Dispose()
        End Sub
        Public Sub SetRequiredfield(ByVal val As Boolean)
            If Me.lblstoptypeid.Text = 6 Then
                If lbliscbrreq.Text = True Then
                    If val Then
                        'If cbrType = "NO CBR" Then
                        '    reqid.Enabled = True
                        '    rangid.Enabled = True
                        '    Me.TxtReplAmt.Enabled = True
                        '    Me.TxtSwapAmt.Enabled = True
                        'Else
                        '    reqid.Enabled = False
                        '    rangid.Enabled = False
                        '    Me.TxtReplAmt.Enabled = False
                        '    Me.TxtSwapAmt.Enabled = False
                        'End If
                        If lblcrmoperator.Text = "+" Then
                            reqid.Enabled = False
                            rangid.Enabled = False
                            Me.TxtReplAmt.Enabled = False
                            Me.TxtSwapAmt.Enabled = True
                        ElseIf lblcrmoperator.Text = "-" Then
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
                    Else
                        reqid.Enabled = False
                        rangid.Enabled = False
                        Me.TxtReplAmt.Enabled = False
                        Me.TxtSwapAmt.Enabled = False
                    End If
                ElseIf lbliscbrreq.Text = False Then
                    reqid.Enabled = False
                    rangid.Enabled = False
                    Me.TxtSwapAmt.Enabled = False
                    Me.TxtReplAmt.Enabled = False
                End If
            Else
                If val Then
                    reqid.Enabled = True
                    rangid.Enabled = True
                    TxtReplAmt.Enabled = True
                    TxtSwapAmt.Enabled = True
                Else
                    reqid.Enabled = False
                    rangid.Enabled = False
                    TxtSwapAmt.Enabled = False
                    TxtReplAmt.Enabled = False
                End If
            End If
        End Sub
        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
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
                        '_PrevDep = dsAtm.Tables(0).Rows(0).Item("departuretime").ToString()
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
