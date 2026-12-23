Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BAIPL


Namespace BASS

    Public Class vehiclehistory
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _branchid As Integer
        Private _branchname As String
        Private _vehicleid As Integer
        Private _vehicleno As String
        Private _companyname As String
        Private _taxdtlid As String
        Private _taxid As Integer
        Private _optionname As String
        Private _donedt As String
        Private _duedt As String
        Private _amount As Double
        Private _remarks As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _isduedone As Integer
        Private _invoicenumber As String
        Private _kmreading As Integer
        Private _MVRmonth As Integer
        Private _MVRyear As Integer
        Private _flag As Integer
        Private _ismonthend As Boolean
        Private _objDataset As DataSet
        Private _datareader As SqlDataReader
        Private _isduedate As Integer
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

        Public Sub New(ByVal taxdtlid As String, ByVal optionname As String, ByVal branchid As Integer, ByVal branchname As String, ByVal vehicleid As Integer, ByVal vehicleno As String, ByVal donedt As String, ByVal duedt As String, ByVal amount As Double, ByVal Remarks As String, ByVal Invoicenumber As String, ByVal KmReading As Integer, ByVal MVRmonth As Integer, ByVal MVRyear As Integer, ByVal isduedone As Integer, ByVal ismonthend As Boolean, ByVal isduedate As Integer)
            _taxdtlid = taxdtlid
            _branchid = branchid
            _branchname = branchname
            _vehicleid = vehicleid
            _vehicleno = vehicleno
            _optionname = optionname
            _donedt = donedt
            _duedt = duedt
            _amount = amount
            _remarks = Remarks
            _invoicenumber = Invoicenumber
            _kmreading = KmReading
            _MVRmonth = MVRmonth
            _MVRyear = MVRyear
            _isduedone = isduedone
            _ismonthend = ismonthend
            _isduedate = isduedate
        End Sub 'New


        Public Sub New(ByVal vehicleid As Integer, ByVal vehicleno As String)
            _vehicleid = vehicleid
            _vehicleno = vehicleno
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
        Public Property isduedone() As Integer
            Get
                Return _isduedone
            End Get
            Set(ByVal Value As Integer)
                _isduedone = Value
            End Set
        End Property
        Public Property vehicleid() As Integer
            Get
                Return _vehicleid
            End Get

            Set(ByVal Value As Integer)
                _vehicleid = Value
            End Set
        End Property 'VehicleId
        Public Property companyname() As String
            Get
                Return _companyname
            End Get
            Set(ByVal Value As String)
                _companyname = Value
            End Set
        End Property 'companyname
        Public Property taxdtlid() As String
            Get
                Return _taxdtlid
            End Get
            Set(ByVal Value As String)
                _taxdtlid = Value
            End Set
        End Property 'optiondtlid

        Public Property taxid() As Integer
            Get
                Return _taxid
            End Get
            Set(ByVal Value As Integer)
                _taxid = Value
            End Set
        End Property 'optionid

        Public Property optionname() As String
            Get
                Return _optionname
            End Get
            Set(ByVal Value As String)
                _optionname = Value
            End Set
        End Property 'optionname

        Public Property branchid() As Integer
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
        Public Property donedate() As String
            Get
                Return _donedt
            End Get
            Set(ByVal Value As String)
                _donedt = Value
            End Set
        End Property 'donedate

        Public Property duedate() As String
            Get
                Return _duedt
            End Get
            Set(ByVal Value As String)
                _duedt = Value
            End Set
        End Property 'duedate
        Public Property amount() As Double
            Get
                Return _amount
            End Get
            Set(ByVal Value As Double)
                _amount = Value
            End Set
        End Property 'amount

        Public Property VehicleNo() As String
            Get
                Return _vehicleno
            End Get
            Set(ByVal Value As String)
                _vehicleno = Value
            End Set
        End Property 'VehicleNo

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
        Public Property InvoiceNumber() As String
            Get
                Return _invoicenumber
            End Get
            Set(ByVal Value As String)
                _invoicenumber = Value
            End Set
        End Property
        Public Property KmReading() As Integer
            Get
                Return _kmreading
            End Get
            Set(ByVal Value As Integer)
                _kmreading = Value
            End Set
        End Property
        Public Property MVRmonth() As Integer
            Get
                Return _MVRmonth
            End Get
            Set(ByVal Value As Integer)
                _MVRmonth = Value
            End Set
        End Property
        Public Property MVRyear() As Integer
            Get
                Return _MVRyear
            End Get
            Set(ByVal Value As Integer)
                _MVRyear = Value
            End Set
        End Property
        Public Property Flag() As Integer
            Get
                Return _flag
            End Get
            Set(ByVal Value As Integer)
                _flag = Value
            End Set
        End Property
        Public Property Ismonthend() As Boolean
            Get
                Return _ismonthend
            End Get
            Set(ByVal Value As Boolean)
                _ismonthend = Value
            End Set
        End Property
        Public Property IsDueDate() As Integer
            Get
                Return _isduedate
            End Get
            Set(ByVal Value As Integer)
                _isduedate = Value
            End Set
        End Property
