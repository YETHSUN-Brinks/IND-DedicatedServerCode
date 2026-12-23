
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    
    Public Class Atm
        Inherits System.ComponentModel.Component
        Private _llocktypeGen As String
        Private _uisupper As Integer
        Private _uroute As Integer
        Private _uflm As Integer
        Private _userial As String
        Private _lisupper As Integer
        Private _llocktypeid As Integer
        Private _ulocktypeid As Integer
        Private _ulocktypecode As String
        Private _llocktypecode As String
        Private _lroute As Integer
        Private _lflm As Integer
        Private _lserial As String
        Private _isapproved As Integer
        Private _bankid As Integer
        Private _customerid As Integer
        Private _billtocustomer As String
        Private _routeid As Integer
        Private _atmid As Integer
        Private _lowerlock As Integer
        ''Private _customerid As Integer
        Private _customercode As String
        Private _customername As String
        Private _atmnumber As String
        Private _atmaddress As String
        Private _locationid As Integer
        Private _locationname As String
        Private _landmarkid As Integer
        Private _landmarkname As String
        Private _stateid As Integer
        Private _statename As String
        Private _countryid As Integer
        Private _countryname As String
        Private _zoneid As Integer
        Private _zonename As String
        Private _cityid As Integer
        Private _cityname As String
        Private _statusid As Integer
        Private _statusname As String
        Private _pincode As String
        Private _telephone As String
        Private _faxno As String
        Private _branchid As Integer
        Private _flmbranchid As Integer
        Private _flmbranchname As String
        Private _cashbranchid As Integer
        Private _cashbranchname As String
        Private _responseareaid As Integer
        Private _responsearea As String
        Private _responsetime1 As Integer
        Private _responsetime2 As Integer
        Private _responsetime3 As Integer
        Private _responsezoneid As Integer
        Private _distkmfrombranch As Integer
        Private _nearestatmid As Integer
        Private _nearestatmnumber As String
        Private _nearestatmiddistkm As Integer
        Private _atmmodelid As Integer
        Private _atmmodel As String
        Private _atmmachinetypeid As Integer
        Private _atmmachinetype As String
        Private _networkid As Integer
        Private _networkname As String
        Private _atmmanufacturerid As Integer
        Private _atmmanufacturer As String
        Private _techcompanyid As String
        Private _techcompanyname As String
        Private _alarmcompanyid As Integer
        Private _alarmcompanyname As String
        Private _alarm As Integer
        Private _machinesrno As String
        Private _atmsiteid As Integer
        Private _atmsite As String
        Private _serviceid As Integer
        Private _servicetype As String
        Private _timezoneid As Integer
        Private _timezone As String
        Private _alert_monitored_cell As Integer
        Private _within_days As Integer
        Private _takeoverdate As String
        Private _effectivedate As String
        Private _remarks As String
        Private _responsezone As String
        Private _custresponsetime1 As Integer
        Private _custresponsetime2 As Integer
        Private _custresponsetime3 As Integer
        Private _baiplresptime1 As Integer
        Private _baiplresptime2 As Integer
        Private _baiplresptime3 As Integer
        Private _atmmodelseriesid As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _reasonid As Integer
        Private _reason As String
        Private _oldatmid As Integer
        Private _atmlockid As Integer
        Private _atmlowerlockid As Integer
        Private _stoptypeid As Integer

        Private _citycode As String
        Private _parentid As Integer
        Private _flmbrachcode As String
        Private _cashbranchcode As String
        Private _routeno As String
        Private _atmseries As String
        Private _networkcode As String
        Private _atmmanufacturercode As String
        Private _techcompanycode As String
        Private _alarmcompanycode As String
        Private _atmsitecode As String
        Private _statecode As String
        Private _countrycode As String
        Private _isdeleted As Integer
        Private _customerids As Integer
        Private _ServiceCustomer As String
        Private _billtocustomerid As Integer
        Private _IsTransferedAtm As Integer
        Private _tratmid As Integer

        Private _custatmnumber As String
        Private _onoffsite As Boolean
        'Private _billtocustomer As String
        Private _FeederBranchId As Integer
        Private _Tranxmodelid As Integer
        Private _availableFrom As String
        Private _availableTo As String
        Private _accessReasonid As Integer
        Private _IsOpen As Integer
        Private _glhead As String
        Private _spokelocid As Integer
        'Private _IsVaulting As Nullable(Of Boolean)
        Private _IsVaulting As Integer
        Private _MSPAcno As String
        Private _IsRuleEnable As Integer
        Private _TATRemarks As String

        Private _atmlevel As Integer

        Private _action As String
        Private _isvip As Integer
        Private _flag As String
        Private _DBCheque As Integer
        Private _SlaCode As String
        Private _groutingstatus As Integer

        Private _withinmunclimit As Integer
        Private _upsatsite As Integer
        Private _acatsite As Integer
        Private _ribbon As Integer
        Private _depositoryoption As Integer

        Private _upsmakeid As Integer

        Private _upssrno As String

        Private _noofac As Integer
        Private _bnacrmmachintype As String

        Private _bnacrmmachineType_PDA As String
        Private _bnacrmmachintype_display As String
        Private _noofmachinecounter_CRM As Integer


        Private _journalprintertype As String

        Private _recieptprinttype As String







        'new column



        Private _open24x7 As Integer
        Private _AMPMFrom As String

        Private _rejectedreasonid As Integer
        Private _AMPMTo As String
        Private _insurancelimit As Integer
        Private _GSTStateID As Integer

        Private _ServiceingBranchID As Integer ' SHAKTI 22.08.2017
        Private _ServiceingBranchGSTStateID As Integer ' SHAKTI 22.08.2017
		Private _Cassettype As String     'Priyanka 04.10.2023





