Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BiilToCust
        Inherits System.ComponentModel.Component
        Private _billtocustomerid As Integer
        Private _billtocustomer As String
        Private _employeeid As Integer
        Private _fname As String
        Private _branchid As String
        Private _address As String
        Private _countrycode As String
        Private _countryname As String
        Private _zoneid As Integer
        Private _zonename As String
        Private _stateid As Integer
        Private _statecode As String
        Private _statename As String
        Private _cityid As Integer
        Private _citycode As String
        Private _cityname As String
        Private _pincode As String
        Private _telephone As String
        Private _faxno As String
        Private _fax As String
        Private _mobile As String
        Private _emailid As String
        Private _countryid As Integer
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer

        Private _customerid As Integer
        Private _customername As String
        Private _customercode As String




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
        Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String, ByVal address As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal stateid As Integer, ByVal statecode As String, ByVal statename As String, ByVal countryid As Integer, ByVal countrycode As String, ByVal countryname As String, ByVal zoneid As Integer, ByVal pincode As String, ByVal telephone As String, ByVal mobile As String, ByVal remarks As String, ByVal fax As String)
            _billtocustomerid = billtocustomerid
            _billtocustomer = billtocustomer
            _address = address
            _cityid = cityid
            _citycode = citycode
            _cityname = cityname
            _stateid = stateid
            _statecode = statecode
            _statename = statename
            _countryid = countryid
            _countrycode = countrycode
            _countryname = countryname
            _zoneid = zoneid
            '_zonename = zonename
            _pincode = pincode
            _telephone = telephone
            _mobile = mobile
            '_faxno = faxno
            '_emailid = emailid
            _remarks = remarks
            _fax = fax
        End Sub
        Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String)
            _billtocustomerid = billtocustomerid
            _billtocustomer = billtocustomer
        End Sub
        Public Sub New(ByVal billtocustomerid As Integer)
            _billtocustomerid = billtocustomerid

        End Sub
        Public Sub New(ByVal employeeid As Integer, ByVal fname As String, ByVal branchid As String)
            _employeeid = employeeid
            _fname = fname
            _branchid = branchid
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


        Public Sub New(ByVal customerid As Integer, ByVal customername As String, ByVal billtocustomerid As Integer, ByVal BillToCustomer As String, ByVal customercode As String)
            _customerid = customerid
            _customername = customername
            _billtocustomerid = billtocustomerid
            _billtocustomer = BillToCustomer
            _customercode = customercode
        End Sub

