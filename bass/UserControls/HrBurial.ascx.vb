Imports System.Data.SqlClient

Namespace BASS

    Partial Class HrStop

        Inherits System.Web.UI.UserControl

        Public Class BindData
            Inherits EventArgs
        End Class

        Event BindDataAtm()

        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _atmnumber As String
        Private _sitename As String

        Private _atmoff1 As Integer
        Private _atmoff2 As Integer
        Private _val As Boolean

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

        'Public SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        'Public PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")

        Public Property Check() As String
            Get
                Return Me.LblCheck.Text
            End Get
            Set(ByVal Value As String)
                LblCheck.Text = Value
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
        Public Property CdpType() As String
            Get
                Return Me.lblcdptype.Text
            End Get
            Set(ByVal Value As String)
                Me.lblcdptype.Text = Value
            End Set
        End Property

        Public Property Stoptypeid() As Integer
            Get
                Return Me.LblStopTypeid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.LblStopTypeid.Text = Value

                If lblupdate.Text = "T" Then
                    If Stoptypeid = 7 Then
                        lbltitle.Text = "You are updating Burial Information"
                    ElseIf Stoptypeid = 3 Then
                        lbltitle.Text = "You are updating KIOSK Information"
                    Else
                        lbltitle.Text = ""
                    End If

                Else
                    If Stoptypeid = 7 Then
                        lbltitle.Text = "You are Adding Burial Information"
                    ElseIf Stoptypeid = 3 Then
                        lbltitle.Text = "You are Adding KIOSK Information"
                    Else
                        lbltitle.Text = ""
                    End If

                End If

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
                Return Me.txtvalue.Text
            End Get
            Set(ByVal Value As String)
                txtvalue.Text = Value
            End Set
        End Property


        Sub BindComodity()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            ddlcomodity.DataSource = obj.GetComodity
            ddlcomodity.DataBind()
            obj.Dispose()
        End Sub

        Public Property locktypeid() As String
            Get
                Return lbllocktypeid.Text
            End Get
            Set(ByVal Value As String)
                lbllocktypeid.Text = Value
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

        Public Property vehicleid() As String
            Get
                Return Me.lblvehicleid.Value
            End Get
            Set(ByVal Value As String)
                Me.lblvehicleid.Value = Value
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
                    If Value = 35 And isupdate = "T" Then
                        If PaymentModeId = 0 Then
                            Dim objDrStop As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm
                            objDrStop.dailyrunatmid = dailyrunatmid

                            If objDrStop.isEntryExistsIntoIOCL() = 1 Then
                                Me.txtFuelAmt.Enabled = False
                                Me.ddluservice.Enabled = False
                            Else
                                Dim stramt As String
                                stramt = Getstramout(Me.lblvehicleid.Value, Me.txtstartdate.Text)
                                lblioclamt.Text = stramt
                                Me.txtFuelAmt.Enabled = True
                                Me.ddluservice.Enabled = True
                            End If
                            objDrStop.Dispose()
                        Else
                            Me.txtFuelAmt.Enabled = True
                            Me.ddluservice.Enabled = True
                        End If
                    Else
                        Me.txtFuelAmt.Enabled = True
                        Me.ddluservice.Enabled = True
                    End If
                    If CdpType = "1" Then
                        ddluservice.Enabled = False
                    Else
                        ddluservice.Enabled = True
                    End If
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



        Public Property qty() As String
            Get
                Return Me.TxtQty.Text
            End Get
            Set(ByVal Value As String)
                TxtQty.Text = Value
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
            Me.ddlatmoff2.Items.Insert(0, New ListItem("--Select--", 0))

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

        Public Property depttime() As String
            Get
                Return Me.txtdepttime.Text
            End Get
            Set(ByVal Value As String)
                txtdepttime.Text = Value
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

        'Public Property routesheetid() As String
        '    Get
        '        Return lblrsid.Text
        '    End Get
        '    Set(ByVal Value As String)
        '        lblrsid.Text = Value
        '    End Set
        'End Property

        Public Property isupdate() As String
            Get
                Return lblupdate.Text
            End Get
            Set(ByVal Value As String)
                lblupdate.Text = Value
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
        'Public Property SwpAmt() As String
        '    Get
        '        Return Me.TxtSwapAmt.Text
        '    End Get
        '    Set(ByVal Value As String)
        '        Me.TxtSwapAmt.Text = Value
        '    End Set
        'End Property
        Public Property RepAmt() As String
            Get
                Return Me.TxtQty.Text
            End Get
            Set(ByVal Value As String)
                Me.TxtQty.Text = Value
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
        Sub BindVendor()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.branchid = Branchid
            ddlVendor.Items.Clear()
            ddlVendor.DataSource = obj.GetFuelVendor
            ddlVendor.DataBind()
            obj.Dispose()
            If PaymentModeId = 0 Then
                ddlVendor.Items.Insert(0, New ListItem("IOCL", "0"))
            Else
                ddlVendor.Items.Insert(0, New ListItem(" -------Select------", "0"))
            End If
        End Sub
        Sub BindFuelType()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.FuelTypeId = 0
            ddlFuelType.DataSource = obj.GetFuelType
            ddlFuelType.DataBind()
            obj.Dispose()
            ddlFuelType.Enabled = False
        End Sub
        Sub BindFuelSubType()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            obj.FuelTypeId = ddlFuelType.SelectedValue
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
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            'obj.WhereClause = "where servicegroupid in " & ConfigurationManager.AppSettings("atmservicesgroupid")
            'obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
            obj.WhereClause = "where servicegroupid = (select servicegroupid from v_servicetype where servicetypeid = " & Me.lblgrpid.Text.Trim & ")"

            obj.OrderBy = " order by servicetype"
            Me.ddluservice.DataSource = obj.Getservicetype(True)
            Me.ddluservice.DataBind()

            'added by prashant more to change label text according to servicetype
            obj.WhereClause = " where servicetypeid = " & Me.lblgrpid.Text.Trim & ""
            itm = obj.Getservicetype(False)
            If (itm(0).[Operator]) Then
                lblPickupdelivery.Text = "Pickup Amount"
                reqid.ErrorMessage = "Please enter Pickup Amount"
                rangid.ErrorMessage = "Pickup Amount should be greater than 0"

            Else
                lblPickupdelivery.Text = "Deposit Amount"
                reqid.ErrorMessage = "Please enter Deposit Amount"
                rangid.ErrorMessage = "Deposit Amountshould be greater than 0"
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


        'Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
        '    If ddluservice.SelectedValue = 5 Then
        '        TxtSwapAmt.Enabled = False
        '        TxtReplAmt.Enabled = False
        '    Else
        '        TxtSwapAmt.Enabled = True
        '        TxtReplAmt.Enabled = True
        '    End If
        'End Sub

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

        'Public Property isupdate() As String
        '    Get
        '        Return Me.lblisupdate.Text

        '    End Get
        '    Set(ByVal Value As String)

        '        Me.lblisupdate.Text = Value

        '    End Set


        'End Property

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                ValidateValue()
                BindComodity()
              

            End If
            Me.lblmesg.Text = ""

            'If ViewState("isupdate").ToString() = "T" Then
            '    lblioclamt.Text = (Getstramout(lblvehicleid.Value, LblStartDate.Value))
            'End If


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
        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            TxtQty.Attributes.Add("OnKeypress", ONLY_NUMBER)
            'TxtParcelvalue.Attributes.Add("OnKeypress", ONLY_NUMBER_WITH_DECIMAL)
            lbldramt.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateForm();")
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

                    If Me.ddluservice.SelectedItem.Value = "35" Then

                        obj.atmid = lblatmid.Text
                        obj.dailyrunatmid = lbldratmid.Text
                        obj.dailyrunid = Request.QueryString("id")
                        obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                        obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                        obj.atmofficer1id = Me.ddlatmoff1.SelectedValue
                        obj.atmofficer2id = Me.ddlatmoff2.SelectedValue

                        If Me.lblvehicletype.Value = "Public Transport" Then
                            obj.km = 0
                        Else
                            obj.km = txtkm.Text
                        End If


                        obj.LiablityAmt = lbldramt.Text
                        obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim
                        obj.counted = Me.cbCompleted.Checked

                        obj.comodity = Me.ddlcomodity.SelectedValue
                        obj.FuelAmt = Me.txtFuelAmt.Text
                        obj.FuelQty = Me.txtFuelQty.Text

                        obj.PaymentModeId = ddlPaymentMode.SelectedItem.Value
                        obj.VendorId = ddlVendor.SelectedItem.Value
                        obj.CouponNo = txtCoupon.Text
                        obj.FuelTypeId = ddlFuelType.SelectedItem.Value
                        obj.FuelSubTypeId = ddlFuelSubType.SelectedItem.Value
                        obj.FuelUnitId = ddlFuelUnit.SelectedItem.Value
                        obj.FuelRate = txtFuelRate.Text



                        obj.ModifiedBy = Session("UserId")
                        obj.AddedBy = Session("UserId")
                        If isValidatePrevKM(obj.arrivaltime, obj.km) Then


                            Dim res As Integer


                            If Me.lblupdate.Text = "F" Then '' INSERT 
                                'res = obj.CheckValidKmTime()
                                res = obj.CheckValidKmTimeforservice()
                            Else
                                'res = obj.CheckValidKmTimeforservice()
                                'res = obj.CheckValidKmTime()
                                res = obj.CheckValidKmTimeforservice()
                            End If

                            If res = 0 Then
                                Dim flagsta As Integer = 0
                                If lblupdate.Text = "F" Then

                                    Dim check_data_entry As Integer = obj.Check_Atm_Entry()

                                    If check_data_entry = 0 Or LblCheck.Text = "False" Then
                                        If PaymentModeId = 0 Then
                                            Dim dtamount As DataTable = Getioclamount(lblvehicleid.Value, txtstartdate.Text.Trim)
                                            Dim stramt As String = ""

                                            If dtamount.Rows.Count > 0 Then

                                                For Each dr As DataRow In dtamount.Rows
                                                    stramt = stramt & "," & dr("amount")
                                                    If txtFuelAmt.Text.Trim = dr("amount") Then
                                                        flagsta = 1
                                                        result = obj.InsertAd_HocStopFuel()
                                                        Exit For
                                                    End If
                                                Next
                                            Else
                                                flagsta = 2
                                                result = obj.InsertAd_HocStopFuel()
                                            End If

                                            If flagsta = 0 Then
                                                Me.lblmesg.Text = "<b><i><font color=red size=2>Fuel Amount is Not matched with IOCL Amounts" & stramt & " </font></i></b>"
                                            End If
                                        Else
                                            flagsta = 2
                                            result = obj.InsertAd_HocStopFuel()
                                        End If



                                    Else
                                        Me.lblmesg.Text = "<b><i><font color=red size=2>Stop Already Exists. Press Submit button to save.</font></i></b>"
                                        RaiseEvent BindDataAtm()
                                        LblCheck.Text = "False"
                                    End If

                                ElseIf lblupdate.Text = "T" Then
                                    If PaymentModeId = 0 Then
                                        Dim dtamount As DataTable = Getioclamount(lblvehicleid.Value, txtstartdate.Text.Trim)
                                        Dim stramt As String = ""
                                        If dtamount.Rows.Count > 0 Then

                                            For Each dr As DataRow In dtamount.Rows
                                                stramt = stramt & "," & dr("amount")
                                                If txtFuelAmt.Text.Trim = dr("amount") Then
                                                    flagsta = 1
                                                    result = obj.UpdateAd_HocStopFuel()
                                                    Exit For
                                                End If
                                            Next


                                        Else
                                            flagsta = 2
                                            result = obj.UpdateAd_HocStopFuel()
                                        End If

                                        If flagsta = 0 Then

                                            Me.lblmesg.Text = "<b><i><font color=red size=2>Fuel Amount is Not matched with IOCL Amounts" & stramt & " </font></i></b>"
                                        End If
                                    Else
                                        flagsta = 2
                                        result = obj.UpdateAd_HocStopFuel()
                                    End If
                                End If
                                If flagsta = 2 Or flagsta = 1 Then
                                    If result > 0 Or (result = 0 And lblupdate.Text = "T") Then
                                        Me.lblmesg.Text = REC_ADDED
                                        RaiseEvent BindDataAtm()
                                        If Request.QueryString("isch") = 1 Then
                                            Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
                                            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                        End If
                                    ElseIf result = 0 Then
                                        Me.lblmesg.Text = "<b><i><font color=red size=2>Stop Already Exists. Press Submit button to save.</font></i></b>"
                                    ElseIf result = -3 Then
                                        Me.lblmesg.Text = REC_EXISTS_TIME
                                    ElseIf result = -1 Then
                                        Me.lblmesg.Text = REC_EXISTS
                                    ElseIf result = -4 Then
                                        Dim name As String
                                        name = GetAtmStatus(lblatmid.Text, Request.QueryString("id"))
                                        'Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is allready added By " & name
                                        Me.lblmesg.Text = "Stop " & lblatme.Text & "is allready added in Route By " & name & "still do you want to add ?"
                                        Me.lblmesg.ForeColor = Color.Red
                                    ElseIf result = -6 Then
                                        Me.lblmesg.Text = "<b><i><font color=red size=2>Month End Done For Branch In VMS </font></i></b>"
                                    Else
                                        Me.lblmesg.Text = CONTACT_ADMIN
                                    End If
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

                    Else

                        obj.atmid = lblatmid.Text
                        obj.dailyrunatmid = lbldratmid.Text
                        obj.dailyrunid = Request.QueryString("id")
                        obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                        obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                        obj.atmofficer1id = Me.ddlatmoff1.SelectedValue
                        obj.atmofficer2id = Me.ddlatmoff2.SelectedValue

                        If Me.lblvehicletype.Value = "Public Transport" Then
                            obj.km = 0
                        Else
                            obj.km = txtkm.Text
                        End If


                        obj.LiablityAmt = lbldramt.Text
                        obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim
                        obj.counted = Me.cbCompleted.Checked

                        obj.comodity = Me.ddlcomodity.SelectedValue
                        obj.parcelvalue = Me.txtvalue.Text
                        obj.qty = Me.TxtQty.Text

                        obj.ModifiedBy = Session("UserId")
                        obj.AddedBy = Session("UserId")
                        If isValidatePrevKM(obj.arrivaltime, obj.km) Then


                            Dim res As Integer


                            If Me.lblupdate.Text = "F" Then '' INSERT 
                                'res = obj.CheckValidKmTime()
                                res = obj.CheckValidKmTimeforservice()
                            Else
                                'res = obj.CheckValidKmTimeforservice()
                                'res = obj.CheckValidKmTime()
                                res = obj.CheckValidKmTimeforservice()
                            End If

                            If res = 0 Then
                                If lblupdate.Text = "F" Then

                                    Dim check_data_entry As Integer = obj.Check_Atm_Entry()

                                    If check_data_entry = 0 Or LblCheck.Text = "False" Then
                                        result = obj.InsertAd_HocStop()
                                    Else
                                        Me.lblmesg.Text = "<b><i><font color=red size=2>Stop Already Exists. Press Submit button to save.</font></i></b>"
                                        RaiseEvent BindDataAtm()
                                        LblCheck.Text = "False"
                                    End If

                                ElseIf lblupdate.Text = "T" Then
                                    result = obj.UpdateAd_HocStop()
                                End If

                                If result > 0 Or (result = 0 And lblupdate.Text = "T") Then
                                    Me.lblmesg.Text = REC_ADDED
                                    RaiseEvent BindDataAtm()
                                    If Request.QueryString("isch") = 1 Then
                                        Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
                                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    End If
                                ElseIf result = 0 Then
                                    Me.lblmesg.Text = "<b><i><font color=red size=2>Stop Already Exists. Press Submit button to save.</font></i></b>"
                                ElseIf result = -3 Then
                                    Me.lblmesg.Text = REC_EXISTS_TIME
                                ElseIf result = -1 Then
                                    Me.lblmesg.Text = REC_EXISTS
                                ElseIf result = -4 Then
                                    Dim name As String
                                    name = GetAtmStatus(lblatmid.Text, Request.QueryString("id"))
                                    'Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is allready added By " & name
                                    Me.lblmesg.Text = "Stop " & lblatme.Text & "is allready added in Route By " & name & "still do you want to add ?"
                                    Me.lblmesg.ForeColor = Color.Red
                                ElseIf result = -6 Then
                                    Me.lblmesg.Text = "<b><i><font color=red size=2>Month End Done For Branch In VMS </font></i></b>"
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

        Protected Sub ddluservice_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
            Getvalid()
            If ddluservice.SelectedValue = 35 Then
                PaymentModeId = 0
                Branchid = LblBranchid.Text
                VendorId = 0

                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                obj.WhereClause = " where dailyrunid='" & Request.QueryString("id") & "'"
                itm = obj.GetDailyRun(False)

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
                GetFuelRate(LblBranchid.Text, itm(0).rundate, FuelSubTypeId)
            Else
                SetVisibleForRefuel(False)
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

        Protected Sub ddlFuelSubType_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlFuelSubType.SelectedIndexChanged

            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            obj.WhereClause = " where dailyrunid='" & Request.QueryString("id") & "'"
            itm = obj.GetDailyRun(False)
            If ddlFuelSubType.SelectedValue <> "" Then
                GetFuelRate(LblBranchid.Text, itm(0).rundate, ddlFuelSubType.SelectedValue)
            End If

        End Sub

        Protected Sub ddlFuelType_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlFuelType.SelectedIndexChanged
            If ddlFuelType.SelectedIndex > -1 Then
                BindFuelSubType()
                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                obj.WhereClause = " where dailyrunid='" & Request.QueryString("id") & "'"
                itm = obj.GetDailyRun(False)

                If ddlFuelSubType.SelectedIndex > -1 Then
                    GetFuelRate(LblBranchid.Text, itm(0).rundate, ddlFuelSubType.SelectedValue)
                End If
            End If
        End Sub


        Private Function Getioclamount(ByVal vehicleid As Integer, ByVal arrdate As String) As DataTable
            Dim sqlparams(1) As SqlParameter

            sqlparams(0) = New SqlParameter("@arrivaldate", arrdate)
            sqlparams(1) = New SqlParameter("@vehicleid", vehicleid)
            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_vehicleioclamount", sqlparams)

            Return ds.Tables(0)

        End Function


        Private Function Getstramout(ByVal vehicleid As Integer, ByVal arrdate As String) As String
            Dim dtamount As DataTable = Getioclamount(lblvehicleid.Value, txtstartdate.Text.Trim)
            Dim stramt As String = ""

            If dtamount.Rows.Count > 0 Then

                For Each dr As DataRow In dtamount.Rows

                    stramt = stramt & "," & dr("amount")

                Next

                stramt.Remove(0)
            

            End If

            Return stramt
        End Function
    End Class

End Namespace

