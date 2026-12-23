Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BAIPL


Namespace BASS


    Public Class Fuel
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _parentid As Integer
        Private _fuelid As Integer
        Private _fuelname As String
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
        Public Sub New(ByVal fuelid As Integer, ByVal parentid As Integer, ByVal fuelname As String)
            _fuelid = fuelid
            _parentid = parentid
            _fuelname = fuelname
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
        Public Property fuelid() As Integer
            Get
                Return _fuelid
            End Get
            Set(ByVal Value As Integer)
                _fuelid = Value
            End Set
        End Property 'fuelid
        Public Property parentid() As Integer
            Get
                Return _parentid
            End Get
            Set(ByVal Value As Integer)
                _parentid = Value
            End Set
        End Property 'parentid
        Public Property fuelname() As String
            Get
                Return _fuelname
            End Get
            Set(ByVal Value As String)
                _fuelname = Value
            End Set
        End Property 'fuelname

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

        Public Function Getfuel(ByVal isPopulated As Boolean) As FuelCollection
            Dim SqlQuery As String = "Select fuelid,parentid,fuelname from vw_fueltype " & WhereClause & OrderBy
            Return Fillfuel(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getfuel
        Public Function GetFuelType(ByVal isPopulated As Boolean) As FuelCollection
            Dim SqlQuery As String = "select fuelid,parentid,fuelname from tblfuelmst where parentid = (select fuelid from vw_fueltype " & WhereClause & ")" & OrderBy
            Return Fillfuel(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetFuelType
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Dim ObjData As New DataAccessLayer.SqlHelper
            ObjDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
            ObjData = Nothing
            Return ObjDataReader
        End Function 'GetDataReader
        Private Function Fillfuel(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As FuelCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.FuelCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Fuel(Nothing, Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Fuel(DataReader("fuelid"), DataReader("parentid"), DataReader("fuelname")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillfuel
        '*******************************************************
        'Save() subroutine saves the data
        '*******************************************************
        Public Function Save() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@parentid", parentid)
            sqlParams(1) = New SqlParameter("@fuel", fuelname)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "vehicle..SP_InsertFuel", sqlParams)
            RetValue = sqlParams(2).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
    End Class

End Namespace
