Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Data
Imports System.Data.SqlClient


Namespace BASS.BrinksArya.BusinessLogicLayer


    Public Class HiredVehicles
        Inherits System.ComponentModel.Component

        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _vehicleno As String
        Private _vehicleid As Integer
        Private _vendorid As Integer
        Private _vendorname As String

        Private _modelid As Integer
        Private _modelname As String

        Private _vehicleoptionid As Integer
        Private _vehicleoption As String

        Private _fueltypeid As Integer
        Private _fueltype As String

        Private _hiredt As String
        Private _hirefromdt As String
        Private _hiretodt As String
        Private _remarks As String
        Private _branchids As String
        Private _userid As Integer
        Private _objDataset As DataSet
        Private _datareader As SqlDataReader
        Private _branchid As Integer
        Private _branchname As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _addedon As String
        Private _modifiedon As String
        Private _vehicleregistrationdate As String
        Private _vehicletype As Integer


        'Private _query As String
        'Private _orderby As String
        'Private _where As String
        'Private _vehicleid As String
        'Private _typeid As Int16
        'Private _typename As String
        'Private _statusid As Int16
        'Private _statusname As String
        'Private _companyid As Integer
        'Private _branchid As Integer
        'Private _branchname As String
        'Private _companyname As String
        'Private _vehicletype As String
        'Private _vehicleno As String
        'Private _registrationno As String
        'Private _purchasedate As String
        'Private _registrationdate As String
        'Private _insurancedate As String
        'Private _rtodate As String
        'Private _pucdate As String
        'Private _maintenancedate As String
        'Private _engineno As String
        'Private _fuelid As Integer
        'Private _chasisno As String
        'Private _batteryno As String


        'Private _vehicleoptionid As Integer
        'Private _vehicleoption As String

        'Private _month As Integer
        'Private _year As Integer

        'Private _movedate As String
        'Private _accountcode As String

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

        Public Sub New(ByVal vehicleid As Integer, ByVal vehicleno As String, ByVal fueltype As String, ByVal fueltypeid As Integer, ByVal modelId As String, ByVal modelName As String, ByVal vendorid As Integer, ByVal vendorname As String, ByVal remarks As String, ByVal hiredt As String, ByVal hirefromdt As String, ByVal hiretodt As String, ByVal branchname As String, ByVal branchid As String)

            _vehicleno = vehicleno
            _vehicleid = vehicleid
            _fueltypeid = fueltypeid
            _fueltype = fueltype
            _modelid = modelId
            _modelname = _modelname
            _vendorid = vendorid
            _vendorname = vendorname
            _remarks = remarks
            _branchid = branchid
            _branchname = branchname
            _hiredt = hiredt
            _hirefromdt = hirefromdt
            _hiretodt = hiretodt

        End Sub 'New
        Public Sub New(ByVal vehicleid As Integer, ByVal vehicleno As String, ByVal fueltypeid As Integer, ByVal vehiclemodelid As Integer, ByVal vendorid As Integer, ByVal hiredate As String, ByVal hirefromdate As String, ByVal hiretodate As String, ByVal remarks As String, ByVal branchid As String, ByVal vehicleoptionid As Integer)
            _vehicleno = vehicleno
            _vehicleid = vehicleid
            _fueltypeid = fueltypeid
            _modelid = vehiclemodelid
            _vendorid = vendorid
            _hiredt = hiredate
            _hirefromdt = hirefromdate
            _hiretodt = hiretodate
            _remarks = remarks
            _branchid = branchid
            _vehicleoptionid = vehicleoptionid
        End Sub 'New
        Public Sub New(ByVal vehicleno As String, ByVal vehicleid As Integer, ByVal hiredate As String, ByVal vendorname As String, ByVal fueltype As String, ByVal branchname As String, ByVal modelname As String, ByVal vehicleoption As String, ByVal vehicleoptionid As Integer)
            _vehicleno = vehicleno
            _vehicleid = vehicleid
            _fueltype = fueltype
            _modelname = modelname
            _vendorname = vendorname
            _branchname = branchname
            _hiredt = hiredate
            _vehicleoption = vehicleoption
            _vehicleoptionid = vehicleoptionid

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
            _fueltypeid = Typeid
            _fueltype = TypeName
            _modelname = vehicleType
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
        Public Property Vehicleoptionid() As Integer
            Get
                Return _vehicleoptionid
            End Get
            Set(ByVal Value As Integer)
                _vehicleoptionid = Value
            End Set
        End Property 'CompanyId
        Public Property Vehicleoption() As String
            Get
                Return _vehicleoption
            End Get
            Set(ByVal Value As String)
                _vehicleoption = Value
            End Set
        End Property 'CompanyId
        Public Property Vendorid() As Integer
            Get
                Return _vendorid
            End Get
            Set(ByVal Value As Integer)
                _vendorid = Value
            End Set
        End Property 'CompanyId
        Public Property Vendorname() As String
            Get
                Return _vendorname
            End Get
            Set(ByVal Value As String)
                _vendorname = Value
            End Set
        End Property 'CompanyId
        Public Property Vehicleno() As String
            Get
                Return _vehicleno
            End Get
            Set(ByVal Value As String)
                _vehicleno = Value
            End Set
        End Property 'VehicleId
        Public Property Vehicleid() As Integer
            Get
                Return _vehicleid
            End Get
            Set(ByVal Value As Integer)
                _vehicleid = Value
            End Set
        End Property 'VehicleId
        Public Property fuelTypeId() As Integer
            Get
                Return _fueltypeid
            End Get
            Set(ByVal Value As Integer)
                _fueltypeid = Value
            End Set
        End Property 'TypeId
        Public Property fuelType() As String
            Get
                Return _fueltype
            End Get
            Set(ByVal Value As String)
                _fueltype = Value
            End Set
        End Property 'TypeId
        Public Property modelid() As Integer
            Get
                Return _modelid
            End Get
            Set(ByVal Value As Integer)
                _modelid = Value
            End Set
        End Property 'fuelid

        Public Property modelName() As String
            Get
                Return _modelname
            End Get
            Set(ByVal Value As String)
                _modelname = Value
            End Set
        End Property 'BranchName
        Public Property BranchId() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'BranchId

        Public Property BranchName() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property 'BranchName
        Public Property hiredt() As String
            Get
                Return _hiredt
            End Get
            Set(ByVal Value As String)
                _hiredt = Value
            End Set
        End Property 'vehicleoptionid
        Public Property hirefromdt() As String
            Get
                Return _hirefromdt
            End Get
            Set(ByVal Value As String)
                _hirefromdt = Value
            End Set
        End Property 'TypeName
        Public Property hiretodt() As String
            Get
                Return _hiretodt
            End Get
            Set(ByVal Value As String)
                _hiretodt = Value
            End Set
        End Property 'TypeName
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
        Public Property UserId() As Integer
            Get
                Return _userid
            End Get
            Set(ByVal Value As Integer)
                _userid = Value
            End Set
        End Property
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
        Public Property VehicleRegistrationDate() As String
            Get
                Return _vehicleregistrationdate
            End Get
            Set(ByVal Value As String)
                _vehicleregistrationdate = Value
            End Set
        End Property 'vehicleregistrationdate
        Public Property VehicleType() As String
            Get
                Return _vehicletype
            End Get
            Set(ByVal Value As String)
                _vehicletype = Value
            End Set
        End Property 'vehicleregistrationdate

