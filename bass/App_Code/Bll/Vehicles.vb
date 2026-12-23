Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Data
Imports System.Data.SqlClient


Namespace BASS.BrinksArya.BusinessLogicLayer


    Public Class Vehicles
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _vehicleid As String
        Private _typeid As Int16
        Private _typename As String
        Private _statusid As Int16
        Private _statusname As String
        Private _companyid As Integer
        Private _branchid As Integer
        Private _branchname As String
        Private _companyname As String
        Private _vehicletype As String
        Private _vehicleno As String
        Private _registrationno As String
        Private _purchasedate As String
        Private _registrationdate As String
        Private _insurancedate As String
        Private _rtodate As String
        Private _pucdate As String
        Private _maintenancedate As String
        Private _engineno As String
        Private _fuelid As Integer
        Private _chasisno As String
        Private _batteryno As String
        Private _remarks As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _vehicleoptionid As Integer
        Private _vehicleoption As String
        Private _branchids As String
        Private _month As Integer
        Private _year As Integer
        Private _userid As Integer
        Private _movedate As String
        Private _accountcode As String
        Private _vendorid As Integer
        Private _vendorname As String
        Private _hirefromdate As String
        Private _hiretodate As String
        Private _objDataset As DataSet
        Private _datareader As SqlDataReader
        'Private _isreset As Boolean
        'Private _resetat As Integer
        Private ReadOnly VehicleQuery As String = ConfigurationManager.AppSettings("vehiclequery")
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

        Public Sub New(ByVal VehicleId As Integer, ByVal vehicleno As String, ByVal fuelid As Integer, ByVal TypeId As String, ByVal TypeName As String, ByVal statusid As Int16, ByVal statusname As String, ByVal companyid As Integer, ByVal companyname As String, ByVal RegistrationNo As String, ByVal PurchaseDate As String, ByVal RegistrationDate As String, ByVal EngineNo As String, ByVal ChasisNo As String, ByVal BatteryNo As String, ByVal Remarks As String, ByVal branchid As Integer, ByVal branchname As String, ByVal vehicleoptionid As Integer, ByVal vehicleoption As String, ByVal AccountCode As String, ByVal vendorid As Integer, ByVal vendorname As String, ByVal hirefromdate As String, ByVal hiretodate As String)
            _vehicleid = VehicleId
            _vehicleno = vehicleno
            _fuelid = fuelid
            ' _vehicletype = VehicleType
            _typeid = TypeId
            _typename = TypeName
            _statusid = statusid
            _statusname = statusname
            _companyid = companyid
            _companyname = companyname
            _registrationno = RegistrationNo
            _purchasedate = PurchaseDate
            _registrationdate = RegistrationDate
            _engineno = EngineNo
            _chasisno = ChasisNo
            _batteryno = BatteryNo
            _remarks = Remarks
            _branchid = branchid
            _branchname = branchname
            _vehicleoptionid = vehicleoptionid
            _vehicleoption = vehicleoption
            _accountcode = AccountCode
            _vendorid = vendorid
            _vendorname = vendorname
            _hirefromdate = hirefromdate
            _hiretodate = hiretodate
        End Sub 'New

        Public Sub New(ByVal VehicleId As String, ByVal VehicleNo As String)
            _vehicleid = VehicleId
            _vehicleno = VehicleNo
        End Sub
        Public Sub New(ByVal vehicleid As Integer, ByVal vehicleno As String, ByVal branchid As Integer, ByVal branchname As String)
            _vehicleid = vehicleid
            _vehicleno = vehicleno
            _branchid = branchid
            _branchname = branchname

        End Sub
        Public Sub New(ByVal Typeid As Integer, ByVal TypeName As String, ByVal vehicleType As String)
            _typeid = Typeid
            _typename = TypeName
            _vehicletype = vehicleType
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

