
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BAIPL
Imports BASS

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class vehicleoption
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _whereclause As String
        Private _vehicleoptionid As Integer
        Private _vehicleoption As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _remarks As String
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
        Public Sub New(ByVal vehicleoptionid As Integer, ByVal vehicleoption As String, ByVal remarks As String)
            _vehicleoptionid = vehicleoptionid
            _vehicleoption = vehicleoption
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
        Public Property vehicleoptionid() As Integer
            Get
                Return _vehicleoptionid
            End Get
            Set(ByVal Value As Integer)
                _vehicleoptionid = Value
            End Set
        End Property 'vehicleoptionid
        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property
        Public Property vehicleoption() As String
            Get
                Return _vehicleoption
            End Get
            Set(ByVal Value As String)
                _vehicleoption = Value
            End Set
        End Property 'vehicleoption
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property 'AddedBy
        Public Property ModifiedbyBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property 'AddedBy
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
                Return _whereclause
            End Get
            Set(ByVal Value As String)
                _whereclause = Value
            End Set
        End Property 'WhereClause
        Public Function GetVehicleOption(ByVal isPopulated As Boolean) As BASS.BrinksArya.BusinessLogicLayer.Collections.VehicleOptionCollection
            Dim SqlQuery As String = "Select * from vw_vehicleoption " & WhereClause & OrderBy
            Return FillVehicleOption(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetVehicleOption
        Public Function GetVehicleOption1(ByVal isPopulated As Boolean) As BASS.BrinksArya.BusinessLogicLayer.Collections.VehicleOptionCollection
            Dim SqlQuery As String = "Select * from vw_vehicleoption1 " & WhereClause & OrderBy
            Return FillVehicleOption(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetVehicleOption
        Public Function Delete() As Integer
            Dim objDa As New DataAccessLayer.SqlHelper
            Dim sqlparams(1) As SqlParameter
            Dim RetValue As Integer
            sqlparams(0) = New SqlParameter("@vehicleoptionid", vehicleoptionid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_DeleteVehicleOption", sqlparams)
            RetValue = sqlparams(1).Value
            objDa = Nothing
            sqlparams = Nothing
            Return RetValue
        End Function
        Public Function Save() As Integer
            Dim objDa As New DataAccessLayer.SqlHelper
            Dim sqlparams(3) As SqlParameter
            Dim RetValue As Integer
            sqlparams(0) = New SqlParameter("@vehicleoption", vehicleoption)
            sqlparams(1) = New SqlParameter("@remarks", Remarks)
            sqlparams(2) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertVehicleOption", sqlparams)
            RetValue = sqlparams(3).Value
            objDa = Nothing
            sqlparams = Nothing
            Return RetValue
        End Function
        Public Function Update() As Integer
            Dim objDa As New DataAccessLayer.SqlHelper
            Dim sqlparams(4) As SqlParameter
            Dim RetValue As Integer
            sqlparams(0) = New SqlParameter("@vehicleoptionid", vehicleoptionid)
            sqlparams(1) = New SqlParameter("@vehicleoption", vehicleoption)
            sqlparams(2) = New SqlParameter("@remarks", Remarks)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedbyBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateVehicleOption", sqlparams)
            RetValue = sqlparams(4).Value
            objDa = Nothing
            sqlparams = Nothing
            Return RetValue
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Dim ObjData As New DataAccessLayer.SqlHelper
            ObjDataReader = DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
            ObjData = Nothing
            Return ObjDataReader
        End Function 'GetDataReader

        Private Function FillVehicleOption(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BASS.BrinksArya.BusinessLogicLayer.Collections.VehicleOptionCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.VehicleOptionCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New vehicleoption(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New vehicleoption(DataReader("vehicleoptionid"), DataReader("vehicleoption"), DataReader("remarks")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillVehicleOption

    End Class
End Namespace