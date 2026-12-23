Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class DailyRunAtmForOpen
        Inherits System.ComponentModel.Component
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _atmid As String
        Private _arrivaltime As String
        Private _servicetypeid As String
        Private _atmamount As String
        Private _remarks As String
        Private _branchid As String
        Private _rundate As String
        Private _dayno As String
        Private _runno As String
        Private _runamt As String
        Private _shiftid As String
        Private _starttime As String
        Private _endtime As String
        Private _isfinalised As String
        Private _atmnumber As String
        Private _landmarkname As String
        Private _customername As String
        Private _lowerlocktypeid As String
        Private _lowerlocktypecode As String
        Private _lowerlockserial As String
        Private _upperlocktypeid As String
        Private _upperlocktypecode As String
        Private _upperlockserial As String
        Private _atmofficer1empid As String
        Private _rsp1 As String
        Private _rsp2 As String
        Private _snglockno As String
        Private _oprresult As String
        Private _tkid As String
        Private _WhereClause As String

        Private _AddedBy As Integer
        Private _OrderBy As String

        Private _routeid As String
        Private _newatmofficerid As String
        Private _oldatmofficerid As String
        Private _atmislockclose As String
        Private _comboislockclose As String
        Private _newatmofficer As String
        Private _oldatmofficer As String
        Private _olddailyrunatmid As String
        Private _newsnglockno As String

#Region "property"
        Public Property OldDailyRunAtmId() As String
            Get
                Return _olddailyrunatmid
            End Get
            Set(ByVal Value As String)
                _olddailyrunatmid = Value
            End Set
        End Property
        Public Property RouteId() As String
            Get
                Return _routeid
            End Get
            Set(ByVal Value As String)
                _routeid = Value
            End Set
        End Property
        Public Property NewAtmOfficerId() As String
            Get
                Return _newatmofficerid
            End Get
            Set(ByVal Value As String)
                _newatmofficerid = Value
            End Set
        End Property
        Public Property OldAtmOfficerId() As String
            Get
                Return _oldatmofficerid
            End Get
            Set(ByVal Value As String)
                _oldatmofficerid = Value
            End Set
        End Property
        Public Property AtmIsLockClose() As String
            Get
                Return _atmislockclose
            End Get
            Set(ByVal Value As String)
                _atmislockclose = Value
            End Set
        End Property
        Public Property ComboIsLockClose() As String
            Get
                Return _comboislockclose
            End Get
            Set(ByVal Value As String)
                _comboislockclose = Value
            End Set
        End Property
        Public Property NewAtmOfficer() As String
            Get
                Return _newatmofficer
            End Get
            Set(ByVal Value As String)
                _newatmofficer = Value
            End Set
        End Property
        Public Property OldAtmOfficer() As String
            Get
                Return _oldatmofficer
            End Get
            Set(ByVal Value As String)
                _oldatmofficer = Value
            End Set
        End Property


        Public Property tkid() As String
            Get
                Return _tkid
            End Get
            Set(ByVal Value As String)
                _tkid = Value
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
        Public Property dailyrunatmid() As String
            Get
                Return _dailyrunatmid
            End Get
            Set(ByVal Value As String)
                _dailyrunatmid = Value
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

        Public Property atmamount() As String
            Get
                Return _atmamount
            End Get
            Set(ByVal Value As String)
                _atmamount = Value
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

        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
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

        Public Property runamt() As String
            Get
                Return _runamt
            End Get
            Set(ByVal Value As String)
                _runamt = Value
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

        Public Property isfinalised() As String
            Get
                Return _isfinalised
            End Get
            Set(ByVal Value As String)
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
        Public Property lowerlocktypeid() As String
            Get
                Return _lowerlocktypeid
            End Get
            Set(ByVal Value As String)
                _lowerlocktypeid = Value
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

        Public Property lowerlockserial() As String
            Get
                Return _lowerlockserial
            End Get
            Set(ByVal Value As String)
                _lowerlockserial = Value
            End Set
        End Property

        Public Property upperlocktypeid() As String
            Get
                Return _upperlocktypeid
            End Get
            Set(ByVal Value As String)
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

        Public Property upperlockserial() As String
            Get
                Return _upperlockserial
            End Get
            Set(ByVal Value As String)
                _upperlockserial = Value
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

        Public Property snglockno() As String
            Get
                Return _snglockno
            End Get
            Set(ByVal Value As String)
                _snglockno = Value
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
        Public Property NewSngLockNo() As String
            Get
                Return _newsnglockno
            End Get
            Set(ByVal Value As String)
                _newsnglockno = Value
            End Set
        End Property 'BranchId
#End Region

