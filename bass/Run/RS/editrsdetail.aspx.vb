Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class editrsdetail
        Inherits System.Web.UI.Page
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Textbox7 As System.Web.UI.WebControls.TextBox
        Protected WithEvents txt As System.Web.UI.WebControls.TextBox
        Protected WithEvents Textbox1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Textbox2 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Textbox3 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Textbox4 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Textbox5 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Textbox6 As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlatmo1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Dropdownlist1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents dgdispatch As System.Web.UI.WebControls.DataGrid
        Protected WithEvents lbsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents rv As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents vs As System.Web.UI.WebControls.ValidationSummary
        Dim atmcontrol As Control







        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Image As String
        Private Image_Name As String = Nothing
        Private SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Private PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")
        'Dim statusid As Integer
        Dim atmstatusid As Integer
        Dim rundate As String
        Dim Isallowed As Integer

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page heres
            Dim retval As Long
            HdnBranchid.Value = Convert.ToString(Session("branchid"))
            getpermationforbranchhoildayroute()

            If Not Page.IsPostBack Then
                Dim BassMst As MPBASSMain = Me.Master
                retval = BassMst.GetPermission("rslist.aspx")
                lbltitle.Text = "You are Updating Daily Route Sheet "

                Dim rid As String
                rid = Request.QueryString("rid")
                Dim dailyrunid As String
                dailyrunid = Request.QueryString("id")


                If (Request.QueryString("rid") = 3 Or Request.QueryString("rid") = 2) And Request.QueryString("dcv") = 1 Then
                    btnaddcase.Visible = False
                    btnaddatm.Visible = False
                    btnaddstop.Visible = True
                    btnaddadhocstop.Visible = True
                    Me.dgrs.Columns(6).Visible = True
                    Me.dgrs.Columns(5).HeaderText = "Start KM"
                Else
                    Me.dgrs.Columns(6).Visible = False
                End If

                If rid = 5 Then
                    Try
                        GetDailyRunInfo(Request.QueryString("id"))
                        BindRouteSheetAtm(Nothing)
                        BindRouteSheet(Nothing)
                        Hyperlink1.NavigateUrl = "rsatmtr.aspx?flg=1&id=" & Request.QueryString("id")
                        btnaddatm.Visible = False
                        btnaddstop.Visible = Session("IsAddStopAllowed")
                        btnaddadhocstop.Visible = Session("IsAddStopAllowed")
                        Hyperlink1.Visible = Session("IsBreakDown")
                        imbtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & Request.QueryString("id") & "');")
                    Catch ex As Exception
                        Call TrapError(ex)
                    End Try
                ElseIf rid = 4 Then
                    btnaddatm.Visible = False
                    btnaddstop.Visible = False
                    btnaddadhocstop.Visible = False
                    Hyperlink1.Visible = False
                    imbtransfer.Visible = False
                    GetDailyRunInfo(Request.QueryString("id"))
                    BindRouteSheetAtm(Nothing)
                    BindRouteSheet(Nothing)
                Else
                    Try
                        BindCaseInRoute()
                        GetDailyRunInfo(Request.QueryString("id"))
                        BindRouteSheetAtm(Nothing)
                        BindRouteSheet(Nothing)
                        Hyperlink1.NavigateUrl = "rsatmtr.aspx?flg=1&id=" & Request.QueryString("id")
                        If (Request.QueryString("rid") = 3 Or Request.QueryString("rid") = 2) And Request.QueryString("dcv") = 1 Then
                            btnaddatm.Visible = False
                        Else
                            btnaddatm.Visible = Session("IsAddAtmAllowed")
                        End If

                        btnaddstop.Visible = Session("IsAddStopAllowed")
                        btnaddadhocstop.Visible = Session("IsAddStopAllowed")
                        Hyperlink1.Visible = Session("IsBreakDown")
                        imbtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & Request.QueryString("id") & "');")
                    Catch ex As Exception
                        Call TrapError(ex)
                    End Try
                End If

                If Isallowed = 1 Then
                    Getisholiday(dailyrunid)
                ElseIf Isallowed = 0 Then

                End If


            End If
        End Sub
        Public Function getpermationforbranchhoildayroute() As DataTable
            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()
            Dim sqlquery As String = "SELECT *  from Tbl_BranchwiseImage where  IsallowedHoildayRoute=1 and brnachid = " + HdnBranchid.Value + ""
            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                Isallowed = 1
            Else
                Isallowed = 0
            End If
            Return dt


        End Function

        Sub Getisholiday(ByVal dailyrunid As String)
     Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
     Dim ds As DataSet
     obj.dailyrunid = dailyrunid
     ds = obj.ishoilday()

     If ds.Tables.Count > 0 Then
         If ds.Tables(0).Rows(0)("ishoilday") = 1 Then

             btnaddatm.Visible = False

         ElseIf ds.Tables(0).Rows(0)("ishoilday") = 0 Then
             If (Request.QueryString("rid") = 3 Or Request.QueryString("rid") = 2) And Request.QueryString("dcv") = 1 Then
                 btnaddatm.Visible = False
             ElseIf Request.QueryString("rid") = 4 Or Request.QueryString("rid") = 5 Then
                 btnaddatm.Visible = False
             Else
                 btnaddatm.Visible = Session("IsAddAtmAllowed")
             End If

         End If

     End If





 End Sub

        Sub GetDailyRunInfo(ByVal drid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim str, st, rundt As Date
            lblDailyrunid.Text = drid
            obj.WhereClause = " where dailyrunid='" & drid & "'"
            itm = obj.GetDailyRun(False)
            lblbranch.Text = itm(0).branchname
            Me.lblruno.Text = itm(0).runno
            Me.lblroute.Text = itm(0).routeno
            rundt = itm(0).rundate

            Me.lblrundate.Text = Format(rundt, "dd/MM/yyyy")
            Me.txtstopdate.Text = itm(0).stoprundate
            Session("rundt") = rundt
            str = itm(0).starttime()
            lblStartTime.Text = itm(0).starttime()
            Me.txtstartdate.Text = Format(str, "dd/MM/yyyy")
            Me.txtstarttime.Text = Format(str, "HH:mm")
            st = itm(0).endtime()
            Me.txtstoptime.Text = Format(st, "HH:mm")
            'Me.txtstopdate.Text = Format(st, "dd/MM/yyyy")
            'If String.Concat(Me.txtstopdate.Text, Me.txtstoptime.Text) = "01/01/190000:00" Then
            '    Me.txtstoptime.Text = ""
            '    Me.txtstopdate.Text = ""
            'End If
            Me.lblstartkm.Text = itm(0).kmout
            Me.lblstopkm.Text = itm(0).kmin

            Me.lblvehicleno.Text = itm(0).vehicleno
            Me.lblvehicleid.Text = itm(0).vehicleid
            Me.lblbranchid.Text = itm(0).branchid
            Me.lblvehicletype.Text = GetVehicleType(itm(0).vehicleid)
            If GetVehicleTypeId(itm(0).vehicleid) = PublicTransport Then
                Me.lblstartkm.Text = "N/A"
                Me.lblstopkm.Text = "N/A"
            End If

            obj.Dispose()
            itm = Nothing
        End Sub
        Public Overloads Sub BindRouteSheetAtm(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            Obj.dailyrunid = Request.QueryString("id")
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If


            dgrsatm.DataSource = Obj.GetDataReaderAtm
            dgrsatm.DataBind()
            Obj.Dispose()
        End Sub 'Bindbranchemployees....
        Public Overloads Sub BindRouteSheet(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            'Obj.WhereClause = "where dailyrunid='" & Request.QueryString("id") & "'"
            'Obj.OrderBy = " order by  km,arrivaltime"

            'dgrs.DataSource = Obj.GetRouteSheet(False)
            'dgrs.DataBind()

            Obj.dailyrunid = Request.QueryString("id")

            dgrs.DataSource = Obj.GetRouetSheetDataForEdit
            dgrs.DataBind()
            If Obj.GetRouetSheetDataForEdit.Tables(0).Rows.Count > 0 Then
                Session("ActiveATM") = Obj.GetRouetSheetDataForEdit.Tables(0).Rows(0)("DBCheque")
            End If

            Obj.Dispose()
        End Sub 'Bindbranchemployees
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRouteSheetAtm(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRouteSheetAtm(imgbtn.CommandName)
        End Sub

        Private Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property

        Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set

        End Property

        'Private Sub vbd_Click(ByVal sender As System.Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles vbd.Click
        '    Server.Transfer("vehiclebreakdown.aspx")
        'End Sub

        Private Sub dgrsatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgrsatm.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Private Function CheckCbrType(dailyrunatmid As Integer) As String
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim CbrType As String = Nothing
            Dim sdr As SqlDataReader
            o.dailyrunatmid = dailyrunatmid
            sdr = o.CheckCbrType()
            If sdr.HasRows Then
                While sdr.Read
                    CbrType = sdr.GetString(0)
                End While
            End If
            o.Dispose()
            sdr = Nothing
            Return CbrType
        End Function

        Private Function CheckentryType(dailyrunatmid As Integer) As String
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim CdpType As String
            Dim sdr As SqlDataReader
            o.dailyrunatmid = dailyrunatmid
            sdr = o.CheckCDPType()
            If sdr.HasRows Then
                While sdr.Read
                    CdpType = sdr.GetValue(0)
                End While
            End If
            o.Dispose()
            sdr = Nothing
            Return CdpType
        End Function

        Private Sub dgrsatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgrsatm.ItemCommand
            Dim str As Date
            Dim ds As New DataSet
            Dim sqlParams(0) As SqlParameter
            Dim isroutestarted As String


            If e.CommandName = "select" Then

                ATMC.Dispose()
                AtmSecur.Dispose()
                ATMS.Dispose()
                CIT.Dispose()
                ATMK.Dispose()
                IAC.Dispose()
                IACPickup.Dispose()
                Burial.Dispose()
                BNA.Dispose()
                AtmCRM.Dispose()
                AdhocCIT.Dispose()


                ATMC.Visible = False
                AtmSecur.Visible = False
                CIT.Visible = False
                ATMK.Visible = False
                ATMS.Visible = False
                IAC.Visible = False
                IACPickup.Visible = False
                Burial.Visible = False
                BNA.Visible = False
                AtmCRM.Visible = False
                AdhocCIT.Visible = False

                Dim operatorType As Boolean
                Dim cbrtype As String = "NO CBR"
                Dim cdptype As String
                Dim UpperLock, StopType As Integer
                Dim substoptypeid, substoptype As String
                substoptypeid = CType(e.Item.FindControl("lblsubstoptypeid"), Label).Text.Trim
                substoptype = CType(e.Item.FindControl("lblsubstoptype"), Label).Text.Trim
                UpperLock = CType(e.Item.FindControl("lblupperlockid"), Label).Text.Trim
                StopType = CType(e.Item.FindControl("lblstid"), Label).Text.Trim
                operatorType = CType(e.Item.FindControl("lbloperatorrsatm"), Label).Text.Trim

                Dim dratmid As String = dgrsatm.DataKeys(e.Item.ItemIndex)
                Dim VehicleTypeId As Integer = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                Dim val, otcval As String
                val = CType(e.Item.FindControl("lblisamtrequired"), Label).Text
                otcval = CType(e.Item.FindControl("lblisotccloserequired"), Label).Text
                'If (statusid = 3) Then

                'End If
                'End

                If UpperLock = 2 And StopType = 1 Then

                    sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetRouteAtmStopDetail", sqlParams)
                    'ATMC.enablevalidation = 1


                    ATMC.Visible = True
                    ATMC.isupdate = "F"

                    ATMC.dailyrunid = lblDailyrunid.Text
                    ATMC.routeDep = lblStartTime.Text
                    'ATMC.RouteKm = lblstartkm.Text
                    'ATMC.GetStopEntryDetails(0)

                    ATMC.VehicleTypeId = VehicleTypeId
                    cbrtype = CheckCbrType(CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    ATMC.cbrType = cbrtype
                    ATMC.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    ATMC.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    ATMC.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    ATMC.atmofficer1name = CType(e.Item.FindControl("lblatmofficer1"), Label).Text
                    ATMC.atmofficer1id = CType(e.Item.FindControl("lblatmofficer1id"), Label).Text


                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    Dim StatusCnt As String
                    StatusCnt = GetAtmStatus(ATMC.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        ATMC.Visible = False
                        LblStopStatus.Visible = True

                        '' Scheduled Call ICI.. is Cancelled By ...
                        LblStopStatus.Text = "Scheduled Call " & ATMC.atmnumber & " is Cancelled By " & StatusCnt
                    Else
                        ATMC.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)

                    If ATMC.lockopenvalue = 0 Then
                        ATMC.SetRequiredfield(val, False)
                    Else
                        ATMC.SetRequiredfield(val, otcval)
                    End If

                    str = lblStartTime.Text

                    'isroutestarted = CType(e.Item.FindControl("lblisroutestarted"), Label).Text

                    'If isroutestarted = "True" Then
                    '    str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    '    ATMC.arrivaltime = GetTime(str)
                    ATMC.arrivaldate = GetDate(str)
                    ATMC.deptdate = GetDate(str)
                    'End If

                    'ATMC.arrivaltime = GetTime(str)
                    'ATMC.arrivaldate = GetDate(str)


                    If VehicleTypeId = PublicTransport Then
                        ATMC.km = "0.0"
                    Else
                        ATMC.km = ""
                    End If

                    ATMC.auditcount = ""
                    ATMC.closeseal = ""
                    ATMC.dt = ""
                    ATMC.arrivaltime = ""


                    If Request.QueryString("rid") = 4 Then
                        Dim deptdate As Date
                        deptdate = CType(e.Item.FindControl("lbldeparturetime"), Label).Text
                        ATMC.dt = GetTime(deptdate)
                        ATMC.deptdate = GetDate(deptdate)
                        ATMC.isupdate = "T"
                    Else
                        ATMC.isupdate = "F"
                    End If

                    'ATMC.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    'ATMC.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text

                    ATMC.groupid = ds.Tables(0).Rows(0).Item("servicegroupid").ToString()
                    ATMC.serviceid = ds.Tables(0).Rows(0).Item("servicetypeid").ToString()

                    ATMC.dramt = CType(e.Item.FindControl("lbldramt"), Label).Text

                    If cbrtype = "NO CBR" Then
                        ATMC.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                        ATMC.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                    Else
                        Dim sdr As SqlDataReader

                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                ATMC.SwpAmt = sdr.GetValue(0)
                                ATMC.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            ATMC.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                            ATMC.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                        End If
                    End If


                ElseIf StopType = 2 Or StopType = 8 Then

                    If substoptypeid = "2" Or substoptypeid = "3" Then
                        Me.AdhocCIT.Visible = True
                        If substoptype = "Remitance" Then
                            Me.AdhocCIT.service = "You are adding Remitance Stop Information"
                        ElseIf substoptype = "Home Banking" Then
                            Me.AdhocCIT.service = "You are adding Home Banking Stop Information"
                        End If

                        AdhocCIT.Action = "Insert"
                        str = lblStartTime.Text
                        AdhocCIT.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                        AdhocCIT.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                        AdhocCIT.dailyrunid = lblDailyrunid.Text
                        AdhocCIT.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                        AdhocCIT.routeDep = lblStartTime.Text
                        AdhocCIT.stopid = dgrsatm.DataKeys(e.Item.ItemIndex)

                        'IACPickup.arrivaltime = GetTime(str)
                        AdhocCIT.arrivaldate = GetDate(str)
                        AdhocCIT.arrivaltime = ""


                        AdhocCIT.km = ""
                        AdhocCIT.dt = ""

                        AdhocCIT.atmofficer1empid = CType(e.Item.FindControl("lblatmofficer1id"), Label).Text
                        AdhocCIT.atmofficer2empid = CType(e.Item.FindControl("lblatmofficer2id"), Label).Text
                        AdhocCIT.Adhoc_Activity = CType(e.Item.FindControl("lblAdhoc_Activity"), Label).Text
                        AdhocCIT.Adhoc_PickupDailyRunStopID = CType(e.Item.FindControl("lbladhoc_pickupdailyrunstopid"), Label).Text
                        AdhocCIT.SubStopTypeID = CType(e.Item.FindControl("lblsubstoptypeid"), Label).Text

                        AdhocCIT.deptdate = GetDate(str)
                        AdhocCIT.runtypeid = Request.QueryString("rid")
                        AdhocCIT.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text

                        AdhocCIT.VehicleTypeId = Convert.ToString(VehicleTypeId) 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text


                        If val = "False" Then
                            AdhocCIT.SetRequiredfield(False)
                        Else
                            AdhocCIT.SetRequiredfield(True)
                        End If
                        Dim StatusCnt As String
                        StatusCnt = GetStopStatus(AdhocCIT.dailyrunatmid)

                        If Not StatusCnt Is Nothing Then
                            AdhocCIT.Visible = False
                            LblStopStatus.Visible = True
                            LblStopStatus.Text = "Scheduled Call " & AdhocCIT.serviceid & " is Cancelled By " & StatusCnt
                        Else
                            AdhocCIT.Visible = True
                            LblStopStatus.Visible = False
                        End If
                        ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                        AdhocCIT.isupdate = "F"



                    Else

                        Me.CIT.Visible = True
                        CIT.service = "You are Adding CIT Stop Information"
                        CIT.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                        'str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                        str = lblStartTime.Text
                        CIT.dailyrunid = lblDailyrunid.Text
                        CIT.routeDep = lblStartTime.Text
                        'CIT.RouteKm = lblstartkm.Text
                        'CIT.GetStopEntryDetails(0)

                        CIT.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text

                        'CIT.arrivaltime = GetTime(str)
                        CIT.arrivaldate = GetDate(str)
                        CIT.arrivaltime = ""

                        If VehicleTypeId = PublicTransport Then
                            CIT.km = "0.0"
                        Else
                            CIT.km = ""
                        End If

                        If val = "False" Then
                            CIT.SetRequiredfield(False)
                        Else
                            CIT.SetRequiredfield(True)
                        End If
                        CIT.dt = ""
                        CIT.deptdate = GetDate(str)
                        CIT.pv = "0"
                        CIT.qty = "1"
                        CIT.runtypeid = Request.QueryString("rid")
                        CIT.liabilityAmt = CType(e.Item.FindControl("lbldramt"), Label).Text
                        CIT.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                        CIT.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                        cdptype = CheckentryType(CType(e.Item.FindControl("lbldratmid"), Label).Text)
                        CIT.CdpType = cdptype
                        CIT.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                        CIT.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                        CIT.branchid = lblbranchid.Text
                        If CIT.serviceid = 35 Then
                            CIT.SetVisibleForRefuel(True)

                            CIT.PaymentModeId = 0
                            CIT.branchid = lblbranchid.Text
                            CIT.VendorId = 0

                            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                            obj.vehicleid = lblvehicleid.Text
                            Dim dsveh As DataSet = obj.GetFuelDataByVehicle()
                            If dsveh.Tables(0).Rows.Count > 0 Then
                                CIT.FuelTypeId = dsveh.Tables(0).Rows(0)("fuelid").ToString()
                                CIT.FuelUnitId = dsveh.Tables(0).Rows(0)("unitid").ToString()
                            End If
                            CIT.FuelAmt = "0"
                            CIT.FuelRate = "1"
                            CIT.FuelQty = "1"
                            CIT.CouponNo = ""
                            ' CIT.FuelTypeId = 0
                            CIT.FuelSubTypeId = 0
                            ' CIT.FuelUnitId = 0
                            CIT.GetFuelRate(lblbranchid.Text, str, CIT.FuelSubTypeId)
                        Else
                            CIT.SetVisibleForRefuel(False)
                        End If


                        ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                        Dim StatusCnt As String
                        StatusCnt = GetStopStatus(CIT.dailyrunatmid)

                        If Not StatusCnt Is Nothing Then
                            CIT.Visible = False
                            LblStopStatus.Visible = True
                            LblStopStatus.Text = "Scheduled Call " & CIT.atmnumber & " is Cancelled By " & StatusCnt
                        Else
                            CIT.Visible = True
                            LblStopStatus.Visible = False
                        End If
                        ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)

                        CIT.isupdate = "F"

                        'added by prashant more for Burial 
                    End If
                ElseIf StopType = 7 Then

                    Me.Burial.Visible = True
                    Burial.service = "You are Adding Burial Stop Information"
                    Burial.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    'str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    str = lblStartTime.Text
                    Burial.dailyrunid = lblDailyrunid.Text
                    Burial.routeDep = lblStartTime.Text
                    'CIT.RouteKm = lblstartkm.Text
                    'CIT.GetStopEntryDetails(0)

                    Burial.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text

                    'CIT.arrivaltime = GetTime(str)
                    Burial.arrivaldate = GetDate(str)
                    Burial.arrivaltime = ""

                    If VehicleTypeId = PublicTransport Then
                        Burial.km = "0.0"
                    Else
                        Burial.km = ""
                    End If

                    If val = "False" Then
                        Burial.SetRequiredfield(False)
                    Else
                        Burial.SetRequiredfield(True)
                    End If
                    Burial.dt = ""
                    Burial.deptdate = GetDate(str)
                    Burial.pv = "0"
                    Burial.qty = "1"
                    Burial.runtypeid = Request.QueryString("rid")
                    Burial.liabilityAmt = CType(e.Item.FindControl("lbldramt"), Label).Text
                    Burial.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    Burial.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    cdptype = CheckentryType(CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    Burial.CdpType = cdptype
                    Burial.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    Burial.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                    Burial.branchid = lblbranchid.Text
                    If Burial.serviceid = 35 Then
                        Burial.SetVisibleForRefuel(True)

                        Burial.PaymentModeId = 0
                        Burial.branchid = lblbranchid.Text
                        Burial.VendorId = 0

                        Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                        obj.vehicleid = lblvehicleid.Text
                        Dim dsveh As DataSet = obj.GetFuelDataByVehicle()
                        If dsveh.Tables(0).Rows.Count > 0 Then
                            Burial.FuelTypeId = dsveh.Tables(0).Rows(0)("fuelid").ToString()
                            Burial.FuelUnitId = dsveh.Tables(0).Rows(0)("unitid").ToString()
                        End If
                        Burial.FuelAmt = "0"
                        Burial.FuelRate = "1"
                        Burial.FuelQty = "1"
                        Burial.CouponNo = ""
                        ' CIT.FuelTypeId = 0
                        Burial.FuelSubTypeId = 0
                        ' CIT.FuelUnitId = 0
                        Burial.GetFuelRate(lblbranchid.Text, str, Burial.FuelSubTypeId)
                    Else
                        Burial.SetVisibleForRefuel(False)
                    End If


                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    Dim StatusCnt As String
                    StatusCnt = GetStopStatus(Burial.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        Burial.Visible = False
                        LblStopStatus.Visible = True
                        LblStopStatus.Text = "Scheduled Call " & Burial.atmnumber & " is Cancelled By " & StatusCnt
                    Else
                        Burial.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)

                    Burial.isupdate = "F"




                    '''' Changes Made By Santosh R Dube on 08-12-2008 (Start)

                    '''' Changes Made By Santosh R Dube on 08-12-2008 (End)


                ElseIf StopType = 6 Then
                    sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetRouteAtmStopDetail", sqlParams)
                    AtmCRM.dailyrunid = lblDailyrunid.Text
                    AtmCRM.routeDep = lblStartTime.Text

                    str = lblStartTime.Text
                    AtmCRM.StoptypeID = 6
                    AtmCRM.Visible = True
                    AtmCRM.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    AtmCRM.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    cbrtype = CheckCbrType(CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    AtmCRM.cbrType = cbrtype
                    AtmCRM.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    AtmCRM.iscbrrequired = ds.Tables(0).Rows(0)("iscbrrequired")
                    AtmCRM.CRM_Operator = ds.Tables(0).Rows(0)("CRM_Operator")
                    If val = "False" Then
                        AtmCRM.SetRequiredfield(False)
                    Else
                        AtmCRM.SetRequiredfield(True)
                    End If
                    AtmCRM.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    AtmCRM.atmofficer1name = CType(e.Item.FindControl("lblatmofficer1"), Label).Text

                    'isroutestarted = CType(e.Item.FindControl("lblisroutestarted"), Label).Text

                    'If isroutestarted = "True" Then
                    '    str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    '    ATMS.arrivaltime = GetTime(str)
                    '    ATMS.arrivaldate = GetDate(str)
                    'End If

                    AtmCRM.arrivaldate = GetDate(str)
                    AtmCRM.arrivaltime = ""



                    'ATMS.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    'ATMS.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text

                    If ds IsNot Nothing Then
                        AtmCRM.groupid = ds.Tables(0).Rows(0).Item("servicegroupid").ToString()
                        AtmCRM.serviceid = ds.Tables(0).Rows(0).Item("servicetypeid").ToString()
                    End If

                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    Dim StatusCnt As String
                    StatusCnt = GetAtmStatus(AtmCRM.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        AtmCRM.Visible = False
                        LblStopStatus.Visible = True
                        '' Scheduled Call ICI.. is Cancelled By ...
                        LblStopStatus.Text = "Scheduled Call " & AtmCRM.atmnumber & " is Cancelled By " & StatusCnt
                    Else
                        AtmCRM.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)


                    If VehicleTypeId = PublicTransport Then
                        AtmCRM.km = "0.0"
                    Else
                        AtmCRM.km = ""
                    End If

                    AtmCRM.dt = ""
                    AtmCRM.deptdate = GetDate(str)
                    AtmCRM.dramt = CType(e.Item.FindControl("lbldramt"), Label).Text
                    AtmCRM.oprresult = 0
                    AtmCRM.locktypeid = CType(e.Item.FindControl("lblupperlockid"), Label).Text
                    If Request.QueryString("rid") = 4 Then
                        Dim deptdate As Date
                        deptdate = CType(e.Item.FindControl("lbldeparturetime"), Label).Text
                        AtmCRM.dt = GetTime(deptdate)
                        AtmCRM.deptdate = GetDate(deptdate)
                        AtmCRM.isupdate = "T"
                    Else
                        AtmCRM.isupdate = "F"
                    End If
                    If cbrtype = "NO CBR" Then
                        AtmCRM.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                        AtmCRM.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                    Else
                        Dim sdr As SqlDataReader

                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                AtmCRM.SwpAmt = sdr.GetValue(0)
                                AtmCRM.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            AtmCRM.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                            AtmCRM.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                        End If
                        sdr = Nothing
                    End If
                    AtmCRM.service = "You are Adding  CRM Information"
                ElseIf (UpperLock = 1 Or UpperLock = 3 Or UpperLock = 4) And StopType = 1 Then

                    sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetRouteAtmStopDetail", sqlParams)
                    ATMS.dailyrunid = lblDailyrunid.Text
                    ATMS.routeDep = lblStartTime.Text
                    str = lblStartTime.Text
                    ATMS.StoptypeID = 1
                    ATMS.Visible = True
                    ATMS.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    ATMS.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    cbrtype = CheckCbrType(CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    ATMS.cbrType = cbrtype
                    ATMS.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text


                    If val = "False" Then
                        ATMS.SetRequiredfield(False)
                    Else
                        ATMS.SetRequiredfield(True)
                    End If
                    ATMS.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    ATMS.atmofficer1name = CType(e.Item.FindControl("lblatmofficer1"), Label).Text

                    'isroutestarted = CType(e.Item.FindControl("lblisroutestarted"), Label).Text

                    'If isroutestarted = "True" Then
                    '    str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    '    ATMS.arrivaltime = GetTime(str)
                    '    ATMS.arrivaldate = GetDate(str)
                    'End If

                    ATMS.arrivaldate = GetDate(str)
                    ATMS.arrivaltime = ""




                    'ATMS.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    'ATMS.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text

                    If ds IsNot Nothing Then
                        ATMS.groupid = ds.Tables(0).Rows(0).Item("servicegroupid").ToString()
                        ATMS.serviceid = ds.Tables(0).Rows(0).Item("servicetypeid").ToString()
                    End If

                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    Dim StatusCnt As String
                    StatusCnt = GetAtmStatus(ATMS.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        ATMS.Visible = False
                        LblStopStatus.Visible = True
                        '' Scheduled Call ICI.. is Cancelled By ...
                        LblStopStatus.Text = "Scheduled Call " & ATMS.atmnumber & " is Cancelled By " & StatusCnt
                    Else
                        ATMS.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)


                    If VehicleTypeId = PublicTransport Then
                        ATMS.km = "0.0"
                    Else
                        ATMS.km = ""
                    End If

                    ATMS.dt = ""
                    ATMS.deptdate = GetDate(str)
                    ATMS.dramt = CType(e.Item.FindControl("lbldramt"), Label).Text
                    ATMS.oprresult = 0
                    ATMS.locktypeid = CType(e.Item.FindControl("lblupperlockid"), Label).Text
                    If Request.QueryString("rid") = 4 Then
                        Dim deptdate As Date
                        deptdate = CType(e.Item.FindControl("lbldeparturetime"), Label).Text
                        ATMS.dt = GetTime(deptdate)
                        ATMS.deptdate = GetDate(deptdate)
                        ATMS.isupdate = "T"
                    Else
                        ATMS.isupdate = "F"
                    End If
                    If cbrtype = "NO CBR" Then
                        ATMS.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                        ATMS.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                    Else
                        Dim sdr As SqlDataReader

                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                ATMS.SwpAmt = sdr.GetValue(0)
                                ATMS.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            ATMS.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                            ATMS.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                        End If
                        sdr = Nothing
                    End If

                    'New template  for  Securam
                ElseIf UpperLock = 5 And StopType = 1 Then
                    sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetRouteAtmStopDetail", sqlParams)
                    AtmSecur.dailyrunid = lblDailyrunid.Text
                    AtmSecur.routeDep = lblStartTime.Text
                    str = lblStartTime.Text
                    AtmSecur.StoptypeID = 1
                    AtmSecur.Visible = True
                    AtmSecur.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    AtmSecur.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    cbrtype = CheckCbrType(CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    AtmSecur.cbrType = cbrtype
                    AtmSecur.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text


                    If val = "False" Then
                        AtmSecur.SetRequiredfield(False)
                    Else
                        AtmSecur.SetRequiredfield(True)
                    End If
                    AtmSecur.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    AtmSecur.atmofficer1name = CType(e.Item.FindControl("lblatmofficer1"), Label).Text

                    'isroutestarted = CType(e.Item.FindControl("lblisroutestarted"), Label).Text

                    'If isroutestarted = "True" Then
                    '    str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    '    ATMS.arrivaltime = GetTime(str)
                    '    ATMS.arrivaldate = GetDate(str)
                    'End If

                    AtmSecur.arrivaldate = GetDate(str)
                    AtmSecur.arrivaltime = ""



                    'ATMS.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    'ATMS.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text

                    If ds IsNot Nothing Then
                        AtmSecur.groupid = ds.Tables(0).Rows(0).Item("servicegroupid").ToString()
                        AtmSecur.serviceid = ds.Tables(0).Rows(0).Item("servicetypeid").ToString()
                    End If

                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    Dim StatusCnt As String
                    StatusCnt = GetAtmStatus(AtmSecur.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        AtmSecur.Visible = False
                        LblStopStatus.Visible = True
                        '' Scheduled Call ICI.. is Cancelled By ...
                        LblStopStatus.Text = "Scheduled Call " & AtmSecur.atmnumber & " is Cancelled By " & StatusCnt
                    Else
                        AtmSecur.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)


                    If VehicleTypeId = PublicTransport Then
                        AtmSecur.km = "0.0"
                    Else
                        AtmSecur.km = ""
                    End If

                    AtmSecur.dt = ""
                    AtmSecur.deptdate = GetDate(str)
                    AtmSecur.dramt = CType(e.Item.FindControl("lbldramt"), Label).Text
                    AtmSecur.oprresult = 0
                    AtmSecur.locktypeid = CType(e.Item.FindControl("lblupperlockid"), Label).Text
                    If Request.QueryString("rid") = 4 Then
                        Dim deptdate As Date
                        deptdate = CType(e.Item.FindControl("lbldeparturetime"), Label).Text
                        AtmSecur.dt = GetTime(deptdate)
                        AtmSecur.deptdate = GetDate(deptdate)
                        AtmSecur.isupdate = "T"
                    Else
                        AtmSecur.isupdate = "F"
                    End If
                    If cbrtype = "NO CBR" Then
                        AtmSecur.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                        AtmSecur.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                    Else
                        Dim sdr As SqlDataReader

                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                AtmSecur.SwpAmt = sdr.GetValue(0)
                                AtmSecur.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            AtmSecur.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                            AtmSecur.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                        End If
                        sdr = Nothing
                    End If
                    'New template  for  BNA
                ElseIf StopType = 5 Then

                    sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetRouteAtmStopDetail", sqlParams)
                    BNA.dailyrunid = lblDailyrunid.Text
                    BNA.routeDep = lblStartTime.Text
                    str = lblStartTime.Text
                    BNA.StoptypeID = 5
                    BNA.Visible = True
                    BNA.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    BNA.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    cbrtype = CheckCbrType(CType(e.Item.FindControl("lbldratmid"), Label).Text)
                    BNA.cbrType = cbrtype
                    BNA.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text


                    If val = "False" Then
                        BNA.SetRequiredfield(False)
                    Else
                        BNA.SetRequiredfield(True)
                    End If
                    BNA.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    BNA.atmofficer1name = CType(e.Item.FindControl("lblatmofficer1"), Label).Text

                    'isroutestarted = CType(e.Item.FindControl("lblisroutestarted"), Label).Text

                    'If isroutestarted = "True" Then
                    '    str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    '    ATMS.arrivaltime = GetTime(str)
                    '    ATMS.arrivaldate = GetDate(str)
                    'End If

                    BNA.arrivaldate = GetDate(str)
                    BNA.arrivaltime = ""



                    'ATMS.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    'ATMS.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text

                    If ds IsNot Nothing Then
                        BNA.groupid = ds.Tables(0).Rows(0).Item("servicegroupid").ToString()
                        BNA.serviceid = ds.Tables(0).Rows(0).Item("servicetypeid").ToString()
                    End If

                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    Dim StatusCnt As String
                    StatusCnt = GetAtmStatus(BNA.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        BNA.Visible = False
                        LblStopStatus.Visible = True
                        '' Scheduled Call ICI.. is Cancelled By ...
                        LblStopStatus.Text = "Scheduled Call " & BNA.atmnumber & " is Cancelled By " & StatusCnt
                    Else
                        BNA.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)


                    If VehicleTypeId = PublicTransport Then
                        BNA.km = "0.0"
                    Else
                        BNA.km = ""
                    End If

                    BNA.dt = ""
                    BNA.deptdate = GetDate(str)
                    BNA.dramt = CType(e.Item.FindControl("lbldramt"), Label).Text
                    BNA.oprresult = 0
                    BNA.locktypeid = CType(e.Item.FindControl("lblupperlockid"), Label).Text
                    If Request.QueryString("rid") = 4 Then
                        Dim deptdate As Date
                        deptdate = CType(e.Item.FindControl("lbldeparturetime"), Label).Text
                        BNA.dt = GetTime(deptdate)
                        BNA.deptdate = GetDate(deptdate)
                        BNA.isupdate = "T"
                    Else
                        BNA.isupdate = "F"
                    End If
                    If cbrtype = "NO CBR" Then
                        BNA.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                        'BNA.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                    Else
                        Dim sdr As SqlDataReader

                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldratmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                BNA.SwpAmt = sdr.GetValue(0)
                                'BNA.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            BNA.SwpAmt = CType(e.Item.FindControl("lblswapamount"), Label).Text
                            ' BNA.RepAmt = CType(e.Item.FindControl("lblrepleamount"), Label).Text
                        End If
                        sdr = Nothing
                    End If
                ElseIf StopType = 3 Then

                    ATMK.AtmStopType = CType(e.Item.FindControl("lblatmstop"), Label).Text
                    ATMK.dailyrunid = lblDailyrunid.Text
                    ATMK.Visible = True
                    ATMK.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    'str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    str = lblStartTime.Text
                    'ATMK.arrivaltime = GetTime(str)
                    ATMK.arrivaldate = GetDate(str)
                    ATMK.arrivaltime = ""
                    ATMK.km = ""
                    ATMK.dt = ""
                    ATMK.deptdate = GetDate(str)
                    ATMK.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    ATMK.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    ATMK.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                    'ATMK.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    ATMK.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    If val = "False" Then
                        ATMK.SetRequiredfield(False)
                    Else
                        ATMK.SetRequiredfield(True)
                    End If
                    Dim StatusCnt As String
                    StatusCnt = GetStopStatus(ATMK.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        ATMK.Visible = False
                        LblStopStatus.Visible = True
                        LblStopStatus.Text = "Scheduled Call " & ATMK.serviceid & " is Cancelled By " & StatusCnt
                    Else
                        ATMK.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                    ATMK.isupdate = "F"
                    ATMK.service = "You are Adding  Kiosk Information"

                ElseIf StopType = 4 And operatorType = True Then
                    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    IACPickup.Visible = True
                    IACPickup.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    str = lblStartTime.Text
                    IACPickup.dailyrunid = lblDailyrunid.Text
                    IACPickup.routeDep = lblStartTime.Text


                    'IACPickup.arrivaltime = GetTime(str)
                    IACPickup.arrivaldate = GetDate(str)
                    IACPickup.arrivaltime = ""

                    IACPickup.km = ""
                    IACPickup.dt = ""
                    IACPickup.pieces = ""
                    IACPickup.DomesticAWB = ""
                    IACPickup.qty = ""
                    IACPickup.Parcelval = "0"
                    IACPickup.Pagename = "rs"
                    IACPickup.deptdate = GetDate(str)
                    IACPickup.runtypeid = Request.QueryString("rid")
                    IACPickup.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    IACPickup.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    IACPickup.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                    IACPickup.VehicleTypeId = Convert.ToString(VehicleTypeId) 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    IACPickup.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    ' IACPickup.miscNo = "0"

                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    'IAC.GetIACStopData()

                    ' IAC.qty = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    If val = "False" Then
                        IACPickup.SetRequiredfield(False)
                    Else
                        IACPickup.SetRequiredfield(True)
                    End If
                    Dim StatusCnt As String
                    StatusCnt = GetStopStatus(IACPickup.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        IACPickup.Visible = False
                        LblStopStatus.Visible = True
                        LblStopStatus.Text = "Scheduled Call " & IACPickup.serviceid & " is Cancelled By " & StatusCnt
                    Else
                        IACPickup.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                    IACPickup.isupdate = "F"
                    IACPickup.service = "You are Adding  IAC Pickup Stop Information"
                    '''''' Changes Made By Santosh R Dube on 05-10-2009 (End)

                ElseIf StopType = 4 And operatorType = False Then
                    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    IAC.Visible = True
                    IAC.atmnumber = CType(e.Item.FindControl("lblatm"), Label).Text
                    'str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                    str = lblStartTime.Text
                    IAC.dailyrunid = lblDailyrunid.Text
                    IAC.routeDep = lblStartTime.Text

                    'IAC.arrivaltime = GetTime(str)
                    IAC.arrivaldate = GetDate(str)
                    IAC.arrivaltime = ""
                    IAC.km = ""
                    IAC.dt = ""
                    IAC.pieces = ""
                    IAC.DomesticAWB = ""
                    IAC.qty = ""
                    IAC.Parcelval = "0"
                    IAC.Pagename = "rs"
                    IAC.deptdate = GetDate(str)
                    IAC.runtypeid = Request.QueryString("rid")
                    IAC.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    IAC.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    IAC.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                    IAC.VehicleTypeId = Convert.ToString(VehicleTypeId) 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    IAC.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (START)
                    'IAC.GetIACStopData()

                    ' IAC.qty = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    If val = "False" Then
                        IAC.SetRequiredfield(False)
                    Else
                        IAC.SetRequiredfield(True)
                    End If
                    Dim StatusCnt As String
                    StatusCnt = GetStopStatus(IAC.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        IAC.Visible = False
                        LblStopStatus.Visible = True
                        LblStopStatus.Text = "Scheduled Call " & IAC.serviceid & " is Cancelled By " & StatusCnt
                    Else
                        IAC.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                    IAC.isupdate = "F"
                    IAC.service = "You are Adding  IAC Delivery Stop Information"
                    '''''' Changes Made By Santosh R Dube on 05-10-2009 (End)
                ElseIf StopType = 10 Then
                    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    BGS.Visible = True
                    str = lblStartTime.Text
                    BGS.dailyrunid = lblDailyrunid.Text
                    BGS.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    BGS.routeDep = lblStartTime.Text


                    'IACPickup.arrivaltime = GetTime(str)
                    BGS.arrivaldate = GetDate(str)
                    BGS.arrivaltime = ""

                    BGS.km = ""
                    BGS.dt = ""
                    BGS.Pagename = "rs"
                    BGS.deptdate = GetDate(str)
                    BGS.runtypeid = Request.QueryString("rid")
                    BGS.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    BGS.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    BGS.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                    BGS.VehicleTypeId = Convert.ToString(VehicleTypeId) 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text


                    If val = "False" Then
                        BGS.SetRequiredfield(False)
                    Else
                        BGS.SetRequiredfield(True)
                    End If
                    Dim StatusCnt As String
                    StatusCnt = GetStopStatus(BGS.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        BGS.Visible = False
                        LblStopStatus.Visible = True
                        LblStopStatus.Text = "Scheduled Call " & BGS.serviceid & " is Cancelled By " & StatusCnt
                    Else
                        BGS.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                    BGS.isupdate = "F"
                    BGS.service = "You are Adding  BGS JOB Information"
                    '''''' Changes Made By Santosh R Dube on 05-10-2009 (End)
                ElseIf StopType = 11 Then
                    DCV.Visible = True

                    str = lblStartTime.Text
                    DCV.arrivaldate = GetDate(str)
                    DCV.arrivaltime = ""
                    DCV.deptdate = GetDate(str)

                    DCV.BillingCustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    DCV.ServiceCustomer = CType(e.Item.FindControl("lblcustomername"), Label).Text
                    DCV.stopname = CType(e.Item.FindControl("lblatm1"), Label).Text
                    DCV.StopDesc = CType(e.Item.FindControl("lblatmsite"), Label).Text
                    DCV.StopAddress = CType(e.Item.FindControl("lbllocationaddress"), Label).Text
                    DCV.groupid = CType(e.Item.FindControl("lblsrvgrpid"), Label).Text
                    DCV.serviceid = CType(e.Item.FindControl("lblserviceid"), Label).Text
                    DCV.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                    DCV.dailyrunstopid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    DCV.dailyrunid = lblDailyrunid.Text
                    DCV.isupdate = "F"




                End If
                'End If
            End If
        End Sub
        Private Sub ATMC_BindDataAtm() Handles ATMC.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub
        Private Sub IAC_BindDataAtm() Handles IAC.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub
        Private Sub KSK_BindDataAtm() Handles ATMK.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub

        Private Sub ATMS_BindDataAtm() Handles ATMS.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub
        Private Sub ATMCRM_BindDataAtm() Handles AtmCRM.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub

        Private Sub BNA_BindDataAtm() Handles BNA.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub

        Private Sub BGS_BindDataAtm() Handles BGS.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub
        Private Sub DCV_BindDataAtm() Handles DCV.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub

        Private Sub dgrs_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgrs.ItemDataBound
            Dim ibedit, imtransfer As ImageButton
            Dim statusid As String

            Dim runtypeid As String
            Dim flmcallid As String
            '' Changes Made By Santosh R Dube (Start)

            'Dim s As Integer
            's = Session("IsEditAllowed")


            Dim l_lblRepAmt, lblstatusname As Label
            Dim l_lblpvalue As Label
            Dim RepAmt, PvAmt As String
            Dim ibReopen, ibflmcall As ImageButton
            Dim ImageButtonview As ImageButton

            Dim L_lbloperator As Label
            Dim oper, dailyrunatmid As String
            '' Changes Made By Santosh R Dube (End)

            Select Case e.Item.ItemType
                Case ListItemType.Item
                    runtypeid = Request.QueryString("rid")
                    ' masterrunatmid = CType(e.Item.FindControl("lblmrid"), Label).Text
                    atmstatusid = CType(e.Item.FindControl("lblatmstatus"), Label).Text
                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                    statusid = CType(e.Item.FindControl("lblstatusid"), Label).Text.Trim
                    ''''' REOPEN CANCEL CALL (Start)
                    lblstatusname = CType(e.Item.FindControl("lblstatusname"), Label)
                    ibReopen = CType(e.Item.FindControl("ibReopen"), ImageButton)
                    ibReopen.Attributes.Add("onClick", "return getconfirmDelete();")

                    flmcallid = CType(e.Item.FindControl("lblflmcallid"), Label).Text

                    ibflmcall = CType(e.Item.FindControl("ibflmcall"), ImageButton)
                    ibflmcall.Attributes.Add("onClick", "return openflmcalldetailswindow('" & flmcallid & "');")

                    If (atmstatusid = 4) Then
                        e.Item.ForeColor = Color.FromName("Red")
                    End If
                    If lblstatusname.Text = "Cancel" Then
                        ibReopen.Visible = True
                        If Session("IsReOpen") = 1 Then
                            ibReopen.Visible = True
                        Else
                            ibReopen.Visible = False
                        End If
                    Else
                        ibReopen.Visible = False
                    End If
                    ''''' REOPEN CANCEL CALL (End)

                    ibedit.ToolTip = EDIT_RECORD
                    'If statusid = "18" Or statusid = "19" Or statusid = "20" Then ibedit.Visible = False
                    If statusid = "17" Then
                        ibedit.Visible = True
                    Else
                        ibedit.Visible = False
                    End If

                    If runtypeid = 4 Then
                        ibflmcall.Visible = True
                    Else
                        ibflmcall.Visible = False
                    End If


                    '' Changes Made By Santosh R Dube (Start)
                    ''' For ReplAmt
                    RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                    l_lblRepAmt = CType(e.Item.FindControl("lblRepAmt"), Label)
                    If RepAmt > 0 Then l_lblRepAmt.ForeColor = Color.Red
                    ''' For Operator
                    PvAmt = CType(e.Item.FindControl("lblpvalue"), Label).Text

                    If PvAmt > 1 Then
                        oper = CType(e.Item.FindControl("lbloperator"), Label).Text
                        L_lbloperator = CType(e.Item.FindControl("lbloperator"), Label)
                        l_lblpvalue = CType(e.Item.FindControl("lblpvalue"), Label)
                        If oper = 1 Then L_lbloperator.Text = "+" Else L_lbloperator.Text = "-"
                        If oper = 0 Then l_lblpvalue.ForeColor = Color.Red Else l_lblpvalue.ForeColor = Color.Black
                    End If
                    '' Changes Made By Santosh R Dube (End)
                    'dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    'imtransfer = CType(e.Item.FindControl("imtransfer"), ImageButton)
                    'imtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & Request.QueryString("id") & "','" & dailyrunatmid & "');")
                    ImageButtonview = (CType(e.Item.FindControl("ImageButtonview"), ImageButton))

                    If Session("userid") = 1010 Or Session("userid") = 682 Or Session("userid") = 49 Or Session("userid") = 1606 Then
                        ImageButtonview.Visible = True
                        'Dim lblatmstop As String = CType(e.Item.FindControl("lblatmstop"), Label).Text
                        Dim lbldailyrunatmid As String = CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text
                        ImageButtonview.Attributes.Add("onClick", "return openimagewindow('" & lbldailyrunatmid & "','ATM');")
                    Else
                        ImageButtonview.Visible = False

                    End If
                Case ListItemType.AlternatingItem
                    runtypeid = Request.QueryString("rid")
                    atmstatusid = CType(e.Item.FindControl("lblatmstatus"), Label).Text
                    ''''' REOPEN CANCEL CALL (Start)
                    statusid = CType(e.Item.FindControl("lblstatusid"), Label).Text.Trim
                    lblstatusname = CType(e.Item.FindControl("lblstatusname"), Label)
                    ibReopen = CType(e.Item.FindControl("ibReopen"), ImageButton)
                    ibReopen.Attributes.Add("onClick", "return getconfirmDelete();")

                    flmcallid = CType(e.Item.FindControl("lblflmcallid"), Label).Text
                    ibflmcall = CType(e.Item.FindControl("ibflmcall"), ImageButton)
                    ibflmcall.Attributes.Add("onClick", "return openflmcalldetailswindow('" & flmcallid & "');")

                    If (atmstatusid = 4) Then
                        e.Item.ForeColor = Color.FromName("Red")
                    End If
                    If lblstatusname.Text = "Cancel" Then
                        ibReopen.Visible = True
                        If Session("IsReOpen") = 1 Then
                            ibReopen.Visible = True
                        Else
                            ibReopen.Visible = False
                        End If
                    Else
                        ibReopen.Visible = False
                    End If
                    ''''' REOPEN CANCEL CALL (End)

                    ' statusid = CType(e.Item.FindControl("lblstatusid"), Label).Text
                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                    ibedit.ToolTip = EDIT_RECORD
                    'If statusid = "18" Or statusid = "19" Or statusid = "20" Then ibedit.Visible = False
                    If statusid = "17" Then
                        ibedit.Visible = True
                    Else
                        ibedit.Visible = False
                    End If
                    If runtypeid = 4 Then
                        ibflmcall.Visible = True
                    Else
                        ibflmcall.Visible = False
                    End If
                    '' Changes Made By Santosh R Dube (Start)
                    ''' For ReplAmt
                    RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                    l_lblRepAmt = CType(e.Item.FindControl("lblRepAmt"), Label)
                    If RepAmt > 0 Then l_lblRepAmt.ForeColor = Color.Red
                    ''' For Operator
                    PvAmt = CType(e.Item.FindControl("lblpvalue"), Label).Text
                    If PvAmt > 1 Then
                        oper = CType(e.Item.FindControl("lbloperator"), Label).Text
                        L_lbloperator = CType(e.Item.FindControl("lbloperator"), Label)
                        l_lblpvalue = CType(e.Item.FindControl("lblpvalue"), Label)
                        If oper = 1 Then L_lbloperator.Text = "+" Else L_lbloperator.Text = "-"
                        If oper = 0 Then l_lblpvalue.ForeColor = Color.Red Else l_lblpvalue.ForeColor = Color.Black
                    End If
                    '' Changes Made By Santosh R Dube (End)
                    'dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    'imtransfer = CType(e.Item.FindControl("imtransfer"), ImageButton)
                    'imtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & Request.QueryString("id") & "','" & dailyrunatmid & "');")
                    ImageButtonview = (CType(e.Item.FindControl("ImageButtonview"), ImageButton))

                    If Session("userid") = 1010 Or Session("userid") = 682 Or Session("userid") = 49 Or Session("userid") = 1606 Then
                        ImageButtonview.Visible = True
                        'Dim lblatmstop As String = CType(e.Item.FindControl("lblatmstop"), Label).Text
                        Dim lbldailyrunatmid As String = CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text
                        ImageButtonview.Attributes.Add("onClick", "return openimagewindow('" & lbldailyrunatmid & "','ATM');")
                    Else
                        ImageButtonview.Visible = False

                    End If
            End Select
        End Sub
        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            If Date1.Date = "01/01/1900 00:00" Then
                Return "- -"
            Else
                Return Format(Date1, "dd/MM/yyyy HH:mm")
            End If

        End Function
        Public Function GetDailyRunInfo1(ByVal Dailyrunatmid As Int32) As SqlDataReader
            Dim SqlQuery As String = "select DBCheque from t_atm where atmid in (select atmid from t_dailyrunatm  where dailyrunatmid = " & Dailyrunatmid & " ) "
            Return GetDataReader(SqlQuery)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Sub dgrs_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgrs.ItemCommand
            Dim DTReader As SqlDataReader
            DTReader = GetDailyRunInfo1(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
            Dim dt As DataTable = New DataTable()
            dt.Load(DTReader)
            Session("dailyrunatmidcheque") = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

            If dt.Rows.Count <> 0 Then
                Session("ActiveATM") = dt.Rows(0)("DBCHeque")
            End If
            Dim str12 As Date
            str12 = CType(e.Item.FindControl("lblarivalt"), Label).Text
            Session("ActiverunDate") = GetDate(str12)
            Session("AtmNumberhr") = CType(e.Item.FindControl("lblatmno"), Label).Text
            Session("billtocustomerhr") = CType(e.Item.FindControl("lblbilltocust"), Label).Text

            Dim str, deptdate As Date
            Dim val, otcval As String
            If e.CommandName = "Edit" Then
                ATMC.Dispose()
                AtmSecur.Dispose()
                ATMS.Dispose()
                ATMK.Dispose()
                CIT.Dispose()
                Burial.Dispose()
                BNA.Dispose()
                AtmCRM.Dispose()
                AdhocCIT.Dispose()

                ATMS.Visible = False
                AtmSecur.Visible = False
                CIT.Visible = False
                Burial.Visible = False
                BNA.Visible = False
                ATMC.Visible = False
                ATMK.Visible = False
                IAC.Visible = False
                IACPickup.Visible = False
                AtmCRM.Visible = False
                AdhocCIT.Visible = False
                Dim cbrtype As String = "NO CBR"
                Dim cdptype As String
                Dim substoptypeid, substoptype As String
                substoptypeid = CType(e.Item.FindControl("lblsubstoptypeid"), Label).Text.Trim
                substoptype = CType(e.Item.FindControl("lblsubstoptype"), Label).Text.Trim
                val = CType(e.Item.FindControl("lbisamtrequired"), Label).Text
                otcval = CType(e.Item.FindControl("lblisotccloserequired"), Label).Text

                Dim UpperLock, StopType As Integer
                Dim OperatorType As String
                Dim iscbrre As String
                UpperLock = CType(e.Item.FindControl("lblu"), Label).Text
                StopType = CType(e.Item.FindControl("lblstoptypeid"), Label).Text.Trim
                Dim VehicleTypeId As Integer = CType(e.Item.FindControl("lblvehicletypeid1"), Label).Text
                OperatorType = CType(e.Item.FindControl("lbloperatorrs"), Label).Text.Trim
                Dim rsid As String = dgrs.DataKeys(e.Item.ItemIndex)
                iscbrre = CType(e.Item.FindControl("lbliscbrrequ"), Label).Text.Trim
                If UpperLock = 2 And StopType = 1 Then



                    ATMC.Visible = True
                    ATMC.isupdate = "T"


                    ATMC.VehicleTypeId = VehicleTypeId
                    cbrtype = CheckCbrType(CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                    ATMC.cbrType = cbrtype
                    ATMC.dailyrunatmid = CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text
                    ATMC.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text

                    ATMC.dailyrunid = lblDailyrunid.Text
                    ATMC.routeDep = lblStartTime.Text
                    'ATMC.RouteKm = lblstartkm.Text
                    'ATMC.GetStopEntryDetails(1)


                    ATMC.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    ATMC.atmofficer1name = CType(e.Item.FindControl("lblatmo1"), Label).Text
                    ATMC.atmofficer1id = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                    If VehicleTypeId = PublicTransport Then
                        ATMC.km = "N/A"
                    Else
                        ATMC.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    End If


                    If ATMC.lockopenvalue = 0 Then
                        ATMC.SetRequiredfield(val, False)
                    Else
                        ATMC.SetRequiredfield(val, otcval)
                    End If


                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    ATMC.dt = GetTime(deptdate)
                    ATMC.deptdate = GetDate(deptdate)
                    ATMC.auditcount = IIf(CType(e.Item.FindControl("lblauditc"), Label).Text = "0", "", CType(e.Item.FindControl("lblauditc"), Label).Text)
                    ATMC.closeseal = IIf(CType(e.Item.FindControl("lblcloses"), Label).Text = "0", "", CType(e.Item.FindControl("lblcloses"), Label).Text)
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text

                    ATMC.arrivaltime = GetTime(str)
                    ATMC.arrivaldate = GetDate(str)
                    'ATMC.ActiveDropBoxATM = ViewState("ActiveATM")
                    ATMC.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    ATMC.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    ATMC.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked



                    If cbrtype = "NO CBR" Then
                        ATMC.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                        ATMC.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                    Else
                        Dim sdr As SqlDataReader
                        Dim sqlParams(0) As SqlParameter
                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                ATMC.SwpAmt = sdr.GetValue(0)
                                ATMC.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            ATMC.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                            ATMC.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                        End If
                    End If



                    ATMC.LibAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text


                ElseIf StopType = 2 Then

                    If substoptypeid = "2" Or substoptypeid = "3" Then
                        Me.AdhocCIT.Visible = True
                        AdhocCIT.Action = "Update"
                        If substoptype = "Remitance" Then
                            Me.AdhocCIT.service = "You are Updating Remitance Stop Information"
                        ElseIf substoptype = "Home Banking" Then
                            Me.AdhocCIT.service = "You are Updating Home Banking Stop Information"
                        End If

                        str = CType(e.Item.FindControl("lblarivalt"), Label).Text
                        AdhocCIT.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                        AdhocCIT.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                        AdhocCIT.dailyrunid = lblDailyrunid.Text
                        AdhocCIT.dailyrunatmid = rsid
                        AdhocCIT.routeDep = lblStartTime.Text
                        AdhocCIT.StopID = CType(e.Item.FindControl("lblatmid"), Label).Text

                        'IACPickup.arrivaltime = GetTime(str)
                        AdhocCIT.arrivaltime = GetTime(str)
                        AdhocCIT.arrivaldate = GetDate(str)


                        AdhocCIT.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                        deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text

                        AdhocCIT.dt = GetTime(deptdate)
                        AdhocCIT.deptdate = GetDate(deptdate)

                        AdhocCIT.AtmOfficer1EmpID = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                        AdhocCIT.AtmOfficer2EmpID = CType(e.Item.FindControl("lblatmoff2id"), Label).Text
                        AdhocCIT.Adhoc_Activity = CType(e.Item.FindControl("lblAdhoc_Activity"), Label).Text
                        AdhocCIT.Adhoc_PickupDailyRunStopID = CType(e.Item.FindControl("lbladhoc_pickupdailyrunstopid"), Label).Text
                        AdhocCIT.SubStopTypeID = CType(e.Item.FindControl("lblsubstoptypeid"), Label).Text

                        AdhocCIT.deptdate = GetDate(str)
                        AdhocCIT.runtypeid = Request.QueryString("rid")
                        AdhocCIT.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text

                        AdhocCIT.VehicleTypeId = Convert.ToString(VehicleTypeId) 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text


                        If val = "False" Then
                            AdhocCIT.SetRequiredfield(False)
                        Else
                            AdhocCIT.SetRequiredfield(True)
                        End If
                        Dim StatusCnt As String
                        StatusCnt = GetStopStatus(AdhocCIT.dailyrunatmid)

                        If Not StatusCnt Is Nothing Then
                            AdhocCIT.Visible = False
                            LblStopStatus.Visible = True
                            LblStopStatus.Text = "Scheduled Call " & AdhocCIT.serviceid & " is Cancelled By " & StatusCnt
                        Else
                            AdhocCIT.Visible = True
                            LblStopStatus.Visible = False
                        End If
                        ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                        AdhocCIT.isupdate = "F"



                    Else



                        If CType(e.Item.FindControl("lblserid"), Label).Text = 35 Then



                            CIT.Visible = True
                            CIT.isupdate = "T"



                            CIT.service = "You are Updating CIT Information "
                            CIT.VehicleTypeId = VehicleTypeId
                            CIT.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                            CIT.dailyrunatmid = rsid
                            cdptype = CheckentryType(rsid)
                            CIT.CdpType = cdptype
                            CIT.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            str = CType(e.Item.FindControl("lblarivalt"), Label).Text


                            CIT.dailyrunid = lblDailyrunid.Text
                            CIT.routeDep = lblStartTime.Text
                            'CIT.RouteKm = lblstartkm.Text
                            'CIT.GetStopEntryDetails(1)
                            CIT.SetVisibleForRefuel(True)

                            CIT.arrivaltime = GetTime(str)
                            CIT.arrivaldate = GetDate(str)
                            If VehicleTypeId = PublicTransport Then
                                CIT.km = "N/A"
                            Else
                                CIT.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            End If
                            If val = "False" Then
                                CIT.SetRequiredfield(False)
                            Else
                                CIT.SetRequiredfield(True)
                            End If
                            deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                            CIT.runtypeid = Request.QueryString("rid")
                            CIT.dt = GetTime(deptdate)
                            CIT.deptdate = GetDate(deptdate)
                            'CIT.ActiveDropBoxATM = ViewState("ActiveATM")

                            CIT.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text

                            CIT.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun

                            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                            obj.WhereClause = " where dailyrunid='" & CIT.dailyrunid & "'"
                            itm = obj.GetDailyRun(False)
                            CIT.branchid = itm(0).branchid

                            CIT.PaymentModeId = CType(e.Item.FindControl("lblpaymentmodeid"), Label).Text
                            CIT.VendorId = CType(e.Item.FindControl("lblvendorid"), Label).Text
                            CIT.CouponNo = CType(e.Item.FindControl("lblcouponno"), Label).Text
                            CIT.FuelTypeId = CType(e.Item.FindControl("lblfueltypeid"), Label).Text
                            CIT.FuelSubTypeId = CType(e.Item.FindControl("lblfuelsubtypeid"), Label).Text
                            CIT.FuelUnitId = CType(e.Item.FindControl("lblfuelunitid"), Label).Text
                            CIT.FuelRate = CType(e.Item.FindControl("lblfuelrate"), Label).Text

                            CIT.FuelQty = CType(e.Item.FindControl("lblqty"), Label).Text
                            CIT.FuelAmt = CType(e.Item.FindControl("lblparcelvalue"), Label).Text
                            CIT.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked

                            CIT.GetFuelRate(itm(0).branchid, itm(0).rundate, CIT.FuelSubTypeId)





                        Else

                            CIT.dailyrunid = lblDailyrunid.Text
                            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
                            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                            obj.WhereClause = " where dailyrunid='" & CIT.dailyrunid & "'"
                            itm = obj.GetDailyRun(False)
                            CIT.branchid = itm(0).branchid


                            CIT.Visible = True
                            CIT.isupdate = "T"

                            CIT.SetVisibleForRefuel(False)
                            CIT.service = "You are Updating CIT Information "
                            CIT.VehicleTypeId = VehicleTypeId
                            CIT.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                            CIT.dailyrunatmid = rsid
                            cdptype = CheckentryType(rsid)
                            CIT.CdpType = cdptype
                            CIT.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            str = CType(e.Item.FindControl("lblarivalt"), Label).Text


                            CIT.routeDep = lblStartTime.Text
                            'CIT.RouteKm = lblstartkm.Text
                            'CIT.GetStopEntryDetails(1)

                            CIT.arrivaltime = GetTime(str)
                            CIT.arrivaldate = GetDate(str)
                            If VehicleTypeId = PublicTransport Then
                                CIT.km = "N/A"
                            Else
                                CIT.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            End If
                            If val = "False" Then
                                CIT.SetRequiredfield(False)
                            Else
                                CIT.SetRequiredfield(True)
                            End If
                            deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                            CIT.runtypeid = Request.QueryString("rid")
                            CIT.dt = GetTime(deptdate)
                            CIT.deptdate = GetDate(deptdate)
                            'CIT.ActiveDropBoxATM = ViewState("ActiveATM")
                            CIT.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                            CIT.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text

                            CIT.pv = CType(e.Item.FindControl("lblpvalue"), Label).Text
                            CIT.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                            CIT.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                            CIT.liabilityAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text
                            CIT.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text


                        End If

                    End If

                ElseIf StopType = 7 Then




                    If CType(e.Item.FindControl("lblserid"), Label).Text = 35 Then


                        Burial.Visible = True
                        Burial.isupdate = "T"



                        Burial.service = "You are Updating Burial Information "
                        Burial.VehicleTypeId = VehicleTypeId
                        Burial.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                        Burial.dailyrunatmid = rsid
                        cdptype = CheckentryType(rsid)
                        Burial.CdpType = cdptype
                        Burial.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                        str = CType(e.Item.FindControl("lblarivalt"), Label).Text


                        Burial.dailyrunid = lblDailyrunid.Text
                        Burial.routeDep = lblStartTime.Text
                        'CIT.RouteKm = lblstartkm.Text
                        'CIT.GetStopEntryDetails(1)
                        Burial.SetVisibleForRefuel(True)

                        Burial.arrivaltime = GetTime(str)
                        Burial.arrivaldate = GetDate(str)
                        If VehicleTypeId = PublicTransport Then
                            Burial.km = "N/A"
                        Else
                            Burial.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                        End If
                        If val = "False" Then
                            Burial.SetRequiredfield(False)
                        Else
                            Burial.SetRequiredfield(True)
                        End If
                        deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                        Burial.runtypeid = Request.QueryString("rid")
                        Burial.dt = GetTime(deptdate)
                        Burial.deptdate = GetDate(deptdate)
                        'CIT.ActiveDropBoxATM = ViewState("ActiveATM")

                        Burial.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text

                        Burial.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                        Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun

                        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                        obj.WhereClause = " where dailyrunid='" & CIT.dailyrunid & "'"
                        itm = obj.GetDailyRun(False)
                        Burial.branchid = itm(0).branchid

                        Burial.PaymentModeId = CType(e.Item.FindControl("lblpaymentmodeid"), Label).Text
                        Burial.VendorId = CType(e.Item.FindControl("lblvendorid"), Label).Text
                        Burial.CouponNo = CType(e.Item.FindControl("lblcouponno"), Label).Text
                        Burial.FuelTypeId = CType(e.Item.FindControl("lblfueltypeid"), Label).Text
                        Burial.FuelSubTypeId = CType(e.Item.FindControl("lblfuelsubtypeid"), Label).Text
                        Burial.FuelUnitId = CType(e.Item.FindControl("lblfuelunitid"), Label).Text
                        Burial.FuelRate = CType(e.Item.FindControl("lblfuelrate"), Label).Text

                        Burial.FuelQty = CType(e.Item.FindControl("lblqty"), Label).Text
                        Burial.FuelAmt = CType(e.Item.FindControl("lblparcelvalue"), Label).Text
                        Burial.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked

                        Burial.GetFuelRate(itm(0).branchid, itm(0).rundate, CIT.FuelSubTypeId)





                    Else

                        Burial.dailyrunid = lblDailyrunid.Text
                        Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
                        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                        obj.WhereClause = " where dailyrunid='" & Burial.dailyrunid & "'"
                        itm = obj.GetDailyRun(False)
                        Burial.branchid = itm(0).branchid


                        Burial.Visible = True
                        Burial.isupdate = "T"

                        Burial.SetVisibleForRefuel(False)
                        Burial.service = "You are Updating Burial Information "
                        Burial.VehicleTypeId = VehicleTypeId
                        Burial.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                        Burial.dailyrunatmid = rsid
                        cdptype = CheckentryType(rsid)
                        Burial.CdpType = cdptype
                        Burial.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                        str = CType(e.Item.FindControl("lblarivalt"), Label).Text


                        Burial.routeDep = lblStartTime.Text
                        'CIT.RouteKm = lblstartkm.Text
                        'CIT.GetStopEntryDetails(1)

                        Burial.arrivaltime = GetTime(str)
                        Burial.arrivaldate = GetDate(str)
                        If VehicleTypeId = PublicTransport Then
                            Burial.km = "N/A"
                        Else
                            Burial.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                        End If
                        If val = "False" Then
                            Burial.SetRequiredfield(False)
                        Else
                            Burial.SetRequiredfield(True)
                        End If
                        deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                        Burial.runtypeid = Request.QueryString("rid")
                        Burial.dt = GetTime(deptdate)
                        Burial.deptdate = GetDate(deptdate)
                        'CIT.ActiveDropBoxATM = ViewState("ActiveATM")
                        Burial.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                        Burial.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text

                        Burial.pv = CType(e.Item.FindControl("lblpvalue"), Label).Text
                        Burial.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                        Burial.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                        Burial.liabilityAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text
                        Burial.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text


                    End If



                ElseIf (UpperLock = 1 Or UpperLock = 3 Or UpperLock = 4) And StopType = 1 Then




                    ATMS.Visible = True
                    ATMS.StoptypeID = 1
                    ATMS.VehicleTypeId = VehicleTypeId
                    ATMS.dailyrunatmid = rsid
                    cbrtype = CheckCbrType(rsid)

                    ATMS.dailyrunid = lblDailyrunid.Text
                    ATMS.routeDep = lblStartTime.Text
                    'ATMS.RouteKm = lblstartkm.Text
                    'ATMS.GetStopEntryDetails(1)

                    ATMS.cbrType = cbrtype
                    ATMS.isAmtRequired = val
                    ATMS.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    ATMS.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    ATMS.atmofficer1name = CType(e.Item.FindControl("lblatmo1"), Label).Text
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text

                    ATMS.arrivaltime = GetTime(str)
                    ATMS.arrivaldate = GetDate(str)
                    'ATMS.ActiveDropBoxATM = ViewState("ActiveATM")
                    If VehicleTypeId = PublicTransport Then
                        ATMS.km = "N/A"
                    Else
                        ATMS.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    End If

                    If val = "False" Then
                        ATMS.SetRequiredfield(False)
                    Else
                        ATMS.SetRequiredfield(True)
                    End If

                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    ATMS.dt = GetTime(deptdate)
                    ATMS.deptdate = GetDate(deptdate)

                    ATMS.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    ATMS.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    ATMS.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                    ATMS.oprresult = CType(e.Item.FindControl("lbloprresult"), Label).Text
                    ATMS.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                    ATMS.isupdate = "T"


                    If cbrtype = "NO CBR" Then
                        ATMS.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                        ATMS.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                    Else
                        Dim sdr As SqlDataReader
                        Dim sqlParams(0) As SqlParameter
                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                ATMS.SwpAmt = sdr.GetValue(0)
                                ATMS.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            ATMS.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                            ATMS.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                        End If
                    End If

                    ATMS.LibAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text

                    'new update for securam
                ElseIf UpperLock = 5 And StopType = 1 Then

                    AtmSecur.Visible = True
                    AtmSecur.StoptypeID = 1
                    AtmSecur.VehicleTypeId = VehicleTypeId
                    AtmSecur.dailyrunatmid = rsid
                    cbrtype = CheckCbrType(rsid)

                    AtmSecur.dailyrunid = lblDailyrunid.Text
                    AtmSecur.routeDep = lblStartTime.Text
                    'ATMS.RouteKm = lblstartkm.Text
                    'ATMS.GetStopEntryDetails(1)

                    AtmSecur.cbrType = cbrtype
                    AtmSecur.isAmtRequired = val
                    AtmSecur.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    AtmSecur.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    AtmSecur.atmofficer1name = CType(e.Item.FindControl("lblatmo1"), Label).Text
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text

                    AtmSecur.arrivaltime = GetTime(str)
                    AtmSecur.arrivaldate = GetDate(str)
                    'ATMS.ActiveDropBoxATM = ViewState("ActiveATM")
                    If VehicleTypeId = PublicTransport Then
                        AtmSecur.km = "N/A"
                    Else
                        AtmSecur.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    End If

                    If val = "False" Then
                        AtmSecur.SetRequiredfield(False)
                    Else
                        AtmSecur.SetRequiredfield(True)
                    End If
                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    AtmSecur.dt = GetTime(deptdate)
                    AtmSecur.deptdate = GetDate(deptdate)
                    AtmSecur.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    AtmSecur.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    AtmSecur.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                    AtmSecur.oprresult = CType(e.Item.FindControl("lbloprresult"), Label).Text
                    AtmSecur.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                    AtmSecur.isupdate = "T"


                    If cbrtype = "NO CBR" Then
                        AtmSecur.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                        AtmSecur.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                    Else
                        Dim sdr As SqlDataReader
                        Dim sqlParams(0) As SqlParameter
                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                AtmSecur.SwpAmt = sdr.GetValue(0)
                                AtmSecur.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            AtmSecur.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                            AtmSecur.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                        End If
                    End If

                    AtmSecur.LibAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text

                ElseIf StopType = 6 Then

                    AtmCRM.Visible = True
                    AtmCRM.StoptypeID = 6
                    AtmCRM.VehicleTypeId = VehicleTypeId
                    AtmCRM.dailyrunatmid = rsid
                    cbrtype = CheckCbrType(rsid)

                    AtmCRM.dailyrunid = lblDailyrunid.Text
                    AtmCRM.routeDep = lblStartTime.Text
                    'ATMS.RouteKm = lblstartkm.Text
                    'ATMS.GetStopEntryDetails(1)

                    AtmCRM.cbrType = cbrtype
                    AtmCRM.isAmtRequired = val
                    AtmCRM.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    AtmCRM.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    AtmCRM.atmofficer1name = CType(e.Item.FindControl("lblatmo1"), Label).Text
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text

                    AtmCRM.arrivaltime = GetTime(str)
                    AtmCRM.arrivaldate = GetDate(str)
                    AtmCRM.iscbrrequired = iscbrre
                    'ATMS.ActiveDropBoxATM = ViewState("ActiveATM")
                    If VehicleTypeId = PublicTransport Then
                        AtmCRM.km = "N/A"
                    Else
                        AtmCRM.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    End If

                    If val = "False" Then
                        AtmCRM.SetRequiredfield(False)
                    Else
                        AtmCRM.SetRequiredfield(True)
                    End If
                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    AtmCRM.dt = GetTime(deptdate)
                    AtmCRM.deptdate = GetDate(deptdate)
                    AtmCRM.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    AtmCRM.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    AtmCRM.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                    AtmCRM.oprresult = CType(e.Item.FindControl("lbloprresult"), Label).Text
                    AtmCRM.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text

                    AtmCRM.isupdate = "T"

                    AtmCRM.auditcount = IIf(CType(e.Item.FindControl("lblauditc"), Label).Text = "0", "", CType(e.Item.FindControl("lblauditc"), Label).Text)
                    AtmCRM.closeseal = IIf(CType(e.Item.FindControl("lblcloses"), Label).Text = "0", "", CType(e.Item.FindControl("lblcloses"), Label).Text)

                    If cbrtype = "NO CBR" Then
                        AtmCRM.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                        AtmCRM.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                    Else
                        Dim sdr As SqlDataReader
                        Dim sqlParams(0) As SqlParameter
                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                AtmCRM.SwpAmt = sdr.GetValue(0)
                                AtmCRM.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            AtmCRM.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                            AtmCRM.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                        End If
                    End If

                    AtmCRM.LibAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text
                    AtmCRM.service = "You are Updating CRM ATM Information "
                    'new for BNA

                ElseIf StopType = 5 Then




                    BNA.Visible = True
                    BNA.StoptypeID = 5
                    BNA.VehicleTypeId = VehicleTypeId
                    BNA.dailyrunatmid = rsid
                    cbrtype = CheckCbrType(rsid)

                    BNA.dailyrunid = lblDailyrunid.Text
                    BNA.routeDep = lblStartTime.Text
                    'ATMS.RouteKm = lblstartkm.Text
                    'ATMS.GetStopEntryDetails(1)

                    BNA.cbrType = cbrtype
                    BNA.isAmtRequired = val
                    BNA.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    BNA.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    BNA.atmofficer1name = CType(e.Item.FindControl("lblatmo1"), Label).Text
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text

                    BNA.arrivaltime = GetTime(str)
                    BNA.arrivaldate = GetDate(str)
                    'ATMS.ActiveDropBoxATM = ViewState("ActiveATM")
                    If VehicleTypeId = PublicTransport Then
                        BNA.km = "N/A"
                    Else
                        BNA.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    End If

                    If val = "False" Then
                        BNA.SetRequiredfield(False)
                    Else
                        BNA.SetRequiredfield(True)
                    End If
                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    BNA.dt = GetTime(deptdate)
                    BNA.deptdate = GetDate(deptdate)
                    BNA.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    BNA.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    BNA.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                    BNA.oprresult = CType(e.Item.FindControl("lbloprresult"), Label).Text
                    BNA.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                    BNA.isupdate = "T"

                    BNA.auditcount = IIf(CType(e.Item.FindControl("lblauditc"), Label).Text = "0", "", CType(e.Item.FindControl("lblauditc"), Label).Text)
                    BNA.closeseal = IIf(CType(e.Item.FindControl("lblcloses"), Label).Text = "0", "", CType(e.Item.FindControl("lblcloses"), Label).Text)

                    If cbrtype = "NO CBR" Then
                        'BNA.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                        BNA.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                    Else
                        Dim sdr As SqlDataReader
                        Dim sqlParams(0) As SqlParameter
                        sqlParams(0) = New SqlParameter("@dailyrunatmid", CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                        sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), "SP_GetCbrSwapReplAmount", sqlParams)

                        If sdr.HasRows Then
                            While sdr.Read
                                BNA.SwpAmt = sdr.GetValue(0)
                                ' BNA.RepAmt = sdr.GetValue(1)
                            End While
                        Else
                            ' BNA.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                            BNA.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                        End If
                    End If

                    BNA.LibAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text













                ElseIf StopType = 3 Then
                    ATMK.AtmStopType = CType(e.Item.FindControl("lblatmstop"), Label).Text
                    ATMK.Visible = True
                    ' ATMK.StoptypeID = 3
                    ATMK.isupdate = "T"
                    ATMK.service = "You are Updating Kiosk Information "
                    'ATMK.VehicleTypeId = VehicleTypeId
                    ATMK.dailyrunatmid = rsid

                    ATMK.dailyrunid = lblDailyrunid.Text
                    ' ATMK.routeDep = lblStartTime.Text                   
                    If val = "False" Then
                        ATMK.SetRequiredfield(False)
                    Else
                        ATMK.SetRequiredfield(True)
                    End If
                    ATMK.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text
                    ATMK.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    ATMK.arrivaltime = GetTime(str)
                    ATMK.arrivaldate = GetDate(str)

                    ATMK.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    ATMK.dt = GetTime(deptdate)
                    ATMK.deptdate = GetDate(deptdate)
                    ATMK.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    ATMK.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    ATMK.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked



                ElseIf StopType = 4 And OperatorType = False Then


                    IAC.Visible = True
                    IAC.isupdate = "T"
                    IAC.service = "You are Updating IAC Delivery Information "




                    IAC.dailyrunatmid = rsid

                    IAC.dailyrunid = lblDailyrunid.Text
                    IAC.routeDep = lblStartTime.Text
                    'IAC.RouteKm = lblstartkm.Text
                    'IAC.GetStopEntryDetails(1)

                    If val = "False" Then
                        IAC.SetRequiredfield(False)
                    Else
                        IAC.SetRequiredfield(True)
                    End If
                    IAC.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text
                    IAC.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    IAC.runtypeid = Request.QueryString("rid")
                    IAC.arrivaltime = GetTime(str)
                    IAC.arrivaldate = GetDate(str)
                    IAC.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    IAC.dt = GetTime(deptdate)
                    IAC.deptdate = GetDate(deptdate)
                    'IAC.ActiveDropBoxATM = ViewState("ActiveATM")
                    IAC.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                    IAC.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    IAC.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    IAC.Parcelval = CType(e.Item.FindControl("lblpvalue"), Label).Text
                    IAC.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                    IAC.VehicleTypeId = Convert.ToString(VehicleTypeId)
                    IAC.shipmentTypeId = CType(e.Item.FindControl("lblshipmenttypeid"), Label).Text
                    IAC.Pagename = "rs"
                    IAC.GetIACStopData()
                    'IAC.dailyrunatmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    'IAC.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                    'IAC.RepAmt = CType(e.Item.FindControl("lblRepAmt"), Label).Text
                    'IAC.SwpAmt = CType(e.Item.FindControl("lblSwpAmt"), Label).Text
                    'IAC.LibAmt = CType(e.Item.FindControl("lblLiabAmt"), Label).Text

                ElseIf StopType = 4 And OperatorType = True Then



                    IACPickup.Visible = True
                    IACPickup.isupdate = "T"


                    IACPickup.service = "You are Updating IAC Pickup Information "

                    IACPickup.dailyrunatmid = rsid

                    IACPickup.dailyrunid = lblDailyrunid.Text
                    IACPickup.routeDep = lblStartTime.Text
                    'IACPickup.RouteKm = lblstartkm.Text
                    'IACPickup.GetStopEntryDetails(1)

                    If val = "False" Then
                        IACPickup.SetRequiredfield(False)
                    Else
                        IACPickup.SetRequiredfield(True)
                    End If
                    IACPickup.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text
                    IACPickup.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    IACPickup.runtypeid = Request.QueryString("rid")
                    IACPickup.arrivaltime = GetTime(str)
                    IACPickup.arrivaldate = GetDate(str)
                    IACPickup.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    IACPickup.dt = GetTime(deptdate)
                    IACPickup.deptdate = GetDate(deptdate)
                    IACPickup.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                    IACPickup.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    IACPickup.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    IACPickup.Parcelval = CType(e.Item.FindControl("lblpvalue"), Label).Text
                    IACPickup.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                    IACPickup.VehicleTypeId = Convert.ToString(VehicleTypeId)
                    IACPickup.shipmentTypeId = CType(e.Item.FindControl("lblshipmenttypeid"), Label).Text
                    IACPickup.Pagename = "rs"
                    IACPickup.GetIACStopData()

                ElseIf StopType = 10 Then
                    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                    BGS.Visible = True
                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text
                    BGS.isupdate = "T"
                    BGS.dailyrunid = lblDailyrunid.Text
                    BGS.dailyrunatmid = rsid
                    BGS.routeDep = lblStartTime.Text


                    BGS.arrivaltime = GetTime(str)
                    BGS.arrivaldate = GetDate(str)

                    BGS.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text
                    BGS.dt = GetTime(deptdate)
                    BGS.deptdate = GetDate(deptdate)


                    BGS.Pagename = "rs"

                    BGS.runtypeid = Request.QueryString("rid")
                    BGS.billtocustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    BGS.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    BGS.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    BGS.VehicleTypeId = Convert.ToString(VehicleTypeId)


                    If val = "False" Then
                        BGS.SetRequiredfield(False)
                    Else
                        BGS.SetRequiredfield(True)
                    End If
                    Dim StatusCnt As String
                    StatusCnt = GetStopStatus(BGS.dailyrunatmid)

                    If Not StatusCnt Is Nothing Then
                        BGS.Visible = False
                        LblStopStatus.Visible = True
                        LblStopStatus.Text = "Scheduled Call " & BGS.serviceid & " is Cancelled By " & StatusCnt
                    Else
                        BGS.Visible = True
                        LblStopStatus.Visible = False
                    End If
                    ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                    BGS.service = "You are Updating  BGS JOB Information"
                    '''''' Changes Made By Santosh R Dube on 05-10-2009 (End)

                ElseIf StopType = 11 Then

                    DCV.Visible = True

                    str = CType(e.Item.FindControl("lblarivalt"), Label).Text

                    DCV.arrivaldate = GetDate(str)
                    DCV.arrivaltime = GetTime(str)

                    deptdate = CType(e.Item.FindControl("lbldepttime"), Label).Text

                    DCV.deptdate = GetDate(deptdate)
                    DCV.dt = GetTime(deptdate)
                    DCV.endkm = CType(e.Item.FindControl("lblendkm"), Label).Text
                    DCV.StartKM = CType(e.Item.FindControl("lblkilom"), Label).Text

                    DCV.BillingCustomer = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                    DCV.ServiceCustomer = CType(e.Item.FindControl("lblcustomername"), Label).Text
                    DCV.StopName = CType(e.Item.FindControl("lblatm1"), Label).Text
                    DCV.StopDesc = CType(e.Item.FindControl("lblstopdesc"), Label).Text
                    DCV.StopAddress = CType(e.Item.FindControl("lbllocationaddress"), Label).Text
                    DCV.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                    DCV.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text
                    DCV.VehicleTypeId = CType(e.Item.FindControl("lblvehicletypeid1"), Label).Text
                    DCV.dailyrunstopid = CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text
                    DCV.dailyrunid = lblDailyrunid.Text
                    DCV.Remarks = CType(e.Item.FindControl("lblremarks"), Label).Text
                    DCV.isupdate = "F"

                End If


            End If
            If e.CommandName = "ReOpen" Then
                ''' Change of Status ID from 18 To 16 (Start)
                Dim objdrrs As New BrinksArya.BusinessLogicLayer.DailyRun
                Dim UpperLock, StopType As Integer
                UpperLock = CType(e.Item.FindControl("lblu"), Label).Text
                StopType = CType(e.Item.FindControl("lblstoptypeid"), Label).Text.Trim
                Dim rsid As String = dgrs.DataKeys(e.Item.ItemIndex)

                objdrrs.dailyrunatmid = rsid

                If StopType = 1 Then
                    '' Up Date ATM Flag Value
                    objdrrs.SP_UpdateAtmReOpen()
                Else
                    '' Up Date Stop Flag Value
                    objdrrs.SP_UpdateStopReopen()
                End If
                ''' Change of Status ID from 18 To 16 (End)
                BindRouteSheetAtm(Nothing)
                BindRouteSheet(Nothing)
            End If

        End Sub

        Private Sub dgrsatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgrsatm.ItemDataBound
            Dim hlcancel As HyperLink
            Dim lbldratmid, lblupperlockid, lblfrequency As String
            Dim atmstopbgs As String
            Dim imtransfer As ImageButton
            Select Case e.Item.ItemType

                Case ListItemType.Item
                    lbldratmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    lblfrequency = CType(e.Item.FindControl("lblfrequency"), Label).Text
                    hlcancel = CType(e.Item.FindControl("hlcancel"), HyperLink)
                    atmstatusid = CType(e.Item.FindControl("lblstatus"), Label).Text
                    atmstopbgs = CType(e.Item.FindControl("lblatmstop"), Label).Text

                    If (atmstatusid = 4) Then
                        e.Item.ForeColor = Color.FromName("Red")
                    End If



                    If atmstopbgs = "BGS" Then
                        hlcancel.ToolTip = "Cancel BGS JOB"
                    ElseIf atmstopbgs = "STOP" Then
                        hlcancel.ToolTip = "Cancel Stop"
                    Else
                        hlcancel.ToolTip = "Cancel ATM"
                    End If

                    lblupperlockid = CType(e.Item.FindControl("lblupperlockid"), Label).Text
                    If lblupperlockid = "9" Then
                        hlcancel.NavigateUrl = "atmcancel.aspx?flg=4&id=" & lbldratmid & "&lid=" & lblupperlockid & "&stoptype=" & atmstopbgs
                        hlcancel.ToolTip = "Cancel Stop"
                        Dim data As DataSet = GetStopInformation(Convert.ToInt64(lbldratmid))
                        If data.Tables(0).Rows.Count > 0 Then
                            hlcancel.Visible = False
                        Else
                            If lblfrequency = "Beat" Then
                                If Session("IsRejectAllowed") = 1 Then
                                    hlcancel.Visible = True
                                Else
                                    hlcancel.Visible = False
                                End If
                            Else
                                    hlcancel.Visible = True
                            End If

                        End If
                    Else
                        hlcancel.NavigateUrl = "atmcancel.aspx?flg=2&id=" & lbldratmid & "&lid=" & lblupperlockid & "&stoptype=" & atmstopbgs
                        hlcancel.ToolTip = "Cancel Atm"
                        hlcancel.Visible = True
                    End If

                    imtransfer = CType(e.Item.FindControl("imtransfer"), ImageButton)
                    imtransfer.Attributes.Add("OnClick", "return OpenWindow1(2,'" & Request.QueryString("id") & "','" & lbldratmid & "');")
                Case ListItemType.AlternatingItem
                    lbldratmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    hlcancel = CType(e.Item.FindControl("hlcancel"), HyperLink)
                    atmstopbgs = CType(e.Item.FindControl("lblatmstop"), Label).Text
                    lblfrequency = CType(e.Item.FindControl("lblfrequency"), Label).Text

                    If atmstopbgs = "BGS" Then
                        hlcancel.ToolTip = "Cancel BGS JOB"
                    ElseIf atmstopbgs = "STOP" Then
                        hlcancel.ToolTip = "Cancel Stop"
                    Else
                        hlcancel.ToolTip = "Cancel ATM"
                    End If



                    atmstatusid = CType(e.Item.FindControl("lblstatus"), Label).Text
                    If (atmstatusid = 4) Then
                        e.Item.ForeColor = Color.FromName("Red")
                    End If
                    lblupperlockid = CType(e.Item.FindControl("lblupperlockid"), Label).Text
                    If lblupperlockid = "9" Then
                        hlcancel.NavigateUrl = "atmcancel.aspx?flg=4&id=" & lbldratmid & "&lid=" & lblupperlockid & "&stoptype=" & atmstopbgs
                        hlcancel.ToolTip = "Cancel Stop"
                        Dim data As DataSet = GetStopInformation(Convert.ToInt64(lbldratmid))
                        If data.Tables(0).Rows.Count > 0 Then
                            hlcancel.Visible = False
                        Else
                            If lblfrequency = "Beat" Then
                                If Session("IsRejectAllowed") = 1 Then
                                    hlcancel.Visible = True
                                Else
                                    hlcancel.Visible = False
                                End If
                            Else
                                hlcancel.Visible = True
                            End If
                        End If
                    Else
                        hlcancel.NavigateUrl = "atmcancel.aspx?flg=2&id=" & lbldratmid & "&lid=" & lblupperlockid & "&stoptype=" & atmstopbgs
                        hlcancel.ToolTip = "Cancel Atm"
                        hlcancel.Visible = True
                    End If

                    imtransfer = CType(e.Item.FindControl("imtransfer"), ImageButton)
                    imtransfer.Attributes.Add("OnClick", "return OpenWindow1(2,'" & Request.QueryString("id") & "','" & lbldratmid & "');")
                Case ListItemType.SelectedItem
                    lbldratmid = CType(e.Item.FindControl("lbldratmid"), Label).Text
                    hlcancel = CType(e.Item.FindControl("hlcancel"), HyperLink)
                    atmstopbgs = CType(e.Item.FindControl("lblatmstop"), Label).Text
                    lblfrequency = CType(e.Item.FindControl("lblfrequency"), Label).Text

                    If atmstopbgs = "BGS" Then
                        hlcancel.ToolTip = "Cancel BGS JOB"
                    ElseIf atmstopbgs = "STOP" Then
                        hlcancel.ToolTip = "Cancel Stop"
                    Else
                        hlcancel.ToolTip = "Cancel ATM"
                    End If

                    lblupperlockid = CType(e.Item.FindControl("lblupperlockid"), Label).Text
                    If lblupperlockid = "9" Then
                        hlcancel.NavigateUrl = "atmcancel.aspx?flg=4&id=" & lbldratmid & "&lid=" & lblupperlockid & "&stoptype=" & atmstopbgs
                        hlcancel.ToolTip = "Cancel Stop"
                        Dim data As DataSet = GetStopInformation(Convert.ToInt64(lbldratmid))
                        If data.Tables(0).Rows.Count > 0 Then
                            hlcancel.Visible = False
                        Else
                            If lblfrequency = "Beat" Then
                                If Session("IsRejectAllowed") = 1 Then
                                    hlcancel.Visible = True
                                Else
                                    hlcancel.Visible = False
                                End If
                            Else
                                hlcancel.Visible = True
                            End If
                        End If
                    Else
                        hlcancel.NavigateUrl = "atmcancel.aspx?flg=2&id=" & lbldratmid & "&lid=" & lblupperlockid & "&stoptype=" & atmstopbgs
                        hlcancel.ToolTip = "Cancel Atm"
                        hlcancel.Visible = True
                    End If
                    imtransfer = CType(e.Item.FindControl("imtransfer"), ImageButton)
                    imtransfer.Attributes.Add("OnClick", "return OpenWindow1(2,'" & Request.QueryString("id") & "','" & lbldratmid & "');")

            End Select
        End Sub
        Private Sub service_BindDataAtm() Handles CIT.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub
        Private Sub Burial_BindDataAtm() Handles Burial.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub
        Private Sub AdhocCIT_BindDataAtm() Handles AdhocCIT.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub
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
        Private Sub btnaddatm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddatm.Click
            If Request.QueryString("rid") = 6 Then
                Server.Transfer("../Merge_RouteCreation/AddATMINHR.aspx?flg=2&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid") & "&Branchid=" & lblbranchid.Text & "&Isdeleteeditallow=" & 1 & "&RunNo=" & lblruno.Text & "&rundate=" & lblrundate.Text)
            Else
                Server.Transfer("../tr/traddatm.aspx?flg=1&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid"))
            End If
        End Sub
        Private Sub btnaddstop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddstop.Click
            Server.Transfer("../tr/traddstop.aspx?flg=1&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid") & "&dcv=" & Request.QueryString("dcv"))
            'Server.Transfer("../tr/traddstop.aspx?flg=1&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid"))
        End Sub
        Private Sub btnaddadhocstop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddadhocstop.Click
            Server.Transfer("../tr/traddAdhocStop.aspx?flg=1&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid") & "&dcv=" & Request.QueryString("dcv"))
            'Server.Transfer("../tr/traddstop.aspx?flg=1&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid"))
        End Sub

        Private Sub btnaddorder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddorder.Click
            '"../tr/traddorder.aspx?flg=1&drid=" & dailyrunid & "&rid=" & lblruntypeid.Text
            Server.Transfer("../tr/traddorder.aspx?flg=2&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid"))

        End Sub

        Public Sub header_dateTime()
            'dgrsatm txtstopdate txtstoptime
            If dgrsatm.Items.Count > 0 Then
                txtstopdate.Visible = False
                txtstoptime.Visible = False
            Else
                txtstopdate.Visible = True
                txtstoptime.Visible = True
            End If

        End Sub
        Private Function GetVehicleType(ByVal vehicleid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select vehicleoption as vehicletype from v_getvehicletype where vehicleid=" & vehicleid)
        End Function
        Private Function GetVehicleTypeId(ByVal vehicleid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select vehicleoptionid as vehicletypeid from v_getvehicletype where vehicleid=" & vehicleid)
        End Function

        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
        End Function

        Private Function GetStopStatus(ByVal dailyrunstopid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunstop where statusid = 18  and dailyrunstopid = " & dailyrunstopid & ")")
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select count(stopid) from t_dailyrunstop where statusid = 16  and dailyrunstopid  = " & dailyrunstopid)
        End Function


        Private Function GetStopInformation(ByVal dailyrunstopid As Integer) As DataSet

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select cdpid  from T_CdpStopEntry where  dailyrunstopid = " & dailyrunstopid)

        End Function

        Protected Sub IACPickup_BindDataAtm() Handles IACPickup.BindDataAtm
            BindRouteSheetAtm(Nothing)
            BindRouteSheet(Nothing)
        End Sub

        'BGVS Changes
        Protected Sub dgCaseDetails_RowDataBound(sender As Object, e As GridViewRowEventArgs)
            If e.Row.RowType = DataControlRowType.DataRow Then
                ' If e.CommandName = "Select" Then
                bgvsdetails.Visible = False
                '  Dim CaseIdint As Int32 = Convert.ToInt32(e.CommandArgument)

                Dim txtName As Label = TryCast(e.Row.FindControl("lblatmoff"), Label)
                'Dim ATMOfficer As Integer = CType(e.FindControl("lblvehicletypeid"), Label).Text
                'bgvsdetails.arrivaldate = lb

                ' Dim gvRow As GridViewRow = dgCaseDetails.Rows(CaseIdint)
                'Dim row As GridViewRow = DirectCast(DirectCast(e.CommandArgument, Label).NamingContainer, GridViewRow)

                '  Dim lblatmoff As Label = DirectCast(gvRow.FindControl("lblatmoff"), Label)

                ' bgvsdetails.arrivaldate = lblatmoff.Text


                'End If

            End If
        End Sub

        Protected Sub dgCaseDetails_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles dgCaseDetails.RowCommand
            'If e.Row.RowType = DataControlRowType.DataRow Then
            '    If e.CommandName = "Select" Then
            '        bgvsdetails.Visible = True
            '        Dim CaseIdint As Int32 = Convert.ToInt32(e.CommandArgument)

            '        Dim txtName As Label = TryCast(dgCaseDetails.FindControl("lblatmoff"), Label)
            '        'Dim ATMOfficer As Integer = CType(e.FindControl("lblvehicletypeid"), Label).Text
            '        'bgvsdetails.arrivaldate = lb

            '        ' Dim gvRow As GridViewRow = dgCaseDetails.Rows(CaseIdint)
            '        'Dim row As GridViewRow = DirectCast(DirectCast(e.CommandArgument, Label).NamingContainer, GridViewRow)

            '        '  Dim lblatmoff As Label = DirectCast(gvRow.FindControl("lblatmoff"), Label)

            '        ' bgvsdetails.arrivaldate = lblatmoff.Text


            '    End If

            'End If

        End Sub

        Protected Sub btnselect_Click(ByVal sender As Object, ByVal e As EventArgs)
            Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent,  _
                                        GridViewRow)

            bgvsdetails.Visible = True
            Dim index As Integer = gvRow.RowIndex
            Dim lblatmoff As Label = dgCaseDetails.Rows(index).FindControl("lblatmoff")
            Dim lblCaseid As Label = dgCaseDetails.Rows(index).FindControl("lblCaseid")
            Dim lblarrivaldate As Label = dgCaseDetails.Rows(index).FindControl("lblarrivaldate")
            Dim lbldeparturedate As Label = dgCaseDetails.Rows(index).FindControl("lbldeparturedate")
            '.FindControl ("lblatmoff"), Label))
            Dim a As String = lblatmoff.Text
            Dim arrivaldate As String = lblarrivaldate.Text
            Dim Caseid As String = lblCaseid.Text
            'Dim departuredate As String = lbldeparturedate.Text
            bgvsdetails.atmofficer = a
            bgvsdetails.arrivaldatebgvs = arrivaldate
            bgvsdetails.Caseidbgvs = Caseid
            bgvsdetails.Startime = txtstarttime.Text
            bgvsdetails.Endtime = txtstoptime.Text
            'bgvsdetails.departuredatebgvs = departuredate


            'Dim btn As Button = CType(sender, Button)
            'Dim CommandName As String = btn.CommandName
            'Dim CommandArgument As String = btn.CommandArgument
            'Dim rowIndex As String = TryCast(sender, Button).CommandArgument

        End Sub
        Public Shared Function GetData(query As String) As DataTable
            'string constr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            Dim constr As String = System.Configuration.ConfigurationManager.AppSettings("connectionString")

            Using con As New SqlConnection(constr)

                Using cmd As New SqlCommand()

                    cmd.CommandText = query

                    Using sda As New SqlDataAdapter()

                        cmd.Connection = con

                        sda.SelectCommand = cmd

                        Using ds As New DataSet()

                            Dim dt As New DataTable()

                            sda.Fill(dt)


                            Return dt

                        End Using

                    End Using

                End Using
            End Using

        End Function

        'add by mithila on 10/04/2017
        Private Sub btnaddcase_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddcase.Click

            If Request.QueryString("rid") = 6 Or Request.QueryString("rid") = 2 Or Request.QueryString("rid") = 3 Then
                Server.Transfer("../tr/traddcase.aspx?flg=1&Headerflag=1&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid"))
            End If
            'If Request.QueryString("rid") = 6 Then
            '    Server.Transfer("../Merge_RouteCreation/AddATMINHR.aspx?flg=2&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid") & "&Branchid=" & lblbranchid.Text & "&Isdeleteeditallow=" & 1 & "&RunNo=" & lblruno.Text & "&rundate=" & lblrundate.Text)
            'Else
            '    Server.Transfer("../tr/traddcase.aspx?flg=1&Headerflag=1&drid=" & Request.QueryString("id") & "&rid=" & Request.QueryString("rid"))
            'End If
        End Sub

        ' Aakash '
        Public Overloads Sub BindCaseInRoute()
            Dim Dailyrunid As String
            Dailyrunid = Request.QueryString("id")

            Dim Query As String = String.Format("Sp_GetDailyrunCaseDetails '{0}'", Dailyrunid)
            Dim Dt As DataTable = GetData(Query)
            If (Dt.Rows.Count > 0) Then
                dgCaseDetails.Visible = True
                dgCaseDetails.DataSource = Dt
                dgCaseDetails.DataBind()
            End If


        End Sub


    End Class

End Namespace
