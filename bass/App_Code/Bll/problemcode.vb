Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class problemcode
        Inherits System.ComponentModel.Component
        Dim _problemcodeid As Integer
        Dim _callclassid As Integer
        Dim _problemcode As String
        Dim _problem As String
        'Dim _monitorfordispatchalerts As String
        'Dim _monitorresponsetime As String
        'Dim _autodispatchcombos As String
        Dim _remarks As String
        Dim _callclass As String
        Dim _callgroupid As Integer
        Dim _callgroup As String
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
        Public Sub New(ByVal problemcodeid As Integer, ByVal callclassid As Integer, ByVal callclass As String, ByVal problemcode As String, ByVal problem As String, ByVal remarks As String, ByVal callgroupid As Integer, ByVal callgroup As String)
            _problemcodeid = problemcodeid
            _callclassid = callclassid
            _callclass = callclass
            _problemcode = problemcode
            _problem = problem
            '_monitorfordispatchalerts = monitorfordispatchalert
            '_monitorresponsetime = monitorresponsetime
            '_autodispatchcombos = autodispatchcombos
            _remarks = remarks
            _callgroupid = callgroupid
            _callgroup = callgroup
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
        Public Property ProblemcodeId() As Integer
            Get
                Return _problemcodeid
            End Get
            Set(ByVal Value As Integer)
                _problemcodeid = Value
            End Set
        End Property
        Public Property callclassID() As Integer
            Get
                Return _callclassid
            End Get
            Set(ByVal Value As Integer)
                _callclassid = Value
            End Set
        End Property
        Public Property Problemcode() As String
            Get
                Return _problemcode
            End Get
            Set(ByVal Value As String)
                _problemcode = Value
            End Set
        End Property
        Public Property Problem() As String
            Get
                Return _problem
            End Get
            Set(ByVal Value As String)
                _problem = Value
            End Set
        End Property
        'Public Property monitorfordispatchalerts() As String
        '    Get
        '        Return _monitorfordispatchalerts
        '    End Get
        '    Set(ByVal Value As String)
        '        _monitorfordispatchalerts = Value
        '    End Set
        'End Property
        'Public Property monitorresponsetime() As String
        '    Get
        '        Return _monitorresponsetime
        '    End Get
        '    Set(ByVal Value As String)
        '        _monitorresponsetime = Value
        '    End Set
        'End Property
        'Public Property autodispatchcombos() As String
        '    Get
        '        Return _autodispatchcombos
        '    End Get
        '    Set(ByVal Value As String)
        '        _autodispatchcombos = Value
        '    End Set
        'End Property
        Public Property callclass() As String
            Get
                Return _callclass
            End Get
            Set(ByVal Value As String)
                _callclass = Value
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
        Public Property callgroupid() As Integer
            Get
                Return _callgroupid
            End Get
            Set(ByVal Value As Integer)
                _callgroupid = Value
            End Set
        End Property


        Public Property callgroup() As String
            Get
                Return _callgroup
            End Get
            Set(ByVal Value As String)
                _callgroup = Value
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
        Public Function Getproblemcode() As problemcodeCollection

            Query = " SELECT problemcodeid,callclassid,callclass,problemcode,problem,remarks,callgroupid,callgroup FROM v_problemcode " & WhereClause & OrderBy
            Return Fillproblemcode(GetDataReader(Query), False)
        End Function
        Public Function Getproblemcode(ByVal isPopulated As Boolean) As problemcodeCollection

            Dim SqlQuery As String = "Select problemcodeid,callclassid,callclass,problemcode,problem,remarks,callgroupid,callgroup from v_problemcode " & WhereClause & OrderBy
            Return Fillproblemcode(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillproblemcode(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As problemcodeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.problemcodeCollection

            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New problemcode(Nothing, Nothing, Nothing, Nothing, "--SELECT--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New problemcode(DataReader("problemcodeid"), DataReader("callclassID"), DataReader("callclass"), DataReader("Problemcode"), DataReader("problem"), DataReader("remarks"), DataReader("callgroupid"), DataReader("callgroup")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillproblemcode
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@callclassid", callclassID)
            sqlParams(1) = New SqlParameter("@problemcode", Problemcode)
            sqlParams(2) = New SqlParameter("@problem", Problem)
            'sqlParams(3) = New SqlParameter("@callclass", callclass)
            'sqlParams(3) = New SqlParameter("@monitorresponsetime", monitorresponsetime)
            'sqlParams(4) = New SqlParameter("@monitorfordispatchalerts", monitorfordispatchalerts)
            'sqlParams(5) = New SqlParameter("@autodispatchcombos", autodispatchcombos)
            sqlParams(3) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(4) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertproblemcode", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue


        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@problemcodeid", ProblemcodeId)
            sqlParams(1) = New SqlParameter("@callclassid", callclassID)
            sqlParams(2) = New SqlParameter("@problemcode", Problemcode)
            sqlParams(3) = New SqlParameter("@problem", Problem)
            'sqlParams(4) = New SqlParameter("@monitorresponsetime", monitorresponsetime)
            'sqlParams(5) = New SqlParameter("@monitorfordispatchalerts", monitorfordispatchalerts)
            'sqlParams(6) = New SqlParameter("@autodispatchcombos", autodispatchcombos)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updateproblemcode", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue

        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@problemcodeid", ProblemcodeId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deleteproblemcode", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace