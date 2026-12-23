Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class DailyRunList
        Inherits System.ComponentModel.Component
        Private _dailyrunid As String
        Private _branchid As Integer
        Private _rundate As String
        Private _dayno As String
        Private _runno As String
        Private _runamt As Integer
        Private _shiftid As Integer
        Private _routeid As Integer
        Private _starttime As String
        Private _endtime As String
        Private _vehicleid As Integer
        Private _atmofficer1empid As Integer
        Private _atmofficer2empid As Integer
        Private _remarks As String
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

        Private _dailyrunatmid As Integer
        Private _atmid As String
        Private _arrivaltime As String
        Private _servicetypeid As String
        Private _atmamount As Integer
        Private _isfinalised As Integer
        Private _atmnumber As String
        Private _landmarkname As String
        Private _customername As String
        Private _lowerlocktypeid As Integer
        Private _lowerlocktypecode As String
        Private _upperlocktypeid As Integer
        Private _upperlocktypecode As String

        Private _updated As String
        Private _locationname As String
        Private _distkmfrombranch As String

        Private _runtypeid As String
        Private _runtype As String
        Private _iscompleted As String


        Private _WhereClause As String
        Private _AddedBy As Integer
        Private _OrderBy As String

        Private _locktypecode As String
        Private _isclose As Integer
        Private _statusid As Integer
        Private _runtyperemarks As String
        Private _ishoilday As String
        Private _isallowed As String
        Private _IsDCVRoute As Integer


#Region "Property"
        Public Property runtyperemarks() As String
            Get
                Return _runtyperemarks
            End Get
            Set(ByVal Value As String)
                _runtyperemarks = Value
            End Set
        End Property
        Public Property ishoilday() As String
            Get
                Return _ishoilday
            End Get
            Set(ByVal Value As String)
                _ishoilday = Value
            End Set
        End Property

        Public Property isallowed() As String
            Get
                Return _isallowed
            End Get
            Set(ByVal Value As String)
                _isallowed = Value
            End Set
        End Property
        Public Property IsDCVRoute() As Integer
            Get
                Return _IsDCVRoute
            End Get
            Set(ByVal Value As Integer)
                _IsDCVRoute = Value
            End Set
        End Property
        Public Property StatusID() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property
        Public Property IsClose() As Integer
            Get
                Return _isclose
            End Get
            Set(ByVal Value As Integer)
                _isclose = Value
            End Set
        End Property
        Public Property LockTypeCode() As String
            Get
                Return _locktypecode
            End Get
            Set(ByVal Value As String)
                _locktypecode = Value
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
        Public Property runtype() As String
            Get
                Return _runtype
            End Get
            Set(ByVal Value As String)
                _runtype = Value
            End Set
        End Property
        Public Property runtypeid() As String
            Get
                Return _runtypeid
            End Get
            Set(ByVal Value As String)
                _runtypeid = Value
            End Set
        End Property

        Public Property lowerlocktypeid() As Integer
            Get
                Return _lowerlocktypeid
            End Get
            Set(ByVal Value As Integer)
                _lowerlocktypeid = Value
            End Set
        End Property
        Public Property AddedBy() As Integer
            Get
                Return _AddedBy
            End Get
            Set(ByVal Value As Integer)
                _AddedBy = Value
            End Set
        End Property
        Public Property lowerlocktypecode() As String
            Get
                Return _lowerlocktypecode
            End Get
            Set(ByVal Value As String)
                _lowerlocktypecode = Value
            End Set
        End Property
        Public Property upperlocktypeid() As Integer
            Get
                Return _upperlocktypeid
            End Get
            Set(ByVal Value As Integer)
                _upperlocktypeid = Value
            End Set
        End Property
        Public Property upperlocktypecode() As String
            Get
                Return _upperlocktypecode
            End Get
            Set(ByVal Value As String)
                _upperlocktypecode = Value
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
        Public Property atmid() As String
            Get
                Return _atmid
            End Get
            Set(ByVal Value As String)
                _atmid = Value
            End Set
        End Property

        Public Property arrivaltime() As String
            Get
                Return _arrivaltime
            End Get
            Set(ByVal Value As String)
                _arrivaltime = Value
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

        Public Property atmamount() As Integer
            Get
                Return _atmamount
            End Get
            Set(ByVal Value As Integer)
                _atmamount = Value
            End Set
        End Property
        Public Property isfinalised() As Integer
            Get
                Return _isfinalised
            End Get
            Set(ByVal Value As Integer)
                _isfinalised = Value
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
        Public Property landmarkname() As String
            Get
                Return _landmarkname
            End Get
            Set(ByVal Value As String)
                _landmarkname = Value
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

        Public Property runamt() As Integer
            Get
                Return _runamt
            End Get
            Set(ByVal Value As Integer)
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
        Public Property routeid() As Integer
            Get
                Return _routeid

            End Get
            Set(ByVal Value As Integer)
                _routeid = Value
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

        Public Property timezoneid() As String
            Get
                Return _timezoneid
            End Get
            Set(ByVal Value As String)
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
        Public Property distkmfrombranch() As String
            Get
                Return _distkmfrombranch
            End Get
            Set(ByVal Value As String)
                _distkmfrombranch = Value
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
        Public Property updated() As String
            Get
                Return _updated
            End Get
            Set(ByVal Value As String)
                _updated = Value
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


        Public Property WhereClause() As String
            Get
                Return _WhereClause
            End Get
            Set(ByVal Value As String)
                _WhereClause = Value
            End Set
        End Property 'BranchId
        Public Property OrderBy() As String
            Get
                Return _OrderBy
            End Get
            Set(ByVal Value As String)
                _OrderBy = Value
            End Set
        End Property 'BranchId
