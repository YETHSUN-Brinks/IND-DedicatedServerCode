Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Vehicle
        Inherits System.ComponentModel.Component
        Private _branchvehicleid As Integer
        Private _branchid As Integer
        Private _branchname As String
        Private _vehicleno As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _vehicleoptionid As Integer
        Private _vehicleoption As String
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
        Public Sub New(ByVal branchvehicleid As Integer, ByVal branchid As Integer, ByVal branchname As String, ByVal vehicleno As String, ByVal remarks As String)
            _branchvehicleid = branchvehicleid
            _branchid = branchid
            _branchname = branchname
            _vehicleno = vehicleno
            _remarks = remarks
        End Sub
        Public Sub New(ByVal branchvehicleid As Integer, ByVal branchname As String, ByVal remarks As String)
            _vehicleoptionid = branchvehicleid
            _vehicleoption = branchname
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
        Public Property branchvehicleid() As Integer
            Get
                Return _branchvehicleid

            End Get
            Set(ByVal Value As Integer)
                _branchvehicleid = Value
            End Set
        End Property
        Public Property branchid() As Integer
            Get
                Return _branchid

            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property
        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property vehicleno() As String
            Get
                Return _vehicleno
            End Get
            Set(ByVal Value As String)
                _vehicleno = Value
            End Set
        End Property

        
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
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

        Public Property vehicleoptionid() As Integer
            Get
                Return _vehicleoptionid

            End Get
            Set(ByVal Value As Integer)
                _vehicleoptionid = Value
            End Set
        End Property
        Public Property vehicleoption() As String
            Get
                Return _vehicleoption
            End Get
            Set(ByVal Value As String)
                _vehicleoption = Value
            End Set
        End Property
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function GetVehicleOption(ByVal isPopulated As Boolean) As VehicleOptionCollection
            OrderBy = " order by vehicleoption"
            Dim SqlQuery As String = "select vehicleoptionid, vehicleoption,Remarks,addedby, modifiedby, modifiedon from V_VehicleOption " & WhereClause & OrderBy
            Return FillVehicleOption(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Getvehicle() As VehicleCollection
            Query = "select branchvehicleid,branchid,branchname,vehicleno,remarks from v_vehicle " & WhereClause & OrderBy
            Return Fillvehicle(GetDataReader(Query), False)
        End Function
        Public Function Getvehicle(ByVal isPopulated As Boolean) As VehicleCollection
            Dim SqlQuery As String = "select branchvehicleid,branchid,branchname,vehicleno,remarks from v_vehicle " & WhereClause & OrderBy
            Return Fillvehicle(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetvehicleForReport(ByVal isPopulated As Boolean) As VehicleCollection
            Dim SqlQuery As String = "select distinct branchvehicleid,branchid,'' as  branchname,vehicleno,remarks from V_VehicleForReport " & WhereClause & OrderBy
            Return Fillvehicle(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetVehicleType() As SqlDataReader
            Dim SqlQuery As String = "select * from v_getvehicletype " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function FillVehicleOption(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As VehicleOptionCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleOptionCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Vehicle(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Vehicle(DataReader("vehicleoptionid"), DataReader("vehicleoption"), DataReader("Remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function

        Private Function Fillvehicle(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As VehicleCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New vehicle(Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New vehicle(DataReader("branchvehicleid"), DataReader("branchid"), DataReader("branchname"), DataReader("vehicleno"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillvehicle
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@vehicleno", vehicleno)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertvehicle", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchvehicleid", branchvehicleid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@vehicleno", vehicleno)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updatevehicle", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@branchvehicleid", branchvehicleid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletevehicle", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace