Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AtmCountStatus
        Inherits System.ComponentModel.Component
        Private _paramid As Integer
        Private _code As Integer
        Private _param As String
        Private _status As Integer
        Private _pvalue As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub

        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.

            '   InitializeComponent()
            'Add any initialization after the InitializeComponent() call

        End Sub
        Public Sub New(ByVal paramid As Integer, ByVal code As Integer, ByVal param As String, ByVal status As Integer, ByVal pvalue As String)
            _paramid = paramid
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

        Public Property paramid() As Integer
            Get
                Return _paramid
            End Get
            Set(ByVal Value As Integer)
                _paramid = Value
            End Set
        End Property
        Public Property code() As Integer
            Get
                Return _code
            End Get
            Set(ByVal Value As Integer)
                _code = Value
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

        Public Property status() As Integer
            Get
                Return _status
            End Get
            Set(ByVal Value As Integer)
                _status = Value
            End Set
        End Property
        Public Property pvalue() As String
            Get
                Return _pvalue
            End Get
            Set(ByVal Value As String)
                _pvalue = Value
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
        Public Function Get_AtmCount() As AtmCountStatusCollection
            Dim SqlQuery As String = "select paramid,code,param,status,pvalue from t_parameters where code in (3,4,5,6,7,8,9) "
            Return Fill_AtmCount(GetDataReader(SqlQuery), False)
        End Function
        Public Function Get_atmHandedOver(ByVal isPopulated As Boolean) As AtmCountStatusCollection
            Dim SqlQuery As String = "select paramid,code,param,status,pvalue from t_parameters where code in (3,4,5,6,7,8,9) "
            Return Fill_AtmCount(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Fill_AtmCount(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmCountStatusCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmCountStatusCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmCountStatus(Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmCountStatus(DataReader("paramid"), DataReader("code"), DataReader("param"), DataReader("status"), DataReader("pvalue")))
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
        Public Function Edit(ByVal codeid As Integer, ByVal pvalues As Integer, ByVal mby As Integer) As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@code", codeid)
            sqlParams(1) = New SqlParameter("@pvalue", pvalues)
            sqlParams(2) = New SqlParameter("@modifiedby", mby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAtmStatus", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function

    End Class
End Namespace