#End Region

#Region " Component Designer generated code "

        Public Sub New(ByVal dailyrunid As String, ByVal branchid As Integer, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As Integer, ByVal shiftid As String, ByVal starttime As String, ByVal endtime As String, ByVal vehicleid As Integer, ByVal atmofficer1empid As Integer, ByVal atmofficer2empid As Integer, ByVal remarks As String, ByVal branchcode As String, ByVal branchname As String, ByVal timezoneid As Integer, ByVal timezone As String, ByVal shiftname As String, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal mname As String, ByVal atmoff2code As String, ByVal atmoff2fname As String, ByVal atmoff2lname As String, ByVal atmoff2mname As String, ByVal vehicleno As String, ByVal isfinalised As Integer, ByVal runtypeid As String, ByVal runtype As String, ByVal iscompleted As Integer, ByVal routeid As Integer, ByVal runtyperemarks As String, ByVal ishoilday As String, ByVal isallowed As String, ByVal IsDCVRoute As Integer)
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
            _isfinalised = isfinalised
            _runtypeid = runtypeid
            _runtype = runtype
            _iscompleted = iscompleted
            _routeid = routeid
            _runtyperemarks = runtyperemarks
            _ishoilday = ishoilday
            _isallowed = isallowed
            _IsDCVRoute = IsDCVRoute
        End Sub

        Public Sub New(ByVal dailyrunid As String, ByVal branchid As Integer, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As Integer, ByVal shiftid As String, ByVal starttime As String, ByVal endtime As String, ByVal vehicleid As Integer, ByVal atmofficer1empid As Integer, ByVal atmofficer2empid As Integer, ByVal remarks As String, ByVal branchcode As String, ByVal branchname As String, ByVal timezoneid As Integer, ByVal timezone As String, ByVal shiftname As String, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal mname As String, ByVal atmoff2code As String, ByVal atmoff2fname As String, ByVal atmoff2lname As String, ByVal atmoff2mname As String, ByVal vehicleno As String, ByVal isfinalised As Integer, ByVal runtypeid As String, ByVal runtype As String, ByVal iscompleted As Integer, ByVal routeid As Integer, ByVal runtyperemarks As String, ByVal ishoilday As String)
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
            _isfinalised = isfinalised
            _runtypeid = runtypeid
            _runtype = runtype
            _iscompleted = iscompleted
            _routeid = routeid
            _runtyperemarks = runtyperemarks
            _ishoilday = ishoilday
        End Sub
        Public Sub New(ByVal dailyrunatmid As Integer, ByVal dailyrunid As String, ByVal atmid As Integer, ByVal arrivaltime As String, ByVal servicetypeid As Integer, ByVal atmamount As Integer, ByVal remarks As String, ByVal branchid As Integer, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As Integer, ByVal shiftid As Integer, ByVal starttime As String, ByVal endtime As String, ByVal isfinalised As Integer, ByVal atmnumber As String, ByVal landmarkname As String, ByVal customername As String, ByVal lowerlocktypeid As Integer, ByVal lowerlocktypecode As String, ByVal upperlocktypeid As Integer, ByVal upperlocktypecode As String, ByVal updated As String, ByVal locationname As String, ByVal distkmfrombranch As String)
            _dailyrunatmid = dailyrunatmid
            _dailyrunid = dailyrunid
            _atmid = atmid
            _arrivaltime = arrivaltime
            _servicetypeid = servicetypeid
            _atmamount = atmamount
            _remarks = remarks
            _branchid = branchid
            _rundate = rundate
            _dayno = dayno
            _runno = runno
            _runamt = runamt
            _shiftid = shiftid
            _starttime = starttime
            _endtime = endtime
            _isfinalised = isfinalised
            _atmnumber = atmnumber
            _landmarkname = landmarkname
            _customername = customername
            _lowerlocktypeid = lowerlocktypeid
            _lowerlocktypecode = lowerlocktypecode
            _upperlocktypeid = upperlocktypeid
            _upperlocktypecode = upperlocktypecode
            _updated = updated
            _locationname = locationname
            _distkmfrombranch = distkmfrombranch
        End Sub
        Public Sub New(ByVal dailyrunid As String, ByVal dailyrunatmid As Integer, ByVal atmid As Integer, ByVal atmnumber As String, ByVal locktypecode As String, ByVal isclose As Integer, ByVal iscompleted As Integer, ByVal statusid As Integer)
            _dailyrunid = dailyrunid
            _dailyrunatmid = dailyrunatmid
            _atmid = atmid
            _atmnumber = atmnumber
            _locktypecode = locktypecode
            _isclose = isclose
            _iscompleted = iscompleted
            _statusid = statusid
        End Sub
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

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetDailyRunNotFinalised(ByVal isPopulated As Boolean) As DailyRunListCollection
            Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,routeid,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,isfinalised,runtypeid,runtype,iscompleted,runtyperemarks,ishoilday from V_DailyRunNotFinalised  " & WhereClause & OrderBy
            Return FillDailyRunNotFinalised(GetDataReader(SqlQuery), isPopulated)
        End Function

        'Public Function GetDailyRunNotFinalised_new(ByVal isPopulated As Boolean) As DailyRunListCollection
        '    Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,routeid,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,isfinalised,runtypeid,runtype,iscompleted,runtyperemarks,ishoilday,isallowed from V_DailyRunNotFinalised_new  " & WhereClause & OrderBy
        '    Return FillDailyRunNotFinalised_new(GetDataReader(SqlQuery), isPopulated)
        'End Function
        Public Function GetDailyRunNotFinalised_new(ByVal isPopulated As Boolean) As DailyRunListCollection
            'Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,routeid,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,isfinalised,runtypeid,runtype,iscompleted,runtyperemarks,ishoilday,isallowed from V_DailyRunNotFinalised_new  " & WhereClause & OrderBy
            Dim SqlQuery As String = "Select dailyrunid,branchid,rundate,dayno,runno,runamt,routeid,shiftid,starttime,endtime,vehicleid,atmofficer1empid,atmofficer2empid,remarks,branchcode,branchname,timezoneid,timezone,shiftname,employeecode,fname,lname,mname,atmoff2code,atmoff2fname,atmoff2lname,atmoff2mname,vehicleno,isfinalised,runtypeid,runtype,iscompleted,runtyperemarks,ishoilday,isallowed,IsDCVRoute from V_DailyRunNotFinalised_new1  " & WhereClause & OrderBy
            Return FillDailyRunNotFinalised_new(GetDataReader(SqlQuery), isPopulated)
        End Function
        'Public Function FillDailyRunNotFinalised_new(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunListCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunListCollection
        '    Dim fNextResult As Boolean = True
        '    If isPopulated Then itmList.Add(New DailyRunList(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New DailyRunList(DataReader("dailyrunid"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("vehicleid"), DataReader("atmofficer1empid"), DataReader("atmofficer2empid"), DataReader("remarks"), DataReader("branchcode"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("shiftname"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("mname"), DataReader("atmoff2code"), DataReader("atmoff2fname"), DataReader("atmoff2lname"), DataReader("atmoff2mname"), DataReader("vehicleno"), DataReader("isfinalised"), DataReader("runtypeid"), DataReader("runtype"), DataReader("iscompleted"), DataReader("routeid"), DataReader("runtyperemarks"), DataReader("ishoilday"), DataReader("isallowed")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    DataReader.Close()
        '    DataReader = Nothing
        '    Return itmList
        '    itmList = Nothing
        'End Function
        Public Function FillDailyRunNotFinalised_new(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunListCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunListCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunList(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunList(DataReader("dailyrunid"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("vehicleid"), DataReader("atmofficer1empid"), DataReader("atmofficer2empid"), DataReader("remarks"), DataReader("branchcode"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("shiftname"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("mname"), DataReader("atmoff2code"), DataReader("atmoff2fname"), DataReader("atmoff2lname"), DataReader("atmoff2mname"), DataReader("vehicleno"), DataReader("isfinalised"), DataReader("runtypeid"), DataReader("runtype"), DataReader("iscompleted"), DataReader("routeid"), DataReader("runtyperemarks"), DataReader("ishoilday"), DataReader("isallowed"), DataReader("IsDCVRoute")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillDailyRunNotFinalised(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunListCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunListCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunList(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunList(DataReader("dailyrunid"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("vehicleid"), DataReader("atmofficer1empid"), DataReader("atmofficer2empid"), DataReader("remarks"), DataReader("branchcode"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("shiftname"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("mname"), DataReader("atmoff2code"), DataReader("atmoff2fname"), DataReader("atmoff2lname"), DataReader("atmoff2mname"), DataReader("vehicleno"), DataReader("isfinalised"), DataReader("runtypeid"), DataReader("runtype"), DataReader("iscompleted"), DataReader("routeid"), DataReader("runtyperemarks"), DataReader("ishoilday")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetDailyRunAtmNotFinalised(ByVal isPopulated As Boolean) As DailyRunListCollection
            Dim SqlQuery As String = "Select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername from V_DailyRunAtmNotFinalised " & WhereClause & OrderBy
            Return FillDailyRunAtmNotFinalised(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetDailyRunAtmNotFinalised() As SqlDataReader
            Dim SqlQuery As String = "Select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,upperlocktypeid,upperlocktypecode,updated,locationname,distkmfrombranch,iscompleted  from V_DailyRunAtmStop " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetDailyRunAtmWithLockTypeForTransfer(ByVal isPopulated As Boolean) As DailyRunListCollection
            Dim SqlQuery As String = "Select dailyrunid,dailyrunatmid,atmid,atmnumber + '-' + locktypecode as atmnumber,locktypecode,isclose,iscompleted,statusid  from V_GetAtmWithLockTypeForTransfer " & WhereClause & OrderBy
            Return FillDailyRunAtmWithLockTypeForTransfer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillDailyRunAtmWithLockTypeForTransfer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunListCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunListCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunList(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunList(DataReader("dailyrunid"), DataReader("dailyrunatmid"), DataReader("atmid"), DataReader("atmnumber"), DataReader("locktypecode"), DataReader("isclose"), DataReader("iscompleted"), DataReader("statusid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetAtmoff() As Integer
            Dim officer As Integer
            Dim SqlQuery As String = "Select atmofficer1empid from V_DailyRunNotFinalised " & WhereClause & OrderBy
            officer = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
            Return officer
        End Function
        Public Function GetCountLock() As Integer
            Dim rv As Integer
            Dim SqlQuery As String = "Select count(*) From V_DailyRunAtmStop " & WhereClause & OrderBy
            rv = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
            Return rv
        End Function
        Public Function GetDailyRunAtm() As SqlDataReader
            Dim SqlQuery As String = "Select distinct atmid,atmnumber,locationname,landmarkname,distkmfrombranch, '' as arrivaltime, 0 as servicetypeid,serviceid as servicegroupid,stoptypeid  from V_Atm " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function

        Public Function FillDailyRunAtmNotFinalised(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunListCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunListCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunList(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunList(DataReader("dailyrunatmid"), DataReader("dailyrunid"), DataReader("atmid"), DataReader("arrivaltime"), DataReader("servicetypeid"), DataReader("atmamount"), DataReader("remarks"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("isfinalised"), DataReader("atmnumber"), DataReader("landmarkname"), DataReader("customername"), DataReader("lowerlocktypeid"), DataReader("lowerlocktypecode"), DataReader("upperlocktypeid"), DataReader("upperlocktypecode"), DataReader("updated"), DataReader("locationname"), DataReader("distkmfrombranch")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function DRAtmSave() As Integer

            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlparams(2) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlparams(3) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlparams(4) = New SqlParameter("@AddedBy", AddedBy)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunAtmT", sqlparams)
            retvalue = sqlparams(5).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DrAtmDelete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteDailyRunAtm", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function CheckDRAtmbeforeDelete() As Long

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckDRAtmbeforeDelete", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function CheckDRunIDbeforeDelete() As Long

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckDRunIDbeforeDelete", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function CheckBeatStopInRouteBeforeDelete_Finalization() As Long

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@rundate", rundate)
            sqlparams(2) = New SqlParameter("@branchid", branchid)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspCheckBeatStop_DeleteRoute_Finalization", sqlparams)
            retvalue = sqlparams(3).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DrStopDelete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteDailyRunStop", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DrDelete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteDailyRun", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DrAtmUpdate() As Integer
            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlparams(1) = New SqlParameter("@amount", atmamount)
            sqlparams(2) = New SqlParameter("@modifiedby", AddedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRunAtmAmount", sqlparams)
            retvalue = sqlparams(3).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DrStopUpdate() As Integer
            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunstopid", dailyrunatmid)
            sqlparams(1) = New SqlParameter("@amount", atmamount)
            sqlparams(2) = New SqlParameter("@modifiedby", AddedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRunStopAmount", sqlparams)
            retvalue = sqlparams(3).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DrAtmUpdateAll() As Integer
            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@runamt", runamt)
            sqlparams(2) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlparams(3) = New SqlParameter("@atmofficer2empid", atmofficer2empid)
            sqlparams(4) = New SqlParameter("@modifiedby", AddedBy)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDailyRunAmount", sqlparams)
            retvalue = sqlparams(5).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DrComplete() As Integer
            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@modifiedby", AddedBy)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DailyRunComplete", sqlparams)
            retvalue = sqlparams(2).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        'new method added for hoilday run
        Public Function RemoveUnassignATMOfficer() As Integer
            Dim sqlparams(21) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_DeleteUnassignATMOfficer", sqlparams)

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function GetUnassignATMOfficer() As DataTable
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)

            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetUnassignATMOfficer", sqlparams)
            sqlparams = Nothing
            Return ds.Tables(0)
        End Function

        Public Function GetCountATMOfficer() As DataTable
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)

            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetCountOfATMOfficer", sqlparams)
            sqlparams = Nothing
            Return ds.Tables(0)
        End Function
    End Class
End Namespace
