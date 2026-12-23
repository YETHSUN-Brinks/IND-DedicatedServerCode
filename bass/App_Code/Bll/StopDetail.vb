Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class StopDetail
        Inherits System.ComponentModel.Component
        Private _stopid As Integer
        Private _branchid As Integer
        Private _branchcode As String
        Private _branchname As String
        Private _distencekm As Double
        Private _stopname As String
        Private _locationaddres As String
        Private _landmarkid As Integer
        Private _landmarkname As String
        Private _cityid As Integer
        Private _citycode As String
        Private _cityname As String
        Private _srvicetypeid As Integer
        Private _servicetype As String
        Private _servicesubgroupid As Integer
        Private _servicesubgroup As String
        Private _servicegroupid As Integer
        Private _servicegroup As String
        Private _lobid As Integer
        Private _lob As String
        Private _pincode As String
        Private _phone As String
        Private _mobile As String
        Private _remarks As String
        Private _routeid As Integer
        Private _stateid As Integer
        Private _statecode As String
        Private _statename As String
        Private _locationname As String
        Private _locationid As Integer
        Private _customerid As Integer
        Private _customercode As String
        Private _customername As String
        Private _routeno As Integer
        Private _statusid As Integer
        Private _statusname As String
        Private _stopdesc As String
        Private _stoptypeid As Integer
        Private _customerunid As String
        Private _accountno As String
        Private _hierarchycode As String
        Private _responsezoneid As String
        Private _networkid As String
        Private _billtocustomerid As Integer
        Private _billtocustomer As String
        Private _AtmSiteId As Integer
        Private _ATmSiteIdName As String
        Private _takeoverdate As String
        Private _handoverdate As String
        Private _stopdetail_statusid As Integer
        Private _TOreasonid As Integer
        Private _TOreason As String
        Private _TOdate As String
        Private _TOaddedby As Integer
        Private _TOaddedon As String
        Private _TOapprovedby As Integer
        Private _TOapprovedon As String
        Private _TOrejectedid As Integer
        Private _TOrejectedreason As String
        Private _TOrejectedby As Integer
        Private _TOrejectedon As String
        Private _HOreasonid As Integer
        Private _HOreason As String
        Private _HOdate As String
        Private _HOaddedby As Integer
        Private _HOaddedon As String
        Private _HOapprovedby As Integer
        Private _HOapprovedon As String
        Private _HOrejectedid As Integer
        Private _HOrejectedreason As String
        Private _HOrejectedby As Integer
        Private _HOrejectedon As String
        Private _modifiedby As Integer
        Private _modifiedon As String
        Private _isdeleted As Integer
        Private _stopdetailid As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _newstatusid As Integer
        Private _changestopstatus As Integer
        Private _statusactive As Integer
        Private _isTOapproved As Integer
        Private _isHOapproved As Integer
        Private _ishandoverrequest As Integer
        Private _isApproved As Integer
        Private _isRejected As Integer
        Private _RollbackStatus As String


        



        'Private _pickupdate As String
        'Private _address As String
        'Private _countrycode As String
        'Private _countryname As String
        'Private _zoneid As Integer
        'Private _zonename As String
        'Private _faxno As String
        'Private _emailid As String
        'Private _countryid As Integer       
        'Private _addedby As Integer
        'Private _arrivaltime As String
        'Private _masterruncitid As String
        'Private _newstopname As String
        'Private _approvedby As Integer
        'Private _reasonid As Integer
        'Private _approvedon As String
        'Private _rejectedreason As String

        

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
        Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal distencekm As Double, ByVal stopname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal landmarkname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal srvicetypeid As Integer, ByVal servicetype As String, ByVal servicesubgroupid As Integer, ByVal servicesubgroup As String, ByVal servicegroupid As Integer, ByVal servicegroup As String, ByVal lobid As Integer, ByVal lob As String, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String, ByVal routeid As Integer, ByVal stateid As Integer, ByVal statecode As String, ByVal statename As String, ByVal locationname As String, ByVal locationid As Integer, ByVal customerid As Integer, ByVal customercode As String, ByVal customername As String, ByVal routeno As Integer, ByVal statusid As Integer, ByVal statusname As String, ByVal stopdesc As String, ByVal stoptypeid As Integer, ByVal customerunid As String, ByVal accountno As String, ByVal hierarchycode As String, ByVal resopnsezoneid As String, ByVal networkid As String, ByVal billtocustomerid As Integer, ByVal billtocustomer As String, ByVal Atmsiteid As Integer, ByVal Atmsite As String, ByVal takeoverdate As String, ByVal handoverdate As String, ByVal TOreasonid As Integer, ByVal TOreason As String, ByVal TOaddedby As Integer, ByVal TOaddedon As String, ByVal TOapprovedby As Integer, ByVal TOapprovedon As String, ByVal TOrejectedid As Integer, ByVal TOrejectedreason As String, ByVal TOrejectedby As Integer, ByVal TOrejectedon As String, ByVal HOreasonid As Integer, ByVal HOreason As String, ByVal HOaddedby As Integer, ByVal HOaddedon As String, ByVal HOapprovedby As Integer, ByVal HOapprovedon As String, ByVal HOrejectedid As Integer, ByVal HOrejectedreason As String, ByVal HOrejectedby As Integer, ByVal HOrejectedon As String, ByVal modifiedby As Integer, ByVal modifiedon As String, ByVal isdeleted As Integer, ByVal isTOapproved As Integer, ByVal isHOapproved As Integer, ByVal isApproved As Integer, ByVal isRejected As Integer, ByVal ishandoverrequest As Integer)
            _stopid = stopid
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _distencekm = distencekm
            _stopname = stopname
            _locationaddres = locationaddres
            _landmarkid = landmarkid
            _landmarkname = landmarkname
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
            _stateid = stateid
            _statecode = statecode
            _statename = statename
            _locationname = locationname
            _locationid = locationid
            _customerid = customerid
            _customercode = customercode
            _customername = customername
            _routeno = routeno
            _statusid = statusid
            _statusname = statusname
            _stopdesc = stopdesc
            _stoptypeid = stoptypeid
            _customerunid = customerunid
            _accountno = accountno
            _hierarchycode = hierarchycode
            _responsezoneid = resopnsezoneid
            _networkid = networkid
            _billtocustomerid = billtocustomerid
            _billtocustomer = billtocustomer
            _AtmSiteId = Atmsiteid
            _ATmSiteIdName = Atmsite
            _takeoverdate = takeoverdate
            _handoverdate = handoverdate
            _TOreasonid = TOreasonid
            _TOreason = TOreason
            _TOaddedby = TOaddedby
            _TOaddedon = TOaddedon
            _isTOapproved = isTOapproved
            _TOapprovedby = TOapprovedby
            _TOapprovedon = TOapprovedon
            _TOrejectedid = TOrejectedid
            _TOrejectedreason = TOrejectedreason
            _TOrejectedby = TOrejectedby
            _TOrejectedon = TOrejectedon
            _HOreasonid = HOreasonid
            _HOreason = HOreason
            _HOaddedby = HOaddedby
            _HOaddedon = HOaddedon
            _isHOapproved = isHOapproved
            _HOapprovedby = HOapprovedby
            _HOapprovedon = HOapprovedon
            _HOrejectedid = HOrejectedid
            _HOrejectedreason = HOrejectedreason
            _HOrejectedby = HOrejectedby
            _HOrejectedon = HOrejectedon
            _modifiedby = modifiedby
            _modifiedon = modifiedon
            _isdeleted = isdeleted
            _isApproved = isApproved
            _isRejected = isRejected
            _ishandoverrequest = ishandoverrequest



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
       
        Public Property RollbackStatus() As String
            Get
                Return _RollbackStatus
            End Get
            Set(ByVal value As String)
                _RollbackStatus = value
            End Set
        End Property
        Public Property isApproved() As Integer
            Get
                Return _isApproved
            End Get
            Set(ByVal value As Integer)
                _isApproved = value
            End Set
        End Property
        Public Property isRejected() As Integer
            Get
                Return _isRejected
            End Get
            Set(ByVal value As Integer)
                _isRejected = value
            End Set
        End Property
        Public Property isHandOverRequest() As Integer
            Get
                Return _ishandoverrequest
            End Get
            Set(ByVal value As Integer)
                _ishandoverrequest = value
            End Set
        End Property
        Public Property IsTOapproved() As Integer
            Get
                Return _isTOapproved
            End Get
            Set(ByVal value As Integer)
                _isTOapproved = value
            End Set
        End Property
        Public Property IsHOapproved() As Integer
            Get
                Return _isHOapproved
            End Get
            Set(ByVal value As Integer)
                _isHOapproved = value
            End Set
        End Property
        Public Property StatusActive() As Integer
            Get
                Return _statusactive
            End Get
            Set(ByVal value As Integer)
                _statusactive = value
            End Set
        End Property
        Public Property ChangeStopStatus() As Integer
            Get
                Return _changestopstatus
            End Get
            Set(ByVal value As Integer)
                _changestopstatus = value
            End Set
        End Property
        Public Property NewStatusID() As Integer
            Get
                Return _newstatusid
            End Get
            Set(ByVal value As Integer)
                _newstatusid = value
            End Set
        End Property
        Public Property StopDetailID() As Integer
            Get
                Return _stopdetailid
            End Get
            Set(ByVal value As Integer)
                _stopdetailid = value
            End Set
        End Property
        Public Property IsDeleted() As Integer
            Get
                Return _isdeleted
            End Get
            Set(ByVal value As Integer)
                _isdeleted = value
            End Set
        End Property
        Public Property ModifiedOn() As String
            Get
                Return _modifiedon
            End Get
            Set(ByVal value As String)
                _modifiedon = value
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
        Public Property StopDetail_StatusId() As Integer
            Get
                Return _stopdetail_statusid
            End Get
            Set(ByVal value As Integer)
                _stopdetail_statusid = value
            End Set
        End Property
        Public Property TOreasonid() As Integer
            Get
                Return _TOreasonid
            End Get
            Set(ByVal value As Integer)
                _TOreasonid = value
            End Set
        End Property
        Public Property TOreason() As String
            Get
                Return _TOreason
            End Get
            Set(ByVal value As String)
                _TOreason = value
            End Set
        End Property
        Public Property TOdate() As String
            Get
                Return _TOdate
            End Get
            Set(ByVal value As String)
                _TOdate = value
            End Set
        End Property
        Public Property TOaddedby() As Integer
            Get
                Return _TOaddedby
            End Get
            Set(ByVal value As Integer)
                _TOaddedby = value
            End Set
        End Property
        Public Property TOaddedon() As String
            Get
                Return _TOaddedon
            End Get
            Set(ByVal value As String)
                _TOaddedon = value
            End Set
        End Property
        Public Property TOapprovedby() As Integer
            Get
                Return _TOapprovedby
            End Get
            Set(ByVal value As Integer)
                _TOapprovedby = value
            End Set
        End Property

        Public Property TOapprovedon() As String
            Get
                Return _TOapprovedon
            End Get
            Set(ByVal value As String)
                _TOapprovedon = value
            End Set
        End Property
        Public Property TOrejectedid() As Integer
            Get
                Return _TOrejectedid
            End Get
            Set(ByVal value As Integer)
                _TOrejectedid = value
            End Set
        End Property
        Public Property TOrejectedreason() As String
            Get
                Return _TOrejectedreason
            End Get
            Set(ByVal value As String)
                _TOrejectedreason = value
            End Set
        End Property
        Public Property TOrejectedby() As Integer
            Get
                Return _TOrejectedby
            End Get
            Set(ByVal value As Integer)
                _TOrejectedby = value
            End Set
        End Property
        Public Property TOrejectedon() As String
            Get
                Return _TOrejectedon
            End Get
            Set(ByVal value As String)
                _TOrejectedon = value
            End Set
        End Property
        Public Property HOreasonid() As Integer
            Get
                Return _HOreasonid
            End Get
            Set(ByVal value As Integer)
                _HOreasonid = value
            End Set
        End Property
        Public Property HOreason() As String
            Get
                Return _HOreason
            End Get
            Set(ByVal value As String)
                _HOreason = value
            End Set
        End Property
        Public Property HOdate() As String
            Get
                Return _HOdate
            End Get
            Set(ByVal value As String)
                _HOdate = value
            End Set
        End Property
        Public Property HOaddedby() As Integer
            Get
                Return _HOaddedby
            End Get
            Set(ByVal value As Integer)
                _HOaddedby = value
            End Set
        End Property
        Public Property HOaddedon() As String
            Get
                Return _HOaddedon
            End Get
            Set(ByVal value As String)
                _HOaddedon = value
            End Set
        End Property
        Public Property HOapprovedby() As Integer
            Get
                Return _HOapprovedby
            End Get
            Set(ByVal value As Integer)
                _HOapprovedby = value
            End Set
        End Property

        Public Property HOapprovedon() As String
            Get
                Return _HOapprovedon
            End Get
            Set(ByVal value As String)
                _HOapprovedon = value
            End Set
        End Property
        Public Property HOrejectedid() As Integer
            Get
                Return _HOrejectedid
            End Get
            Set(ByVal value As Integer)
                _HOrejectedid = value
            End Set
        End Property
        Public Property HOrejectedreason() As String
            Get
                Return _HOrejectedreason
            End Get
            Set(ByVal value As String)
                _HOrejectedreason = value
            End Set
        End Property
        Public Property HOrejectedby() As Integer
            Get
                Return _HOrejectedby
            End Get
            Set(ByVal value As Integer)
                _HOrejectedby = value
            End Set
        End Property
        Public Property HOrejectedon() As String
            Get
                Return _HOrejectedon
            End Get
            Set(ByVal value As String)
                _HOrejectedon = value
            End Set
        End Property
        Public Property CustomerCode() As String
            Get
                Return _customercode
            End Get
            Set(ByVal value As String)
                _customercode = value
            End Set
        End Property

        'Public Property ReasonId() As Integer
        '    Get
        '        Return _reasonid
        '    End Get
        '    Set(ByVal value As Integer)
        '        _reasonid = value
        '    End Set
        'End Property
        'Public Property ApprovedOn() As String
        '    Get
        '        Return _approvedon
        '    End Get
        '    Set(ByVal value As String)
        '        _approvedon = value
        '    End Set
        'End Property
        'Public Property RejectedReason() As String
        '    Get
        '        Return _rejectedreason
        '    End Get
        '    Set(ByVal value As String)
        '        _rejectedreason = value
        '    End Set
        'End Property

        'Public Property ApprovedBy() As Integer
        '    Get
        '        Return _approvedby
        '    End Get
        '    Set(ByVal value As Integer)
        '        _approvedby = value
        '    End Set
        'End Property

        'Public Property NewStopName() As String
        '    Get
        '        Return _newstopname
        '    End Get
        '    Set(ByVal value As String)
        '        _newstopname = value
        '    End Set
        'End Property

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

        'Public Property pickupdate() As String
        '    Get
        '        Return _pickupdate
        '    End Get
        '    Set(ByVal value As String)
        '        _pickupdate = value
        '    End Set
        'End Property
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
        'Public Property Arrivaltime() As String
        '    Get
        '        Return _arrivaltime
        '    End Get
        '    Set(ByVal Value As String)
        '        _arrivaltime = Value
        '    End Set
        'End Property
        'Public Property Masterruncitid() As String
        '    Get
        '        Return _masterruncitid
        '    End Get
        '    Set(ByVal Value As String)
        '        _masterruncitid = Value
        '    End Set
        'End Property
        Public Property stoptypeid() As Integer
            Get
                Return _stoptypeid

            End Get
            Set(ByVal Value As Integer)
                _stoptypeid = Value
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
        'Public Property address() As String
        '    Get
        '        Return _address

        '    End Get
        '    Set(ByVal Value As String)
        '        _address = Value
        '    End Set
        'End Property
        'Public Property countryid() As Integer
        '    Get
        '        Return _countryid
        '    End Get
        '    Set(ByVal Value As Integer)
        '        _countryid = Value
        '    End Set
        'End Property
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
        'Public Property countrycode() As String
        '    Get
        '        Return _countrycode

        '    End Get
        '    Set(ByVal Value As String)
        '        _countrycode = Value
        '    End Set
        'End Property
        'Public Property countryname() As String
        '    Get
        '        Return _countryname

        '    End Get
        '    Set(ByVal Value As String)
        '        _countryname = Value
        '    End Set
        'End Property
        'Public Property zoneid() As Integer
        '    Get
        '        Return _zoneid
        '    End Get
        '    Set(ByVal Value As Integer)
        '        _zoneid = Value
        '    End Set
        'End Property
        'Public Property zonename() As String
        '    Get
        '        Return _zonename

        '    End Get
        '    Set(ByVal Value As String)
        '        _zonename = Value
        '    End Set
        'End Property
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
        'Public Property faxno() As String
        '    Get
        '        Return _faxno

        '    End Get
        '    Set(ByVal Value As String)
        '        _faxno = Value
        '    End Set
        'End Property
        'Public Property emailid() As String
        '    Get
        '        Return _emailid
        '    End Get
        '    Set(ByVal Value As String)
        '        _emailid = Value
        '    End Set
        'End Property
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'remarks
        'Public Property AddedBy() As Integer
        '    Get
        '        Return _addedby
        '    End Get
        '    Set(ByVal Value As Integer)
        '        _addedby = Value
        '    End Set
        'End Property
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


