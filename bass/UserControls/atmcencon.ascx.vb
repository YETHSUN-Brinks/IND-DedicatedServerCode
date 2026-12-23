Imports System.Data.SqlClient
Namespace BASS

    Public Class atmcencon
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
        Private _atmofficer1id As Integer
        Private _val As Boolean
        Private _otcval As Boolean
        Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")
        Private _billtocustomer As String
        Private _PrevDep As DateTime
        'Private _IsNotFirst As Boolean = False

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
        Public Property atmofficer1id() As Integer
            Get

                Return lblatmoffice1id.Text
            End Get
            Set(ByVal Value As Integer)
                lblatmoffice1id.Text = Value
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
        Public Property lockopenvalue() As String
            Get

                Return lockopen.Value
            End Get
            Set(ByVal Value As String)
                lockopen.Value = Value
            End Set
        End Property
        Public Property isupdate() As String
            Get
                Return lblupdate.Text
            End Get
            Set(ByVal Value As String)
                lblupdate.Text = Value
                If lblupdate.Text = "T" Then
                    lbltitle.Text = "You are updating Cencon Atm Information"
                Else
                    lbltitle.Text = "You are Adding Cencon Atm Information"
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
                ValidateValue(Value)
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
        Public Property dailyrunid() As String
            Get
                Return _dailyrunid
            End Get
            Set(ByVal Value As String)
                _dailyrunid = Value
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
        Public Property serviceid() As String
            Get
                Return Me.ddluservice.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                BindService()
                ddluservice.ClearSelection()
                If Not ddluservice.Items.FindByValue(Value) Is Nothing Then
                    ddluservice.Items.FindByValue(Value).Selected = True

                    If ddluservice.SelectedValue = 5 Then
                        TxtSwapAmt.Visible = False
                        TxtReplAmt.Visible = False
                    Else
                        TxtSwapAmt.Visible = True
                        TxtReplAmt.Visible = True
                    End If
                End If
            End Set
        End Property
        Public Property enablevalidation() As Integer
            Get
                Return 1
            End Get
            Set(ByVal Value As Integer)
                ValidateValue(Value)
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
        Protected WithEvents Label14 As System.Web.UI.WebControls.Label


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            lblmesg.Text = ""

            If Not Page.IsPostBack Then
                'btnsubmit.Attributes.Add("onClick", "return validateFormWithCSAC();")
                'btnsubmit.Attributes.Add("onClick", "return validateForm();")
          

            Else


                'TxtSwapAmt.Visible = True
                'TxtReplAmt.Visible = True
            End If

        End Sub
        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "HH:mm")
        End Function

        Sub ValidateValue(ByVal dratmid As Integer)
            Dim cbrtype As String = Me.lblcbrtype.Text
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtat.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Arrival Time"");")
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            txtdepttime.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Depature Time"");")
            '' Changes Made By Santosh R Dube.
            TxtSwapAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            TxtReplAmt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            '' Changes Made By Santosh R Dube
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            Me.ddluservice.Attributes.Add("onchange", "myDropDownOnchange();")
            'txtkm.Attributes.Add("onkeypress", "return  Km()")

            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oi As Integer

            o.dailyrunatmid = dratmid

            If cbrtype = "NORMAL CBR" Or cbrtype = "BLANK CBR" Then
                Me.ddluservice.Enabled = False
                Me.TxtReplAmt.Enabled = False
                Me.TxtSwapAmt.Enabled = False
            Else
                Me.ddluservice.Enabled = True
                Me.TxtReplAmt.Enabled = True
                Me.TxtSwapAmt.Enabled = True
            End If



            oi = o.IslockOpen

            If oi = 1 Then 'Lock Not Open
                btnsubmit.Attributes.Add("onClick", "return validateFormWithCSAC();")
                btnsubmit.Attributes.Add("onClick", "return validateForm();")



                txtcloseseal.Visible = False
                txtac.Visible = False

                lblcloseseal.Visible = True
                lblac.Visible = True
                lblcloseseal.Text = "N/A Lock Not Open"
                lblac.Text = "N/A Lock Not Open"
                Me.btnsubmitclose.Enabled = False

                Me.regexpac.Enabled = False
                Me.regexpcloseseal.Enabled = False
                Me.regexpcloseseal2.Enabled = False
                lockopen.Value = 0
            ElseIf oi = 2 Then ' Lock Open

                btnsubmit.Attributes.Add("onClick", "return validateForm();")
                'btnsubmit.Attributes.Add("onClick", "return CloseSealAndAuditCountValidation();")
                lbldramt.Attributes.Add("OnKeypress", ONLY_NUMBER)



                Me.txtkm.Enabled = True
                txtcloseseal.Visible = True


                txtac.Visible = True
                txtcloseseal.Enabled = True
              

                txtac.Enabled = True
                lblcloseseal.Visible = False
                lblac.Visible = False
                Me.btnsubmitclose.Enabled = False
                Me.regexpac.Enabled = True
                Me.regexpcloseseal.Enabled = True
                Me.regexpcloseseal2.Enabled = True

                reqfcloseseal.Enabled = False
                reqfac.Enabled = False
                lockopen.Value = 1

                ' shakti 06.02.2017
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
                    'end

                End If


                Else ' Lock Closed
                    txtcloseseal.Enabled = False
                    txtac.Enabled = False
                    lblcloseseal.Visible = True
                    lblac.Visible = True
                    lblcloseseal.Text = "N/A Lock Closed"
                    lblac.Text = "N/A Lock Closed"

                    Me.regexpac.Enabled = False
                    Me.regexpcloseseal.Enabled = False
                    Me.regexpcloseseal2.Enabled = False

                    Me.btnsubmitclose.Enabled = False
                    lockopen.Value = 0
                End If

                If VehicleTypeId = PublicTransport Then
                    Me.txtkm.Enabled = False
                    Me.Regkn.Enabled = False
                Else
                    Me.txtkm.Enabled = True
                    Me.Regkn.Enabled = True
                End If

                o.Dispose()
        End Sub
        Sub islockclose(ByVal dratmid As Integer)
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oi As Integer
            o.dailyrunatmid = dratmid
            oi = o.IslockClose
            If oi = 1 Then
                txtcloseseal.Enabled = True
                txtac.Enabled = True
                lblcloseseal.Visible = False
                lblac.Visible = False

                lockopen.Value = 1
            Else
                txtcloseseal.Enabled = False
                txtac.Enabled = False
                lblcloseseal.Visible = True
                lblac.Visible = True
                lblcloseseal.Text = "N/A Lock Closed"
                lblac.Text = "N/A Lock Closed"

                Me.regexpac.Enabled = False
                Me.regexpcloseseal.Enabled = False
                Me.regexpcloseseal2.Enabled = False

                reqfcloseseal.Enabled = False
                reqfac.Enabled = False

                lockopen.Value = 0
            End If

        End Sub
        Private Sub SubmitCloseLockValue()

            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim objCencon As New BASS.BrinksArya.BusinessLogicLayer.OpenCloseCencon
            Dim result As Integer
            Try
                If Page.IsValid = True Then

                    obj.dailyrunatmid = lbldratmid.Text
                    obj.dailyrunid = Request.QueryString("id")
                    obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                    obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                    obj.closeseal = txtcloseseal.Text
                    obj.auditcount = txtac.Text

                    If VehicleTypeId = PublicTransport Then
                        obj.km = 0
                    Else
                        obj.km = txtkm.Text
                    End If

                    obj.overagee = 0
                    obj.shortage = 0

                    '' Changes Made By Santosh R Dube as on 17-11-08 (Start)
                    obj.repelAmt = TxtReplAmt.Text
                    obj.swapAmt = TxtSwapAmt.Text
                    obj.LiablityAmt = lbldramt.Text
                    '' Changes Made By Santosh R Dube as on 17-11-08 (End)

                    obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim
                    obj.counted = Me.cbCompleted.Checked
                    obj.comodityid = 0
                    obj.ModifiedBy = Session("UserId")
                    obj.AddedBy = Session("UserId")

                    obj.routesheetid = routesheetid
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

                            '' Changes Made By Santosh as on 19-1-2009 (Start)
                            Dim res As Integer
                            res = obj.CheckValidKmTime()
                            If res = 0 Then
                                '' Changes Made By Santosh as on 19-1-2009 (End)
                                objCencon.DailyRunAtmid = lbldratmid.Text
                                objCencon.AuditCount = txtac.Text
                                objCencon.CloseSeal = txtcloseseal.Text
                                objCencon.Rsp1 = GetRspID(atmofficer1id)
                                objCencon.dispid = Session("UserName")
                                objCencon.AtmNumber = Me.lblatme.Text

                                Dim itm As New ArrayList
                                itm = objCencon.GetIndividualCloseLockList()

                                Dim retcode As Integer
                                retcode = objCencon.dsItmClose(itm)
                                If retcode = 0 Then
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
                                Else
                                    lblmesg.Text = GetLockError(retcode)
                                End If
                                '' Changes Made By Santosh as on 19-1-2009 (Start)
                            ElseIf res = 1 Then
                                ' Check Through Dailyrun Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                lblmesg.Text = "Please contact your administrator."
                                Exit Sub
                            Else
                                ' Check Through Atm Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                lblmesg.Text = "Please contact your administrator."
                                Exit Sub
                            End If
                            '' Changes Made By Santosh as on 19-1-2009 (End)
                        Else
                            '' Changes Made By Santosh as on 19-1-2009 (Start)
                            Dim res As Integer
                            res = obj.CheckValidKmTime()
                            If res = 0 Then
                                '' Changes Made By Santosh as on 19-1-2009 (End)
                                objCencon.DailyRunAtmid = lbldratmid.Text
                                objCencon.AuditCount = txtac.Text
                                objCencon.CloseSeal = txtcloseseal.Text
                                objCencon.Rsp1 = GetRspID(atmofficer1id)
                                objCencon.dispid = Session("UserName")
                                objCencon.AtmNumber = Me.lblatme.Text

                                Dim itm As New ArrayList
                                itm = objCencon.GetIndividualCloseLockList()

                                Dim retcode As Integer
                                retcode = objCencon.dsItmClose(itm)
                                If retcode = 0 Then
                                    result = obj.InsertATM()
                                    If result = 0 Then
                                        Me.lblmesg.Text = LOCK_CLOSE
                                        RaiseEvent BindDataAtm()
                                    ElseIf result = -3 Then
                                        Me.lblmesg.Text = REC_EXISTS_TIME
                                    ElseIf result = -1 Then
                                        Me.lblmesg.Text = REC_EXISTS
                                        ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                    ElseIf result = -4 Then
                                        Dim name As String
                                        name = GetAtmStatus(lbldratmid.Text)
                                        Me.lblmesg.Text = "Atm is Cancelled By : " & name
                                        Me.lblmesg.ForeColor = Color.Red
                                        ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                    Else
                                        Me.lblmesg.Text = CONTACT_ADMIN
                                    End If
                                Else
                                    lblmesg.Text = GetLockError(retcode)
                                End If
                                '' Changes Made By Santosh as on 19-1-2009 (Start)
                            ElseIf res = 1 Then
                                ' Check Through Dailyrun Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                Exit Sub
                            Else
                                ' Check Through Atm Table
                                Dim jscript As String
                                jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km')<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                Exit Sub
                            End If
                            '' Changes Made By Santosh as on 19-1-2009 (End)
                        End If
                    End If
                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                objCencon.Dispose()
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
        Private Sub SubmitValue()


            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim result As Integer

            Dim repl As String
            Dim CbrType As String = Me.lblcbrtype.Text
            repl = TxtReplAmt.Text
            If repl = "" Then repl = 0
            Try
                If Page.IsValid = True Then

                    Getvalidsubmit()
                    'If (_val = False) Or (_val = True And repl > 0) Then
                    If isAcceptZeroReplAmount(_val, CbrType, repl) = True Then

                        obj.dailyrunatmid = lbldratmid.Text
                        obj.dailyrunid = Request.QueryString("id")
                        obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                        obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                        obj.closeseal = txtcloseseal.Text
                        obj.auditcount = txtac.Text
                        obj.VehicleTypeId = VehicleTypeId
                        If VehicleTypeId = PublicTransport Then
                            obj.km = 0
                        Else
                            obj.km = txtkm.Text
                        End If


                        obj.overagee = 0
                        obj.shortage = 0

                        '' Changes Made By Santosh R Dube as on 17-11-08 (Start)
                        obj.repelAmt = TxtReplAmt.Text
                        obj.swapAmt = TxtSwapAmt.Text
                        obj.LiablityAmt = IIf(lbldramt.Text = "", 0, lbldramt.Text)
                        '' Changes Made By Santosh R Dube as on 17-11-08 (End)

                        obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim
                        obj.counted = Me.cbCompleted.Checked
                        obj.comodityid = 0
                        obj.ModifiedBy = Session("UserId")
                        obj.AddedBy = Session("UserId")

                        obj.routesheetid = routesheetid
                        If isValidatePrevKM(obj.arrivaltime, obj.km) Then
                            'Dim minDiff As Integer
                            'If lblIsNotFirst.Text = "FALSE" Then
                            '    minDiff = DateDiff(DateInterval.Minute, routeDep, Convert.ToDateTime(obj.arrivaltime))
                            '    If minDiff > 0 Then
                            '        If ((obj.km - Convert.ToInt32(lblRouteKm.Text)) / minDiff) > Convert.ToInt32(lblDefKm.Text) Then
                            '            Dim jscript As String
                            '            jscript = "<script language=JavaScript>alert('You have travelled " & (obj.km - Convert.ToInt32(lblRouteKm.Text)) & " km in " & minDiff & " minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')<" & "/" & "script>"
                            '            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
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
                                '' Changes Made By Santosh as on 19-1-2009 (Start)
                                Dim res As Integer
                                res = obj.CheckValidKmTimeforservice()
                                If res = 0 Then
                                    '' Changes Made By Santosh as on 19-1-2009 (End)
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
                                    '' Changes Made By Santosh as on 19-1-2009 (Start)
                                ElseIf res = 1 Then
                                    ' Check Through Dailyrun Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                Else
                                    ' Check Through Atm Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                                '' Changes Made By Santosh as on 19-1-2009 (End)
                            Else
                                '' Changes Made By Santosh as on 19-1-2009 (Start)
                                Dim res As Integer
                                res = obj.CheckValidKmTimeforservice()
                                If res = 0 Then
                                    '' Changes Made By Santosh as on 19-1-2009 (End)
                                    result = obj.InsertATM()
                                    If result = 0 Then
                                        Me.lblmesg.Text = REC_ADDED
                                        RaiseEvent BindDataAtm()
                                        objc.UpdateLockCloseXml()
                                    ElseIf result = -3 Then
                                        Me.lblmesg.Text = REC_EXISTS_TIME
                                    ElseIf result = -1 Then
                                        Me.lblmesg.Text = REC_EXISTS
                                        ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                    ElseIf result = -4 Then
                                        Dim name As String
                                        name = GetAtmStatus(lbldratmid.Text)
                                        'Me.lblmesg.Text = "Atm is Cancelled By : " & name
                                        Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is Cancelled By " & name
                                        Me.lblmesg.ForeColor = Color.Red
                                        ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                    Else
                                        Me.lblmesg.Text = CONTACT_ADMIN
                                    End If

                                    '' Changes Made By Santosh as on 19-1-2009 (Start)
                                ElseIf res = 1 Then
                                    ' Check Through Dailyrun Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater than Routesheet Header')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                Else
                                    ' Check Through Atm Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less than previous or earlier data entry date and time and Km')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                                '' Changes Made By Santosh as on 19-1-2009 (End)

                            End If
                        End If
                    Else
                        lblmesg.Text = "Replenishment amount should be greater than 0"
                    End If 'by anand

                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub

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
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            SubmitValue()


        End Sub
        Protected Sub btnsubmitclose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmitclose.Click
            SubmitCloseLockValue()
        End Sub
        Private Function GetRspID(ByVal atmofficer1id As Integer) As String
            Dim sql As String = "select rsp1 from t_empdetail where employeeid=" & atmofficer1id & " and ismhlock=1"
            Dim rsp1 As String = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            Return rsp1
        End Function
        Private Function GetLockError(ByVal returncode As Integer) As String
            Dim sql As String = "select returndesc from V_GetCenconRetCode where returncode=" & returncode
            Dim ErrDesc As String = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            Return ErrDesc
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
        Public Sub SetRequiredfield(ByVal val As Boolean, ByVal otcval As Boolean)
            If val Then
                If cbrType = "NO CBR" Then
                    reqid.Enabled = True
                    rangid.Enabled = True
                    Me.TxtReplAmt.Enabled = True
                    Me.TxtSwapAmt.Enabled = True
                Else
                    reqid.Enabled = False
                    rangid.Enabled = False
                    Me.TxtReplAmt.Enabled = False
                    Me.TxtSwapAmt.Enabled = False
                End If

            Else
                reqid.Enabled = False
                rangid.Enabled = False
                Me.TxtReplAmt.Enabled = False
                Me.TxtSwapAmt.Enabled = False
            End If

            If otcval And lockopen.Value = 1 Then
                reqfcloseseal.Enabled = True
                reqfac.Enabled = True
            Else
                reqfcloseseal.Enabled = False
                reqfac.Enabled = False
            End If
        End Sub
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            obj.OrderBy = " order by servicetype"
            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()
            obj.Dispose()
            If ddluservice.SelectedValue = 5 Then
                TxtSwapAmt.Visible = False
                TxtReplAmt.Visible = False
            Else
                TxtSwapAmt.Visible = True
                TxtReplAmt.Visible = True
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
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError

        Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
            If ddluservice.SelectedValue = 5 Then
                TxtSwapAmt.Visible = False
                TxtReplAmt.Visible = False
                TxtReplAmt.Text = 0
                TxtSwapAmt.Text = 0
            Else
                TxtSwapAmt.Visible = True
                TxtReplAmt.Visible = True
                TxtReplAmt.Text = 0
                TxtSwapAmt.Text = 0
            End If
            Getvalid()
        End Sub
        Sub Getvalid()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            SetRequiredfield(itm(0).[isamtrequired], itm(0).[isotccloserequired])
            _val = itm(0).[isamtrequired]
            _otcval = itm(0).[isotccloserequired]
            obj.Dispose()
        End Sub
        Sub Getvalidsubmit()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            'SetRequiredfield(itm(0).[isamtrequired], itm(0).[isotccloserequired])
            _val = itm(0).[isamtrequired]
            _otcval = itm(0).[isotccloserequired]
            obj.Dispose()
        End Sub
        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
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

        '    Protected Sub ctl00_CPH2_ATMC_txtcloseseal_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtcloseseal.TextChanged

        '        ' shakti 06.02.2017

        '        If 1 = 1 Then

        '            regexpcloseseal.ValidationExpression = "^\d{2,2}$"

        '            regexpcloseseal.IsValid = False

        '            If (Regex.IsMatch(regexpcloseseal.ValidationExpression, txtcloseseal.Text)) Then

        '            Else

        '                regexpcloseseal.ErrorMessage = "Please enter only two digit positive numbers"

        '            End If

        '        ElseIf 1 = 3 Then

        '            regexpcloseseal.ValidationExpression = "^\d{4,4}$"

        '            regexpcloseseal.IsValid = False

        '            If (Regex.IsMatch(regexpcloseseal.ValidationExpression, txtcloseseal.Text)) Then

        '            Else
        '                regexpcloseseal.ErrorMessage = "Please enter only four digit positive numbers"

        '            End If

        '        End If

        '        'end

        '    End Sub
    End Class
End Namespace
