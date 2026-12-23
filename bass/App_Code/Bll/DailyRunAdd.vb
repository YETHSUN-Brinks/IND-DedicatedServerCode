Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class DailyRunAdd
        Inherits System.ComponentModel.Component
        Private _branchid As Integer
        Private _branchids As String
        Private _branchcode As String
        Private _branchname As String
        Private _routeid As Integer
        Private _routeids As String
        Private _routeno As Integer
        Private _shiftids As String
        Private _shiftid As Integer
        Private _remarks As String
        Private _branchrouteid As Integer
        Private _WhereClause As String
        Private _AddedBy As Integer
        Private _OrderBy As String
        Private _MRRoute As String
        Private _DRRoute As String
        Private _iscompleted As Integer
        Private _isfinalized As Integer
        Private _reasonid As Integer
        Private _routeType As Integer
        Private _isToday As String
        Private _rundate As String
        Public Property Rundate() As String
            Get
                Return _rundate
            End Get
            Set(ByVal value As String)
                _rundate = value
            End Set
        End Property

        Public Property IsToday() As String
            Get
                Return _isToday
            End Get
            Set(ByVal value As String)
                _isToday = value
            End Set
        End Property
        Public Property RouteType() As Integer
            Get
                Return _routeType
            End Get
            Set(ByVal value As Integer)
                _routeType = value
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
        Public Property isfinalized() As Integer
            Get
                Return _isfinalized
            End Get
            Set(ByVal Value As Integer)
                _isfinalized = Value
            End Set
        End Property
        Public Property MRRoute() As String
            Get
                Return _MRRoute
            End Get
            Set(ByVal Value As String)
                _MRRoute = Value
            End Set
        End Property
        Public Property DRRoute() As String
            Get
                Return _DRRoute
            End Get
            Set(ByVal Value As String)
                _DRRoute = Value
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
        Public Property shiftids() As String
            Get
                Return _shiftids
            End Get
            Set(ByVal Value As String)
                _shiftids = Value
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
        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property
        Public Property branchids() As String
            Get
                Return _branchids
            End Get
            Set(ByVal Value As String)
                _branchids = Value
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
        Public Property branchrouteid() As Integer
            Get
                Return _branchrouteid
            End Get
            Set(ByVal Value As Integer)
                _branchrouteid = Value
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

        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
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

        Public Property ReasonID() As Integer
            Get
                Return _ReasonID
            End Get
            Set(ByVal Value As Integer)
                _ReasonID = Value
            End Set
        End Property 'BranchId