#End Region

        Public Function GetStopDetail(ByVal isPopulated As Boolean) As StopsCollection
            Dim SqlQuery As String = "select stopid,branchid,branchcode,branchname,distencekm,stopname,locationaddres,landmarkid,landmarkname,cityid,citycode,cityname,srvicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,lobid,lob,pincode,phone,mobile,remarks,routeid,statename,stateid,statecode,locationname,locationid,customerid,customercode,customername,routeno,statusid,statusname,stopdesc,stoptypeid,customerunid,accountno,hierarchycode,responsezoneid,networkid,billtocustomerid,billtocustomer,atmsiteid,atmsite,takeoverdate,handoverdate,TOreasonid,TOreason,TOaddedby,TOaddedon,TOapprovedby,TOapprovedon,TOrejectedid,TOrejectreason,TOrejectedby,TOrejectedon,HOreasonid,HOreason,HOaddedby,HOaddedon,HOapprovedby,HOapprovedon,HOrejectedid,HOrejectreason,HOrejectedby,HOrejectedon,modifiedby,modifiedon,isdeleted,istoapproved,ishoapproved,isapproved,isrejected,ishandoverrequest from V_StopDetail " & WhereClause & OrderBy
            Return FillStopDetail(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function FillStopDetail(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopsCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New StopDetail(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New StopDetail(DataReader("stopid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("distencekm"), DataReader("stopname"), DataReader("locationaddres"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("srvicetypeid"), DataReader("servicetype"), DataReader("servicesubgroupid"), DataReader("servicesubgroup"), DataReader("servicegroupid"), DataReader("servicegroup"), DataReader("lobid"), DataReader("lob"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("remarks"), DataReader("routeid"), DataReader("stateid"), DataReader("statecode"), DataReader("statename"), DataReader("locationname"), DataReader("locationid"), DataReader("customerid"), DataReader("customercode"), DataReader("customername"), DataReader("routeno"), DataReader("statusid"), DataReader("statusname"), DataReader("stopdesc"), DataReader("stoptypeid"), DataReader("customerunid"), DataReader("accountno"), DataReader("hierarchycode"), DataReader("responsezoneid"), DataReader("networkid"), DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("atmsiteid"), DataReader("atmsite"), DataReader("takeoverdate"), DataReader("handoverdate"), DataReader("TOreasonid"), DataReader("TOreason"), DataReader("TOaddedby"), DataReader("TOaddedon"), DataReader("TOapprovedby"), DataReader("TOapprovedon"), DataReader("TOrejectedid"), DataReader("TOrejectreason"), DataReader("TOrejectedby"), DataReader("TOrejectedon"), DataReader("HOreasonid"), DataReader("HOreason"), DataReader("HOaddedby"), DataReader("HOaddedon"), DataReader("HOapprovedby"), DataReader("HOapprovedon"), DataReader("HOrejectedid"), DataReader("HOrejectreason"), DataReader("HOrejectedby"), DataReader("HOrejectedon"), DataReader("modifiedby"), DataReader("modifiedon"), DataReader("isdeleted"), DataReader("isTOapproved"), DataReader("isHOapproved"), DataReader("isApproved"), DataReader("isRejected"), DataReader("ishandoverrequest")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function ApproveTO() As Integer
            Dim sqlparams(4) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@newstatusid", NewStatusID)
            sqlparams(2) = New SqlParameter("@statusid", statusid)
            sqlparams(3) = New SqlParameter("@TOapprovedby", TOapprovedby)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ApproveStopTakenOver", sqlparams)
            retvalue = sqlparams(4).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        

        Public Function RejectTO() As Integer
            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@TOrejectedid", TOrejectedid)
            sqlparams(2) = New SqlParameter("@newstatusid", NewStatusID)
            sqlparams(3) = New SqlParameter("@statusid", statusid)
            sqlparams(4) = New SqlParameter("@TOrejectedby", TOrejectedby)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RejectStopTakenOver", sqlparams)
            retvalue = sqlparams(5).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function ApproveHO() As Integer
            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@newstatusid", NewStatusID)
            sqlparams(2) = New SqlParameter("@statusid", statusid)
            sqlparams(3) = New SqlParameter("@statusactive", StatusActive)
            sqlparams(4) = New SqlParameter("@HOapprovedby", HOapprovedby)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ApproveStopHandOver", sqlparams)
            retvalue = sqlparams(5).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function RejectHO() As Integer
            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@newstatusid", NewStatusID)
            sqlparams(2) = New SqlParameter("@statusid", statusid)
            sqlparams(3) = New SqlParameter("@statusactive", StatusActive)
            sqlparams(4) = New SqlParameter("@HOrejectedid", HOrejectedid)
            sqlparams(5) = New SqlParameter("@HOrejectedby", HOrejectedby)
            sqlparams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RejectStopHandOver", sqlparams)
            retvalue = sqlparams(6).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function RollBackStop() As Integer
            Dim sqlparams(9) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@newstatusid", NewStatusID)
            sqlparams(2) = New SqlParameter("@statusid", statusid)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@isapproved", isApproved)
            sqlparams(5) = New SqlParameter("@isrejected", isRejected)
            sqlparams(6) = New SqlParameter("@ishandoverrequest", isHandOverRequest)
            sqlparams(7) = New SqlParameter("@HOdate", HOdate)
            sqlparams(8) = New SqlParameter("@RollbackStatus", RollbackStatus)
            sqlparams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RollbackStop", sqlparams)
            retvalue = sqlparams(9).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function AddHO() As Integer
            Dim sqlparams(7) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@HOdate", HOdate)
            sqlparams(2) = New SqlParameter("@newstatusid", NewStatusID)
            sqlparams(3) = New SqlParameter("@statusid", statusid)
            sqlparams(4) = New SqlParameter("@HOreasonid", HOreasonid)
            sqlparams(5) = New SqlParameter("@HOaddedby", HOaddedby)
            sqlparams(6) = New SqlParameter("@isApproved", isApproved)
            sqlparams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertStopHandOver", sqlparams)
            retvalue = sqlparams(7).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function EditHO() As Integer
            Dim sqlparams(9) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@HOdate", HOdate)
            sqlparams(2) = New SqlParameter("@newstatusid", NewStatusID)
            sqlparams(3) = New SqlParameter("@statusid", statusid)
            sqlparams(4) = New SqlParameter("@HOreasonid", HOreasonid)
            sqlparams(5) = New SqlParameter("@Modifiedby", ModifiedBy)
            sqlparams(6) = New SqlParameter("@HOapprovedby", HOapprovedby)
            sqlparams(7) = New SqlParameter("@isapproved", isApproved)
            sqlparams(8) = New SqlParameter("@statusactive", StatusActive)
            sqlparams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateStopHandOver", sqlparams)
            retvalue = sqlparams(9).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function Delete() As Integer
            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@statusid", statusid)
            sqlparams(2) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteStop", sqlparams)
            retvalue = sqlparams(3).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function Stopshandover() As DataSet
            Dim sqlparams(3) As SqlParameter
            sqlparams(0) = New SqlParameter("@stopname", stopname)
            sqlparams(1) = New SqlParameter("@statusid", statusid)
            sqlparams(2) = New SqlParameter("@takeoverdate", takeoverdate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_StopsHandover", sqlparams)

        End Function

        Public Function UpdtaeStopshandover() As Integer
            Dim sqlparams(7) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@statusid", statusid)
            sqlparams(2) = New SqlParameter("@takeoverdate", takeoverdate)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@inremarks", remarks)
            sqlparams(5) = New SqlParameter("@rejectreasonid", isRejected)
            sqlparams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_UpdateStopsHandover", sqlparams)
            retvalue = sqlparams(6).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function Stopsemail() As DataSet
            Dim SqlQuery As String = "select * from T_Stopsemailconfiguration" & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function

        Public Function stopstakeover() As DataSet

            Dim SqlQuery As String = "select * from V_StopsforApprove " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function





    End Class
End Namespace