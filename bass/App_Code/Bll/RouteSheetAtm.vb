Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class RouteSheetAtm
        Inherits System.ComponentModel.Component

        Private _routesheetid As String
        Private _dailyrunatmid As String
        Private _km As String
        ''' Changes Made By Santosh R Dube as on 17-11-08 (Start)
        Private _swapAmt As String
        Private _repelAmt As String
        Private _LiablityAmt As Double

        ''' Changes Made By Santosh R Dube as on 17-11-08 (End)

        Private _arrivaltime As String
        Private _departuretime As String
        Private _closeseal As String
        Private _comodity As String
        Private _auditcount As String
        Private _overagee As String
        Private _shortage As String
        Private _atmid As String
        Private _atmnumber As String
        Private _statusid As String
        Private _rundate As String
        Private _dailyrunid As String
        Private _atmofficer1name As String
        Private _upperlockid As String
        Private _lowerlockid As String
        Private _statusname As String
        Private _rsp1 As String
        Private _rsp2 As String
        Private _comodityid As String
        Private _parcelvalue As String
        Private _qty As String
        Private _servicetypeid As String
        Private _cashrepl As String
        Private _cashswap As String
        Private _envelop As String
        Private _cards As String
        Private _physhortage As String
        Private _adminshortage As String
        Private _physoverage As String
        Private _adminoverage As String
        Private _counted As Boolean
        Private _oprresult As String

        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _vehicletypeid As Integer
        Private _flg As Integer
        Private _RouteStatus As String

        Private _atmofficer1id As Integer
        Private _atmofficer2id As Integer
        Private _atmsite As String
        Private _billtocustomer As String
        Private _isamtrequired As Integer

        Private _DomesticAWB As Long
        Private _unitid As Integer
        Private _shipmenttypeid As Integer
        Private _pickupDailyrunstopid As Integer
        Private _pieces As Integer
        Private _miscNo As String
        Private _miscType As String
        Private _IsUpdate As Integer
        Private _branchid As Integer
        Private _paymentmodeid As Integer
        Private _vendorid As Integer
        Private _couponno As String
        Private _fueltypeid As Integer
        Private _fuelsubtypeid As Integer
        Private _fuelunitid As Integer
        Private _fuelrate As Decimal
        Private _fuelqty As Decimal
        Private _fuelamt As Decimal
        Private _vehicleid As Integer
        Private _liabilityamt As Double
        Private _driver As Integer
        Private _gunman1 As Integer
        Private _gunman2 As Integer
        Private _loader1 As Integer
        Private _loader2 As Integer
        Private _starttime As Integer
        Private _endtime As Integer
        Private _starttime1 As String
        Private _endtime1 As String
        Private _startdate1 As String
        Private _enddate1 As String

        Public Property starttime() As String
            Get
                Return _starttime1
            End Get
            Set(ByVal Value As String)
                _starttime1 = Value
            End Set
        End Property
        Public Property endtime() As String
            Get
                Return _endtime1
            End Get
            Set(ByVal Value As String)
                _endtime1 = Value
            End Set
        End Property
        Public Property startdate() As String
            Get
                Return _startdate1
            End Get
            Set(ByVal Value As String)
                _startdate1 = Value
            End Set
        End Property
        Public Property enddate() As String
            Get
                Return _enddate1
            End Get
            Set(ByVal Value As String)
                _enddate1 = Value
            End Set
        End Property




        Public Property driver() As Integer
            Get
                Return _driver
            End Get
            Set(ByVal Value As Integer)
                _driver = Value
            End Set
        End Property
        Public Property Gunman1 As Integer
            Get
                Return _gunman1
            End Get
            Set(ByVal Value As Integer)
                _gunman1 = Value
            End Set
        End Property
        Public Property Gunman2 As Integer
            Get
                Return _gunman2
            End Get
            Set(ByVal Value As Integer)
                _gunman2 = Value
            End Set
        End Property

        Public Property loader1 As Integer
            Get
                Return _loader1
            End Get
            Set(ByVal Value As Integer)
                _loader1 = Value
            End Set
        End Property

        Public Property loader2 As Integer
            Get
                Return _loader2
            End Get
            Set(ByVal Value As Integer)
                _loader2 = Value
            End Set
        End Property
		

        Public Property IsUpdate() As Integer
            Get
                Return _IsUpdate
            End Get
            Set(ByVal value As Integer)
                _IsUpdate = value
            End Set
        End Property
        Public Property MiscNo() As String
            Get
                Return _miscNo
            End Get
            Set(ByVal value As String)
                _miscNo = value
            End Set
        End Property
        Public Property MiscType() As String
            Get
                Return _miscType
            End Get
            Set(ByVal value As String)
                _miscType = value
            End Set
        End Property
        Public Property Pieces() As Integer
            Get
                Return _pieces
            End Get
            Set(ByVal value As Integer)
                _pieces = value
            End Set
        End Property
        Public Property DomesticAWB() As Long
            Get
                Return _DomesticAWB
            End Get
            Set(ByVal value As Long)
                _DomesticAWB = value
            End Set
        End Property
        Public Property Unitid() As Integer
            Get
                Return _unitid
            End Get
            Set(ByVal value As Integer)
                _unitid = value
            End Set
        End Property
        Public Property Shipmenttypeid() As Integer
            Get
                Return _shipmenttypeid
            End Get
            Set(ByVal value As Integer)
                _shipmenttypeid = value
            End Set
        End Property
        Public Property PickupDailyrunstopid() As Integer
            Get
                Return _pickupDailyrunstopid
            End Get
            Set(ByVal value As Integer)
                _pickupDailyrunstopid = value
            End Set
        End Property
        Public Property atmsite() As String
            Get
                Return _atmsite
            End Get
            Set(ByVal value As String)
                _atmsite = value
            End Set
        End Property

        Public Property atmofficer1id() As Integer
            Get
                Return _atmofficer1id
            End Get
            Set(ByVal Value As Integer)
                _atmofficer1id = Value
            End Set
        End Property

        Public Property atmofficer2id() As Integer
            Get
                Return _atmofficer2id
            End Get
            Set(ByVal Value As Integer)
                _atmofficer2id = Value
            End Set
        End Property
        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property
        Public Property vehicleid() As Integer
            Get
                Return _vehicleid
            End Get
            Set(ByVal Value As Integer)
                _vehicleid = Value
            End Set
        End Property
        'Public Property fueltypeid() As Integer
        '    Get
        '        Return _fueltypeid
        '    End Get
        '    Set(ByVal Value As Integer)
        '        _fueltypeid = Value
        '    End Set
        'End Property

        Public Property isamtrequired() As Integer
            Get
                Return _isamtrequired
            End Get
            Set(ByVal Value As Integer)
                _isamtrequired = Value
            End Set
        End Property
        Public Property RouteStatus() As String
            Get
                Return _RouteStatus
            End Get
            Set(ByVal value As String)
                _RouteStatus = value
            End Set
        End Property
        Public Property Billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal value As String)
                _billtocustomer = value
            End Set
        End Property

        Public Property flg() As Integer
            Get
                Return _flg
            End Get
            Set(ByVal Value As Integer)
                _flg = Value
            End Set
        End Property
        Public Property PaymentModeId() As Integer
            Get
                Return _paymentmodeid
            End Get
            Set(ByVal Value As Integer)
                _paymentmodeid = Value
            End Set
        End Property

        Public Property VendorId() As Integer
            Get
                Return _vendorid
            End Get
            Set(ByVal Value As Integer)
                _vendorid = Value
            End Set
        End Property
        Public Property CouponNo() As String
            Get
                Return _couponno
            End Get
            Set(ByVal Value As String)
                _couponno = Value
            End Set
        End Property
        Public Property FuelTypeId() As Integer
            Get
                Return _fueltypeid
            End Get
            Set(ByVal Value As Integer)
                _fueltypeid = Value
            End Set
        End Property
        Public Property FuelSubTypeId() As Integer
            Get
                Return _fuelsubtypeid
            End Get
            Set(ByVal Value As Integer)
                _fuelsubtypeid = Value
            End Set
        End Property
        Public Property FuelUnitId() As Integer
            Get
                Return _fuelunitid
            End Get
            Set(ByVal Value As Integer)
                _fuelunitid = Value
            End Set
        End Property
        Public Property FuelRate() As Decimal
            Get
                Return _fuelrate
            End Get
            Set(ByVal Value As Decimal)
                _fuelrate = Value
            End Set
        End Property
        Public Property FuelQty() As Decimal
            Get
                Return _fuelqty
            End Get
            Set(ByVal Value As Decimal)
                _fuelqty = Value
            End Set
        End Property
        Public Property FuelAmt() As Decimal
            Get
                Return _fuelamt
            End Get
            Set(ByVal Value As Decimal)
                _fuelamt = Value
            End Set
        End Property

        Public Property LiabilityAmount() As Integer
            Get
                Return _liabilityamt
            End Get
            Set(ByVal Value As Integer)
                _liabilityamt = Value
            End Set
        End Property


