Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class MasterRun
        Inherits System.ComponentModel.Component

        Private _masterrunid As Integer
        Private _branchid As String
        Private _branchname As String
        Private _timezoneid As String
        Private _timezone As String
        Private _dayno As Int16
        Private _daynos As String
        Private _runno As String
        Private _shiftid As String
        Private _shiftname As String
        Private _starttime As String
        Private _endtime As String
        Private _branchescalationid As String
        Private _escalationno As String
        Private _vehicleid As String
        Private _vehicleno As String
        Private _atmofficer1empid As String
        Private _atmofficer1empname As String
        Private _atmofficer2empid As String
        Private _atmofficer2empname As String
        Private _remarks As String
        Private _routeid As String
        Private _ismhlock1 As String
        Private _issnglock1 As String
        Private _manual1 As String
        Private _ismhlock2 As String
        Private _issnglock2 As String
        Private _manual2 As String
        Private _routeno As String
        Private _atmids As String
        Private _iscomplete As String
        Private _atmstopcount As Integer
        Private _arrivaltime As String
        Private _servicetypeid As String

        Private _sourceMRid As String
        Private _sourcerouteid As String
        Private _stopids As String
        Private _targetrouteids As String
        Private _targetMRids As String
        Private _stoptype As String

        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _atmofficer1_branch As String
        Private _atmofficer2_branch As String
        Private _vehicle_branch As String

        Private _isCITRoute As Integer
        Private _isHolidayRun As Integer
        Private _runtypeid As Integer
        Private _runtype As String
        Private _Hatchtype As String
        Private _ModifiOn As String
        Private _isdcvroute As Integer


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
        Public Sub New(ByVal masterrunid As Integer, ByVal branchid As String, ByVal branchname As String, ByVal timezoneid As String, ByVal timezone As String, ByVal dayno As Int16, ByVal runno As String, ByVal shiftid As String, ByVal shiftname As String, ByVal starttime As String, ByVal endtime As String, ByVal branchescalationid As String, ByVal escalationno As String, ByVal vehicleid As String, ByVal vehicleno As String, ByVal atmofficer1empid As String, ByVal atmofficer1empname As String, ByVal atmofficer2empid As String, ByVal atmofficer2empname As String, ByVal remarks As String, ByVal routeid As String, ByVal ismhlock1 As String, ByVal issnglock1 As String, ByVal manual1 As String, ByVal ismhlock2 As String, ByVal issnglock2 As String, ByVal manual2 As String, ByVal routeno As String, ByVal iscomplete As String, ByVal atmstopcount As Integer, ByVal atmofficer1_branch As String, ByVal atmofficer2_branch As String, ByVal vehicle_branch As String, ByVal runtypeid As Integer, ByVal runtype As String, ByVal HatchType As String, ByVal isDCVRoute As Integer, ByVal isCITRoute As Integer, ByVal isHolidayRun As Integer)
            _masterrunid = masterrunid
            _branchid = branchid
            _branchname = branchname
            _timezoneid = timezoneid
            _timezone = timezone
            _dayno = dayno
            _runno = runno
            _shiftid = shiftid
            _shiftname = shiftname
            _starttime = starttime
            _endtime = endtime
            _branchescalationid = branchescalationid
            _escalationno = escalationno
            _vehicleid = vehicleid
            _vehicleno = vehicleno
            _atmofficer1empid = atmofficer1empid
            _atmofficer1empname = atmofficer1empname
            _atmofficer2empid = atmofficer2empid
            _atmofficer2empname = atmofficer2empname
            _remarks = remarks
            _routeid = routeid
            _ismhlock1 = ismhlock1
            _issnglock1 = issnglock1
            _manual1 = manual1
            _ismhlock2 = ismhlock2
            _issnglock2 = issnglock2
            _manual2 = manual2
            _routeno = routeno
            _iscomplete = iscomplete
            _atmstopcount = atmstopcount
            _atmofficer1_branch = atmofficer1_branch
            _atmofficer2_branch = atmofficer2_branch
            _vehicle_branch = vehicle_branch
            _runtypeid = runtypeid
            _runtype = runtype
            _Hatchtype = HatchType
            _isdcvroute = isDCVRoute
            _isCITRoute = isCITRoute
            _isHolidayRun = isHolidayRun
        End Sub
        Public Sub New(ByVal masterrunid As Integer, ByVal branchid As String, ByVal branchname As String, ByVal runno As String)
            _masterrunid = masterrunid
            _branchid = branchid
            _branchname = branchname
            _runno = runno
        End Sub

        Public Sub New(ByVal masterrunid As Integer, ByVal branchid As String, ByVal routeid As Integer, ByVal runno As String, ByVal dayno As Integer, ByVal shiftid As Integer)
            _masterrunid = masterrunid
            _branchid = branchid
            _routeid = routeid
            _runno = runno
            _dayno = dayno
            _shiftid = shiftid
        End Sub
        Public Sub New(ByVal dayno As Integer, ByVal runno As String, ByVal branchid As String)
            _branchid = branchid
            _runno = runno
            _dayno = dayno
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
        Public Property isDCVRoute() As Integer
            Get
                Return _isdcvroute
            End Get
            Set(ByVal Value As Integer)
                _isdcvroute = Value
            End Set
        End Property


        Public Property isHolidayRun() As Integer
            Get
                Return _isHolidayRun
            End Get
            Set(ByVal Value As Integer)
                _isHolidayRun = Value
            End Set
        End Property


        Public Property isCITRoute() As Integer
            Get
                Return _isCITRoute
            End Get
            Set(ByVal Value As Integer)
                _isCITRoute = Value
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
        Public Property runtype() As String
            Get
                Return _runtype
            End Get
            Set(ByVal Value As String)
                _runtype = Value
            End Set
        End Property
        Public Property HatchType() As String
            Get
                Return _Hatchtype
            End Get
            Set(ByVal Value As String)
                _Hatchtype = Value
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
        Public Property Vehicle_Branch() As String
            Get
                Return _vehicle_branch
            End Get
            Set(ByVal Value As String)
                _vehicle_branch = Value
            End Set
        End Property
        Public Property daynos() As String
            Get
                Return _daynos
            End Get
            Set(ByVal Value As String)
                _daynos = Value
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
        Public Property stoptype() As String
            Get
                Return _stoptype
            End Get
            Set(ByVal Value As String)
                _stoptype = Value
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

        Public Property sourceMRid() As String
            Get
                Return _sourceMRid
            End Get
            Set(ByVal Value As String)
                _sourceMRid = Value
            End Set
        End Property

        Public Property sourcerouteid() As String
            Get
                Return _sourcerouteid
            End Get
            Set(ByVal Value As String)
                _sourcerouteid = Value
            End Set
        End Property

        Public Property stopids() As String
            Get
                Return _stopids
            End Get
            Set(ByVal Value As String)
                _stopids = Value
            End Set
        End Property
        Public Property targetrouteids() As String
            Get
                Return _targetrouteids
            End Get
            Set(ByVal Value As String)
                _targetrouteids = Value
            End Set
        End Property
        Public Property targetMRids() As String
            Get
                Return _targetMRids
            End Get
            Set(ByVal Value As String)
                _targetMRids = Value
            End Set
        End Property
        Public Property atmstopcount() As Integer
            Get
                Return _atmstopcount
            End Get
            Set(ByVal Value As Integer)
                _atmstopcount = Value
            End Set
        End Property
        Public Property iscomplete() As String
            Get
                Return _iscomplete
            End Get
            Set(ByVal Value As String)
                _iscomplete = iscomplete
            End Set
        End Property

        Public Property routeno() As String
            Get
                Return _routeno
            End Get
            Set(ByVal Value As String)
                _routeno = routeno
            End Set
        End Property
        Public Property masterrunid() As Integer
            Get
                Return _masterrunid
            End Get
            Set(ByVal Value As Integer)
                _masterrunid = Value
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

        Public Property dayno() As Int16
            Get
                Return _dayno
            End Get
            Set(ByVal Value As Int16)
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

        Public Property shiftid() As String
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As String)
                _shiftid = Value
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

        Public Property branchescalationid() As String
            Get
                Return _branchescalationid
            End Get
            Set(ByVal Value As String)
                _branchescalationid = Value
            End Set
        End Property

        Public Property escalationno() As String
            Get
                Return _escalationno
            End Get
            Set(ByVal Value As String)
                _escalationno = Value
            End Set
        End Property

        Public Property vehicleid() As String
            Get
                Return _vehicleid
            End Get
            Set(ByVal Value As String)
                _vehicleid = Value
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

        Public Property atmofficer1empid() As String
            Get
                Return _atmofficer1empid
            End Get
            Set(ByVal Value As String)
                _atmofficer1empid = Value
            End Set
        End Property

        Public Property atmofficer1empname() As String
            Get
                Return _atmofficer1empname
            End Get
            Set(ByVal Value As String)
                _atmofficer1empname = Value
            End Set
        End Property

        Public Property atmofficer2empid() As String
            Get
                Return _atmofficer2empid
            End Get
            Set(ByVal Value As String)
                _atmofficer2empid = Value
            End Set
        End Property

        Public Property atmofficer2empname() As String
            Get
                Return _atmofficer2empname
            End Get
            Set(ByVal Value As String)
                _atmofficer2empname = Value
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
        Public Property routeid() As String
            Get
                Return _routeid
            End Get
            Set(ByVal Value As String)
                _routeid = Value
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
	Public Property ModifiOn As String
            Get
                Return _ModifiOn
            End Get
            Set(value As String)
                _ModifiOn = value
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
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetMasterRun(ByVal isPopulated As Boolean) As MasterRunColloection
            Dim SqlQuery As String = "Select masterrunid,branchid,branchname,timezoneid,timezone,dayno,runno,shiftid,shiftname,starttime,endtime,branchescalationid,escalationno,vehicleid,vehicleno,atmofficer1empid,atmofficer1empname,atmofficer2empid,atmofficer2empname,remarks,routeid,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,routeno,iscomplete,atmstopcount,atmofficer1_branch,atmofficer2_branch,vehicle_branch,runtypeid,runtype,HatchType,isdcvroute,isnull(isCITRoute,0) isCITRoute,isnull(isHolidayRun,0) isHolidayRun from V_MasterRun " & WhereClause & OrderBy
            Return FillMasterRun(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetMasterRunForRpt(ByVal isPopulated As Boolean) As MasterRunColloection
            Dim SqlQuery As String = "Select masterrunid,branchid,branchname,runno from v_MasterRun " & WhereClause & OrderBy
            Return FillMasterRunForRpt(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetMasterRunRD() As SqlDataReader
            Dim SqlQuery As String = "Select masterrunid,branchid,branchname,timezoneid,timezone,dayno,runno,shiftid,shiftname,starttime,endtime,branchescalationid,escalationno,vehicleid,vehicleno,atmofficer1empid,atmofficer1empname,atmofficer2empid,atmofficer2empname,remarks,routeid,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,routeno from V_MasterRun " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function

        Public Function GetDayATM() As SqlDataReader
            Dim SqlQuery As String = "select distinct T_MasterRun.dayno, case when T_MasterRun.dayno = 1 then 'MON' else case when T_MasterRun.dayno = 2 then 'TUE' else case when T_MasterRun.dayno = 3 then 'WED' else case when T_MasterRun.dayno = 4 then 'THU' else case when T_MasterRun.dayno = 5 then 'FRI' else case when T_MasterRun.dayno = 6 then 'SAT' else case when T_MasterRun.dayno = 7 then 'SUN' end end end end end end end as dayname from T_MasterRun,T_MasterRunAtm  where  T_MasterRun.masterrunid in(select masterrunid from T_MasterRun where branchid = " & branchid & " and routeid = " & routeid & ") and T_MasterRunAtm.atmid = " & atmids & " order by dayno"
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetDaySTOP() As SqlDataReader
            Dim SqlQuery As String = "select distinct T_MasterRun.dayno, case when T_MasterRun.dayno = 1 then 'MON' else case when T_MasterRun.dayno = 2 then 'TUE' else case when T_MasterRun.dayno = 3 then 'WED' else case when T_MasterRun.dayno = 4 then 'THU' else case when T_MasterRun.dayno = 5 then 'FRI' else case when T_MasterRun.dayno = 6 then 'SAT' else case when T_MasterRun.dayno = 7 then 'SUN' end end end end end end end as dayname from T_MasterRun,T_MasterRunStop where  T_MasterRun.masterrunid in(select masterrunid from T_MasterRun where branchid = " & branchid & " and routeid = " & routeid & ") and T_MasterRunStop.stopid = " & atmids & " order by dayno"
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetMasterRun() As MasterRunColloection
            Dim SqlQuery As String = "Select masterrunid,branchid,branchname,timezoneid,timezone,dayno,runno,shiftid,shiftname,starttime,endtime,branchescalationid,escalationno,ISNULL(vehicleid,0) as vehicleid,vehicleno,ISNULL( atmofficer1empid,0) as atmofficer1empid,ISNULL(atmofficer1empname,'-') as atmofficer1empname,atmofficer2empid,atmofficer2empname,remarks,routeid,ismhlock1,issnglock1,manual1,ismhlock2,issnglock2,manual2,routeno,iscomplete,atmstopcount,atmofficer1_branch,atmofficer2_branch,vehicle_branch,runtypeid,runtype,HatchType,isnull(isdcvroute,0) isdcvroute,isnull(isCITRoute,0) isCITRoute,isnull(isHolidayRun,0) isHolidayRun from v_MasterRun " & WhereClause & OrderBy
            Return FillMasterRun(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetMREmpLockInfo() As SqlDataReader
            Dim query As String = "select masterrunid,routeid,runno,atmofficer1empid,ismhlock1,issnglock1,manual1,atmofficer2empid,ismhlock2,issnglock2,manual2 from V_GetMasterRunEmployeeLockInfo " & WhereClause
            Return GetDataReader(query)
        End Function
        Public Function GetAtmStop() As SqlDataReader
            Dim SqlQuery As String = "select masterrunid,masterrunatmid,atmid,atmnumber,flg,arrivaltime,servicetypeid,servicetype from V_GetTransferAtmStopMR " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetRunNo(ByVal isPopulated As Boolean) As MasterRunColloection
            Dim SqlQuery As String = "select masterrunid,branchid,routeid,runno,dayno,shiftid from V_GetTransferToRunnoMR " & WhereClause & OrderBy
            Return FillRunNo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetDuplicateAtm() As SqlDataReader
            Dim SqlQuery As String = "select runno from V_MasterRunatm " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetDuplicateStop() As SqlDataReader
            Dim SqlQuery As String = "select runno from V_MasterRunstop " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetRunNo() As SqlDataReader
            Dim SqlQuery As String = "select masterrunid,branchid,routeid,runno,dayno,shiftid,status from V_GetTransferToRunnoMR " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetRunNoforvalidate() As DataSet
            Dim SqlQuery As String = "select routeid from T_MasterRun " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function FillRunNo(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As MasterRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New MasterRun(Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New MasterRun(DataReader("masterrunid"), DataReader("branchid"), DataReader("routeid"), DataReader("runno"), DataReader("dayno"), DataReader("shiftid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function FillMasterRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As MasterRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New MasterRun(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New MasterRun(DataReader("masterrunid"), DataReader("branchid"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("dayno"), DataReader("runno"), DataReader("shiftid"), DataReader("shiftname"), DataReader("starttime"), DataReader("endtime"), DataReader("branchescalationid"), DataReader("escalationno"), DataReader("vehicleid"), DataReader("vehicleno"), IIf(IsDBNull(DataReader("atmofficer1empid")), "", DataReader("atmofficer1empid")), IIf(IsDBNull(DataReader("atmofficer1empname")), "", DataReader("atmofficer1empname")), DataReader("atmofficer2empid"), DataReader("atmofficer2empname"), DataReader("remarks"), DataReader("routeid"), DataReader("ismhlock1"), DataReader("issnglock1"), DataReader("manual1"), DataReader("ismhlock2"), DataReader("issnglock2"), DataReader("manual2"), DataReader("routeno"), DataReader("iscomplete"), DataReader("atmstopcount"), DataReader("atmofficer1_branch"), DataReader("atmofficer2_branch"), DataReader("vehicle_branch"), DataReader("runtypeid"), DataReader("runtype"), DataReader("HatchType"), DataReader("isDCVRoute"), DataReader("isCITRoute"), DataReader("isHolidayRun")))

                    'itmList.Add(New MasterRun(DataReader("masterrunid"), DataReader("branchid"), DataReader("branchname"), DataReader("timezoneid"), DataReader("timezone"), DataReader("dayno"), DataReader("runno"), DataReader("shiftid"), DataReader("shiftname"), DataReader("starttime"), DataReader("endtime"), DataReader("branchescalationid"), DataReader("escalationno"), DataReader("vehicleid"), DataReader("vehicleno"), DataReader("atmofficer1empid"), DataReader("atmofficer1empname"), DataReader("atmofficer2empid"), DataReader("atmofficer2empname"), DataReader("remarks"), DataReader("routeid"), DataReader("ismhlock1"), DataReader("issnglock1"), DataReader("manual1"), DataReader("ismhlock2"), DataReader("issnglock2"), DataReader("manual2"), DataReader("routeno"), DataReader("iscomplete"), DataReader("atmstopcount"), DataReader("atmofficer1_branch"), DataReader("atmofficer2_branch"), DataReader("vehicle_branch"), DataReader("runtypeid"), DataReader("runtype"), DataReader("HatchType")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillMasterRunForRpt(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As MasterRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New MasterRun(Nothing, Nothing, Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New MasterRun(DataReader("masterrunid"), DataReader("branchid"), DataReader("branchname"), DataReader("runno")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function Save() As Integer

            Dim sqlParams(22) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@routeid", routeid)
            sqlParams(2) = New SqlParameter("@timezoneid", timezoneid)
            sqlParams(3) = New SqlParameter("@dayno", dayno)
            sqlParams(4) = New SqlParameter("@runno", runno)
            sqlParams(5) = New SqlParameter("@shiftid", shiftid)
            sqlParams(6) = New SqlParameter("@starttime", starttime)
            sqlParams(7) = New SqlParameter("@endtime", endtime)
            sqlParams(8) = New SqlParameter("@branchescalationid", branchescalationid)
            sqlParams(9) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(10) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlParams(11) = New SqlParameter("@atmofficer2empid", atmofficer2empid)
            sqlParams(12) = New SqlParameter("@remarks", remarks)
            sqlParams(13) = New SqlParameter("@addedby", AddedBy)
            sqlParams(14) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(15) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(16) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            sqlParams(17) = New SqlParameter("@runtypeid", runtypeid)
            sqlParams(18) = New SqlParameter("@Hatchtype", HatchType)
            sqlParams(19) = New SqlParameter("@isDCVRoute", isDCVRoute)
            sqlParams(20) = New SqlParameter("@isCITRoute", isCITRoute)
            sqlParams(21) = New SqlParameter("@isHolidayRun", isHolidayRun)
            sqlParams(22) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertMasterRun", sqlParams)
            RetValue = sqlParams(22).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        'Added by Wasim
        Public Function ValidateAtmOfficer() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(1) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlParams(2) = New SqlParameter("@dayno", dayno)

            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ValidateMasterRun", sqlParams)
            ' RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        'Added by Wasim
        Public Function ValidateAtmVehicle() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(1) = New SqlParameter("@dayno", dayno)

            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ValidateMasterRunVehicle", sqlParams)
            ' RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        'Added by Wasim
        Public Function ValidateAtmOfficer2() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmofficer2empid", atmofficer2empid)
            sqlParams(1) = New SqlParameter("@dayno", dayno)

            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ValidateMasterAtmoff2", sqlParams)
            ' RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        'Added by Wasim
        Public Function ValidateRoute() As DataSet

            Dim sqlParams(3) As SqlParameter
            'Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@shiftid", shiftid)
            sqlParams(2) = New SqlParameter("@day", dayno)

            'sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRouteForMR", sqlParams)
            ' RetValue = sqlParams(5).Value

            sqlParams = Nothing
            'Return RetValue
        End Function
        Public Function Edit() As Integer

            Dim sqlParams(23) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@routeid", routeid)
            sqlParams(3) = New SqlParameter("@timezoneid", timezoneid)
            sqlParams(4) = New SqlParameter("@dayno", dayno)
            sqlParams(5) = New SqlParameter("@runno", runno)
            sqlParams(6) = New SqlParameter("@shiftid", shiftid)
            sqlParams(7) = New SqlParameter("@starttime", starttime)
            sqlParams(8) = New SqlParameter("@endtime", endtime)
            sqlParams(9) = New SqlParameter("@branchescalationid", branchescalationid)
            sqlParams(10) = New SqlParameter("@vehicleid", vehicleid)
            sqlParams(11) = New SqlParameter("@atmofficer1empid", atmofficer1empid)
            sqlParams(12) = New SqlParameter("@atmofficer2empid", atmofficer2empid)
            sqlParams(13) = New SqlParameter("@remarks", remarks)
            sqlParams(14) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(15) = New SqlParameter("@atmofficer1_branch", AtmOfficer1_Branch)
            sqlParams(16) = New SqlParameter("@atmofficer2_branch", AtmOfficer2_Branch)
            sqlParams(17) = New SqlParameter("@vehicle_branch", Vehicle_Branch)
            sqlParams(18) = New SqlParameter("@runtypeid", runtypeid)
            sqlParams(19) = New SqlParameter("@Hatchtype", HatchType)
            sqlParams(20) = New SqlParameter("@isDCVRoute", isDCVRoute)
            sqlParams(21) = New SqlParameter("@isCITRoute", isCITRoute)
            sqlParams(22) = New SqlParameter("@isHolidayRun", isHolidayRun)
            sqlParams(23) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateMasterRun", sqlParams)
            RetValue = sqlParams(23).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        'modified 30112016 for hoilydayrun
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunid", masterrunid)
            'sqlparams(1) = New SqlParameter("@deletedby", AddedBy)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteMasterRun", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function CopySave() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@dayno", dayno)
            sqlParams(3) = New SqlParameter("@runnno", runno)
            sqlParams(4) = New SqlParameter("@shiftid", shiftid)
            sqlParams(5) = New SqlParameter("@routeid", routeid)
            sqlParams(6) = New SqlParameter("@addedby", AddedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CopyMasterRun", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function UpdateMRATM() As Integer

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlparams(1) = New SqlParameter("@atmids", atmids)
            sqlparams(2) = New SqlParameter("@addedby", AddedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertMasterRunAtm", sqlparams)
            retvalue = sqlparams(3).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function EditMRATM() As Integer

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlparams(1) = New SqlParameter("@atmids", atmids)
            sqlparams(2) = New SqlParameter("@addedby", AddedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertMasterRunAtm", sqlparams)
            retvalue = sqlparams(3).Value

            sqlparams = Nothing
            Return retvalue
        End Function


        Public Function TransferATMSTOP() As Integer

            Dim sqlparams(10) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmid", atmids)
            sqlparams(1) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlparams(2) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlparams(3) = New SqlParameter("@stoptype", stoptype)
            sqlparams(4) = New SqlParameter("@targetMRids", targetMRids)
            sqlparams(5) = New SqlParameter("@sourcemrid", masterrunid)
            sqlparams(6) = New SqlParameter("@addedby", AddedBy)
            sqlparams(7) = New SqlParameter("@BRANCHID", branchid)
            sqlparams(8) = New SqlParameter("@SourceRouteID", routeid)
            sqlparams(9) = New SqlParameter("@DayNO", daynos)
            sqlparams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_TransferAtmStopMR", sqlparams)
            retvalue = sqlparams(10).Value
            sqlparams = Nothing
            Return retvalue
        End Function


        Public Sub UpdateIncompleteFLAGMR()

            Dim sqlparams(2) As SqlParameter
            'Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@days", daynos)
            sqlparams(1) = New SqlParameter("@routeid", routeid)
            sqlparams(2) = New SqlParameter("@branchid", branchid)
            'sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateIsCompleteFlagMR", sqlparams)
            'retvalue = sqlparams(2).Value

            sqlparams = Nothing
            'Return retvalue
        End Sub
	Public Function BindHolidayRun() As DataSet
            Dim retvalue As String
            Dim sqlparams(2) As SqlParameter
            sqlparams(0) = New SqlParameter("@brancid", branchid)
            sqlparams(1) = New SqlParameter("@Holidaydate", ModifiOn)
            'sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_HideDailyrunType", sqlparams)
            
        End Function

        'new runtype  6 has been added 30112016
        Public Function GetRuntype() As DataSet
            Dim SqlQuery As String = "select runtypeid,remarks from T_RunType  where runtypeid in (2,4,6)"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function
        Public Function GetRuntypeWithoutHolidayRun() As DataSet
            Dim SqlQuery As String = "select runtypeid,remarks from T_RunType  where runtypeid in (2,4)"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function
        'new method for master hoilyday run
        Public Function DeleteAtmFromMasterRun_Holiday() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@masterrunatmid", runtypeid)
            sqlParams(1) = New SqlParameter("@AtmId", atmids)
            sqlParams(2) = New SqlParameter("@MasterRunId", masterrunid)
            sqlParams(3) = New SqlParameter("@deletedby", AddedBy)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..Sp_DeleteAtmFromMasterRun", sqlParams)
            RetValue = sqlParams(1).Value

            sqlParams = Nothing
            Return RetValue
        End Function

        'new method for master hoilyday run
        Public Function FillMasterRun_Holiday(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As MasterRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New MasterRun(Nothing, Nothing, Nothing))

            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New MasterRun(DataReader("dayno"), DataReader("runno"), DataReader("branchid")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        'new method for master hoilyday run
        Public Function GetMasterRun_Holiday() As MasterRunColloection
            Dim SqlQuery As String = "SELECT distinct dayno,runno,branchid FROM T_MasterRun MR LEFT JOIN T_masterrunatm MRA ON MR.masterrunid = MRA.masterrunid " & WhereClause
            Return FillMasterRun_Holiday(GetDataReader(SqlQuery), False)
        End Function
    End Class
End Namespace
