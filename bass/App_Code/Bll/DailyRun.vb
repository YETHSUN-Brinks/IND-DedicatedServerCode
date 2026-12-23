Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class DailyRun
        Inherits System.ComponentModel.Component
        Private _reasonremarks As String
        Private _flag As Integer
        Private _dailyrunatmid As Integer
        Private _dailyruniacid As Integer
        Private _dailyrunatmids As String
        Private _routeids As String
        Private _vendorid As Integer
        Private _vendorname As String
        Private _dailyrunstopids As String
        Private _reasonid As Integer
        Private _oprresult As String '' New 
        Private _dailyrunid As String
        Private _branchid As Integer
        Private _servicetypeid As Integer
        Private _rundate As String
        Private _dayno As String
        Private _runno As String
        Private _routename As String
        Private _runamt As String
        Private _shiftid As Integer
        Private _starttime As String
        Private _endtime As String
        Private _vehicleid As Integer
        Private _atmofficer1empid As Integer
        'Private _atmofficer1empidmisc As String
        Private _atmofficer2empid As Integer
        Private _remarks As String
        Private _isfinalised As String
        Private _iscompleted As String
        Private _branchcode As String
        Private _branchname As String
        Private _timezoneid As Integer
        Private _timezone As String
        Private _shiftname As String
        Private _employeecode As String
        Private _fname As String
        Private _lname As String
        Private _mname As String
        Private _atmoff2code As String
        Private _atmoff2fname As String
        Private _atmoff2lname As String
        Private _atmoff2mname As String
        Private _vehicleno As String
        Private _routeid As String
        Private _routeno As String
        Private _driver As String
        Private _dfname As String
        Private _dlname As String
        Private _dmname As String
        Private _gunman1 As String
        Private _g1fname As String
        Private _g1lname As String
        Private _g1mname As String
        Private _gunman2 As String
        Private _g2fname As String
        Private _g2lname As String
        Private _g2mname As String
        Private _runtypeid As Integer
        Private _branchescalationid As Integer
        Private _stoprundate As String
        Private _ismhlock1 As String
        Private _issnglock1 As String
        Private _manual1 As String
        Private _ismhlock2 As String
        Private _issnglock2 As String
        Private _manual2 As String
        Private _atmids As String
        Private _kmin As Integer
        Private _kmout As Integer

        Private _loader1id As String
        Private _loader1name As String
        Private _loader2name As String
        Private _loader2id As String
        Private _frdate As String
        Private _todate As String
        Private _isclose As String
        Private _isHistoricalRun As String

        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _auditcount As String
        Private _closeseal As String
        Private _cellnumber1 As String
        Private _cellnumber2 As String
        Private _locktypecode As String

        Private _manual As String
        Private _ismhlock As String
        Private _issnglock As String
        Private _dailyrunidlock As String
        Private _regno As String

        Private _atmofficer1_branch As String
        Private _atmofficer2_branch As String
        Private _driver_branch As String
        Private _gunman1_branch As String
        Private _gunman2_branch As String
        Private _loader1_branch As String
        Private _loader2_branch As String
        Private _vehicle_branch As String
        Private _runtype As String

        Private _atmid As Integer
        Private _flmcallid As String
        Private _isroutestarted As String
        Private _isrouteid As Integer
        Private _servicetypename As String
        Private _dt As DataTable
        Private _oldmasterrunatmid As String
        Private _Billtocustomerid As String
        Private _Customer As String
        Private _IsDCVRouteid As Integer
        Private _isperto1 As String
        Private _isperto2 As String
        Private _connectionstring As String
        Private _isIMEINoChanged As Integer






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
        Public Sub New(ByVal dailyrunid As String, ByVal branchid As Integer, ByVal runno As String, ByVal rundate As String)
            _dailyrunid = dailyrunid
            _branchid = branchid
            _rundate = rundate
            _runno = runno
        End Sub
        Public Sub New(ByVal dailyrunid As String, ByVal branchid As Integer, ByVal runno As String, ByVal rundate As String, ByVal isfinalised As String, ByVal isclose As String, ByVal iscompleted As String, ByVal ismhlock As String, ByVal issnglock As String, ByVal manual As String, ByVal dailyrunidlock As String)
            _dailyrunid = dailyrunid
            _branchid = branchid
            _runno = runno
            _rundate = rundate
            _isfinalised = isfinalised
            _isclose = isclose
            _iscompleted = iscompleted
            _ismhlock = ismhlock
            _issnglock = issnglock
            _manual = manual
            _dailyrunidlock = dailyrunidlock
        End Sub
        'Public Sub New(ByVal dailyrunid As String, ByVal branchid As Integer, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As String, ByVal shiftid As Integer, ByVal starttime As String, ByVal endtime As String, ByVal vehicleid As Integer, ByVal atmofficer1empid As Integer, ByVal atmofficer2empid As Integer, ByVal remarks As String, ByVal isfinalised As String, ByVal iscompleted As String, ByVal branchcode As String, ByVal branchname As String, ByVal timezoneid As Integer, ByVal timezone As String, ByVal shiftname As String, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal mname As String, ByVal atmoff2code As String, ByVal atmoff2fname As String, ByVal atmoff2lname As String, ByVal atmoff2mname As String, ByVal vehicleno As String, ByVal Routeid As Integer, ByVal RouteNo As String, ByVal driver As String, ByVal dfname As String, ByVal dlname As String, ByVal dmname As String, ByVal gunman1 As String, ByVal g1fname As String, ByVal g1lname As String, ByVal g1mname As String, ByVal gunman2 As String, ByVal g2fname As String, ByVal g2lname As String, ByVal g2mname As String, ByVal runtypeid As Integer, ByVal branchescalationid As Integer, ByVal stoprundate As String, ByVal ismhlock1 As String, ByVal issnglock1 As String, ByVal manual1 As String, ByVal ismhlock2 As String, ByVal issnglock2 As String, ByVal manual2 As String, ByVal kmin As Integer, ByVal kmout As Integer, ByVal loader1id As String, ByVal loader1name As String, ByVal loader2name As String, ByVal loader2id As String, ByVal isclose As String, ByVal cellnumber1 As String, ByVal cellnumber2 As String, ByVal isHistoricalRun As String, ByVal reasonid As Integer, ByVal atmofficer1_branch As String, ByVal atmofficer2_branch As String, ByVal driver_branch As String, ByVal gunman1_branch As String, ByVal gunman2_branch As String, ByVal loader1_branch As String, ByVal loader2_branch As String, ByVal vehicle_branch As String, ByVal runtype As String)
        '    _dailyrunid = dailyrunid
        '    _branchid = branchid
        '    _rundate = rundate
        '    _dayno = dayno
        '    _runno = runno
        '    _runamt = runamt
        '    _shiftid = shiftid
        '    _starttime = starttime
        '    _endtime = endtime
        '    _vehicleid = vehicleid
        '    _atmofficer1empid = atmofficer1empid
        '    _atmofficer2empid = atmofficer2empid
        '    _remarks = remarks
        '    _isfinalised = isfinalised
        '    _iscompleted = iscompleted
        '    _branchcode = branchcode
        '    _branchname = branchname
        '    _timezoneid = timezoneid
        '    _timezone = timezone
        '    _shiftname = shiftname
        '    _employeecode = employeecode
        '    _fname = fname
        '    _lname = lname
        '    _mname = mname
        '    _atmoff2code = atmoff2code
        '    _atmoff2fname = atmoff2fname
        '    _atmoff2lname = atmoff2lname
        '    _atmoff2mname = atmoff2mname
        '    _vehicleno = vehicleno
        '    _routeid = Routeid
        '    _routeno = RouteNo
        '    _driver = driver
        '    _dfname = dfname
        '    _dlname = dlname
        '    _dmname = dmname
        '    _gunman1 = gunman1
        '    _g1fname = g1fname
        '    _g1lname = g1lname
        '    _g1mname = g1mname
        '    _gunman2 = gunman2
        '    _g2fname = g2fname
        '    _g2lname = g2lname
        '    _g2mname = g2mname
        '    _runtypeid = runtypeid
        '    _branchescalationid = branchescalationid
        '    _stoprundate = stoprundate
        '    _ismhlock1 = ismhlock1
        '    _issnglock1 = issnglock1
        '    _manual1 = manual1
        '    _ismhlock2 = ismhlock2
        '    _issnglock2 = issnglock2
        '    _manual2 = manual2
        '    _kmin = kmin
        '    _kmout = kmout
        '    _loader1id = loader1id
        '    _loader1name = loader1name
        '    _loader2name = loader2name
        '    _loader2id = loader2id
        '    _isclose = isclose
        '    _cellnumber1 = cellnumber1
        '    _cellnumber2 = cellnumber2
        '    _isHistoricalRun = isHistoricalRun
        '    _reasonid = reasonid
        '    _atmofficer1_branch = atmofficer1_branch
        '    _atmofficer2_branch = atmofficer2_branch
        '    _driver_branch = driver_branch
        '    _gunman1_branch = gunman1_branch
        '    _gunman2_branch = gunman2_branch
        '    _loader1_branch = loader1_branch
        '    _loader2_branch = loader2_branch
        '    _vehicle_branch = vehicle_branch
        '    _runtype = runtype
        'End Sub
        Public Sub New(ByVal dailyrunid As String, ByVal branchid As Integer, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As String, ByVal shiftid As Integer, ByVal starttime As String, ByVal endtime As String, ByVal vehicleid As Integer, ByVal atmofficer1empid As Integer, ByVal atmofficer2empid As Integer, ByVal remarks As String, ByVal isfinalised As String, ByVal iscompleted As String, ByVal branchcode As String, ByVal branchname As String, ByVal timezoneid As Integer, ByVal timezone As String, ByVal shiftname As String, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal mname As String, ByVal atmoff2code As String, ByVal atmoff2fname As String, ByVal atmoff2lname As String, ByVal atmoff2mname As String, ByVal vehicleno As String, ByVal Routeid As Integer, ByVal RouteNo As String, ByVal driver As String, ByVal dfname As String, ByVal dlname As String, ByVal dmname As String, ByVal gunman1 As String, ByVal g1fname As String, ByVal g1lname As String, ByVal g1mname As String, ByVal gunman2 As String, ByVal g2fname As String, ByVal g2lname As String, ByVal g2mname As String, ByVal runtypeid As Integer, ByVal branchescalationid As Integer, ByVal stoprundate As String, ByVal ismhlock1 As String, ByVal issnglock1 As String, ByVal manual1 As String, ByVal ismhlock2 As String, ByVal issnglock2 As String, ByVal manual2 As String, ByVal kmin As Integer, ByVal kmout As Integer, ByVal loader1id As String, ByVal loader1name As String, ByVal loader2name As String, ByVal loader2id As String, ByVal isclose As String, ByVal cellnumber1 As String, ByVal cellnumber2 As String, ByVal isHistoricalRun As String, ByVal reasonid As Integer, ByVal regno As String, ByVal atmofficer1_branch As String, ByVal atmofficer2_branch As String, ByVal driver_branch As String, ByVal gunman1_branch As String, ByVal gunman2_branch As String, ByVal loader1_branch As String, ByVal loader2_branch As String, ByVal vehicle_branch As String, ByVal runtype As String, isroutestarted As String, ByVal IsDCVRouteid As Integer, ByVal pertolock1 As String, pertolock2 As String, isIMEINoChanged As Integer)
            _dailyrunid = dailyrunid
            _branchid = branchid
            _rundate = rundate
            _dayno = dayno
            _runno = runno
            _runamt = runamt
            _shiftid = shiftid
            _starttime = starttime
            _endtime = endtime
            _vehicleid = vehicleid
            _atmofficer1empid = atmofficer1empid
            _atmofficer2empid = atmofficer2empid
            _remarks = remarks
            _isfinalised = isfinalised
            _iscompleted = iscompleted
            _branchcode = branchcode
            _branchname = branchname
            _timezoneid = timezoneid
            _timezone = timezone
            _shiftname = shiftname
            _employeecode = employeecode
            _fname = fname
            _lname = lname
            _mname = mname
            _atmoff2code = atmoff2code
            _atmoff2fname = atmoff2fname
            _atmoff2lname = atmoff2lname
            _atmoff2mname = atmoff2mname
            _vehicleno = vehicleno
            _routeid = Routeid
            _routeno = RouteNo
            _driver = driver
            _dfname = dfname
            _dlname = dlname
            _dmname = dmname
            _gunman1 = gunman1
            _g1fname = g1fname
            _g1lname = g1lname
            _g1mname = g1mname
            _gunman2 = gunman2
            _g2fname = g2fname
            _g2lname = g2lname
            _g2mname = g2mname
            _runtypeid = runtypeid
            _branchescalationid = branchescalationid
            _stoprundate = stoprundate
            _ismhlock1 = ismhlock1
            _issnglock1 = issnglock1
            _manual1 = manual1
            _ismhlock2 = ismhlock2
            _issnglock2 = issnglock2
            _manual2 = manual2
            _kmin = kmin
            _kmout = kmout
            _loader1id = loader1id
            _loader1name = loader1name
            _loader2name = loader2name
            _loader2id = loader2id
            _isclose = isclose
            _cellnumber1 = cellnumber1
            _cellnumber2 = cellnumber2
            _isHistoricalRun = isHistoricalRun
            _reasonid = reasonid
            _regno = regno
            _atmofficer1_branch = atmofficer1_branch
            _atmofficer2_branch = atmofficer2_branch
            _driver_branch = driver_branch
            _gunman1_branch = gunman1_branch
            _gunman2_branch = gunman2_branch
            _loader1_branch = loader1_branch
            _loader2_branch = loader2_branch
            _vehicle_branch = vehicle_branch
            _runtype = runtype
            _isroutestarted = isroutestarted
            _IsDCVRouteid = IsDCVRouteid
            _isperto1 = pertolock1
            _isperto2 = pertolock2
            _isIMEINoChanged = isIMEINoChanged
        End Sub

        'Public Sub New(ByVal dailyrunid As String, ByVal branchid As Integer, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As String, ByVal shiftid As Integer, ByVal starttime As String, ByVal endtime As String, ByVal vehicleid As Integer, ByVal atmofficer1empid As Integer, ByVal atmofficer2empid As Integer, ByVal remarks As String, ByVal isfinalised As String, ByVal iscompleted As String, ByVal branchcode As String, ByVal branchname As String, ByVal timezoneid As Integer, ByVal timezone As String, ByVal shiftname As String, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal mname As String, ByVal atmoff2code As String, ByVal atmoff2fname As String, ByVal atmoff2lname As String, ByVal atmoff2mname As String, ByVal vehicleno As String, ByVal Routeid As Integer, ByVal RouteNo As String, ByVal driver As String, ByVal dfname As String, ByVal dlname As String, ByVal dmname As String, ByVal gunman1 As String, ByVal g1fname As String, ByVal g1lname As String, ByVal g1mname As String, ByVal gunman2 As String, ByVal g2fname As String, ByVal g2lname As String, ByVal g2mname As String, ByVal runtypeid As Integer, ByVal branchescalationid As Integer, ByVal stoprundate As String, ByVal ismhlock1 As String, ByVal issnglock1 As String, ByVal manual1 As String, ByVal ismhlock2 As String, ByVal issnglock2 As String, ByVal manual2 As String, ByVal kmin As Integer, ByVal kmout As Integer, ByVal loader1id As String, ByVal loader1name As String, ByVal loader2name As String, ByVal loader2id As String, ByVal isclose As String, ByVal cellnumber1 As String, ByVal cellnumber2 As String, ByVal isHistoricalRun As String, ByVal reasonid As Integer, ByVal regno As String, ByVal atmofficer1_branch As String, ByVal atmofficer2_branch As String, ByVal driver_branch As String, ByVal gunman1_branch As String, ByVal gunman2_branch As String, ByVal loader1_branch As String, ByVal loader2_branch As String, ByVal vehicle_branch As String, ByVal runtype As String, isroutestarted As String, ByVal IsDCVRouteid As Integer, ByVal pertolock1 As String, pertolock2 As String, isIMEINoChanged As Integer, value As Object)
        '    _dailyrunid = dailyrunid
        '    _branchid = branchid
        '    _rundate = rundate
        '    _dayno = dayno
        '    _runno = runno
        '    _runamt = runamt
        '    _shiftid = shiftid
        '    _starttime = starttime
        '    _endtime = endtime
        '    _vehicleid = vehicleid
        '    _atmofficer1empid = atmofficer1empid
        '    _atmofficer2empid = atmofficer2empid
        '    _remarks = remarks
        '    _isfinalised = isfinalised
        '    _iscompleted = iscompleted
        '    _branchcode = branchcode
        '    _branchname = branchname
        '    _timezoneid = timezoneid
        '    _timezone = timezone
        '    _shiftname = shiftname
        '    _employeecode = employeecode
        '    _fname = fname
        '    _lname = lname
        '    _mname = mname
        '    _atmoff2code = atmoff2code
        '    _atmoff2fname = atmoff2fname
        '    _atmoff2lname = atmoff2lname
        '    _atmoff2mname = atmoff2mname
        '    _vehicleno = vehicleno
        '    _routeid = Routeid
        '    _routeno = RouteNo
        '    _driver = driver
        '    _dfname = dfname
        '    _dlname = dlname
        '    _dmname = dmname
        '    _gunman1 = gunman1
        '    _g1fname = g1fname
        '    _g1lname = g1lname
        '    _g1mname = g1mname
        '    _gunman2 = gunman2
        '    _g2fname = g2fname
        '    _g2lname = g2lname
        '    _g2mname = g2mname
        '    _runtypeid = runtypeid
        '    _branchescalationid = branchescalationid
        '    _stoprundate = stoprundate
        '    _ismhlock1 = ismhlock1
        '    _issnglock1 = issnglock1
        '    _manual1 = manual1
        '    _ismhlock2 = ismhlock2
        '    _issnglock2 = issnglock2
        '    _manual2 = manual2
        '    _kmin = kmin
        '    _kmout = kmout
        '    _loader1id = loader1id
        '    _loader1name = loader1name
        '    _loader2name = loader2name
        '    _loader2id = loader2id
        '    _isclose = isclose
        '    _cellnumber1 = cellnumber1
        '    _cellnumber2 = cellnumber2
        '    _isHistoricalRun = isHistoricalRun
        '    _reasonid = reasonid
        '    _regno = regno
        '    _atmofficer1_branch = atmofficer1_branch
        '    _atmofficer2_branch = atmofficer2_branch
        '    _driver_branch = driver_branch
        '    _gunman1_branch = gunman1_branch
        '    _gunman2_branch = gunman2_branch
        '    _loader1_branch = loader1_branch
        '    _loader2_branch = loader2_branch
        '    _vehicle_branch = vehicle_branch
        '    _runtype = runtype
        '    _isroutestarted = isroutestarted
        '    _IsDCVRouteid = IsDCVRouteid
        '    _isperto1 = pertolock1
        '    _isperto2 = pertolock2
        '    _isIMEINoChanged = isIMEINoChanged
        'End Sub

        Public Sub New(ByVal branchname As String, ByVal Rundate As Date, ByVal runno As String, ByVal atmids As String, ByVal auditcount As String, ByVal closseal As String, ByVal locktypecode As String)
            _branchname = branchname
            _rundate = Rundate
            _runno = runno
            _atmids = atmids
            _auditcount = auditcount
            _closeseal = closseal
            _locktypecode = locktypecode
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

        '_locktypecode
