Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class branchemployees
        Inherits System.ComponentModel.Component

        Private _employeeid As String
        Private _employeetypeid As String
        Private _branchid As String
        Private _parentid As Integer
        Private _employeecode As String
        Private _fname As String
        Private _lname As String
        Private _statusid As String
        Private _remarks As String
        Private _employeetype As String
        Private _branchcode As String
        Private _branchname As String
        Private _statusname As String
        Private _personalno As String
        Private _mname As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _isapproved As Integer
        Private _approvedby As Integer
        Private _isrejected As Integer
        Private _isrejectedid As Integer
        Private _rejectedreason As String
        Private _firstname As String
        Private _dateofbirth As String
        Private _dateofjoin As String
        Private _agencyid As Integer
        'Added By Chetan 18-May-2007
        Private _isterminate As Integer
        Private _isterminatereject As Integer
        Private _terminatereasonid As Integer
        Private _dateofterminate As String
        Private _terminateremarks As String
        Private _isapprovedterminate As Integer
        Private _terminaterejectreasonid As Integer
        Private _terminateapprovedby As Integer
        Private _designation As String

        Private _EmployeeRollType As String
        Private _IsGADRequired As Integer
        Private _APACUSerAccountId As String

        'For eCall
        Private _flmcallid As String
        Private _atmid As String
        Private _atmnumber As String
        Private _custatmnumber As String
        Private _notifytime As String
        Private _dispatchtime As String

        'For eRoute
        Private _rundate As String
        Private _runno As String
        Private _stopname As String
        Private _servicetype As String
        Private _ldate As Integer

        Private _flg As Integer

        'For MR Employee
        Private _masterrunid As Integer
        Private _empposition As String
        Private _oldatmofficerid As Integer
        Private _newatmofficerid As Integer

        Private _isatmorole As Boolean
        Private _isgunmanrole As Boolean
        Private _isloaderrole As Boolean
        Private _isdriverrole As Boolean
        Private _issorterrole As Boolean
        Private _ismisrole As Boolean
        Private _isVaultOfficer As Boolean
        Private _isCashier As Boolean
        Private _isohthersrole As Boolean
        Private _isnarole As Boolean
        Private _IsUnArmedRole As Boolean
	Private _Isauditor As Boolean

        Private _ismhlock As Boolean
        Private _issnglock As Boolean
        Private _manual As Boolean
        Private _empname As String
        Private _reason As String
        Private _emproletype As String
        Private _agencyname As String
        Private _LastWorkDate As String
        Private _RouteId As String
        Private _VehicleNo As String
        Private _role As String
        Private _fullnamecode As String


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
        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal rejectedreason As String, ByVal dateofbirth As String, ByVal dateofjoin As String, ByVal parentid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal terminatereasonid As Integer, ByVal terminateremarks As String, ByVal dateofterminate As String, ByVal isapprovedterminate As Integer, ByVal terminaterejectreasonid As Integer) ', ByVal EmployeeRollType As String
            _employeeid = employeeid            '1
            _employeetypeid = employeetypeid    '2
            _branchid = branchid                '3
            _employeecode = employeecode        '4
            _fname = fname                      '5
            _lname = lname                      '6
            _statusid = statusid                '7 
            _remarks = remarks                  '8
            _employeetype = employeetype        '9
            _branchcode = branchcode            '10
            _branchname = branchname            '11
            _statusname = statusname            '12
            _personalno = personalno            '13
            _mname = mname                      '14
            _isapproved = IIf(isapproved, 1, 0) '15
            _isrejected = IIf(isrejected, 1, 0) '16
            _isrejectedid = isrejectedid        '17
            _rejectedreason = rejectedreason    '18
            _dateofbirth = dateofbirth          '19
            _dateofjoin = dateofjoin            '20
            _parentid = parentid                '21

            'Added by chetan 21-May-2007
            _isterminate = IIf(isterminate, 1, 0)                   '22
            _isterminatereject = IIf(isterminatereject, 1, 0)       '23
            _terminatereasonid = terminatereasonid                  '24
            _dateofterminate = dateofterminate                      '25
            _terminateremarks = terminateremarks                    '26
            _isapprovedterminate = IIf(isapprovedterminate, 1, 0)   '27
            _terminaterejectreasonid = terminaterejectreasonid      '28


        End Sub
        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal firstname As String, ByVal approvedby As Integer, ByVal dateofbirth As String, ByVal dateofjoin As String, ByVal parentid As Integer)
            _employeeid = employeeid            '1
            _employeetypeid = employeetypeid    '2
            _branchid = branchid                '3
            _employeecode = employeecode        '4
            _fname = fname                      '5
            _lname = lname                      '6
            _statusid = statusid                '7
            _remarks = remarks                  '8
            _employeetype = employeetype        '9
            _branchcode = branchcode            '10
            _branchname = branchname            '11
            _statusname = statusname            '12
            _personalno = personalno            '13
            _mname = mname                      '14
            _isapproved = IIf(isapproved, 1, 0) '15
            _isrejected = IIf(isrejected, 1, 0) '16
            _isrejectedid = isrejectedid        '17
            _firstname = firstname              '18
            _approvedby = approvedby            '19
            _dateofbirth = dateofbirth          '20
            _dateofjoin = dateofjoin            '21
            _parentid = parentid                '22
        End Sub
        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal firstname As String, ByVal approvedby As Integer, ByVal dateofbirth As String, ByVal dateofjoin As String, ByVal parentid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal terminatereasonid As Integer, ByVal dateofterminate As String, ByVal terminateremarks As String, ByVal isapprovedterminate As Integer, ByVal terminaterejectreasonid As Integer, ByVal designation As String, ByVal isatmorole As Boolean, ByVal isgunmanrole As Boolean, ByVal isdriverrole As Boolean, ByVal isloaderrole As Boolean, ByVal isnarole As Boolean, ByVal agencyid As Integer, ByVal EmployeeRollType As String, ByVal IsGADRequired As Integer, ByVal APACUSerAccountId As String, ByVal isVaultOfficer As Boolean, ByVal isCashier As Boolean)
            _employeeid = employeeid            '1
            _employeetypeid = employeetypeid    '2
            _branchid = branchid                '3
            _employeecode = employeecode        '4
            _fname = fname                      '5
            _lname = lname                      '6
            _statusid = statusid                '7
            _remarks = remarks                  '8
            _employeetype = employeetype        '9
            _branchcode = branchcode            '10
            _branchname = branchname            '11
            _statusname = statusname            '12
            _personalno = personalno            '13
            _mname = mname                      '14
            _isapproved = IIf(isapproved, 1, 0) '15
            _isrejected = IIf(isrejected, 1, 0) '16
            _isrejectedid = isrejectedid        '17
            _firstname = firstname              '18
            _approvedby = approvedby            '19
            _dateofbirth = dateofbirth          '20
            _dateofjoin = dateofjoin            '21
            _parentid = parentid                '22

            'Added by chetan 21-May-2007
            _isterminate = IIf(isterminate, 1, 0)                   '23
            _isterminatereject = IIf(isterminatereject, 1, 0)       '24
            _terminatereasonid = terminatereasonid                  '25
            _dateofterminate = dateofterminate                      '26
            _terminateremarks = terminateremarks                    '27
            _isapprovedterminate = IIf(isapprovedterminate, 1, 0)   '28
            _terminaterejectreasonid = terminaterejectreasonid      '29
            _designation = designation                              '30
            _isatmorole = isatmorole                                '31
            _isgunmanrole = isgunmanrole                            '32
            _isdriverrole = isdriverrole                            '33
            _isloaderrole = isloaderrole                            '34
            _isnarole = isnarole
            _agencyid = agencyid '35
            _EmployeeRollType = EmployeeRollType  '36
            _IsGADRequired = IsGADRequired '37
            _APACUSerAccountId = APACUSerAccountId '38
            '' Added on 25-12-21
            _isVaultOfficer = isVaultOfficer '39
            _isCashier = isCashier '40
        End Sub
        Public Sub New(ByVal agencyname As String, ByVal role As String, ByVal isMISrole As Boolean, ByVal isothersrole As Boolean, ByVal issorterrole As Boolean, ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal firstname As String, ByVal approvedby As Integer, ByVal dateofbirth As String, ByVal dateofjoin As String, ByVal parentid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal terminatereasonid As Integer, ByVal dateofterminate As String, ByVal terminateremarks As String, ByVal isapprovedterminate As Integer, ByVal terminaterejectreasonid As Integer, ByVal designation As String, ByVal isatmorole As Boolean, ByVal isgunmanrole As Boolean, ByVal isdriverrole As Boolean, ByVal isloaderrole As Boolean, ByVal isnarole As Boolean, ByVal agencyid As Integer, ByVal EmployeeRollType As String, ByVal IsGADRequired As Integer, ByVal APACUSerAccountId As String, ByVal isVaultOfficer As Boolean, ByVal isCashier As Boolean)
            _agencyname = agencyname
            _role = role
            _ismisrole = isMISrole
            _isohthersrole = isothersrole
            _issorterrole = issorterrole
            _employeeid = employeeid            '1
            _employeetypeid = employeetypeid    '2
            _branchid = branchid                '3
            _employeecode = employeecode        '4
            _fname = fname                      '5
            _lname = lname                      '6
            _statusid = statusid                '7
            _remarks = remarks                  '8
            _employeetype = employeetype        '9
            _branchcode = branchcode            '10
            _branchname = branchname            '11
            _statusname = statusname            '12
            _personalno = personalno            '13
            _mname = mname                      '14
            _isapproved = IIf(isapproved, 1, 0) '15
            _isrejected = IIf(isrejected, 1, 0) '16
            _isrejectedid = isrejectedid        '17
            _firstname = firstname              '18
            _approvedby = approvedby            '19
            _dateofbirth = dateofbirth          '20
            _dateofjoin = dateofjoin            '21
            _parentid = parentid                '22

            'Added by chetan 21-May-2007
            _isterminate = IIf(isterminate, 1, 0)                   '23
            _isterminatereject = IIf(isterminatereject, 1, 0)       '24
            _terminatereasonid = terminatereasonid                  '25
            _dateofterminate = dateofterminate                      '26
            _terminateremarks = terminateremarks                    '27
            _isapprovedterminate = IIf(isapprovedterminate, 1, 0)   '28
            _terminaterejectreasonid = terminaterejectreasonid      '29
            _designation = designation                              '30
            _isatmorole = isatmorole                                '31
            _isgunmanrole = isgunmanrole                            '32
            _isdriverrole = isdriverrole                            '33
            _isloaderrole = isloaderrole                            '34
            _isnarole = isnarole
            _agencyid = agencyid '35
            _EmployeeRollType = EmployeeRollType  '36
            _IsGADRequired = IsGADRequired '37
            '' Added on 25-12-21
            _APACUSerAccountId = APACUSerAccountId '38
            _isVaultOfficer = isVaultOfficer '39
            _isCashier = isCashier '40

        End Sub
        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal firstname As String, ByVal approvedby As Integer, ByVal dateofbirth As String, ByVal dateofjoin As String, ByVal parentid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal terminatereasonid As Integer, ByVal dateofterminate As String, ByVal terminateremarks As String, ByVal isapprovedterminate As Integer, ByVal terminaterejectreasonid As Integer, ByVal designation As String, ByVal isatmorole As Boolean, ByVal isgunmanrole As Boolean, ByVal isdriverrole As Boolean, ByVal isloaderrole As Boolean, ByVal isnarole As Boolean, ByVal isVaultOfficer As Boolean, ByVal isCashier As Boolean)
            _employeeid = employeeid            '1
            _employeetypeid = employeetypeid    '2
            _branchid = branchid                '3
            _employeecode = employeecode        '4
            _fname = fname                      '5
            _lname = lname                      '6
            _statusid = statusid                '7
            _remarks = remarks                  '8
            _employeetype = employeetype        '9
            _branchcode = branchcode            '10
            _branchname = branchname            '11
            _statusname = statusname            '12
            _personalno = personalno            '13
            _mname = mname                      '14
            _isapproved = IIf(isapproved, 1, 0) '15
            _isrejected = IIf(isrejected, 1, 0) '16
            _isrejectedid = isrejectedid        '17
            _firstname = firstname              '18
            _approvedby = approvedby            '19
            _dateofbirth = dateofbirth          '20
            _dateofjoin = dateofjoin            '21
            _parentid = parentid                '22

            'Added by chetan 21-May-2007
            _isterminate = IIf(isterminate, 1, 0)                   '23
            _isterminatereject = IIf(isterminatereject, 1, 0)       '24
            _terminatereasonid = terminatereasonid                  '25
            _dateofterminate = dateofterminate                      '26
            _terminateremarks = terminateremarks                    '27
            _isapprovedterminate = IIf(isapprovedterminate, 1, 0)   '28
            _terminaterejectreasonid = terminaterejectreasonid      '29
            _designation = designation                              '30
            _isatmorole = isatmorole                                '31
            _isgunmanrole = isgunmanrole                            '32
            _isdriverrole = isdriverrole                            '33
            _isloaderrole = isloaderrole                            '34
            _isnarole = isnarole '35
            '' Added on 25-12-21
            _isVaultOfficer = isVaultOfficer '36
            _isCashier = isCashier '37

        End Sub


        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal firstname As String, ByVal approvedby As Integer, ByVal dateofbirth As String, ByVal dateofjoin As String, ByVal parentid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal terminatereasonid As Integer, ByVal dateofterminate As String, ByVal terminateremarks As String, ByVal isapprovedterminate As Integer, ByVal terminaterejectreasonid As Integer, ByVal designation As String, ByVal isatmorole As Boolean, ByVal isgunmanrole As Boolean, ByVal isdriverrole As Boolean, ByVal isloaderrole As Boolean, ByVal isnarole As Boolean, ByVal fullnamecode As String, ByVal isVaultOfficer As Boolean, ByVal isCashier As Boolean)
            _employeeid = employeeid            '1
            _employeetypeid = employeetypeid    '2
            _branchid = branchid                '3
            _employeecode = employeecode        '4
            _fname = fname                      '5
            _lname = lname                      '6
            _statusid = statusid                '7
            _remarks = remarks                  '8
            _employeetype = employeetype        '9
            _branchcode = branchcode            '10
            _branchname = branchname            '11
            _statusname = statusname            '12
            _personalno = personalno            '13
            _mname = mname                      '14
            _isapproved = IIf(isapproved, 1, 0) '15
            _isrejected = IIf(isrejected, 1, 0) '16
            _isrejectedid = isrejectedid        '17
            _firstname = firstname              '18
            _approvedby = approvedby            '19
            _dateofbirth = dateofbirth          '20
            _dateofjoin = dateofjoin            '21
            _parentid = parentid                '22

            'Added by chetan 21-May-2007
            _isterminate = IIf(isterminate, 1, 0)                   '23
            _isterminatereject = IIf(isterminatereject, 1, 0)       '24
            _terminatereasonid = terminatereasonid                  '25
            _dateofterminate = dateofterminate                      '26
            _terminateremarks = terminateremarks                    '27
            _isapprovedterminate = IIf(isapprovedterminate, 1, 0)   '28
            _terminaterejectreasonid = terminaterejectreasonid      '29
            _designation = designation                              '30
            _isatmorole = isatmorole                                '31
            _isgunmanrole = isgunmanrole                            '32
            _isdriverrole = isdriverrole                            '33
            _isloaderrole = isloaderrole                            '34
            _isnarole = isnarole
            _fullnamecode = fullnamecode
            '' Added on 25-12-21
            _isVaultOfficer = isVaultOfficer
            _isCashier = isCashier
        End Sub



        'Added by chetan 23-May-2007
        Public Sub New(ByVal flmcallid As String, ByVal atmid As String, ByVal atmnumber As String, ByVal custatmnumber As String, ByVal notifytime As String, ByVal dispatchtime As String, ByVal statusname As String)
            _flmcallid = flmcallid              '1
            _atmid = atmid                      '2
            _atmnumber = atmnumber              '3
            _custatmnumber = custatmnumber      '4
            _notifytime = notifytime            '5
            _dispatchtime = dispatchtime        '6
            _statusname = statusname            '7
        End Sub
        Public Sub New(ByVal rundate As String, ByVal runno As String, ByVal stopname As String, ByVal servicetype As String, ByVal ldate As Integer, ByVal statusname As String)
            _rundate = rundate          '1
            _runno = runno              '2
            _stopname = stopname        '3
            _servicetype = servicetype  '4
            _ldate = ldate              '5
            _statusname = statusname    '6
        End Sub
        Public Sub New(ByVal masterrunid As Integer, ByVal runno As String, ByVal empposition As String)
            _masterrunid = masterrunid
            _runno = runno
            _empposition = empposition
        End Sub
        Public Sub New(ByVal employeeid As Integer, ByVal empname As String)
            _employeeid = employeeid
            _empname = empname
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

        Public Property IsSorterrole() As Boolean
            Get
                Return _issorterrole
            End Get
            Set(ByVal Value As Boolean)
                _issorterrole = Value
            End Set
        End Property
        Public Property IsMISrole() As Boolean
            Get
                Return _ismisrole
            End Get
            Set(ByVal Value As Boolean)
                _ismisrole = Value
            End Set
        End Property
        Public Property IsVaultOfficer() As Boolean
            Get
                Return _isVaultOfficer
            End Get
            Set(ByVal Value As Boolean)
                _isVaultOfficer = Value
            End Set
        End Property
        Public Property IsCashier() As Boolean
            Get
                Return _isCashier
            End Get
            Set(ByVal Value As Boolean)
                _isCashier = Value
            End Set
        End Property
        Public Property IsOthersrole() As Boolean
            Get
                Return _isohthersrole
            End Get
            Set(ByVal Value As Boolean)
                _isohthersrole = Value
            End Set
        End Property
        Public Property Emproletype() As String
            Get
                Return _emproletype
            End Get
            Set(ByVal Value As String)
                _emproletype = Value
            End Set
        End Property

        Public Property EmpName() As String
            Get
                Return _empname
            End Get
            Set(ByVal Value As String)
                _empname = Value
            End Set
        End Property
        Public Property Manual() As Boolean
            Get
                Return _manual
            End Get
            Set(ByVal Value As Boolean)
                _manual = Value
            End Set
        End Property
        Public Property isSNGlock() As Boolean
            Get
                Return _issnglock
            End Get
            Set(ByVal Value As Boolean)
                _issnglock = Value
            End Set
        End Property
        Public Property isMHlock() As Boolean
            Get
                Return _ismhlock
            End Get
            Set(ByVal Value As Boolean)
                _ismhlock = Value
            End Set
        End Property
        Public Property IsNARole() As Boolean
            Get
                Return _isnarole
            End Get
            Set(ByVal Value As Boolean)
                _isnarole = Value
            End Set
        End Property
        Public Property IsAtmORole() As Boolean
            Get
                Return _isatmorole
            End Get
            Set(ByVal Value As Boolean)
                _isatmorole = Value
            End Set
        End Property
        Public Property IsGunmanRole() As Boolean
            Get
                Return _isgunmanrole
            End Get
            Set(ByVal Value As Boolean)
                _isgunmanrole = Value
            End Set
        End Property
        Public Property IsLoaderRole() As Boolean
            Get
                Return _isloaderrole
            End Get
            Set(ByVal Value As Boolean)
                _isloaderrole = Value
            End Set
        End Property

        Public Property IsDriverRole() As Boolean
            Get
                Return _isdriverrole
            End Get
            Set(ByVal Value As Boolean)
                _isdriverrole = Value
            End Set
        End Property
        Public Property IsUnArmedRole() As Boolean
            Get
                Return _IsUnArmedRole
            End Get
            Set(ByVal Value As Boolean)
                _IsUnArmedRole = Value
            End Set
        End Property
	Public Property IsAuditorRole() As Boolean
            Get
                Return _Isauditor
            End Get
            Set(ByVal Value As Boolean)
                _Isauditor = Value
            End Set
        End Property
        Public Property dateofjoin() As String
            Get
                Return _dateofjoin
            End Get
            Set(ByVal Value As String)
                _dateofjoin = Value
            End Set
        End Property

        Public Property dateofbirth() As String
            Get
                Return _dateofbirth
            End Get
            Set(ByVal Value As String)
                _dateofbirth = Value
            End Set
        End Property

        Public Property firstname() As String
            Get
                Return _firstname
            End Get
            Set(ByVal Value As String)
                _firstname = Value
            End Set
        End Property
        Public Property fullnamecode() As String
            Get
                Return _fullnamecode
            End Get
            Set(ByVal Value As String)
                _fullnamecode = Value
            End Set
        End Property
        Public Property rejectedreason() As String
            Get
                Return _rejectedreason
            End Get
            Set(ByVal Value As String)
                _rejectedreason = Value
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
        Public Property isrejectedid() As Integer
            Get
                Return _isrejectedid
            End Get
            Set(ByVal Value As Integer)
                _isrejectedid = Value
            End Set
        End Property
        Public Property isrejected() As Integer
            Get
                Return _isrejected
            End Get
            Set(ByVal Value As Integer)
                _isrejected = Value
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
        Public Property isapproved() As Integer
            Get
                Return _isapproved
            End Get
            Set(ByVal Value As Integer)
                _isapproved = Value
            End Set
        End Property
        Public Property approvedby() As Integer
            Get
                Return _approvedby
            End Get
            Set(ByVal Value As Integer)
                _approvedby = Value
            End Set
        End Property
        Public Property employeeid() As Integer
            Get
                Return _employeeid
            End Get
            Set(ByVal Value As Integer)
                _employeeid = Value
            End Set
        End Property

        Public Property employeetypeid() As String
            Get
                Return _employeetypeid
            End Get
            Set(ByVal Value As String)
                _employeetypeid = Value
            End Set
        End Property
        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
                _branchid = Value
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
        Public Property employeecode() As String
            Get
                Return _employeecode
            End Get
            Set(ByVal Value As String)
                _employeecode = Value
            End Set
        End Property
        Public Property fname() As String
            Get
                Return _fname
            End Get
            Set(ByVal Value As String)
                _fname = Value
            End Set
        End Property
        Public Property mname() As String
            Get
                Return _mname
            End Get
            Set(ByVal Value As String)
                _mname = Value
            End Set
        End Property

        Public Property lname() As String
            Get
                Return _lname
            End Get
            Set(ByVal Value As String)
                _lname = Value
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
        Public Property employeetype() As String
            Get
                Return _employeetype
            End Get
            Set(ByVal Value As String)
                _employeetype = Value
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
        Public Property branchemployeesname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property
        Public Property personalno() As String
            Get
                Return _personalno
            End Get
            Set(ByVal Value As String)
                _personalno = Value
            End Set
        End Property
        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks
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

        'Added By Chetan 18-May-2007
        Public Property IsTerminate() As Integer
            Get
                Return _isterminate
            End Get
            Set(ByVal value As Integer)
                _isterminate = value
            End Set
        End Property
        Public Property IsTerminateReject() As Integer
            Get
                Return _isterminatereject
            End Get
            Set(ByVal value As Integer)
                _isterminatereject = value
            End Set
        End Property
        Public Property TerminateReasonId() As Integer
            Get
                Return _terminatereasonid
            End Get
            Set(ByVal value As Integer)
                _terminatereasonid = value
            End Set
        End Property
        Public Property DateOfTerminate() As String
            Get
                Return _dateofterminate
            End Get
            Set(ByVal value As String)
                _dateofterminate = value
            End Set
        End Property
        Public Property TerminateRemarks() As String
            Get
                Return _terminateremarks
            End Get
            Set(ByVal value As String)
                _terminateremarks = value
            End Set
        End Property
        Public Property IsApprovedTerminate() As Integer
            Get
                Return _isapprovedterminate
            End Get
            Set(ByVal value As Integer)
                _isapprovedterminate = value
            End Set
        End Property
        Public Property TerminateRejectReasonId() As Integer
            Get
                Return _terminaterejectreasonid
            End Get
            Set(ByVal value As Integer)
                _terminaterejectreasonid = value
            End Set
        End Property
        Public Property TerminateApprovedBy() As Integer
            Get
                Return _terminateapprovedby
            End Get
            Set(ByVal value As Integer)
                _terminateapprovedby = value
            End Set
        End Property
        Public Property FlmCallId() As String
            Get
                Return _flmcallid
            End Get
            Set(ByVal value As String)
                _flmcallid = value
            End Set
        End Property
        Public Property AtmId() As String
            Get
                Return _atmid
            End Get
            Set(ByVal value As String)
                _atmid = value
            End Set
        End Property
        Public Property AtmNumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal value As String)
                _atmnumber = value
            End Set
        End Property
        Public Property CustAtmNumber() As String
            Get
                Return _custatmnumber
            End Get
            Set(ByVal value As String)
                _custatmnumber = value
            End Set
        End Property
        Public Property NotifyTime() As String
            Get
                Return _notifytime
            End Get
            Set(ByVal value As String)
                _notifytime = value
            End Set
        End Property
        Public Property DispatchTime() As String
            Get
                Return _dispatchtime
            End Get
            Set(ByVal value As String)
                _dispatchtime = value
            End Set
        End Property
        Public Property RunDate() As String
            Get
                Return _rundate
            End Get
            Set(ByVal value As String)
                _rundate = value
            End Set
        End Property
        Public Property RunNo() As String
            Get
                Return _runno
            End Get
            Set(ByVal value As String)
                _runno = value
            End Set
        End Property
        Public Property StopName() As String
            Get
                Return _stopname
            End Get
            Set(ByVal value As String)
                _stopname = value
            End Set
        End Property
        Public Property ServiceType() As String
            Get
                Return _servicetype
            End Get
            Set(ByVal value As String)
                _servicetype = value
            End Set
        End Property
        Public Property LDate() As Integer
            Get
                Return _ldate
            End Get
            Set(ByVal value As Integer)
                _ldate = value
            End Set
        End Property
        Public Property Designation() As String
            Get
                Return _designation
            End Get
            Set(ByVal value As String)
                _designation = value
            End Set
        End Property
        Public Property Flg() As String
            Get
                Return _flg
            End Get
            Set(ByVal value As String)
                _flg = value
            End Set
        End Property
        Public Property MasterRunId() As Integer
            Get
                Return _masterrunid
            End Get
            Set(ByVal value As Integer)
                _masterrunid = value
            End Set
        End Property
        Public Property EmpPosition() As String
            Get
                Return _empposition
            End Get
            Set(ByVal value As String)
                _empposition = value
            End Set
        End Property
        Public Property OldAtmOfficerId() As Integer
            Get
                Return _oldatmofficerid
            End Get
            Set(ByVal value As Integer)
                _oldatmofficerid = value
            End Set
        End Property
        Public Property NewAtmOfficerId() As Integer
            Get
                Return _newatmofficerid
            End Get
            Set(ByVal value As Integer)
                _newatmofficerid = value
            End Set
        End Property
        Public Property Agencyid() As Integer
            Get
                Return _agencyid
            End Get
            Set(ByVal Value As Integer)
                _agencyid = Value
            End Set
        End Property

        Public Property EmployeeRollType() As String
            Get
                Return _EmployeeRollType
            End Get
            Set(ByVal value As String)
                _EmployeeRollType = value
            End Set
        End Property
        Public Property Reason() As String
            Get
                Return _reason
            End Get
            Set(ByVal value As String)
                _reason = value
            End Set
        End Property

        Public Property IsGADRequired() As String
            Get
                Return _IsGADRequired
            End Get
            Set(ByVal value As String)
                _IsGADRequired = value
            End Set
        End Property
        Public Property Agencyname() As String
            Get
                Return _agencyname
            End Get
            Set(ByVal Value As String)
                _agencyname = Value
            End Set
        End Property
        Public Property Role() As String
            Get
                Return _role
            End Get
            Set(ByVal Value As String)
                _role = Value
            End Set
        End Property
        Public Property LastWorkDate() As String
            Get
                Return _LastWorkDate
            End Get
            Set(ByVal value As String)
                _LastWorkDate = value
            End Set
        End Property
        Public Property RouteId() As String
            Get
                Return _RouteId
            End Get
            Set(ByVal value As String)
                _RouteId = value
            End Set
        End Property
        Public Property VehicleNO() As String
            Get
                Return _VehicleNo

            End Get
            Set(ByVal value As String)
                _VehicleNo = value
            End Set
        End Property


        Public Property APACUSerAccountId() As String
            Get
                Return _APACUSerAccountId
            End Get
            Set(ByVal value As String)
                _APACUSerAccountId = value
            End Set
        End Property





