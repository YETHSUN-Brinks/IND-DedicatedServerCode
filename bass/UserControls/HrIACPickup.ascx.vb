Imports System.Collections.Generic

Namespace BASS
    Public Class MiscTypeClassHRP
        Dim _miscid As Integer
        Public Property miscid() As Integer
            Get
                Return _miscid
            End Get
            Set(ByVal Value As Integer)
                _miscid = Value
            End Set
        End Property
        Dim _Misctype As String
        Public Property Misctype() As String
            Get
                Return _Misctype
            End Get
            Set(ByVal Value As String)
                _Misctype = Value
            End Set
        End Property

    End Class

    Public Class HrIACPickup
        Inherits System.Web.UI.UserControl
        Public Class BindData
            Inherits EventArgs

        End Class
        Event BindDataAtm()
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _arrivaltime As String
        Private _atmnumber As String
        Private _comodity As String
        Private _pieces As String
        Private _qty As String
        Private _parcelval As String
        Private _shipmentType As String
        Private _domesticAWB As String
        Private _serviceType As String
        Private _pickupstopname As String
        Private _billtocustomer As String
        Private _vehicleTypeId As String
        Private _pagename As String
        Protected WithEvents txtstarttime As System.Web.UI.WebControls.Label
        Protected WithEvents txtstoptime As System.Web.UI.WebControls.Label
        Dim serviceoperator As String
        Private _atmofficer1name As String
        Dim _atmoff1 As Integer
        Dim _atmoff2 As Integer
        Dim _rundate As String
        Dim _miscNo As Integer
        Dim _Misctype As String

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


        Public Property RunDate() As String
            Get
                Return Me.Lblrundate.Value
            End Get
            Set(ByVal Value As String)
                Me.Lblrundate.Value = Value
            End Set
        End Property
        Public Property RunTypeID() As String
            Get
                Return Me.lblruntype1id.Value
            End Get
            Set(ByVal Value As String)
                Me.lblruntype1id.Value = Value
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

        Public Property atmid() As Integer
            Get
                Return Me.lblatmid.Text
            End Get
            Set(ByVal Value As Integer)
                lblatmid.Text = Value
            End Set
        End Property

        Public Property Comodity() As String
            Get
                Return Me.ddlcomodity.SelectedItem.Text
            End Get
            Set(ByVal Value As String)
                ddlcomodity.ClearSelection()
                If Not ddlcomodity.Items.FindByValue(Value) Is Nothing Then
                    Me.ddlcomodity.SelectedItem.Text = Value
                End If
            End Set
        End Property
        Public Property Pagename() As String
            Get
                Return _pagename
            End Get
            Set(ByVal Value As String)
                _pagename = Value
            End Set
        End Property
        Public Property VehicleTypeId() As String
            Get
                Return _vehicleTypeId
            End Get
            Set(ByVal Value As String)
                _vehicleTypeId = Value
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

        Public Property pieces() As String
            Get
                Return Me.txtpieces.Text
            End Get
            Set(ByVal Value As String)
                Me.txtpieces.Text = Value
            End Set
        End Property
        Public Property Parcelval() As String
            Get
                Return Me.txtvalue.Text
            End Get
            Set(ByVal Value As String)
                Me.txtvalue.Text = Value
            End Set
        End Property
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

        Public Property shipmentTypeId() As Integer
            Get
                Return Me.ddlshipmenttype.SelectedValue
            End Get
            Set(ByVal Value As Integer)
                ddlshipmenttype.ClearSelection()
                If Not ddlshipmenttype.Items.FindByValue(Value) Is Nothing Then
                    Me.ddlshipmenttype.Items.FindByValue(Value).Selected = True
                End If
            End Set
        End Property
        Public Property DomesticAWB() As String
            Get
                Return Me.txtAWB.Text
            End Get
            Set(ByVal Value As String)
                Me.txtAWB.Text = Value
            End Set
        End Property
        Public Property ServiceType() As String
            Get
                Return Me.ddluservice.SelectedItem.Text
            End Get
            Set(ByVal Value As String)
                ddluservice.ClearSelection()
                If Not ddluservice.Items.FindByValue(Value) Is Nothing Then
                    Me.ddluservice.SelectedItem.Text = Value
                End If
            End Set
        End Property
        'Public Property Pickupstopname() As String
        '    Get
        '        Return Me.ddlpickup.SelectedItem.Text
        '    End Get
        '    Set(ByVal Value As String)
        '        ddlpickup.ClearSelection()
        '        If Not ddlpickup.Items.FindByValue(Value) Is Nothing Then
        '            Me.ddlpickup.SelectedItem.Text = Value
        '        End If
        '    End Set
        'End Property
        Public Property billtocustomer() As String
            Get
                Return Me.txtbilltocust.Text
            End Get
            Set(ByVal Value As String)
                Me.txtbilltocust.Text = Value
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
                End If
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
                    Getvalid()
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
        Public Property Branchid() As Integer
            Get
                Return Me.LblBranchid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.LblBranchid.Text = Value
                Me.BindAtmOfficer(Me.LblBranchid.Text)
            End Set
        End Property

        Public Property miscType() As String
            Get
                Return Me.ddlmiscType.SelectedItem.Value
            End Get
            Set(ByVal Value As String)
                ' BindService()
                ddlmiscType.ClearSelection()
                If Not ddlmiscType.Items.FindByValue(Value) Is Nothing Then
                    ddlmiscType.Items.FindByValue(Value).Selected = True
                    'Getvalid()
                End If
            End Set
        End Property
        Public Property miscNo() As Integer
            Get
                Return _miscNo
            End Get
            Set(ByVal Value As Integer)
                _miscNo = Value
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

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            If Not Page.IsPostBack Then
                ValidateValue()
                BindComodity()
                BindUnit()
                BindShipmenttype()
                lblvehicletypeid.Text = VehicleTypeId

                BindMiscType()
            End If
            lblmesg.Text = ""
            If isupdate = "T" Then
                lbltitle.Text = "You are updating IAC Information"
            Else
                'ddluservice.SelectedIndex = 0
                lbltitle.Text = "You are Adding IAC Information"
            End If
        End Sub
        Sub GetIACStopData()
            Dim obj As New BrinksArya.BusinessLogicLayer.Stops
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            obj.WhereClause = "where dailyrunstopid=" & lbldratmid.Text
            itm = obj.GetIACStopDtl()

            lbldratmid.Text = itm(0).Dailyrunstopid
            'Me.txtat.Text = GetTime(itm(0).arrivaltime)
            'Me.txtdepttime.Text = GetTime(itm(0).departuretime)

            'ddlcomodity.Items.FindByText(itm(0).Comodity).Selected = True
            'ddlshipmenttype.Items.FindByText(itm(0).shipmenttype).Selected = True

            'ddlcomodity.SelectedIndex = -1
            'ddlshipmenttype.SelectedIndex = -1
            ddlunit.SelectedIndex = -1
            If ddlunit.Items.FindByValue(itm(0).Unitid) IsNot Nothing Then
                ddlunit.SelectedValue = itm(0).Unitid
            End If
            txtpieces.Text = itm(0).pieces
            txtAWB.Text = itm(0).DomesticAWB
            txtmiscno.Text = itm(0).miscno
            If (itm(0).misctype <> "") Then
                ddlmiscType.SelectedIndex = -1
                ddlmiscType.Items.FindByText(itm(0).miscType).Selected = True
                'ddlmiscType.SelectedItem = itm(0).miscType
            Else
                ddlmiscType.SelectedIndex = 0
            End If

            Getvalid()
            txtqty.Text = Math.Abs(itm(0).qty)
            txtvalue.Text = Math.Abs(itm(0).parcelval)
            'If trpickup.Style.Value = "display:block" Then
            '    ddlpickup.SelectedIndex = -1
            '    ddlpickup.Items.FindByValue(itm(0).pickupdailyrunstopid).Selected = True
            'End If

            Me.txtkm.Text = itm(0).km
            Me.txtLiabilityamt.Text = itm(0).LiabilityAmount
            obj.Dispose()

        End Sub
        Sub BindComodity()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            ddlcomodity.DataSource = obj.GetComodity
            ddlcomodity.DataBind()
            obj.Dispose()
        End Sub
        Sub BindShipmenttype()
            Dim obj As New BrinksArya.BusinessLogicLayer.Shipmenttype
            ddlshipmenttype.DataSource = obj.GetShipmenttype
            ddlshipmenttype.DataBind()
            'Getvalid()
            obj.Dispose()
        End Sub
        Sub BindUnit()
            Dim obj As New BrinksArya.BusinessLogicLayer.Unit
            ddlunit.DataSource = obj.GetUnit
            ddlunit.DataBind()
            obj.Dispose()
        End Sub
        Sub BindService()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype

            If Me.lblruntype1id.Value = "5" Then
                obj.WhereClause = "where servicegroupid = (select servicegroupid from v_servicetype where servicetypeid = " & Me.lblgrpid.Text.Trim & ") and isamtrequired=0"
            Else
                obj.WhereClause = "where servicegroupid = (select servicegroupid from v_servicetype where servicetypeid = " & Me.lblgrpid.Text.Trim & ")"
            End If


            obj.OrderBy = " order by servicetype"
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
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            Dim objstop As New BrinksArya.BusinessLogicLayer.Stops

            If Me.ddluservice.SelectedValue > 0 Then


                obj.WhereClause = "where servicetypeid = " & Me.ddluservice.SelectedValue



                itm = obj.Getservicetype(False)
                SetRequiredfield(itm(0).[isamtrequired])
                _parcelval = itm(0).[isamtrequired]
                serviceoperator = itm(0).[operator]


                If (serviceoperator = False) Then
                    txtLiabilityamt.Enabled = True
                Else
                    txtLiabilityamt.Enabled = False
                End If



                'If itm(0).[operator] = "False" Then
                '    trpickup.Style.Value = "display:block"
                '    ddlpickup.DataSource = objstop.GetIACStops(objc.GetUSFormatDate(Me.Lblrundate.Value), billtocustomer, IIf(Me.lbldratmid.Text <> "", Me.lbldratmid.Text, 0))
                '    ddlpickup.DataBind()
                '    ddlpickup.Items.Insert(0, New ListItem("---Select---", 0))
                '    'validatorddlpickup.Enabled = True
                'Else
                '    trpickup.Style.Value = "display:none"
                '    'validatorddlpickup.Enabled = False
                'End If
            End If
            obj.Dispose()
            objstop.Dispose()
        End Sub
        Sub Getvalidsubmit()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)
            'SetRequiredfield(itm(0).[isamtrequired])
            _parcelval = itm(0).[isamtrequired]
            obj.Dispose()
        End Sub
        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "hh:mm")
        End Function
        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtat.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Arrival Time"");")
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            txtvalue.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtqty.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtpieces.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtdepttime.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Depature Time"");")
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateForm();")
            txtAWB.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtmiscno.Attributes.Add("OnKeypress", ONLY_NUMBER)
        End Sub
        Private Sub SubmitValue()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim result As Integer

            Try
                If Page.IsValid = True Then

                    obj.atmid = lblatmid.Text
                    obj.dailyrunatmid = lbldratmid.Text
                    obj.dailyrunid = Request.QueryString("id")
                    obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                    obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                    obj.atmofficer1id = Me.ddlatmoff1.SelectedValue 'ff1.SelectedValue
                    obj.atmofficer2id = Me.ddlatmoff2.SelectedValue
                    obj.MiscNo = txtmiscno.Text
                    obj.MiscType = ddlmiscType.SelectedItem.Text
                    If Me.lblvehicletype.Value = "Public Transport" Then
                        obj.km = 0
                    Else
                        obj.km = txtkm.Text
                    End If


                    If txtLiabilityamt.Text = "" Then
                        obj.LiabilityAmount = 0
                    Else
                        obj.LiabilityAmount = txtLiabilityamt.Text
                    End If

                    obj.servicetypeid = Me.ddluservice.SelectedItem.Value.Trim
                    'obj.counted = Me.cbCompleted.Checked

                    obj.comodity = Me.ddlcomodity.SelectedValue
                    obj.parcelvalue = txtvalue.Text.Trim
                    obj.qty = Me.txtqty.Text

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



                        'If isupdate = "T" Then
                        Dim res As Integer


                        If Me.lblupdate.Text = "F" Then '' INSERT 
                            res = obj.CheckValidKmTimeforservice()
                        Else
                            res = obj.CheckValidKmTimeforservice()
                        End If
                        obj.DomesticAWB = Me.txtAWB.Text.Trim
                        obj.Shipmenttypeid = Me.ddlshipmenttype.SelectedValue
                        obj.Unitid = Me.ddlunit.SelectedValue
                        obj.Pieces = Me.txtpieces.Text.Trim

                        'If Me.ddlpickup.SelectedValue = "" Then
                        obj.PickupDailyrunstopid = 0
                        'Else
                        '    obj.PickupDailyrunstopid = Me.ddlpickup.SelectedValue
                        'End If

                        If res = 0 Then
                            If lblupdate.Text = "F" Then

                                Dim check_data_entry As Integer = obj.Check_Atm_Entry()

                                If check_data_entry = 0 Or LblCheck.Text = "False" Then
                                    result = obj.InsertAd_HocIACStop()
                                Else
                                    Me.lblmesg.Text = "<b><i><font color=red size=2>Stop Already Exists. Press Submit button to save.</font></i></b>"
                                    RaiseEvent BindDataAtm()
                                    LblCheck.Text = "False"
                                End If

                            ElseIf lblupdate.Text = "T" Then
                                result = obj.UpdateAd_HocIACStop()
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
                                'ElseIf result = -4 Then
                                '    Dim name As String
                                '    name = GetAtmStatus(lblatmid.Text, Request.QueryString("id"))
                                '    Me.lblmesg.Text = "Stop " & lblatme.Text & "is allready added in Route By " & name & "still do you want to add ?"
                                '    Me.lblmesg.ForeColor = Color.Red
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
                            jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then prevoius or earlier data entry date and time and Km')<" & "/" & "script>"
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
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            SubmitValue()
        End Sub

        'Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
        'Dim objbill As New BrinksArya.BusinessLogicLayer.BiilToCust
        'Dim obj As New BrinksArya.BusinessLogicLayer.Stops
        'Dim objr As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
        'Dim objc As New BrinksArya.BusinessLogicLayer.Common

        'Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm

        'Dim result As Integer
        'Dim billtocustid As Integer
        'Dim pval As String
        'Dim res As Integer
        'pval = txtvalue.Text
        'If pval = "" Then pval = 0
        'Try
        'If Page.IsValid = True Then

        'objr.dailyrunid = Request.QueryString("id")
        'objr.km = txtkm.Text
        'objr.departuretime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
        'objr.arrivaltime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
        'objr.dailyrunatmid = dailyrunatmid

        'objr.VehicleTypeId = Convert.ToInt64(VehicleTypeId)
        'res = objr.CheckValidKmTimeforservice()
        'If (res = 0) Then



        'Getvalidsubmit()
        'If (_parcelval = False) Or (_parcelval = True And pval > 0) Then

        '    obj.DomesticAWB = txtAWB.Text
        '    obj.Dailyrunstopid = IIf(dailyrunatmid <> "", dailyrunatmid, 0)
        '    obj.dailyrunid = Request.QueryString("id")
        '    obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
        '    obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
        '    obj.Arrivaldt = (txtat.Text.Trim)
        '    obj.Departuredt = (txtdepttime.Text.Trim)
        '    obj.Unitid = ddlunit.SelectedValue.Trim
        '    obj.Pieces = txtpieces.Text.Trim
        '    obj.comodityid = ddlcomodity.SelectedValue.Trim
        '    'obj.billtocustomerid = billtocustid
        '    obj.Parcelval = txtvalue.Text.Trim
        '    obj.qty = txtqty.Text.Trim
        '    obj.servicetypeid = ddluservice.SelectedValue.Trim
        '    obj.Shipmenttypeid = ddlshipmenttype.SelectedValue.Trim
        '    obj.km = txtkm.Text

        '    If trpickup.Style.Value = "display:block" Then
        '        'If ddlpickup.Items.Count() = 1 Then
        '        '    Dim jscript As String
        '        '    jscript = "<script language=JavaScript>alert('Please select atleast one stop')<" & "/" & "script>"
        '        '    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '        'Else
        '        obj.PickupDailyrunstopid = ddlpickup.SelectedValue
        '        ' End If
        '    Else
        '        obj.PickupDailyrunstopid = 0
        '    End If


        '    '  obj.Shipmenttypeid = routesheetid
        '    'obj.counted = Me.cbCompleted.Checked
        '    obj.ModifiedBy = Session("UserId")
        '    obj.AddedBy = Session("UserId")
        '    If isupdate = "T" Then
        '        result = obj.UpdateIACStops()
        '        If result = 0 Then
        '            Me.lblmesg.Text = REC_MODIDIED
        '            RaiseEvent BindDataAtm()
        '        ElseIf result = -3 Then
        '            Me.lblmesg.Text = REC_EXISTS_TIME
        '        ElseIf result = -1 Then
        '            Me.lblmesg.Text = REC_EXISTS
        '        Else
        '            Me.lblmesg.Text = CONTACT_ADMIN
        '        End If
        '    Else
        '        result = obj.InsertAd_HocIACStop()
        '        If result = 0 Then
        '            Me.lblmesg.Text = REC_ADDED
        '            RaiseEvent BindDataAtm()
        '        ElseIf result = -3 Then
        '            Me.lblmesg.Text = REC_EXISTS_TIME
        '        ElseIf result = -1 Then
        '            Me.lblmesg.Text = REC_EXISTS
        '            ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
        '        ElseIf result = -4 Then
        '            Dim name As String
        '            name = GetAtmStatus(lbldratmid.Text)
        '            '' "Scheduled Call " & CIT.atmnumber & " is Cancelled By " & StatusCnt lblatme
        '            Me.lblmesg.Text = "Scheduled Call " & lblatme.Text & " is Cancelled By " & name
        '            Me.lblmesg.ForeColor = Color.Red
        '            ''' New Changes Made Ny Santosh R Dube as on 08/04/2009 (Start)
        '        Else
        '            Me.lblmesg.Text = CONTACT_ADMIN
        '        End If
        '    End If
        '    Else
        '    lblmesg.Text = "Parcel value should be greater than 0"
        '    End If 'by anand
        '        ElseIf res = 1 Then
        '    ' Check Through Dailyrun Table
        '    Dim jscript As String
        '    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater then Routesheet Header')<" & "/" & "script>"
        '    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '    Exit Sub
        '        Else
        '    ' Check Through Atm Table
        '    Dim jscript As String
        '    jscript = "<script language=JavaScript>alert('Departure Date and Time and Km can not be greater or less then prevoiush or earlier data entry date and time and Km')<" & "/" & "script>"
        '    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '    Exit Sub
        '        End If
        '        End If
        '    Catch ex As Exception
        '        TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '    End Try

        'End Sub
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

        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
        End Function

        Protected Sub ddluservice_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluservice.SelectedIndexChanged
            Getvalid()
        End Sub

        Sub BindMiscType()
            Dim lstmiscType As New List(Of MiscTypeClassHRP)
            lstmiscType.Add(New MiscTypeClassHRP() With {.miscid = 0, .Misctype = "---Select---"})
            lstmiscType.Add(New MiscTypeClassHRP() With {.miscid = 1, .Misctype = "HAWB No"})
            lstmiscType.Add(New MiscTypeClassHRP() With {.miscid = 2, .Misctype = "Local Challan No"})
            lstmiscType.Add(New MiscTypeClassHRP() With {.miscid = 3, .Misctype = "Airlines AWB No"})
            lstmiscType.Add(New MiscTypeClassHRP() With {.miscid = 4, .Misctype = "Invoice No"})
            lstmiscType.Add(New MiscTypeClassHRP() With {.miscid = 5, .Misctype = "Others challan/Gatepass no"})
            ddlmiscType.DataSource = lstmiscType
            ddlmiscType.DataBind()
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

    End Class


End Namespace