#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        'Public Function GetHiredVehicleDetail() As DataSet
        '    Dim sqlparams(0) As SqlParameter
        '    sqlparams(0) = New SqlParameter("@whereclause", WhereClause)
        '    Return BrinksArya.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetHiredVehicledtl", sqlparams)
        '    sqlparams = Nothing
        'End Function
        Public Function GetHiredvehicledtl() As HiredVehicleCollection
            'SELECT TOP 1000 hiredvehicleid,vehicleno,fueltypeid,vehiclemodelid,vendorid,hiredate,hirefromdate,hiretodate,remarks,addedby,addedon,modifiedby,modifiedon,isdeleted,branchid FROM t_hiredvehicle & WhereClause & OrderBy)
            Query = " SELECT vehicleno, vehicleid,purchasedate,isnull(vendorname,'')vendorname ,fuelid,branchname,TypeName, vehicleoption,vehicleoption FROM vw_vehicleinfo " & WhereClause & OrderBy
            Return FillHiredVehicle(GetDataReader(Query))
        End Function 'GetVehicle
        Public Function GetVehicle() As HiredVehicleCollection
            'SELECT TOP 1000 hiredvehicleid,vehicleno,fueltypeid,vehiclemodelid,vendorid,hiredate,hirefromdate,hiretodate,remarks,addedby,addedon,modifiedby,modifiedon,isdeleted,branchid FROM t_hiredvehicle & WhereClause & OrderBy)
            Query = " SELECT vehicleid,vehicleno,fuelid,TypeId,isnull(vendorid,0) vendorid,purchasedate,isnull(hirefromdate,'') hirefromdate,isnull(hiretodate,'') hiretodate,remarks,isnull(branchid,0)branchid , isnull(vehicleoptionid,0) vehicleoptionid FROM tblvehiclemst " & WhereClause & OrderBy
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

        Public Function GetBrVeh(ByVal userid As Integer) As DataSet
            Dim objDa As New BAIPL.DataAccessLayer.SqlHelper
            objDataset = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connstrveh"), "SP_GetMonthEndBranches", userid)
            objDa = Nothing
            Return objDataset
        End Function 'GetBrVeh

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Dim ObjData As New BAIPL.DataAccessLayer.SqlHelper
            ObjDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
            ObjData = Nothing
            Return ObjDataReader
        End Function 'GetDataReader
        Private Function FillHiredVehicle(ByVal DataReader As SqlDataReader)
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.HiredVehicleCollection
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New HiredVehicles(DataReader("vehicleno"), DataReader("vehicleid"), objcommon.getBritishFormatDate(DataReader("hiredate")), DataReader("vendorname"), DataReader("fueltype"), DataReader("branchname"), DataReader("modelname"), DataReader("vehicleoption"), DataReader("vehicleoption")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVehicle
        Private Function FillVehicle(ByVal DataReader As SqlDataReader) As HiredVehicleCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.HiredVehicleCollection
            Dim fNextResult As Boolean = True

            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New HiredVehicles(DataReader("vehicleid"), DataReader("vehicleno"), DataReader("fuelid"), DataReader("typeid"), DataReader("Vendorid"), DataReader("purchasedate"), DataReader("hirefromdate"), DataReader("hiretodate"), DataReader("remarks"), DataReader("BranchId"), DataReader("vehicleoptionid")))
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
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", BranchId)
            sqlParams(1) = New SqlParameter("@Vendorid", Vendorid)
            sqlParams(2) = New SqlParameter("@hiredt", hiredt)
            sqlParams(3) = New SqlParameter("@hirefromdt", hirefromdt)
            sqlParams(4) = New SqlParameter("@hiretodt", hiretodt)
            sqlParams(5) = New SqlParameter("@VehicleNo", Vehicleno)
            sqlParams(6) = New SqlParameter("@fuelTypeId", fuelTypeId)
            sqlParams(7) = New SqlParameter("@modelid", modelid)
            sqlParams(8) = New SqlParameter("@Remarks", Remarks)
            sqlParams(9) = New SqlParameter("@AddedBy", AddedBy)
            sqlParams(10) = New SqlParameter("@vehicleoptionid", Vehicleoptionid)
            sqlParams(11) = New SqlParameter("@vehicleregistrationdate", VehicleRegistrationDate)
            sqlParams(12) = New SqlParameter("@hired_vehicle_type_id", VehicleType)
            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertHiredVehicle", sqlParams)
            RetValue = sqlParams(13).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        '********************************************************************************
        'Edit() subroutine edits data into the table
        '********************************************************************************
        Public Function Edit() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", BranchId)
            sqlParams(1) = New SqlParameter("@Vendorid", Vendorid)
            sqlParams(2) = New SqlParameter("@hiredt", hiredt)
            sqlParams(3) = New SqlParameter("@hirefromdt", hirefromdt)
            sqlParams(4) = New SqlParameter("@hiretodt", hiretodt)
            sqlParams(5) = New SqlParameter("@VehicleNo", Vehicleno)
            sqlParams(6) = New SqlParameter("@fuelTypeId", fuelTypeId)
            sqlParams(7) = New SqlParameter("@modelid", modelid)
            sqlParams(8) = New SqlParameter("@Remarks", Remarks)
            sqlParams(9) = New SqlParameter("@ModifiedBy", ModifiedBy)
            sqlParams(10) = New SqlParameter("@vehicleid", Vehicleid)
            sqlParams(11) = New SqlParameter("@vehicleoptionid", Vehicleoptionid)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateHiredVehicle", sqlParams)
            RetValue = sqlParams(12).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Edit
        Public Function Delete() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@vehicleid", Vehicleid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_DeleteHiredVehicle", sqlParams)
            RetValue = sqlParams(1).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function
    End Class

End Namespace