#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function getTaxLog() As DataSet
            Dim objDa As New DataAccessLayer.SqlHelper
            Dim sqlquery As String = " select * from vw_taxlog " & WhereClause
            Return DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, sqlquery)
        End Function 'getTaxLog
        Public Function getvehicle() As VehicleHistoryCollection
            Dim sqlquery As String = "select taxdtlid,optionname,branchid,branchname,vehicleid,vehicleno,isnull(donedate,'')as donedate,isnull(duedate,'')as duedate,amount,remarks,invoicenumber,kmreading,mvrmonth,mvryear,isduedone,ismonthend,isduedate from vw_taxnotherdtl " & WhereClause & OrderBy
            Return FillVehicleHistory(GetDataReader(sqlquery))
        End Function 'getvehicle
        Private Function FillVehicleHistory(ByVal datareader As SqlDataReader) As VehicleHistoryCollection
            Dim itmList As New VehicleHistoryCollection
            Dim fnextresult As Boolean = True
            Do Until Not fnextresult
                Do While datareader.Read
                    itmList.Add(New vehiclehistory(datareader("taxdtlid"), datareader("optionname"), datareader("branchid"), datareader("branchname"), datareader("vehicleid"), datareader("vehicleno"), datareader("donedate"), datareader("duedate"), datareader("amount"), datareader("remarks"), datareader("invoicenumber"), datareader("kmreading"), datareader("mvrmonth"), datareader("mvryear"), datareader("isduedone"), datareader("ismonthend"), datareader("isduedate")))
                Loop
                fnextresult = datareader.NextResult
            Loop
            datareader.Close()
            datareader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVehicleHistory
        Public Function GetDefaultHist() As DataSet
            Dim objDa As New DataAccessLayer.SqlHelper
            Dim sqlquery As String = "select * from vw_getduedate " & WhereClause & OrderBy
            objDataset = DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, sqlquery)
            objDa = Nothing
            Return objDataset
        End Function
        Public Function GetDefaultString() As SqlDataReader
            Dim sqlquery As String = "select * from vw_getduedate " & WhereClause & OrderBy
            Return GetDataReader(sqlquery)
        End Function
        Public Function GetVehicle1(ByVal isPopulated As Boolean) As VehicleCollection
            Dim SqlQuery As String = "Select vehicleid,vehicleno from vw_vehicleinfo " & WhereClause & OrderBy
            Return FillVehicle(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetVehicle1

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Dim ObjData As New DataAccessLayer.SqlHelper
            ObjDataReader = DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
            ObjData = Nothing
            Return ObjDataReader
        End Function 'GetDataReader
        Private Function FillVehicle(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As VehicleCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New vehiclehistory(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New vehiclehistory(DataReader("vehicleid"), DataReader("vehicleno")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVehicle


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

        Public Function Save() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlParams(1) = New SqlParameter("@VEHUICLENO", VehicleNo)
            sqlParams(2) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(3) = New SqlParameter("@OPTIONID", taxid)
            sqlParams(4) = New SqlParameter("@DONEDATE", donedate)
            sqlParams(5) = New SqlParameter("@DUEDATE", duedate)
            sqlParams(6) = New SqlParameter("@AMOUNT", amount)
            sqlParams(7) = New SqlParameter("@COMPANYNAME", companyname)
            sqlParams(8) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(9) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(10) = New SqlParameter("@INVOICENUMBER", InvoiceNumber)
            sqlParams(11) = New SqlParameter("@KMREADING", KmReading)
            sqlParams(12) = New SqlParameter("@mvrmonth", MVRmonth)
            sqlParams(13) = New SqlParameter("@mvryear", MVRyear)
            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertVehicleHistory", sqlParams)
            RetValue = sqlParams(14).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(16) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@OPTIONDTLID", taxdtlid)
            sqlParams(1) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlParams(2) = New SqlParameter("@VEHICLENO", VehicleNo)
            sqlParams(3) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(4) = New SqlParameter("@OPTIONID", taxid)
            sqlParams(5) = New SqlParameter("@DONEDATE", donedate)
            sqlParams(6) = New SqlParameter("@DUEDATE", duedate)
            sqlParams(7) = New SqlParameter("@AMOUNT", amount)
            sqlParams(8) = New SqlParameter("@COMPANYNAME", companyname)
            sqlParams(9) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(10) = New SqlParameter("@MODIFIEDBY", ModifiedBy)
            sqlParams(11) = New SqlParameter("@INVOICENUMBER", InvoiceNumber)
            sqlParams(12) = New SqlParameter("@KMREADING", KmReading)
            sqlParams(13) = New SqlParameter("@mvrmonth", MVRmonth)
            sqlParams(14) = New SqlParameter("@mvryear", MVRyear)
            sqlParams(15) = New SqlParameter("@flag", Flag)
            sqlParams(16) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateVehicleHistory", sqlParams)
            RetValue = sqlParams(16).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Edit

        Public Function Delete() As Integer
            Dim objda As New DataAccessLayer.SqlHelper
            Dim retvalue As Integer
            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@taxdtlid", taxdtlid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_DeleteTaxOthers", sqlparams)
            retvalue = sqlparams(1).Value
            objda = Nothing
            sqlparams = Nothing
            Return retvalue
        End Function 'Delete
        Public Function Cancel() As Integer
            Dim objda As New DataAccessLayer.SqlHelper
            Dim retvalue As Integer
            Dim sqlparams(2) As SqlParameter
            sqlparams(0) = New SqlParameter("@taxdtlid", taxdtlid)
            sqlparams(1) = New SqlParameter("@remarks", Remarks)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_CancelTaxOthers", sqlparams)
            retvalue = sqlparams(2).Value
            objda = Nothing
            sqlparams = Nothing
            Return retvalue
        End Function 'Delete
        Public Function MiscellaneousSave() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlParams(1) = New SqlParameter("@VEHUICLENO", VehicleNo)
            sqlParams(2) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(3) = New SqlParameter("@OPTIONID", taxid)
            sqlParams(4) = New SqlParameter("@DONEDATE", donedate)
            sqlParams(5) = New SqlParameter("@AMOUNT", amount)
            sqlParams(6) = New SqlParameter("@COMPANYNAME", companyname)
            sqlParams(7) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(8) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(9) = New SqlParameter("@INVOICENUMBER", InvoiceNumber)
            sqlParams(10) = New SqlParameter("@KMREADING", KmReading)
            sqlParams(11) = New SqlParameter("@mvrmonth", MVRmonth)
            sqlParams(12) = New SqlParameter("@mvryear", MVRyear)
            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertMiscellaneousHistory", sqlParams)
            RetValue = sqlParams(13).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function MiscellaneousEdit() As Integer
            Dim ObjDa As New DataAccessLayer.SqlHelper
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@OPTIONDTLID", taxdtlid)
            sqlParams(1) = New SqlParameter("@VEHICLEID", vehicleid)
            sqlParams(2) = New SqlParameter("@VEHICLENO", VehicleNo)
            sqlParams(3) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(4) = New SqlParameter("@OPTIONID", taxid)
            sqlParams(5) = New SqlParameter("@DONEDATE", donedate)
            sqlParams(6) = New SqlParameter("@AMOUNT", amount)
            sqlParams(7) = New SqlParameter("@COMPANYNAME", companyname)
            sqlParams(8) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(9) = New SqlParameter("@MODIFIEDBY", ModifiedBy)
            sqlParams(10) = New SqlParameter("@INVOICENUMBER", InvoiceNumber)
            sqlParams(11) = New SqlParameter("@KMREADING", KmReading)
            sqlParams(12) = New SqlParameter("@mvrmonth", MVRmonth)
            sqlParams(13) = New SqlParameter("@mvryear", MVRyear)
            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateMiscellaneousHistory", sqlParams)
            RetValue = sqlParams(14).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Edit
    End Class

End Namespace