#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub

        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.

            '   InitializeComponent()
            'Add any initialization after the InitializeComponent() call

        End Sub
        Public Sub New(ByVal atmid As Integer, ByVal customerid As Integer, ByVal atmnumber As String, ByVal atmaddress As String, ByVal locationid As Integer, ByVal locationname As String, ByVal landmarkid As Integer, ByVal landmarkname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal stateid As Integer, ByVal statusid As Integer, ByVal statusname As String, ByVal parentid As Integer, ByVal pincode As String, ByVal telephone As String, ByVal faxno As String, ByVal flmbranchid As Integer, ByVal flmbrachcode As String, ByVal flmbranchname As String, ByVal branchid As Integer, ByVal cashbranchcode As String, ByVal cashbranchname As String, ByVal routeid As Integer, ByVal routeno As Integer, ByVal responsezoneid As Integer, ByVal responsezone As String, ByVal responsetime1 As Integer, ByVal responsetime2 As Integer, ByVal responsetime3 As Integer, ByVal baiplresptime1 As Integer, ByVal baiplresptime3 As Integer, ByVal baiplresptime2 As Integer, ByVal distkmfrombranch As Integer, ByVal nearestatmid As Integer, ByVal nearestatmiddistkm As Integer, ByVal atmmodelseriesid As Integer, ByVal atmseries As String, ByVal atmmodel As String, ByVal atmmachinetypeid As Integer, ByVal atmmachinetype As String, ByVal networkid As Integer, ByVal networkcode As String, ByVal networkname As String, ByVal atmmanufacturerid As Integer, ByVal atmmanufacturercode As String, ByVal atmmanufacturer As String, ByVal techcompanyid As Integer, ByVal techcompanycode As String, ByVal techcompanyname As String, ByVal alarmcompanyid As Integer, ByVal alarmcompanycode As String, ByVal alarmcompanyname As String, ByVal alarm As Integer, ByVal machinesrno As String, ByVal atmsiteid As Integer, ByVal atmsitecode As String, ByVal atmsite As String, ByVal serviceid As Integer, ByVal timezoneid As Integer, ByVal timezone As String, ByVal servicetype As String, ByVal alert_monitored_cell As Integer, ByVal within_days As Integer, ByVal takeoverdate As String, ByVal effectivedate As String, ByVal remarks As String, ByVal customercode As String, ByVal customername As String, ByVal statecode As String, ByVal statename As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal countryname As String, ByVal countrycode As String, ByVal countryid As Integer, ByVal atmmodelid As Integer, ByVal isdeleted As Integer, ByVal reasonid As Integer, ByVal reason As String, ByVal custatmnumber As String, ByVal onoffsite As Boolean, ByVal stoptypeid As Integer, ByVal billtocustomerid As Integer, ByVal FeederBranchId As Integer, ByVal Tranxmodelid As Integer, ByVal glhead As String, ByVal spokeid As Integer, ByVal mspacno As String, ByRef isvaulting As Object)
            _atmid = atmid
            _customerid = customerid
            _atmnumber = atmnumber
            _atmaddress = atmaddress
            _locationid = locationid
            _locationname = locationname
            _landmarkid = landmarkid
            _landmarkname = landmarkname
            _cityid = cityid
            _citycode = citycode
            _cityname = cityname
            _stateid = stateid
            _statusid = statusid
            _statusname = statusname
            _stoptypeid = stoptypeid
            _parentid = parentid
            _pincode = pincode
            _telephone = telephone
            _faxno = faxno
            _flmbranchid = flmbranchid
            _flmbrachcode = flmbrachcode
            _flmbranchname = flmbranchname
            _branchid = branchid
            _cashbranchcode = cashbranchcode
            _cashbranchname = cashbranchname
            _routeid = routeid
            _routeno = routeno
            _responsezoneid = responsezoneid
            _responsezone = responsezone
            _responsetime1 = responsetime1
            _responsetime2 = responsetime2
            _responsetime3 = responsetime3
            _baiplresptime1 = baiplresptime1
            _baiplresptime3 = baiplresptime3
            _baiplresptime2 = baiplresptime2
            _distkmfrombranch = distkmfrombranch
            _nearestatmid = nearestatmid
            _nearestatmiddistkm = nearestatmiddistkm
            _atmmodelseriesid = atmmodelseriesid
            _atmseries = atmseries
            _atmmodel = atmmodel
            _atmmachinetypeid = atmmachinetypeid
            _atmmachinetype = atmmachinetype
            _networkid = networkid
            _networkcode = networkcode
            _networkname = networkname
            _atmmanufacturerid = atmmanufacturerid
            _atmmanufacturercode = atmmanufacturercode
            _atmmanufacturer = atmmanufacturer
            _techcompanyid = techcompanyid
            _techcompanycode = techcompanycode
            _techcompanyname = techcompanyname
            _alarmcompanyid = alarmcompanyid
            _alarmcompanycode = alarmcompanycode
            _alarmcompanyname = alarmcompanyname
            _alarm = alarm
            _machinesrno = machinesrno
            _atmsiteid = atmsiteid
            _atmsitecode = atmsitecode
            _atmsite = atmsite
            _serviceid = serviceid
            _timezoneid = timezoneid
            _timezone = timezone
            _servicetype = servicetype
            _alert_monitored_cell = alert_monitored_cell
            _within_days = within_days
            _takeoverdate = takeoverdate
            _effectivedate = effectivedate
            _remarks = remarks
            _customercode = customercode
            _customername = customername
            _statecode = statecode
            _statename = statename
            _zoneid = zoneid
            _zonename = zonename
            _countryname = countryname
            _countrycode = countrycode
            _countryid = countryid
            _atmmodelid = atmmodelid
            _isdeleted = isdeleted
            _reasonid = reasonid
            _reason = reason
            _customerids = customerids
            _custatmnumber = custatmnumber
            _onoffsite = onoffsite
            '_ServiceCustomer = ServiceCustomer
            _billtocustomerid = billtocustomerid
            _FeederBranchId = FeederBranchId
            _Tranxmodelid = Tranxmodelid
            _glhead = glhead
            _spokelocid = spokeid
            _bnacrmmachintype = bnacrmmachintype

            _IsVaulting = isvaulting


            _MSPAcno = mspacno
        End Sub
        Public Sub New(ByVal atmid As Integer, ByVal customerid As Integer, ByVal atmnumber As String, ByVal atmaddress As String, ByVal locationid As Integer, ByVal locationname As String, ByVal landmarkid As Integer, ByVal landmarkname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal stateid As Integer, ByVal statusid As Integer, ByVal statusname As String, ByVal parentid As Integer, ByVal pincode As String, ByVal telephone As String, ByVal faxno As String, ByVal flmbranchid As Integer, ByVal flmbrachcode As String, ByVal flmbranchname As String, ByVal branchid As Integer, ByVal cashbranchcode As String, ByVal cashbranchname As String, ByVal routeid As Integer, ByVal routeno As Integer, ByVal responsezoneid As Integer, ByVal responsezone As String, ByVal responsetime1 As Integer, ByVal responsetime2 As Integer, ByVal responsetime3 As Integer, ByVal baiplresptime1 As Integer, ByVal baiplresptime3 As Integer, ByVal baiplresptime2 As Integer, ByVal distkmfrombranch As Integer, ByVal nearestatmid As Integer, ByVal nearestatmiddistkm As Integer, ByVal atmmodelseriesid As Integer, ByVal atmseries As String, ByVal atmmodel As String, ByVal atmmachinetypeid As Integer, ByVal atmmachinetype As String, ByVal networkid As Integer, ByVal networkcode As String, ByVal networkname As String, ByVal atmmanufacturerid As Integer, ByVal atmmanufacturercode As String, ByVal atmmanufacturer As String, ByVal techcompanyid As Integer, ByVal techcompanycode As String, ByVal techcompanyname As String, ByVal alarmcompanyid As Integer, ByVal alarmcompanycode As String, ByVal alarmcompanyname As String, ByVal alarm As Integer, ByVal machinesrno As String, ByVal atmsiteid As Integer, ByVal atmsitecode As String, ByVal atmsite As String, ByVal serviceid As Integer, ByVal timezoneid As Integer, ByVal timezone As String, ByVal servicetype As String, ByVal alert_monitored_cell As Integer, ByVal within_days As Integer, ByVal takeoverdate As String, ByVal effectivedate As String, ByVal remarks As String, ByVal customercode As String, ByVal customername As String, ByVal statecode As String, ByVal statename As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal countryname As String, ByVal countrycode As String, ByVal countryid As Integer, ByVal atmmodelid As Integer, ByVal isdeleted As Integer, ByVal reasonid As Integer, ByVal reason As String, ByVal custatmnumber As String, ByVal onoffsite As Boolean, ByVal stoptypeid As Integer, ByVal billtocustomerid As Integer, ByVal FeederBranchId As Integer, ByVal AvailableFrom As String, ByVal AvailableTo As String, ByVal AccessReasonId As Integer, ByVal IsOpen As Integer, ByVal Tranxmodelid As Integer, ByVal glhead As String, ByVal spokeid As Integer, ByVal mspacno As String, ByRef isvaulting As Integer, ByVal isRuleEnabled As Boolean, ByVal TATRemarks As String, isvip As Integer, ByVal DBCheque As Integer, ByVal slacode As String, groutingstatus As Integer, withinmunclimit As Integer, upsatsite As Integer, acatsite As Integer, ribbon As Integer, depositoryoption As Integer, ByVal upsmakeid As Integer, ByVal upssrno As String, noofac As Integer, ByVal bnacrmmachintype As String, ByVal journalprintertype As String, ByVal recieptprinttype As String, ByVal insurancelimit As Integer, ByVal ServicingBranchID As Integer, ByVal ServiceingBranchGSTStateID As Integer,ByVal Cassettype As String)
            'DataReader("atmid"), DataReader("customerid"), DataReader("atmnumber"), DataReader("atmaddress"), DataReader("locationid"), DataReader("locationname"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"),           DataReader("citycode"),      DataReader("cityname"), DataReader("stateid"),        DataReader("statusid"),       DataReader("statusname"), DataReader("parentid"), DataReader("pincode"),                DataReader("telephone"),        DataReader("faxno"),DataReader("flmbranchid"), DataReader("flmbrachcode"), DataReader("flmbranchname"), DataReader("branchid"), DataReader("cashbranchcode"), DataReader("cashbranchname"),       DataReader("routeid"),           DataReader("routeno"), DataReader("responsezoneid"), DataReader("responsezone"), DataReader("responsetime1"), DataReader("responsetime2"), DataReader("responsetime3"),       DataReader("baiplresptime1"),           DataReader("baiplresptime3"),            DataReader("baiplresptime2"), DataReader("distkmfrombranch"), DataReader("nearestatmid"),    DataReader("nearestatmiddistkm"),    DataReader("atmmodelseriesid"), D        ataReader("atmseries"),  DataReader("atmmodel"), DataReader("atmmachinetypeid"), DataReader("atmmachinetype"),    DataReader("networkid"),     DataReader("networkcode"),    DataReader("networkname"), DataReader("atmmanufacturerid"),   DataReader("atmmanufacturercode"),   DataReader("atmmanufacturer"),  DataReader("techcompanyid"), DataReader("techcompanycode"),  DataReader("techcompanyname"),     DataReader("alarmcompanyid"),   DataReader("alarmcompanycode"),    DataReader("alarmcompanyname"),         DataReader("alarm"),       DataReader("machinesrno"), DataReader("atmsiteid"), DataReader("atmsitecode"), DataReader("atmsite"),      DataReader("serviceid"),   DataReader("timezoneid"), DataReader("timezone"),    DataReader("servicetype"),         DataReader("alert_monitored_cell"),       DataReader("within_days"),   DataReader("takeoverdate"),   DataReader("effectivedate"),  DataReader("remarks"),   DataReader("customercode"),      DataReader("customername"),  DataReader("statecode"),   DataReader("statename"), DataReader("zoneid"), DataReader("zonename"), DataReader("countryname"), DataReader("countrycode"), DataReader("countryid"),      DataReader("atmmodelid"),     DataReader("isdeleted"),       DataReader("reasonid"),       DataReader("reason"), DataReader("custatmnumber"),  DataReader("onoffsite"), DataReader("stoptypeid"), DataReader("billtocustomerid"),          DataReader("FeederBranchId"),    DataReader("AvailableFrom"),  DataReader("AvailableTo"),  DataReader("AccessReasonId"),        DataReader("IsOpen"),   DataReader("Tranxmodelid"), DataReader("glhead"), DataReader("spokelocationid"), DataReader("MSPAccountNo"), DataReader("isVaulting"), DataReader("isRuleEnabled")))
            'bnacrmmachintype As String,
            _atmid = atmid
            _customerid = customerid
            _atmnumber = atmnumber
            _atmaddress = atmaddress
            _locationid = locationid
            _locationname = locationname
            _landmarkid = landmarkid
            _landmarkname = landmarkname
            _cityid = cityid
            _citycode = citycode
            _cityname = cityname
            _stateid = stateid
            _statusid = statusid
            _statusname = statusname
            _stoptypeid = stoptypeid
            _parentid = parentid
            _pincode = pincode
            _telephone = telephone
            _faxno = faxno
            _flmbranchid = flmbranchid
            _flmbrachcode = flmbrachcode
            _flmbranchname = flmbranchname
            _branchid = branchid
            _cashbranchcode = cashbranchcode
            _cashbranchname = cashbranchname
            _routeid = routeid
            _routeno = routeno
            _responsezoneid = responsezoneid
            _responsezone = responsezone
            _responsetime1 = responsetime1
            _responsetime2 = responsetime2
            _responsetime3 = responsetime3
            _baiplresptime1 = baiplresptime1
            _baiplresptime3 = baiplresptime3
            _baiplresptime2 = baiplresptime2
            _distkmfrombranch = distkmfrombranch
            _nearestatmid = nearestatmid
            _nearestatmiddistkm = nearestatmiddistkm
            _atmmodelseriesid = atmmodelseriesid
            _atmseries = atmseries
            _atmmodel = atmmodel
            _atmmachinetypeid = atmmachinetypeid
            _atmmachinetype = atmmachinetype
            _networkid = networkid
            _networkcode = networkcode
            _networkname = networkname
            _atmmanufacturerid = atmmanufacturerid
            _atmmanufacturercode = atmmanufacturercode
            _atmmanufacturer = atmmanufacturer
            _techcompanyid = techcompanyid
            _techcompanycode = techcompanycode
            _techcompanyname = techcompanyname
            _alarmcompanyid = alarmcompanyid
            _alarmcompanycode = alarmcompanycode
            _alarmcompanyname = alarmcompanyname
            _alarm = alarm
            _machinesrno = machinesrno
            _atmsiteid = atmsiteid
            _atmsitecode = atmsitecode
            _atmsite = atmsite
            _serviceid = serviceid
            _timezoneid = timezoneid
            _timezone = timezone
            _servicetype = servicetype
            _alert_monitored_cell = alert_monitored_cell
            _within_days = within_days
            _takeoverdate = takeoverdate
            _effectivedate = effectivedate
            _remarks = remarks
            _customercode = customercode
            _customername = customername
            _statecode = statecode
            _statename = statename
            _zoneid = zoneid
            _zonename = zonename
            _countryname = countryname
            _countrycode = countrycode
            _countryid = countryid
            _atmmodelid = atmmodelid
            _isdeleted = isdeleted
            _reasonid = reasonid
            _reason = reason
            _customerids = customerids
            _custatmnumber = custatmnumber
            _onoffsite = onoffsite
            '_ServiceCustomer = ServiceCustomer
            _billtocustomerid = billtocustomerid
            _FeederBranchId = FeederBranchId
            '_billtocustomer = billtocustomer
            _availableFrom = AvailableFrom
            _availableTo = AvailableTo
            _accessReasonid = AccessReasonId
            _IsOpen = IsOpen
            _Tranxmodelid = Tranxmodelid
            _glhead = glhead
            _spokelocid = spokeid

            _IsVaulting = isvaulting

            _MSPAcno = mspacno
            _IsRuleEnable = IIf(isRuleEnabled = True, 1, 0)
            _TATRemarks = TATRemarks
            _isvip = isvip
            _DBCheque = DBCheque
            _SlaCode = slacode
            _groutingstatus = groutingstatus

            _withinmunclimit = withinmunclimit
            _upsatsite = upsatsite
            _acatsite = acatsite

            _ribbon = ribbon

            _depositoryoption = depositoryoption

            _upsmakeid = upsmakeid

            _upssrno = upssrno
            _noofac = noofac
            _bnacrmmachintype = bnacrmmachintype
            _journalprintertype = journalprintertype
            _recieptprinttype = recieptprinttype
            _insurancelimit = insurancelimit
            _ServiceingBranchID = ServicingBranchID
            _ServiceingBranchGSTStateID = ServiceingBranchGSTStateID
			_Cassettype = Cassettype





        End Sub
        'select atmlockid,atmid,isupper,locktypeid,locktypecode,route,flm,serial,remarks
        Public Sub New(ByVal atmlockid As Integer, ByVal atmid As Integer, ByVal isupper As Integer, ByVal locktypeid As Integer, ByVal locktypecode As String, ByVal route As Integer, ByVal flm As Integer, ByVal serial As String, ByVal stoptypeid As Integer, ByVal remarks As String)
            _atmlockid = atmlockid
            _atmid = atmid
            _uisupper = isupper
            _ulocktypeid = locktypeid
            _ulocktypecode = locktypecode
            _uroute = route
            _uflm = flm
            _userial = serial
            _stoptypeid = stoptypeid
            _remarks = remarks
        End Sub
        Public Sub New(ByVal atmid As Integer, ByVal atmnumber As String)
            _atmid = atmid
            _atmnumber = atmnumber
        End Sub
        Public Sub New(ByVal atmid As Integer, ByVal atmnumber As String, ByVal open24x7 As Integer, ByVal availableFrom As String, ByVal availableTo As String, ByVal rejectedreasonid As Integer, ByVal AMPMfrom As String, ByVal AMPMTo As String)
            _atmid = atmid
            _atmnumber = atmnumber
            _open24x7 = open24x7
            _availableFrom = availableFrom
            _availableTo = availableTo
            _rejectedreasonid = rejectedreasonid
            _AMPMFrom = AMPMfrom
            _AMPMTo = AMPMTo

        End Sub
        Public Sub New(ByVal atmid As Integer, ByVal customerid As String, ByVal customername As String, ByVal cashbranchname As String, ByVal atmnumber As String, ByVal cashbranchid As String, ByVal flmbranchid As String, ByVal flmbranchname As String, ByVal atmsite As String, ByVal statusid As String, ByVal statusname As String)
            _atmid = atmid
            _customerid = customerid
            _customername = customername
            _cashbranchname = cashbranchname
            _atmnumber = atmnumber
            _cashbranchid = cashbranchid
            _flmbranchid = flmbranchid
            _flmbranchname = flmbranchname
            _atmsite = atmsite
            _statusid = statusid
            _statusname = statusname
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


