Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class BranchRoute
        Inherits System.ComponentModel.Component
        Private _branchrouteid As Integer
        Private _branchid As Integer
        Private _branchcode As String
        Private _branchname As String
        Private _Routeid As Integer
        Private _RouteNo As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer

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

        Public Sub New(ByVal branchrouteid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal Routeid As Integer, ByVal RouteNo As String, ByVal remarks As String)
            _branchrouteid = branchrouteid
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _Routeid = Routeid
            _RouteNo = RouteNo
            _remarks = remarks
        End Sub
        Public Sub New(ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String)
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
        End Sub
        Public Sub New(ByVal branchid As Integer, ByVal branchname As String, ByVal Routeid As Integer, ByVal RouteNo As String)
            _branchid = branchid
            _branchname = branchname
            _Routeid = Routeid
            _RouteNo = RouteNo
        End Sub
        Public Sub New(ByVal Routeid As Integer, ByVal RouteNo As String)
          
            _Routeid = Routeid
            _RouteNo = RouteNo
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

        Public Property branchrouteid() As Integer
            Get
                Return _branchrouteid
            End Get
            Set(ByVal Value As Integer)
                _branchrouteid = Value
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
        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property Routeid() As Integer
            Get
                Return _Routeid
            End Get
            Set(ByVal Value As Integer)
                _Routeid = Value
            End Set
        End Property
        Public Property RouteNo() As String
            Get
                Return _RouteNo
            End Get
            Set(ByVal Value As String)
                _RouteNo = Value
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

        Public Function Get_BranchRouteDist() As BranchRouteCollection
            Dim SqlQuery As String = "select distinct branchid,branchcode,branchname from V_BranchRoute  " & WhereClause & " " & OrderBy
            Return Fill_RouteDist(GetDataReader(SqlQuery), False)
        End Function
        Public Function Get_BranchRouteDist(ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim SqlQuery As String = "select distinct branchid,branchcode,branchname from V_BranchRoute   " & WhereClause & " " & OrderBy
            Return Fill_RouteDist(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Get_BranchRoute() As BranchRouteCollection
            Dim SqlQuery As String = "select branchrouteid,branchid,branchcode,branchname,Routeid,RouteNo,remarks from V_BranchRoute  " & WhereClause & " " & OrderBy
            Return Fill_Route(GetDataReader(SqlQuery), False)
        End Function
        Public Function Get_BranchRoutemtwtfs(ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim SqlQuery As String = "select branchid,branchname,routeid,routeno,dayno from V_BranchRoutedaywise   " & WhereClause & " " & OrderBy
            Return Fill_Route1(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Get_BranchRoute(ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim SqlQuery As String = "select branchrouteid,branchid,branchcode,branchname,Routeid,RouteNo,remarks from V_BranchRoute   " & WhereClause & " " & OrderBy
            Return Fill_Route(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Get_BranchRoute1(ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim SqlQuery As String = "select Routeid,RouteNo from vw_distinctrouterouteno   " & WhereClause & " " & OrderBy
            Return Fill_Route5(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Get_BranchRouteNotInMR(ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim SqlQuery As String = "select branchrouteid,branchid,branchcode,branchname,Routeid,RouteNo,remarks from V_BranchRouteNotInMR   " & WhereClause & " " & OrderBy
            Return Fill_Route(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Fill_Route(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchRouteCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BranchRoute(Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchroute(DataReader("branchrouteid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("Routeid"), DataReader("RouteNo"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Fill_Route5(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchRouteCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BranchRoute(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchRoute(DataReader("Routeid"), DataReader("RouteNo")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Fill_Route2(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchRouteCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BranchRoute(Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchRoute(DataReader("branchrouteid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("Routeid"), DataReader("RouteNo"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Fill_Route1(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchRouteCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BranchRoute(Nothing, Nothing, Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchRoute(DataReader("branchid"), DataReader("branchname"), DataReader("Routeid"), DataReader("RouteNo")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function Fill_RouteDist(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchRouteCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchRouteCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New branchroute(Nothing, Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchroute(DataReader("branchid"), DataReader("branchcode"), DataReader("branchname")))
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
        Public Function Save() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@routeid", Routeid)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_insertbranchroute", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(4) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Routeid", Routeid)
            sqlparams(1) = New SqlParameter("@RouteNo", RouteNo)
            sqlparams(2) = New SqlParameter("@remarks", remarks)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateRoute", sqlparams)
            retvalue = sqlparams(4).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@BranchRouteid", branchrouteid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..sp_deletebranchroute", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace
