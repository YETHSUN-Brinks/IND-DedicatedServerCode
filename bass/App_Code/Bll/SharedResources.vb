Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class SharedResources
        Inherits System.ComponentModel.Component
        Private _branchid As Integer
        Private _sharedbranchid As Integer
        Private _sharedbranchstateid As Integer
        Private _isatmosharing As Integer
        Private _isgunmansharing As Integer
        Private _isdriversharing As Integer
        Private _isloadersharing As Integer
        Private _ishirvehiclesharing As Integer
        Private _issecvehiclesharing As Integer
        Private _ispubvehiclesharing As Integer
        Private _branchname As String
        Private _whereclause As String

#Region " Component Designer generated code "
        Public Sub New(ByVal isHirVehicleSharing As Integer, ByVal isSecVehicleSharing As Integer, ByVal isPubVehicleSharing As Integer)
            _ishirvehiclesharing = isHirVehicleSharing
            _issecvehiclesharing = isSecVehicleSharing
            _ispubvehiclesharing = isPubVehicleSharing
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

#Region "Property"
        Public Property BranchID() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property
        Public Property SharedBranchID() As Integer
            Get
                Return _sharedbranchid
            End Get
            Set(ByVal Value As Integer)
                _sharedbranchid = Value
            End Set
        End Property
        Public Property SharedBranchStateID() As Integer
            Get
                Return _sharedbranchstateid
            End Get
            Set(ByVal Value As Integer)
                _sharedbranchstateid = Value
            End Set
        End Property
        Public Property isAtmoSharing() As Integer
            Get
                Return _isatmosharing
            End Get
            Set(ByVal Value As Integer)
                _isatmosharing = Value
            End Set
        End Property
        Public Property isGunmanSharing() As Integer
            Get
                Return _isgunmansharing
            End Get
            Set(ByVal Value As Integer)
                _isgunmansharing = Value
            End Set
        End Property
        Public Property isDriverSharing() As Integer
            Get
                Return _isdriversharing
            End Get
            Set(ByVal Value As Integer)
                _isdriversharing = Value
            End Set
        End Property
        Public Property isLoaderSharing() As Integer
            Get
                Return _isloadersharing
            End Get
            Set(ByVal Value As Integer)
                _isloadersharing = Value
            End Set
        End Property
        Public Property isHirVehicleSharing() As Integer
            Get
                Return _ishirvehiclesharing
            End Get
            Set(ByVal Value As Integer)
                _ishirvehiclesharing = Value
            End Set
        End Property
        Public Property isSecVehicleSharing() As Integer
            Get
                Return _issecvehiclesharing
            End Get
            Set(ByVal Value As Integer)
                _issecvehiclesharing = Value
            End Set
        End Property
        Public Property isPubVehicleSharing() As Integer
            Get
                Return _ispubvehiclesharing
            End Get
            Set(ByVal Value As Integer)
                _ispubvehiclesharing = Value
            End Set
        End Property
        Public Property BranchName() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property
        Public Property WhereClause() As String
            Get
                Return _whereclause
            End Get
            Set(ByVal Value As String)
                _whereclause = Value
            End Set
        End Property
#End Region

        '' Comments
        Public Function GetVehcielTypeSharing(ByVal isPopulated As Boolean) As SharedResourcesCollection
            Dim SqlQuery As String = "Select convert(int,issecvehiclesharing) as issecvehiclesharing,convert(int,ishirvehiclesharing) as ishirvehiclesharing,convert(int,ispubvehiclesharing) as ispubvehiclesharing   from T_SharedResources " & WhereClause
            Return FillSharedResources(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetSharedBranch(ByVal isPopulated As Boolean) As DataSet
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@WHERECLAUSE", WhereClause)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetSharedBranch", sqlParams)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillSharedResources(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As SharedResourcesCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.SharedResourcesCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New SharedResources(Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New SharedResources(DataReader("ishirvehiclesharing"), DataReader("issecvehiclesharing"), DataReader("ispubvehiclesharing")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
    End Class
End Namespace