#Region "Properties "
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
        Public Property VehicleId() As String
            Get
                Return _vehicleid
            End Get
            Set(ByVal Value As String)
                _vehicleid = Value
            End Set
        End Property 'VehicleId
        Public Property TypeId() As Int16
            Get
                Return _typeid
            End Get
            Set(ByVal Value As Int16)
                _typeid = Value
            End Set
        End Property 'TypeId
        Public Property fuelid() As Integer
            Get
                Return _fuelid
            End Get
            Set(ByVal Value As Integer)
                _fuelid = Value
            End Set
        End Property 'fuelid

        Public Property TypeName() As String
            Get
                Return _typename
            End Get
            Set(ByVal Value As String)
                _typename = Value
            End Set
        End Property 'TypeName

        Public Property StatusId() As Int16
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Int16)
                _statusid = Value
            End Set
        End Property 'StatusId
        Public Property StatusName() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
            End Set
        End Property 'StatusName

        Public Property BranchId() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'BranchId
        Public Property vehicleoptionid() As Integer
            Get
                Return _vehicleoptionid
            End Get
            Set(ByVal Value As Integer)
                _vehicleoptionid = Value
            End Set
        End Property 'vehicleoptionid
        Public Property BranchName() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property 'BranchName
        Public Property vehicleoption() As String
            Get
                Return _vehicleoption
            End Get
            Set(ByVal Value As String)
                _vehicleoption = Value
            End Set
        End Property 'vehicleoption
        Public Property CompanyId() As Integer
            Get
                Return _companyid
            End Get
            Set(ByVal Value As Integer)
                _companyid = Value
            End Set
        End Property 'CompanyId
        Public Property CompanyName() As String
            Get
                Return _companyname
            End Get
            Set(ByVal Value As String)
                _companyname = Value
            End Set
        End Property 'CompanyName

        Public Property VehicleNo() As String
            Get
                Return _vehicleno
            End Get
            Set(ByVal Value As String)
                _vehicleno = Value
            End Set
        End Property 'VehicleNo

        Public Property RegistrationNo() As String
            Get
                Return _registrationno
            End Get
            Set(ByVal Value As String)
                _registrationno = Value
            End Set
        End Property 'RegistrationNo

        Public Property PurchaseDate() As String
            Get
                Return _purchasedate
            End Get
            Set(ByVal Value As String)
                _purchasedate = Value
            End Set
        End Property 'PurchaseDate
        Public Property InsuranceDate() As String
            Get
                Return _insurancedate
            End Get
            Set(ByVal Value As String)
                _insurancedate = Value
            End Set
        End Property 'InsuranceDate
        Public Property RTODate() As String
            Get
                Return _rtodate
            End Get
            Set(ByVal Value As String)
                _rtodate = Value
            End Set
        End Property 'RTODate
        Public Property PUCDate() As String
            Get
                Return _pucdate
            End Get
            Set(ByVal Value As String)
                _pucdate = Value
            End Set
        End Property 'PUCDate
        Public Property MaintenanceDate() As String
            Get
                Return _maintenancedate
            End Get
            Set(ByVal Value As String)
                _maintenancedate = Value
            End Set
        End Property 'MaintenanceDate
        Public Property RegistrationDate() As String
            Get
                Return _registrationdate
            End Get
            Set(ByVal Value As String)
                _registrationdate = Value
            End Set
        End Property 'RegistrationDate

        Public Property EngineNo() As String
            Get
                Return _engineno
            End Get
            Set(ByVal Value As String)
                _engineno = Value
            End Set
        End Property 'EngineNo

        Public Property ChasisNo() As String
            Get
                Return _chasisno
            End Get
            Set(ByVal Value As String)
                _chasisno = Value
            End Set
        End Property 'ChasisNo

        Public Property VehicleType() As String
            Get
                Return _vehicletype
            End Get
            Set(ByVal Value As String)
                _vehicletype = Value
            End Set
        End Property 'VehicleType

        Public Property BatteryNo() As String
            Get
                Return _batteryno
            End Get
            Set(ByVal Value As String)
                _batteryno = Value
            End Set
        End Property 'BatteryNo

        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks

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

        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property 'AddedBy
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property 'ModifiedBy
        Public Property Branchids() As String
            Get
                Return _branchids
            End Get
            Set(ByVal Value As String)
                _branchids = Value
            End Set
        End Property
        Public Property Month() As Integer
            Get
                Return _month
            End Get
            Set(ByVal Value As Integer)
                _month = Value
            End Set
        End Property
        Public Property Year() As Integer
            Get
                Return _year
            End Get
            Set(ByVal Value As Integer)
                _year = Value
            End Set
        End Property 'AddedBy
        Public Property UserId() As Integer
            Get
                Return _userid
            End Get
            Set(ByVal Value As Integer)
                _userid = Value
            End Set
        End Property
        Public Property Movedate() As String
            Get
                Return _movedate
            End Get
            Set(ByVal Value As String)
                _movedate = Value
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
        Public Property vendorId() As Integer
            Get
                Return _vendorid
            End Get
            Set(ByVal Value As Integer)
                _vendorid = Value
            End Set
        End Property 'CompanyId
        Public Property vendorName() As String
            Get
                Return _vendorname
            End Get
            Set(ByVal Value As String)
                _vendorname = Value
            End Set
        End Property 'CompanyName
        Public Property HirefromDate() As String
            Get
                Return _hirefromdate
            End Get
            Set(ByVal Value As String)
                _hirefromdate = Value
            End Set
        End Property 'MaintenanceDate
        Public Property HiretoDate() As String
            Get
                Return _hiretodate
            End Get
            Set(ByVal Value As String)
                _hiretodate = Value
            End Set
        End Property 'RegistrationDate
