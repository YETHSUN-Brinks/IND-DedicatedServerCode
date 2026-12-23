Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Configuration
Imports BAIPL

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class VehicleType
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _TypeId As Integer
        Private _TypeName As String
        Private _remarks As String
        Private _addedby As Integer
        Private ReadOnly VehicleQuery As String = ConfigurationManager.AppSettings("vehiclequery")
        Private _objDataset As DataSet
        Private _datareader As SqlDataReader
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
        Public Sub New(ByVal TypeId As Integer, ByVal TypeName As String, ByVal remarks As String)
            _TypeId = TypeId
            _TypeName = TypeName
            _remarks = remarks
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
        Public Property ObjDataReader() As SqlDataReader
            Get
                Return _datareader
            End Get
            Set(ByVal Value As SqlDataReader)
                _datareader = Value
            End Set
        End Property
        Public Property objDataset() As DataSet
            Get
                Return _objDataset
            End Get
            Set(ByVal Value As DataSet)
                _objDataset = Value
            End Set
        End Property
        Public Property TypeId() As Integer
            Get
                Return _TypeId
            End Get
            Set(ByVal Value As Integer)
                _TypeId = Value
            End Set
        End Property 'TypeId
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property 'AddedBy
        Public Property TypeName() As String
            Get
                Return _TypeName
            End Get
            Set(ByVal Value As String)
                _TypeName = Value
            End Set
        End Property 'TypeName
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'remarks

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

        Public Function GetVehicleType(ByVal isPopulated As Boolean) As VehicleTypeCollection
            Dim SqlQuery As String = "Select * from vw_vehicletype " & WhereClause & OrderBy
            Return Fillvehicletype(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetVehicleType

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Dim ObjData As New DataAccessLayer.SqlHelper
            ObjDataReader = DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
            ObjData = Nothing
            Return ObjDataReader
        End Function 'GetDataReader

        Private Function Fillvehicletype(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As VehicleTypeCollection
            Dim itmList As New VehicleTypeCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New VehicleType(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New VehicleType(DataReader("TypeId"), DataReader("TypeName"), DataReader("remarks")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillvehicletype
        Public Function Delete() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@TypeId", TypeId)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "vehicle..SP_DeleteVehicleType", sqlParams)
            RetValue = sqlParams(1).Value
            ObjDa = Nothing
            Return RetValue
        End Function
        Public Function Save() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@TYPENAME", TypeName)
            sqlParams(1) = New SqlParameter("@REMARKS", remarks)
            sqlParams(2) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "vehicle..SP_InsertVehicleType", sqlParams)
            RetValue = sqlParams(3).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Update() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(4) As SqlParameter
            Dim retval As Integer
            sqlParams(0) = New SqlParameter("@typeid", TypeId)
            sqlParams(1) = New SqlParameter("@typename", TypeName)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "vehicle..SP_UpdateVehicleType", sqlParams)
            retval = sqlParams(4).Value
            Return retval
        End Function
    End Class
End Namespace