#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub
        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub
        Public Sub New(ByVal dailyrunatmid As String, ByVal km As String, ByVal arrivaltime As String, ByVal departuretime As String, ByVal closeseal As String, ByVal auditcount As String, ByVal overagee As String, ByVal shortage As String, ByVal atmid As String, ByVal atmnumber As String, ByVal statusid As String, ByVal rundate As String, ByVal dailyrunid As String, ByVal upperlockid As String, ByVal lowerlockid As String, ByVal statusname As String)
            _dailyrunatmid = dailyrunatmid
            _km = km
            _arrivaltime = arrivaltime
            _departuretime = departuretime
            _closeseal = closeseal
            _auditcount = auditcount
            _overagee = overagee
            _shortage = shortage
            _atmid = atmid
            _atmnumber = atmnumber
            _statusid = statusid
            _rundate = rundate
            _dailyrunid = dailyrunid
            _upperlockid = upperlockid
            _lowerlockid = lowerlockid
            _statusname = statusname
        End Sub
        Public Sub New(ByVal dailyrunatmid As String, ByVal closeseal As String, ByVal auditcount As String, ByVal atmid As String, ByVal atmnumber As String, ByVal rundate As String, ByVal upperlockid As String, ByVal lowerlockid As String, ByVal rsp1 As String, ByVal rsp2 As String)
            _dailyrunatmid = dailyrunatmid
            _closeseal = closeseal
            _auditcount = auditcount
            _atmid = atmid
            _atmnumber = atmnumber
            _rundate = rundate
            _dailyrunid = dailyrunid
            _upperlockid = upperlockid
            _lowerlockid = lowerlockid
            _rsp1 = rsp1
            _rsp2 = rsp2
        End Sub
        Public Sub New(ByVal comodityid As String, ByVal comodity As String)
            _comodityid = comodityid
            _comodity = comodity


        End Sub
        Public Sub New(ByVal dailyrunatmid As String, ByVal dailyrunid As String, ByVal atmnumber As String, ByVal arrivaltime As String, ByVal atmofficer1name As String)
            _dailyrunatmid = dailyrunatmid
            _dailyrunid = dailyrunid
            _atmnumber = atmnumber
            _arrivaltime = arrivaltime
            _atmofficer1name = atmofficer1name

        End Sub
        'Component overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Component Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Component Designer
        'It can be modified using the Component Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region