#Region " Component Designer generated code "
        Public Sub New(ByVal dailyrunatmid As String, ByVal dailyrunid As String, ByVal atmid As String, ByVal arrivaltime As String, ByVal servicetypeid As String, ByVal atmamount As String, ByVal remarks As String, ByVal branchid As String, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As String, ByVal shiftid As String, ByVal starttime As String, ByVal endtime As String, ByVal isfinalised As String, ByVal atmnumber As String, ByVal landmarkname As String, ByVal customername As String, ByVal lowerlocktypeid As String, ByVal lowerlocktypecode As String, ByVal lowerlockserial As String, ByVal upperlocktypeid As String, ByVal upperlocktypecode As String, ByVal upperlockserial As String, ByVal atmofficer1empid As String, ByVal rsp1 As String, ByVal rsp2 As String, ByVal snglockno As String, ByVal tkid As String)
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
            _lowerlockserial = lowerlockserial
            _upperlocktypeid = upperlocktypeid
            _upperlocktypecode = upperlocktypecode
            _upperlockserial = upperlockserial
            _atmofficer1empid = atmofficer1empid
            _rsp1 = rsp1
            _rsp2 = rsp2
            _snglockno = snglockno
            _tkid = tkid
        End Sub
        Public Sub New(ByVal dailyrunatmid As String, ByVal dailyrunid As String, ByVal atmid As String, ByVal rundate As String, ByVal runno As String, ByVal atmnumber As String, ByVal lowerlocktypeid As String, ByVal upperlocktypeid As String, ByVal rsp1 As String, ByVal rsp2 As String, ByVal newatmofficerid As String, ByVal oldatmofficerid As String, ByVal atmislockclose As String, ByVal comboislockclose As String, ByVal newatmofficer As String, ByVal oldatmofficer As String, ByVal shiftid As String, ByVal branchid As String, ByVal routeid As String, ByVal snglockno As String, ByVal newsnglockno As String)
            _dailyrunatmid = dailyrunatmid
            _dailyrunid = dailyrunid
            _atmid = atmid
            _rundate = rundate
            _runno = runno
            _atmnumber = atmnumber
            _lowerlocktypeid = lowerlocktypeid
            _upperlocktypeid = upperlocktypeid
            _rsp1 = rsp1
            _rsp2 = rsp2
            _newatmofficerid = newatmofficerid
            _oldatmofficerid = oldatmofficerid
            _atmislockclose = atmislockclose
            _comboislockclose = comboislockclose
            _newatmofficer = newatmofficer
            _oldatmofficer = oldatmofficer
            _shiftid = shiftid
            _branchid = branchid
            _routeid = routeid
            _snglockno = snglockno
            _newsnglockno = newsnglockno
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

        Public Function GetDailyRunAtmForLock() As DailyRunAtmForLockColloection
            Dim SqlQuery As String = "Select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,lowerlockserial,upperlocktypeid,upperlocktypecode,upperlockserial,atmofficer1empid,rsp1,rsp2,snglockno,tkid from V_DailyRunAtmForLock " & WhereClause & OrderBy
            Return FillDailyRunAtmForLock(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetOpenLockAtm() As DataSet
            Dim SqlQuery As String = "Select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,convert(varchar,rundate,103) as rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,lowerlockserial,upperlocktypeid,upperlocktypecode,upperlockserial,atmofficer1empid,rsp1,rsp2,snglockno,tkid,prevopeniterfaceid,prevlockclose,ecombo,flag,cashbranchname,olddailyrunatmid,oldatmofficerid,oldrsp2,locktype from V_GetLockDetail " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function GetForAutoOpenLock() As DataSet
            Dim SqlQuery As String = "Select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,convert(varchar,rundate,103) as rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,lowerlockserial,upperlocktypeid,upperlocktypecode,upperlockserial,atmofficer1empid,rsp1,rsp2,snglockno,tkid,prevopeniterfaceid,prevlockclose,ecombo,flag,cashbranchname,olddailyrunatmid,oldatmofficerid,oldrsp2,locktype,case when flag = 'eCall' then 'Open in eCall' when flag='eROUTING' then 'Open in eRouting' end errdesc,case when flag='LO' then 0 else -1 end as ret_code  from V_GetLockDetail " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function GetRunNo() As SqlDataReader
            Dim Query As String = " select distinct routeid,runno from V_DailyRunAtmForLock " & WhereClause & OrderBy

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetRunNoReassign() As SqlDataReader
            Dim Query As String = " select distinct routeid,runno from V_DailyRunAtmForLockRA " & WhereClause & OrderBy

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetTotalLock() As String
            Dim Query As String = " select count(*) as TotalLock from V_DailyRunAtmForLockOpen " & WhereClause & OrderBy

            Dim DReader As SqlDataReader
            Dim str As String = ""
            DReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While DReader.Read
                str = DReader("TotalLock")
            Loop
            Return str
        End Function
        Public Function GetLockTooltip(ByVal lbl As Label) As String
            Dim Query As String = " select atmnumber  from V_DailyRunAtmForLockOpen " & WhereClause & OrderBy
            Dim DReader As SqlDataReader
            Dim str As String = ""
            Dim i As Int32 = 0
            DReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While DReader.Read
                str += DReader("atmnumber") & "-"
                i += 1
            Loop
            lbl.Text = i & " Errors"
            lbl.ToolTip = str

            Return str
        End Function
#Region "New SNG Count Code 24-OCT-2008"
        Public Function GetTotalSNGLock() As DataSet
            Dim Query As String = " select dailyrunatmid,dailyrunid,ATMID,convert(varchar,rundate,103) as rundate,runno,atmnumber,atmofficer1empid,rsp1,rsp2,cashbranchname,ret_code,errdesc from V_GetSNGLockDetails " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
#End Region
        Public Function GetLockStatus(ByVal SGLockSend As String, ByVal SGLockGet As String, ByVal MHLockSend As String, ByVal MHLockGet As String) As SqlDataReader

            Dim sqlParams(3) As SqlParameter

            sqlParams(0) = New SqlParameter("@SGLockSend", SGLockSend)
            sqlParams(1) = New SqlParameter("@SGLockGet", SGLockGet)
            sqlParams(2) = New SqlParameter("@MHLockSend", MHLockSend)
            sqlParams(3) = New SqlParameter("@MHLockGet", MHLockGet)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetStopReasign", sqlParams)
        End Function
        Public Function InsertAutoLock(ByVal operhourlimit As Integer, ByVal locktypeid As Integer, ByVal rundate As String) As Integer

            Dim sqlParams(4) As SqlParameter
            Dim retvalue As Integer

            sqlParams(0) = New SqlParameter("@whereclause", WhereClause)
            sqlParams(1) = New SqlParameter("@operhourlimit", operhourlimit)
            sqlParams(2) = New SqlParameter("@locktypeid", locktypeid)
            sqlParams(3) = New SqlParameter("@rundate", rundate)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAutoOpenLock", sqlParams)
            retvalue = sqlParams(4).Value
            sqlParams = Nothing
            Return retvalue

        End Function
        Public Function GetErrorLock() As String
            Dim Query As String = " select count(*) as TotalLock from V_DailyRunAtmForLock " & WhereClause & OrderBy

            Dim DReader As SqlDataReader
            Dim str As String = ""
            DReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While DReader.Read
                str = DReader("TotalLock")
            Loop
            Return str
        End Function
        Public Function GetBranch() As SqlDataReader
            Dim Query As String = " select distinct branchid,cashbranchname from V_DailyRunAtmForLock " & WhereClause & OrderBy

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetBranchReassign() As SqlDataReader
            Dim Query As String = " select distinct branchid,cashbranchname from V_DailyRunAtmForLockRA " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function GetReassignData(ByVal WhereClause As String, ByVal whereclause1 As String, ByVal Type As String) As DataSet
            Dim sqlparams(3) As SqlParameter
            sqlparams(0) = New SqlParameter("@whereclause", WhereClause)
            sqlparams(1) = New SqlParameter("@whereclause1", whereclause1)
            sqlparams(2) = New SqlParameter("@Type", Type)
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetReassignLockDetail", sqlparams)
            Return ds
        End Function

        Public Function GetAtm() As SqlDataReader
            Dim Query As String = " select dailyrunatmid,atmid,runno,atmnumber,rsp1,upperlocktypeid from V_DailyRunAtmForLock  " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetAtmReassign() As SqlDataReader
            Dim Query As String = " select atmid,atmnumber,rsp1,upperlocktypeid,fname,oldatmoff from V_DailyRunAtmForLockRA " & WhereClause & OrderBy

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillDailyRunAtmForLock(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunAtmForLockColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunAtmForOpen(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunAtmForOpen(DataReader("dailyrunatmid"), DataReader("dailyrunid"), DataReader("atmid"), DataReader("arrivaltime"), DataReader("servicetypeid"), DataReader("atmamount"), DataReader("remarks"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("isfinalised"), DataReader("atmnumber"), DataReader("landmarkname"), DataReader("customername"), DataReader("lowerlocktypeid"), DataReader("lowerlocktypecode"), DataReader("lowerlockserial"), DataReader("upperlocktypeid"), DataReader("upperlocktypecode"), DataReader("upperlockserial"), DataReader("atmofficer1empid"), DataReader("rsp1"), DataReader("rsp2"), DataReader("snglockno"), DataReader("tkid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function LockOpened(ByVal wherequery As String) As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@query", wherequery)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateDailyrunCompleted", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function GetDailyRunAtmForReassign() As DailyRunAtmForLockColloection
            Dim SqlQuery As String = "Select dailyrunid,dailyrunatmid,atmid,newatmofficerid,oldatmofficerid,runno,rundate,atmislockclose,comboislockclose,rsp2,rsp1,newatmofficer,oldatmofficer,upperlocktypeid,lowerlocktypeid,atmnumber,shiftid,branchid,routeid,snglockno,newsnglockno from V_GetReassigneLockAtm " & WhereClause & OrderBy
            Return FillDailyRunAtmForReassign(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetDailyRunAtmForReassignSNG() As DataSet
            Dim SqlQuery As String = "Select dailyrunid,dailyrunatmid,atmid,newatmofficerid,oldatmofficerid,runno,rundate,atmislockclose,comboislockclose,rsp2,rsp1,newatmofficer,oldatmofficer,upperlocktypeid,lowerlocktypeid,atmnumber,shiftid,branchid,routeid,olddailyrunatmid,oper_hour_limit_new,oper_hour_limit,snglockno,newsnglockno from V_GetReassigneLockAtm " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function FillDailyRunAtmForReassign(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunAtmForLockColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunAtmForOpen(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunAtmForOpen(DataReader("dailyrunatmid"), DataReader("dailyrunid"), DataReader("atmid"), DataReader("rundate"), DataReader("runno"), DataReader("atmnumber"), DataReader("lowerlocktypeid"), DataReader("upperlocktypeid"), DataReader("rsp1"), DataReader("rsp2"), DataReader("newatmofficerid"), DataReader("oldatmofficerid"), DataReader("atmislockclose"), DataReader("comboislockclose"), DataReader("newatmofficer"), DataReader("oldatmofficer"), DataReader("shiftid"), DataReader("branchid"), DataReader("routeid"), DataReader("snglockno"), DataReader("newsnglockno")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function


        Public Function GetE_RouteMHLockDetail(ByVal pShift As String, ByVal pRoute As String, ByVal pBranch As String, ByVal patmid As String, ByVal rundate As String) As DataSet
            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Shift", pShift)
            sqlparams(1) = New SqlParameter("@Branch", pBranch)
            sqlparams(2) = New SqlParameter("@Route", pRoute)
            sqlparams(3) = New SqlParameter("@atmid", patmid)
            sqlparams(4) = New SqlParameter("@Rundate", rundate)
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetE_RouteMHLockDetail", sqlparams)
            Return ds
        End Function

        Public Function GetOpenLockCENCONAtm(ByVal pShift As String, ByVal pRoute As String, ByVal pBranch As String, ByVal patmid As String, ByVal rundate As String, ByVal TransCode As String) As DataSet
            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Shift", pShift)
            sqlparams(1) = New SqlParameter("@Branch", pBranch)
            sqlparams(2) = New SqlParameter("@Route", pRoute)
            sqlparams(3) = New SqlParameter("@atmid", patmid)
            sqlparams(4) = New SqlParameter("@Rundate", rundate)
            sqlparams(5) = New SqlParameter("@TransCode", TransCode)
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetCenconLockDetail", sqlparams)
            Return ds
        End Function
 _
        'New Meyhod for insertion on T_OTCMH Table
        Public Function GetCenconDetails() As String

            Dim SqlQuery As String = "Select dailyrunatmid ,atmofficer1id  as rspid ,statusid , atmid from T_DailyRunAtm DRA inner join t_dailyrun DR on DRA.dailyrunid = DR.dailyrunid " & WhereClause & OrderBy
            Dim ds As DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
            Dim dt As DataTable
            Dim dr As DataRow
            dt = ds.Tables(0)
            For Each dr In dt.Rows
                Dim DailyRunId, ATMOfficer, StatusId, AtmId As String



                DailyRunId = dr("dailyrunatmid").ToString()
                ATMOfficer = dr("rspid").ToString()
                StatusId = dr("statusid").ToString()
                AtmId = dr("atmid").ToString()
                Dim sqlParams(4) As SqlParameter
                Dim retvalue As Integer

                sqlParams(0) = New SqlParameter("@Dailyrunatmid", DailyRunId)
                sqlParams(1) = New SqlParameter("@AtmNumber", AtmId)
                sqlParams(2) = New SqlParameter("@RspId", ATMOfficer)
                sqlParams(3) = New SqlParameter("@statusId", StatusId)
                BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertOTCMHDetails", sqlParams)


            Next dr
        End Function


        Public Function InsertPerto(OtcHour As String, dailyrunid As String, RunDate As String) As Integer

            Dim sqlParams(3) As SqlParameter
            Dim retvalue As Integer

            sqlParams(0) = New SqlParameter("@Dailyrunatmid", dailyrunid)
            sqlParams(1) = New SqlParameter("@OtcHour", OtcHour)
            sqlParams(2) = New SqlParameter("@RunDate", RunDate)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertOTCPERTODetails", sqlParams)
            retvalue = sqlParams(1).Value
            sqlParams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
