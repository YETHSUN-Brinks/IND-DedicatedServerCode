Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS.BrinksArya.BusinessLogicLayer


    Public Class vendor
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _branchid As Integer
        Private _branchname As String
        Private _addr1 As String
        Private _addr2 As String
        Private _phone As String
        Private _ext As String
        Private _mobile As String
        Private _fax As String
        Private _contactperson1 As String
        Private _contactperson2 As String
        Private _remarks As String
        Private _vendorid As Integer
        Private _vendorname As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _accountcode As String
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
        Public Sub New(ByVal branchid As Integer, ByVal branchname As String, ByVal vendorid As Integer, ByVal vendorname As String, ByVal addr1 As String, ByVal addr2 As String, ByVal phone As String, ByVal ext As String, ByVal mobile As String, ByVal fax As String, ByVal contactperson1 As String, ByVal contactperson2 As String, ByVal remarks As String, ByVal AccountCode As String)
            _branchid = branchid
            _branchname = branchname
            _vendorid = vendorid
            _vendorname = vendorname
            _addr1 = addr1
            _addr2 = addr2
            _phone = phone
            _ext = ext
            _mobile = mobile
            _fax = fax
            _contactperson1 = contactperson1
            _contactperson2 = contactperson2
            _remarks = remarks
            _accountcode = AccountCode
        End Sub
        Public Sub New(ByVal vendorid As Integer, ByVal vendorname As String)
            _vendorid = vendorid
            _vendorname = vendorname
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
        Public Property vendorid() As Integer
            Get
                Return _vendorid
            End Get
            Set(ByVal Value As Integer)
                _vendorid = Value
            End Set
        End Property 'vendorid
        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'branchid
        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property vendorname() As String
            Get
                Return _vendorname
            End Get
            Set(ByVal Value As String)
                _vendorname = Value
            End Set
        End Property 'vendorname
        Public Property addr1() As String
            Get
                Return _addr1
            End Get
            Set(ByVal Value As String)
                _addr1 = Value
            End Set
        End Property 'addr1
        Public Property addr2() As String
            Get
                Return _addr2
            End Get
            Set(ByVal Value As String)
                _addr2 = Value
            End Set
        End Property 'addr2
        Public Property phone() As String
            Get
                Return _phone
            End Get
            Set(ByVal Value As String)
                _phone = Value
            End Set
        End Property 'phone
        Public Property ext() As String
            Get
                Return _ext
            End Get
            Set(ByVal Value As String)
                _ext = Value
            End Set
        End Property 'ext
        Public Property mobile() As String
            Get
                Return _mobile
            End Get
            Set(ByVal Value As String)
                _mobile = Value
            End Set
        End Property 'mobile
        Public Property fax() As String
            Get
                Return _fax
            End Get
            Set(ByVal Value As String)
                _fax = Value
            End Set
        End Property 'fax
        Public Property contactperson1() As String
            Get
                Return _contactperson1
            End Get
            Set(ByVal Value As String)
                _contactperson1 = Value
            End Set
        End Property 'contactperson1
        Public Property contactperson2() As String
            Get
                Return _contactperson2
            End Get
            Set(ByVal Value As String)
                _contactperson2 = Value
            End Set
        End Property 'contactperson2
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
        End Property 'AddedBy
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property 'ModifiedBy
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
        Public Property Accountcode() As String
            Get
                Return _accountcode
            End Get
            Set(ByVal Value As String)
                _accountcode = Value
            End Set
        End Property
        Public Function Getvendor(ByVal isPopulated As Boolean) As VendorCollection
            Dim SqlQuery As String = "Select vendorid,vendorname from vw_vendor " & WhereClause & OrderBy
            Return FillVendor(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getvendor
        Public Function GetVendor() As VendorCollection
            Dim sqlquery As String = "select branchid,branchname,vendorid,vendorname,addr1,addr2,phone,ext,mobile,fax,contactperson1,contactperson2,remarks,accountcode from vw_vendor " & WhereClause & OrderBy
            Return FillVendor(GetDataReader(sqlquery))
        End Function 'GetVendor
        Private Function FillVendor(ByVal datareader As SqlDataReader) As VendorCollection
            Dim itmList As New VendorCollection
            Dim fnextresult As Boolean = True
            Do Until Not fnextresult
                Do While datareader.Read
                    itmList.Add(New vendor(datareader("branchid"), datareader("branchname"), datareader("vendorid"), datareader("vendorname"), datareader("addr1"), datareader("addr2"), datareader("phone"), datareader("ext"), datareader("mobile"), datareader("fax"), datareader("contactperson1"), datareader("contactperson2"), datareader("remarks"), datareader("accountcode")))
                Loop
                fnextresult = datareader.NextResult
            Loop
            datareader.Close()
            datareader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillVendor
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
        End Function 'GetDataReader

        Private Function Fillvendor(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As VendorCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.VendorCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New vendor(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New vendor(DataReader("vendorid"), DataReader("vendorname")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillvendor
        Public Function Save() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@vendorname", vendorname)
            sqlParams(2) = New SqlParameter("@addr1", addr1)
            sqlParams(3) = New SqlParameter("@addr2", addr2)
            sqlParams(4) = New SqlParameter("@phone", phone)
            sqlParams(5) = New SqlParameter("@ext", ext)
            sqlParams(6) = New SqlParameter("@mobile", mobile)
            sqlParams(7) = New SqlParameter("@fax", fax)
            sqlParams(8) = New SqlParameter("@contactperson1", contactperson1)
            sqlParams(9) = New SqlParameter("@contactperson2", contactperson2)
            sqlParams(10) = New SqlParameter("@remarks", remarks)
            sqlParams(11) = New SqlParameter("@addedby", AddedBy)
            sqlParams(12) = New SqlParameter("@accountcode", Accountcode)
            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertVendor", sqlParams)
            RetValue = sqlParams(13).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(14) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@vendorid", vendorid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@vendorname", vendorname)
            sqlParams(3) = New SqlParameter("@addr1", addr1)
            sqlParams(4) = New SqlParameter("@addr2", addr2)
            sqlParams(5) = New SqlParameter("@phone", phone)
            sqlParams(6) = New SqlParameter("@ext", ext)
            sqlParams(7) = New SqlParameter("@mobile", mobile)
            sqlParams(8) = New SqlParameter("@fax", fax)
            sqlParams(9) = New SqlParameter("@contactperson1", contactperson1)
            sqlParams(10) = New SqlParameter("@contactperson2", contactperson2)
            sqlParams(11) = New SqlParameter("@remarks", remarks)
            sqlParams(12) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(13) = New SqlParameter("@accountcode", Accountcode)
            sqlParams(14) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateVendor", sqlParams)
            RetValue = sqlParams(14).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Edit
        Public Function Delete() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@vendorid", vendorid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_DeleteVendor", sqlParams)
            RetValue = sqlParams(1).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function
    End Class

End Namespace