#End Region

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

        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property

        Public Property fname() As String
            Get
                Return _fname
            End Get
            Set(ByVal Value As String)
                _fname = Value
            End Set
        End Property

        Public Property employeeid() As Integer
            Get
                Return _employeeid
            End Get
            Set(ByVal Value As Integer)
                _employeeid = Value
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
        Public Property billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal Value As String)
                _billtocustomer = Value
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
        Public Property address() As String
            Get
                Return _address

            End Get
            Set(ByVal Value As String)
                _address = Value
            End Set
        End Property
        Public Property countryid() As Integer
            Get
                Return _countryid
            End Get
            Set(ByVal Value As Integer)
                _countryid = Value
            End Set
        End Property
        Public Property countrycode() As String
            Get
                Return _countrycode

            End Get
            Set(ByVal Value As String)
                _countrycode = Value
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
        Public Property zoneid() As Integer
            Get
                Return _zoneid

            End Get
            Set(ByVal Value As Integer)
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
        Public Property stateid() As Integer
            Get
                Return _stateid

            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property
        Public Property statecode() As String
            Get
                Return _statecode
            End Get
            Set(ByVal Value As String)
                _statecode = Value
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
        Public Property cityid() As Integer
            Get
                Return _cityid

            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property
        Public Property citycode() As String
            Get
                Return _citycode
            End Get
            Set(ByVal Value As String)
                _citycode = Value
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
        Public Property faxno() As String
            Get
                Return _faxno

            End Get
            Set(ByVal Value As String)
                _faxno = Value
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
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common 'BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function Getnetwork() As BiilToCustomerCollection
            Dim SqlQuery As String = "select billtocustomerid,address,countrycode,countryname,zoneid,zonename,stateid,statename,cityid,cityname,pincode,phone,faxno,emailid,remarks from V_network " & WhereClause & OrderBy
            Return FillCitCustomer(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetCdpBillCustomer(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select  distinct billtocustomerid, billtocustomer  V_CDPBillCustomer " & WhereClause & OrderBy

            Return FillCDPBillCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetBillToCustomerForBranch() As DataSet
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetBillToCustomerForBranch", sqlParams)
        End Function
        Public Function GetCitCustomer(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select billtocustomerid, billtocustomer, citycode, cityname, stateid, statecode, statename, countrycode, countryname, countryid, zoneid, address, cityid, pincode, phone, mobile, fax, remarks from V_BillToCustomer " & WhereClause & OrderBy

            Return FillCitCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetAtmBillToCustomer(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            Dim SqlQuery As String = "select  billtocustomerid, billtocustomer  from V_ATM_BillingCust " & WhereClause & OrderBy

            Return FillCDPBillCustomer2(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetCdpBillCustomer1(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select  distinct  billtocustomerid, billtocustomer from  V_CDPBillCustomer " & WhereClause & OrderBy

            Return FillCDPBillCustomer1(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetATMCustomerCBR(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "select Distinct billtocustomerid,customerid, customername,BillToCustomer, customercode from  v_AtmCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        'Public Function GetCdpBillCustome(ByVal isPopulated As Boolean) As BiilToCustomerCollection
        '    'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
        '    Dim SqlQuery As String = "select  distinct  billtocustomerid, branchid, billtocustomer from  V_CDPBillCustomer " & WhereClause & OrderBy

        '    Return FillCDPBillCustomer1(GetDataReader(SqlQuery), isPopulated)
        'End Function
        Public Function GetBiilToCust() As SqlDataReader
            Dim SqlQuery As String = "select  distinct  billtocustomerid, billtocustomer from  V_CDPBillCustomer " & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetBiilToCustForMasterRun() As SqlDataReader
            Dim SqlQuery As String = "select  distinct  billtocustomerid, billtocustomer from  V_ATM_BillingCust " & OrderBy
            Return GetDataReader(SqlQuery)
        End Function

        Public Function GetBiilToCustNew() As SqlDataReader
            Dim SqlQuery As String = "select  distinct  billtocustomerid from  V_CDPBillCustomer " & WhereClause
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetCdpBillCustomer2(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select  distinct  billtocustomerid, billtocustomer from  V_CDPBillCustomer " & WhereClause & OrderBy

            Return FillCDPBillCustomer2(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function GetEmployee(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select distinct employeeid, fname,branchid from v_employee  " & WhereClause & OrderBy

            Return FillEmployee(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetEmployeerollwise(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select distinct employeeid, fname,branchid,EmployeeRollType from v_employee  " & WhereClause & OrderBy

            Return FillEmployee(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function FillEmployee(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection

            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("employeeid"), DataReader("fname"), DataReader("branchid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork

        Private Function FillCDPBillCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection

            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("billtocustomer")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork

        Private Function FillCitCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("address"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("stateid"), DataReader("statecode"), DataReader("statename"), DataReader("countryid"), DataReader("countrycode"), DataReader("countryname"), DataReader("zoneid"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("remarks"), DataReader("fax")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork
        Private Function FillCDPBillCustomer1(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
            'BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("billtocustomer")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork
        Private Function FillCDPBillCustomer2(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("billtocustomer")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork
        
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(0) = New SqlParameter("@billtocustomer", billtocustomer)
            sqlParams(1) = New SqlParameter("@address", address)
            sqlParams(2) = New SqlParameter("@cityid", cityid)
            sqlParams(3) = New SqlParameter("@pincode", pincode)
            sqlParams(4) = New SqlParameter("@phone", phone)
            sqlParams(5) = New SqlParameter("@mobile", mobile)
            sqlParams(6) = New SqlParameter("@fax", faxno)
            sqlParams(7) = New SqlParameter("@email", emailid)
            sqlParams(8) = New SqlParameter("@remarks", remarks)
            sqlParams(9) = New SqlParameter("@addedby", AddedBy)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertBillToCustomer", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            'sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@billtocustomer", billtocustomer)
            sqlParams(2) = New SqlParameter("@address", address)
            sqlParams(3) = New SqlParameter("@cityid", cityid)
            sqlParams(4) = New SqlParameter("@pincode", pincode)
            sqlParams(5) = New SqlParameter("@phone", phone)
            sqlParams(6) = New SqlParameter("@mobile", mobile)
            sqlParams(7) = New SqlParameter("@fax", faxno)
            sqlParams(8) = New SqlParameter("@email", emailid)
            sqlParams(9) = New SqlParameter("@remarks", remarks)
            sqlParams(10) = New SqlParameter("@modifeidby", ModifiedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateBillToCustomer", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBillToCustomer", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function GetBillToCustomerDetailinfo(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode,branchid from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetServiceCustomerDetailinfo(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetServiceCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetIACBillToCustomer(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            'Dim SqlQuery As String = "Select distinct billtocustomerid, billtocustomer ,customerid,customername,'' customercode  from from V_IACStopMaster " & WhereClause & OrderBy
            'Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
            Dim SqlQuery As String = "select  distinct  billtocustomerid, billtocustomer from  V_IACStopMaster " & WhereClause & OrderBy

            Return FillCDPBillCustomer2(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetIACCustomer(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct customerid AS customerid, customername as customername from V_IACStopMaster " & WhereClause & OrderBy
            Return FillV_GetServiceCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillV_GetServiceCustomerDetailinfo(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("customerid"), DataReader("customername")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetBillToCustomerDetailinfo1(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function FillV_GetBillToCustomerDetailinfo(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("customerid"), DataReader("customername"), DataReader("billtocustomerid"), DataReader("BillToCustomer"), DataReader("customercode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        ''added by abhishek pandey
        Public Function GetBillToCustomer(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_BillToCustomerDetail " & WhereClause & OrderBy
            Return FillV_GetBillToCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function FillV_GetBillToCustomer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("servicecustomerid"), DataReader("customername"), DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("customercode")))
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