#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function BindBranch() As DataTable
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@agencyid", Agencyid)
            sqlParams(1) = New SqlParameter("@branchids", branchid)
            Dim Command As SqlCommand = New SqlCommand("SP_BindBranch", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            Command.CommandType = CommandType.StoredProcedure
            Command.Parameters.AddRange(sqlParams)
            Dim adapter As SqlDataAdapter = New SqlDataAdapter(Command)
            sqlParams = Nothing
            Dim dt As DataTable = New DataTable()
            adapter.Fill(dt)
            Return dt

        End Function

        Public Function GetEmployeeDetail() As DataSet
            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("sp_GetEmpDetails", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@empcode", employeecode)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds
        End Function


        Public Function BindEmployee() As DataSet
            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("sp_BindEmployeeDetails", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            Dim adr As New SqlDataAdapter(cmd)

            adr.Fill(ds)
            Return ds
        End Function


        Public Function BindEmpRoleType() As DataSet
            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("sp_BindEmpRoleType", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@emproletype", Emproletype)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds
        End Function
        Public Function GetEmpSweeper(ByVal isPopulated As Boolean) As branchemployeesCollection
            Query = "Select isSweeperrole,employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid from V_EmployeeDriver " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpDriver(ByVal isPopulated As Boolean) As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid from V_EmployeeDriver " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpGunman(ByVal isPopulated As Boolean) As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid from V_EmployeeGunman " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpLoader(ByVal isPopulated As Boolean) As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid from V_EmployeeLoader " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpRejected() As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,rejectedreason,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid from V_EmpRejected " & WhereClause & OrderBy
            Return FillEmpRejected(GetDataReader(Query), False)
        End Function 'Getbranchemployees
        Public Function GetCanEmpRejected() As Boolean
            Query = "Select masterrunid from T_masterrun " & WhereClause & OrderBy
            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            If ds.Tables(0).Rows.Count > 0 Then
                Return False
            Else
                Return True
            End If
        End Function
        Public Function Getbranchemployees() As branchemployeesCollection
            'Query = "Select agencyname, isnull(reverse(stuff(reverse(case when isgunmanrole=1 then 'Gunman,' else '' end + case when isatmorole=1 then 'ATM Officer,' else '' end + case when isdriverrole=1 then 'Driver,' else '' end + case when isloaderrole=1 then 'Loader,' else '' end + case when isnarole=1 then 'NA,' else '' end + case when isSorterrole=1 then 'Sorter,' else '' end + case when isMISrole=1 then 'MIS,' else '' end + case when isOthersrole=1 then 'Others,' else '' end + case when IsUnArmedRole=1 then 'Unarmed Guard,' else '' end  ), 1, 1, '')),'')  Role, isSorterrole,isMISrole,isOthersrole,employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole,isnarole,V_Employee.agencyid,case when EmployeeRollType='On Role' then 'On Roll' else 'Off Roll' end EmployeeRollType,ISGADRequired,APACUSerAccountId,IsUnArmedRole from V_Employee left join t_agency on V_Employee.agencyid=t_agency.agencyid " & WhereClause & OrderBy
            Query = "Select agencyname, isnull(reverse(stuff(reverse(case when isgunmanrole=1 then 'Gunman,' else '' end + case when isatmorole=1 then 'ATM Officer,' else '' end + case when isdriverrole=1 then 'Driver,' else '' end + case when isloaderrole=1 then 'Loader,' else '' end + case when isnarole=1 then 'NA,' else '' end + case when isSorterrole=1 then 'Sorter,' else '' end + case when isMISrole=1 then 'MIS,' else '' end + case when isOthersrole=1 then 'Others,' else '' end + case when IsUnArmedRole=1 then 'Unarmed Guard,' else '' end  ), 1, 1, '')),'')  Role,isSorterrole,isMISrole,isOthersrole,employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole,isnarole,V_Employee.agencyid,isVaultOfficer,isCashierRole,case when EmployeeRollType='On Role' then 'On Roll' else 'Off Roll' end EmployeeRollType,ISGADRequired,APACUSerAccountId,IsUnArmedRole from V_Employee left join t_agency on V_Employee.agencyid=t_agency.agencyid" & WhereClause & OrderBy
            Return Fillemployeebyagency(GetDataReader(Query), False)
        End Function 'Getbranchemployees

        Public Function GetEmpdetails() As DataSet
            Dim ds As New DataSet()
            Query = "Select AgencyName, case when isatmorole=1 then 'Yes' else '' end AtmOfficer,case when isgunmanrole=1 then 'Yes' else '' end GunMan,case when isloaderrole=1 then 'Yes' else '' end Loader,case when isdriverrole=1 then 'Yes' else '' end Driver,case when isSorterrole=1 then 'Yes' else '' end Sorter,case when isMISrole=1 then 'Yes' else '' end MIS,case when isOthersrole=1 then 'Yes' else '' end Others,case when isnarole=1 then 'Yes'  else '' end NA,EmployeeCode,BranchName,StatusName,PersonalNo,FirstName,MName,LName,DateofBirth,DateofJoin,Designation,Employeetype SubDesignation,case when EmployeeRollType='On Role' then 'On Roll' else 'Off Roll' end EmployeeRollType,remarks from V_Employee left join t_agency on V_Employee.agencyid=t_agency.agencyid " & WhereClause & OrderBy
            Dim cmd As SqlCommand = New SqlCommand(Query, New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.Text
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds
        End Function

        Public Function Getbranchemployees(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select isSorterrole,isMISrole,isOthersrole,employeeid,employeetypeid,branchid,employeecode,fname +'-'+employeecode as fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole,isnarole,IsUnArmedRole,IsAuditorRole,isVaultOfficer,isCashierRole  from V_Employee " & WhereClause & OrderBy
            Return FillemployeeNew(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees

        Public Function GetArmedUnArmedGuarad(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select isSorterrole,isMISrole,isOthersrole,employeeid,employeetypeid,branchid,employeecode,fname + ' - ' + employeecode + ' - ' + case when isgunmanrole = 1 then 'Armed Guarad' else 'UnArmed Guard' end as fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole,isnarole,IsUnArmedRole,IsAuditorRole,isVaultOfficer,isCashierRole  from V_Employee " & WhereClause & OrderBy
            Return FillemployeeNew(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees

        Public Function Getbranchemployeesnew(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select isSorterrole,isMISrole,isOthersrole,employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole,isnarole,IsUnArmedRole,fullnamecode,isVaultOfficer,isCashierRole from V_Employeeforempcode " & WhereClause & OrderBy
            Return FillemployeeNewcode(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees

        ' shakti 03.11.2016
        Public Function Getbranchemployees_dataset() As DataSet
            'Dim SqlQuery As String = "Select isSorterrole,isMISrole,isOthersrole,employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole,isnarole from V_Employee " & WhereClause & OrderBy
            'Return FillemployeeNew(GetDataReader(SqlQuery), isPopulated)

            Query = "Select employeeid,branchid,employeecode,fname,branchname,ismhlock,issnglock,manual,employeenamewithlocktype from V_Employee_HolidayRun " & WhereClause & OrderBy
            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            If ds.Tables(0).Rows.Count > 0 Then

                Return ds

            Else

            End If

        End Function
        'end


        Public Function GetEmployeeForCell(ByVal BranchID As Integer) As DataSet
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", BranchID)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetEmployeeForEmployeeCell", sqlParams)
        End Function

        Public Function GetEmployeeForCellnew(ByVal BranchID As Integer) As DataSet
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", BranchID)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetEmployeeForEmployeeCellnew", sqlParams)
        End Function
        Public Function GetBranchEmpAtmOff(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,isnull(personalno,'') personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole ,isnarole,IsVaultOfficer,isCashierRole from V_EmployeeAtmOff " & WhereClause & OrderBy
            Return FillemployeeNew(GetDataReader(SqlQuery), isPopulated)
            'V_EmployeeAtmOff
        End Function 'Getbranchemployees
        Public Function GetBranchEmpAtmOffnew(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,isnull(personalno,'') personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole ,isnarole,IsVaultOfficer,isCashierRole from V_EmployeeAtmOff_newforMHSNG " & WhereClause & OrderBy
            Return FillemployeeNew(GetDataReader(SqlQuery), isPopulated)
            'V_EmployeeAtmOff
        End Function 'Getbranchemployees
        Public Function GetBranchEmpAtmOffPin(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid,designation,isatmorole,isgunmanrole,isdriverrole,isloaderrole,isnarole,IsVaultOfficer,isCashierRole from V_EmployeeAtmOffEmpPin " & WhereClause & OrderBy
            Return FillemployeeNew(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpForPin(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid  from V_EmpPin " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpForReassign(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select employeeid,empname from V_EmpForReassign " & WhereClause & OrderBy
            Return FillEmployeeForReassign(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Private Function FillEmployeeForReassign(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection '22 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("employeeid"), DataReader("empname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees
        Private Function Fillemployee(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection '22 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("employeeid"), DataReader("employeetypeid"), DataReader("branchid"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("statusid"), DataReader("remarks"), DataReader("employeetype"), DataReader("branchcode"), DataReader("branchname"), DataReader("statusname"), DataReader("personalno"), DataReader("mname"), DataReader("isapproved"), DataReader("isrejected"), DataReader("isrejectedid"), DataReader("firstname"), DataReader("approvedby"), DataReader("dateofbirth"), DataReader("dateofjoin"), DataReader("parentid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees
        Private Function FillemployeeNew(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection '29 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("employeeid"), DataReader("employeetypeid"), DataReader("branchid"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("statusid"), DataReader("remarks"), DataReader("employeetype"), DataReader("branchcode"), DataReader("branchname"), DataReader("statusname"), DataReader("personalno"), DataReader("mname"), DataReader("isapproved"), DataReader("isrejected"), DataReader("isrejectedid"), DataReader("firstname"), DataReader("approvedby"), DataReader("dateofbirth"), DataReader("dateofjoin"), DataReader("parentid"), DataReader("isterminate"), DataReader("isterminatereject"), DataReader("terminatereasonid"), DataReader("dateofterminate"), DataReader("terminateremarks"), DataReader("isapprovedterminate"), DataReader("terminaterejectreasonid"), DataReader("designation"), DataReader("isatmorole"), DataReader("isgunmanrole"), DataReader("isdriverrole"), DataReader("isloaderrole"), DataReader("isnarole"), DataReader("IsVaultOfficer"), DataReader("isCashierRole")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees

        Private Function FillemployeeNewcode(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection '29 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("employeeid"), DataReader("employeetypeid"), DataReader("branchid"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("statusid"), DataReader("remarks"), DataReader("employeetype"), DataReader("branchcode"), DataReader("branchname"), DataReader("statusname"), DataReader("personalno"), DataReader("mname"), DataReader("isapproved"), DataReader("isrejected"), DataReader("isrejectedid"), DataReader("firstname"), DataReader("approvedby"), DataReader("dateofbirth"), DataReader("dateofjoin"), DataReader("parentid"), DataReader("isterminate"), DataReader("isterminatereject"), DataReader("terminatereasonid"), DataReader("dateofterminate"), DataReader("terminateremarks"), DataReader("isapprovedterminate"), DataReader("terminaterejectreasonid"), DataReader("designation"), DataReader("isatmorole"), DataReader("isgunmanrole"), DataReader("isdriverrole"), DataReader("isloaderrole"), DataReader("isnarole"), DataReader("fullnamecode"), DataReader("IsVaultOfficer"), DataReader("isCashierRole")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees

        Private Function Fillemployeebyagency(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection '29 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            ', Nothing, Nothing
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("agencyname"), DataReader("role"), DataReader("isMISrole"), DataReader("isOthersrole"), DataReader("issorterrole"), DataReader("employeeid"), DataReader("employeetypeid"), DataReader("branchid"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("statusid"), DataReader("remarks"), DataReader("employeetype"), DataReader("branchcode"), DataReader("branchname"), DataReader("statusname"), DataReader("personalno"), DataReader("mname"), DataReader("isapproved"), DataReader("isrejected"), DataReader("isrejectedid"), DataReader("firstname"), DataReader("approvedby"), DataReader("dateofbirth"), DataReader("dateofjoin"), DataReader("parentid"), DataReader("isterminate"), DataReader("isterminatereject"), DataReader("terminatereasonid"), DataReader("dateofterminate"), DataReader("terminateremarks"), DataReader("isapprovedterminate"), DataReader("terminaterejectreasonid"), DataReader("designation"), DataReader("isatmorole"), DataReader("isgunmanrole"), DataReader("isdriverrole"), DataReader("isloaderrole"), DataReader("isnarole"), DataReader("agencyid"), DataReader("EmployeeRollType"), DataReader("IsGADRequired"), DataReader("APACUSerAccountId"), DataReader("IsVaultOfficer"), DataReader("isCashierRole")))
                    ', DataReader("IsVaultOfficer"), DataReader("IsCashier")
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees


        Private Function FillEmpRejected(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection '21 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("employeeid"), DataReader("employeetypeid"), DataReader("branchid"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("statusid"), DataReader("remarks"), DataReader("employeetype"), DataReader("branchcode"), DataReader("branchname"), DataReader("statusname"), DataReader("personalno"), DataReader("mname"), DataReader("isapproved"), DataReader("isrejected"), DataReader("isrejectedid"), DataReader("rejectedreason"), DataReader("dateofbirth"), DataReader("dateofjoin"), DataReader("parentid"), DataReader("isterminate"), DataReader("isterminatereject"), DataReader("terminatereasonid"), DataReader("dateofterminate"), DataReader("terminateremarks"), DataReader("isapprovedterminate"), DataReader("terminaterejectreasonid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer
            Dim sqlParams(26) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@employeetypeid", employeetypeid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@employeecode", employeecode)
            sqlParams(3) = New SqlParameter("@fname", firstname)
            sqlParams(4) = New SqlParameter("@lname", lname)
            sqlParams(5) = New SqlParameter("@mname", mname)
            sqlParams(6) = New SqlParameter("@statusid ", statusid)
            sqlParams(7) = New SqlParameter("@PERSONALNO", personalno)
            sqlParams(8) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(9) = New SqlParameter("@isapproved", isapproved)
            sqlParams(10) = New SqlParameter("@dateofbirth", dateofbirth)
            sqlParams(11) = New SqlParameter("@dateofjoin", dateofjoin)
            sqlParams(12) = New SqlParameter("@addedby", AddedBy)
            sqlParams(13) = New SqlParameter("@isatmorole", IsAtmORole)
            sqlParams(14) = New SqlParameter("@isgunmanrole", IsGunmanRole)
            sqlParams(15) = New SqlParameter("@isloaderrole", IsLoaderRole)
            sqlParams(16) = New SqlParameter("@isdriverrole", IsDriverRole)
            sqlParams(17) = New SqlParameter("@isnarole", IsNARole)
            sqlParams(18) = New SqlParameter("@agencyid", Agencyid)
            sqlParams(19) = New SqlParameter("@issorterrole", IsSorterrole)
            sqlParams(20) = New SqlParameter("@ismisrole", IsMISrole)
            sqlParams(21) = New SqlParameter("@isothersrole", IsOthersrole)
            sqlParams(22) = New SqlParameter("@IsUnArmedRole", IsUnArmedRole)
            sqlParams(23) = New SqlParameter("@IsAuditorRole", IsAuditorRole)
            sqlParams(24) = New SqlParameter("@isVaultOfficer", IsVaultOfficer)
            sqlParams(25) = New SqlParameter("@isCashier", IsCashier)
            sqlParams(26) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Insertemployee", sqlParams)
            RetValue = sqlParams(26).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Approve() As Integer
            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@employeeid", employeeid)
            sqlparams(1) = New SqlParameter("@remarks", Remarks)
            sqlparams(2) = New SqlParameter("@approvedby", approvedby)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_ApproveEmployee", sqlparams)
            retvalue = sqlparams(3).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Edit() As Integer
            Dim sqlParams(27) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@employeetypeid", employeetypeid)
            sqlParams(2) = New SqlParameter("@branchid", branchid)
            sqlParams(3) = New SqlParameter("@employeecode", employeecode)
            sqlParams(4) = New SqlParameter("@fname", firstname)
            sqlParams(5) = New SqlParameter("@lname", lname)
            sqlParams(6) = New SqlParameter("@mname", mname)
            sqlParams(7) = New SqlParameter("@statusid ", statusid)
            sqlParams(8) = New SqlParameter("@PERSONALNO", personalno)
            sqlParams(9) = New SqlParameter("@remarks", Remarks)
            sqlParams(10) = New SqlParameter("@isapproved", isapproved)
            sqlParams(11) = New SqlParameter("@dateofbirth", dateofbirth)
            sqlParams(12) = New SqlParameter("@dateofjoin", dateofjoin)
            sqlParams(13) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(14) = New SqlParameter("@isatmorole", IsAtmORole)
            sqlParams(15) = New SqlParameter("@isgunmanrole", IsGunmanRole)
            sqlParams(16) = New SqlParameter("@isloaderrole", IsLoaderRole)
            sqlParams(17) = New SqlParameter("@isdriverrole", IsDriverRole)
            sqlParams(18) = New SqlParameter("@isnarole", IsNARole)
            sqlParams(19) = New SqlParameter("@agencyid", Agencyid)
            sqlParams(20) = New SqlParameter("@issorterrole", IsSorterrole)
            sqlParams(21) = New SqlParameter("@ismisrole", IsMISrole)
            sqlParams(22) = New SqlParameter("@isothersrole", IsOthersrole)
            sqlParams(23) = New SqlParameter("@IsUnArmedRole", IsUnArmedRole)
            sqlParams(24) = New SqlParameter("@IsAuditorRole", IsAuditorRole)
            sqlParams(25) = New SqlParameter("@isVaultOfficer", IsVaultOfficer)
            sqlParams(26) = New SqlParameter("@isCashier", IsCashier)
            sqlParams(27) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateEmployee", sqlParams)
            RetValue = sqlParams(27).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function EmpReject() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@isrejectedid", isrejectedid)
            sqlParams(2) = New SqlParameter("@remarks", Remarks)
            sqlParams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_RejectEmployee", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            'Dim sqlparams(1) As SqlParameter
            'Dim retvalue As Integer
            'sqlparams(0) = New SqlParameter("@employeeid", employeeid)
            ''sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            'BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..sp_DeleteEmployee", sqlparams)
            'retvalue = sqlparams(1).Value

            'sqlparams = Nothing
            'Return retvalue

            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@empid", employeeid)
            sqlParams(1) = New SqlParameter("@reason", Reason)
            sqlParams(2) = New SqlParameter("@deleteby", AddedBy)

            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..sp_Deleteemployeedetails", sqlParams)
            'RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        'ADDED BY VINAYAK 28/07/2016

        Public Function SaveOffRole() As String
            Dim sqlParams(27) As SqlParameter
            Dim RetValue As String

            'sqlParams(0) = New SqlParameter("@employeetypeid", employeetypeid)
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@employeecode", employeecode)
            sqlParams(2) = New SqlParameter("@fname", firstname)
            sqlParams(3) = New SqlParameter("@lname", lname)
            sqlParams(4) = New SqlParameter("@mname", mname)
            sqlParams(5) = New SqlParameter("@statusid ", statusid)
            sqlParams(6) = New SqlParameter("@PERSONALNO", personalno)
            sqlParams(7) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(8) = New SqlParameter("@isapproved", isapproved)
            sqlParams(9) = New SqlParameter("@dateofbirth", dateofbirth)
            sqlParams(10) = New SqlParameter("@dateofjoin", dateofjoin)
            sqlParams(11) = New SqlParameter("@addedby", AddedBy)
            sqlParams(12) = New SqlParameter("@isatmorole", IsAtmORole)
            sqlParams(13) = New SqlParameter("@isgunmanrole", IsGunmanRole)
            sqlParams(14) = New SqlParameter("@isloaderrole", IsLoaderRole)
            sqlParams(15) = New SqlParameter("@isdriverrole", IsDriverRole)
            sqlParams(16) = New SqlParameter("@isnarole", IsNARole)
            sqlParams(17) = New SqlParameter("@agencyid", Agencyid)
            sqlParams(18) = New SqlParameter("@EmployeeRollType", EmployeeRollType)
            sqlParams(19) = New SqlParameter("@IsGADRequired", IsGADRequired)
            sqlParams(20) = New SqlParameter("@issorterrole", IsSorterrole)
            sqlParams(21) = New SqlParameter("@ismisrole", IsMISrole)
            sqlParams(22) = New SqlParameter("@isothersrole", IsOthersrole)
            sqlParams(23) = New SqlParameter("@IsUnArmedRole", IsUnArmedRole)
            sqlParams(24) = New SqlParameter("@IsAuditorRole", IsAuditorRole)
            sqlParams(25) = New SqlParameter("@isVaultOfficer", IsVaultOfficer)
            sqlParams(26) = New SqlParameter("@isCashier", IsCashier)
            sqlParams(27) = New SqlParameter("@RetValue", SqlDbType.VarChar, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertOffRoleEmployee", sqlParams)
            RetValue = sqlParams(27).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function DeleteEmployeeDetails() As Integer

            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@empid", employeeid)
            sqlParams(1) = New SqlParameter("@reason", Reason)
            sqlParams(2) = New SqlParameter("@deleteby", AddedBy)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..sp_Deleteemployeedetails", sqlParams)
            RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue

        End Function
        Public Function EditOffRole() As Integer
            Dim sqlParams(29) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            'sqlParams(1) = New SqlParameter("@employeetypeid", employeetypeid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@employeecode", employeecode)
            sqlParams(3) = New SqlParameter("@fname", firstname)
            sqlParams(4) = New SqlParameter("@lname", lname)
            sqlParams(5) = New SqlParameter("@mname", mname)
            sqlParams(6) = New SqlParameter("@statusid ", statusid)
            sqlParams(7) = New SqlParameter("@PERSONALNO", personalno)
            sqlParams(8) = New SqlParameter("@remarks", Remarks)
            sqlParams(9) = New SqlParameter("@isapproved", isapproved)
            sqlParams(10) = New SqlParameter("@dateofbirth", dateofbirth)
            sqlParams(11) = New SqlParameter("@dateofjoin", dateofjoin)
            sqlParams(12) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(13) = New SqlParameter("@isatmorole", IsAtmORole)
            sqlParams(14) = New SqlParameter("@isgunmanrole", IsGunmanRole)
            sqlParams(15) = New SqlParameter("@isloaderrole", IsLoaderRole)
            sqlParams(16) = New SqlParameter("@isdriverrole", IsDriverRole)
            sqlParams(17) = New SqlParameter("@isnarole", IsNARole)
            sqlParams(18) = New SqlParameter("@agencyid", Agencyid)
            sqlParams(19) = New SqlParameter("@EmployeeRollType", EmployeeRollType)
            sqlParams(20) = New SqlParameter("@IsGADRequired", IsGADRequired)
            sqlParams(21) = New SqlParameter("@APACUSerAccountId", APACUSerAccountId)
            sqlParams(22) = New SqlParameter("@issorterrole", IsSorterrole)
            sqlParams(23) = New SqlParameter("@ismisrole", IsMISrole)
            sqlParams(24) = New SqlParameter("@isothersrole", IsOthersrole)
            sqlParams(25) = New SqlParameter("@IsUnArmedRole", IsUnArmedRole)
            sqlParams(26) = New SqlParameter("@IsAuditorRole", IsAuditorRole)
            sqlParams(27) = New SqlParameter("@isVaultOfficer", IsVaultOfficer)
            sqlParams(28) = New SqlParameter("@isCashier", IsCashier)
            sqlParams(29) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateOffRoleEmployee", sqlParams)
            RetValue = sqlParams(29).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        'End BY VINAYAK 28/07/2016

        Public Function UpdateTerminateEmployee() As Integer
            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@isterminate", IsTerminate)
            sqlParams(2) = New SqlParameter("@isterminatereject", IsTerminateReject)
            sqlParams(3) = New SqlParameter("@terminatereasonid", TerminateReasonId)
            sqlParams(4) = New SqlParameter("@terminatedate", DateOfTerminate)
            sqlParams(5) = New SqlParameter("@terminateremarks", TerminateRemarks)
            sqlParams(6) = New SqlParameter("@isapprovedterminate", IsApprovedTerminate)
            sqlParams(7) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateTerminateEmployee", sqlParams)
            RetValue = sqlParams(8).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function ApproveTerminateEmployee() As Integer
            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@employeeid", employeeid)
            sqlparams(1) = New SqlParameter("@terminateremarks", TerminateRemarks)
            sqlparams(2) = New SqlParameter("@terminateapprovedby", TerminateApprovedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_ApproveTerminateEmployee", sqlparams)
            retvalue = sqlparams(3).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function TerminateEmpReject() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@terminaterejectreasonid", TerminateRejectReasonId)
            sqlParams(2) = New SqlParameter("@terminateremarks", TerminateRemarks)
            sqlParams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_RejectTerminateEmployee", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        'Added by chetan on 22-May-2007
        Public Function GetTerminateEmpRejected() As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,rejectedreason,dateofbirth,dateofjoin,parentid,isterminate,isterminatereject,terminatereasonid,dateofterminate,terminateremarks,isapprovedterminate,terminaterejectreasonid from V_TerminateEmpReject " & WhereClause & OrderBy
            Return FillEmpRejected(GetDataReader(Query), False)
        End Function
        Public Function GeteCallPendingCalls() As PendingCallsCollection
            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@employeeid", employeeid)
            sqlparam(1) = New SqlParameter("@expdate", DateOfTerminate)
            Return FilleCallPendingCall(GetDataReaderSP("SP_GetFlmPendingCallcount", sqlparam), False)
        End Function
        Private Function FilleCallPendingCall(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As PendingCallsCollection '7 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PendingCallsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("flmcallid"), DataReader("atmid"), DataReader("atmnumber"), DataReader("custatmnumber"), DataReader("notifytime"), DataReader("dispatchtime"), DataReader("statusname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FilleCallPendingCalls
        Public Function GeteRoutPendingCalls() As PendingCallsCollection
            Dim sqlparam(1) As SqlParameter
            sqlparam(0) = New SqlParameter("@employeeid", employeeid)
            sqlparam(1) = New SqlParameter("@expdate", DateOfTerminate)
            Return FilleRoutePendingCall(GetDataReaderSP("SP_GeteBassPendingCallcount", sqlparam), False)
        End Function
        Private Function FilleRoutePendingCall(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As PendingCallsCollection '7 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PendingCallsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("rundate"), DataReader("runno"), DataReader("stopname"), DataReader("servicetype"), DataReader("ldate"), DataReader("statusname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FilleRoutePendingCalls
        Public Function CancelEmployee() As Integer

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@employeeid", employeeid)
            sqlparams(1) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(2) = New SqlParameter("@flg", Flg)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_CancelEmployee", sqlparams)
            retvalue = sqlparams(3).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function GetMRemployee() As PendingCallsCollection
            Dim sqlparam(0) As SqlParameter
            sqlparam(0) = New SqlParameter("@employeeid", employeeid)
            Return FillMRemployee(GetDataReaderSP("SP_GetMREmployee", sqlparam), False)
        End Function
        Private Function FillMRemployee(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As PendingCallsCollection '3 Constructor
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PendingCallsCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("masterrunid"), DataReader("runno"), DataReader("empposition")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillMRemployee

        Public Function UpdateMRemployee() As Integer

            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@oldatmofficerid", oldatmofficerid)
            sqlparams(1) = New SqlParameter("@newatmofficerid", newatmofficerid)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateMRemployee", sqlparams)
            retvalue = sqlparams(2).Value
            Return retvalue
            sqlparams = Nothing

        End Function
        Private Function GetDataReaderSP(ByVal SpName As String, ByVal SqlParams() As SqlParameter) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, SpName, SqlParams)
        End Function 'GetDataReaderSP

        Public Function kiloEdit(Rundate As Date, BrId As String, RoootId As String) As DataSet
            Dim dt As DataSet = New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("Sp_Vehiclekilometer", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@branchid", BrId)
            cmd.Parameters.AddWithValue("@rundate", Rundate)
            cmd.Parameters.AddWithValue("@RouteId", RoootId)
            'cmd.Parameters.AddWithValue("@VehicleId", Vehno)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(dt)
            Return dt

        End Function
        Public Function kiloEdit1(Rundate As Date, BrId As String, RoootId As String) As DataSet
            Dim dt As DataSet = New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("Sp_VehiclekilometerBeforeClose", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@branchid", BrId)
            cmd.Parameters.AddWithValue("@rundate", Rundate)
            cmd.Parameters.AddWithValue("@RouteId", RoootId)
            'cmd.Parameters.AddWithValue("@VehicleId", Vehno)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(dt)
            Return dt

        End Function
        Public Function VehicleByBranch(BrId As Integer, Routeid As Integer) As DataSet
            Dim dt As DataSet = New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("Sp_BindVehiclebybranch", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@branchid", BrId)
            cmd.Parameters.AddWithValue("@Routeid", Routeid)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(dt)
            Return dt

        End Function

        Function BindddlEmployeeCodeforEdit(EmployeeID As String, BranchID As String, EMPCode As String) As DataSet      'Added on 12-10-2018
            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("sp_BindEmployeeCodeDetails_Editmode", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@branchid", BranchID)
            cmd.Parameters.AddWithValue("@employeeid", EmployeeID)
            cmd.Parameters.AddWithValue("@EMPCode", EMPCode)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds
        End Function

        Public Function BindddlEmployeeCode(ByVal BranchIDs As String) As DataSet 'Added On 11-10-2018 Mrunmay
            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("sp_BindEmployeeCodeDetails", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@branchids", BranchIDs)
            Dim adr As New SqlDataAdapter(cmd)

            adr.Fill(ds)
            Return ds
        End Function

        Public Function GetEmployeefromEMPCodeDetail(ByVal EmpCode As String) As DataSet 'Added On 12-10-2018 Mrunmay
            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("sp_GetEmployeeDetailfromEMPCode", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@EmpCode", EmpCode)
            Dim adr As New SqlDataAdapter(cmd)

            adr.Fill(ds)
            Return ds
        End Function

        Function GetEmployeeCodeAjax(flag As String, ajaxbrnchid As String, ajaxempid As String, ajaxempcode As String, prefixText As String) As DataSet
            Dim ds As New DataSet()
            Dim cmd1 As SqlCommand = New SqlCommand("sp_GetEmployeeCodeAjax", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.Parameters.AddWithValue("@flag", flag)
            cmd1.Parameters.AddWithValue("@branchid", ajaxbrnchid)
            cmd1.Parameters.AddWithValue("@empid", ajaxempid)
            cmd1.Parameters.AddWithValue("@empcode", ajaxempcode)
            cmd1.Parameters.AddWithValue("@prefixText", prefixText)
            Dim adr As New SqlDataAdapter(cmd1)

            adr.Fill(ds)
            Return ds
        End Function

    End Class
End Namespace