#End Region

#Region "Property"
        Private _objDataTable As DataTable
        Public Property objDatatable() As DataTable
            Get
                Return _objDataTable
            End Get

            Set(ByVal Value As DataTable)
                _objDataTable = Value
            End Set
        End Property
        Public Property GSTStateID() As Integer

            Get
                Return _GSTStateID
            End Get
            Set(value As Integer)
                _GSTStateID = value
            End Set
        End Property

        ' SHAKTI 22.08.2017

        Public Property ServiceingBranchID() As Integer

            Get
                Return _ServiceingBranchID

            End Get
            Set(value As Integer)

                _ServiceingBranchID = value

            End Set
        End Property

        Public Property ServiceingBranchGSTStateID() As Integer

            Get
                Return _ServiceingBranchGSTStateID
            End Get
            Set(value As Integer)

                _ServiceingBranchGSTStateID = value

            End Set
        End Property


        'END
Public Property Cassettype() As String 
            Get
                Return _Cassettype
            End Get
            Set(ByVal Value As String)
                _Cassettype = Value
            End Set
        End Property

        Public Property rejectedreasonid() As Integer
            Get
                Return _rejectedreasonid
            End Get
            Set(ByVal value As Integer)
                _rejectedreasonid = value
            End Set
        End Property
        Public Property AMPMFrom() As String
            Get
                Return _AMPMFrom
            End Get
            Set(ByVal value As String)
                _AMPMFrom = value
            End Set
        End Property
        Public Property AMPMTo() As String
            Get
                Return _AMPMTo
            End Get
            Set(ByVal value As String)
                _AMPMTo = value
            End Set
        End Property
        Public Property open24x7() As Integer
            Get
                Return _open24x7
            End Get
            Set(ByVal value As Integer)
                _open24x7 = value
            End Set
        End Property
        Public Property DBCheque() As Integer
            Get
                Return _DBCheque
            End Get
            Set(ByVal Value As Integer)
                _DBCheque = Value
            End Set
        End Property

        Public Property flag() As String
            Get
                Return _flag
            End Get
            Set(ByVal Value As String)
                _flag = Value
            End Set
        End Property
        Public Property isVIP() As Integer
            Get
                Return _isvip
            End Get
            Set(ByVal Value As Integer)
                _isvip = Value
            End Set
        End Property
        Public Property journalprintertype() As String
            Get
                Return _journalprintertype
            End Get
            Set(ByVal Value As String)
                _journalprintertype = Value
            End Set
        End Property
        Public Property recieptprinttype() As String
            Get
                Return _recieptprinttype
            End Get
            Set(ByVal Value As String)
                _recieptprinttype = Value
            End Set
        End Property
        Public Property SlaCode() As String
            Get
                Return _SlaCode
            End Get
            Set(ByVal Value As String)
                _SlaCode = Value
            End Set
        End Property

        Public Property groutingstatus() As String
            Get
                Return _groutingstatus
            End Get
            Set(ByVal Value As String)
                _groutingstatus = Value
            End Set
        End Property
        Public Property withinmunclimit() As String
            Get
                Return _withinmunclimit
            End Get
            Set(ByVal Value As String)
                _withinmunclimit = Value
            End Set
        End Property
        Public Property upsatsite() As String
            Get
                Return _upsatsite
            End Get
            Set(ByVal Value As String)
                _upsatsite = Value
            End Set
        End Property
        Public Property acatsite() As String
            Get
                Return _acatsite
            End Get
            Set(ByVal Value As String)
                _acatsite = Value
            End Set
        End Property
        Public Property ribbon() As String
            Get
                Return _ribbon
            End Get
            Set(ByVal Value As String)
                _ribbon = Value
            End Set
        End Property
        Public Property depositoryoption() As String
            Get
                Return _depositoryoption
            End Get
            Set(ByVal Value As String)
                _depositoryoption = Value
            End Set
        End Property
        Public Property action() As String
            Get
                Return _action
            End Get
            Set(ByVal Value As String)
                _action = Value
            End Set
        End Property

        Public Property TATRemarks() As String
            Get
                Return _TATRemarks
            End Get
            Set(ByVal Value As String)
                _TATRemarks = Value
            End Set
        End Property

        Public Property IsRuleEnable() As Integer
            Get
                Return _IsRuleEnable
            End Get
            Set(ByVal Value As Integer)
                _IsRuleEnable = Value
            End Set
        End Property

        Public Property IsVaulting() As Integer
            Get
                Return _IsVaulting
            End Get
            Set(ByVal Value As Integer)
                _IsVaulting = Value
            End Set
        End Property

        Public Property MSPAcno() As String
            Get
                Return _MSPAcno
            End Get
            Set(ByVal Value As String)
                _MSPAcno = Value
            End Set
        End Property
        Public Property GLHead() As String
            Get
                Return _glhead
            End Get
            Set(ByVal Value As String)
                _glhead = Value
            End Set
        End Property

        Public Property onoffsite() As Boolean
            Get
                Return _onoffsite
            End Get
            Set(ByVal Value As Boolean)
                _onoffsite = Value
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
        Public Property IsOpen() As Integer
            Get
                Return _IsOpen
            End Get
            Set(ByVal Value As Integer)
                _IsOpen = Value
            End Set
        End Property


        Public Property tratmid() As Integer
            Get
                Return _tratmid
            End Get
            Set(ByVal Value As Integer)
                _tratmid = Value
            End Set
        End Property

        Public Property IsTransferedAtm() As Integer
            Get
                Return _IsTransferedAtm
            End Get
            Set(ByVal Value As Integer)
                _IsTransferedAtm = Value
            End Set
        End Property

        Public Property custatmnumber() As String
            Get
                Return _custatmnumber
            End Get
            Set(ByVal Value As String)
                _custatmnumber = Value
            End Set
        End Property

        Public Property flmbrachcode() As String
            Get
                Return _flmbrachcode
            End Get
            Set(ByVal Value As String)
                _flmbrachcode = Value
            End Set
        End Property
        Public Property cashbranchcode() As String
            Get
                Return _cashbranchcode
            End Get
            Set(ByVal Value As String)
                _cashbranchcode = Value
            End Set
        End Property
        Public Property routeno() As String
            Get
                Return _routeno
            End Get
            Set(ByVal Value As String)
                _routeno = Value
            End Set
        End Property
        Public Property atmseries() As String
            Get
                Return _atmseries
            End Get
            Set(ByVal Value As String)
                _atmseries = Value
            End Set
        End Property
        Public Property networkcode() As String
            Get
                Return _networkcode
            End Get
            Set(ByVal Value As String)
                _networkcode = Value
            End Set
        End Property
        Public Property atmmanufacturercode() As String
            Get
                Return _atmmanufacturercode
            End Get
            Set(ByVal Value As String)
                _atmmanufacturercode = Value
            End Set
        End Property
        Public Property techcompanycode() As String
            Get
                Return _techcompanycode
            End Get
            Set(ByVal Value As String)
                _techcompanycode = Value
            End Set
        End Property
        Public Property alarmcompanycode() As String
            Get
                Return _alarmcompanycode
            End Get
            Set(ByVal Value As String)
                _alarmcompanycode = Value
            End Set
        End Property
        Public Property atmsitecode() As String
            Get
                Return _atmsitecode
            End Get
            Set(ByVal Value As String)
                _atmsitecode = Value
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
        Public Property countrycode() As String
            Get
                Return _countrycode
            End Get
            Set(ByVal Value As String)
                _countrycode = Value
            End Set
        End Property

        Public Property isdeleted() As Integer
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As Integer)
                _isdeleted = Value
            End Set
        End Property
        Public Property customerids() As Integer
            Get
                Return _customerids
            End Get
            Set(ByVal Value As Integer)
                _customerids = Value
            End Set
        End Property
        Public Property ServiceCustomer() As String
            Get
                Return _ServiceCustomer
            End Get
            Set(ByVal Value As String)
                _ServiceCustomer = Value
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

        Public Property citycode() As String
            Get
                Return _citycode
            End Get
            Set(ByVal Value As String)
                _citycode = Value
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
        Public Property parentid() As Integer
            Get
                Return _parentid
            End Get
            Set(ByVal Value As Integer)
                _parentid = Value
            End Set
        End Property
        Public Property atmlowerlockid() As Integer
            Get
                Return _atmlowerlockid
            End Get
            Set(ByVal Value As Integer)
                _atmlowerlockid = Value
            End Set
        End Property
        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
            End Set
        End Property
        Public Property oldatmid() As Integer
            Get
                Return _oldatmid
            End Get
            Set(ByVal Value As Integer)
                _oldatmid = Value
            End Set
        End Property
        Public Property atmmodelseriesid() As Integer
            Get
                Return _atmmodelseriesid
            End Get
            Set(ByVal Value As Integer)
                _atmmodelseriesid = Value
            End Set
        End Property

        Public Property lserial() As String
            Get
                Return _lserial
            End Get
            Set(ByVal Value As String)
                _lserial = Value
            End Set
        End Property
        Public Property reason() As String
            Get
                Return _reason
            End Get
            Set(ByVal Value As String)
                _reason = Value
            End Set
        End Property

        Public Property isapproved() As Integer
            Get
                Return _isapproved
            End Get
            Set(ByVal Value As Integer)
                _isapproved = Value
            End Set
        End Property

        Public Property lisupper() As Integer
            Get
                Return _lisupper
            End Get
            Set(ByVal Value As Integer)
                _lisupper = Value
            End Set
        End Property

        Public Property lflm() As Integer
            Get
                Return _lflm
            End Get
            Set(ByVal Value As Integer)
                _lflm = Value
            End Set
        End Property
        Public Property uroute() As Integer
            Get
                Return _uroute
            End Get
            Set(ByVal Value As Integer)
                _uroute = Value
            End Set
        End Property

        Public Property lroute() As Integer
            Get
                Return _lroute
            End Get
            Set(ByVal Value As Integer)
                _lroute = Value
            End Set
        End Property
        Public Property llocktypeid() As Integer
            Get
                Return _llocktypeid
            End Get
            Set(ByVal Value As Integer)
                _llocktypeid = Value
            End Set
        End Property
        Public Property uflm() As Integer
            Get
                Return _uflm
            End Get
            Set(ByVal Value As Integer)
                _uflm = Value
            End Set
        End Property
        Public Property ulocktypeid() As Integer
            Get
                Return _ulocktypeid
            End Get
            Set(ByVal Value As Integer)
                _ulocktypeid = Value
            End Set
        End Property
        Public Property uisupper() As Integer
            Get
                Return _uisupper
            End Get
            Set(ByVal Value As Integer)
                _uisupper = Value
            End Set
        End Property
        Public Property reasonid() As Integer
            Get
                Return _reasonid
            End Get
            Set(ByVal Value As Integer)
                _reasonid = Value
            End Set
        End Property
        Public Property llocktypecode() As String
            Get
                Return _llocktypecode
            End Get
            Set(ByVal Value As String)
                _llocktypecode = Value
            End Set
        End Property


        Public Property userial() As String
            Get
                Return _userial
            End Get
            Set(ByVal Value As String)
                _userial = Value
            End Set
        End Property
        Public Property ulocktypecode() As String
            Get
                Return _ulocktypecode
            End Get
            Set(ByVal Value As String)
                _ulocktypecode = Value
            End Set
        End Property
        Public Property bankid() As Integer
            Get
                Return _bankid
            End Get
            Set(ByVal Value As Integer)
                _bankid = Value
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
        Public Property lowerlock() As Integer
            Get
                Return _lowerlock
            End Get
            Set(ByVal Value As Integer)
                _lowerlock = Value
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

        Public Property customercode() As String
            Get
                Return _customercode
            End Get
            Set(ByVal Value As String)
                _customercode = Value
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

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
            End Set
        End Property

        Public Property atmaddress() As String
            Get
                Return _atmaddress
            End Get
            Set(ByVal Value As String)
                _atmaddress = Value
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

        Public Property locationname() As String
            Get
                Return _locationname
            End Get
            Set(ByVal Value As String)
                _locationname = Value
            End Set
        End Property

        Public Property landmarkid() As Integer
            Get
                Return _landmarkid
            End Get
            Set(ByVal Value As Integer)
                _landmarkid = Value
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

        Public Property stateid() As Integer
            Get
                Return _stateid
            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property
        Public Property upsmakeid() As Integer
            Get
                Return _upsmakeid
            End Get
            Set(ByVal Value As Integer)
                _upsmakeid = Value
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

        Public Property countryid() As Integer
            Get
                Return _countryid
            End Get
            Set(ByVal Value As Integer)
                _countryid = Value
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

        Public Property cityid() As String
            Get
                Return _cityid
            End Get
            Set(ByVal Value As String)
                _cityid = Value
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

        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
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

        Public Property pincode() As String
            Get
                Return _pincode
            End Get
            Set(ByVal Value As String)
                _pincode = Value
            End Set
        End Property

        Public Property telephone() As String
            Get
                Return _telephone
            End Get
            Set(ByVal Value As String)
                _telephone = Value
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

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property

        Public Property flmbranchid() As Integer
            Get
                Return _flmbranchid
            End Get
            Set(ByVal Value As Integer)
                _flmbranchid = Value
            End Set
        End Property

        Public Property flmbranchname() As String
            Get
                Return _flmbranchname
            End Get
            Set(ByVal Value As String)
                _flmbranchname = Value
            End Set
        End Property

        Public Property cashbranchid() As Integer
            Get
                Return _cashbranchid
            End Get
            Set(ByVal Value As Integer)
                _cashbranchid = Value
            End Set
        End Property

        Public Property cashbranchname() As String
            Get
                Return _cashbranchname
            End Get
            Set(ByVal Value As String)
                _cashbranchname = Value
            End Set
        End Property

        Public Property responseareaid() As Integer
            Get
                Return _responseareaid
            End Get
            Set(ByVal Value As Integer)
                _responseareaid = Value
            End Set
        End Property

        Public Property responsearea() As String
            Get
                Return _responsearea
            End Get
            Set(ByVal Value As String)
                _responsearea = Value
            End Set
        End Property

        Public Property responsetime1() As Integer
            Get
                Return _responsetime1
            End Get
            Set(ByVal Value As Integer)
                _responsetime1 = Value
            End Set
        End Property

        Public Property responsetime2() As Integer
            Get
                Return _responsetime2
            End Get
            Set(ByVal Value As Integer)
                _responsetime2 = Value
            End Set
        End Property

        Public Property responsetime3() As Integer
            Get
                Return _responsetime3
            End Get
            Set(ByVal Value As Integer)
                _responsetime3 = Value
            End Set
        End Property

        Public Property responsezoneid() As Integer
            Get
                Return _responsezoneid
            End Get
            Set(ByVal Value As Integer)
                _responsezoneid = Value
            End Set
        End Property

        Public Property distkmfrombranch() As Integer
            Get
                Return _distkmfrombranch
            End Get
            Set(ByVal Value As Integer)
                _distkmfrombranch = Value
            End Set
        End Property

        Public Property nearestatmid() As Integer
            Get
                Return _nearestatmid
            End Get
            Set(ByVal Value As Integer)
                _nearestatmid = Value
            End Set
        End Property

        Public Property nearestatmnumber() As String
            Get
                Return _nearestatmnumber
            End Get
            Set(ByVal Value As String)
                _nearestatmnumber = Value
            End Set
        End Property

        Public Property nearestatmiddistkm() As Integer
            Get
                Return _nearestatmiddistkm
            End Get
            Set(ByVal Value As Integer)
                _nearestatmiddistkm = Value
            End Set
        End Property

        Public Property atmmodelid() As Integer
            Get
                Return _atmmodelid
            End Get
            Set(ByVal Value As Integer)
                _atmmodelid = Value
            End Set
        End Property

        Public Property atmmodel() As String
            Get
                Return _atmmodel
            End Get
            Set(ByVal Value As String)
                _atmmodel = Value
            End Set
        End Property

        Public Property atmmachinetypeid() As Integer
            Get
                Return _atmmachinetypeid
            End Get
            Set(ByVal Value As Integer)
                _atmmachinetypeid = Value
            End Set
        End Property

        Public Property atmmachinetype() As String
            Get
                Return _atmmachinetype
            End Get
            Set(ByVal Value As String)
                _atmmachinetype = Value
            End Set
        End Property

        Public Property networkid() As Integer
            Get
                Return _networkid
            End Get
            Set(ByVal Value As Integer)
                _networkid = Value
            End Set
        End Property

        Public Property networkname() As String
            Get
                Return _networkname
            End Get
            Set(ByVal Value As String)
                _networkname = Value
            End Set
        End Property

        Public Property atmmanufacturerid() As Integer
            Get
                Return _atmmanufacturerid
            End Get
            Set(ByVal Value As Integer)
                _atmmanufacturerid = Value
            End Set
        End Property

        Public Property atmmanufacturer() As String
            Get
                Return _atmmanufacturer
            End Get
            Set(ByVal Value As String)
                _atmmanufacturer = Value
            End Set
        End Property

        Public Property techcompanyid() As Integer
            Get
                Return _techcompanyid
            End Get
            Set(ByVal Value As Integer)
                _techcompanyid = Value
            End Set
        End Property

        Public Property techcompanyname() As String
            Get
                Return _techcompanyname
            End Get
            Set(ByVal Value As String)
                _techcompanyname = Value
            End Set
        End Property

        Public Property alarmcompanyid() As Integer
            Get
                Return _alarmcompanyid
            End Get
            Set(ByVal Value As Integer)
                _alarmcompanyid = Value
            End Set
        End Property

        Public Property alarmcompanyname() As String
            Get
                Return _alarmcompanyname
            End Get
            Set(ByVal Value As String)
                _alarmcompanyname = Value
            End Set
        End Property

        Public Property alarm() As Integer
            Get
                Return _alarm
            End Get
            Set(ByVal Value As Integer)
                _alarm = Value
            End Set
        End Property

        Public Property machinesrno() As String
            Get
                Return _machinesrno
            End Get
            Set(ByVal Value As String)
                _machinesrno = Value
            End Set
        End Property
        Public Property upssrno() As String
            Get
                Return _upssrno
            End Get
            Set(ByVal Value As String)
                _upssrno = Value
            End Set
        End Property
        Public Property noofac() As Integer
            Get
                Return _noofac
            End Get
            Set(ByVal Value As Integer)
                _noofac = Value
            End Set
        End Property
        Public Property bnacrmmachintype() As String
            Get
                Return _bnacrmmachintype
            End Get
            Set(ByVal Value As String)
                _bnacrmmachintype = Value
            End Set
        End Property

        Public Property bnacrmmachineType_PDA() As String
            Get
                Return _bnacrmmachineType_PDA
            End Get
            Set(ByVal Value As String)
                _bnacrmmachineType_PDA = Value
            End Set
        End Property

        Public Property bnacrmmachintype_display() As String
            Get
                Return _bnacrmmachintype_display
            End Get
            Set(ByVal Value As String)
                _bnacrmmachintype_display = Value
            End Set
        End Property


        Public Property noofmachinecounter_CRM() As Integer
            Get
                Return _noofmachinecounter_CRM
            End Get
            Set(ByVal Value As Integer)
                _noofmachinecounter_CRM = Value
            End Set
        End Property

        Public Property atmsiteid() As Integer
            Get
                Return _atmsiteid
            End Get
            Set(ByVal Value As Integer)
                _atmsiteid = Value
            End Set
        End Property

        Public Property atmsite() As String
            Get
                Return _atmsite
            End Get
            Set(ByVal Value As String)
                _atmsite = Value
            End Set
        End Property

        Public Property serviceid() As Integer
            Get
                Return _serviceid
            End Get
            Set(ByVal Value As Integer)
                _serviceid = Value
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

        Public Property timezoneid() As Integer
            Get
                Return _timezoneid
            End Get
            Set(ByVal Value As Integer)
                _timezoneid = Value
            End Set
        End Property

        Public Property timezone() As String
            Get
                Return _timezone
            End Get
            Set(ByVal Value As String)
                _timezone = Value
            End Set
        End Property

        Public Property alert_monitored_cell() As Integer
            Get
                Return _alert_monitored_cell
            End Get
            Set(ByVal Value As Integer)
                _alert_monitored_cell = Value
            End Set
        End Property

        Public Property within_days() As Integer
            Get
                Return _within_days
            End Get
            Set(ByVal Value As Integer)
                _within_days = Value
            End Set
        End Property

        Public Property takeoverdate() As String
            Get
                Return _takeoverdate
            End Get
            Set(ByVal Value As String)
                _takeoverdate = Value
            End Set
        End Property

        Public Property effectivedate() As String
            Get
                Return _effectivedate
            End Get
            Set(ByVal Value As String)
                _effectivedate = Value
            End Set
        End Property

        ' shakti 07.02.2017
        Public Property llocktypeGen() As String
            Get
                Return _llocktypeGen
            End Get
            Set(ByVal Value As String)
                _llocktypeGen = Value
            End Set
        End Property

        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property

        Public Property responsezone() As String
            Get
                Return _responsezone
            End Get
            Set(ByVal Value As String)
                _responsezone = Value
            End Set
        End Property

        Public Property custresponsetime1() As Integer
            Get
                Return _custresponsetime1
            End Get
            Set(ByVal Value As Integer)
                _custresponsetime1 = Value
            End Set
        End Property

        Public Property custresponsetime2() As Integer
            Get
                Return _custresponsetime2
            End Get
            Set(ByVal Value As Integer)
                _custresponsetime2 = Value
            End Set
        End Property

        Public Property custresponsetime3() As Integer
            Get
                Return _custresponsetime3
            End Get
            Set(ByVal Value As Integer)
                _custresponsetime3 = Value
            End Set
        End Property

        Public Property baiplresptime1() As Integer
            Get
                Return _baiplresptime1
            End Get
            Set(ByVal Value As Integer)
                _baiplresptime1 = Value
            End Set
        End Property

        Public Property baiplresptime2() As Integer
            Get
                Return _baiplresptime2
            End Get
            Set(ByVal Value As Integer)
                _baiplresptime2 = Value
            End Set
        End Property

        Public Property baiplresptime3() As Integer
            Get
                Return _baiplresptime3
            End Get
            Set(ByVal Value As Integer)
                _baiplresptime3 = Value
            End Set
        End Property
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
        Public Property FeederBranchId() As Integer
            Get
                Return _FeederBranchId
            End Get
            Set(ByVal Value As Integer)
                _FeederBranchId = Value
            End Set
        End Property
        Public Property Tranxmodelid() As Integer
            Get
                Return _Tranxmodelid
            End Get
            Set(ByVal value As Integer)
                _Tranxmodelid = value
            End Set
        End Property
        Public Property AvailableFrom() As String
            Get
                Return _availableFrom
            End Get
            Set(ByVal Value As String)
                _availableFrom = Value
            End Set
        End Property
        Public Property AvailableTo() As String
            Get
                Return _availableTo
            End Get
            Set(ByVal Value As String)
                _availableTo = Value
            End Set
        End Property
        Public Property AccessReasonId() As Integer
            Get
                Return _accessReasonid
            End Get
            Set(ByVal Value As Integer)
                _accessReasonid = Value
            End Set
        End Property

        Public Property SpokeLocid() As Integer
            Get
                Return _spokelocid
            End Get
            Set(ByVal Value As Integer)
                _spokelocid = Value
            End Set
        End Property
        Public Property insurancelimit() As Integer
            Get
                Return _insurancelimit
            End Get
            Set(ByVal Value As Integer)
                _insurancelimit = Value
            End Set
        End Property