#Region "Property"

        Public Property VehicleTypeId() As Integer
            Get
                Return _vehicletypeid
            End Get
            Set(ByVal Value As Integer)
                _vehicletypeid = Value
            End Set
        End Property

        Public Property oprresult() As String
            Get
                Return _oprresult
            End Get
            Set(ByVal Value As String)
                _oprresult = Value
            End Set
        End Property
        Public Property comodity() As String
            Get
                Return _comodity
            End Get
            Set(ByVal Value As String)
                _comodity = Value
            End Set
        End Property

        Public Property counted() As Boolean
            Get
                Return _counted
            End Get
            Set(ByVal Value As Boolean)
                _counted = Value
            End Set
        End Property
        Public Property adminoverage() As String
            Get
                Return _adminoverage
            End Get
            Set(ByVal Value As String)
                _adminoverage = Value
            End Set
        End Property
        Public Property physoverage() As String
            Get
                Return _physoverage
            End Get
            Set(ByVal Value As String)
                _physoverage = Value
            End Set
        End Property
        Public Property adminshortage() As String
            Get
                Return _adminshortage
            End Get
            Set(ByVal Value As String)
                _adminshortage = Value
            End Set
        End Property
        Public Property physhortage() As String
            Get
                Return _physhortage
            End Get
            Set(ByVal Value As String)
                _physhortage = Value
            End Set
        End Property
        Public Property cards() As String
            Get
                Return _cards
            End Get
            Set(ByVal Value As String)
                _cards = Value
            End Set
        End Property
        Public Property envelop() As String
            Get
                Return _envelop
            End Get
            Set(ByVal Value As String)
                _envelop = Value
            End Set
        End Property
        Public Property cashswap() As String
            Get
                Return _cashswap
            End Get
            Set(ByVal Value As String)
                _cashswap = Value
            End Set
        End Property
        Public Property cashrepl() As String
            Get
                Return _cashrepl
            End Get
            Set(ByVal Value As String)
                _cashrepl = Value
            End Set
        End Property
        Public Property servicetypeid() As String
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As String)
                _servicetypeid = Value
            End Set
        End Property

        Public Property qty() As String
            Get
                Return _qty
            End Get
            Set(ByVal Value As String)
                _qty = Value
            End Set
        End Property
        Public Property parcelvalue() As String
            Get
                Return _parcelvalue
            End Get
            Set(ByVal Value As String)
                _parcelvalue = Value
            End Set
        End Property

        Public Property comodityid() As String
            Get
                Return _comodityid
            End Get
            Set(ByVal Value As String)
                _comodityid = Value
            End Set
        End Property
        Public Property rsp1() As String
            Get
                Return _rsp1
            End Get
            Set(ByVal Value As String)
                _rsp1 = Value
            End Set
        End Property
        Public Property rsp2() As String
            Get
                Return _rsp2
            End Get
            Set(ByVal Value As String)
                _rsp2 = Value
            End Set
        End Property
        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
            End Set
        End Property
        Public Property upperlockid() As String
            Get
                Return _upperlockid
            End Get
            Set(ByVal Value As String)
                _upperlockid = Value
            End Set
        End Property
        Public Property lowerlockid() As String
            Get
                Return _lowerlockid
            End Get
            Set(ByVal Value As String)
                _lowerlockid = Value
            End Set
        End Property
        Public Property routesheetid() As String
            Get
                Return _routesheetid
            End Get
            Set(ByVal Value As String)
                _routesheetid = Value
            End Set
        End Property
        Public Property atmofficer1name() As String
            Get
                Return _atmofficer1name
            End Get
            Set(ByVal Value As String)
                _atmofficer1name = Value
            End Set
        End Property

        Public Property dailyrunatmid() As String
            Get
                Return _dailyrunatmid
            End Get
            Set(ByVal Value As String)
                _dailyrunatmid = Value
            End Set
        End Property

        Public Property km() As String
            Get
                Return _km
            End Get
            Set(ByVal Value As String)
                _km = Value
            End Set
        End Property
        ''' Changes Made By Santosh as on 17-11-08 (Start)
        Public Property swapAmt() As String
            Get
                Return _swapAmt
            End Get
            Set(ByVal Value As String)
                _swapAmt = Value
            End Set
        End Property

        Public Property repelAmt() As String
            Get
                Return _repelAmt
            End Get
            Set(ByVal Value As String)
                _repelAmt = Value
            End Set
        End Property

        '_LiablityAmt

        Public Property LiablityAmt() As Double
            Get
                Return _LiablityAmt
            End Get
            Set(ByVal Value As Double)
                _LiablityAmt = Value
            End Set
        End Property
        ''' Changes Made By Santosh as on 17-11-08 (END)

        Public Property arrivaltime() As String
            Get
                Return _arrivaltime
            End Get
            Set(ByVal Value As String)
                _arrivaltime = Value
            End Set
        End Property

        Public Property departuretime() As String
            Get
                Return _departuretime
            End Get
            Set(ByVal Value As String)
                _departuretime = Value
            End Set
        End Property

        Public Property closeseal() As String
            Get
                Return _closeseal
            End Get
            Set(ByVal Value As String)
                _closeseal = Value
            End Set
        End Property

        Public Property auditcount() As String
            Get
                Return _auditcount
            End Get
            Set(ByVal Value As String)
                _auditcount = Value
            End Set
        End Property

        Public Property overagee() As String
            Get
                Return _overagee
            End Get
            Set(ByVal Value As String)
                _overagee = Value
            End Set
        End Property

        Public Property shortage() As String
            Get
                Return _shortage
            End Get
            Set(ByVal Value As String)
                _shortage = Value
            End Set
        End Property

        Public Property atmid() As String
            Get
                Return _atmid
            End Get
            Set(ByVal Value As String)
                _atmid = Value
            End Set
        End Property

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
            End Set
        End Property

        Public Property statusid() As String
            Get
                Return _statusid
            End Get
            Set(ByVal Value As String)
                _statusid = Value
            End Set
        End Property

        Public Property rundate() As String
            Get
                Return _rundate
            End Get
            Set(ByVal Value As String)
                _rundate = Value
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
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'remarks
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property
        Public Property Query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
            End Set
        End Property 'Query
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'OrderBy
        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property 'WhereClause
#End Region


        Public Function GetPrevKmReading() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(2) = New SqlParameter("@arrivaltime", arrivaltime)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetPrevKmReading", sqlParams)
        End Function

        Public Function CheckCbrType() As SqlDataReader

            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckCbr", sqlParams)

        End Function
        Public Function CheckCDPType() As SqlDataReader

            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "checkcdpentrycheck", sqlParams)

        End Function



        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetATM() As RouteSheetATMColloection
            Dim SqlQuery As String = "select dailyrunatmid, dailyrunid,atmnumber,arrivaltime,atmofficer1name from V_RoutesheetAtm " & WhereClause & OrderBy
            Return FillRouteSheetATM(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetComodity() As SqlDataReader
            Dim Query As String
            Query = "select * from  t_comodity order by comodity"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetAtmLockError() As SqlDataReader
            Dim Query As String
            Query = "select * from  V_DailyRunAtmLockNotClosed"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function GetDataReaderAtm() As SqlDataReader
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetAtm", sqlParams)
        End Function
        Public Function GetRouetSheetDataForEdit() As DataSet
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RoutesheetData_new", sqlParams)
        End Function
        Public Function GetDataSetAtm() As DataSet
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetAtmForS", sqlParams)
        End Function
        Public Function GetFuelVendor() As DataSet
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetVehicleVendor", sqlParams)
        End Function
        Public Function GetFuelType() As DataSet
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@parentid", fueltypeid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetFuelType", sqlParams)
        End Function
        Public Function GetFuelUnit() As DataSet
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetFuelUnit")
        End Function
        Public Function GetFuelDataByVehicle() As DataSet
            Dim query As String = " select tblvehiclemst.fuelid,tblfuelmst.unitid from " & _
                                  " vehicle.dbo.tblvehiclemst tblvehiclemst inner join vehicle.dbo.tblfuelmst tblfuelmst on tblvehiclemst.fuelid=tblfuelmst.fuelid " & _
                                  " where vehicleid = " & vehicleid
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
        End Function
       
        Public Function GetComodityC(ByVal isPopulated As Boolean) As RouteSheetATMColloection
            Dim SqlQuery As String = "select comodity,comodityid from t_comodity" & WhereClause & OrderBy
            Return FillCommodity(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillCommodity(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As RouteSheetATMColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RouteSheetAtm(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RouteSheetAtm(DataReader("comodityid"), DataReader("comodity")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetDataReaderAtms() As SqlDataReader
            Try
                Dim sqlParams(0) As SqlParameter
                sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
                Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetAtms", sqlParams)
            Catch e As SqlException

            End Try
        End Function
        Public Function GetDataReaderAtmsform() As SqlDataReader
            Try
                Dim sqlParams(1) As SqlParameter
                sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
                sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
                Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetAtmsNew1", sqlParams)
            Catch e As SqlException

            End Try
        End Function
        Public Function GetDataReaderAtmsNew() As SqlDataReader
            Try
                Dim sqlParams(0) As SqlParameter
                sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunid)
                Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetAtmsNew", sqlParams)
            Catch e As SqlException

            End Try
        End Function
        Public Function Get_RSCount() As Integer
            Dim sqlParams(0) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetCount", sqlParams)
            Return RetValue
        End Function
        Public Function GetRSCount() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            'Dim RouteStatus As String
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(2) = New SqlParameter("@Status", SqlDbType.NVarChar, 2, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetCount", sqlParams)
            RetValue = sqlParams(1).Value
            RouteStatus = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function GetRSCountCenCon() As Integer

            Dim sqlParams(0) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetCountCencon", sqlParams)
            Return RetValue
        End Function
        Public Function CheckRSHeader() As Integer

            Dim sqlParams(0) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckRSHeader", sqlParams)
            Return RetValue
        End Function
        Public Function GetRSValidation() As Integer
            Dim sqlParams(0) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetCheck", sqlParams)
            Return RetValue
        End Function

        ''' Changes Made By  Santosh as on 12-12-2008 (Start)
        Public Function CheckRSHeaderWhileClose() As Integer
            Dim sqlParams(0) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetCloseCheck", sqlParams)
            Return RetValue
        End Function

        ''' Changes Made By  Santosh as on 12-12-2008 (End)
        'Public Function GetRSCheckAll() As SqlParameterCollection

        '    'Dim sqlParams(3) As SqlParameter
        '    ' Dim RetValue As SqlParameterCollection
        '    'Dim s As New SqlCommand

        '    'sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)

        '    'sqlParams(1) = New SqlParameter("@checkval", "")
        '    'sqlParams(1).Direction = ParameterDirection.Output

        '    'sqlParams(2) = New SqlParameter("@checkcount", "")
        '    'sqlParams(2).Direction = ParameterDirection.Output

        '    'sqlParams(3) = New SqlParameter("@checkcencon", "")
        '    'sqlParams(3).Direction = ParameterDirection.Output



        '    's = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetCheckAll", sqlParams)


        '    Return 0
        'End Function
        Public Function CheckRSWhileClose() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@vehicletypeid", VehicleTypeId)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ValidateRoutesheetClose", sqlParams)
            RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function GetRSCountLockNotClose() As Integer

            Dim sqlParams(0) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetCountLockNotClose", sqlParams)
            Return RetValue
        End Function

        Public Function GetDataReaderAtmReasign() As SqlDataReader
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetAtmReasign", sqlParams)
        End Function
        Public Function GetDataReaderAtmReasignD() As SqlDataReader
            Dim Query As String
            Query = "select * from GetAtmIdForR " & Me.WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetDataReaderStopReasignD() As SqlDataReader
            Dim Query As String
            Query = "select * from GetStopIdForR " & Me.WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetDataReaderStopReasign() As SqlDataReader
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetStopReasign", sqlParams)
        End Function
        Public Function FillRouteSheetATM(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As RouteSheetATMColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RouteSheetAtm(Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RouteSheetAtm(DataReader("dailyrunatmid"), DataReader("dailyrunid"), DataReader("atmnumber"), DataReader("arrivaltime"), DataReader("atmofficer1name")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetRouteSheet(ByVal isPopulated As Boolean) As SqlDataReader
            Dim SqlQuery As String = " Select customername,billtocustomer, dailyrunatmid,km,arrivaltime,departuretime,closeseal,auditcount,atmid,atmnumber,statusid,rundate,dailyrunid,upperlockid,lowerlockid,statusname,atmofficer1name,comodity,parcelvalue,servicegroup,comodityid,servicetype,servicetypeid,servicetypeid,quantity,servicegroupid,iscounted,oprresult,stoptypeid,swapamount,repleamount,atmamount,operator,atmofficer1id,vehicletypeid,isamtrequired,isotccloserequired,atmofficer2id,atmsite,ShipmentTypeId, paymentmodeid,vendorid,couponno,fueltypeid,fuelsubtypeid,fuelunitid,fuelrate from V_RouteSheetData  " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetRouteSheetAtm() As RouteSheetATMColloection
            Dim SqlQuery As String = "Select  dailyrunatmid,closeseal,auditcount,atmid,rundate,atmnumber,upperlockid,isnull(lowerlockid,0) as lowerlockid,rsp1,rsp2,billtocustomer  from V_RouteSheetData  " & WhereClause & OrderBy
            Return FillRSATMClose(GetDataReader(SqlQuery), False)
        End Function
        Public Function FillRSATMClose(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As RouteSheetATMColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RouteSheetAtm(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RouteSheetAtm(DataReader("dailyrunatmid"), DataReader("closeseal"), DataReader("auditcount"), DataReader("atmid"), DataReader("atmnumber"), DataReader("rundate"), DataReader("upperlockid"), DataReader("lowerlockid"), DataReader("rsp1"), DataReader("rsp2")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        'Public Function GetRouteSheet(ByVal isPopulated As Boolean) As RouteSheetATMColloection
        '    Dim SqlQuery As String = "Select routesheetid,dailyrunatmid,km,arrivaltime,departuretime,closeseal,auditcount,overagee,shortage,atmid,atmnumber,statusid,rundate,dailyrunid,upperlockid,lowerlockid,statusname  from V_RouteSheetData  " & WhereClause & OrderBy
        '    Return FillRouteSheet(GetDataReader(SqlQuery), isPopulated)
        'End Function
        Public Function FillRouteSheet(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As RouteSheetATMColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RouteSheetAtm(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RouteSheetAtm(DataReader("dailyrunatmid"), DataReader("km"), DataReader("arrivaltime"), DataReader("departuretime"), DataReader("closeseal"), DataReader("auditcount"), DataReader("overagee"), DataReader("shortage"), DataReader("atmid"), DataReader("atmnumber"), DataReader("statusid"), DataReader("rundate"), DataReader("dailyrunid"), DataReader("upperlockid"), DataReader("lowerlockid"), DataReader("statusname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function


        Public Function UpdateStop() As Integer
            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@comodityid", comodityid)
            sqlParams(6) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(7) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(8) = New SqlParameter("@quantity", qty)
            sqlParams(9) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(10) = New SqlParameter("@ADDEDBY", ModifiedBy)
            sqlParams(11) = New SqlParameter("@counted", counted)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateDailyRouteSheetStop", sqlParams)
            RetValue = sqlParams(12).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function isEntryExistsIntoIOCL() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrnstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckRouteEntryInToIOCL", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function UpdateFuelStop() As Integer
            Dim sqlParams(17) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@parcelvalue", FuelAmt)
            sqlParams(6) = New SqlParameter("@quantity", FuelQty)
            sqlParams(7) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(8) = New SqlParameter("@ADDEDBY", ModifiedBy)
            sqlParams(9) = New SqlParameter("@counted", counted)
            sqlParams(10) = New SqlParameter("@paymentmodeid", PaymentModeId)
            sqlParams(11) = New SqlParameter("@vendorid", VendorId)
            sqlParams(12) = New SqlParameter("@couponno", CouponNo)
            sqlParams(13) = New SqlParameter("@fueltypeid", FuelTypeId)
            sqlParams(14) = New SqlParameter("@fuelsubtypeid", FuelSubTypeId)
            sqlParams(15) = New SqlParameter("@fuelunitid", FuelUnitId)
            sqlParams(16) = New SqlParameter("@fuelrate", FuelRate)
            sqlParams(17) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateDailyRouteSheetStopForFuel", sqlParams)
            RetValue = sqlParams(17).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function UpdateATM() As Integer
            Dim sqlParams(15) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@CLOSESEAL", IIf(closeseal = "", "", closeseal))
            sqlParams(6) = New SqlParameter("@AUDITCOUNT", IIf(auditcount = "", "", auditcount))
            sqlParams(7) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(8) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(9) = New SqlParameter("@counted", counted)
            sqlParams(10) = New SqlParameter("@oprresult", oprresult)
            sqlParams(11) = New SqlParameter("@comodityid", comodityid)
            sqlParams(12) = New SqlParameter("@swapamount", swapAmt)
            sqlParams(13) = New SqlParameter("@repleamount", repelAmt)
            sqlParams(14) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(15) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRouteSheetAtm", sqlParams)
            RetValue = sqlParams(15).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function UpdateStopNoValidation() As Integer
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@comodityid", comodityid)
            sqlParams(6) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(7) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(8) = New SqlParameter("@quantity", qty)
            sqlParams(9) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(10) = New SqlParameter("@ADDEDBY", ModifiedBy)
            sqlParams(11) = New SqlParameter("@counted", counted)
            sqlParams(12) = New SqlParameter("@statusid", statusid)
            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRSStopNoValidation", sqlParams)
            RetValue = sqlParams(13).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function UpdateATMNoValidation() As Integer
            Dim sqlParams(16) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@CLOSESEAL", IIf(closeseal = "", "", closeseal))
            sqlParams(6) = New SqlParameter("@AUDITCOUNT", IIf(auditcount = "", "", auditcount))
            sqlParams(7) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(8) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(9) = New SqlParameter("@counted", counted)
            sqlParams(10) = New SqlParameter("@oprresult", oprresult)
            sqlParams(11) = New SqlParameter("@comodityid", comodityid)
            sqlParams(12) = New SqlParameter("@swapamount", swapAmt)
            sqlParams(13) = New SqlParameter("@repleamount", repelAmt)
            sqlParams(14) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(15) = New SqlParameter("@statusid", statusid)
            sqlParams(16) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRSAtmNoValidation", sqlParams)
            RetValue = sqlParams(16).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function InsertStop() As Integer
            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@comodityid", comodityid)
            sqlParams(6) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(7) = New SqlParameter("@quantity", qty)
            sqlParams(8) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(9) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(10) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(11) = New SqlParameter("@counted", counted)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertDailyRouteSheetStop", sqlParams)
            RetValue = sqlParams(12).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function InsertStopFuel() As Integer
            Dim sqlParams(17) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@parcelvalue", FuelAmt)
            sqlParams(6) = New SqlParameter("@quantity", FuelQty)
            sqlParams(7) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(8) = New SqlParameter("@ADDEDBY", ModifiedBy)
            sqlParams(9) = New SqlParameter("@counted", counted)
            sqlParams(10) = New SqlParameter("@paymentmodeid", PaymentModeId)
            sqlParams(11) = New SqlParameter("@vendorid", VendorId)
            sqlParams(12) = New SqlParameter("@couponno", CouponNo)
            sqlParams(13) = New SqlParameter("@fueltypeid", FuelTypeId)
            sqlParams(14) = New SqlParameter("@fuelsubtypeid", FuelSubTypeId)
            sqlParams(15) = New SqlParameter("@fuelunitid", FuelUnitId)
            sqlParams(16) = New SqlParameter("@fuelrate", FuelRate)
            sqlParams(17) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertDailyRouteSheetStopForFuel", sqlParams)
            RetValue = sqlParams(17).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function InsertATM() As Integer
            Dim sqlParams(15) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@CLOSESEAL", IIf(closeseal = "", "", closeseal))
            sqlParams(6) = New SqlParameter("@AUDITCOUNT", IIf(auditcount = "", "", auditcount))
            sqlParams(7) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(8) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(9) = New SqlParameter("@counted", counted)
            sqlParams(10) = New SqlParameter("@oprresult", oprresult)
            sqlParams(11) = New SqlParameter("@comodityid", comodityid)
            ''' Changes Made By Santosh R Dube as on 17-11-08 (START)
            sqlParams(12) = New SqlParameter("@swapamount ", swapAmt)
            sqlParams(13) = New SqlParameter("@repleamount ", repelAmt)
            sqlParams(14) = New SqlParameter("@atmamount", LiablityAmt)
            ''' ''' Changes Made By Santosh R Dube as on 17-11-08 (END)
            sqlParams(15) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRouteSheetAtm", sqlParams)
            RetValue = sqlParams(15).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function UpdateAd_HocStop() As Integer
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@comodityid", comodity)
            sqlParams(6) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(7) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(8) = New SqlParameter("@quantity", qty)
            sqlParams(9) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(10) = New SqlParameter("@ADDEDBY", ModifiedBy)
            sqlParams(11) = New SqlParameter("@counted", counted)
            sqlParams(12) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(13) = New SqlParameter("@atmofficer2id", atmofficer2id)

            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHistoricalRouteSheetStop", sqlParams)
            RetValue = sqlParams(14).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function UpdateAd_HocStopFuel() As Integer
            Dim sqlParams(21) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@comodityid", comodity)
            sqlParams(6) = New SqlParameter("@parcelvalue", FuelAmt)
            sqlParams(7) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(8) = New SqlParameter("@quantity", FuelQty)
            sqlParams(9) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(10) = New SqlParameter("@ADDEDBY", ModifiedBy)
            sqlParams(11) = New SqlParameter("@counted", counted)
            sqlParams(12) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(13) = New SqlParameter("@atmofficer2id", atmofficer2id)
            sqlParams(14) = New SqlParameter("@paymentmodeid", PaymentModeId)
            sqlParams(15) = New SqlParameter("@vendorid", VendorId)
            sqlParams(16) = New SqlParameter("@couponno", CouponNo)
            sqlParams(17) = New SqlParameter("@fueltypeid", FuelTypeId)
            sqlParams(18) = New SqlParameter("@fuelsubtypeid", FuelSubTypeId)
            sqlParams(19) = New SqlParameter("@fuelunitid", FuelUnitId)
            sqlParams(20) = New SqlParameter("@fuelrate", FuelRate)
            sqlParams(21) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHistoricalRouteSheetStopForFuel", sqlParams)
            RetValue = sqlParams(21).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function UpdateAd_HocATM() As Integer
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@counted", counted)
            sqlParams(8) = New SqlParameter("@comodityid", comodityid)
            sqlParams(9) = New SqlParameter("@swapamount", swapAmt)
            sqlParams(10) = New SqlParameter("@repleamount", repelAmt)
            sqlParams(11) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(12) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHistoricalRouteSheetAtm", sqlParams)
            RetValue = sqlParams(13).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function InsertAd_HocATM() As Integer
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@atmid", atmid)
            sqlParams(2) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(5) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(6) = New SqlParameter("@KM", km)
            sqlParams(7) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(8) = New SqlParameter("@repleamount ", repelAmt)
            sqlParams(9) = New SqlParameter("@swapamount ", swapAmt)
            sqlParams(10) = New SqlParameter("@isCounted", counted)
            sqlParams(11) = New SqlParameter("@addedby", AddedBy)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertRoutesheetHistoricalAtm", sqlParams)
            RetValue = sqlParams(12).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function InsertAd_HocStop() As Integer
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@stopid", atmid)
            sqlParams(2) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(3) = New SqlParameter("@atmofficer2id", atmofficer2id)
            sqlParams(4) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(5) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(6) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(7) = New SqlParameter("@KM", km)
            sqlParams(8) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(9) = New SqlParameter("@isCounted", counted)
            sqlParams(10) = New SqlParameter("@addedby", AddedBy)
            sqlParams(11) = New SqlParameter("@comodityid", comodity)
            sqlParams(12) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(13) = New SqlParameter("@quantity", qty)
            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertRoutesheetHistoricalStop", sqlParams)
            RetValue = sqlParams(14).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function InsertAd_HocStopFuel() As Integer
            Dim sqlParams(21) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@stopid", atmid)
            sqlParams(2) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(3) = New SqlParameter("@atmofficer2id", atmofficer2id)
            sqlParams(4) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(5) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(6) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(7) = New SqlParameter("@KM", km)
            sqlParams(8) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(9) = New SqlParameter("@isCounted", counted)
            sqlParams(10) = New SqlParameter("@addedby", AddedBy)
            sqlParams(11) = New SqlParameter("@comodityid", comodity)
            sqlParams(12) = New SqlParameter("@parcelvalue", FuelAmt)
            sqlParams(13) = New SqlParameter("@quantity", FuelQty)
            sqlParams(14) = New SqlParameter("@paymentmodeid", PaymentModeId)
            sqlParams(15) = New SqlParameter("@vendorid", VendorId)
            sqlParams(16) = New SqlParameter("@couponno", CouponNo)
            sqlParams(17) = New SqlParameter("@fueltypeid", FuelTypeId)
            sqlParams(18) = New SqlParameter("@fuelsubtypeid", FuelSubTypeId)
            sqlParams(19) = New SqlParameter("@fuelunitid", FuelUnitId)
            sqlParams(20) = New SqlParameter("@fuelrate", FuelRate)


            sqlParams(21) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertRoutesheetHistoricalStopForFuel", sqlParams)
            RetValue = sqlParams(21).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function InsertAd_HocIACStop() As Integer
            Dim sqlParams(22) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@stopid", atmid)
            sqlParams(2) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(3) = New SqlParameter("@atmofficer2id", atmofficer2id)
            sqlParams(4) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(5) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(6) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(7) = New SqlParameter("@KM", km)
            sqlParams(8) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(9) = New SqlParameter("@isCounted", counted)
            sqlParams(10) = New SqlParameter("@addedby", AddedBy)
            sqlParams(11) = New SqlParameter("@comodityid", comodity)
            sqlParams(12) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(13) = New SqlParameter("@quantity", qty)
            sqlParams(14) = New SqlParameter("@DomesticAWB", DomesticAWB)
            sqlParams(15) = New SqlParameter("@Unitid", Unitid)
            sqlParams(16) = New SqlParameter("@Pieces", Pieces)
            sqlParams(17) = New SqlParameter("@Shipmenttypeid", Shipmenttypeid)
            sqlParams(18) = New SqlParameter("@pickupDailyrunstopid", PickupDailyrunstopid)
            sqlParams(19) = New SqlParameter("@miscType", MiscType)
            sqlParams(20) = New SqlParameter("@MiscNo", MiscNo)
            sqlParams(21) = New SqlParameter("@LiabilityAmt", LiabilityAmount)
            sqlParams(22) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertRoutesheetHistoricalIACStop", sqlParams)
            RetValue = sqlParams(22).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function UpdateAd_HocIACStop() As Integer
            Dim sqlParams(21) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(3) = New SqlParameter("@atmofficer2id", atmofficer2id)
            sqlParams(4) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(5) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(6) = New SqlParameter("@amount", LiablityAmt)
            sqlParams(7) = New SqlParameter("@KM", km)
            sqlParams(8) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(9) = New SqlParameter("@addedby", AddedBy)
            sqlParams(10) = New SqlParameter("@comodityid", comodity)
            sqlParams(11) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(12) = New SqlParameter("@quantity", qty)
            sqlParams(13) = New SqlParameter("@DomesticAWB", DomesticAWB)
            sqlParams(14) = New SqlParameter("@Unitid", Unitid)
            sqlParams(15) = New SqlParameter("@Pieces", Pieces)
            sqlParams(16) = New SqlParameter("@Shipmenttypeid", Shipmenttypeid)
            sqlParams(17) = New SqlParameter("@pickupDailyrunstopid", PickupDailyrunstopid)
            sqlParams(18) = New SqlParameter("@miscType", MiscType)
            sqlParams(19) = New SqlParameter("@MiscNo", MiscNo)
            sqlParams(20) = New SqlParameter("@LiabilityAmt", LiabilityAmount)
            sqlParams(21) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHistoricalRouteSheetIACStop", sqlParams)
            RetValue = sqlParams(21).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function DeleteAd_HocStop() As Integer
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@stopatmid", atmid)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteHistoricalRun", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 


        Public Function CloseRouteSheet() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CloseRouteSheet", sqlParams)
            RetValue = sqlParams(2).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function CloseRouteSheetNoATM() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CloseRouteSheetForNoATM", sqlParams)
            RetValue = sqlParams(2).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save			

        Public Function IslockOpen() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_IsLockOpen", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function SP_IsLockOpen_History() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_IsLockOpen_History", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save


        Public Function IslockClose() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_IsLockClose", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function CheckValidKmTime() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@km", km)
            sqlParams(2) = New SqlParameter("@departuretime", departuretime)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RouesheetCheckValidKmTime", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function Check_Atm_Entry() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@atmid", atmid)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_Check_Entry", sqlParams)
            RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function CheckValidKmTimeforservice() As Integer
            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@km", km)
            sqlParams(2) = New SqlParameter("@departuretime", departuretime)
            sqlParams(3) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlParams(4) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(5) = New SqlParameter("@vehicletypeid", VehicleTypeId)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RoutesheetTimeKmCheck", sqlParams)
            RetValue = sqlParams(6).Value
            sqlParams = Nothing
            Return RetValue

        End Function
        'New Functions by Anand *************************************************
        Public Function GetDataReaderAtmsservice() As SqlDataReader
            Try
                Dim sqlParams(0) As SqlParameter
                sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
                Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetAtmservicechange", sqlParams)
            Catch e As SqlException

            End Try
        End Function
        Public Function Changeservice() As Integer
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(2) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlParams(3) = New SqlParameter("@departuretime", departuretime)
            sqlParams(4) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(5) = New SqlParameter("@swapamount", swapAmt)
            sqlParams(6) = New SqlParameter("@repleamount", repelAmt)
            sqlParams(7) = New SqlParameter("@parcelvalue", parcelvalue)
            sqlParams(8) = New SqlParameter("@quantity", qty)
            sqlParams(9) = New SqlParameter("@comodityid", comodityid)
            sqlParams(10) = New SqlParameter("@km", km)
            sqlParams(11) = New SqlParameter("@iscounted", counted)
            sqlParams(12) = New SqlParameter("@flg", flg)
            sqlParams(13) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Changeservice", sqlParams)
            RetValue = sqlParams(14).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        '****************************************
        '*****************************************
        Public Sub UpdateRouteLiabilityandtraveledtime(ByVal dailyrunid As String)
            Try
                Dim sqlParams(0) As SqlParameter
                sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
                BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateRouteLiabilityandtraveledtime", sqlParams)
            Catch e As SqlException

            End Try
        End Sub
        'bala
        Public Function GetCBRDataadhoc() As SqlDataReader
            Dim Query As String
            Query = " select * from  T_CBRAtmOthers " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function CheckForStopEntryDetails() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@isUpdate", IsUpdate)
            sqlParams(2) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckForStopEntryDetails", sqlParams)
        End Function
        Public Function GetFuelRate() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@FuelId", FuelTypeId)
            sqlParams(2) = New SqlParameter("@rundate", rundate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetFuelRate", sqlParams)
        End Function
        Public Function GetKmConfig() As Integer
            'Return 1
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "select pvalue from T_PARAMETERS where paramid= 37 ")
        End Function

        Public Function GetRouteHeaderTimeKm(ByVal dailyrunid As String) As DataSet
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RouteHeaderTimeKmValidation", sqlParams)
        End Function

        Public Function InsertReportAccessDetail(ByVal _reportname As String, ByVal _userid As Integer, ByVal _Addedon As DateTime) As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@reportname", _reportname)
            sqlParams(1) = New SqlParameter("@userid", _userid)
            sqlParams(2) = New SqlParameter("@accessedon", _Addedon)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertReportAccessDetail", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function InsertBNA() As Integer
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@CLOSESEAL", IIf(closeseal = "", "", closeseal))
            sqlParams(6) = New SqlParameter("@AUDITCOUNT", IIf(auditcount = "", "", auditcount))
            sqlParams(7) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(8) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(9) = New SqlParameter("@counted", counted)
            sqlParams(10) = New SqlParameter("@oprresult", oprresult)
            sqlParams(11) = New SqlParameter("@comodityid", comodityid)
            ''' Changes Made By Santosh R Dube as on 17-11-08 (START)
            sqlParams(12) = New SqlParameter("@swapamount ", swapAmt)

            sqlParams(13) = New SqlParameter("@atmamount", LiablityAmt)
            ''' ''' Changes Made By Santosh R Dube as on 17-11-08 (END)
            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRouteSheetBNA", sqlParams)
            RetValue = sqlParams(14).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function UpdateBNA() As Integer
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@CLOSESEAL", IIf(closeseal = "", "", closeseal))
            sqlParams(6) = New SqlParameter("@AUDITCOUNT", IIf(auditcount = "", "", auditcount))
            sqlParams(7) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(8) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(9) = New SqlParameter("@counted", counted)
            sqlParams(10) = New SqlParameter("@oprresult", oprresult)
            sqlParams(11) = New SqlParameter("@comodityid", comodityid)
            sqlParams(12) = New SqlParameter("@swapamount", swapAmt)

            sqlParams(13) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "[SP_UpdateDailyRouteSheetBNA]", sqlParams)
            RetValue = sqlParams(14).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function InsertAd_HocBNA() As Integer
            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@atmid", atmid)
            sqlParams(2) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(5) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(6) = New SqlParameter("@KM", km)
            sqlParams(7) = New SqlParameter("@DEPARTURETIME", departuretime)

            sqlParams(8) = New SqlParameter("@swapamount ", swapAmt)
            sqlParams(9) = New SqlParameter("@isCounted", counted)
            sqlParams(10) = New SqlParameter("@addedby", AddedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertRoutesheetHistoricalBNA", sqlParams)
            RetValue = sqlParams(11).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 


        Public Function UpdateAd_HocBNA() As Integer
            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@KM", km)
            sqlParams(3) = New SqlParameter("@ARRIVALTIME", arrivaltime)
            sqlParams(4) = New SqlParameter("@DEPARTURETIME", departuretime)
            sqlParams(5) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@counted", counted)
            sqlParams(8) = New SqlParameter("@comodityid", comodityid)
            sqlParams(9) = New SqlParameter("@swapamount", swapAmt)

            sqlParams(10) = New SqlParameter("@atmamount", LiablityAmt)
            sqlParams(11) = New SqlParameter("@atmofficer1id", atmofficer1id)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHistoricalRouteSheetBNA", sqlParams)
            RetValue = sqlParams(12).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

      Public Function GetRoutesheetservices() As DataSet
            Try
                Dim sqlParams(0) As SqlParameter
                sqlParams(0) = New SqlParameter("@servicetypeid", servicetypeid)
                Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetRoutesheetservices", sqlParams)
            Catch e As SqlException

            End Try
        End Function

      Public Function IsMHlockOpen() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_IsMHLockOpen", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 

        ' shakti 06.02.2017
        Public Function GetLockGenration() As DataSet

            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckATMLockGenration", sqlParams)

        End Function

         Public Function GetValidatecrew() As DataSet

            Dim sqlParams(9) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@atmofficer2id", atmofficer2id)
            sqlParams(2) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(3) = New SqlParameter("@driver", driver)
            sqlParams(4) = New SqlParameter("@Gunman1", Gunman1)
            sqlParams(5) = New SqlParameter("@Gunman2", Gunman2)
            sqlParams(6) = New SqlParameter("@Loader1", loader1)
            sqlParams(7) = New SqlParameter("@Loader2", loader2)
            sqlParams(8) = New SqlParameter("@starttime", starttime)
            sqlParams(9) = New SqlParameter("@stoptime", endtime)
         


            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_validatecrew", sqlParams)


        End Function


    End Class
End Namespace