#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetVehicle() As VehicleCollection
            'Query = VehicleQuery & WhereClause & OrderBy
            Query = " select * from vw_vehicleinfo " & WhereClause & OrderBy
            Return FillVehicle(GetDataReader(Query))
        End Function 'GetVehicle
        Public Function GetVehicleType() As VehicleCollection
            Dim sqlquery As String = " select typeid,TypeName,isnull(vehicletype,'') as vehicletype from vw_vehicleinfo " & WhereClause & OrderBy
            Return FillVehicleType(GetDataReader(sqlquery))
        End Function
        Public Function GetVehicle(ByVal isPopulated As Boolean) As VehicleCollection
            Dim SqlQuery As String = "Select distinct vehicleid,vehicleno from vw_vehicleinfo " & WhereClause & OrderBy
            Return FillVehicle(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetVehicle(populated)
        'Public Function GetVehicleBranchwise(ByVal isPopulated As Boolean) As VehicleCollection
        '    Dim SqlQuery As String = "Select vehicleid,vehicleno from vw_branchvehicledtl " & WhereClause & OrderBy
        '    Return FillVehicle(GetDataReader(SqlQuery), isPopulated)
        'End Function 'GetVehicle(populated)


        Public Function GetData() As SqlDataReader
            Dim sqlparams(3) As SqlParameter
            Dim objDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim val As Integer
            sqlparams(0) = New SqlParameter("@branchids", Branchids)
            sqlparams(1) = New SqlParameter("@month", Month)
            sqlparams(2) = New SqlParameter("@year", Year)
            sqlparams(3) = New SqlParameter("@val", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            ObjDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_GetNotUsedVehicle", sqlparams)
            objDa = Nothing
            sqlparams = Nothing
            Return ObjDataReader
        End Function
        Public Function NotUseVehicle() As Integer
            Dim sqlparams(4) As SqlParameter
            Dim objDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim RetValue As Integer
            sqlparams(0) = New SqlParameter("@vehicleid", VehicleId)
            sqlparams(1) = New SqlParameter("@branchid", Branchids)
            sqlparams(2) = New SqlParameter("@movementdate", Movedate)
            sqlparams(3) = New SqlParameter("@addedby", AddedBy)
            sqlparams(4) = New SqlParameter("@val", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_VehicleNotInUse", sqlparams)
            RetValue = sqlparams(4).Value
            objDa = Nothing
            sqlparams = Nothing
            Return RetValue
        End Function
        Public Function GetBrVeh(ByVal userid As Integer) As DataSet
            'Dim objDa As New BrinksArya.DataAccessLayer.SqlHelper
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connstrveh"), "SP_GetMonthEndBranches", userid)
            'objDa = Nothing
            'Return objDataset
        End Function 'GetBrVeh

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
        End Function 'GetDataReader

        Private Function FillVehicle(ByVal DataReader As SqlDataReader) As VehicleCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Vehicles(DataReader("vehicleid"), DataReader("vehicleno"), DataReader("fuelid"), DataReader("typeid"), DataReader("typename"), DataReader("statusid"), DataReader("statusname"), DataReader("companyid"), DataReader("companyname"), DataReader("RegistrationNo"), DataReader("PurchaseDate"), DataReader("RegisteredDate"), DataReader("EngineNo"), DataReader("ChasisNo"), DataReader("BatteryNo"), DataReader("Remarks"), DataReader("branchid"), DataReader("branchname"), DataReader("vehicleoptionid"), DataReader("vehicleoption"), DataReader("accountcode"), DataReader("vendorid"), DataReader("vendorname"), DataReader("hirefromdate"), DataReader("hiretodate")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVehicle
        Private Function FillVehicleType(ByVal DataReader As SqlDataReader) As VehicleCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Dim fNextResult As Boolean = True

            Do While DataReader.Read
                itmList.Add(New Vehicles(DataReader("typeid"), DataReader("TypeName"), DataReader("vehicletype")))
            Loop
            fNextResult = DataReader.NextResult

            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVehicle
        Private Function FillVehicle1(ByVal DataReader As SqlDataReader)
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Vehicles(DataReader("vehicleid"), DataReader("vehicleno"), DataReader("branchid"), DataReader("branchname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function GetTransferredVehicle(ByVal bid As String) As VehicleCollection
            Dim objcommon As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", bid)
            ObjDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_GetTransferredVehicle", sqlParams)
            objcommon = Nothing
            Return FillVehicle(ObjDataReader, True)
        End Function 'GetTranferredVehicle

        Private Function FillVehicle(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As VehicleCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Vehicles(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Vehicles(DataReader("vehicleid"), DataReader("vehicleno")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVehicle
        Public Function GetTransferredVehiclet(ByVal bid As String) As VehicleCollection
            Dim objcommon As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", bid)
            ObjDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_GetTransferredVehicle", sqlParams)
            objcommon = Nothing
            Return FillVehiclet(ObjDataReader, True)
        End Function 'GetTranferredVehicle
        Private Function FillVehiclet(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As VehicleCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Dim fNextResult As Boolean = True
            'If Ispopulated Then itmList.Add(New Vehicles(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Vehicles(DataReader("vehicleid"), DataReader("vehicleno")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVehicle

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer
            vendorId = ConfigurationManager.AppSettings("vendorid")
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(21) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@STATUSID", StatusId)
            sqlParams(1) = New SqlParameter("@COMPANYID", CompanyId)
            sqlParams(2) = New SqlParameter("@BRANCHID", BranchId)
            sqlParams(3) = New SqlParameter("@VEHICLEOPTIONID", vehicleoptionid)
            sqlParams(4) = New SqlParameter("@VEHICLETYPE", TypeId)
            sqlParams(5) = New SqlParameter("@VEHICLENO", VehicleNo)
            sqlParams(6) = New SqlParameter("@fuelid", fuelid)
            sqlParams(7) = New SqlParameter("@REGISTRATIONNO", RegistrationNo)
            sqlParams(8) = New SqlParameter("@PURCHASEDATE", PurchaseDate)
            sqlParams(9) = New SqlParameter("@REGISTEREDDATE", RegistrationDate)
            sqlParams(10) = New SqlParameter("@ENGINENO", EngineNo)
            sqlParams(11) = New SqlParameter("@CHASISNO", ChasisNo)
            sqlParams(12) = New SqlParameter("@BATTERYNO", BatteryNo)
            sqlParams(13) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(14) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(15) = New SqlParameter("@INSURANCEDUEDATE", InsuranceDate)
            sqlParams(16) = New SqlParameter("@RTODUEDATE", RTODate)
            sqlParams(17) = New SqlParameter("@PUCDUEDATE", PUCDate)
            sqlParams(18) = New SqlParameter("@MAINTENANCEDUEDATE", MaintenanceDate)
            sqlParams(19) = New SqlParameter("@accountcode", Accountcode)
            sqlParams(20) = New SqlParameter("@vendorid", vendorId)

            sqlParams(21) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertVehicle", sqlParams)
            RetValue = sqlParams(21).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        '********************************************************************************
        'Edit() subroutine edits data into the table
        '********************************************************************************
        Public Function Edit() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(18) As SqlParameter
            Dim RetValue As Integer
            vendorId = ConfigurationManager.AppSettings("vendorid")
            sqlParams(0) = New SqlParameter("@VEHICLEID", VehicleId)
            sqlParams(1) = New SqlParameter("@STATUSID", StatusId)
            sqlParams(2) = New SqlParameter("@COMPANYID", CompanyId)
            sqlParams(3) = New SqlParameter("@BRANCHID", BranchId)
            sqlParams(4) = New SqlParameter("@VEHICLEOPTIONID", vehicleoptionid)
            sqlParams(5) = New SqlParameter("@VEHICLETYPE", TypeId)
            sqlParams(6) = New SqlParameter("@VEHICLENO", VehicleNo)
            sqlParams(7) = New SqlParameter("@fuelid", fuelid)
            sqlParams(8) = New SqlParameter("@REGISTRATIONNO", RegistrationNo)
            sqlParams(9) = New SqlParameter("@PURCHASEDATE", PurchaseDate)
            sqlParams(10) = New SqlParameter("@REGISTEREDDATE", RegistrationDate)
            sqlParams(11) = New SqlParameter("@ENGINENO", EngineNo)
            sqlParams(12) = New SqlParameter("@CHASISNO", ChasisNo)
            sqlParams(13) = New SqlParameter("@BATTERYNO", BatteryNo)
            sqlParams(14) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(15) = New SqlParameter("@MODIFIEDBY", ModifiedBy)
            sqlParams(16) = New SqlParameter("@accountcode", Accountcode)
            sqlParams(17) = New SqlParameter("@vendorid", vendorId)
            sqlParams(18) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateVehicle", sqlParams)
            RetValue = sqlParams(18).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Edit
        Public Function Delete() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@VEHICLEID", VehicleId)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_DeleteVehicle", sqlParams)
            RetValue = sqlParams(1).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function
    End Class

End Namespace
