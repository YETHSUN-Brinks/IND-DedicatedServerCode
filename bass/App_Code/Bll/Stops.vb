Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Configuration
Imports System.Runtime.Remoting.Metadata.W3cXsd2001

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Stops
        Inherits System.ComponentModel.Component

        Private _pickupDailyrunstopid As Integer
        Private _CustomerType As Integer
        Private _stopid As Integer
        Private _billstopid As Integer
        Private _customerid As Integer
        Private _invoicecustomerid As Integer
        Private _billtocustomer As String
        Private _branchid As Integer
        Private _branchcode As String
        Private _branchname As String
        Private _customername As String
        Private _distencekm As Double
        Private _locationname As String
        Private _pickupdate As String
        Private _locationid As Integer
        Private _locationaddres As String
        Private _address As String
        Private _stopname As String
        Private _landmarkid As Integer
        Private _srvicetypeid As Integer
        Private _servicetype As String
        Private _servicesubgroupid As Integer
        Private _servicesubgroup As String
        Private _servicegroup As String
        Private _servicegroupid As Integer
        Private _lobid As Integer
        Private _lob As String
        Private _landmarkname As String
        Private _countrycode As String
        Private _countryname As String
        Private _zoneid As Integer
        Private _zonename As String
        Private _stateid As Integer
        Private _stoptypeid As Integer
        Private _statecode As String
        Private _statename As String
        Private _cityid As Integer
        Private _citycode As String
        Private _cityname As String
        Private _pincode As String
        Private _phone As String
        Private _faxno As String
        Private _mobile As String
        Private _emailid As String
        Private _countryid As Integer
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _routeid As Integer
        Private _routeno As Integer
        Private _billtocustomerid As Integer
        Private _arrivaltime As String
        Private _masterruncitid As String
        Private _statusid As Integer
        Private _statusname As String
        Private _stopdesc As String
        Private _customerunid As String
        Private _takeoverdate As String
        Private _handoverdate As String
        Private _accountno As String
        Private _hierarchycode As String
        Private _dealercode As String
        Private _responsezoneid As String
        Private _networkid As String
        Private _clientarrangement As Integer
        ''' New Change Start as on 13-02-2009 for Atm Site Name
        Private _AtmSiteId As Integer
        Private _ATmSiteIdName As String
        Private _newstopname As String
        Private _custsubcode As String
        Private _customerBranch As String
        Private _additionalInfo1 As String
        Private _additionalInfo2 As String
        Private _additionalInfo3 As String
        Private _additionalInfo4 As String
        Private _additionalInfo5 As String
        Private _cashLimit As Integer
        Private _depdivisioncode As String
        Private _merging As Boolean
        Private _citylimit As Boolean
        Private _qrcodeenable As Boolean
        Private _pLevel As Integer
        Private _depositbank As String
        Private _domesticAWB As String
        Private _pieces As Integer
        Private _unitid As Integer
        Private _unit As String
        Private _shipmenttypeid As Integer
        Private _shipmenttype As String
        Private _dailyrunstopid As Integer
        Private _dailyrunid As String
        Private _departuretime As String
        Private _departuredt As String
        Private _arrivaldt As String

        Private _parcelval As Double
        Private _qty As Integer
        Private _servicetypeid As Integer
        Private _km As Integer
        Private _comodity As String
        Private _comodityid As String
        Private _pickupstopname As String
        Private _atmofficer1name As String
        Private _atmofficer1id As Integer
        Private _atmofficer2id As Integer
        Private _miscType As String
        Private _miscNo As String

        Private _burialdeposittypeid As Integer
        Private _burialid As Integer
        Public ClientCodes As String
        Private _liabilityamt As Double
        Private _objDataTable As DataTable
        Public _pickupLocationCode As String
        Public _enrichmentCode1 As String
        Public _enrichmentCode2 As String
        Public _enrichmentCode3 As String
        Public _GSTStateId As Integer
        Public _ServicingBranchId As Integer
        Public _ServicingBranchGSTStateId As Integer
        Public _CustomerStateId As Integer
        Public _CustomerTypeId As Integer
        Public _UserId As Integer
        Public _Loi_name As String
        Public _Loi_path As String
        Public _SafeID As String
        Public _SafeNo As String
        Public _transferfrombranchid As Integer
        Public _transfertobranchid As Integer
        Public _saveType As String
        Public _isOTPSMSMandatory As String
        Public _isCountingVerificationMandatory As Integer
        Public _qrcodetype As String
        Public _substoptypeid As Integer
        Public _mha_nonmha As String
        Public _commoditytype As String
        Public _substoptype As String
        Public _iscompleted As Integer

        Private _liabilityamt_bgs As String
        Private _customerorderno As String
        Private _grossweightunitid As Integer
        Private _grossweightunittype As String
        Private _grossweight As String

        Private _netweightunitid As Integer
        Private _netweightunittype As String
        Private _netweight As String

        Private _commodityid As Integer
        Private _commodityname As String
        Private _subcommodityid As Integer
        Private _subcommodityname As String

        Private _declaredvalue As String
        Private _typeofQtyid As Integer
        Private _challanno As String
        Private _mbcroleid As Integer
        Private _ismbcbudelcountrequired As Integer
        Private _loosecash As String
        Private _ShopID As String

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
        'Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal billtocustomernameid As Integer, ByVal billtocustomernamename As String, ByVal countryid As Integer, ByVal countrycode As String, ByVal countryname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal stateid As Integer, ByVal statecode As String, ByVal statename As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal distencekm As Double, ByVal locationname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String)
        Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal customerid As Integer, ByVal customername As String, ByVal distencekm As Double, ByVal stopname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal landmarkname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal srvicetypeid As Integer, ByVal servicetype As String, ByVal servicesubgroupid As Integer, ByVal servicesubgroup As String, ByVal servicegroupid As Integer, ByVal servicegroup As String, ByVal lobid As Integer, ByVal lob As String, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String, ByVal routeid As Integer, ByVal routeno As Integer, ByVal stateid As Integer, ByVal statename As String, ByVal statecode As String, ByVal locationname As String, ByVal locationid As Integer, ByVal statusid As Integer, ByVal statusname As String, ByVal stopdesc As String, ByVal stoptypeid As Integer, ByVal customerunid As String, ByVal takeoverdate As String, ByVal accountno As String, ByVal hierarchycode As String, ByVal resopnsezoneid As String, ByVal networkid As String, ByVal billtocustomerid As Integer, ByVal billtocustomer As String, ByVal Atmsiteid As Integer, ByVal Atmsite As String, ByVal custsubcode As String, ByVal dealercode As String, ByVal billstopid As Integer, ByVal customerBranch As String, ByVal additionalInfo1 As String, ByVal additionalInfo2 As String, ByVal additionalInfo3 As String, ByVal additionalInfo4 As String, ByVal additionalInfo5 As String, ByVal depdivisioncode As String, ByVal cashLimit As Integer, ByVal merging As Boolean, ByVal citylimt As Boolean, ByVal clientarrangement As Integer, ByVal invoicecustomer As Integer, ByVal pLevel As Integer, ByVal depositbank As String, ByVal deposittypeid As Integer, ByVal burial_id As Integer, ByVal CustomerTypeId As Integer, ByVal filename As String, ByVal filepath As String, ByVal SafeID As String, ByVal QrCodeEnable As Boolean, ByVal SafeNo As String, ByVal isOTPSMSMandatory As String, ByVal isCountingVerificationMandatory As Integer, ByVal QRCodeType As String, ByVal MBCroleid As Integer, ByVal isMBCBundelCountRequired As Integer, ByVal substoptypeid As Integer, ByVal substoptype As String, ByVal MHA_nonMHA As String, ByVal CommodityType As String, ByVal loosecash As String, ByVal shopid As String) '' Update on 17-10-2017 --- Mrunmay
            _stopid = stopid
            _stoptypeid = stoptypeid
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _customerid = customerid
            _customername = customername
            '   _address = address
            _distencekm = distencekm
            _stopname = stopname
            _locationaddres = locationaddres
            _landmarkid = landmarkid
            '_landmarkname = landmarkname
            _locationname = locationname
            _locationid = locationid
            _cityid = cityid
            _citycode = citycode
            _cityname = cityname
            _srvicetypeid = srvicetypeid
            _servicetype = servicetype
            _servicesubgroupid = servicesubgroupid
            _servicesubgroup = servicesubgroup
            _servicegroupid = servicegroupid
            _servicegroup = servicegroup
            _lobid = lobid
            _lob = lob
            _pincode = pincode
            _phone = phone
            _mobile = mobile
            _remarks = remarks
            _routeid = routeid
            _routeno = routeno
            _stateid = stateid
            _statecode = statecode
            _statename = statename
            _locationname = locationname
            _locationid = locationid
            _statusid = statusid
            _statusname = statusname
            _stopdesc = stopdesc
            _customerunid = customerunid
            _takeoverdate = takeoverdate
            _accountno = accountno
            _hierarchycode = hierarchycode
            _responsezoneid = resopnsezoneid
            _networkid = networkid
            _billtocustomerid = billtocustomerid
            _billtocustomer = billtocustomer
            _AtmSiteId = Atmsiteid
            _ATmSiteIdName = Atmsite
            _custsubcode = custsubcode
            _dealercode = dealercode
            _billstopid = billstopid
            _customerBranch = customerBranch
            _additionalInfo1 = additionalInfo1
            _additionalInfo2 = additionalInfo2
            _additionalInfo3 = additionalInfo3
            _additionalInfo4 = additionalInfo4
            _additionalInfo5 = additionalInfo5
            _cashLimit = cashLimit
            _depdivisioncode = depdivisioncode
            _merging = merging
            _citylimit = citylimt
            _clientarrangement = clientarrangement
            _invoicecustomerid = invoicecustomer
            _pLevel = pLevel
            _depositbank = depositbank
            _burialdeposittypeid = deposittypeid
            _burialid = burial_id
            _CustomerTypeId = CustomerTypeId
            _UserId = UserId
            _Loi_name = filename
            _Loi_path = filepath
            _SafeID = SafeID
            _qrcodeenable = QrCodeEnable
            _SafeNo = SafeNo
            _isOTPSMSMandatory = isOTPSMSMandatory
            _isCountingVerificationMandatory = isCountingVerificationMandatory
            _qrcodetype = QRCodeType
            _mbcroleid = MBCroleid
            _ismbcbudelcountrequired = isMBCBundelCountRequired
            _substoptypeid = substoptypeid
            _substoptype = substoptype
            _mha_nonmha = MHA_nonMHA
            _commoditytype = CommodityType
            _loosecash = loosecash
            _ShopID = shopid
        End Sub
        Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal distencekm As Double, ByVal stopname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal landmarkname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal srvicetypeid As Integer, ByVal servicetype As String, ByVal servicesubgroupid As Integer, ByVal servicesubgroup As String, ByVal servicegroupid As Integer, ByVal servicegroup As String, ByVal lobid As Integer, ByVal lob As String, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String, ByVal routeid As Integer, ByVal routeno As Integer, ByVal stateid As Integer, ByVal statename As String, ByVal statecode As String, ByVal locationname As String, ByVal locationid As Integer, ByVal arrivaltime As String, ByVal masterruncitid As String, ByVal stopdesc As String, ByVal stoptypeid As Integer, ByVal customerunid As String, ByVal takeoverdate As String, ByVal accountno As String, ByVal hierarchycode As String, ByVal additionalInfo1 As String, ByVal additionalInfo2 As String, ByVal additionalInfo3 As String, ByVal additionalInfo4 As String, ByVal additionalInfo5 As String, ByVal cashLimit As Integer, ByVal merging As Boolean, ByVal citylimt As Boolean, ByVal clientarrangement As Integer, ByVal billtocustomer As String, ByVal substoptype As String)
            _stopid = stopid
            _stoptypeid = stoptypeid
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _distencekm = distencekm
            _stopname = stopname
            _locationaddres = locationaddres
            _landmarkid = landmarkid
            _landmarkname = landmarkname ' this is required
            _locationname = locationname 'this a location 
            _locationid = locationid
            _cityid = cityid
            _citycode = citycode
            _cityname = cityname
            _srvicetypeid = srvicetypeid
            _servicetype = servicetype
            _servicesubgroupid = servicesubgroupid
            _servicesubgroup = servicesubgroup
            _servicegroupid = servicegroupid
            _servicegroup = servicegroup
            _lobid = lobid
            _lob = lob
            _pincode = pincode
            _phone = phone
            _mobile = mobile
            _remarks = remarks
            _routeid = routeid
            _routeno = routeno
            _stateid = stateid
            _statecode = statecode
            _statename = statename
            _locationid = locationid
            _arrivaltime = Trim(arrivaltime)
            _masterruncitid = masterruncitid
            _stopdesc = stopdesc
            _customerunid = customerunid
            _takeoverdate = takeoverdate
            _accountno = _accountno
            _hierarchycode = hierarchycode
            _additionalInfo1 = additionalInfo1
            _additionalInfo2 = additionalInfo2
            _additionalInfo3 = additionalInfo3
            _additionalInfo4 = additionalInfo4
            _additionalInfo5 = additionalInfo5
            _cashLimit = cashLimit
            _merging = merging
            _citylimit = citylimt
            _clientarrangement = clientarrangement
            _billtocustomer = billtocustomer
            _substoptype = substoptype
        End Sub
        Public Sub New(ByVal dailyrunstopid As Integer, ByVal stopname As String, ByVal stopid As Integer)
            _stopid = stopid
            _dailyrunstopid = dailyrunstopid
            _stopname = stopname

        End Sub
        Public Sub New(ByVal stopid As Integer, ByVal stopname As String, ByVal branchid As Integer, ByVal customerid As Integer, ByVal statusid As Integer)
            _stopid = stopid
            _branchid = branchid
            _stopname = stopname
            _customerid = customerid
            _statusid = statusid
        End Sub
        Public Sub New(ByVal Dailyrunstopid As Integer, ByVal Km As Integer, ByVal liabilityamt As Double, ByVal Arrivaltime As String, ByVal Departuretime As String, ByVal ComodityId As Integer, ByVal Comodity As String, ByVal parcelvalue As Double, ByVal quantity As Integer, ByVal billtocustomer As String, ByVal Pieces As Integer, ByVal DomesticAWB As String, ByVal shipmenttype As String, ByVal Unitid As Integer, ByVal shipmenttypeid As Integer, ByVal unit As String, ByVal pickupstopname As String, ByVal pickupdailyrunstopid As Integer, ByVal atmofficer1name As String, ByVal miscno As String, ByVal miscType As String)
            _dailyrunstopid = Dailyrunstopid
            _km = Km
            _liabilityamt = liabilityamt
            _arrivaltime = Arrivaltime
            _departuretime = Departuretime
            _comodityid = ComodityId
            _comodity = Comodity
            _parcelval = parcelvalue
            _qty = quantity
            _billtocustomer = billtocustomer
            _pieces = Pieces
            _domesticAWB = DomesticAWB
            _shipmenttypeid = shipmenttypeid
            _shipmenttype = shipmenttype
            _unitid = Unitid
            _unit = unit
            _pickupstopname = pickupstopname
            _pickupDailyrunstopid = pickupdailyrunstopid
            _atmofficer1name = atmofficer1name
            _miscNo = miscno
            _miscType = miscType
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
        Public Property isCompleted() As Integer
            Get
                Return _iscompleted
            End Get
            Set(ByVal Value As Integer)
                _iscompleted = Value
            End Set
        End Property
        Public Property CommodityType() As String
            Get
                Return _commoditytype
            End Get
            Set(ByVal Value As String)
                _commoditytype = Value
            End Set
        End Property
        Public Property MHA_NONMHA() As String
            Get
                Return _mha_nonmha
            End Get
            Set(ByVal Value As String)
                _mha_nonmha = Value
            End Set
        End Property
        Public Property SubStopType() As String
            Get
                Return _substoptype
            End Get
            Set(ByVal Value As String)
                _substoptype = Value
            End Set
        End Property
        Public Property SubStopTypeID() As Integer
            Get
                Return _substoptypeid
            End Get
            Set(ByVal Value As Integer)
                _substoptypeid = Value
            End Set
        End Property
        Public Property MBCRoleid() As Integer
            Get
                Return _mbcroleid
            End Get
            Set(ByVal Value As Integer)
                _mbcroleid = Value
            End Set
        End Property
        Public Property isMBCBudelCountRequired() As Integer
            Get
                Return _ismbcbudelcountrequired
            End Get
            Set(ByVal Value As Integer)
                _ismbcbudelcountrequired = Value
            End Set
        End Property
        Public Property ChallanNo() As String
            Get
                Return _challanno
            End Get
            Set(ByVal Value As String)
                _challanno = Value
            End Set
        End Property

        Public Property TypeOfQtyId() As Integer
            Get
                Return _typeofQtyid
            End Get
            Set(ByVal Value As Integer)
                _typeofQtyid = Value
            End Set
        End Property

        Public Property DeclaredValue() As String
            Get
                Return _declaredvalue
            End Get
            Set(ByVal Value As String)
                _declaredvalue = Value
            End Set
        End Property

        Public Property SubCommodityID() As Integer
            Get
                Return _subcommodityid
            End Get
            Set(ByVal Value As Integer)
                _subcommodityid = Value
            End Set
        End Property

        Public Property SubCommodityName() As String
            Get
                Return _subcommodityname
            End Get
            Set(ByVal Value As String)
                _subcommodityname = Value
            End Set
        End Property

        Public Property CommodityID() As Integer
            Get
                Return _commodityid
            End Get
            Set(ByVal Value As Integer)
                _commodityid = Value
            End Set
        End Property

        Public Property CommodityName() As String
            Get
                Return _commodityname
            End Get
            Set(ByVal Value As String)
                _commodityname = Value
            End Set
        End Property

        Public Property NetWeight() As String
            Get
                Return _netweight
            End Get
            Set(ByVal Value As String)
                _netweight = Value
            End Set
        End Property
        Public Property NetWeightUnitType() As String
            Get
                Return _netweightunittype
            End Get
            Set(ByVal Value As String)
                _netweightunittype = Value
            End Set
        End Property

        Public Property NetWeightUnitID() As Integer
            Get
                Return _netweightunitid
            End Get
            Set(ByVal Value As Integer)
                _netweightunitid = Value
            End Set
        End Property

        Public Property GrossWeight() As String
            Get
                Return _grossweight
            End Get
            Set(ByVal Value As String)
                _grossweight = Value
            End Set
        End Property
        Public Property GrossWeightUnitType() As String
            Get
                Return _grossweightunittype
            End Get
            Set(ByVal Value As String)
                _grossweightunittype = Value
            End Set
        End Property

        Public Property GrossWeightUnitID() As Integer
            Get
                Return _grossweightunitid
            End Get
            Set(ByVal Value As Integer)
                _grossweightunitid = Value
            End Set
        End Property

        Public Property CustomerOrderNo() As String
            Get
                Return _customerorderno
            End Get
            Set(ByVal Value As String)
                _customerorderno = Value
            End Set
        End Property

        Public Property LiabilityAmount_BGS() As String
            Get
                Return _liabilityamt_bgs
            End Get
            Set(ByVal Value As String)
                _liabilityamt_bgs = Value
            End Set
        End Property
        Public Property SaveType() As String
            Get
                Return _saveType
            End Get
            Set(ByVal Value As String)
                _saveType = Value
            End Set
        End Property

        Public Property TransferToBranchID() As Integer
            Get
                Return _transfertobranchid
            End Get
            Set(ByVal Value As Integer)
                _transfertobranchid = Value
            End Set
        End Property

        Public Property TransferFromBranchID() As Integer
            Get
                Return _transferfrombranchid
            End Get
            Set(ByVal Value As Integer)
                _transferfrombranchid = Value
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

        Public Property objDatatable() As DataTable
            Get
                Return _objDataTable
            End Get

            Set(ByVal Value As DataTable)
                _objDataTable = Value
            End Set
        End Property

        Public Property CustomerType() As Integer
            Get
                Return _CustomerType
            End Get

            Set(ByVal Value As Integer)
                _CustomerType = Value
            End Set
        End Property

        Public Property SafeID() As String  '' ....Added on 08-03-2018 SafeID
            Get
                Return _SafeID
            End Get

            Set(ByVal Value As String)
                _SafeID = Value
            End Set
        End Property

        Public Property clientarrangement() As Integer
            Get
                Return _clientarrangement
            End Get
            Set(ByVal Value As Integer)
                _clientarrangement = Value
            End Set
        End Property

        Public Property Citylimt() As Boolean
            Get
                Return _citylimit
            End Get
            Set(ByVal Value As Boolean)
                _citylimit = Value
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

        Public Property atmofficer1name() As String
            Get
                Return _atmofficer1name
            End Get
            Set(ByVal Value As String)
                _atmofficer1name = Value
            End Set
        End Property

        Public Property PickupDailyrunstopid() As Integer
            Get
                Return _pickupDailyrunstopid
            End Get
            Set(ByVal Value As Integer)
                _pickupDailyrunstopid = Value
            End Set
        End Property

        Public Property pickupstopname() As String
            Get
                Return _pickupstopname
            End Get
            Set(ByVal Value As String)
                _pickupstopname = Value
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

        Public Property Comodity() As String
            Get
                Return _comodity
            End Get
            Set(ByVal value As String)
                _comodity = value
            End Set
        End Property

        Public Property ComodityId() As Integer
            Get
                Return _comodityid
            End Get
            Set(ByVal value As Integer)
                _comodityid = value
            End Set
        End Property

        Public Property Parcelval() As Double
            Get
                Return _parcelval
            End Get
            Set(ByVal value As Double)
                _parcelval = value
            End Set
        End Property

        Public Property Qty() As Integer
            Get
                Return _qty
            End Get
            Set(ByVal value As Integer)
                _qty = value
            End Set
        End Property

        Public Property Servicetypeid() As Integer
            Get
                Return _servicetypeid
            End Get
            Set(ByVal value As Integer)
                _servicetypeid = value
            End Set
        End Property

        Public Property Km() As Integer
            Get
                Return _km
            End Get
            Set(ByVal value As Integer)
                _km = value
            End Set
        End Property

        Public Property Departuretime() As String
            Get
                Return _departuretime
            End Get
            Set(ByVal value As String)
                _departuretime = value
            End Set
        End Property

        Public Property Departuredt() As String
            Get
                Return _departuredt
            End Get
            Set(ByVal value As String)
                _departuredt = value
            End Set
        End Property

        Public Property Arrivaldt() As String
            Get
                Return _arrivaldt
            End Get
            Set(ByVal value As String)
                _arrivaldt = value
            End Set
        End Property

        Public Property DomesticAWB() As String
            Get
                Return _domesticAWB
            End Get
            Set(ByVal value As String)
                _domesticAWB = value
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

        Public Property Unit() As String
            Get
                Return _unit
            End Get
            Set(ByVal value As String)
                _unit = value
            End Set
        End Property

        Public Property Shipmenttype() As String
            Get
                Return _shipmenttype
            End Get
            Set(ByVal value As String)
                _shipmenttype = value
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

        Public Property Dailyrunstopid() As Integer
            Get
                Return _dailyrunstopid
            End Get
            Set(ByVal value As Integer)
                _dailyrunstopid = value
            End Set
        End Property

        Public Property DepDivisionCode() As String
            Get
                Return _depdivisioncode
            End Get
            Set(ByVal value As String)
                _depdivisioncode = value
            End Set
        End Property

        Public Property NewStopName() As String
            Get
                Return _newstopname
            End Get
            Set(ByVal value As String)
                _newstopname = value
            End Set
        End Property

        Public Property AtmSiteNameId() As Integer
            Get
                Return _AtmSiteId
            End Get
            Set(ByVal value As Integer)
                _AtmSiteId = value
            End Set
        End Property

        Public Property AtmSiteName() As String
            Get
                Return _ATmSiteIdName
            End Get
            Set(ByVal value As String)
                _ATmSiteIdName = value
            End Set
        End Property

        ''' New Change End  as on 13-02-2009 for Atm Site Name
        Public Property dealercode() As String
            Get
                Return _dealercode
            End Get
            Set(ByVal value As String)
                _dealercode = value
            End Set
        End Property

        Public Property hierarchycode() As String
            Get
                Return _hierarchycode
            End Get
            Set(ByVal value As String)
                _hierarchycode = value
            End Set
        End Property

        Public Property accountno() As String
            Get
                Return _accountno
            End Get
            Set(ByVal value As String)
                _accountno = value
            End Set
        End Property

        Public Property takeoverdate() As String
            Get
                Return _takeoverdate
            End Get
            Set(ByVal value As String)
                _takeoverdate = value
            End Set
        End Property

        Public Property handoverdate() As String
            Get
                Return _handoverdate
            End Get
            Set(ByVal value As String)
                _handoverdate = value
            End Set
        End Property

        Public Property pickupdate() As String
            Get
                Return _pickupdate
            End Get
            Set(ByVal value As String)
                _pickupdate = value
            End Set
        End Property

        Public Property customerunid() As String
            Get
                Return _customerunid
            End Get
            Set(ByVal value As String)
                _customerunid = value
            End Set
        End Property

        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal Value As String)
                _stopdesc = Value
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

        Public Property Arrivaltime() As String
            Get
                Return _arrivaltime
            End Get
            Set(ByVal Value As String)
                _arrivaltime = Value
            End Set
        End Property

        Public Property Masterruncitid() As String
            Get
                Return _masterruncitid
            End Get
            Set(ByVal Value As String)
                _masterruncitid = Value
            End Set
        End Property

        Public Property stoptypeid() As Integer
            Get
                Return _stoptypeid

            End Get
            Set(ByVal Value As Integer)
                _stoptypeid = Value
            End Set
        End Property

        Public Property billstopid() As Integer
            Get
                Return _billstopid

            End Get
            Set(ByVal Value As Integer)
                _billstopid = Value
            End Set
        End Property

        Public Property statusid() As Integer
            Get
                Return _statusid

            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property

        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid

            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property

        Public Property invoicecustomerid() As Integer
            Get
                Return _invoicecustomerid

            End Get
            Set(ByVal Value As Integer)
                _invoicecustomerid = Value
            End Set
        End Property

        Public Property routeid() As Integer
            Get
                Return _routeid

            End Get
            Set(ByVal Value As Integer)
                _routeid = Value
            End Set
        End Property

        Public Property routeno() As Integer
            Get
                Return _routeno

            End Get
            Set(ByVal Value As Integer)
                _routeno = Value
            End Set
        End Property

        Public Property stopname() As String
            Get
                Return _stopname
            End Get
            Set(ByVal Value As String)
                _stopname = Value
            End Set
        End Property

        Public Property billtocustomer() As String
            Get
                Return _billtocustomer

            End Get
            Set(ByVal Value As String)
                _billtocustomer = Value
            End Set
        End Property

        Public Property landmarkname() As String
            Get
                Return _landmarkname

            End Get
            Set(ByVal Value As String)
                _landmarkname = Value
            End Set
        End Property

        Public Property locationid() As Integer
            Get
                Return _locationid

            End Get
            Set(ByVal Value As Integer)
                _locationid = Value
            End Set
        End Property

        Public Property servicegroup() As String
            Get
                Return _servicegroup

            End Get
            Set(ByVal Value As String)
                _servicegroup = Value
            End Set
        End Property

        Public Property lobid() As Integer
            Get
                Return _lobid

            End Get
            Set(ByVal Value As Integer)
                _lobid = Value
            End Set
        End Property

        Public Property servicetype() As String
            Get
                Return _servicetype

            End Get
            Set(ByVal Value As String)
                _servicetype = Value
            End Set
        End Property

        Public Property lob() As String
            Get
                Return _lob

            End Get
            Set(ByVal Value As String)
                _lob = Value
            End Set
        End Property

        Public Property servicesubgroup() As String
            Get
                Return _servicesubgroup

            End Get
            Set(ByVal Value As String)
                _servicesubgroup = Value
            End Set
        End Property

        Public Property srvicetypeid() As Integer
            Get
                Return _srvicetypeid

            End Get
            Set(ByVal Value As Integer)
                _srvicetypeid = Value
            End Set
        End Property

        Public Property servicesubgroupid() As Integer
            Get
                Return _servicesubgroupid

            End Get
            Set(ByVal Value As Integer)
                _servicesubgroupid = Value
            End Set
        End Property

        Public Property servicegroupid() As Integer
            Get
                Return _servicegroupid

            End Get
            Set(ByVal Value As Integer)
                _servicegroupid = Value
            End Set
        End Property

        Public Property customerid() As Integer
            Get
                Return _customerid

            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property

        Public Property stopid() As Integer
            Get
                Return _stopid
            End Get
            Set(ByVal Value As Integer)
                _stopid = Value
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

        Public Property branchcode() As String
            Get
                Return _branchcode

            End Get
            Set(ByVal Value As String)
                _branchcode = Value
            End Set
        End Property

        Public Property distencekm() As Double
            Get
                Return _distencekm
            End Get
            Set(ByVal Value As Double)
                _distencekm = Value
            End Set
        End Property

        Public Property branchname() As String
            Get
                Return _branchname

            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
            End Set
        End Property

        Public Property address() As String
            Get
                Return _address

            End Get
            Set(ByVal Value As String)
                _address = Value
            End Set
        End Property

        Public Property countryid() As Integer
            Get
                Return _countryid
            End Get
            Set(ByVal Value As Integer)
                _countryid = Value
            End Set
        End Property

        Public Property locationname() As String
            Get
                Return _locationname
            End Get
            Set(ByVal Value As String)
                _locationname = Value
            End Set
        End Property

        Public Property locationaddres() As String
            Get
                Return _locationaddres
            End Get
            Set(ByVal Value As String)
                _locationaddres = Value
            End Set
        End Property

        Public Property landmarkid() As String
            Get
                Return _landmarkid
            End Get
            Set(ByVal Value As String)
                _landmarkid = Value
            End Set
        End Property

        Public Property countrycode() As String
            Get
                Return _countrycode

            End Get
            Set(ByVal Value As String)
                _countrycode = Value
            End Set
        End Property

        Public Property countryname() As String
            Get
                Return _countryname

            End Get
            Set(ByVal Value As String)
                _countryname = Value
            End Set
        End Property

        Public Property zoneid() As Integer
            Get
                Return _zoneid
            End Get
            Set(ByVal Value As Integer)
                _zoneid = Value
            End Set
        End Property

        Public Property zonename() As String
            Get
                Return _zonename

            End Get
            Set(ByVal Value As String)
                _zonename = Value
            End Set
        End Property

        Public Property stateid() As Integer
            Get
                Return _stateid

            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property

        Public Property statecode() As String
            Get
                Return _statecode
            End Get
            Set(ByVal Value As String)
                _statecode = Value
            End Set
        End Property

        Public Property statename() As String
            Get
                Return _statename

            End Get
            Set(ByVal Value As String)
                _statename = Value
            End Set
        End Property

        Public Property cityid() As Integer
            Get
                Return _cityid

            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property

        Public Property citycode() As String
            Get
                Return _citycode
            End Get
            Set(ByVal Value As String)
                _citycode = Value
            End Set
        End Property

        Public Property cityname() As String
            Get
                Return _cityname

            End Get
            Set(ByVal Value As String)
                _cityname = Value
            End Set
        End Property

        Public Property pincode() As String
            Get
                Return _pincode

            End Get
            Set(ByVal Value As String)
                _pincode = Value
            End Set
        End Property

        Public Property phone() As String
            Get
                Return _phone
            End Get
            Set(ByVal Value As String)
                _phone = Value
            End Set
        End Property

        Public Property mobile() As String
            Get
                Return _mobile
            End Get
            Set(ByVal Value As String)
                _mobile = Value
            End Set
        End Property

        Public Property faxno() As String
            Get
                Return _faxno

            End Get
            Set(ByVal Value As String)
                _faxno = Value
            End Set
        End Property

        Public Property emailid() As String
            Get
                Return _emailid
            End Get
            Set(ByVal Value As String)
                _emailid = Value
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

        Public Property responsezoneid() As String
            Get
                Return _responsezoneid
            End Get
            Set(ByVal Value As String)
                _responsezoneid = Value
            End Set
        End Property

        Public Property networkid() As String
            Get
                Return _networkid
            End Get
            Set(ByVal Value As String)
                _networkid = Value
            End Set
        End Property

        Public Property CustSubCode() As String
            Get
                Return _custsubcode
            End Get
            Set(ByVal Value As String)
                _custsubcode = Value
            End Set
        End Property

        Public Property customerBranch() As String
            Get
                Return _customerBranch
            End Get
            Set(ByVal value As String)
                _customerBranch = value
            End Set
        End Property

        Public Property additionalInfo1() As String
            Get
                Return _additionalInfo1
            End Get
            Set(ByVal Value As String)
                _additionalInfo1 = Value
            End Set
        End Property

        Public Property additionalInfo2() As String
            Get
                Return _additionalInfo2
            End Get
            Set(ByVal Value As String)
                _additionalInfo2 = Value
            End Set
        End Property

        Public Property additionalInfo3() As String
            Get
                Return _additionalInfo3
            End Get
            Set(ByVal Value As String)
                _additionalInfo3 = Value
            End Set
        End Property

        Public Property additionalInfo4() As String
            Get
                Return _additionalInfo4
            End Get
            Set(ByVal Value As String)
                _additionalInfo4 = Value
            End Set
        End Property

        Public Property additionalInfo5() As String
            Get
                Return _additionalInfo5
            End Get
            Set(ByVal Value As String)
                _additionalInfo5 = Value
            End Set
        End Property

        Public Property cashLimit() As Integer
            Get
                Return _cashLimit
            End Get
            Set(ByVal Value As Integer)
                _cashLimit = Value
            End Set
        End Property

        Public Property Merging() As Boolean
            Get
                Return _merging
            End Get
            Set(ByVal Value As Boolean)
                _merging = Value
            End Set
        End Property

        Public Property miscNo() As String
            Get
                Return _miscNo
            End Get
            Set(ByVal Value As String)
                _miscNo = Value
            End Set
        End Property

        Public Property miscType() As String
            Get
                Return _miscType
            End Get
            Set(ByVal Value As String)
                _miscType = Value
            End Set
        End Property

        Public Property pLevel() As Integer
            Get
                Return _pLevel
            End Get
            Set(ByVal Value As Integer)
                _pLevel = Value
            End Set
        End Property

        Public Property DepositBank() As String
            Get
                Return _depositbank
            End Get
            Set(ByVal Value As String)
                _depositbank = Value
            End Set
        End Property
        '-------06112015 added date

        Public Property Burialdeposittypeid() As Integer
            Get
                Return _burialdeposittypeid
            End Get
            Set(ByVal value As Integer)
                _burialdeposittypeid = value
            End Set
        End Property

        '---------end 06112015
        Public Property BurialID() As Integer
            Get
                Return _burialid
            End Get
            Set(ByVal Value As Integer)
                _burialid = Value
            End Set
        End Property

        Public Property PickupLocationCode() As String
            Get
                Return _pickupLocationCode
            End Get
            Set(ByVal Value As String)
                _pickupLocationCode = Value
            End Set
        End Property


        Public Property EnrichmentCode1() As String
            Get
                Return _enrichmentCode1
            End Get
            Set(ByVal Value As String)
                _enrichmentCode1 = Value
            End Set
        End Property

        Public Property EnrichmentCode2() As String
            Get
                Return _enrichmentCode2
            End Get
            Set(ByVal Value As String)
                _enrichmentCode2 = Value
            End Set
        End Property

        Public Property EnrichmentCode3() As String
            Get
                Return _enrichmentCode3
            End Get
            Set(ByVal Value As String)
                _enrichmentCode3 = Value
            End Set
        End Property

        Public Property GSTStateid() As Integer
            Get
                Return _GSTStateId

            End Get
            Set(ByVal Value As Integer)
                _GSTStateId = Value
            End Set
        End Property

        Public Property CustomerStateId() As Integer
            Get
                Return _CustomerStateId

            End Get
            Set(ByVal Value As Integer)
                _CustomerStateId = Value
            End Set
        End Property

        Public Property ServicingBranchId() As Integer
            Get
                Return _ServicingBranchId

            End Get
            Set(ByVal Value As Integer)
                _ServicingBranchId = Value
            End Set
        End Property

        Public Property ServicingBranchGSTStateId() As Integer
            Get
                Return _ServicingBranchGSTStateId

            End Get
            Set(ByVal Value As Integer)
                _ServicingBranchGSTStateId = Value
            End Set
        End Property

        Public Property CustomerTypeId() As Integer
            Get
                Return _CustomerTypeId

            End Get
            Set(ByVal Value As Integer)
                _CustomerTypeId = Value
            End Set
        End Property

        Public Property UserId() As Integer
            Get
                Return _UserId

            End Get
            Set(ByVal Value As Integer)
                _UserId = Value
            End Set
        End Property

        Public Property Loi_name() As String
            Get
                Return _Loi_name

            End Get
            Set(ByVal Value As String)
                _Loi_name = Value
            End Set
        End Property

        Public Property Loi_path() As String
            Get
                Return _Loi_path

            End Get
            Set(ByVal Value As String)
                _Loi_path = Value
            End Set
        End Property

        Public Property QrCodeEnable() As Boolean
            Get
                Return _qrcodeenable
            End Get
            Set(ByVal Value As Boolean)
                _qrcodeenable = Value
            End Set
        End Property

        Public Property SafeNo() As String
            Get
                Return _SafeNo
            End Get

            Set(ByVal Value As String)
                _SafeNo = Value
            End Set
        End Property

        Public Property isOTPSMSMandatory() As String
            Get
                Return _isOTPSMSMandatory
            End Get

            Set(ByVal Value As String)
                _isOTPSMSMandatory = Value

            End Set
        End Property

        Public Property isCountingVerificationMandatory() As Integer
            Get
                Return _isCountingVerificationMandatory
            End Get

            Set(ByVal Value As Integer)
                _isCountingVerificationMandatory = Value
            End Set
        End Property

        Public Property QRCodeType() As String
            Get
                Return _qrcodetype
            End Get

            Set(ByVal Value As String)
                _qrcodetype = Value
            End Set
        End Property
        Public Property loosecash() As String
            Get
                Return _loosecash

            End Get
            Set(ByVal Value As String)
                _loosecash = Value
            End Set
        End Property

        Public Property ShopID() As String
            Get
                Return _ShopID

            End Get
            Set(ByVal Value As String)
                _ShopID = Value
            End Set
        End Property