#Region " Component Designer generated code "
        Public Sub New(ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal branchrouteid As Integer, ByVal roteid As Integer, ByVal routeno As Integer, ByVal remarks As String)
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _branchrouteid = branchrouteid
            _routeid = routeid
            _routeno = routeno
            _remarks = remarks
        End Sub
        Public Sub New(ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String)
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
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
        'Public Function GetRouteNo(ByVal branchid As Integer) As SqlDataReader
        '    Dim SqlQuery As String = "select t_route.routeid,t_route.routeno,T_BranchRoute.branchid from t_route inner join T_BranchRoute	on t_route.routeid = T_BranchRoute.routeid where 	t_route.routeid not in(select t_dailyrun.routeid from t_dailyrun where branchid=" & branchid & " and rundate='" & CDate(Now) & "') and T_BranchRoute.branchid = " & branchid
        '    Return GetDataReader(SqlQuery)
        'End Function
        Public Function GetDataReaderAtmRunno() As SqlDataReader
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@shiftid", shiftid)
            sqlParams(2) = New SqlParameter("@routeids", routeids)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAtmForDailyRunWise", sqlParams)
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAtmForDailyRunWise", sqlParams)
        End Function
        Public Function GetRouteNo() As SqlDataReader
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchids)
            sqlParams(1) = New SqlParameter("@shiftid", shiftids)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRouteBranchWiseDR", sqlParams)
        End Function
        Public Function GetDailyRun(ByVal isPopulated As Boolean) As DailyRunCollection
            Dim SqlQuery As String = "Select branchid,branchcode,branchname from V_GetBranchForDailyRun" & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetDailyRun() As SqlDataReader
            Dim SqlQuery As String = "Select branchid,branchcode,branchname from V_GetBranchForDailyRun" & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function FillDailyRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunAdd(Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunAdd(DataReader("branchid"), DataReader("branchcode"), DataReader("branchname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetDailyRoute(ByVal isPopulated As Boolean) As DailyRunCollection
            Dim SqlQuery As String = "Select branchrouteid,branchid,branchcode,branchname,routeid,routeno,remarks from V_BranchRoute" & WhereClause & OrderBy
            Return FillDailyRoute(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetDailyRoute() As SqlDataReader
            Dim SqlQuery As String = "Select branchrouteid,branchid,branchcode,branchname,routeid,routeno,remarks from V_BranchRoute" & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetBranchNotInMR() As SqlDataReader
            Dim SqlQuery As String = "Select branchid,branchname from V_GetBranchNotInMR" & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function

        Public Function GetMRRun() As SqlDataReader
            Dim sqlParams(3) As SqlParameter
            sqlParams(0) = New SqlParameter("@shiftid", shiftid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@mdate", Rundate)
            sqlParams(3) = New SqlParameter("@runtype", RouteType)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMRRun", sqlParams)
        End Function
        Public Function GetRouteno(ByVal rdate As String) As SqlDataReader
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@shiftid", shiftid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@mdate", rdate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMRRun", sqlParams)
        End Function
        Public Function GetRoutenofordrpt(ByVal rdate As String) As SqlDataReader
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@mdate", rdate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetMRRunfordrpt", sqlParams)
        End Function
        Public Function GetRoutenoforRecon(ByVal rdate As String) As SqlDataReader
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@rdate", rdate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRouteForRecon", sqlParams)
        End Function
        Public Function FillDailyRoute(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunAdd(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            'If isPopulated Then itmList.Add(New DailyRunAdd(Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    'itmList.Add(New DailyRunAdd(DataReader("branchid"), DataReader("branchcode"), DataReader("branchname")))
                    itmList.Add(New DailyRunAdd(DataReader("branchrouteid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("routeid"), DataReader("routeno"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function BranchWiseSave()
            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchids", branchids)
            sqlParams(1) = New SqlParameter("@shiftids", shiftids)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@branchname", SqlDbType.NVarChar, Nothing, ParameterDirection.Output)
            sqlParams(4) = New SqlParameter("@mrroute", SqlDbType.NVarChar, Nothing, ParameterDirection.Output)
            sqlParams(5) = New SqlParameter("@drroute", SqlDbType.NVarChar, Nothing, ParameterDirection.Output)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GenerateBranchWiseDailyRuns", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function BranchWiseSaveDR()
            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@branchids", branchids)
            sqlParams(1) = New SqlParameter("@shiftids", shiftids)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@iscompleted", iscompleted)
            sqlParams(4) = New SqlParameter("@isfinalized", isfinalized)
            sqlParams(5) = New SqlParameter("@reasonid", ReasonID)

            sqlParams(6) = New SqlParameter("@branchname", SqlDbType.NVarChar)
            sqlParams(6).Direction = ParameterDirection.Output
            sqlParams(6).Size = 50

            sqlParams(7) = New SqlParameter("@mrroute", SqlDbType.NVarChar)
            sqlParams(7).Direction = ParameterDirection.Output
            sqlParams(7).Size = 5

            sqlParams(8) = New SqlParameter("@drroute", SqlDbType.NVarChar)
            sqlParams(8).Direction = ParameterDirection.Output
            sqlParams(8).Size = 5

            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GenerateBranchWiseDR", sqlParams)

            RetValue = sqlParams(9).Value
            branchname = sqlParams(6).Value
            MRRoute = sqlParams(7).Value
            DRRoute = sqlParams(8).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function BranchWiseGetDR()
            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@branchids", branchids)
            sqlParams(1) = New SqlParameter("@shiftids", shiftids)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@iscompleted", iscompleted)
            sqlParams(4) = New SqlParameter("@isfinalized", isfinalized)

            sqlParams(5) = New SqlParameter("@branchname", SqlDbType.NVarChar)
            sqlParams(5).Direction = ParameterDirection.Output
            sqlParams(5).Size = 50

            sqlParams(6) = New SqlParameter("@mrroute", SqlDbType.NVarChar)
            sqlParams(6).Direction = ParameterDirection.Output
            sqlParams(6).Size = 5

            sqlParams(7) = New SqlParameter("@drroute", SqlDbType.NVarChar)
            sqlParams(7).Direction = ParameterDirection.Output
            sqlParams(7).Size = 5

            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GenerateBranchWiseDR", sqlParams)

            RetValue = sqlParams(8).Value
            branchname = sqlParams(5).Value
            MRRoute = sqlParams(6).Value
            DRRoute = sqlParams(7).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function RouteWiseSave()

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@shiftid", shiftid)
            sqlParams(2) = New SqlParameter("@routeids", routeids)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRun", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function RouteWiseSaveDR()

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@shiftid", shiftid)
            sqlParams(2) = New SqlParameter("@routeid", routeid)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@iscompleted", iscompleted)
            sqlParams(5) = New SqlParameter("@isfinalized", isfinalized)
            sqlParams(6) = New SqlParameter("@reasonid", ReasonID)
            sqlParams(7) = New SqlParameter("@isToday", IsToday)

            sqlParams(8) = New SqlParameter("@route", SqlDbType.NVarChar)
            sqlParams(8).Direction = ParameterDirection.Output
            sqlParams(8).Size = 50

            sqlParams(9) = New SqlParameter("@mrroute", SqlDbType.NVarChar)
            sqlParams(9).Direction = ParameterDirection.Output
            sqlParams(9).Size = 5

            sqlParams(10) = New SqlParameter("@drroute", SqlDbType.NVarChar)
            sqlParams(10).Direction = ParameterDirection.Output
            sqlParams(10).Size = 5

            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GenerateRouteWiseDR", sqlParams)
            RetValue = sqlParams(11).Value

            routeno = sqlParams(8).Value
            MRRoute = sqlParams(9).Value
            DRRoute = sqlParams(10).Value
            'hi
            sqlParams = Nothing
            Return RetValue
        End Function

    End Class
End Namespace
