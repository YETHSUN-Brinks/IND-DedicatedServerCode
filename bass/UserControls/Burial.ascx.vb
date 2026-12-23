Namespace BASS
    Public Class AllService
        Inherits System.Web.UI.UserControl
        Public Class BindData
            Inherits EventArgs
        End Class
        Event BindDataAtm()
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _arrivaltime As String
        Private _atmnumber As String
        Private _val As Boolean
        Protected WithEvents txtstarttime As System.Web.UI.WebControls.Label
        Protected WithEvents txtstoptime As System.Web.UI.WebControls.Label
        Private _atmofficer1name As String
        Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")
        Private _billtocustomer As String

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
        Public Property counted() As Boolean
            Get
                Return Me.cbCompleted.Checked
            End Get
            Set(ByVal Value As Boolean)
                cbCompleted.Checked = Value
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
        Public Property CdpType() As String
            Get
                Return Me.lblcdptype.Text
            End Get
            Set(ByVal Value As String)
                Me.lblcdptype.Text = Value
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
                    Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
                    Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
                    obj.WhereClause = " where servicetypeid = " & Value
                    itm = obj.Getservicetype(False)
                    SetRequiredfield(itm(0).[isamtrequired])


                    If (itm(0).[Operator]) Then
                        lblPickupdelivery.Text = "Pickup Amount"
                        reqid.ErrorMessage = "Please enter Pickup Amount"
                        rangid.ErrorMessage = "Pickup Amount should be greater than 0"

                    Else
                        lblPickupdelivery.Text = "Deposit Amount"
                        reqid.ErrorMessage = "Please enter Deposit Amount"
                        rangid.ErrorMessage = "Deposit Amountshould be greater than 0"
                    End If

                    If CdpType = "1" Then
                        If (itm(0).[servicetypeid] = 16 Or itm(0).[servicetypeid] = 62) Then
                            ddluservice.Enabled = False
                        Else
                            ddluservice.Enabled = True
                        End If
                        ddluservice.Enabled = False
                    Else
                        ddluservice.Enabled = True
                    End If


                    If Value = 35 And isupdate = "T" Then
                        Dim objDrStop As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm
                        objDrStop.dailyrunatmid = dailyrunatmid

                        If objDrStop.isEntryExistsIntoIOCL() = 1 Then
                            txtFuelAmt.Enabled = False
                        Else
                            txtFuelAmt.Enabled = True
                        End If
                        objDrStop.Dispose()
                    End If



                End If
            End Set
        End Property
        Public Property qty() As String
            Get
                Return Me.txtqty.Text
            End Get
            Set(ByVal Value As String)
                txtqty.Text = Value
            End Set
        End Property

        Public Property comodityid() As String
            Get
                Return ddlcomodity.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                ddlcomodity.ClearSelection()
                If Not ddlcomodity.Items.FindByValue(Value) Is Nothing Then
                    ddlcomodity.Items.FindByValue(Value).Selected = True
                End If
            End Set
        End Property

        Public Property pv() As String
            Get
                Return txtvalue.Text
            End Get
            Set(ByVal Value As String)
                txtvalue.Text = Value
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
        Public Property routesheetid() As String
            Get
                Return lblrsid.Text
            End Get
            Set(ByVal Value As String)
                lblrsid.Text = Value
            End Set
        End Property
        Public Property runtypeid() As String
            Get
                Return lblruntypeid.Text
            End Get
            Set(ByVal Value As String)
                lblruntypeid.Text = Value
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

                If VehicleTypeId = PublicTransport Then
                    Me.txtkm.Enabled = False
                Else
                    Me.txtkm.Enabled = True
                End If
            End Set
        End Property
        Public Property branchid() As String
            Get
                Return Me.lblbranchid.Text
            End Get
            Set(ByVal Value As String)
                lblbranchid.Text = Value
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
        Public Property dailyrunid() As String
            Get
                Return _dailyrunid
            End Get
            Set(ByVal Value As String)
                _dailyrunid = Value
            End Set
        End Property
        Public Property liabilityAmt() As String
            Get
                Return Me.txtliab.Text
            End Get
            Set(ByVal Value As String)
                txtliab.Text = Value
            End Set
        End Property
        Public Property PaymentModeId() As Integer
            Get
                Return Me.ddlPaymentMode.SelectedValue
            End Get
            Set(ByVal Value As Integer)
                ddlPaymentMode.ClearSelection()
                ddlPaymentMode.Items.Clear()

                'Me.ddlPaymentMode.Items.Insert(0, New ListItem("Card", 0))
                'Me.ddlPaymentMode.Items.Insert(1, New ListItem("Cash", 1))
                'Me.ddlPaymentMode.Items.Insert(2, New ListItem("Post Paid", 2))

                Me.ddlPaymentMode.DataSource = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetPaymentMode")
                Me.ddlPaymentMode.DataBind()

                Me.ddlPaymentMode.SelectedValue = Value

                If ddlPaymentMode.SelectedValue = 0 Then
                    ddlVendor.Enabled = False
                Else
                    ddlVendor.Enabled = True

                End If
            End Set
        End Property

        Public Property VendorId() As Integer
            Get
                Return Me.ddlVendor.SelectedValue
            End Get
            Set(ByVal Value As Integer)

                BindVendor()

                If Not ddlVendor.Items.FindByValue(Value) Is Nothing Then
                    ddlVendor.Items.FindByValue(Value).Selected = True
                End If
            End Set
        End Property
        Public Property CouponNo() As String
            Get
                Return Me.txtCoupon.Text
            End Get
            Set(ByVal Value As String)
                Me.txtCoupon.Text = Value
            End Set
        End Property
        Public Property FuelTypeId() As Integer
            Get
                Return Me.ddlFuelType.SelectedValue
            End Get
            Set(ByVal Value As Integer)

                BindFuelType()

                If Not ddlFuelType.Items.FindByValue(Value) Is Nothing Then
                    ddlFuelType.Items.FindByValue(Value).Selected = True
                End If

            End Set
        End Property
        Public Property FuelSubTypeId() As Integer
            Get
                Return Me.ddlFuelSubType.SelectedValue
            End Get
            Set(ByVal Value As Integer)

                BindFuelSubType()

                If Not ddlFuelSubType.Items.FindByValue(Value) Is Nothing Then
                    ddlFuelSubType.Items.FindByValue(Value).Selected = True
                End If

            End Set
        End Property
        Public Property FuelUnitId() As Integer
            Get
                Return Me.ddlFuelUnit.SelectedValue
            End Get
            Set(ByVal Value As Integer)

                BindFuelUnit()

                If Not ddlFuelUnit.Items.FindByValue(Value) Is Nothing Then
                    ddlFuelUnit.Items.FindByValue(Value).Selected = True
                End If
            End Set
        End Property
        Public Property FuelQty() As Decimal
            Get
                Return Me.txtFuelQty.Text
            End Get
            Set(ByVal Value As Decimal)
                txtFuelQty.Text = Value
            End Set
        End Property
        Public Property FuelRate() As Decimal
            Get
                Return Me.txtFuelRate.Text
            End Get
            Set(ByVal Value As Decimal)
                Me.txtFuelRate.Text = Value
            End Set
        End Property
        Public Property FuelAmt() As Decimal
            Get
                Return Me.txtFuelAmt.Text
            End Get
            Set(ByVal Value As Decimal)
                Me.txtFuelAmt.Text = Value
            End Set
        End Property

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Label14 As System.Web.UI.WebControls.Label
        Protected WithEvents lblatmoff1 As System.Web.UI.WebControls.Label
        Protected WithEvents txtcloseseal As System.Web.UI.WebControls.TextBox

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            If Not Page.IsPostBack Then
                ValidateValue()
                BindComodity()
            End If
            lblmesg.Text = ""
            If isupdate = "T" Then
                lbltitle.Text = "You are updating " & lblservice.Text & " Information"
            Else
                lbltitle.Text = "You are Adding " & lblservice.Text & " Information"
            End If
        End Sub
        Public Sub GetFuelRate(ByVal fbranchid As Int32, ByVal frundate As DateTime, ByVal ffuleid As Int32)
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.branchid = fbranchid
            obj.rundate = frundate
            obj.FuelTypeId = ffuleid
            Dim ds As DataSet = obj.GetFuelRate()
            If ds.Tables(0).Rows.Count > 0 Then
                HFMinValue.Value = ds.Tables(0).Rows(0)("MinValue").ToString
                HFMaxValue.Value = ds.Tables(0).Rows(0)("MaxValue").ToString
            End If
        End Sub
        Sub GetAtmData()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            obj.WhereClause = "where atmid=" & lbldratmid.Text
            itm = obj.GetATM()

            lbldratmid.Text = itm(0).dailyrunatmid
            lblatme.Text = itm(0).atmnumber
            Me.lblatmoff1.Text = itm(0).atmofficer1name
            Me.txtat.Text = GetTime(itm(0).arrivaltime)
            Me.txtdepttime.Text = ""
            Me.txtcloseseal.Text = ""

            Me.txtkm.Text = _dailyrunatmid

        

        End Sub
        Sub BindComodity()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            ddlcomodity.DataSource = obj.GetComodity
            ddlcomodity.DataBind()
            obj.Dispose()
        End Sub
        Sub BindVendor()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.branchid = branchid
            ddlVendor.Items.Clear()
            ddlVendor.DataSource = obj.GetFuelVendor
            ddlVendor.DataBind()
            obj.Dispose()
            If PaymentModeId = 0 Then
                ddlVendor.Items.Insert(0, New ListItem("IOCL Petro Card", "0"))
            Else
                ddlVendor.Items.Insert(0, New ListItem(" -------Select------", "0"))
            End If
        End Sub
        Sub BindFuelType()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.fueltypeid = 0
            ddlFuelType.DataSource = obj.GetFuelType
            ddlFuelType.DataBind()
            obj.Dispose()
            ddlFuelType.Enabled = False
        End Sub
        Sub BindFuelSubType()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.fueltypeid = ddlFuelType.SelectedValue
            ddlFuelSubType.DataSource = obj.GetFuelType
            ddlFuelSubType.DataBind()
            obj.Dispose()
        End Sub
        Sub BindFuelUnit()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm

            ddlFuelUnit.DataSource = obj.GetFuelUnit
            ddlFuelUnit.DataBind()
            obj.Dispose()
            ddlFuelUnit.Enabled = False
        End Sub
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            'obj.WhereClause = "where servicegroupid in " & ConfigurationManager.AppSettings("citservicesgroupid")
            obj.OrderBy = " order by servicetype"
            If Me.lblruntypeid.Text.Trim = "5" Then
                obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim & " and isamtrequired=0"
            Else
                obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            End If

            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()
            obj.Dispose()
        End Sub
        Public Sub SetRequiredfield(ByVal val As Boolean)
            If val Then
                reqid.Enabled = True
                rangid.Enabled = True
                txtvalue.ReadOnly = False
            Else
                reqid.Enabled = False
                rangid.Enabled = False
                txtvalue.ReadOnly = True
            End If
        End Sub
        Sub Getvalid()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            SetRequiredfield(itm(0).[isamtrequired])
            _val = itm(0).[isamtrequired]

            If (itm(0).[Operator]) Then
                lblPickupdelivery.Text = "Pickup Amount"
                reqid.ErrorMessage = "Please enter Pickup Amount"
                rangid.ErrorMessage = "Pickup Amount should be greater than 0"

            Else
                lblPickupdelivery.Text = "Deposit Amount"
                reqid.ErrorMessage = "Please enter Deposit Amount"
                rangid.ErrorMessage = "Deposit Amount should be greater than 0"

            End If


            'If (itm(0).[servicetypeid] = 16 Or itm(0).[servicetypeid] = 62) Then
            '    ddluservice.Enabled = False
            'Else
            '    ddluservice.Enabled = True
            'End If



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
        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "hh:mm")
        End Function
        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtat.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Arrival Time"");")
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            'txtvalue.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtqty.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtdepttime.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Depature Time"");")
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateForm();")


        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim result, res As Integer

            Dim pval As String
            pval = txtvalue.Text
            If pval = "" Then pval = 0
            Try
                If Page.IsValid = True Then
                    Getvalidsubmit()
                    If ddluservice.SelectedItem.Value = "35" Then
                        pval = txtFuelAmt.Text
                        If pval = "" Then pval = 0
                        If (_val = False) Or (_val = True And pval > 0) Then
                            obj.dailyrunatmid = lbldratmid.Text
                            obj.dailyrunid = Request.QueryString("id")
                            obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                            obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)

                            obj.FuelAmt = txtFuelAmt.Text.Trim
                            obj.FuelQty = txtFuelQty.Text.Trim

                            obj.servicetypeid = ddluservice.SelectedItem.Value.Trim

                            obj.VehicleTypeId = VehicleTypeId
                            If VehicleTypeId = PublicTransport Then
                                obj.km = 0
                            Else
                                obj.km = txtkm.Text
                            End If

                            obj.routesheetid = routesheetid
                            obj.counted = Me.cbCompleted.Checked
                            obj.ModifiedBy = Session("UserId")
                            obj.AddedBy = Session("UserId")

                            obj.PaymentModeId = ddlPaymentMode.SelectedItem.Value
                            obj.VendorId = ddlVendor.SelectedItem.Value
                            obj.CouponNo = txtCoupon.Text
                            obj.FuelTypeId = ddlFuelType.SelectedItem.Value
                            obj.FuelSubTypeId = ddlFuelSubType.SelectedItem.Value
                            obj.FuelUnitId = ddlFuelUnit.SelectedItem.Value
                            obj.FuelRate = txtFuelRate.Text

                            If isValidatePrevKM(obj.arrivaltime, obj.km) Then
                                res = obj.CheckValidKmTimeforservice()
                                If res = 0 Then
                                    If isupdate = "T" Then
                                        result = obj.UpdateFuelStop()
                                        If result = 0 Then
                                            Me.lblmesg.Text = REC_MODIDIED
                                            RaiseEvent BindDataAtm()
                                        ElseIf result = -3 Then
                                            Me.lblmesg.Text = REC_EXISTS_TIME
                                        ElseIf result = -1 Then
                                            Me.lblmesg.Text = REC_EXISTS
                                        ElseIf result = -6 Then
                                            Me.lblmesg.Text = "<b><i><font color=red size=2>Month End Done For Branch In VMS </font></i></b>"
                                        Else
                                            Me.lblmesg.Text = CONTACT_ADMIN
                                        End If

                                    Else
                                        result = obj.InsertStopFuel()
                                        If result = 0 Then
                                            Me.lblmesg.Text = REC_ADDED
                                            RaiseEvent BindDataAtm()
                                        ElseIf result = -3 Then
                                            Me.lblmesg.Text = REC_EXISTS_TIME
                                        ElseIf result = -1 Then
                                            Me.lblmesg.Text = REC_EXISTS
                                            ''' New Vhanges Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                        ElseIf result = -4 Then
                                            Dim name As String
                                            name = GetStopStatus(lbldratmid.Text)
                                            Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is Cancelled By " & name
                                            Me.lblmesg.ForeColor = Color.Red
                                            ''' New Vhanges Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                        ElseIf result = -6 Then
                                            Me.lblmesg.Text = "<b><i><font color=red size=2>Month End Done For Branch In VMS </font></i></b>"
                                        Else
                                            Me.lblmesg.Text = CONTACT_ADMIN
                                        End If
                                    End If
                                ElseIf res = 1 Then
                                    'Check Through Dailyrun Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                Else
                                    'Check Through Atm Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                            End If
                        Else
                            lblmesg.Text = "Parcel value should be greater than 0"
                        End If



                    Else

                        If (_val = False) Or (_val = True And pval > 0) Then
                            obj.dailyrunatmid = lbldratmid.Text
                            obj.dailyrunid = Request.QueryString("id")
                            obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                            obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                            obj.comodityid = ddlcomodity.SelectedItem.Value.Trim
                            obj.parcelvalue = txtvalue.Text.Trim
                            obj.qty = txtqty.Text.Trim
                            obj.servicetypeid = ddluservice.SelectedItem.Value.Trim
                            obj.LiablityAmt = txtliab.Text
                            obj.VehicleTypeId = VehicleTypeId
                            If VehicleTypeId = PublicTransport Then
                                obj.km = 0
                            Else
                                obj.km = txtkm.Text
                            End If

                            obj.routesheetid = routesheetid
                            obj.counted = Me.cbCompleted.Checked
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

                                res = obj.CheckValidKmTimeforservice()
                                If res = 0 Then
                                    If isupdate = "T" Then
                                        result = obj.UpdateStop()
                                        If result = 0 Then
                                            Me.lblmesg.Text = REC_MODIDIED
                                            RaiseEvent BindDataAtm()
                                        ElseIf result = -3 Then
                                            Me.lblmesg.Text = REC_EXISTS_TIME
                                        ElseIf result = -1 Then
                                            Me.lblmesg.Text = REC_EXISTS
                                        ElseIf result = -6 Then
                                            Me.lblmesg.Text = "<b><i><font color=red size=2>Month End Done For Branch In VMS </font></i></b>"
                                        Else
                                            Me.lblmesg.Text = CONTACT_ADMIN
                                        End If

                                    Else
                                        result = obj.InsertStop()
                                        If result = 0 Then
                                            Me.lblmesg.Text = REC_ADDED
                                            RaiseEvent BindDataAtm()
                                        ElseIf result = -3 Then
                                            Me.lblmesg.Text = REC_EXISTS_TIME
                                        ElseIf result = -1 Then
                                            Me.lblmesg.Text = REC_EXISTS
                                            ''' New Vhanges Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                        ElseIf result = -4 Then
                                            Dim name As String
                                            name = GetStopStatus(lbldratmid.Text)
                                            Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is Cancelled By " & name
                                            Me.lblmesg.ForeColor = Color.Red
                                            ''' New Vhanges Made Ny Santosh R Dube as on 08/04/2009 (Start)
                                        ElseIf result = -6 Then
                                            Me.lblmesg.Text = "<b><i><font color=red size=2>Month End Done For Branch In VMS </font></i></b>"
                                        Else
                                            Me.lblmesg.Text = CONTACT_ADMIN
                                        End If
                                    End If
                                ElseIf res = 1 Then
                                    'Check Through Dailyrun Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                Else
                                    'Check Through Atm Table
                                    Dim jscript As String
                                    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then previous or earlier data entry date and time and Km')<" & "/" & "script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                            End If
                        Else
                            lblmesg.Text = "Parcel value should be greater than 0"
                        End If


                    End If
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


        Function FormateTime(ByVal time As String) As String
            Dim tt(1) As String
            tt = Split(time, ":")
            If tt(1) = "" Then
                Return Now.Date & " " & tt(0) & ":00"
            Else
                Return Now.Date & " " & time
            End If
        End Function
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


        Private Function GetStopStatus(ByVal dailyrunstopid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunstop where statusid = 18  and dailyrunstopid = " & dailyrunstopid & ")")
        End Function

        Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
            Getvalid()

            If ddluservice.SelectedValue = 35 Then
                PaymentModeId = 0
                branchid = lblbranchid.Text
                VendorId = 0

                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                obj.WhereClause = " where dailyrunid='" & Request.QueryString("id") & "'"
                itm = obj.GetDailyRun(False)
                'itm(0).ore()

                Dim obj1 As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                obj1.vehicleid = itm(0).vehicleid
                Dim dsveh As DataSet = obj1.GetFuelDataByVehicle()
                If dsveh.Tables(0).Rows.Count > 0 Then
                    FuelTypeId = dsveh.Tables(0).Rows(0)("fuelid").ToString()
                    FuelUnitId = dsveh.Tables(0).Rows(0)("unitid").ToString()
                End If
                FuelAmt = "0"
                FuelRate = "1"
                FuelQty = "1"
                CouponNo = ""
                ' CIT.FuelTypeId = 0
                FuelSubTypeId = 0
                SetVisibleForRefuel(True)
                GetFuelRate(lblbranchid.Text, itm(0).rundate, FuelSubTypeId)
            Else
                SetVisibleForRefuel(False)
            End If

        End Sub
        Public Sub SetVisibleForRefuel(ByVal value As Boolean)

            trCoupon.Visible = value
            trFuel.Visible = value
            trFuelSubType.Visible = value
            trFuelQty.Visible = value
            trFuelRate.Visible = value
            'trFuelAmt.Visible = value
            trPaymentMode.Visible = value
            trVendor.Visible = value

            trComodity.Visible = Not value
            trLiabilityAmt.Visible = Not value
            trQty.Visible = Not value
            trParcelValue.Visible = Not value
            trCounted.Visible = Not value

            reqid.EnableClientScript = Not value
            rangid.EnableClientScript = Not value


            RFVCoupon.EnableClientScript = value
            RFVFuelQty.EnableClientScript = value
            RVFuelQty.EnableClientScript = value
            RVFuelAmt.EnableClientScript = value
            RFVFuelAmount.EnableClientScript = value

            txtFuelRate.Attributes.Add("readonly", "readonly")

            

        End Sub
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

        Protected Sub ddlFuelType_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlFuelType.SelectedIndexChanged

            If ddlFuelType.SelectedIndex > -1 Then
                BindFuelSubType()
                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                obj.WhereClause = " where dailyrunid='" & Request.QueryString("id") & "'"
                itm = obj.GetDailyRun(False)

                If ddlFuelSubType.SelectedIndex > -1 Then
                    GetFuelRate(lblbranchid.Text, itm(0).rundate, ddlFuelSubType.SelectedValue)
                End If
            End If

        End Sub

        Protected Sub ddlPaymentMode_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlPaymentMode.SelectedIndexChanged

            'If ddlPaymentMode.SelectedIndex > -1 Then
            If ddlPaymentMode.SelectedValue = 0 Then
                ddlVendor.Enabled = False
            Else
                ddlVendor.Enabled = True
            End If
            BindVendor()
            'End If
        End Sub

        Protected Sub ddlFuelSubType_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlFuelSubType.SelectedIndexChanged

            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            obj.WhereClause = " where dailyrunid='" & Request.QueryString("id") & "'"
            itm = obj.GetDailyRun(False)

            If ddlFuelSubType.SelectedIndex > -1 Then
                GetFuelRate(lblbranchid.Text, itm(0).rundate, ddlFuelSubType.SelectedValue)
            End If

        End Sub
    End Class

End Namespace