#Region "Property"
        Public Property DailyRunIACID() As Integer
            Get
                Return _dailyruniacid
            End Get
            Set(ByVal Value As Integer)
                _dailyruniacid = Value
            End Set
        End Property
        Public Property ConnectionString() As String
            Get
                Return _connectionstring
            End Get
            Set(ByVal Value As String)
                _connectionstring = Value
            End Set
        End Property
        Public Property Reasonremarks() As String
            Get
                Return _reasonremarks
            End Get
            Set(ByVal Value As String)
                _reasonremarks = Value
            End Set
        End Property

        Public Property Flag() As Integer
            Get
                Return _flag
            End Get
            Set(ByVal Value As Integer)
                _flag = Value
            End Set
        End Property


        Public Property isRouteStarted() As String
            Get
                Return _isroutestarted
            End Get
            Set(ByVal Value As String)
                _isroutestarted = Value
            End Set
        End Property
        Public Property flmcallid() As String
            Get
                Return _flmcallid
            End Get
            Set(ByVal Value As String)
                _flmcallid = Value
            End Set
        End Property

        Public Property RouteName() As String
            Get
                Return _routename
            End Get
            Set(ByVal Value As String)
                _routename = Value
            End Set
        End Property
        Public Property DailyrunIdLock() As String
            Get
                Return _dailyrunidlock
            End Get
            Set(ByVal Value As String)
                _dailyrunidlock = Value
            End Set
        End Property
        Public Property Manual() As String
            Get
                Return _manual
            End Get
            Set(ByVal Value As String)
                _manual = Value
            End Set
        End Property
        Public Property isMHlock() As String
            Get
                Return _ismhlock
            End Get
            Set(ByVal Value As String)
                _ismhlock = Value
            End Set
        End Property
        Public Property isSNGlock() As String
            Get
                Return _issnglock
            End Get
            Set(ByVal Value As String)
                _issnglock = Value
            End Set
        End Property
        Public Property isHistoricalRun() As String
            Get
                Return _isHistoricalRun
            End Get
            Set(ByVal Value As String)
                _isHistoricalRun = Value
            End Set
        End Property

        Public Property locktypecode() As String
            Get
                Return _locktypecode
            End Get
            Set(ByVal Value As String)
                _locktypecode = Value
            End Set
        End Property

        Public Property cellnumber1() As String
            Get
                Return _cellnumber1
            End Get
            Set(ByVal Value As String)
                _cellnumber1 = Value
            End Set
        End Property
        Public Property cellnumber2() As String
            Get
                Return _cellnumber2
            End Get
            Set(ByVal Value As String)
                _cellnumber2 = Value
            End Set
        End Property
        Public Property isclose() As String
            Get
                Return _isclose
            End Get
            Set(ByVal Value As String)
                _isclose = Value
            End Set
        End Property
        Public Property frdate() As String
            Get
                Return _frdate
            End Get
            Set(ByVal Value As String)
                _frdate = Value
            End Set
        End Property
        Public Property todate() As String
            Get
                Return _todate
            End Get
            Set(ByVal Value As String)
                _todate = Value
            End Set
        End Property
        Public Property dailyrunstopids() As String
            Get
                Return _dailyrunstopids
            End Get
            Set(ByVal Value As String)
                _dailyrunstopids = Value
            End Set
        End Property
        Public Property loader2name() As String
            Get
                Return _loader2name
            End Get
            Set(ByVal Value As String)
                _loader2name = Value
            End Set
        End Property
        Public Property loader1name() As String
            Get
                Return _loader1name
            End Get
            Set(ByVal Value As String)
                _loader1name = Value
            End Set
        End Property

        Public Property loader1id() As String
            Get
                Return _loader1id
            End Get
            Set(ByVal Value As String)
                _loader1id = Value
            End Set
        End Property
        Public Property loader2id() As String
            Get
                Return _loader2id
            End Get
            Set(ByVal Value As String)
                _loader2id = Value
            End Set
        End Property

        Public Property dailyrunatmid() As Integer
            Get
                Return _dailyrunatmid
            End Get
            Set(ByVal Value As Integer)
                _dailyrunatmid = Value
            End Set
        End Property
        Public Property routenumber() As Integer
            Get
                Return _routeid
            End Get
            Set(ByVal Value As Integer)
                _routeid = Value
            End Set
        End Property
        Public Property servicetypename() As String
            Get
                Return _servicetypename
            End Get
            Set(ByVal Value As String)
                _servicetypename = Value
            End Set
        End Property

        Public Property dailyrunatmids() As String
            Get
                Return _dailyrunatmids
            End Get
            Set(ByVal Value As String)
                _dailyrunatmids = Value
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

        Public Property kmin() As Integer
            Get
                Return _kmin
            End Get
            Set(ByVal Value As Integer)
                _kmin = Value
            End Set
        End Property
        Public Property kmout() As Integer
            Get
                Return _kmout
            End Get
            Set(ByVal Value As Integer)
                _kmout = Value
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

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property
        Public Property servicetypeid() As Integer
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As Integer)
                _servicetypeid = Value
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

        Public Property dayno() As String
            Get
                Return _dayno
            End Get
            Set(ByVal Value As String)
                _dayno = Value
            End Set
        End Property

        Public Property runno() As String
            Get
                Return _runno
            End Get
            Set(ByVal Value As String)
                _runno = Value
            End Set
        End Property

        Public Property runamt() As String
            Get
                Return _runamt
            End Get
            Set(ByVal Value As String)
                _runamt = Value
            End Set
        End Property

        Public Property shiftid() As Integer
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As Integer)
                _shiftid = Value
            End Set
        End Property

        Public Property starttime() As String
            Get
                Return _starttime
            End Get
            Set(ByVal Value As String)
                _starttime = Value
            End Set
        End Property

        Public Property endtime() As String
            Get
                Return _endtime
            End Get
            Set(ByVal Value As String)
                _endtime = Value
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

        Public Property atmofficer1empid() As Integer
            Get
                Return _atmofficer1empid
            End Get
            Set(ByVal Value As Integer)
                _atmofficer1empid = Value
            End Set
        End Property

        Public Property atmofficer2empid() As Integer
            Get
                Return _atmofficer2empid
            End Get
            Set(ByVal Value As Integer)
                _atmofficer2empid = Value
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

        Public Property isfinalised() As String
            Get
                Return _isfinalised
            End Get
            Set(ByVal Value As String)
                _isfinalised = Value
            End Set
        End Property

        Public Property iscompleted() As String
            Get
                Return _iscompleted
            End Get
            Set(ByVal Value As String)
                _iscompleted = Value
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

        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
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

        Public Property shiftname() As String
            Get
                Return _shiftname
            End Get
            Set(ByVal Value As String)
                _shiftname = Value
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

        Public Property lname() As String
            Get
                Return _lname
            End Get
            Set(ByVal Value As String)
                _lname = Value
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

        Public Property atmoff2code() As String
            Get
                Return _atmoff2code
            End Get
            Set(ByVal Value As String)
                _atmoff2code = Value
            End Set
        End Property

        Public Property atmoff2fname() As String
            Get
                Return _atmoff2fname
            End Get
            Set(ByVal Value As String)
                _atmoff2fname = Value
            End Set
        End Property

        Public Property atmoff2lname() As String
            Get
                Return _atmoff2lname
            End Get
            Set(ByVal Value As String)
                _atmoff2lname = Value
            End Set
        End Property

        Public Property atmoff2mname() As String
            Get
                Return _atmoff2mname
            End Get
            Set(ByVal Value As String)
                _atmoff2mname = Value
            End Set
        End Property

        Public Property vehicleno() As String
            Get
                Return _vehicleno
            End Get
            Set(ByVal Value As String)
                _vehicleno = Value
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

        Public Property routeids() As String
            Get
                Return _routeids
            End Get
            Set(ByVal Value As String)
                _routeids = Value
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

        Public Property driver() As String
            Get
                Return _driver
            End Get
            Set(ByVal Value As String)
                _driver = Value
            End Set
        End Property

        Public Property dfname() As String
            Get
                Return _dfname
            End Get
            Set(ByVal Value As String)
                _dfname = Value
            End Set
        End Property

        Public Property dlname() As String
            Get
                Return _dlname
            End Get
            Set(ByVal Value As String)
                _dlname = Value
            End Set
        End Property

        Public Property dmname() As String
            Get
                Return _dmname
            End Get
            Set(ByVal Value As String)
                _dmname = Value
            End Set
        End Property

        Public Property gunman1() As String
            Get
                Return _gunman1
            End Get
            Set(ByVal Value As String)
                _gunman1 = Value
            End Set
        End Property

        Public Property g1fname() As String
            Get
                Return _g1fname
            End Get
            Set(ByVal Value As String)
                _g1fname = Value
            End Set
        End Property

        Public Property g1lname() As String
            Get
                Return _g1lname
            End Get
            Set(ByVal Value As String)
                _g1lname = Value
            End Set
        End Property

        Public Property g1mname() As String
            Get
                Return _g1mname
            End Get
            Set(ByVal Value As String)
                _g1mname = Value
            End Set
        End Property

        Public Property gunman2() As String
            Get
                Return _gunman2
            End Get
            Set(ByVal Value As String)
                _gunman2 = Value
            End Set
        End Property

        Public Property g2fname() As String
            Get
                Return _g2fname
            End Get
            Set(ByVal Value As String)
                _g2fname = Value
            End Set
        End Property

        Public Property g2lname() As String
            Get
                Return _g2lname
            End Get
            Set(ByVal Value As String)
                _g2lname = Value
            End Set
        End Property

        Public Property g2mname() As String
            Get
                Return _g2mname
            End Get
            Set(ByVal Value As String)
                _g2mname = Value
            End Set
        End Property

        Public Property runtypeid() As Integer
            Get
                Return _runtypeid
            End Get
            Set(ByVal Value As Integer)
                _runtypeid = Value
            End Set
        End Property
        Public Property branchescalationid() As Integer
            Get
                Return _branchescalationid
            End Get
            Set(ByVal Value As Integer)
                _branchescalationid = Value
            End Set
        End Property
        Public Property stoprundate() As String
            Get
                Return _stoprundate
            End Get
            Set(ByVal Value As String)
                _stoprundate = Value
            End Set
        End Property
        Public Property ismhlock1() As String
            Get
                Return _ismhlock1
            End Get
            Set(ByVal Value As String)
                _ismhlock1 = Value
            End Set
        End Property

        Public Property issnglock1() As String
            Get
                Return _issnglock1
            End Get
            Set(ByVal Value As String)
                _issnglock1 = Value
            End Set
        End Property

        Public Property manual1() As String
            Get
                Return _manual1
            End Get
            Set(ByVal Value As String)
                _manual1 = Value
            End Set
        End Property

        Public Property ismhlock2() As String
            Get
                Return _ismhlock2
            End Get
            Set(ByVal Value As String)
                _ismhlock2 = Value
            End Set
        End Property

        Public Property issnglock2() As String
            Get
                Return _issnglock2
            End Get
            Set(ByVal Value As String)
                _issnglock2 = Value
            End Set
        End Property

        Public Property manual2() As String
            Get
                Return _manual2
            End Get
            Set(ByVal Value As String)
                _manual2 = Value
            End Set
        End Property
        Public Property atmids() As String
            Get
                Return _atmids
            End Get
            Set(ByVal Value As String)
                _atmids = Value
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
        Public Property closeseal() As String
            Get
                Return _closeseal
            End Get
            Set(ByVal Value As String)
                _closeseal = Value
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

        Public Property oprresult() As String
            Get
                Return _oprresult
            End Get
            Set(ByVal Value As String)
                _oprresult = Value
            End Set
        End Property
        Public Property regno() As String
            Get
                Return _regno
            End Get
            Set(ByVal Value As String)
                _regno = Value
            End Set
        End Property
        Public Property AtmOfficer1_Branch() As String
            Get
                Return _atmofficer1_branch
            End Get
            Set(ByVal Value As String)
                _atmofficer1_branch = Value
            End Set
        End Property
        Public Property AtmOfficer2_Branch() As String
            Get
                Return _atmofficer2_branch
            End Get
            Set(ByVal Value As String)
                _atmofficer2_branch = Value
            End Set
        End Property
        Public Property Driver_Branch() As String
            Get
                Return _driver_branch
            End Get
            Set(ByVal Value As String)
                _driver_branch = Value
            End Set
        End Property
        Public Property Gunman1_Branch() As String
            Get
                Return _gunman1_branch
            End Get
            Set(ByVal Value As String)
                _gunman1_branch = Value
            End Set
        End Property
        Public Property Gunman2_Branch() As String
            Get
                Return _gunman2_branch
            End Get
            Set(ByVal Value As String)
                _gunman2_branch = Value
            End Set
        End Property
        Public Property Loader1_Branch() As String
            Get
                Return _loader1_branch
            End Get
            Set(ByVal Value As String)
                _loader1_branch = Value
            End Set
        End Property
        Public Property Loader2_Branch() As String
            Get
                Return _loader2_branch
            End Get
            Set(ByVal Value As String)
                _loader2_branch = Value
            End Set
        End Property
        Public Property Vehicle_Branch() As String
            Get
                Return _vehicle_branch
            End Get
            Set(ByVal Value As String)
                _vehicle_branch = Value
            End Set
        End Property
        Public Property RunType() As String
            Get
                Return _runtype
            End Get
            Set(ByVal Value As String)
                _runtype = Value
            End Set
        End Property
        Public Property AtmId() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
            End Set
        End Property
        Public Property Vendorname() As String
            Get
                Return _vendorname
            End Get
            Set(ByVal Value As String)
                _vendorname = Value
            End Set
        End Property

        Public Property Vendorid() As Integer
            Get
                Return _vendorid
            End Get
            Set(ByVal Value As Integer)
                _vendorid = Value
            End Set
        End Property

        Public Property dt() As DataTable
            Get
                Return _dt
            End Get
            Set(ByVal Value As DataTable)
                _dt = Value
            End Set
        End Property

         Public Property oldmasterrunatmid() As String
            Get
                Return _oldmasterrunatmid
            End Get
            Set(ByVal Value As String)
                _oldmasterrunatmid = Value
            End Set
        End Property
        Public Property Billtocustomerid() As String
            Get
                Return _Billtocustomerid
            End Get
            Set(ByVal Value As String)
                _Billtocustomerid = Value
            End Set
        End Property

        Public Property Customer() As String
            Get
                Return _Customer
            End Get
            Set(ByVal Value As String)
                _Customer = Value
            End Set
        End Property
        Public Property IsDCVRouteid() As Integer
            Get
                Return _IsDCVRouteid
            End Get
            Set(ByVal Value As Integer)
                _IsDCVRouteid = Value
            End Set
        End Property
        Public Property pertolock1() As String
            Get
                Return _isperto1
            End Get
            Set(ByVal Value As String)
                _isperto1 = Value
            End Set
        End Property
        Public Property pertolock2() As String
            Get
                Return _isperto2
            End Get
            Set(ByVal Value As String)
                _isperto2 = Value
            End Set
        End Property

        Public Property isIMEINoChanged() As Integer
            Get
                Return _isIMEINoChanged
            End Get
            Set(ByVal Value As Integer)
                _isIMEINoChanged = Value
            End Set
        End Property
