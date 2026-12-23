Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Customer
        Inherits System.ComponentModel.Component

        Private _customerid As String
        Private _customercode As String
        Private _customername As String
        Private _customeraddress As String
        Private _cityid As String
        Private _pincode As String
        Private _telephone As String
        Private _fax As String
        Private _email As String
        Private _statusid As String
        Private _networkid As String
        Private _networkname As String
        Private _cityname As String
        Private _statusname As String
        Private _stateid As String
        Private _statename As String
        Private _zoneid As String
        Private _zonename As String
        Private _countryid As String
        Private _countryname As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _branchid As Integer
        Private _billtocustomerid As Integer
#Region " Component Designer generated code "

        Public Sub New(ByVal customerid As Integer, ByVal customercode As String, ByVal customername As String, ByVal customeraddress As String, ByVal cityid As String, ByVal pincode As String, ByVal telephone As String, ByVal fax As String, ByVal email As String, ByVal statusid As String, ByVal cityname As String, ByVal statusname As String, ByVal stateid As String, ByVal statename As String, ByVal zoneid As String, ByVal zonename As String, ByVal countryid As String, ByVal countryname As String, ByVal remarks As String)
            _customerid = customerid
            _customercode = customercode
            _customername = customername
            _customeraddress = customeraddress
            _cityid = cityid
            _pincode = pincode
            _telephone = telephone
            _fax = fax
            _email = email
            _statusid = statusid
            '_networkid = networkid
            '_networkname = networkname
            _cityname = cityname
            _statusname = statusname
            _stateid = stateid
            _statename = statename
            _zoneid = zoneid
            _zonename = zonename
            _countryid = countryid
            _countryname = countryname
            _remarks = remarks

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



        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property

        Public Property customercode() As String
            Get
                Return _customercode
            End Get
            Set(ByVal Value As String)
                _customercode = Value
            End Set
        End Property

        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
            End Set
        End Property

        Public Property customeraddress() As String
            Get
                Return _customeraddress
            End Get
            Set(ByVal Value As String)
                _customeraddress = Value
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

        Public Property pincode() As String
            Get
                Return _pincode
            End Get
            Set(ByVal Value As String)
                _pincode = Value
            End Set
        End Property

        Public Property telephone() As String
            Get
                Return _telephone
            End Get
            Set(ByVal Value As String)
                _telephone = Value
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

        Public Property email() As String
            Get
                Return _email
            End Get
            Set(ByVal Value As String)
                _email = Value
            End Set
        End Property

        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property

        Public Property networkid() As String
            Get
                Return _networkid
            End Get
            Set(ByVal Value As String)
                _networkid = Value
            End Set
        End Property

        Public Property networkname() As String
            Get
                Return _networkname
            End Get
            Set(ByVal Value As String)
                _networkname = Value
            End Set
        End Property

        Public Property cityname() As String
            Get
                Return _cityname
            End Get
            Set(ByVal Value As String)
                _cityname = Value
            End Set
        End Property

        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
            End Set
        End Property

        Public Property stateid() As String
            Get
                Return _stateid
            End Get
            Set(ByVal Value As String)
                _stateid = Value
            End Set
        End Property

        Public Property statename() As String
            Get
                Return _statename
            End Get
            Set(ByVal Value As String)
                _statename = Value
            End Set
        End Property

        Public Property zoneid() As String
            Get
                Return _zoneid
            End Get
            Set(ByVal Value As String)
                _zoneid = Value
            End Set
        End Property

        Public Property zonename() As String
            Get
                Return _zonename
            End Get
            Set(ByVal Value As String)
                _zonename = Value
            End Set
        End Property

        Public Property countryid() As String
            Get
                Return _countryid
            End Get
            Set(ByVal Value As String)
                _countryid = Value
            End Set
        End Property

        Public Property countryname() As String
            Get
                Return _countryname
            End Get
            Set(ByVal Value As String)
                _countryname = Value
            End Set
        End Property
        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks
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
        Public Property BranchId() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'BranchId
        Public Property BillToCustomerId() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property 'BillToCustomerId

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetCustomerForBillToCustAndBranch() As DataSet
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@billtocustomerid", BillToCustomerId)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetCustomerForBillToCustAndBranch", sqlParams)
        End Function
        Public Function GetCustomerForMasterRun() As DataSet
            Dim Query As String = "Select customerid,customername from v_Atm_BranchCustomer " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetCustomerForBillingCust() As DataSet
            Dim Query As String = "Select customerid,customername from v_Atm_BranchCustomer " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetCustomer() As CustomerCollection
            Dim SqlQuery As String = "Select customerid,customercode,customername,customeraddress,cityid,pincode,telephone,fax,email,statusid,cityname,statusname,stateid,statename,zoneid,zonename,countryid,countryname,remarks from V_Customer " & WhereClause & OrderBy
            Return FillCustomer(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetCustomer(ByVal isPopulated As Boolean) As CustomerCollection
            Dim SqlQuery As String = "Select customerid,customercode,customername,customeraddress,cityid,pincode,telephone,fax,email,statusid,cityname,statusname,stateid,statename,zoneid,zonename,countryid,countryname,remarks from V_Customer " & WhereClause & OrderBy
            Return FillCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillCustomer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As CustomerCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CustomerCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New customer(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New customer(DataReader("customerid"), DataReader("customercode"), DataReader("customername"), DataReader("customeraddress"), DataReader("cityid"), DataReader("pincode"), DataReader("telephone"), DataReader("fax"), DataReader("email"), DataReader("statusid"), DataReader("cityname"), DataReader("statusname"), DataReader("stateid"), DataReader("statename"), DataReader("zoneid"), DataReader("zonename"), DataReader("countryid"), DataReader("countryname"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function


        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@customercode", customercode)
            sqlParams(1) = New SqlParameter("@customername", customername)
            sqlParams(2) = New SqlParameter("@customeraddress", customeraddress)
            sqlParams(3) = New SqlParameter("@cityid", cityid)
            sqlParams(4) = New SqlParameter("@pincode", pincode)
            sqlParams(5) = New SqlParameter("@telephone", telephone)
            sqlParams(6) = New SqlParameter("@fax", fax)
            sqlParams(7) = New SqlParameter("@email", email)
            sqlParams(8) = New SqlParameter("@statusid", statusid)
            ' sqlParams(9) = New SqlParameter("@networkid", networkid)
            sqlParams(9) = New SqlParameter("@remarks", Remarks)
            sqlParams(10) = New SqlParameter("@addedby", AddedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Insertcustomer", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@customerid", customerid)
            sqlParams(1) = New SqlParameter("@customercode", customercode)
            sqlParams(2) = New SqlParameter("@customername", customername)
            sqlParams(3) = New SqlParameter("@customeraddress", customeraddress)
            sqlParams(4) = New SqlParameter("@cityid", cityid)
            sqlParams(5) = New SqlParameter("@pincode", pincode)
            sqlParams(6) = New SqlParameter("@telephone", telephone)
            sqlParams(7) = New SqlParameter("@fax", fax)
            sqlParams(8) = New SqlParameter("@email", email)
            sqlParams(9) = New SqlParameter("@statusid", statusid)
            'sqlParams(10) = New SqlParameter("@networkid", networkid)
            sqlParams(10) = New SqlParameter("@remarks", Remarks)
            sqlParams(11) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Updatecustomer", sqlParams)
            RetValue = sqlParams(12).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@customerID", customerid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Deletecustomer", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function GetMergeCustomerDetail() As DataSet


            Dim SqlQuery As String = " Select  customername ,customerid  from v_Atm_BranchCustomer " & WhereClause & " order by customername"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function

        Public Function GetMergeBillToCustomerDetail() As DataSet

            Dim SqlQuery As String = "select billtocustomerid ,billtocustomer from V_ATM_BillingCust order by billtocustomer "
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function


    End Class
End Namespace