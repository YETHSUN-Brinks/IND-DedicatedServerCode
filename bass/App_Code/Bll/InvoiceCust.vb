Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class InvoiceCust
        Inherits System.ComponentModel.Component
        Private _invoicecustomerid As Integer
        Private _invoicecustomer As String
        Private _address As String
        Private _cityid As Integer
        Private _billtocustomerid As Integer
        Private _pincode As String
        Private _telephone As String
        Private _fax As String
        Private _mobile As String
        Private _emailid As String
        Private _remarks As String
        Private _addedby As Integer
        Private _modifiedby As Integer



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
        Public Sub New(ByVal invoicecustomerid As Integer, ByVal invoicecustomer As String, ByVal address As String, ByVal cityid As Integer, _
                       ByVal pincode As String, ByVal telephone As String, ByVal mobile As String, ByVal remarks As String, ByVal fax As String)
            _invoicecustomerid = invoicecustomerid
            _invoicecustomer = invoicecustomer
            _address = address
            _cityid = cityid
            _pincode = pincode
            _telephone = telephone
            _mobile = mobile
            _remarks = remarks
            _fax = fax
        End Sub
        Public Sub New(ByVal invoicecustomerid As Integer, ByVal invoicecustomer As String)
            _invoicecustomerid = invoicecustomerid
            _invoicecustomer = invoicecustomer
        End Sub
        Public Sub New(ByVal invoicecustomerid As Integer)
            _invoicecustomerid = invoicecustomerid

        End Sub
        'Public Sub New(ByVal employeeid As Integer, ByVal fname As String, ByVal branchid As String)
        '    _employeeid = employeeid
        '    _fname = fname
        '    _branchid = branchid
        'End Sub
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

       
        Public Property invoicecustomerid() As Integer
            Get
                Return _invoicecustomerid

            End Get
            Set(ByVal Value As Integer)
                _invoicecustomerid = Value
            End Set
        End Property
        Public Property invoicecustomer() As String
            Get
                Return _invoicecustomer
            End Get
            Set(ByVal Value As String)
                _invoicecustomer = Value
            End Set
        End Property
        Public Property address() As String
            Get
                Return _address

            End Get
            Set(ByVal Value As String)
                _address = Value
            End Set
        End Property
       
        Public Property cityid() As Integer
            Get
                Return _cityid

            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property
        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid

            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property
        Public Property pincode() As String
            Get
                Return _pincode

            End Get
            Set(ByVal Value As String)
                _pincode = Value
            End Set
        End Property
        Public Property phone() As String
            Get
                Return _telephone
            End Get
            Set(ByVal Value As String)
                _telephone = Value
            End Set
        End Property
        Public Property mobile() As String
            Get
                Return _mobile
            End Get
            Set(ByVal Value As String)
                _mobile = Value
            End Set
        End Property
        Public Property fax() As String
            Get
                Return _fax

            End Get
            Set(ByVal Value As String)
                _fax = Value
            End Set
        End Property
        Public Property emailid() As String
            Get
                Return _emailid
            End Get
            Set(ByVal Value As String)
                _emailid = Value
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
       
        
        Public Function GetInvoiceCustomer() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@invoicecustomerid", invoicecustomerid)
            sqlParams(1) = New SqlParameter("@invoicecustomer", invoicecustomer)
            sqlParams(2) = New SqlParameter("@billtocustomerid", billtocustomerid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetInvoiceCustomer", sqlParams)
        End Function
        
        Public Function GetBillToCust() As SqlDataReader
            Dim SqlQuery As String = "select  distinct  billtocustomerid,billtocustomer from  T_BillToCustomer"
            Return GetDataReader(SqlQuery)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function Save() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(0) = New SqlParameter("@invoicecustomer", invoicecustomer)
            sqlParams(1) = New SqlParameter("@address", address)
            sqlParams(2) = New SqlParameter("@cityid", cityid)
            sqlParams(3) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(4) = New SqlParameter("@pincode", pincode)
            sqlParams(5) = New SqlParameter("@phone", phone)
            sqlParams(6) = New SqlParameter("@mobile", mobile)
            sqlParams(7) = New SqlParameter("@fax", fax)
            sqlParams(8) = New SqlParameter("@email", emailid)
            sqlParams(9) = New SqlParameter("@remarks", remarks)
            sqlParams(10) = New SqlParameter("@addedby", AddedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertinvoicecustomer", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@invoicecustomerid", invoicecustomerid)
            'sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@invoicecustomer", invoicecustomer)
            sqlParams(2) = New SqlParameter("@address", address)
            sqlParams(3) = New SqlParameter("@cityid", cityid)
            sqlParams(4) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(5) = New SqlParameter("@pincode", pincode)
            sqlParams(6) = New SqlParameter("@phone", phone)
            sqlParams(7) = New SqlParameter("@mobile", mobile)
            sqlParams(8) = New SqlParameter("@fax", fax)
            sqlParams(9) = New SqlParameter("@email", emailid)
            sqlParams(10) = New SqlParameter("@remarks", remarks)
            sqlParams(11) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updateinvoicecustomer", sqlParams)
            RetValue = sqlParams(12).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@invoicecustomerid", invoicecustomerid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deleteinvoicecustomer", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
       
    End Class
    

End Namespace