#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetDailyRun(ByVal isPopulated As Boolean) As DailyRunColloection
            Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,isfinalised,iscompleted,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,routeid,routeno,driver,dfname,dlname,dmname,gunman1,g1fname,g1lname,g1mname,gunman2,g2fname,g2lname,g2mname,runtypeid,branchescalationid,stoprundate,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,kmin,kmout,loader1id,loader1name,loader2name,loader2id,isclose,cellnumber1,cellnumber2 ,isHistoricalrun, reasonid,regno,atmofficer1_branch,atmofficer2_branch,driver_branch,gunman1_branch,gunman2_branch,loader1_branch,loader2_branch,vehicle_branch,runtype,isroutestarted,pertolock1,pertolock2,isIMEINoChanged,0 isDCVRoute from v_DailyRun " & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetDailyRunForRouteSheetPrintOut(ByVal isPopulated As Boolean) As DailyRunColloection

            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@rundate", rundate)
            sqlparams(1) = New SqlParameter("@branchid", branchid)
            sqlparams(2) = New SqlParameter("@runtypeid", runtypeid)
            Return FillDailyRun(GetDataReaderWithSP("SP_GetDailyRun", sqlparams), isPopulated)

        End Function

        Public Function GetAuditCloseSealAtm() As DailyRunColloection
            Dim SqlQuery As String = "Select branchname,rundate,runno,atmid,auditcount,closeseal,locktypecode  from dbo.V_DailyrunAtmCombo " & WhereClause & OrderBy
            Return FillAuditCloseseal(GetDataReader(SqlQuery), False)
        End Function

        ''*********************************** Cahnges Made By Santoh (Start) On 23-Dec-2008 **********************************************
        'Public Function GetDailyRun() As DailyRunColloection
        '    Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,isfinalised,iscompleted,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,routeid,routeno,driver,dfname,dlname,dmname,gunman1,g1fname,g1lname,g1mname,gunman2,g2fname,g2lname,g2mname,runtypeid,branchescalationid,stoprundate,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,kmin,kmout,loader1id,loader1name,loader2name,loader2id,isclose,cellnumber1,cellnumber2,isHistoricalrun, reasonid,regno,atmofficer1_branch,atmofficer2_branch,driver_branch,gunman1_branch,gunman2_branch,loader1_branch,loader2_branch,vehicle_branch,runtype,isroutestarted from v_DailyRun " & WhereClause & OrderBy
        '    Return FillDailyRunNew(GetDataReader(SqlQuery), False)
        'End Function

        Public Function GetDailyRun() As DailyRunColloection
            Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,isfinalised,iscompleted,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,routeid,routeno,driver,dfname,dlname,dmname,gunman1,g1fname,g1lname,g1mname,gunman2,g2fname,g2lname,g2mname,runtypeid,branchescalationid,stoprundate,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,kmin,kmout,loader1id,loader1name,loader2name,loader2id,isclose,cellnumber1,cellnumber2,isHistoricalrun, reasonid,regno,atmofficer1_branch,atmofficer2_branch,driver_branch,gunman1_branch,gunman2_branch,loader1_branch,loader2_branch,vehicle_branch,runtype,isroutestarted,IsDCVRoute,pertolock1,pertolock2,isIMEINoChanged from V_DailyRun1  " & WhereClause & OrderBy
            'Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,isfinalised,iscompleted,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,routeid,routeno,driver,dfname,dlname,dmname,gunman1,g1fname,g1lname,g1mname,gunman2,g2fname,g2lname,g2mname,runtypeid,branchescalationid,stoprundate,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,kmin,kmout,loader1id,loader1name,loader2name,loader2id,isclose,cellnumber1,cellnumber2,isHistoricalrun, reasonid,regno,atmofficer1_branch,atmofficer2_branch,driver_branch,gunman1_branch,gunman2_branch,loader1_branch,loader2_branch,vehicle_branch,runtype,isroutestarted from
            '
            '" & WhereClause & OrderBy
            Return FillDailyRunNewDCV(GetDataReader(SqlQuery), False)
            'Return FillDailyRunNew(GetDataReader(SqlQuery), False)
        End Function

        ''*********************************** Cahnges Made By Santoh (End) On 23-Dec-2008  **********************************************

        ''*********************************** Cahnges Made By Santoh (Start) On 13-Nov-2008 **********************************************
        Public Function GetMaxTimeKm() As SqlDataReader
            '' Select isnull(MAX(DTIME),'00:00') as dtime , MAX(KM)  as kmin FROM V_RSADTIME  where dailyrunid= '588B9EB3-E345-439F-9F4E-F1AD3FA4C41A '
            Query = "Select isnull(MAX(DTIME),'00:00') as dtime , isnull(MAX(KM),'0' ) as kmin, isnull(min(case when DTIME='01/01/1900' then null else DTIME end),'00:00') as st,isnull(min(case when km=0 then null else km end),0) as mkmin,isnull(sum(atmamount),0) as routeliablity FROM V_RSADTIME " & WhereClause & " '"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetTotalRouteLiablity(ByVal DailyrunId As String) As Double
            '' Select isnull(MAX(DTIME),'00:00') as dtime , MAX(KM)  as kmin FROM V_RSADTIME  where dailyrunid= '588B9EB3-E345-439F-9F4E-F1AD3FA4C41A '
            Query = "select isnull(sum(routeliablity),0) from (select isnull(atmamount,0) as routeliablity from t_dailyrunatm where statusid=17 and dailyrunid = '" & DailyrunId & "' union select isnull(amount,0) as routeliablity from t_dailyrunstop where statusid=17 and dailyrunid ='" & DailyrunId & "' ) x"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function


        Public Function GetMaxKm() As SqlDataReader
            Dim Query As String = " SELECT top 1 isnull(kmin,0) AS 'Max' FROM  v_GetVechicleLastKmInReading " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader


        ''**************************** Cahnges Made By Santoh (End) *********************************************



        Public Function GetRun(ByVal isPopulated As Boolean) As DailyRunColloection
            Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,runno,ismhlock,issnglock,manual, isfinalised,isclose,iscompleted,dailyrunidlock from V_RunNo " & WhereClause & OrderBy
            Return FillRunLock(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetRunForTR(ByVal isPopulated As Boolean) As DailyRunColloection
            Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,runno from V_RunNoForTR " & WhereClause & OrderBy
            Return FillRun(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRun(Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRun(DataReader("dailyrunid"), DataReader("branchid"), DataReader("runno"), DataReader("rundate")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillRunLock(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRun(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRun(DataReader("dailyrunid"), DataReader("branchid"), DataReader("runno"), DataReader("rundate"), DataReader("isfinalised"), DataReader("isclose"), DataReader("iscompleted"), DataReader("ismhlock"), DataReader("issnglock"), DataReader("manual"), DataReader("dailyrunidlock")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function FillDailyRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRun(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRun(DataReader("dailyrunid"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("vehicleid"), DataReader("atmofficer1empid"), DataReader("atmofficer2empid"), DataReader("remarks"), DataReader("isfinalised"), DataReader("iscompleted"), DataReader("branchcode"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("shiftname"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("mname"), DataReader("atmoff2code"), DataReader("atmoff2fname"), DataReader("atmoff2lname"), DataReader("atmoff2mname"), DataReader("vehicleno"), DataReader("routeid"), DataReader("routeno"), DataReader("driver"), DataReader("dfname"), DataReader("dlname"), DataReader("dmname"), DataReader("gunman1"), DataReader("g1fname"), DataReader("g1lname"), DataReader("g1mname"), DataReader("gunman2"), DataReader("g2fname"), DataReader("g2lname"), DataReader("g2mname"), DataReader("runtypeid"), DataReader("branchescalationid"), DataReader("stoprundate"), DataReader("ismhlock1"), DataReader("issnglock1"), DataReader("manual1"), DataReader("ismhlock2"), DataReader("issnglock2"), DataReader("manual2"), DataReader("kmin"), DataReader("kmout"), DataReader("loader1id"), DataReader("loader1name"), DataReader("loader2name"), DataReader("loader2id"), DataReader("isclose"), DataReader("cellnumber1"), DataReader("cellnumber2"), DataReader("isHistoricalRun"), DataReader("reasonid"), DataReader("regno"), DataReader("atmofficer1_branch"), DataReader("atmofficer2_branch"), DataReader("driver_branch"), DataReader("gunman1_branch"), DataReader("gunman2_branch"), DataReader("loader1_branch"), DataReader("loader2_branch"), DataReader("vehicle_branch"), DataReader("runtype"), DataReader("isroutestarted"), DataReader("isdcvroute"), DataReader("pertolock1"), DataReader("pertolock2"), DataReader("isIMEINoChanged"))) 'javed'
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillDailyRunNew(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRun(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRun(DataReader("dailyrunid"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("vehicleid"), DataReader("atmofficer1empid"), DataReader("atmofficer2empid"), DataReader("remarks"), DataReader("isfinalised"), DataReader("iscompleted"), DataReader("branchcode"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("shiftname"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("mname"), DataReader("atmoff2code"), DataReader("atmoff2fname"), DataReader("atmoff2lname"), DataReader("atmoff2mname"), DataReader("vehicleno"), DataReader("routeid"), DataReader("routeno"), DataReader("driver"), DataReader("dfname"), DataReader("dlname"), DataReader("dmname"), DataReader("gunman1"), DataReader("g1fname"), DataReader("g1lname"), DataReader("g1mname"), DataReader("gunman2"), DataReader("g2fname"), DataReader("g2lname"), DataReader("g2mname"), DataReader("runtypeid"), DataReader("branchescalationid"), DataReader("stoprundate"), DataReader("ismhlock1"), DataReader("issnglock1"), DataReader("manual1"), DataReader("ismhlock2"), DataReader("issnglock2"), DataReader("manual2"), DataReader("kmin"), DataReader("kmout"), DataReader("loader1id"), DataReader("loader1name"), DataReader("loader2name"), DataReader("loader2id"), DataReader("isclose"), DataReader("cellnumber1"), DataReader("cellnumber2"), DataReader("isHistoricalRun"), DataReader("reasonid"), DataReader("regno"), DataReader("atmofficer1_branch"), DataReader("atmofficer2_branch"), DataReader("driver_branch"), DataReader("gunman1_branch"), DataReader("gunman2_branch"), DataReader("loader1_branch"), DataReader("loader2_branch"), DataReader("vehicle_branch"), DataReader("runtype"), DataReader("isroutestarted"), DataReader("isdcvroute"), DataReader("pertolock1"), DataReader("pertolock2"), DataReader("isIMEINoChanged")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function FillDailyRunNewDCV(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRun(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRun(DataReader("dailyrunid"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("vehicleid"), DataReader("atmofficer1empid"), DataReader("atmofficer2empid"), DataReader("remarks"), DataReader("isfinalised"), DataReader("iscompleted"), DataReader("branchcode"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("shiftname"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("mname"), DataReader("atmoff2code"), DataReader("atmoff2fname"), DataReader("atmoff2lname"), DataReader("atmoff2mname"), DataReader("vehicleno"), DataReader("routeid"), DataReader("routeno"), DataReader("driver"), DataReader("dfname"), DataReader("dlname"), DataReader("dmname"), DataReader("gunman1"), DataReader("g1fname"), DataReader("g1lname"), DataReader("g1mname"), DataReader("gunman2"), DataReader("g2fname"), DataReader("g2lname"), DataReader("g2mname"), DataReader("runtypeid"), DataReader("branchescalationid"), DataReader("stoprundate"), DataReader("ismhlock1"), DataReader("issnglock1"), DataReader("manual1"), DataReader("ismhlock2"), DataReader("issnglock2"), DataReader("manual2"), DataReader("kmin"), DataReader("kmout"), DataReader("loader1id"), DataReader("loader1name"), DataReader("loader2name"), DataReader("loader2id"), DataReader("isclose"), DataReader("cellnumber1"), DataReader("cellnumber2"), DataReader("isHistoricalRun"), DataReader("reasonid"), DataReader("regno"), DataReader("atmofficer1_branch"), DataReader("atmofficer2_branch"), DataReader("driver_branch"), DataReader("gunman1_branch"), DataReader("gunman2_branch"), DataReader("loader1_branch"), DataReader("loader2_branch"), DataReader("vehicle_branch"), DataReader("runtype"), DataReader("isroutestarted"), DataReader("isDCVRoute"), DataReader("pertolock1"), DataReader("pertolock2"), DataReader("isIMEINoChanged")))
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
        Private Function GetDataReaderWithSP(ByVal SP_Name As String, ByVal sqlparams() As SqlParameter) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConnectionString, CommandType.StoredProcedure, SP_Name, sqlparams)
        End Function 'GetDataReader
        Public Function rsDailyRunGetDataReader() As SqlDataReader

            Query = "Select * from v_DailyRunAtm " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function rsDailyRunDRr() As SqlDataReader
            Query = "Select * from v_DailyRun " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function Save() As Integer
            Dim sqlParams(28) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(1) = New SqlParameter("@RUNDATE", rundate)
            sqlParams(2) = New SqlParameter("@stoprundate", rundate)
            sqlParams(3) = New SqlParameter("@DAYNO", dayno)
            sqlParams(4) = New SqlParameter("@RUNNO", runno)
            sqlParams(5) = New SqlParameter("@RUNAMT", runamt)
            sqlParams(6) = New SqlParameter("@SHIFTID", shiftid)
            sqlParams(7) = New SqlParameter("@ROUTEID", routeid)
            sqlParams(8) = New SqlParameter("@STARTTIME", starttime)
            sqlParams(9) = New SqlParameter("@ENDTIME", endtime)
            sqlParams(10) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlParams(11) = New SqlParameter("@ATMOFFICER1EMPID", atmofficer1empid)
            sqlParams(12) = New SqlParameter("@ATMOFFICER2EMPID", atmofficer2empid)
            sqlParams(13) = New SqlParameter("@BRANCHESCALATIONID", branchescalationid)
            sqlParams(14) = New SqlParameter("@DRIVER", driver)
            sqlParams(15) = New SqlParameter("@GUNMAN1", gunman1)
            sqlParams(16) = New SqlParameter("@GUNMAN2", gunman2)
            sqlParams(17) = New SqlParameter("@REMARKS", remarks)
            sqlParams(18) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(19) = New SqlParameter("@reasonid", Me.reasonid)
            sqlParams(20) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(21) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(22) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlParams(23) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlParams(24) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlParams(25) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            sqlParams(26) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlParams(27) = New SqlParameter("@IsDCVRoute", IsDCVRouteid)
            sqlParams(28) = New SqlParameter("@KMOut", kmout)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunT1", sqlParams)
            RetValue = sqlParams(26).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        'Public Function Save() As Integer
        '    Dim sqlParams(26) As SqlParameter
        '    Dim RetValue As Integer
        '    sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
        '    sqlParams(1) = New SqlParameter("@RUNDATE", rundate)
        '    sqlParams(2) = New SqlParameter("@stoprundate", rundate)
        '    sqlParams(3) = New SqlParameter("@DAYNO", dayno)
        '    sqlParams(4) = New SqlParameter("@RUNNO", runno)
        '    sqlParams(5) = New SqlParameter("@RUNAMT", runamt)
        '    sqlParams(6) = New SqlParameter("@SHIFTID", shiftid)
        '    sqlParams(7) = New SqlParameter("@ROUTEID", routeid)
        '    sqlParams(8) = New SqlParameter("@STARTTIME", starttime)
        '    sqlParams(9) = New SqlParameter("@ENDTIME", endtime)
        '    sqlParams(10) = New SqlParameter("@VEHICLEID", vehicleid)
        '    sqlParams(11) = New SqlParameter("@ATMOFFICER1EMPID", atmofficer1empid)
        '    sqlParams(12) = New SqlParameter("@ATMOFFICER2EMPID", atmofficer2empid)
        '    sqlParams(13) = New SqlParameter("@BRANCHESCALATIONID", branchescalationid)
        '    sqlParams(14) = New SqlParameter("@DRIVER", driver)
        '    sqlParams(15) = New SqlParameter("@GUNMAN1", gunman1)
        '    sqlParams(16) = New SqlParameter("@GUNMAN2", gunman2)
        '    sqlParams(17) = New SqlParameter("@REMARKS", remarks)
        '    sqlParams(18) = New SqlParameter("@ADDEDBY", AddedBy)
        '    sqlParams(19) = New SqlParameter("@reasonid", Me.reasonid)
        '    sqlParams(20) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
        '    sqlParams(21) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
        '    sqlParams(22) = New SqlParameter("@driver_branch", Driver_Branch)
        '    sqlParams(23) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
        '    sqlParams(24) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
        '    sqlParams(25) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
        '    sqlParams(26) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunT", sqlParams)
        '    RetValue = sqlParams(26).Value
        '    sqlParams = Nothing
        '    Return RetValue
        'End Function 'Save 
        Public Function MiscSave() As Integer
            Dim sqlParams(25) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(1) = New SqlParameter("@RUNDATE", rundate)
            sqlParams(2) = New SqlParameter("@stoprundate", rundate)
            sqlParams(3) = New SqlParameter("@DAYNO", dayno)
            sqlParams(4) = New SqlParameter("@RUNNO", runno)
            sqlParams(5) = New SqlParameter("@routename", RouteName)
            'sqlParams(5) = New SqlParameter("@RUNAMT", runamt)
            sqlParams(6) = New SqlParameter("@SHIFTID", shiftid)
            sqlParams(7) = New SqlParameter("@ROUTEID", routeid)
            sqlParams(8) = New SqlParameter("@STARTTIME", starttime)
            sqlParams(9) = New SqlParameter("@ENDTIME", endtime)
            sqlParams(10) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlParams(11) = New SqlParameter("@ATMOFFICER1EMPID", atmofficer1empid)
            sqlParams(12) = New SqlParameter("@ATMOFFICER2EMPID", atmofficer2empid)
            'sqlParams(13) = New SqlParameter("@BRANCHESCALATIONID", branchescalationid)
            sqlParams(13) = New SqlParameter("@DRIVER", driver)
            sqlParams(14) = New SqlParameter("@GUNMAN1", gunman1)
            sqlParams(15) = New SqlParameter("@GUNMAN2", gunman2)
            sqlParams(16) = New SqlParameter("@REMARKS", remarks)
            sqlParams(17) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(18) = New SqlParameter("@reasonid", Me.reasonid)
            sqlParams(19) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(20) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(21) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlParams(22) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlParams(23) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlParams(24) = New SqlParameter("@vehicle_branch", Vehicle_Branch)

            sqlParams(25) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertMiscDailyRun", sqlParams)
            RetValue = sqlParams(25).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Misc Save
        Public Function HistoricalSave() As Integer
            Dim sqlParams(33) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(1) = New SqlParameter("@RUNDATE", rundate)
            sqlParams(2) = New SqlParameter("@stoprundate", rundate)
            sqlParams(3) = New SqlParameter("@DAYNO", dayno)
            sqlParams(4) = New SqlParameter("@RUNNO", runno)
            sqlParams(5) = New SqlParameter("@RUNAMT", runamt)
            sqlParams(6) = New SqlParameter("@SHIFTID", shiftid)
            sqlParams(7) = New SqlParameter("@ROUTEID", routeid)
            sqlParams(8) = New SqlParameter("@STARTTIME", starttime)
            sqlParams(9) = New SqlParameter("@ENDTIME", endtime)
            sqlParams(10) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlParams(11) = New SqlParameter("@ATMOFFICER1EMPID", atmofficer1empid)
            sqlParams(12) = New SqlParameter("@ATMOFFICER2EMPID", atmofficer2empid)
            sqlParams(13) = New SqlParameter("@BRANCHESCALATIONID", branchescalationid)
            sqlParams(14) = New SqlParameter("@DRIVER", driver)
            sqlParams(15) = New SqlParameter("@GUNMAN1", gunman1)
            sqlParams(16) = New SqlParameter("@GUNMAN2", gunman2)
            sqlParams(17) = New SqlParameter("@REMARKS", remarks)
            sqlParams(18) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(19) = New SqlParameter("@reasonid", reasonid)
            sqlParams(20) = New SqlParameter("@runtypeid", runtypeid)
            sqlParams(21) = New SqlParameter("@kmout", kmout)
            sqlParams(22) = New SqlParameter("@kmin", kmin)
            sqlParams(23) = New SqlParameter("@loader1id", loader1id)
            sqlParams(24) = New SqlParameter("@loader2id", loader2id)
            sqlParams(25) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(26) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(27) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlParams(28) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlParams(29) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlParams(30) = New SqlParameter("@loader1_branch", Loader1_Branch)
            sqlParams(31) = New SqlParameter("@loader2_branch", Loader2_Branch)
            sqlParams(32) = New SqlParameter("@vehicle_branch", Vehicle_Branch)

            sqlParams(33) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertHistoricalRun", sqlParams)
            RetValue = sqlParams(33).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function UpdateDRATM() As Integer

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@atmids", atmids)
            sqlparams(2) = New SqlParameter("@addedby", AddedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertDailyRunTAtm", sqlparams)
            retvalue = sqlparams(3).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Edit() As Integer

            Dim sqlparams(4) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RouteNo", routeno)
            sqlparams(2) = New SqlParameter("@remarks", remarks)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateRoute", sqlparams)
            retvalue = sqlparams(4).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save

        Public Function CheckRouteDataEntry() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckRouteDataEntry", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function 'Save


        Public Function HistoricalAdocRunEditBefore() As Integer
            Dim sqlparams(35) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RUNAMT", runamt)
            sqlparams(2) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlparams(3) = New SqlParameter("@STARTTIME", starttime)
            sqlparams(4) = New SqlParameter("@ENDTIME", endtime)
            sqlparams(5) = New SqlParameter("@kmout", kmout)
            sqlparams(6) = New SqlParameter("@kmin", kmin)
            sqlparams(7) = New SqlParameter("@ATMOFFICER1EMPID", atmofficer1empid)
            sqlparams(8) = New SqlParameter("@ATMOFFICER2EMPID", atmofficer2empid)
            sqlparams(9) = New SqlParameter("@DRIVER", driver)
            sqlparams(10) = New SqlParameter("@GUNMAN1", gunman1)
            sqlparams(11) = New SqlParameter("@GUNMAN2", gunman2)
            sqlparams(12) = New SqlParameter("@loader1id", loader1id)
            sqlparams(13) = New SqlParameter("@loader2id", loader2id)
            sqlparams(14) = New SqlParameter("@remarks", remarks)
            sqlparams(15) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(16) = New SqlParameter("@reasonid", reasonid)
            sqlparams(17) = New SqlParameter("@GunmanLiablity", 1000000)
            sqlparams(18) = New SqlParameter("@RUNDATE", rundate)
            sqlparams(19) = New SqlParameter("@stoprundate", rundate)
            sqlparams(20) = New SqlParameter("@DAYNO", dayno)
            sqlparams(21) = New SqlParameter("@RUNNO", runno)
            sqlparams(22) = New SqlParameter("@SHIFTID", shiftid)
            sqlparams(23) = New SqlParameter("@ROUTEID", routeid)
            sqlparams(24) = New SqlParameter("@BRANCHESCALATIONID", branchescalationid)
            sqlparams(25) = New SqlParameter("@runtypeid", runtypeid)
            sqlparams(26) = New SqlParameter("@branchid", branchid)
            sqlparams(27) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlparams(28) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlparams(29) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlparams(30) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlparams(31) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlparams(32) = New SqlParameter("@loader1_branch", Loader1_Branch)
            sqlparams(33) = New SqlParameter("@loader2_branch", Loader2_Branch)
            sqlparams(34) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            ''''''''''''''''''''''''
            sqlparams(35) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHistoricalRunBeforeDataEntry", sqlparams)
            retvalue = sqlparams(35).Value
            sqlparams = Nothing
            Return retvalue
        End Function 'Save

        Public Function HistoricalAdocRunEditAfter() As Integer
            Dim sqlparams(35) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RUNAMT", runamt)
            sqlparams(2) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlparams(3) = New SqlParameter("@STARTTIME", starttime)
            sqlparams(4) = New SqlParameter("@ENDTIME", endtime)
            sqlparams(5) = New SqlParameter("@kmout", kmout)
            sqlparams(6) = New SqlParameter("@kmin", kmin)
            sqlparams(7) = New SqlParameter("@ATMOFFICER1EMPID", atmofficer1empid)
            sqlparams(8) = New SqlParameter("@ATMOFFICER2EMPID", atmofficer2empid)
            sqlparams(9) = New SqlParameter("@DRIVER", driver)
            sqlparams(10) = New SqlParameter("@GUNMAN1", gunman1)
            sqlparams(11) = New SqlParameter("@GUNMAN2", gunman2)
            sqlparams(12) = New SqlParameter("@loader1id", loader1id)
            sqlparams(13) = New SqlParameter("@loader2id", loader2id)
            sqlparams(14) = New SqlParameter("@remarks", remarks)
            sqlparams(15) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(16) = New SqlParameter("@reasonid", reasonid)
            sqlparams(17) = New SqlParameter("@GunmanLiablity", 1000000)
            sqlparams(18) = New SqlParameter("@RUNDATE", rundate)
            sqlparams(19) = New SqlParameter("@stoprundate", rundate)
            sqlparams(20) = New SqlParameter("@DAYNO", dayno)
            sqlparams(21) = New SqlParameter("@RUNNO", runno)
            sqlparams(22) = New SqlParameter("@SHIFTID", shiftid)
            sqlparams(23) = New SqlParameter("@ROUTEID", routeid)
            sqlparams(24) = New SqlParameter("@BRANCHESCALATIONID", branchescalationid)
            sqlparams(25) = New SqlParameter("@runtypeid", runtypeid)
            sqlparams(26) = New SqlParameter("@BRANCHID", branchid)
            sqlparams(27) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlparams(28) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlparams(29) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlparams(30) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlparams(31) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlparams(32) = New SqlParameter("@loader1_branch", Loader1_Branch)
            sqlparams(33) = New SqlParameter("@loader2_branch", Loader2_Branch)
            sqlparams(34) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            sqlparams(35) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHistoricalRunAfterDataEntry", sqlparams)
            retvalue = sqlparams(35).Value
            sqlparams = Nothing
            Return retvalue
        End Function 'Save


        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Routeid", routeid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteRoute", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function GetDataReaderRunno() As SqlDataReader
            Dim Query As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,isfinalised,iscompleted,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,routeid,routeno,driver,dfname,dlname,dmname,gunman1,g1fname,g1lname,g1mname,gunman2,g2fname,g2lname,g2mname,runtypeid,branchescalationid,stoprundate from v_DailyRun " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function EditDailRunRS() As Integer
            Dim sqlParams(23) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(2) = New SqlParameter("@driver", driver)
            sqlParams(3) = New SqlParameter("@atmoff2", atmofficer2empid)
            sqlParams(4) = New SqlParameter("@gunman1", gunman1)
            sqlParams(5) = New SqlParameter("@gunman2", gunman2)
            sqlParams(6) = New SqlParameter("@starttime", starttime)
            sqlParams(7) = New SqlParameter("@endtime", endtime)
            sqlParams(8) = New SqlParameter("@kmout", kmout)
            sqlParams(9) = New SqlParameter("@kmin", kmin)
            sqlParams(10) = New SqlParameter("@loader1id", loader1id)
            sqlParams(11) = New SqlParameter("@loader2id", loader2id)
            sqlParams(12) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(13) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(14) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(15) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlParams(16) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlParams(17) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlParams(18) = New SqlParameter("@loader1_branch", Loader1_Branch)
            sqlParams(19) = New SqlParameter("@loader2_branch", Loader2_Branch)
            sqlParams(20) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            sqlParams(21) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlParams(22) = New SqlParameter("@isDCVRoute", IsDCVRouteid)
            sqlParams(23) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRunHeader", sqlParams)
            RetValue = sqlParams(23).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function EditDailRunRSVehicleType() As Integer
            Dim sqlParams(24) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(2) = New SqlParameter("@driver", driver)
            sqlParams(3) = New SqlParameter("@atmoff2", atmofficer2empid)
            sqlParams(4) = New SqlParameter("@gunman1", gunman1)
            sqlParams(5) = New SqlParameter("@gunman2", gunman2)
            sqlParams(6) = New SqlParameter("@starttime", starttime)
            sqlParams(7) = New SqlParameter("@endtime", endtime)
            sqlParams(8) = New SqlParameter("@kmout", kmout)
            sqlParams(9) = New SqlParameter("@kmin", kmin)
            sqlParams(10) = New SqlParameter("@loader1id", loader1id)
            sqlParams(11) = New SqlParameter("@loader2id", loader2id)
            sqlParams(12) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(13) = New SqlParameter("@regno", regno)
            sqlParams(14) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(15) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(16) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlParams(17) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlParams(18) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlParams(19) = New SqlParameter("@loader1_branch", Loader1_Branch)
            sqlParams(20) = New SqlParameter("@loader2_branch", Loader2_Branch)
            sqlParams(21) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            sqlParams(22) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlParams(23) = New SqlParameter("@isDCVRoute", IsDCVRouteid)
            sqlParams(24) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRunHeaderVehicleType", sqlParams)
            RetValue = sqlParams(24).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function CancelDailRunRS() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@reasonid", reasonid)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@oprresult", oprresult) 'oprresult
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAtmCancel", sqlParams)
            RetValue = sqlParams(5).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function CancelDailRunStop() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@reasonid", reasonid)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
			sqlParams(4) = New SqlParameter("@cancelfrom", "eRouting")
            'sqlParams(4) = New SqlParameter("@flag", Flag)
            'sqlParams(5) = New SqlParameter("@reasonremarks", Reasonremarks)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateStopCancel", sqlParams)
            RetValue = sqlParams(5).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function CancelBGSJobInRoute() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyruniacid", DailyRunIACID)
            sqlParams(1) = New SqlParameter("@reasonid", reasonid)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BGS_CancelJOBInRoute", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 



        Public Function BindStopreason() As DataSet
            Dim strStopreason As String = "select rejectedreasonid ,rejectedreason  from t_rejectedreason where isdeleted=0 and parentid=44 order by rejectedreason"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strStopreason)
        End Function

        Public Function BindStopreasonforDSBorCIT() As DataSet
            Dim strStopreason As String = "select rejectedreasonid ,rejectedreason  from t_rejectedreason where isdeleted=0 and parentid=272 order by rejectedreason"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strStopreason)
        End Function


        Public Function TRDailyRunRS() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmids", dailyrunatmids)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@reasonid", reasonid)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunATMTransfers", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function TRDailyRunRSStop() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopids", dailyrunstopids)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@reasonid", reasonid)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunStopTransfers", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function RasignAtm() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmids", dailyrunatmids)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@reasonid", reasonid)
            sqlParams(3) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@addedby", AddedBy)
            sqlParams(6) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunATMTransfersReasign", sqlParams)
            RetValue = sqlParams(7).Value
            sqlParams = Nothing
            Return RetValue

        End Function 'Save  
        Public Function RasignStop() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunstopids", dailyrunstopids)
            sqlParams(1) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(2) = New SqlParameter("@reasonid", reasonid)
            sqlParams(3) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@addedby", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunSTOPTransfersReasign", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function UpdateAtmForNotOpeningLock() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmids", atmids)
            sqlParams(1) = New SqlParameter("@frdate", frdate)
            sqlParams(2) = New SqlParameter("@todate", todate)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DRAtmLockNotOpen", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 


        Public Function FillAuditCloseseal(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRun(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRun(DataReader("branchname"), DataReader("rundate"), DataReader("runno"), DataReader("atmid"), DataReader("auditcount"), DataReader("closeseal"), DataReader("locktypecode")))
                    ' DataReader("branchname"), DataReader("rundate"), DataReader("runno"), DataReader("atmid"), DataReader("auditcount"), DataReader("closeseal")
                    'itmlist.Add(new DailyRunAdd(
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function TransferATMSTOP() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(2) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_TransferATMSTOP", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function TransferATMSTOP_RouteSheet() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(2) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_TransferATMSTOP_RouteSheet", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
	
	 Public Function TransferBGVSCase_RouteSheet() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(2) = New SqlParameter("@addedby", ModifiedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunBGVSCaseTransferReasign_RouteSheet", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 




        Public Function SP_UpdateDailyRunHeader_History() As Integer
            Dim sqlParams(20) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(2) = New SqlParameter("@driver", driver)
            sqlParams(3) = New SqlParameter("@atmoff2", atmofficer2empid)
            sqlParams(4) = New SqlParameter("@gunman1", gunman1)
            sqlParams(5) = New SqlParameter("@gunman2", gunman2)
            sqlParams(6) = New SqlParameter("@starttime", starttime)
            sqlParams(7) = New SqlParameter("@endtime", endtime)
            sqlParams(8) = New SqlParameter("@kmout", kmout)
            sqlParams(9) = New SqlParameter("@kmin", kmin)
            sqlParams(10) = New SqlParameter("@loader1id", loader1id)
            sqlParams(11) = New SqlParameter("@loader2id", loader2id)
            sqlParams(12) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(13) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(14) = New SqlParameter("@driver_branch", Driver_Branch)
            sqlParams(15) = New SqlParameter("@gunman1_branch", Gunman1_Branch)
            sqlParams(16) = New SqlParameter("@gunman2_branch", Gunman2_Branch)
            sqlParams(17) = New SqlParameter("@loader1_branch", Loader1_Branch)
            sqlParams(18) = New SqlParameter("@loader2_branch", Loader2_Branch)
            sqlParams(19) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            Dim x As String
            x = "'" & dailyrunid & "' ," & vehicleid & "', " & driver & "', " & gunman1 & "', " & gunman2 & "', " & "', " & starttime & "', " & endtime & "', " & kmout & _
            "', " & kmin & "', " & loader1id & "', " & loader2id & "', " & ModifiedBy & "'"
            sqlParams(20) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRunHeader_History", sqlParams)
            RetValue = sqlParams(20).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        '' ''Public Function Delete() As Integer
        '' ''    Dim sqlparams(1) As SqlParameter
        '' ''    Dim retvalue As Integer
        '' ''    sqlparams(0) = New SqlParameter("@Routeid", routeid)
        '' ''    sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '' ''    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteRoute", sqlparams)
        '' ''    retvalue = sqlparams(1).Value
        '' ''    sqlparams = Nothing
        '' ''    Return retvalue
        '' ''End Function

        '''' New Changes Made By Santos For REOpen (Start)
        Public Function SP_UpdateAtmReOpen() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunAtmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            'sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateAtmReOpen", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function SP_UpdateStopReopen() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunAtmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateStopReopen", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Sa
        '''' New Changes Made By Santos For REOpen (End)

        '''' New Changes Made By Santos For Sng Cancel Call (Start)
        Public Function rsDailyRunGetDataReaderSng() As SqlDataReader
            Query = "Select * from v_DailyRunAtmCancel " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function UpdateEmployeeToDR() As Integer
            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@atmo1id", atmofficer1empid)
            sqlParams(2) = New SqlParameter("@atmo2id", atmofficer2empid)
            sqlParams(3) = New SqlParameter("@runamt", runamt)
            sqlParams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(5) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(6) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_AssignAtmoToDR", sqlParams)
            RetValue = sqlParams(7).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        '''' New Changes Made By Santos For Sng Cancel Call (End)
        Public Function checkDupAtminRun() As Integer
            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            Dim routeno As Integer
            Dim servicetype As String

            sqlparams(0) = New SqlParameter("@rundate", rundate)
            sqlparams(1) = New SqlParameter("@atmid", atmid)
            sqlparams(2) = New SqlParameter("@branchid", branchid)
            sqlparams(3) = New SqlParameter("@servicetypeid", servicetypeid)

            sqlparams(4) = New SqlParameter("@routeno", SqlDbType.Int, Nothing, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlparams(5) = New SqlParameter("@servicetype", SqlDbType.VarChar, 20, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            sqlparams(6) = New SqlParameter("@retval", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckDuplicateATMinRoute", sqlparams)

            retvalue = sqlparams(6).Value

            If IsDBNull(sqlparams(4).Value) = False Then
                routenumber = sqlparams(4).Value
            End If
            If IsDBNull(sqlparams(5).Value) = False Then
                servicetypename = sqlparams(5).Value
            End If

            sqlparams = Nothing
            Return retvalue
        End Function 'Save
        Public Function GetFlmCallDetails() As DataSet
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@flmcallid", flmcallid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_FlmCallDetails", sqlparams)
        End Function

        Public Function Getproblamsolution() As DataSet

            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@flmcallid", flmcallid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_flmproblam_solution", sqlparams)

        End Function
        Public Function Getcustomerremarks() As DataSet

            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@flmcallid", flmcallid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_FLMCustomerRemarks_FLMROUTE", sqlparams)

        End Function
        Public Function Getbaiplremarks() As DataSet

            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@flmcallid", flmcallid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_FLMBAIPLRemarks_FLMROUTE", sqlparams)

        End Function

        Public Function GetDailyRunStops_HavingNoPickup() As DataSet
            'fetching of the stops having no pickup entry in CDP but trying to close the route
            Dim sqlparams(2) As SqlParameter
            sqlparams(0) = New SqlParameter("@DailyRunID", dailyrunid)
            sqlparams(1) = New SqlParameter("@RunDate", rundate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetDailyRunStops_HavingNoPickup", sqlparams)

        End Function
        Public Function GetDailyRunInOutAmt() As Double
            'fetching the cash reported to vault
            Dim retvalue As Integer
            Dim sqlparams(4) As SqlParameter

            sqlparams(0) = New SqlParameter("@rundate", rundate)
            sqlparams(1) = New SqlParameter("@DailyRunID", dailyrunid)
            sqlparams(2) = New SqlParameter("@AMT", SqlDbType.Money, Nothing, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            sqlparams(3) = New SqlParameter("@retval", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RouteSheetInOutAmt", sqlparams)
            Dim amt As Double
            retvalue = sqlparams(3).Value

            If IsDBNull(sqlparams(2).Value) = False Then
                amt = Convert.ToDouble(sqlparams(2).Value)
            End If

            sqlparams = Nothing
            Return amt
        End Function



        Public Function ValidateReassignRoute() As DataSet
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@DailyRunAtmids", dailyrunatmids)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ValidateReassignRoute", sqlparams)
        End Function

        Public Function GetDailyRun_Archive(ByVal isPopulated As Boolean) As DailyRunColloection
            Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,isfinalised,iscompleted,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,routeid,routeno,driver,dfname,dlname,dmname,gunman1,g1fname,g1lname,g1mname,gunman2,g2fname,g2lname,g2mname,runtypeid,branchescalationid,stoprundate,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,kmin,kmout,loader1id,loader1name,loader2name,loader2id,isclose,cellnumber1,cellnumber2 ,isHistoricalrun, reasonid,regno,atmofficer1_branch,atmofficer2_branch,driver_branch,gunman1_branch,gunman2_branch,loader1_branch,loader2_branch,vehicle_branch,runtype,isroutestarted from V_DailyRun_Archive " & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function GetMergeRunNoDetails() As DataSet
            Dim sqlparams(3) As SqlParameter
            sqlparams(0) = New SqlParameter("@RunTypeId", runtypeid)
            sqlparams(1) = New SqlParameter("@BranchId", branchid)
            sqlparams(2) = New SqlParameter("@RunDate", rundate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMergeRunNoDetails", sqlparams)
        End Function

        'modified for hoilyday run 30112016
        Public Function GetMergeRunNoDetails_Holiday() As DataSet
            Dim sqlparams(3) As SqlParameter
            sqlparams(0) = New SqlParameter("@RunTypeId", runtypeid)
            sqlparams(1) = New SqlParameter("@BranchId", branchid)
            sqlparams(2) = New SqlParameter("@DayNo", dayno)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMergeRunNoDetails_HOLIDAY", sqlparams)
        End Function

        Public Function BindMergeRunType() As DataSet
            Dim strStopreason As String = "Select runtype , runtypeid from T_RunType WHERE runtypeid in (2)"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strStopreason)
        End Function
        Public Function BindMergeServiceType(ByVal servicegroupid As Integer, ByVal servicesubgroupid As Integer) As DataSet
            'Dim strStopreason As String = "select servicetypeid, servicetype from V_ServiceType where servicegroupid =5  and servicesubgroupid = 3 "
            Dim strStopreason As String = "select servicetypeid, servicetype from V_ServiceType where servicegroupid=" & servicegroupid & "And servicesubgroupid=" & servicesubgroupid
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strStopreason)
        End Function

        'New method for merged data
        Public Function InsertAtmInMergedRoute() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@addedby", AddedBy)
            sqlParams(2) = New SqlParameter("@iscompleted", iscompleted)
            sqlParams(3) = New SqlParameter("@udt_InsertMergedRouteAtmData", dt)

            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAtmInMergedRoute", sqlParams)

            sqlParams = Nothing
            Return RetValue
        End Function

       Public Function InsertAtmInMergedRoute_HolidayRun() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@MasterRunId", dailyrunid)
            sqlParams(1) = New SqlParameter("@addedby", AddedBy)
            sqlParams(2) = New SqlParameter("@udt_InsertHRAtm", dt)
            sqlParams(3) = New SqlParameter("@oldmasterrunatmid", oldmasterrunatmid)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertHRAtm", sqlParams)

            sqlParams = Nothing
            Return RetValue
        End Function

        'New method for merged data
        Public Function BindMergeBranchSearchView() As DataSet

            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMergedRouteData", sqlparams)

        End Function
        ' shakti  09.11.2016
        Public Function BindMergeBranchnullatmofficersSearchView() As DataSet

            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMergedRouteDataatmofficernull", sqlparams)

        End Function
        'end



        Public Function BindMergeBranchSearchView_Holiday() As DataSet
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@MasterRunId", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMergedRouteData_Holiday", sqlparams)
        End Function

        Public Function UpdateAtmInMergedRoute() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            'sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunatmid)
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)

            sqlParams(1) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(2) = New SqlParameter("@udt_UpdateMergedRouteAtmData", dt)

            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAtmInMergedRoute", sqlParams)

            sqlParams = Nothing
            Return RetValue
        End Function

        ' shakti 10.11.2016
        Public Function deleteAtmInMergedRoute() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunatmid)

            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_deleteAtmInMergedRoute", sqlParams)

            sqlParams = Nothing
            Return RetValue
        End Function
        'end
        'new method for hoilday run 02122016
        Public Function GetMergeRunNoDetailsForCompletedRoute() As DataSet
            Dim sqlparams(4) As SqlParameter
            sqlparams(0) = New SqlParameter("@RunTypeId", runtypeid)
            sqlparams(1) = New SqlParameter("@BranchId", branchid)
            sqlparams(2) = New SqlParameter("@RunDate", rundate)
            sqlparams(3) = New SqlParameter("@Flag", Flag)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMergeRunNoDetailsForCompletedRoute", sqlparams)
        End Function


        Public Function GetATMOfficerForHoildayRun() As DataSet
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetATMOfficerForHoildayRun", sqlparams)
        End Function

        Public Function GetHolidayRunDetailsRun() As DataSet
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetHoildayRunDetails", sqlparams)
        End Function

        Public Function UpdateAtmOfficerForHoildayRun() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer


            sqlParams(0) = New SqlParameter("@addedby", AddedBy)
            sqlParams(1) = New SqlParameter("@udt_UpdateNewATMOfficerHoildayRun", dt)

            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertHoildayRunATMTransferReasign", sqlParams)

            sqlParams = Nothing
            Return RetValue

        End Function

        Public Function UpdateHoildayRunATMTransfer() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer


            sqlParams(0) = New SqlParameter("@addedby", AddedBy)
            sqlParams(1) = New SqlParameter("@udt_UpdateNewATMOfficerHoildayRun", dt)

            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertHoildayRunATMTransferReasign", sqlParams)

            sqlParams = Nothing
            Return RetValue

        End Function

        'new method for checking ATMOfficer is already assign or not
        Public Function GetATMOfficerCountForDailyRun() As DataSet
            Dim sqlparams(3) As SqlParameter

            sqlparams(0) = New SqlParameter("@DailyRunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@AtmOfficerId", atmofficer1empid)
            sqlparams(2) = New SqlParameter("@BranchId", branchid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetATMOfficerCountForDailyRun", sqlparams)


        End Function

        Public Function GetATMOfficerCountForDailyRunonDate() As DataSet
            Dim sqlparams(3) As SqlParameter

            sqlparams(0) = New SqlParameter("@RunDate", rundate)
            sqlparams(1) = New SqlParameter("@AtmOfficerId", atmofficer1empid)
            sqlparams(2) = New SqlParameter("@BranchId", branchid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetATMOfficerCountForDailyRunonDate", sqlparams)


        End Function
        'Added by Wasim
        Public Function GetATMOfficerCountForRun() As DataSet
            Dim sqlparams(3) As SqlParameter

            sqlparams(0) = New SqlParameter("@RunDate", rundate)
            sqlparams(1) = New SqlParameter("@AtmOfficerId", atmofficer1empid)
            sqlparams(2) = New SqlParameter("@BranchId", branchid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetATMOfficerCountForRun", sqlparams)


        End Function
        'Added by Wasim
        Public Function UpdateATMtoAlreadyAssignRoute() As DataSet
            Dim sqlparams(3) As SqlParameter

            sqlparams(0) = New SqlParameter("@Runno", runno)
            sqlparams(1) = New SqlParameter("@AtmOfficerId", atmofficer1empid)
            'sqlparams(2) = New SqlParameter("@AtmOfficerId2", atmofficer2empid)
            sqlparams(2) = New SqlParameter("@rundate", rundate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRouteForAddATM", sqlparams)


        End Function
        'Added by wasim
        Public Function GetATMOfficerCountForRunATMAssign() As DataSet
            Dim sqlparams(2) As SqlParameter

            sqlparams(0) = New SqlParameter("@RunDate", rundate)
            sqlparams(1) = New SqlParameter("@AtmOfficerId", atmofficer1empid)


            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetATMOfficerCountForRunATMAssign", sqlparams)


        End Function
        Public Function GetVehicleCountForDailyRun() As DataSet
            Dim sqlparams(3) As SqlParameter

            sqlparams(0) = New SqlParameter("@Rundate", rundate)
            sqlparams(1) = New SqlParameter("@VehicleId", vehicleno)
            sqlparams(2) = New SqlParameter("@BranchId", branchid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetVehicleCountForDailyRun", sqlparams)
        End Function
        
        'shakti 15032016
        Public Function Getmasterrunatm() As DataSet
            Dim sqlparams(4) As SqlParameter
            sqlparams(0) = New SqlParameter("@RunTypeId", runtypeid)
            sqlparams(1) = New SqlParameter("@BranchId", branchid)
            sqlparams(2) = New SqlParameter("@DayNo", dayno)
            sqlparams(3) = New SqlParameter("@masterrunid", runno)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetdailyRunNoDetails_HOLIDAY", sqlparams)
        End Function

        Public Function BindMergeRunTypeForDaily() As DataSet
            Dim strStopreason As String = "Select runtype , runtypeid from T_RunType "
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strStopreason)
        End Function

          Public Function GetIndentdata() As DataSet
            Dim sqlparams(2) As SqlParameter

            sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@rundate", rundate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_getindentdata", sqlparams)


        End Function 

        Public Function BindMergeRunTypeForDRRUN() As DataSet
            Dim strStopreason As String = "Select runtype , runtypeid from T_RunType WHERE runtypeid NOT IN (1)"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strStopreason)
        End Function

           Public Function Getdailyrunatm() As DataSet
            Dim sqlparams(5) As SqlParameter
            sqlparams(0) = New SqlParameter("@RunTypeId", runtypeid)
            sqlparams(1) = New SqlParameter("@BranchId", branchid)
            sqlparams(2) = New SqlParameter("@DayNo", dayno)
            sqlparams(3) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(4) = New SqlParameter("@isotherroute", AddedBy)


            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetdailyRunATMNoDetails_HOLIDAY", sqlparams)
        End Function

        ' shakti  19.04.2017
        Public Function ishoilday() As DataSet
            'Dim sqlParams(0) As SqlParameter
            'sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            'BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_getisholiday", sqlParams)
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_getisholiday", sqlparams)

        End Function
        
       Public Function BindGetpendingphotovideo() As DataSet
            Dim connetionString As String
            Dim connection As SqlConnection
            Dim adapter As SqlDataAdapter
            Dim command As New SqlCommand
            'Dim sqlprams As SqlParameter
            Dim ds As New DataSet

            connetionString = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            connection = New SqlConnection(connetionString)
            Dim i As Integer

            connection.Open()
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = "Sp_Getpendingphotovideo"
            command.Parameters.AddWithValue("@date", frdate)
            command.Parameters.AddWithValue("@Branchid", branchcode)
            command.Parameters.AddWithValue("@customer", Customer)
            command.Parameters.AddWithValue("@atmnumber ", atmids)
            command.Parameters.AddWithValue("@routeids ", routeno)
            command.Parameters.AddWithValue("@billtocustomerid ", Billtocustomerid)
            command.Parameters.AddWithValue("@Type", ModifiedBy)

            adapter = New SqlDataAdapter(command)
            adapter.Fill(ds)
            Return ds

        End Function

'Added by Mithila on 20/05/2017
        Public Function UpdateBGVSEmployeeToDR() As Integer
            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            'sqlParams(1) = New SqlParameter("@atmo1id", atmofficer1empid)
            sqlParams(2) = New SqlParameter("@atmo2id", atmofficer2empid)
            'sqlParams(3) = New SqlParameter("@runamt", runamt)
            sqlParams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            'sqlParams(5) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            'sqlParams(6) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_BGVSAssignAtmoToDR", sqlParams)
            RetValue = sqlParams(7).Value
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function InsertdailyrunIAC() As DataSet


            Dim DS As New DataSet()

            DS.Tables.Add("MESSAGE")
            DS.Tables("MESSAGE").Columns.Add("Status")
            DS.Tables("MESSAGE").Columns.Add("Message")

            Dim constring As String = ConfigurationManager.AppSettings("connectionString").ToString()
            Using con As New SqlConnection(constring)
                Using cmd As New SqlCommand("BGS_InsertDailyRunIAC", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@addedby", AddedBy)
                    cmd.Parameters.AddWithValue("@iscompleted", iscompleted)
                    cmd.Parameters.AddWithValue("@udt_InsertDailyRunIACData", dt)
                    cmd.Parameters.Add("@retVal", SqlDbType.VarChar, 50)
                    cmd.Parameters("@retVal").Direction = ParameterDirection.Output
                    cmd.Parameters.Add("@retMessage", SqlDbType.VarChar, 4000)
                    cmd.Parameters("@retMessage").Direction = ParameterDirection.Output
                    con.Open()
                    cmd.ExecuteNonQuery()
                    DS.Tables("MESSAGE").Rows.Add(cmd.Parameters("@retVal").Value.ToString(), cmd.Parameters("@retMessage").Value.ToString())
                    cmd.Dispose()
                    con.Close()
                    con.Dispose()
                End Using
            End Using

            Return DS

            DS.Dispose()




        End Function


        Public Function SubmitUpdatekilometer(Dt As DataTable, Br As String, RUNDATE As Date, ROOTID As String, VehicleId As String, Userid As Integer, ByVal flg As Integer)
            Try
                Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
                con.Open()

                Dim newdt1 As New DataTable
                Dim cmd As SqlCommand
                cmd = New SqlCommand("Sp_Updatekilometerveh", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@updatedata", Dt)
                cmd.Parameters.AddWithValue("@branchid", Br)
                cmd.Parameters.AddWithValue("@rundate", RUNDATE)
                cmd.Parameters.AddWithValue("@RouteId", ROOTID)
                cmd.Parameters.AddWithValue("@VehicleId", VehicleId)
                cmd.Parameters.AddWithValue("@modifiedby", Userid)
                cmd.Parameters.AddWithValue("@flg", flg)
                cmd.ExecuteScalar()
                con.Close()

            Catch ex As Exception
            End Try



        End Function


        Public Function GetDevicetransfer(ByVal branchid As Integer, ByVal rundate As String, ByVal routeid As Integer) As Integer
            Dim sqlparams(3) As SqlParameter
            Dim RetValue As Integer
            sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@rundate", rundate)
            sqlparams(2) = New SqlParameter("@routeid", routeid)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetDevicetransfer", sqlparams)
            RetValue = sqlparams(3).Value

            sqlparams = Nothing
            Return RetValue
        End Function

        Public Function CheckVideoVerifiedOnRoute(ByVal branchid As Integer, ByVal dailyrunid As String) As DataSet
            Dim sqlparams(2) As SqlParameter

            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@branchid", branchid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspCheckVerifyVideoStatusOnRouteClose_VerifyVideo", sqlparams)


        End Function

        Public Function GetBranchWiseImeiMismatchFlag(ByVal branchid As Integer) As Integer
            Dim sqlparams(1) As SqlParameter
            Dim RetValue As Integer
            sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetBranchWiseImeiMismatchFlag", sqlparams)
            RetValue = sqlparams(1).Value

            sqlparams = Nothing
            Return RetValue
        End Function

        Public Function GetDeviceBranchName(ByVal branchid As Integer, ByVal rundate As String, ByVal routeid As Integer) As DataSet
            Dim sqlparams(2) As SqlParameter

            sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@rundate", rundate)
            sqlparams(2) = New SqlParameter("@routeid", routeid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetDeviceBranchName", sqlparams)

        End Function



    End Class

   
End Namespace
