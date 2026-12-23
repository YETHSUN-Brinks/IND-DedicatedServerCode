Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data

Namespace BASS
    Public Class AdhocCIT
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
                Return Me.lblbilltocustomer.Text
            End Get
            Set(ByVal Value As String)
                Me.lblbilltocustomer.Text = Value
            End Set
        End Property
        Public Property StopID() As Integer
            Get
                Return Me.lblstopid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblstopid.Text = Value
            End Set
        End Property
        Public Property AtmOfficer1EmpID() As Integer
            Get
                Return Me.lblatmofficer1empid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblatmofficer1empid.Text = Value
            End Set
        End Property
        Public Property AtmOfficer2EmpID() As Integer
            Get
                Return Me.lblatmofficer2empid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblatmofficer2empid.Text = Value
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


                    If CdpType = "1" Then
                        ddluservice.Enabled = False
                    Else
                        ddluservice.Enabled = True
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
                Return txtparcelvalue.Text
            End Get
            Set(ByVal Value As String)
                txtparcelvalue.Text = Value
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
        Public Property SubStopTypeID() As Integer
            Get
                Return Me.lblsubstoptypeid.Text
            End Get
            Set(ByVal Value As Integer)
                Me.lblsubstoptypeid.Text = Value
            End Set
        End Property
        Public Property Adhoc_Activity() As String
            Get
                Return Me.lbladhocActivity.Text
            End Get
            Set(ByVal Value As String)
                Me.lbladhocActivity.Text = Value
            End Set
        End Property
        Public Property Adhoc_PickupDailyRunStopID() As String
            Get
                Return Me.lbladhoc_pickupdailyrunstopid.Text
            End Get
            Set(ByVal Value As String)
                Me.lbladhoc_pickupdailyrunstopid.Text = Value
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
        Public Property Action() As String
            Get
                Return Me.lblaction.Text
            End Get
            Set(ByVal Value As String)
                Me.lblaction.Text = Value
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
                GetAdhocStopData()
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
                'BindCityLimit()
            End If
            lblmesg.Text = ""
            If isupdate = "T" Then
                lbltitle.Text = "You are updating " & lblservice.Text & " Information"
            Else
                lbltitle.Text = "You are Adding " & lblservice.Text & " Information"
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

        Sub GetAdhocStopData()
            Dim DS As New DataSet()

            Dim constring As String = ConfigurationManager.AppSettings("connectionString").ToString()
            Using con As New SqlConnection(constring)
                Using da As New SqlDataAdapter("uspGetStopDetailForRouteDetailEntry_Adhoc", con)
                    da.SelectCommand.CommandType = CommandType.StoredProcedure
                    da.SelectCommand.Parameters.AddWithValue("@dailyrunid", dailyrunid)
                    da.SelectCommand.Parameters.AddWithValue("@dailyrunstopid", dailyrunatmid)
                    con.Open()
                    da.Fill(DS)
                    da.Dispose()
                    con.Close()
                    con.Dispose()
                End Using
            End Using

            Me.txtcustomername.Text = DS.Tables(0).Rows(0)("adhoc_customername").ToString()
            Me.lblsubstoptype.Text = DS.Tables(0).Rows(0)("substoptype").ToString()
            Me.lblatme.Text = DS.Tables(0).Rows(0)("stopname").ToString()
            Me.ddluservice.ClearSelection()
            Me.ddluservice.Items.FindByValue(DS.Tables(0).Rows(0)("servicetypeid").ToString()).Selected = True
            Me.txtpickupaddress.Text = DS.Tables(0).Rows(0)("adhoc_pickupaddress").ToString()
            Me.txtdepositaddress.Text = DS.Tables(0).Rows(0)("adhoc_deposit_delivery_Address").ToString()
            Me.ddlcomodity.ClearSelection()
            Me.ddlcomodity.Items.FindByValue(DS.Tables(0).Rows(0)("commodityid").ToString()).Selected = True
            Me.txtparcelvalue.Text = DS.Tables(0).Rows(0)("amount").ToString()
            Me.txtsrnumber.Text = DS.Tables(0).Rows(0)("adhoc_requestno").ToString()
            Me.txtcrnnumber.Text = DS.Tables(0).Rows(0)("adhoc_crnno").ToString()
            Me.txtaccountnumber.Text = DS.Tables(0).Rows(0)("adhoc_accountno").ToString()
            If DS.Tables(0).Rows(0)("adhoc_citylimit").ToString() <> "" Then
                Me.ddlcitylimit.ClearSelection()
                Me.ddlcitylimit.Items.FindByText(DS.Tables(0).Rows(0)("adhoc_citylimit").ToString()).Selected = True
            End If

            Me.ddluservice.Enabled = False


            If DS.Tables(0).Rows(0)("substoptype").ToString() = "Remitance" Then
                Me.txtcustomername.Enabled = False
                Me.spanSRNumberStar.Visible = False
                Me.rfvSRNumber.Enabled = False
                Me.spanCRNNumberStar.Visible = False
                Me.rfvCRNNumber.Enabled = False
                Me.spanAccountNumberStar.Visible = False
                Me.rfvAccountNumber.Enabled = False
                Me.ddlcomodity.Enabled = False

                Me.spanPickupAddress.InnerText = "Pickup Address (Bank)"
                Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"

                If DS.Tables(0).Rows(0)("servicetypeid").ToString() = "61" Then

                    If Action = "Insert" Then
                        Me.txtpickupaddress.Enabled = True
                        Me.txtdepositaddress.Enabled = True
                        Me.txtparcelvalue.Enabled = True
                        Me.txtsrnumber.Enabled = True
                        Me.txtcrnnumber.Enabled = True
                        Me.txtaccountnumber.Enabled = True
                        Me.ddlcitylimit.Enabled = True
                    Else
                        Me.txtpickupaddress.Enabled = False
                        Me.txtdepositaddress.Enabled = False
                        Me.txtparcelvalue.Enabled = False
                        Me.txtsrnumber.Enabled = False
                        Me.txtcrnnumber.Enabled = False
                        Me.txtaccountnumber.Enabled = False
                        Me.ddlcitylimit.Enabled = False
                    End If
                Else
                    Me.txtpickupaddress.Enabled = False
                    Me.txtdepositaddress.Enabled = False
                    Me.txtparcelvalue.Enabled = False
                    Me.txtsrnumber.Enabled = False
                    Me.txtcrnnumber.Enabled = False
                    Me.txtaccountnumber.Enabled = False
                    Me.ddlcitylimit.Enabled = False
                End If
            ElseIf DS.Tables(0).Rows(0)("substoptype").ToString() = "Home Banking" Then
                Me.txtcustomername.Enabled = True
                Me.spanSRNumberStar.Visible = True
                Me.rfvSRNumber.Enabled = True
                Me.spanCRNNumberStar.Visible = True
                Me.rfvCRNNumber.Enabled = True
                Me.spanAccountNumberStar.Visible = True
                Me.rfvAccountNumber.Enabled = True
                Me.spanCityLimitStar.Visible = False
                Me.rangeCityLimit.Enabled = False


                If DS.Tables(0).Rows(0)("adhoc_activitytype").ToString() = "Pickup" Then
                    Me.spanPickupAddress.InnerText = "Pickup Address (Customer)"
                    Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
                    If DS.Tables(0).Rows(0)("servicetypeid").ToString() = "61" Then

                        If Action = "Insert" Then
                            Me.txtpickupaddress.Enabled = True
                            Me.txtdepositaddress.Enabled = True
                            Me.txtparcelvalue.Enabled = True
                            Me.txtsrnumber.Enabled = True
                            Me.txtcrnnumber.Enabled = True
                            Me.txtaccountnumber.Enabled = True
                            Me.txtcustomername.Enabled = True
                            Me.ddlcomodity.Enabled = True
                            Me.ddlcitylimit.Enabled = True
                        Else
                            Me.txtpickupaddress.Enabled = False
                            Me.txtdepositaddress.Enabled = False
                            Me.txtparcelvalue.Enabled = False
                            Me.txtsrnumber.Enabled = False
                            Me.txtcrnnumber.Enabled = False
                            Me.txtaccountnumber.Enabled = False
                            Me.txtcustomername.Enabled = False
                            Me.ddlcomodity.Enabled = False
                            Me.ddlcitylimit.Enabled = False
                        End If
                    Else
                        Me.txtpickupaddress.Enabled = False
                        Me.txtdepositaddress.Enabled = False
                        Me.txtparcelvalue.Enabled = False
                        Me.txtsrnumber.Enabled = False
                        Me.txtcrnnumber.Enabled = False
                        Me.txtaccountnumber.Enabled = False
                        Me.txtcustomername.Enabled = False
                        Me.ddlcomodity.Enabled = False
                        Me.ddlcitylimit.Enabled = False
                    End If
                ElseIf DS.Tables(0).Rows(0)("adhoc_activitytype").ToString() = "Delivery" Then
                    If DS.Tables(0).Rows(0)("servicetypeid").ToString() = "61" Then
                        Me.spanPickupAddress.InnerText = "Pickup Address (Bank)"
                        Me.spanDepositAddress.InnerText = "Delivery Address (Customer)"
                        If Action = "Insert" Then
                            Me.txtpickupaddress.Enabled = True
                            Me.txtdepositaddress.Enabled = True
                            Me.txtparcelvalue.Enabled = True
                            Me.txtsrnumber.Enabled = True
                            Me.txtcrnnumber.Enabled = True
                            Me.txtaccountnumber.Enabled = True
                            Me.txtcustomername.Enabled = True
                            Me.ddlcomodity.Enabled = True
                            Me.ddlcitylimit.Enabled = True
                        Else
                            Me.txtpickupaddress.Enabled = False
                            Me.txtdepositaddress.Enabled = False
                            Me.txtparcelvalue.Enabled = False
                            Me.txtsrnumber.Enabled = False
                            Me.txtcrnnumber.Enabled = False
                            Me.txtaccountnumber.Enabled = False
                            Me.txtcustomername.Enabled = False
                            Me.ddlcomodity.Enabled = False
                            Me.ddlcitylimit.Enabled = False
                        End If
                    ElseIf DS.Tables(0).Rows(0)("servicetypeid").ToString() = "62" Then

                        Me.spanPickupAddress.InnerText = "Pickup Address (Bank)"
                        Me.spanDepositAddress.InnerText = "Delivery Address (Customer)"
                        Me.txtpickupaddress.Enabled = False
                        Me.txtdepositaddress.Enabled = False
                        Me.txtparcelvalue.Enabled = False
                        Me.txtsrnumber.Enabled = False
                        Me.txtcrnnumber.Enabled = False
                        Me.txtaccountnumber.Enabled = False
                        Me.txtcustomername.Enabled = False
                        Me.ddlcomodity.Enabled = False
                        Me.ddlcitylimit.Enabled = False
                    ElseIf DS.Tables(0).Rows(0)("servicetypeid").ToString() = "168" Then

                        Me.spanPickupAddress.InnerText = "Pickup Address (Customer)"
                        Me.spanDepositAddress.InnerText = "Deposit Address (Bank)"
                        Me.txtpickupaddress.Enabled = False
                        Me.txtdepositaddress.Enabled = False
                        Me.txtparcelvalue.Enabled = False
                        Me.txtsrnumber.Enabled = False
                        Me.txtcrnnumber.Enabled = False
                        Me.txtaccountnumber.Enabled = False
                        Me.txtcustomername.Enabled = False
                        Me.ddlcomodity.Enabled = False
                        Me.ddlcitylimit.Enabled = False
                    End If
                End If




            End If





        End Sub
        Sub BindCityLimit()

            ddlcomodity.Items.Add(New ListItem("--Select--", "-1"))
            ddlcomodity.Items.Add(New ListItem("Inter", "1"))
            ddlcomodity.Items.Add(New ListItem("Intra", "2"))
            ddlcomodity.SelectedIndex = 1
        End Sub
        Sub BindComodity()
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            ddlcomodity.DataSource = obj.GetComodity
            ddlcomodity.DataBind()
            obj.Dispose()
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

        Sub Getvalid()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            obj.WhereClause = " where servicetypeid = " & ddluservice.SelectedItem.Value
            itm = obj.Getservicetype(False)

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
        Public Function GetTime(ByVal mdate As DateTime) As String
            Return Format(mdate, "hh:mm")
        End Function
        Public Sub SetRequiredfield(ByVal val As Boolean)
            If val Then

            Else

            End If
        End Sub
        Sub ValidateValue()
            txtat.Attributes.Add("OnKeypress", ONLY_TIME)
            txtat.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Arrival Time"");")
            txtdepttime.Attributes.Add("OnKeypress", ONLY_TIME)
            'txtvalue.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtdepttime.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Depature Time"");")
            txtkm.Attributes.Add("OnKeypress", ONLY_NUMBER)
            btnsubmit.Attributes.Add("onClick", "return validateForm();")


        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim result, res As Integer

            Dim pval As String
            pval = txtparcelvalue.Text
            If pval = "" Then pval = 0

            Try
                If Page.IsValid = True Then
                    Getvalidsubmit()


                    If (_val = False) Or (_val = True And pval > 0) Then
                        obj.dailyrunatmid = lbldratmid.Text
                        obj.dailyrunid = Request.QueryString("id")
                        obj.arrivaltime = objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim)
                        obj.departuretime = objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim)
                        obj.comodityid = ddlcomodity.SelectedItem.Value.Trim
                        obj.parcelvalue = Me.txtparcelvalue.Text.Trim

                        obj.servicetypeid = ddluservice.SelectedItem.Value.Trim

                        obj.VehicleTypeId = VehicleTypeId
                        If VehicleTypeId = PublicTransport Then
                            obj.km = 0
                        Else
                            obj.km = txtkm.Text
                        End If

                        obj.routesheetid = routesheetid

                        obj.ModifiedBy = Session("UserId")
                        obj.AddedBy = Session("UserId")

                        If isValidatePrevKM(objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim), txtkm.Text) Then



                            res = obj.CheckValidKmTimeforservice()
                            If res = 0 Then
                                Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
                                Using con As SqlConnection = New SqlConnection(constring)
                                    Using cmd As SqlCommand = New SqlCommand("uspInsertUpdateDailyRouteSheetAdhocStopEntry_Adhoc", con)
                                        cmd.CommandType = CommandType.StoredProcedure
                                        cmd.Parameters.AddWithValue("@dailyrunstopid", dailyrunatmid)
                                        cmd.Parameters.AddWithValue("@dailyrunid", Request.QueryString("id"))
                                        cmd.Parameters.AddWithValue("@stopid", StopID)
                                        cmd.Parameters.AddWithValue("@atmofficer1empid", AtmOfficer1EmpID)
                                        cmd.Parameters.AddWithValue("@atmofficer2empid", AtmOfficer2EmpID)
                                        cmd.Parameters.AddWithValue("@km", txtkm.Text)
                                        cmd.Parameters.AddWithValue("@arrivaltime", objc.GetUSFormatDate(txtstartdate.Text.Trim & " " & txtat.Text.Trim))
                                        cmd.Parameters.AddWithValue("@departuretime", objc.GetUSFormatDate(txtstopdate.Text.Trim & " " & txtdepttime.Text.Trim))
                                        cmd.Parameters.AddWithValue("@commodityid", Me.ddlcomodity.SelectedItem.Value)
                                        cmd.Parameters.AddWithValue("@parcelvalue", Me.txtparcelvalue.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                                        cmd.Parameters.AddWithValue("@servicetypeid", Me.ddluservice.SelectedItem.Value)
                                        cmd.Parameters.AddWithValue("@adhoc_customername", Me.txtcustomername.Text)
                                        cmd.Parameters.AddWithValue("@adhoc_pickupaddress", Me.txtpickupaddress.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                                        cmd.Parameters.AddWithValue("@adhoc_depositaddress", Me.txtdepositaddress.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                                        cmd.Parameters.AddWithValue("@adhoc_srnumber", Me.txtsrnumber.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                                        cmd.Parameters.AddWithValue("@adhoc_crnnumber", Me.txtcrnnumber.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                                        cmd.Parameters.AddWithValue("@adhoc_accountnumber", Me.txtaccountnumber.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                                        cmd.Parameters.AddWithValue("@adhoc_citylimit", IIf(Me.ddlcitylimit.SelectedItem.Value = -1, "", Me.ddlcitylimit.SelectedItem.Text))
                                        cmd.Parameters.AddWithValue("@adhoc_remarks", Me.txtremarks.Text.Replace(vbCr, "").Replace(vbLf, "").Replace(vbTab, ""))
                                        cmd.Parameters.AddWithValue("@adhoc_pickupdailyrunstopid", Adhoc_PickupDailyRunStopID)
                                        cmd.Parameters.AddWithValue("@adhoc_activity", Adhoc_Activity)
                                        cmd.Parameters.AddWithValue("@substoptypeid", SubStopTypeID)
                                        cmd.Parameters.AddWithValue("@substoptype", Me.lblsubstoptype.Text)
                                        cmd.Parameters.AddWithValue("@addedby", Session("userid"))
                                        cmd.Parameters.AddWithValue("@action", Action)
                                        cmd.Parameters.Add("@retStatus", SqlDbType.VarChar, 10)
                                        cmd.Parameters("@retStatus").Direction = ParameterDirection.Output
                                        cmd.Parameters.Add("@retMessage", SqlDbType.VarChar, 500)
                                        cmd.Parameters("@retMessage").Direction = ParameterDirection.Output
                                        con.Open()
                                        cmd.ExecuteNonQuery()
                                        con.Close()

                                        If cmd.Parameters("@retStatus").Value = "Success" Then
                                            Me.lblmesg.Text = "<b><i><font color=black size=2>" & cmd.Parameters("@retMessage").Value & "</i></b>"
                                            Action = "Update"
                                            RaiseEvent BindDataAtm()
                                        Else
                                            Me.lblmesg.Text = "<b><i><font color=red size=2>" & cmd.Parameters("@retMessage").Value & "</i></b>"
                                        End If
                                    End Using
                                End Using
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


