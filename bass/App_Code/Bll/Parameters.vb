Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Parameters
        Inherits System.ComponentModel.Component
        Dim _code As Integer
        Dim _param As String
        Private _status As Byte
        'Private s As 
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _pvalue As Integer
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
        Public Sub New(ByVal code As Integer, ByVal param As String, ByVal status As String, ByVal pvalue As Integer)
            _code = code
            _param = param
            _status = status
            _pvalue = pvalue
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

        Public Property code() As Integer
            Get
                Return _code

            End Get
            Set(ByVal Value As Integer)
                _code = Value
            End Set
        End Property
        Public Property pvalue() As Integer
            Get
                Return _pvalue

            End Get
            Set(ByVal Value As Integer)
                _pvalue = Value
            End Set
        End Property
        Public Property param() As String
            Get
                Return _param

            End Get
            Set(ByVal Value As String)
                _param = Value
            End Set
        End Property
        Public Property status() As Byte
            Get
                Return _status
            End Get
            Set(ByVal Value As Byte)
                _status = Value
            End Set
        End Property 'remarks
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
        Public Function Get_parameters() As ParametersCollection
            Query = " SELECT paramid,code,param,status,pvalue FROM v_parameters " & WhereClause & OrderBy
            Return Fillparameters(GetDataReader(Query), False)
        End Function
        Public Function Get_parameters(ByVal isPopulated As Boolean) As ParametersCollection

            Dim SqlQuery As String = "Select paramid,code,param,status,pvalue from v_parameters " & WhereClause & OrderBy
            Return Fillparameters(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillparameters(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As ParametersCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ParametersCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Parameters(Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Parameters(DataReader("code"), DataReader("param"), DataReader("status"), DataReader("pvalue")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillatmMachineType
        Public Function Edit() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@code", code)
            ' sqlParams(1) = New SqlParameter("@status", SqlDbType.TinyInt, Nothing, ParameterDirection.Input, False, Nothing, Nothing, Nothing, DataRowVersion.Default, status)
            sqlParams(1) = New SqlParameter("@status", status)
            sqlParams(2) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateParameters", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function EditPass() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@code", code)
            ' sqlParams(1) = New SqlParameter("@status", SqlDbType.TinyInt, Nothing, ParameterDirection.Input, False, Nothing, Nothing, Nothing, DataRowVersion.Default, status)
            sqlParams(1) = New SqlParameter("@status", status)
            sqlParams(2) = New SqlParameter("@pvalue", pvalue)
            sqlParams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateParametersPass", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function


    End Class
End Namespace