#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetCitLocation(ByVal isPopulated As Boolean) As StopsCollection
            Dim SqlQuery As String = "select stoptypeid,t1.stopid,branchid,isnull(branchcode,0) branchcode ,branchname,customerid,customername,distencekm,t1.stopname,locationaddres,landmarkid,landmarkname,cityid,citycode,cityname,srvicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,lobid,lob,pincode,phone,mobile,remarks,routeid,routeno,stateid,statename,statecode,locationname,locationid,statusid,statusname,stopdesc,customerunid,takeoverdate,accountno,hierarchycode,responsezoneid,networkid,billtocustomerid,billtocustomer,atmsiteid,atmsite,custsubcode,dealercode,billstopid,customerBranch,ISNULL(additionalInfo1,'') additionalInfo1,ISNULL(additionalInfo2,'')additionalInfo2,ISNULL(additionalInfo3,'')additionalInfo3,ISNULL(additionalInfo4,'')additionalInfo4,ISNULL(additionalInfo5,'')additionalInfo5 ,depdivisioncode,ISNULL(CashLimit,0)Cashlimit,ISNULL(Merging,0)Merging,ISNULL(citylimit,0)citylimit,ISNULL(clientarrangement,0)clientarrangement,ISNULL(invoicecustomerid,0)invoicecustomerid,ISNULL(pLevel,0)pLevel,ISNULL(DepositBank,0) DepositBank,isnull(deposittypeid,3) deposittypeid,burial_id,customertypeid,isnull(t2.[File_Name],'') as filename ,isnull(t2.[File_Path],'') as filepath,isnull(t1.SafeID,'') SafeID,isnull(t1.isqrcodeenabled,0) isqrcodeenabled,isnull(t1.SafeNo,'') SafeNo,isOTPSMSMandatory,isCountingVerificationMandatory,qrcodetype,MBCroleid,isMBCBudelCountRequired,substoptypeid,substoptype,MHA_nonMHA,commoditytype,loosecash,shopid  from V_Stop t1 left join T_Stop_Document t2 on t2.Stopid=t1.stopid and t2.isdeleted=0" & WhereClause & OrderBy
            Return FillCitLocation(GetDataReader(SqlQuery), isPopulated)
        End Function
        '16082016
        Public Function GETCITSTOP(ByVal branchid As String, ByVal biltocust As String, ByVal custid As String) As DataTable

            Dim sqlparam(3) As SqlParameter
            sqlparam(0) = New SqlParameter("@branchid", branchid)
            sqlparam(1) = New SqlParameter("@billtocustomerid", biltocust)
            sqlparam(2) = New SqlParameter("@customerid", custid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GETCITSTOP", sqlparam).Tables(0)
        End Function

        Public Function CheckEmailExistence(ByVal emailid As String) As String

            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@emailid", emailid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckEmailExistence", sqlparam)

        End Function
        Public Function CheckMobileNumberExistence(ByVal mobilenumber As String) As String

            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@mobilenumber", mobilenumber)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckMobileNumberExistence", sqlparam)

        End Function

        Public Function GetCustomer_Email_Details(ByVal stopid As String, ByVal billtocustomerid As String) As DataTable
            Dim sqlparam(3) As SqlParameter
            sqlparam(0) = New SqlParameter("@stopid", stopid)
            sqlparam(1) = New SqlParameter("@billtocustomerid", billtocustomerid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetCustomer_Email_Details", sqlparam).Tables(0)
        End Function
        Public Function GetCustomer_Mobile_Details(ByVal stopid As String, ByVal billtocustomerid As String) As DataTable
            Dim sqlparam(3) As SqlParameter
            sqlparam(0) = New SqlParameter("@stopid", stopid)
            sqlparam(1) = New SqlParameter("@billtocustomerid", billtocustomerid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetCustomer_Mobile_Details", sqlparam).Tables(0)
        End Function

        Public Function Save_mobile_Email_Details(ByVal stopid As String, ByVal addedby As String, ByVal CustEmaildet As DataTable, ByVal CustMob_Det As DataTable) As String
            Dim sqlparam(4) As SqlParameter
            sqlparam(0) = New SqlParameter("@stopid", stopid)
            sqlparam(1) = New SqlParameter("@addedby", addedby)
            sqlparam(2) = New SqlParameter("@udt_CustomerEmailDetail", CustEmaildet)
            sqlparam(3) = New SqlParameter("@udt_CustomerMobileDetail", CustMob_Det)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_SaveCustomer_Mobile_Email_Details", sqlparam)
        End Function
        Public Function UPDATECUSTOMEER_MOBILE_EMAIL_DETAILS(ByVal stopid As String, ByVal addedby As String, ByVal CustEmaildet As DataTable, ByVal CustMob_Det As DataTable) As String
            Dim sqlparam(4) As SqlParameter
            sqlparam(0) = New SqlParameter("@stopid", stopid)
            sqlparam(1) = New SqlParameter("@addedby", addedby)
            sqlparam(2) = New SqlParameter("@udt_CustomerEmailDetail", CustEmaildet)
            sqlparam(3) = New SqlParameter("@udt_CustomerMobileDetail", CustMob_Det)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UPDATEcUSTOMEER_MOBILE_EMAIL_DETAILS", sqlparam)
        End Function

        Public Function Getroutestop() As DataSet

            Dim sqlParams(1) As SqlParameter

            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@stopid", stopid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Getroutedays", sqlParams)

        End Function

        Public Function Getroutemon(ByVal branchid As Integer, ByVal stopid As Integer, ByVal dayno As Integer, ByVal routeid As Integer) As DataSet

            Dim sqlParams(3) As SqlParameter

            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@stopid", stopid)
            sqlParams(2) = New SqlParameter("@dayno", dayno)
            sqlParams(3) = New SqlParameter("@routeid", routeid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Getrouteupdatemon", sqlParams)

        End Function




        Public Function GetMobileDetails_BillingCustomerwise(ByVal billtocustomerid As String, ByVal stopid As String) As DataTable
            Dim sqlparam(2) As SqlParameter
            sqlparam(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlparam(1) = New SqlParameter("@stopid", stopid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_GetMobileDetails_BillingCustomerwise", sqlparam).Tables(0)
        End Function
        Public Function GetEmailDetails_BillingCustomerwise(ByVal billtocustomerid As String, ByVal stopid As String) As DataTable
            Dim sqlparam(2) As SqlParameter
            sqlparam(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlparam(1) = New SqlParameter("@stopid", stopid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_GetEmailDetails_BillingCustomerwise", sqlparam).Tables(0)

        End Function
        ' end 16082016
        Public Function GetStops() As DataSet
            Dim sqlQuery As String = "select * from  T_Stop " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sqlQuery)
        End Function
        Public Function GetStops(ByVal isPopulated As Boolean) As StopsCollection
            Dim sqlQuery As String = "select stoptypeid, stopid,branchid,branchcode,branchname,distencekm,stopname,locationaddres,landmarkid,landmarkname,cityid,citycode,cityname,srvicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,lobid,lob,pincode,phone,mobile,remarks,routeid,routeno,stateid,statename,statecode,locationname,locationid, ' ' as arrivaltime, ' ' as masterruncitid,customerid,stopdesc,customerunid,takeoverdate,accountno,hierarchycode,ISNULL(additionalInfo1,'') additionalInfo1,ISNULL(additionalInfo2,'')additionalInfo2,ISNULL(additionalInfo3,'')additionalInfo3,ISNULL(additionalInfo4,'')additionalInfo4,ISNULL(additionalInfo5,'')additionalInfo5,ISNULL(CashLimit,'')Cashlimit ,ISNULL(Merging,0)Merging,ISNULL(citylimit,0)citylimit,ISNULL(clientarrangement,0)clientarrangement,billtocustomer,substoptype from V_Stop " & WhereClause & OrderBy
            Return FillstopLocation(GetDataReader(sqlQuery), isPopulated)
        End Function
        Public Function GetStopsDCV(ByVal isPopulated As Boolean) As StopsCollection
            Dim sqlQuery As String = "select stoptypeid, stopid,branchid,branchcode,branchname,distencekm,stopname,locationaddres,landmarkid,landmarkname,cityid,citycode,cityname,srvicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,lobid,lob,pincode,phone,mobile,remarks,routeid,routeno,stateid,statename,statecode,locationname,locationid, ' ' as arrivaltime, ' ' as masterruncitid,customerid,stopdesc,customerunid,takeoverdate,accountno,hierarchycode,ISNULL(additionalInfo1,'') additionalInfo1,ISNULL(additionalInfo2,'')additionalInfo2,ISNULL(additionalInfo3,'')additionalInfo3,ISNULL(additionalInfo4,'')additionalInfo4,ISNULL(additionalInfo5,'')additionalInfo5,ISNULL(CashLimit,'')Cashlimit ,ISNULL(Merging,0)Merging,ISNULL(citylimit,0)citylimit,ISNULL(clientarrangement,0)clientarrangement,billtocustomer,substoptype from V_StopDCV " & WhereClause & OrderBy
            Return FillstopLocation(GetDataReader(sqlQuery), isPopulated)
        End Function
        ' Added by Wasim for disabled service type dropdown
        Public Function GetStopsServiceID() As DataSet
            Dim sqlQueryservice As String = "select  TST.stopid,TA.activityid,activitycode from T_activity TA inner join T_ServiceType TS on TA.activityid = TS.activityid inner join t_stop TST on TS.servicetypeid = TST.srvicetypeid " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sqlQueryservice)
        End Function
        Public Function GetIACStops(ByVal rundate As String, ByVal billtocustomer As String, ByVal dailyrunstopid As Integer) As DataSet

            Dim sqlParams(3) As SqlParameter
            ' Dim RetValue As StopsCollection
            sqlParams(0) = New SqlParameter("@rundate", rundate)
            sqlParams(1) = New SqlParameter("@billtocustomer", billtocustomer)
            sqlParams(2) = New SqlParameter("@dailyrunstopid", dailyrunstopid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetIACPickup", sqlParams)
            sqlParams = Nothing
            'Return RetValue
        End Function
        Public Function GetAdhocRequestedStops(DT As DataTable) As DataSet

            Dim sqlParams(1) As SqlParameter
            ' Dim RetValue As StopsCollection
            sqlParams(0) = New SqlParameter("@udtRequestedStop_Adhoc", DT)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspGetRequestedStopsDetail_ADHOC", sqlParams)
            sqlParams = Nothing
            'Return RetValue
        End Function

        Public Function InsertAdhocStopInRoute(DT As DataTable) As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@addedby", AddedBy)
            sqlParams(2) = New SqlParameter("@udtInsertAdhocStopInRoute_Adhoc", DT)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspInsertAdhocStopsInRoute_ADHOC", sqlParams)
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function GetIACStopDtl() As StopsCollection
            Dim SqlQuery As String = "select dailyrunstopid, km,arrivaltime,departuretime,comodityid,comodity,parcelvalue,quantity,billtocustomer,isnull(pieces,0)pieces,isnull(DomesticAWB,'0')DomesticAWB,isnull(shipmenttype,'')shipmenttype,isnull(unitid,0)unitid,isnull(shipmenttypeid,0)shipmenttypeid,isnull(unit,'')unit,isnull(pickupstopname,'')pickupstopname,isnull(pickupdailyrunstopid,0)pickupdailyrunstopid,isnull(atmofficer1name,'')atmofficer1name,miscno,miscType,liabilityamt from V_RoutesheetStop " & WhereClause & OrderBy
            Return FillIACStops(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetStopsWithdate(ByVal isPopulated As Boolean) As StopsCollection
            Dim sqlQuery As String = "select stopid,branchid,stopname,customerid,statusid from V_StopTP " & WhereClause & OrderBy
            Return FillStopWithDate(GetDataReader(sqlQuery), isPopulated)
        End Function
        Public Function CheckHOdate() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopid", stopid)
            sqlParams(1) = New SqlParameter("@handoverdate", handoverdate)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckHODate", sqlParams)
            sqlParams = Nothing
            Return RetValue
        End Function 'Sav
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function FillCitLocation(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopsCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Stops(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, False, False, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Stops(DataReader("stopid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("customerid"), DataReader("customername"), DataReader("distencekm"), DataReader("stopname"), DataReader("locationaddres"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("srvicetypeid"), DataReader("servicetype"), DataReader("servicesubgroupid"), DataReader("servicesubgroup"), DataReader("servicegroupid"), DataReader("servicegroup"), DataReader("lobid"), DataReader("lob"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("remarks"), DataReader("routeid"), DataReader("routeno"), DataReader("stateid"), DataReader("statename"), DataReader("statecode"), DataReader("locationname"), DataReader("locationid"), DataReader("statusid"), DataReader("statusname"), DataReader("stopdesc"), DataReader("stoptypeid"), DataReader("customerunid"), DataReader("takeoverdate"), DataReader("accountno"), DataReader("hierarchycode"), DataReader("responsezoneid"), DataReader("networkid"), DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("atmsiteid"), DataReader("atmsite"), DataReader("custsubcode"), DataReader("dealercode"), DataReader("billstopid"), DataReader("customerBranch"), DataReader("additionalInfo1"), DataReader("additionalInfo2"), DataReader("additionalInfo3"), DataReader("additionalInfo4"), DataReader("additionalInfo5"), DataReader("depdivisioncode"), DataReader("CashLimit"), DataReader("Merging"), DataReader("citylimit"), DataReader("clientarrangement"), DataReader("invoicecustomerid"), DataReader("pLevel"), DataReader("DepositBank"), DataReader("deposittypeid"), DataReader("burial_id"), DataReader("customertypeid"), DataReader("filename"), DataReader("filepath"), DataReader("SafeID"), DataReader("isqrcodeenabled"), DataReader("SafeNo"), DataReader("isOTPSMSMandatory"), DataReader("isCountingVerificationMandatory"), DataReader("QRCodeType"), DataReader("MBCroleid"), DataReader("isMBCBudelCountRequired"), DataReader("substoptypeid"), DataReader("substoptype"), DataReader("MHA_nonMHA"), DataReader("commoditytype"), DataReader("loosecash"), DataReader("shopid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork


        Private Function FillIACStops(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopsCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Stops(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Stops(DataReader("dailyrunstopid"), DataReader("km"), DataReader("liabilityamt"), DataReader("arrivaltime"), DataReader("departuretime"), DataReader("comodityid"), DataReader("comodity"), DataReader("parcelvalue"), DataReader("quantity"), DataReader("billtocustomer"), DataReader("pieces"), DataReader("DomesticAWB"), DataReader("shipmenttype"), DataReader("unitid"), DataReader("shipmenttypeid"), DataReader("unit"), DataReader("pickupstopname"), DataReader("pickupdailyrunstopid"), DataReader("atmofficer1name"), DataReader("miscno"), DataReader("misctype")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork
        '**********MANISH**********************************
        Private Function FillstopLocation(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopsCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Stops(Nothing, Nothing, "--Select--", Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, False, False, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Stops(DataReader("stopid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("distencekm"), DataReader("stopname"), DataReader("locationaddres"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("srvicetypeid"), DataReader("servicetype"), DataReader("servicesubgroupid"), DataReader("servicesubgroup"), DataReader("servicegroupid"), DataReader("servicegroup"), DataReader("lobid"), DataReader("lob"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("remarks"), DataReader("routeid"), DataReader("routeno"), DataReader("stateid"), DataReader("statename"), DataReader("statecode"), DataReader("locationname"), DataReader("locationid"), DataReader("arrivaltime"), DataReader("masterruncitid"), DataReader("stopdesc"), DataReader("stoptypeid"), DataReader("customerunid"), DataReader("takeoverdate"), DataReader("accountno"), DataReader("hierarchycode"), DataReader("additionalInfo1"), DataReader("additionalInfo2"), DataReader("additionalInfo3"), DataReader("additionalInfo4"), DataReader("additionalInfo5"), DataReader("cashLimit"), DataReader("Merging"), DataReader("citylimit"), DataReader("clientarrangement"), DataReader("billtocustomer"), DataReader("substoptype")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork 
        Private Function FillStopWithDate(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopsCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Stops(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Stops(DataReader("stopid"), DataReader("stopname"), DataReader("branchid"), DataReader("customerid"), DataReader("statusid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork 






        Public Function SaveBGSJOB() As Integer
            Dim sqlParams(24) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@distencekm", Km)
            sqlParams(1) = New SqlParameter("@customerorderno", CustomerOrderNo)
            sqlParams(2) = New SqlParameter("@Dailyrunstopid", Dailyrunstopid)
            sqlParams(3) = New SqlParameter("@Arrivaltime", Arrivaltime)
            sqlParams(4) = New SqlParameter("@Departuretime", Departuretime)
            sqlParams(5) = New SqlParameter("@grossweightunitid", GrossWeightUnitID)
            sqlParams(6) = New SqlParameter("@grossweightunittype", GrossWeightUnitType)
            sqlParams(7) = New SqlParameter("@grossweight", GrossWeight)
            sqlParams(8) = New SqlParameter("@netweightunitid", NetWeightUnitID)
            sqlParams(9) = New SqlParameter("@netweightunittype", NetWeightUnitType)
            sqlParams(10) = New SqlParameter("@netweight", NetWeight)
            sqlParams(11) = New SqlParameter("@Comodityid", CommodityID)
            sqlParams(12) = New SqlParameter("@commodityname", CommodityName)
            sqlParams(13) = New SqlParameter("@subcommodityid", SubCommodityID)
            sqlParams(14) = New SqlParameter("@subcommodityname", SubCommodityName)

            sqlParams(15) = New SqlParameter("@declaredvalue", DeclaredValue)
            sqlParams(16) = New SqlParameter("@Qty", Qty)
            sqlParams(17) = New SqlParameter("@typeofQtyid", TypeOfQtyId)
            sqlParams(18) = New SqlParameter("@Servicetypeid", Servicetypeid)
            sqlParams(19) = New SqlParameter("@AddedBy", AddedBy)
            sqlParams(20) = New SqlParameter("@dailyrunid", dailyrunid)

            sqlParams(21) = New SqlParameter("@challanno", ChallanNo)
            sqlParams(22) = New SqlParameter("@LiabilityAmt", LiabilityAmount)

            sqlParams(23) = New SqlParameter("@RetValue", SqlDbType.VarChar, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BGS_InsertBGSJobEntryFromRoute", sqlParams)
            RetValue = sqlParams(23).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function SaveIACStops() As Integer
            Dim sqlParams(18) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@distencekm", Km)
            sqlParams(1) = New SqlParameter("@DomesticAWB", DomesticAWB)
            sqlParams(2) = New SqlParameter("@Dailyrunstopid", Dailyrunstopid)
            sqlParams(3) = New SqlParameter("@Arrivaltime", Arrivaltime)
            sqlParams(4) = New SqlParameter("@Departuretime", Departuretime)
            sqlParams(5) = New SqlParameter("@Unitid", Unitid)
            sqlParams(6) = New SqlParameter("@Pieces", Pieces)
            sqlParams(7) = New SqlParameter("@Comodityid", ComodityId)
            sqlParams(8) = New SqlParameter("@Parcelval", Parcelval)
            sqlParams(9) = New SqlParameter("@Qty", Qty)
            sqlParams(10) = New SqlParameter("@Servicetypeid", Servicetypeid)
            sqlParams(11) = New SqlParameter("@Shipmenttypeid", Shipmenttypeid)
            sqlParams(12) = New SqlParameter("@AddedBy", AddedBy)
            sqlParams(13) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(14) = New SqlParameter("@PickupDailyrunstopid", PickupDailyrunstopid)
            sqlParams(15) = New SqlParameter("@miscType", miscType)
            sqlParams(16) = New SqlParameter("@MiscNo", miscNo)
            sqlParams(17) = New SqlParameter("@LiabilityAmt", LiabilityAmount)
            sqlParams(18) = New SqlParameter("@RetValue", SqlDbType.VarChar, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertIACStops", sqlParams)
            RetValue = sqlParams(18).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function UpdateIACStops() As Integer
            Dim sqlParams(18) As SqlParameter
            Dim RetValue As Integer
            'sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(0) = New SqlParameter("@distencekm", Km)
            sqlParams(1) = New SqlParameter("@DomesticAWB", DomesticAWB)
            sqlParams(2) = New SqlParameter("@Dailyrunstopid", Dailyrunstopid)
            'sqlParams(4) = New SqlParameter("@stopname", stopname)
            sqlParams(3) = New SqlParameter("@Arrivaltime", Arrivaltime)
            sqlParams(4) = New SqlParameter("@Departuretime", Departuretime)
            'sqlParams(5) = New SqlParameter("@Arrivaldt", Arrivaldt)
            'sqlParams(6) = New SqlParameter("@Departuredt", Departuredt)
            sqlParams(5) = New SqlParameter("@Unitid", Unitid)
            sqlParams(6) = New SqlParameter("@Pieces", Pieces)
            sqlParams(7) = New SqlParameter("@Comodityid", ComodityId)
            sqlParams(8) = New SqlParameter("@Parcelval", Parcelval)
            sqlParams(9) = New SqlParameter("@Qty", Qty)
            sqlParams(10) = New SqlParameter("@Servicetypeid", Servicetypeid)
            sqlParams(11) = New SqlParameter("@Shipmenttypeid", Shipmenttypeid)
            sqlParams(12) = New SqlParameter("@AddedBy", AddedBy)
            sqlParams(13) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(14) = New SqlParameter("@PickupDailyrunstopid", PickupDailyrunstopid)
            sqlParams(15) = New SqlParameter("@miscType", miscType)
            sqlParams(16) = New SqlParameter("@MiscNo", miscNo)
            sqlParams(17) = New SqlParameter("@LiabilityAmt", LiabilityAmount)
            sqlParams(18) = New SqlParameter("@RetValue", SqlDbType.VarChar, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateIACStops", sqlParams)
            RetValue = sqlParams(18).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Save() As Integer
            Dim sqlParams(70) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(2) = New SqlParameter("@customerid", customerid)
            sqlParams(3) = New SqlParameter("@distencekm", distencekm)
            'sqlParams(4) = New SqlParameter("@stopname", stopname)
            sqlParams(4) = New SqlParameter("@stopdesc", stopdesc)
            sqlParams(5) = New SqlParameter("@locationaddres", locationaddres)
            sqlParams(6) = New SqlParameter("@landmarkid", landmarkid)
            sqlParams(7) = New SqlParameter("@cityid", cityid)
            sqlParams(8) = New SqlParameter("@srvicetypeid", srvicetypeid)
            sqlParams(9) = New SqlParameter("@pincode", pincode)
            sqlParams(10) = New SqlParameter("@phone", phone)
            sqlParams(11) = New SqlParameter("@mobile", mobile)
            sqlParams(12) = New SqlParameter("@remarks", remarks)
            sqlParams(13) = New SqlParameter("@addedby", AddedBy)
            sqlParams(14) = New SqlParameter("@routeid", routeid)
            sqlParams(15) = New SqlParameter("@statusid", statusid)
            sqlParams(16) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlParams(17) = New SqlParameter("@customerunid", customerunid)
            sqlParams(18) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlParams(19) = New SqlParameter("@accountno", accountno)
            sqlParams(20) = New SqlParameter("@hierarchycode", hierarchycode)
            sqlParams(21) = New SqlParameter("@responsezoneid", responsezoneid)
            sqlParams(22) = New SqlParameter("@networkid", networkid)
            sqlParams(23) = New SqlParameter("@Atmsiteid", AtmSiteNameId)
            sqlParams(24) = New SqlParameter("@CustSubCode", CustSubCode)
            sqlParams(25) = New SqlParameter("@dealercode", dealercode)
            sqlParams(26) = New SqlParameter("@billingstopid", billstopid)
            sqlParams(27) = New SqlParameter("@NewStopName", SqlDbType.VarChar, 50, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(28) = New SqlParameter("@customerBranch", customerBranch)
            sqlParams(29) = New SqlParameter("@addnInfo1", additionalInfo1)
            sqlParams(30) = New SqlParameter("@addnInfo2", additionalInfo2)
            sqlParams(31) = New SqlParameter("@addnInfo3", additionalInfo3)
            sqlParams(32) = New SqlParameter("@addnInfo4", additionalInfo4)
            sqlParams(33) = New SqlParameter("@addnInfo5", additionalInfo5)
            sqlParams(34) = New SqlParameter("@depdivisioncode", DepDivisionCode)
            sqlParams(35) = New SqlParameter("@cashlimit", cashLimit)
            sqlParams(36) = New SqlParameter("@merging", Merging)
            sqlParams(37) = New SqlParameter("@citylimit", Citylimt)
            sqlParams(38) = New SqlParameter("@clientarrangement", clientarrangement)
            sqlParams(39) = New SqlParameter("@invoicecustomerid", invoicecustomerid)
            sqlParams(40) = New SqlParameter("@pLevel", pLevel)
            sqlParams(41) = New SqlParameter("@DepositBank", DepositBank)
            sqlParams(42) = New SqlParameter("@burialid", BurialID)
            sqlParams(43) = New SqlParameter("@burialdeposittypeid", Burialdeposittypeid)
            sqlParams(44) = New SqlParameter("@RetValue", SqlDbType.VarChar, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(45) = New SqlParameter("@ClientCodes", ClientCodes)
            sqlParams(46) = New SqlParameter("@datatbl", objDatatable)
            sqlParams(47) = New SqlParameter("@pickupLocationCode", PickupLocationCode)
            sqlParams(48) = New SqlParameter("@enrichmentCode1", EnrichmentCode1)
            sqlParams(49) = New SqlParameter("@enrichmentCode2", EnrichmentCode2)
            sqlParams(50) = New SqlParameter("@enrichmentCode3", EnrichmentCode3)
            'sqlParams(51) = New SqlParameter("@StateID", stateid)
            sqlParams(51) = New SqlParameter("@GSTStateID", GSTStateid)
            sqlParams(52) = New SqlParameter("@CustomerStateID", CustomerStateId)
            sqlParams(53) = New SqlParameter("@ServicingBranchID", ServicingBranchId)
            sqlParams(54) = New SqlParameter("@ServicingBranchGSTStateID", ServicingBranchGSTStateId)
            sqlParams(55) = New SqlParameter("@CustomerType", CustomerType)
            sqlParams(56) = New SqlParameter("@LOI_name", Loi_name)
            sqlParams(57) = New SqlParameter("@LOI_path", Loi_path)
            sqlParams(58) = New SqlParameter("@SafeID", SafeID)
            sqlParams(59) = New SqlParameter("@Qrcodeenabled", QrCodeEnable)
            sqlParams(60) = New SqlParameter("@SafeNo", SafeNo)
            sqlParams(61) = New SqlParameter("@isOTPsmsmandatory", isOTPSMSMandatory)
            sqlParams(62) = New SqlParameter("@isCountingVerificationMandatory", isCountingVerificationMandatory)
            sqlParams(63) = New SqlParameter("@QrCodeType", QRCodeType)
            sqlParams(64) = New SqlParameter("@MBCroleid", MBCRoleid)
            sqlParams(65) = New SqlParameter("@isMBCBudelCountRequired", isMBCBudelCountRequired)
            sqlParams(66) = New SqlParameter("@substoptypeid", SubStopTypeID)
            sqlParams(67) = New SqlParameter("@mha_nonmha", MHA_NONMHA)
            sqlParams(68) = New SqlParameter("@CommodityType", CommodityType)
            sqlParams(69) = New SqlParameter("@loosecash", loosecash)
            sqlParams(70) = New SqlParameter("@shopid", ShopID)


            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertStop", sqlParams)
            RetValue = sqlParams(44).Value
            NewStopName = sqlParams(27).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function UpdateHO() As Integer
            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopid", stopid)
            sqlParams(1) = New SqlParameter("@handoverdate", handoverdate)
            sqlParams(2) = New SqlParameter("@pickupdate", SqlDbType.NVarChar)
            sqlParams(2).Direction = ParameterDirection.Output
            sqlParams(2).Size = 25
            sqlParams(3) = New SqlParameter("@stopname", SqlDbType.NVarChar)
            sqlParams(3).Direction = ParameterDirection.Output
            sqlParams(3).Size = 25
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@UserID", UserId)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateStopHO", sqlParams)
            RetValue = sqlParams(5).Value
            pickupdate = sqlParams(2).Value
            stopname = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function Edit() As Integer
            Dim sqlParams(74) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopid", stopid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(3) = New SqlParameter("@customerid", customerid)
            sqlParams(4) = New SqlParameter("@distencekm", distencekm)
            sqlParams(5) = New SqlParameter("@stopdesc", stopdesc)
            sqlParams(6) = New SqlParameter("@locationaddres", locationaddres)
            sqlParams(7) = New SqlParameter("@landmarkid", landmarkid)
            sqlParams(8) = New SqlParameter("@cityid", cityid)
            sqlParams(9) = New SqlParameter("@srvicetypeid", srvicetypeid)
            sqlParams(10) = New SqlParameter("@pincode", pincode)
            sqlParams(11) = New SqlParameter("@phone", phone)
            sqlParams(12) = New SqlParameter("@mobile", mobile)
            sqlParams(13) = New SqlParameter("@remarks", remarks)
            sqlParams(14) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(15) = New SqlParameter("@routeid", routeid)
            sqlParams(16) = New SqlParameter("@statusid", statusid)
            sqlParams(17) = New SqlParameter("@customerunid", customerunid)
            sqlParams(18) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlParams(19) = New SqlParameter("@accountno", accountno)
            sqlParams(20) = New SqlParameter("@hierarchycode", hierarchycode)
            sqlParams(21) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlParams(22) = New SqlParameter("@responsezoneid", responsezoneid)
            sqlParams(23) = New SqlParameter("@networkid", networkid)
            sqlParams(24) = New SqlParameter("@Atmsiteid", AtmSiteNameId)
            sqlParams(25) = New SqlParameter("@custsubcode", CustSubCode)
            sqlParams(26) = New SqlParameter("@dealercode", dealercode)
            sqlParams(27) = New SqlParameter("@billingstopid", billstopid)
            sqlParams(28) = New SqlParameter("@NewStopName", SqlDbType.VarChar, 50, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(29) = New SqlParameter("@customerBranch", customerBranch)
            sqlParams(30) = New SqlParameter("@addnInfo1", additionalInfo1)
            sqlParams(31) = New SqlParameter("@addnInfo2", additionalInfo2)
            sqlParams(32) = New SqlParameter("@addnInfo3", additionalInfo3)
            sqlParams(33) = New SqlParameter("@addnInfo4", additionalInfo4)
            sqlParams(34) = New SqlParameter("@addnInfo5", additionalInfo5)
            sqlParams(35) = New SqlParameter("@depdivisioncode", DepDivisionCode)
            sqlParams(36) = New SqlParameter("@cashlimit", cashLimit)
            sqlParams(37) = New SqlParameter("@merging", Merging)
            sqlParams(38) = New SqlParameter("@citylimit", Citylimt)
            sqlParams(39) = New SqlParameter("@clientarrangement", clientarrangement)
            sqlParams(40) = New SqlParameter("@invoicecustomerid", invoicecustomerid)
            sqlParams(41) = New SqlParameter("@pLevel", pLevel)
            sqlParams(42) = New SqlParameter("@DepositBank", DepositBank)

            sqlParams(43) = New SqlParameter("@burialid", BurialID)
            sqlParams(44) = New SqlParameter("@burialdeposittypeid", Burialdeposittypeid)
            sqlParams(45) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(46) = New SqlParameter("@ClientCodes", ClientCodes)
            sqlParams(47) = New SqlParameter("@pickupLocationCode", PickupLocationCode)
            sqlParams(48) = New SqlParameter("@enrichmentCode1", EnrichmentCode1)
            sqlParams(49) = New SqlParameter("@enrichmentCode2", EnrichmentCode2)
            sqlParams(50) = New SqlParameter("@enrichmentCode3", EnrichmentCode3)
            'sqlParams(51) = New SqlParameter("@StateID", stateid)
            sqlParams(51) = New SqlParameter("@GSTStateID", GSTStateid)
            sqlParams(52) = New SqlParameter("@CustomerStateID", CustomerStateId)
            sqlParams(53) = New SqlParameter("@ServicingBranchID", ServicingBranchId)
            sqlParams(54) = New SqlParameter("@ServicingBranchGSTStateID", ServicingBranchGSTStateId)
            sqlParams(55) = New SqlParameter("@CustomerType", CustomerType)
            sqlParams(56) = New SqlParameter("@LOI_name", Loi_name)
            sqlParams(57) = New SqlParameter("@LOI_path", Loi_path)
            sqlParams(58) = New SqlParameter("@SafeID", SafeID)
            sqlParams(59) = New SqlParameter("@Qrcodeenabled", QrCodeEnable)
            sqlParams(60) = New SqlParameter("@SafeNo", SafeNo)
            sqlParams(61) = New SqlParameter("@TransferFromBranchID", TransferFromBranchID)
            sqlParams(62) = New SqlParameter("@TransferToBranchID", TransferToBranchID)
            sqlParams(63) = New SqlParameter("@SaveType", SaveType)
            sqlParams(64) = New SqlParameter("@datatbl", objDatatable)
            sqlParams(65) = New SqlParameter("@isOTPsmsmandatory", isOTPSMSMandatory)
            sqlParams(66) = New SqlParameter("@isCountingVerificationMandatory", isCountingVerificationMandatory)
            sqlParams(67) = New SqlParameter("@QrCodeType", QRCodeType)
            sqlParams(68) = New SqlParameter("@MBCroleid", MBCRoleid)
            sqlParams(69) = New SqlParameter("@isMBCBudelCountRequired", isMBCBudelCountRequired)
            sqlParams(70) = New SqlParameter("@substoptypeid", SubStopTypeID)
            sqlParams(71) = New SqlParameter("@mha_nonmha", MHA_NONMHA)
            sqlParams(72) = New SqlParameter("@commoditytype", CommodityType)
            sqlParams(73) = New SqlParameter("@loosecash", loosecash)
            sqlParams(74) = New SqlParameter("@shopid", ShopID)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateStop", sqlParams)
            RetValue = sqlParams(45).Value
            NewStopName = sqlParams(28).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function DeletemobileNo(ByVal Mobilenoids As String) As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Mobilenoids", Mobilenoids)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteMobileNo", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function


        Public Function DeleteemailIds(ByVal Emailids As String) As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Emailids", Emailids)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteCustomerEmail", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteStop", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

       
        Function GeSafeDetail(billtocustomerID As String, custermerID As String, branchID As String, safeid As String, Flag As String) As DataSet

            Dim sqlParams(4) As SqlParameter

            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerID)
            sqlParams(1) = New SqlParameter("@customerid", custermerID)
            sqlParams(2) = New SqlParameter("@branchID", branchID)
            sqlParams(3) = New SqlParameter("@safeid", safeid)
            sqlParams(4) = New SqlParameter("@Flag", Flag)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "usp_GetSafeData", sqlParams)
            sqlParams = Nothing

        End Function

    End Class
End Namespace