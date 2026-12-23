Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class RouteLockstatus
        Inherits System.ComponentModel.Component
        Private _dailyrunatmid As Integer
        Private _dailyrunatmids As String
        Private _dailyrunstopids As String
        Private _reasonid As Integer
        Private _dailyrunid As String
        Private _branchid As Integer
        Private _rundate As String
        Private _dayno As String
        Private _runno As String
        Private _runamt As String
        Private _shiftid As Integer
        Private _remarks As String
        Private _isfinalised As String
        Private _iscompleted As Integer
        Private _branchcode As String
        Private _branchname As String
        Private _shiftname As String
        Private _routeid As String
        Private _routeno As String
        Private _isclose As Integer
        Private _atmids As String
        Private _closeseal As String
        Private _auditcount As String
        Private _atmnumber As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _atmofficer1id As String
        Private _rsp1 As String
        Private _openinterfaceid As String
        Private _closeinterfaceid As String
        Private _flmcallid As String
        Private _locktypeid As Integer
        Private _locktypecode As String
        Private _opresult As Integer
        Private _statusname As String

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
        Public Sub New(ByVal dailyrunid As String, ByVal dailyrunatmid As Integer, ByVal branchid As Integer, ByVal rundate As String, ByVal atmid As Integer, ByVal dayno As String, ByVal runno As String, ByVal shiftid As String, ByVal routeid As String, ByVal branchname As String, ByVal closeseal As String, ByVal auditcount As String, ByVal atmnumber As String, ByVal routeno As String, ByVal isclose As Integer, ByVal atmofficer1id As String, ByVal rsp1 As String, ByVal openinterfaceid As String, ByVal closeinterfaceid As String, ByVal flmcallid As String, ByVal locktypeid As Integer, ByVal locktypecode As String, ByVal statusname As String)
            _dailyrunid = dailyrunid
            _dailyrunatmid = dailyrunatmid
            _branchid = branchid
            _rundate = rundate
            _atmids = atmid
            _dayno = dayno
            _runno = runno
            _shiftid = shiftid
            _routeid = routeid
            _branchname = branchname
            _closeseal = closeseal
            _auditcount = auditcount
            _atmnumber = atmnumber
            _routeno = routeno
            _isclose = isclose
            _atmofficer1id = atmofficer1id
            _rsp1 = rsp1
            _openinterfaceid = openinterfaceid
            _closeinterfaceid = closeinterfaceid
            _flmcallid = flmcallid
            _locktypeid = locktypeid
            _locktypecode = locktypecode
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
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region
        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
            End Set
        End Property
        Public Property opresult() As Integer
            Get
                Return _opresult
            End Get
            Set(ByVal Value As Integer)
                _opresult = Value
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
        Public Property closeinterfaceid() As String
            Get
                Return _closeinterfaceid
            End Get
            Set(ByVal Value As String)
                _closeinterfaceid = Value
            End Set
        End Property
        Public Property openinterfaceid() As String
            Get
                Return _openinterfaceid
            End Get
            Set(ByVal Value As String)
                _openinterfaceid = Value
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
        Public Property atmofficer1id() As String
            Get
                Return _atmofficer1id
            End Get
            Set(ByVal Value As String)
                _atmofficer1id = Value
            End Set
        End Property

        Public Property isclose() As Integer
            Get
                Return _isclose
            End Get
            Set(ByVal Value As Integer)
                _isclose = Value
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
        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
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
        Public Property dailyrunatmid() As Integer
            Get
                Return _dailyrunatmid
            End Get
            Set(ByVal Value As Integer)
                _dailyrunatmid = Value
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

        Public Property iscompleted() As Integer
            Get
                Return _iscompleted
            End Get
            Set(ByVal Value As Integer)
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

      

        Public Property shiftname() As String
            Get
                Return _shiftname
            End Get
            Set(ByVal Value As String)
                _shiftname = Value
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

        Public Property routeno() As String
            Get
                Return _routeno
            End Get
            Set(ByVal Value As String)
                _routeno = Value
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
        Public Property locktypeid() As Integer
            Get
                Return _locktypeid
            End Get
            Set(ByVal Value As Integer)
                _locktypeid = Value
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
        Public Function GetDailyRun() As DailyRunColloection
            Dim SqlQuery As String = "select dailyrunid,dailyrunatmid,branchid,rundate,atmid,dayno,runno,shiftid,routeid,branchname,closeseal,auditcount,atmnumber,routeno,iscompleted,islockclose,atmofficer1id,rsp1,openinterfaceid,closeinterfaceid,flmcallid,locktypeid,locktypecode,statusname from  V_RouteClose " & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetDailyRunxmlcencon() As DailyRunColloection
            Dim SqlQuery As String = "select dailyrunid,dailyrunatmid,branchid,rundate,atmid,dayno,runno,shiftid,routeid,branchname,closeseal,auditcount,atmnumber,routeno,iscompleted,islockclose,atmofficer1id,rsp1,openinterfaceid,closeinterfaceid,flmcallid,locktypeid,locktypecode,statusname from  V_RouteClose_XMLcencon " & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), False)
        End Function

        Public Function GetReadLockData(ByVal dailyrunatmid As Integer, ByVal combo As Integer) As DataSet
            Dim sql As String = "select top 1 result,islockopen,error_discription,OpenTries1,auditcount from T_CENCON_TRAN_DETAILS where (OTCMHDailyRunAtmId=" & dailyrunatmid & " or flmcallid='" & dailyrunatmid & "') and TrnasactionType = 'READLOCK' and issuedcombouser1seq1 = " & combo & " order by addedon desc"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Sql)
        End Function

        Public Function FillDailyRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RouteLockstatus(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RouteLockstatus(DataReader("dailyrunid"), DataReader("dailyrunatmid"), DataReader("branchid"), DataReader("rundate"), DataReader("atmid"), DataReader("dayno"), DataReader("runno"), DataReader("shiftid"), DataReader("routeid"), DataReader("branchname"), DataReader("closeseal"), DataReader("auditcount"), DataReader("atmnumber"), DataReader("routeno"), DataReader("islockclose"), DataReader("atmofficer1id"), DataReader("rsp1"), DataReader("openinterfaceid"), DataReader("closeinterfaceid"), DataReader("flmcallid"), DataReader("locktypeid"), DataReader("locktypecode"), DataReader("statusname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function Closelock() As Integer
            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@flmcallid", flmcallid)
            sqlParams(2) = New SqlParameter("@openinterfaceid", openinterfaceid)
            sqlParams(3) = New SqlParameter("@auditcount", auditcount)
            sqlParams(4) = New SqlParameter("@closeseal", closeseal)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateCloseLock", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function CloselockSNG() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@flmcallid", flmcallid)
            sqlParams(2) = New SqlParameter("@openinterfaceid", openinterfaceid)
            sqlParams(3) = New SqlParameter("@oprresult", opresult)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateCloseLockSNG", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function UpdateopResult() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlParams(1) = New SqlParameter("@oprresult", opresult)
            sqlParams(2) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateDailyRunAtmOpResult", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
    End Class
End Namespace
