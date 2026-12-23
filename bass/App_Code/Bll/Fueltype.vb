Imports System.Data
Imports System.Data.SqlClient
Imports BAIPL
Imports BASS.BrinksArya

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Fueltype
        Inherits System.ComponentModel.Component
        Private _where As String
        Private _fuelid As Integer
        Private _fuelname As String
        Private _parentid As Integer
        Private _orderby As String
        Private _unitid As Integer
        Private _unitname As String
        Private _accountcode As String
        Private _objDataset As DataSet
        Private _datareader As SqlDataReader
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
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property
        Public Property where() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property
        Public Property FuelId() As Integer
            Get
                Return _fuelid
            End Get
            Set(ByVal Value As Integer)
                _fuelid = Value
            End Set
        End Property
        Public Property FuelName() As String
            Get
                Return _fuelname
            End Get
            Set(ByVal Value As String)
                _fuelname = Value
            End Set
        End Property
        Public Property ParentId() As Integer
            Get
                Return _parentid
            End Get
            Set(ByVal Value As Integer)
                _parentid = Value
            End Set
        End Property
        Public Property UnitId() As Integer
            Get
                Return _unitid
            End Get
            Set(ByVal Value As Integer)
                _unitid = Value
            End Set
        End Property
        Public Property UnitName() As String
            Get
                Return _unitname
            End Get
            Set(ByVal Value As String)
                _unitname = Value
            End Set
        End Property
        Public Property Accountcode() As String
            Get
                Return _accountcode
            End Get
            Set(ByVal Value As String)
                _accountcode = Value
            End Set
        End Property
        Public Function delete() As Integer
            Dim objsql As New DataAccessLayer.SqlHelper
            Dim sqlparams(1) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@fuelid", FuelId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_DeleteFuel", sqlparams)
            objsql = Nothing
            sqlparams = Nothing
            Return retValue
        End Function
        Public Function getFuelType(ByVal ispopulated As Boolean) As BASS.BrinksArya.BusinessLogicLayer.Collections.FuelTypeCollection
            Dim query As String = "select * from vw_fueltype " & where & OrderBy
            Return fillFueltype(GetDataReader(query), ispopulated)
        End Function
        Private Function GetDataReader(ByVal query As String) As SqlDataReader
            Dim objsql As New BAIPL.DataAccessLayer.SqlHelper
            ObjDataReader = DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, query)
            objsql = Nothing
            Return ObjDataReader
        End Function
        Public Function getfuel() As SqlDataReader
            Dim query As String = "select * from vw_fueltype " & where
            Return GetDataReader(query)
        End Function
        Public Sub New(ByVal fuel_id As Integer, ByVal fuel_name As String, ByVal parent_id As Integer, ByVal unitid As Integer, ByVal unitname As String, ByVal accountcode As String)
            _fuelid = fuel_id
            _fuelname = fuel_name
            _parentid = parent_id
            _unitid = unitid
            _unitname = unitname
            _accountcode = accountcode
        End Sub
        Private Function fillFueltype(ByVal myreader As SqlDataReader, ByVal ispopulated As Boolean) As BASS.BrinksArya.BusinessLogicLayer.Collections.FuelTypeCollection
            Dim fueltypelst As New BASS.BrinksArya.BusinessLogicLayer.Collections.FuelTypeCollection
            If ispopulated Then fueltypelst.Add(New Fueltype(Nothing, "--SELECT--", Nothing, Nothing, Nothing, Nothing))
            While myreader.Read
                fueltypelst.Add(New Fueltype(myreader("fuelid"), myreader("fuelname"), myreader("parentid"), myreader("unitid"), myreader("unitname"), myreader("accountcode")))
            End While
            myreader.Close()
            myreader = Nothing
            Return fueltypelst
        End Function
        Public Function fuelupdate() As Integer
            Dim objfueltype As New BrinksArya.BusinessLogicLayer.Fueltype
            Dim objsql As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlparams(4) As SqlParameter
            Dim retval As Integer
            sqlparams(0) = New SqlParameter("@fuelid", FuelId)
            sqlparams(1) = New SqlParameter("@fuelname", FuelName)
            sqlparams(2) = New SqlParameter("@unitid", UnitId)
            sqlparams(3) = New SqlParameter("@accountcode ", Accountcode)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateFuel", sqlparams)
            retval = sqlparams(4).Value
            objfueltype.Dispose()
            objsql = Nothing
            sqlparams = Nothing
            Return retval
        End Function
        Public Function fuelsave() As Integer
            Dim objfueltype As New BrinksArya.BusinessLogicLayer.Fueltype
            Dim objsql As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlparams(3) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@fuel", FuelName)
            sqlparams(1) = New SqlParameter("@unitid", UnitId)
            sqlparams(2) = New SqlParameter("@accountcode ", Accountcode)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertFuel", sqlparams)
            retValue = sqlparams(3).Value
            objfueltype.Dispose()
            objsql = Nothing
            sqlparams = Nothing
            Return retValue
        End Function
        Public Function fueltypeupdate() As Integer
            Dim objfueltype As New BrinksArya.BusinessLogicLayer.Fueltype
            Dim objsql As New DataAccessLayer.SqlHelper
            Dim sqlparams(3) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@fuelid", FuelId)
            sqlparams(1) = New SqlParameter("@parentid", ParentId)
            sqlparams(2) = New SqlParameter("@fuelname", FuelName)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateFuelType", sqlparams)
            retValue = sqlparams(3).Value
            objfueltype.Dispose()
            objsql = Nothing
            sqlparams = Nothing
            Return retValue
        End Function
        Public Function fuletypesave() As Integer
            Dim objfueltype As New BrinksArya.BusinessLogicLayer.Fueltype
            Dim objsql As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlparams(2) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@parentid", ParentId)
            sqlparams(1) = New SqlParameter("@fuelname", FuelName)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertFuelType", sqlparams)
            retValue = sqlparams(2).Value
            objfueltype.Dispose()
            objsql = Nothing
            sqlparams = Nothing
            Return retValue
        End Function
        Public Function deletetype() As Integer
            'Dim objfueltype As BrinksArya.BusinessLogicLayer.Fueltype
            Dim objsql As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlparams(1) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@fuelid", FuelId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_DeleteFuelType", sqlparams)
            retValue = sqlparams(1).Value
            objsql = Nothing
            sqlparams = Nothing
            Return retValue
        End Function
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

    End Class
End Namespace