#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetAtm() As AtmCollection
            Dim SqlQuery As String = "Select atmid,customerid,atmnumber,atmaddress,locationid,locationname,landmarkid,landmarkname,cityid,citycode,cityname,stateid,statusid,statusname,parentid,pincode,telephone,faxno,flmbranchid,flmbrachcode,flmbranchname,branchid,cashbranchcode,cashbranchname,routeid,routeno,responsezoneid,responsezone,responsetime1,responsetime2,responsetime3,baiplresptime1,baiplresptime3,baiplresptime2,distkmfrombranch,nearestatmid,nearestatmiddistkm,atmmodelseriesid,atmseries,atmmodel,atmmachinetypeid,atmmachinetype,networkid,networkcode,networkname,atmmanufacturerid,atmmanufacturercode,atmmanufacturer,techcompanyid,techcompanycode,techcompanyname,alarmcompanyid,alarmcompanycode,alarmcompanyname,alarm,machinesrno,atmsiteid,atmsitecode,atmsite,serviceid,timezoneid,timezone,servicetype,alert_monitored_cell,within_days,takeoverdate,effectivedate,remarks,customercode,customername,statecode,statename,zoneid,zonename,countryname,countrycode,countryid,atmmodelid,isdeleted,reasonid,reason,custatmnumber,onoffsite,stoptypeid,billtocustomerid,FeederBranchId,availableFrom,availableTo,accessreasonid,Tranxmodelid,glhead,spokelocationid ,isVaulting,MSPAccountNo  from V_Atm " & WhereClause & " " & OrderBy
            Return FillAtm(GetDataReader(SqlQuery), False)
        End Function

        Public Function Update_T_atm() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmnumber", atmnumber)
            sqlParams(1) = New SqlParameter("@open24x7", open24x7)
            sqlParams(2) = New SqlParameter("@availableFrom", AvailableFrom)
            sqlParams(3) = New SqlParameter("@availableTo", AvailableTo)
            sqlParams(4) = New SqlParameter("@accessreasonid", AccessReasonId)

            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Update_T_atm", sqlParams)
            RetValue = sqlParams(5).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function AtmRestricationTime() As AtmRestricationTimeCollection
            Dim SqlQuery As String = "Select atmid,atmnumber,open24x7,isnull(availableFrom,'00:00') availableFrom,isnull(availableTo,'00:00') availableTo,rejectedreasonid,ISNULL(AMPMFrom,'AM') AMPMFrom,ISNULL(AMPMTo,'AM')  AMPMTo  from V_AtmRestricationTime " & WhereClause
            Return FillAtmRestricationTime(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetAtmNw() As AtmCollection
            Dim SqlQuery As String = "Select atmid,customerid,atmnumber,atmaddress,locationid,locationname,landmarkid,landmarkname,cityid,citycode,cityname,stateid,statusid,statusname,parentid,pincode,telephone,faxno,flmbranchid,flmbrachcode,flmbranchname,branchid,cashbranchcode,cashbranchname,routeid,routeno,responsezoneid,responsezone,responsetime1,responsetime2,responsetime3,baiplresptime1,baiplresptime3,baiplresptime2,distkmfrombranch,nearestatmid,nearestatmiddistkm,atmmodelseriesid,atmseries,atmmodel,atmmachinetypeid,atmmachinetype,networkid,networkcode,networkname,atmmanufacturerid,atmmanufacturercode,atmmanufacturer,techcompanyid,techcompanycode,techcompanyname,alarmcompanyid,alarmcompanycode,alarmcompanyname,alarm,machinesrno,atmsiteid,atmsitecode,atmsite,serviceid,timezoneid,timezone,servicetype,alert_monitored_cell,within_days,takeoverdate,effectivedate,remarks,customercode,customername,statecode,statename,zoneid,zonename,countryname,countrycode,countryid,atmmodelid,isdeleted,reasonid,reason,custatmnumber,onoffsite,stoptypeid,billtocustomerid,FeederBranchId,availableFrom,availableTo,accessreasonid,IsClosed as IsOpen,Tranxmodelid,glhead,spokelocationid,isVaulting,MSPAccountNo,isRuleEnabled,TATRemarks,isvip,DBCheque,slacode ,groutingstatus,withinmunclimit,upsatsite,acatsite,ribbon,depositoryoption,upsmakeid,upssrno,noofac,isnull(bnacrmmachintype,'') bnacrmmachintype,isnull(journalprintertype,'') journalprintertype, isnull(recieptprinttype,'') recieptprinttype,isnull(insurancelimit,0) insurancelimit , isnull(servicingBranchID,0) servicingBranchID , ISNULL(ServiceingBranchGSTStateID,0) ServiceingBranchGSTStateID, ISNULL(swap_nonswap,0) swap_nonswap from  V_Atm " & WhereClause & " " & OrderBy

            Return FillAtmNW(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetAtmLW() As AtmLWCollection
            Dim SqlQuery As String = "select atmid,customerid,customername,cashbranchname,atmnumber,cashbranchid,flmbranchid,flmbranchname,atmsite,statusid,statusname from V_AtmLW " & WhereClause & " " & OrderBy
            Return FillAtmLW(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetAtmView() As SqlDataReader
            Dim Query As String = " Select * from V_AtmView " & WhereClause & " " & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetAtm(ByVal isPopulated As Boolean) As AtmCollection
            'atmid,customerid,atmnumber,atmaddress,locationid,locationname,landmarkid,landmarkname,cityid,citycode,cityname,stateid,statusid,statusname,parentid,pincode,telephone,faxno,flmbranchid,flmbrachcode,flmbranchname,branchid,cashbranchcode,cashbranchname,routeid,routeno,responsezoneid,responsezone,responsetime1,responsetime2,responsetime3,baiplresptime1,baiplresptime3,baiplresptime2,distkmfrombranch,nearestatmid,nearestatmiddistkm,atmmodelseriesid,atmseries,atmmodel,atmmachinetypeid,atmmachinetype,networkid,networkcode,networkname,atmmanufacturerid,atmmanufacturercode,atmmanufacturer,techcompanyid,techcompanycode,techcompanyname,alarmcompanyid,alarmcompanycode,alarmcompanyname,alarm,machinesrno,atmsiteid,atmsitecode,atmsite,serviceid,timezoneid,timezone,servicetype,alert_monitored_cell,within_days,takeoverdate,effectivedate,remarks,customercode,customername,statecode,statename,zoneid,zonename,countryname,countrycode,countryid,atmmodelid,isdeleted,reasonid,reason,customerids,ServiceCustomer,billtocustomerid,billtocustomer
            'Dim SqlQuery As String = "Select atmid,customerid,customercode,customername,atmnumber,atmaddress,locationid,locationname,landmarkid,landmarkname,stateid,statename,countryid,countryname,zoneid,zonename,cityid,cityname,statusid,statusname,pincode,telephone,faxno,flmbranchid,flmbranchname,branchid,cashbranchname,routeid,responsezoneid,distkmfrombranch,nearestatmid,nearestatmiddistkm,atmmodel,atmmachinetypeid,atmmachinetype,networkid,networkname,atmmanufacturerid,atmmanufacturer,techcompanyid,techcompanyname,alarmcompanyid,alarmcompanyname,alarm,machinesrno,atmsiteid,atmsite,serviceid,servicetype,timezoneid,timezone,alert_monitored_cell,within_days,takeoverdate,effectivedate,remarks,responsezone,baiplresptime1,baiplresptime2,baiplresptime3,atmmodelseriesid ,atmmodelid,reasonid,reason,customerid,billtocustomer from V_Atm " & WhereClause & " " & OrderBy
            Dim SqlQuery As String = "Select atmid,customerid,atmnumber,atmaddress,locationid,locationname,landmarkid,landmarkname,cityid,citycode,cityname,stateid,statusid,statusname,parentid,pincode,telephone,faxno,flmbranchid,flmbrachcode,flmbranchname,branchid,cashbranchcode,cashbranchname,routeid,routeno,responsezoneid,responsezone,responsetime1,responsetime2,responsetime3,baiplresptime1,baiplresptime3,baiplresptime2,distkmfrombranch,nearestatmid,nearestatmiddistkm,atmmodelseriesid,atmseries,atmmodel,atmmachinetypeid,atmmachinetype,networkid,networkcode,networkname,atmmanufacturerid,atmmanufacturercode,atmmanufacturer,techcompanyid,techcompanycode,techcompanyname,alarmcompanyid,alarmcompanycode,alarmcompanyname,alarm,machinesrno,atmsiteid,atmsitecode,atmsite,serviceid,timezoneid,timezone,servicetype,alert_monitored_cell,within_days,takeoverdate,effectivedate,remarks,customercode,customername,statecode,statename,zoneid,zonename,countryname,countrycode,countryid,atmmodelid,isdeleted,reasonid,reason,custatmnumber,onoffsite,stoptypeid,billtocustomerid,FeederBranchId,Tranxmodelid,glhead,spokelocationid,isVaulting,MSPAccountNo  from V_Atm " & WhereClause & " " & OrderBy
            Return FillAtm(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetAtmHandOver() As AtmCollection
            Dim SqlQuery As String = " select atmid,atmnumber from v_getAtmForHandedOver " & WhereClause & " " & OrderBy
            Return FillAtmHandOver(GetDataReader(SqlQuery), True)
        End Function
        Public Function GetAtmEditHandOver() As AtmCollection
            Dim SqlQuery As String = " select atmid,atmnumber from V_GetAtmForEditHandOver " & WhereClause & " " & OrderBy
            Return FillAtmHandOver(GetDataReader(SqlQuery), True)
        End Function
        Public Function FillAtmHandOver(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmCollection

            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Atm(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Atm(DataReader("atmid"), DataReader("atmnumber")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetAtmForRS() As DataSet
            Dim SqlQuery As String = "select * from  T_ATM " & WhereClause & " " & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function GetAtmforSearch() As DataSet
            Dim SqlQuery As String = "select * from  V_AtmForSearch " & WhereClause & " " & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function FillAtmLW(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmLWCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmLWCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Atm(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Atm(DataReader("atmid"), DataReader("customerid"), DataReader("customername"), DataReader("cashbranchname"), DataReader("atmnumber"), DataReader("cashbranchid"), DataReader("flmbranchid"), DataReader("flmbranchname"), DataReader("atmsite"), DataReader("statusid"), DataReader("statusname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillAtm(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Atm(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Atm(DataReader("atmid"), DataReader("customerid"), DataReader("atmnumber"), DataReader("atmaddress"), DataReader("locationid"), DataReader("locationname"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("stateid"), DataReader("statusid"), DataReader("statusname"), DataReader("parentid"), DataReader("pincode"), DataReader("telephone"), DataReader("faxno"), DataReader("flmbranchid"), DataReader("flmbrachcode"), DataReader("flmbranchname"), DataReader("branchid"), DataReader("cashbranchcode"), DataReader("cashbranchname"), DataReader("routeid"), DataReader("routeno"), DataReader("responsezoneid"), DataReader("responsezone"), DataReader("responsetime1"), DataReader("responsetime2"), DataReader("responsetime3"), DataReader("baiplresptime1"), DataReader("baiplresptime3"), DataReader("baiplresptime2"), DataReader("distkmfrombranch"), DataReader("nearestatmid"), DataReader("nearestatmiddistkm"), DataReader("atmmodelseriesid"), DataReader("atmseries"), DataReader("atmmodel"), DataReader("atmmachinetypeid"), DataReader("atmmachinetype"), DataReader("networkid"), DataReader("networkcode"), DataReader("networkname"), DataReader("atmmanufacturerid"), DataReader("atmmanufacturercode"), DataReader("atmmanufacturer"), DataReader("techcompanyid"), DataReader("techcompanycode"), DataReader("techcompanyname"), DataReader("alarmcompanyid"), DataReader("alarmcompanycode"), DataReader("alarmcompanyname"), DataReader("alarm"), DataReader("machinesrno"), DataReader("atmsiteid"), DataReader("atmsitecode"), DataReader("atmsite"), DataReader("serviceid"), DataReader("timezoneid"), DataReader("timezone"), DataReader("servicetype"), DataReader("alert_monitored_cell"), DataReader("within_days"), DataReader("takeoverdate"), DataReader("effectivedate"), DataReader("remarks"), DataReader("customercode"), DataReader("customername"), DataReader("statecode"), DataReader("statename"), DataReader("zoneid"), DataReader("zonename"), DataReader("countryname"), DataReader("countrycode"), DataReader("countryid"), DataReader("atmmodelid"), DataReader("isdeleted"), DataReader("reasonid"), DataReader("reason"), DataReader("custatmnumber"), DataReader("onoffsite"), DataReader("stoptypeid"), DataReader("billtocustomerid"), DataReader("FeederBranchId"), DataReader("Tranxmodelid"), DataReader("glhead"), DataReader("spokelocationid"), DataReader("MSPAccountNo"), DataReader("isVaulting")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillAtmRestricationTime(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmRestricationTimeCollection

            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmRestricationTimeCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Atm(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Atm(DataReader("atmid"), DataReader("atmnumber"), DataReader("open24x7"), DataReader("availableFrom"), DataReader("availableTo"), DataReader("rejectedreasonid"), DataReader("AMPMFrom"), DataReader("AMPMTo")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function FillAtmNW(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Atm(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    'DataReader("bnacrmmachintype"),
                    itmList.Add(New Atm(DataReader("atmid"), DataReader("customerid"), DataReader("atmnumber"), DataReader("atmaddress"), DataReader("locationid"), DataReader("locationname"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("stateid"), DataReader("statusid"), DataReader("statusname"), DataReader("parentid"), DataReader("pincode"), DataReader("telephone"), DataReader("faxno"), DataReader("flmbranchid"), DataReader("flmbrachcode"), DataReader("flmbranchname"), DataReader("branchid"), DataReader("cashbranchcode"), DataReader("cashbranchname"), DataReader("routeid"), DataReader("routeno"), DataReader("responsezoneid"), DataReader("responsezone"), DataReader("responsetime1"), DataReader("responsetime2"), DataReader("responsetime3"), DataReader("baiplresptime1"), DataReader("baiplresptime3"), DataReader("baiplresptime2"), DataReader("distkmfrombranch"), DataReader("nearestatmid"), DataReader("nearestatmiddistkm"), DataReader("atmmodelseriesid"), DataReader("atmseries"), DataReader("atmmodel"), DataReader("atmmachinetypeid"), DataReader("atmmachinetype"), DataReader("networkid"), DataReader("networkcode"), DataReader("networkname"), DataReader("atmmanufacturerid"), DataReader("atmmanufacturercode"), DataReader("atmmanufacturer"), DataReader("techcompanyid"), DataReader("techcompanycode"), DataReader("techcompanyname"), DataReader("alarmcompanyid"), DataReader("alarmcompanycode"), DataReader("alarmcompanyname"), DataReader("alarm"), DataReader("machinesrno"), DataReader("atmsiteid"), DataReader("atmsitecode"), DataReader("atmsite"), DataReader("serviceid"), DataReader("timezoneid"), DataReader("timezone"), DataReader("servicetype"), DataReader("alert_monitored_cell"), DataReader("within_days"), DataReader("takeoverdate"), DataReader("effectivedate"), DataReader("remarks"), DataReader("customercode"), DataReader("customername"), DataReader("statecode"), DataReader("statename"), DataReader("zoneid"), DataReader("zonename"), DataReader("countryname"), DataReader("countrycode"), DataReader("countryid"), DataReader("atmmodelid"), DataReader("isdeleted"), DataReader("reasonid"), DataReader("reason"), DataReader("custatmnumber"), DataReader("onoffsite"), DataReader("stoptypeid"), DataReader("billtocustomerid"), DataReader("FeederBranchId"), DataReader("AvailableFrom"), DataReader("AvailableTo"), DataReader("AccessReasonId"), DataReader("IsOpen"), DataReader("Tranxmodelid"), DataReader("glhead"), DataReader("spokelocationid"), DataReader("MSPAccountNo"), DataReader("isVaulting"), DataReader("isRuleEnabled"), DataReader("TATRemarks"), DataReader("isvip"), DataReader("DBCheque"), If(IsDBNull(DataReader("slacode")), "", DataReader("slacode")), DataReader("groutingstatus"), DataReader("withinmunclimit"), DataReader("upsatsite"), DataReader("acatsite"), DataReader("ribbon"), DataReader("depositoryoption"), DataReader("upsmakeid"), If(IsDBNull(DataReader("upssrno")), "", DataReader("upssrno")), DataReader("noofac"), DataReader("bnacrmmachintype"), DataReader("journalprintertype"), DataReader("recieptprinttype"), DataReader("insurancelimit"), DataReader("ServicingBranchID"), DataReader("ServiceingBranchGSTStateID"), DataReader("swap_nonswap")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer
            Dim sqlParams(79) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@bankid", bankid)
            'sqlParams(1) = New SqlParameter("@customerid", customerids)
            sqlParams(1) = New SqlParameter("@atmnumber", atmnumber)
            sqlParams(2) = New SqlParameter("@atmaddress", atmaddress)
            sqlParams(3) = New SqlParameter("@locationid", locationid)
            sqlParams(4) = New SqlParameter("@landmarkid", landmarkid)
            sqlParams(5) = New SqlParameter("@cityid", cityid)
            sqlParams(6) = New SqlParameter("@statusid", statusid)
            sqlParams(7) = New SqlParameter("@pincode", pincode)
            sqlParams(8) = New SqlParameter("@telephone", telephone)
            sqlParams(9) = New SqlParameter("@faxno", faxno)
            sqlParams(10) = New SqlParameter("@flmbranchid", flmbranchid)
            sqlParams(11) = New SqlParameter("@cashbranchid", cashbranchid)
            sqlParams(12) = New SqlParameter("@routeid", routeid)
            sqlParams(13) = New SqlParameter("@responsezoneid", responsezoneid)
            sqlParams(14) = New SqlParameter("@distkmfrombranch", distkmfrombranch)
            sqlParams(15) = New SqlParameter("@nearestatmid", nearestatmid)
            sqlParams(16) = New SqlParameter("@nearestatmiddistkm", nearestatmiddistkm)
            sqlParams(17) = New SqlParameter("@atmmodelseriesid", atmmodelseriesid)
            sqlParams(18) = New SqlParameter("@atmmachinetypeid", atmmachinetypeid)
            sqlParams(19) = New SqlParameter("@networkid", networkid)
            sqlParams(20) = New SqlParameter("@atmmanufacturerid", atmmanufacturerid)
            sqlParams(21) = New SqlParameter("@techcompanyid", techcompanyid)
            sqlParams(22) = New SqlParameter("@alarmcompanyid", alarmcompanyid)
            sqlParams(23) = New SqlParameter("@alarm", alarm)
            sqlParams(24) = New SqlParameter("@machinesrno", machinesrno)
            sqlParams(25) = New SqlParameter("@atmsiteid", atmsiteid)
            sqlParams(26) = New SqlParameter("@serviceid", serviceid)
            sqlParams(27) = New SqlParameter("@timezoneid", timezoneid)
            sqlParams(28) = New SqlParameter("@alert_monitored_cell", alert_monitored_cell)
            sqlParams(29) = New SqlParameter("@within_days", within_days)
            sqlParams(30) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlParams(31) = New SqlParameter("@effectivedate", takeoverdate)
            sqlParams(32) = New SqlParameter("@remarks", remarks)
            sqlParams(33) = New SqlParameter("@addedby", AddedBy)
            sqlParams(34) = New SqlParameter("@isapproved", isapproved)
            sqlParams(35) = New SqlParameter("@reasonid", reasonid)
            sqlParams(36) = New SqlParameter("@custatmnumber", custatmnumber)
            sqlParams(37) = New SqlParameter("@isatmtr", IsTransferedAtm)
            sqlParams(38) = New SqlParameter("@atmtrid", tratmid)
            sqlParams(39) = New SqlParameter("@onoffsite", onoffsite)
            sqlParams(40) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlParams(41) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(42) = New SqlParameter("@FeederBranchId", FeederBranchId)
            sqlParams(43) = New SqlParameter("@availableFrom", AvailableFrom)
            sqlParams(44) = New SqlParameter("@availableTo", AvailableTo)
            sqlParams(45) = New SqlParameter("@accessreasonid", AccessReasonId)
            sqlParams(46) = New SqlParameter("@IsOpen", IsOpen)
            sqlParams(47) = New SqlParameter("@Tranxmodelid", Tranxmodelid)
            sqlParams(48) = New SqlParameter("@GLHead", GLHead)
            sqlParams(49) = New SqlParameter("@SpokeLocId", SpokeLocid)
            sqlParams(50) = New SqlParameter("@IsVaulting", IsVaulting)
            sqlParams(51) = New SqlParameter("@MSPAcno", MSPAcno)
            sqlParams(52) = New SqlParameter("@IsRuleEnabled", IsRuleEnable)
            sqlParams(53) = New SqlParameter("@TATRemarks", TATRemarks)
            sqlParams(54) = New SqlParameter("@isvip", isVIP)
            sqlParams(55) = New SqlParameter("@DBCheque", DBCheque)
            sqlParams(56) = New SqlParameter("@slacode", SlaCode)
            sqlParams(57) = New SqlParameter("@stateid", stateid)
            sqlParams(58) = New SqlParameter("@groutingstatus", groutingstatus)
            sqlParams(59) = New SqlParameter("@withinmunclimit", withinmunclimit)
            sqlParams(60) = New SqlParameter("@upsatsite", upsatsite)
            sqlParams(61) = New SqlParameter("@acatsite", acatsite)
            sqlParams(62) = New SqlParameter("@ribbon", ribbon)
            sqlParams(63) = New SqlParameter("@depositoryoption", depositoryoption)
            sqlParams(64) = New SqlParameter("@upsmakeid", upsmakeid)
            sqlParams(65) = New SqlParameter("@upssrno", upssrno)
            sqlParams(66) = New SqlParameter("@noofac", noofac)
            sqlParams(67) = New SqlParameter("@journalprintertype", journalprintertype)
            sqlParams(68) = New SqlParameter("@recieptprinttype", recieptprinttype)
            sqlParams(69) = New SqlParameter("@bnacrmmachintype", bnacrmmachintype)
            sqlParams(70) = New SqlParameter("@bnacrmmachineType_PDA", bnacrmmachineType_PDA)
            sqlParams(71) = New SqlParameter("@bnacrmmachintype_display", bnacrmmachintype_display)
            sqlParams(72) = New SqlParameter("@noofmachinecounter_CRM", noofmachinecounter_CRM)
            sqlParams(73) = New SqlParameter("@insurancelimit", insurancelimit)
            sqlParams(74) = New SqlParameter("@GSTStateID", GSTStateID)
            sqlParams(75) = New SqlParameter("@ServiceingBranchID", ServiceingBranchID)
            sqlParams(76) = New SqlParameter("@ServiceingBranchGSTStateID", ServiceingBranchGSTStateID)
            sqlParams(77) = New SqlParameter("@swap_nonswap", Cassettype)
            sqlParams(78) = New SqlParameter("@datatbl", objDatatable)
            sqlParams(79) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAtm", sqlParams)
            RetValue = sqlParams(79).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function SaveLock() As Integer
            Dim sqlParams(17) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@lowerlock", lowerlock)
            sqlParams(2) = New SqlParameter("@uisupper", uisupper)
            sqlParams(3) = New SqlParameter("@ulocktypeid", ulocktypeid)
            sqlParams(4) = New SqlParameter("@ulocktypecode", ulocktypecode)
            sqlParams(5) = New SqlParameter("@uroute", uroute)
            sqlParams(6) = New SqlParameter("@uflm", uflm)
            sqlParams(7) = New SqlParameter("@userial", userial)
            sqlParams(8) = New SqlParameter("@lisupper", lisupper)
            sqlParams(9) = New SqlParameter("@llocktypeid", llocktypeid)
            sqlParams(10) = New SqlParameter("@llocktypecode", llocktypecode)
            sqlParams(11) = New SqlParameter("@lroute", lroute)
            sqlParams(12) = New SqlParameter("@lflm", lflm)
            sqlParams(13) = New SqlParameter("@lserial", lserial)
            sqlParams(14) = New SqlParameter("@remarks", remarks)
            sqlParams(15) = New SqlParameter("@addedby", AddedBy)
            sqlParams(16) = New SqlParameter("@Generation", llocktypeGen)
            sqlParams(17) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertLock", sqlParams)
            RetValue = sqlParams(17).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function UpdateLock() As Integer
            Dim sqlParams(17) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@lowerlock", lowerlock)
            sqlParams(2) = New SqlParameter("@uisupper", uisupper)
            sqlParams(3) = New SqlParameter("@ulocktypeid", ulocktypeid)
            sqlParams(4) = New SqlParameter("@ulocktypecode", ulocktypecode)
            sqlParams(5) = New SqlParameter("@uroute", uroute)
            sqlParams(6) = New SqlParameter("@uflm", uflm)
            sqlParams(7) = New SqlParameter("@userial", userial)
            sqlParams(8) = New SqlParameter("@lisupper", lisupper)
            sqlParams(9) = New SqlParameter("@llocktypeid", llocktypeid)
            sqlParams(10) = New SqlParameter("@llocktypecode", llocktypecode)
            sqlParams(11) = New SqlParameter("@lroute", lroute)
            sqlParams(12) = New SqlParameter("@lflm", lflm)
            sqlParams(13) = New SqlParameter("@lserial", lserial)
            sqlParams(14) = New SqlParameter("@remarks", remarks)
            sqlParams(15) = New SqlParameter("@addedby", AddedBy)
            sqlParams(16) = New SqlParameter("@Generation", llocktypeGen)
            sqlParams(17) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateLock", sqlParams)
            RetValue = sqlParams(17).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function AtmTransfer()
            Dim sqlParams(50) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@bankid", bankid)
            sqlParams(1) = New SqlParameter("@atmnumber", atmnumber)
            sqlParams(2) = New SqlParameter("@atmaddress", atmaddress)
            sqlParams(3) = New SqlParameter("@locationid", locationid)
            sqlParams(4) = New SqlParameter("@landmarkid", landmarkid)
            sqlParams(5) = New SqlParameter("@cityid", cityid)
            sqlParams(6) = New SqlParameter("@statusid", statusid)
            sqlParams(7) = New SqlParameter("@pincode", pincode)
            sqlParams(8) = New SqlParameter("@telephone", telephone)
            sqlParams(9) = New SqlParameter("@faxno", faxno)
            sqlParams(10) = New SqlParameter("@flmbranchid", flmbranchid)
            sqlParams(11) = New SqlParameter("@cashbranchid", cashbranchid)
            sqlParams(12) = New SqlParameter("@routeid", routeid)
            sqlParams(13) = New SqlParameter("@responsezoneid", responsezoneid)
            sqlParams(14) = New SqlParameter("@distkmfrombranch", distkmfrombranch)
            sqlParams(15) = New SqlParameter("@nearestatmid", nearestatmid)
            sqlParams(16) = New SqlParameter("@nearestatmiddistkm", nearestatmiddistkm)
            sqlParams(17) = New SqlParameter("@atmmodelseriesid", atmmodelseriesid)
            sqlParams(18) = New SqlParameter("@atmmachinetypeid", atmmachinetypeid)
            sqlParams(19) = New SqlParameter("@networkid", networkid)
            sqlParams(20) = New SqlParameter("@atmmanufacturerid", atmmanufacturerid)
            sqlParams(21) = New SqlParameter("@techcompanyid", techcompanyid)
            sqlParams(22) = New SqlParameter("@alarmcompanyid", alarmcompanyid)
            sqlParams(23) = New SqlParameter("@alarm", alarm)
            sqlParams(24) = New SqlParameter("@machinesrno", machinesrno)
            sqlParams(25) = New SqlParameter("@atmsiteid", atmsiteid)
            sqlParams(26) = New SqlParameter("@serviceid", serviceid)
            sqlParams(27) = New SqlParameter("@timezoneid", timezoneid)
            sqlParams(28) = New SqlParameter("@alert_monitored_cell", alert_monitored_cell)
            sqlParams(29) = New SqlParameter("@within_days", within_days)
            sqlParams(30) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlParams(31) = New SqlParameter("@effectivedate", takeoverdate)
            sqlParams(32) = New SqlParameter("@remarks", remarks)
            sqlParams(33) = New SqlParameter("@addedby", AddedBy)
            sqlParams(34) = New SqlParameter("@lowerlock", lowerlock)
            sqlParams(35) = New SqlParameter("@uisupper", uisupper)
            sqlParams(36) = New SqlParameter("@ulocktypeid", ulocktypeid)
            sqlParams(37) = New SqlParameter("@ulocktypecode", ulocktypecode)
            sqlParams(38) = New SqlParameter("@uroute", uroute)
            sqlParams(39) = New SqlParameter("@uflm", uflm)
            sqlParams(40) = New SqlParameter("@userial", userial)
            sqlParams(41) = New SqlParameter("@lisupper", lisupper)
            sqlParams(42) = New SqlParameter("@llocktypeid", llocktypeid)
            sqlParams(43) = New SqlParameter("@llocktypecode", llocktypecode)
            sqlParams(44) = New SqlParameter("@lroute", lroute)
            sqlParams(45) = New SqlParameter("@lflm", lflm)
            sqlParams(46) = New SqlParameter("@lserial", lserial)
            sqlParams(47) = New SqlParameter("@isapproved", isapproved)
            sqlParams(48) = New SqlParameter("@reasonid", reasonid)
            sqlParams(49) = New SqlParameter("@oldatmid", oldatmid)
            sqlParams(50) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_TransferAtm", sqlParams)
            RetValue = sqlParams(50).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Edit() As Integer
            Dim sqlParams(78) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@bankid", bankid)
            sqlParams(2) = New SqlParameter("@atmnumber", atmnumber)
            sqlParams(3) = New SqlParameter("@atmaddress", atmaddress)
            sqlParams(4) = New SqlParameter("@locationid", locationid)
            sqlParams(5) = New SqlParameter("@landmarkid", landmarkid)
            sqlParams(6) = New SqlParameter("@cityid", cityid)
            sqlParams(7) = New SqlParameter("@statusid", statusid)
            sqlParams(8) = New SqlParameter("@pincode", pincode)
            sqlParams(9) = New SqlParameter("@telephone", telephone)
            sqlParams(10) = New SqlParameter("@faxno", faxno)
            sqlParams(11) = New SqlParameter("@flmbranchid", flmbranchid)
            sqlParams(12) = New SqlParameter("@cashbranchid", cashbranchid)
            sqlParams(13) = New SqlParameter("@routeid", routeid)
            sqlParams(14) = New SqlParameter("@responsezoneid", responsezoneid)
            sqlParams(15) = New SqlParameter("@distkmfrombranch", distkmfrombranch)
            sqlParams(16) = New SqlParameter("@nearestatmid", nearestatmid)
            sqlParams(17) = New SqlParameter("@nearestatmiddistkm", nearestatmiddistkm)
            sqlParams(18) = New SqlParameter("@atmmodelseriesid", atmmodelseriesid)
            sqlParams(19) = New SqlParameter("@atmmachinetypeid", atmmachinetypeid)
            sqlParams(20) = New SqlParameter("@networkid", networkid)
            sqlParams(21) = New SqlParameter("@atmmanufacturerid", atmmanufacturerid)
            sqlParams(22) = New SqlParameter("@techcompanyid", techcompanyid)
            sqlParams(23) = New SqlParameter("@alarmcompanyid", alarmcompanyid)
            sqlParams(24) = New SqlParameter("@alarm", alarm)
            sqlParams(25) = New SqlParameter("@machinesrno", machinesrno)
            sqlParams(26) = New SqlParameter("@atmsiteid", atmsiteid)
            sqlParams(27) = New SqlParameter("@serviceid", serviceid)
            sqlParams(28) = New SqlParameter("@timezoneid", timezoneid)
            sqlParams(29) = New SqlParameter("@alert_monitored_cell", alert_monitored_cell)
            sqlParams(30) = New SqlParameter("@within_days", within_days)
            sqlParams(31) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlParams(32) = New SqlParameter("@effectivedate", takeoverdate)
            sqlParams(33) = New SqlParameter("@remarks", remarks)
            sqlParams(34) = New SqlParameter("@reasonid", reasonid)
            sqlParams(35) = New SqlParameter("@isapprove", isapproved)
            sqlParams(36) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(37) = New SqlParameter("@atmlowerlockid", atmlowerlockid)
            sqlParams(38) = New SqlParameter("@custatmnumber", custatmnumber)
            sqlParams(39) = New SqlParameter("@onoffsite", onoffsite)
            sqlParams(40) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlParams(41) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(42) = New SqlParameter("@FeederBranchId", FeederBranchId)
            sqlParams(43) = New SqlParameter("@availableFrom", AvailableFrom)
            sqlParams(44) = New SqlParameter("@availableTo", AvailableTo)
            sqlParams(45) = New SqlParameter("@accessreasonid", AccessReasonId)
            sqlParams(46) = New SqlParameter("@isOpen", IsOpen)
            sqlParams(47) = New SqlParameter("@Tranxmodelid", Tranxmodelid)
            sqlParams(48) = New SqlParameter("@glhead", GLHead)
            sqlParams(49) = New SqlParameter("@SpokeLocId", SpokeLocid)
            sqlParams(50) = New SqlParameter("@IsVaulting", IsVaulting)
            sqlParams(51) = New SqlParameter("@MSPAcno", MSPAcno)
            sqlParams(52) = New SqlParameter("@IsRuleEnabled", IsRuleEnable)
            sqlParams(53) = New SqlParameter("@TATRemarks", TATRemarks)
            sqlParams(54) = New SqlParameter("@isvip", isVIP)
            sqlParams(55) = New SqlParameter("@flag", flag)
            sqlParams(56) = New SqlParameter("@DBCheque", DBCheque)
            sqlParams(57) = New SqlParameter("@slacode", SlaCode)
            sqlParams(58) = New SqlParameter("@stateid", stateid)
            sqlParams(59) = New SqlParameter("@groutingstatus", groutingstatus)

            sqlParams(60) = New SqlParameter("@withinmunclimit", withinmunclimit)
            sqlParams(61) = New SqlParameter("@upsatsite", upsatsite)
            sqlParams(62) = New SqlParameter("@acatsite", acatsite)
            sqlParams(63) = New SqlParameter("@ribbon", ribbon)
            sqlParams(64) = New SqlParameter("@depositoryoption", depositoryoption)

            sqlParams(65) = New SqlParameter("@upsmakeid", upsmakeid)

            sqlParams(66) = New SqlParameter("@upssrno", upssrno)

            sqlParams(67) = New SqlParameter("@noofac", noofac)
            sqlParams(68) = New SqlParameter("@journalprintertype", journalprintertype)
            sqlParams(69) = New SqlParameter("@recieptprinttype", recieptprinttype)
            sqlParams(70) = New SqlParameter("@bnacrmmachintype", bnacrmmachintype)
            sqlParams(71) = New SqlParameter("@bnacrmmachineType_PDA", bnacrmmachineType_PDA)
            sqlParams(72) = New SqlParameter("@bnacrmmachintype_display", bnacrmmachintype_display)
            sqlParams(73) = New SqlParameter("@noofmachinecounter_CRM", noofmachinecounter_CRM)
            sqlParams(74) = New SqlParameter("@insurancelimit", insurancelimit)
            sqlParams(75) = New SqlParameter("@ServiceingBranchID", ServiceingBranchID)
            sqlParams(76) = New SqlParameter("@ServiceingBranchGSTStateID", ServiceingBranchGSTStateID)
            sqlParams(77) = New SqlParameter("@swap_nonswap", Cassettype)
            sqlParams(78) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAtm", sqlParams)
            RetValue = sqlParams(75).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmid", atmid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteAtm", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function GetAtmLevel() As Integer
            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmsiteid", atmsiteid)
            sqlparams(1) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlparams(2) = New SqlParameter("@bankid", bankid)
            sqlparams(3) = New SqlParameter("@atmid", atmid)
            sqlparams(4) = New SqlParameter("@action", action)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GenerateAtmLevel", sqlparams)
            retvalue = sqlparams(5).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function GetSlaCode() As DataSet

            Dim query As String = "select SLAtype from T_SLAmaster where billtocustomerid= " & billtocustomerid & " and servicecustomrid=" & customerids & " "

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)

        End Function

        Public Function Atmllevel() As DataSet

            Dim query As String = "select * from T_AtmLevel where atmid= '" & atmid & "'   "

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)

        End Function

        Public Function CheckFeederBranchUpdate() As Integer
            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@FeederBranchId", FeederBranchId)
            sqlparams(1) = New SqlParameter("@atmid", atmid)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckForFeederBranchUpdate", sqlparams)
            retvalue = sqlparams(2).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function GetLockStatus() As DataSet

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@AtmId", atmid)
            sqlparams(1) = New SqlParameter("@Flag", flag)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_checkLockStatus", sqlparams)


        End Function
    End Class
End Namespace