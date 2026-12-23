Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Currency
        Inherits System.ComponentModel.Component
        Private _currencyid As Integer
        Private _currency As String
        Private _currencycode As String
        Private _addedby As Integer
        Private _addedon As String
        Private _modifiedby As Integer
        Private _modifiedon As String
        Private _isdeleted As String
        Private _orderby As String
        Private _where As String
       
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
        Public Sub New(ByVal currencyid As Integer, ByVal currency As String, ByVal currencycode As String, ByVal addedby As Integer, ByVal addedon As String, ByVal modifiedby As Integer, ByVal modifiedon As String, ByVal isdeleted As Boolean)
            _currencyid = currencyid
            _currency = currency
            _currencycode = currencycode
            _addedby = addedby
            _addedon = addedon
            _modifiedby = modifiedby
            _modifiedon = modifiedon
            _isdeleted = isdeleted

        End Sub
        'Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String)
        '    _billtocustomerid = billtocustomerid
        '    _billtocustomer = billtocustomer
        'End Sub
        'Public Sub New(ByVal billtocustomerid As Integer, ByVal branchid As Integer, ByVal billtocustomer As String)
        '    _currencyid = currencyid
        '    _branchid = branchid
        '    _billtocustomer = billtocustomer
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

        Public Property currencyid() As Integer
            Get
                Return _currencyid

            End Get
            Set(ByVal Value As Integer)
                _currencyid = Value
            End Set
        End Property
        Public Property currency() As String
            Get
                Return _currency
            End Get
            Set(ByVal Value As String)
                _currency = Value
            End Set
        End Property
        Public Property currencycode() As String
            Get
                Return _currencycode
            End Get
            Set(ByVal Value As String)
                _currencycode = Value
            End Set
        End Property
        Public Property addedon() As String
            Get
                Return _addedon
            End Get
            Set(ByVal Value As String)
                _addedon = Value
            End Set
        End Property
        Public Property addedby() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property
        Public Property modifiedon() As String
            Get
                Return _modifiedon

            End Get
            Set(ByVal Value As String)
                _modifiedon = Value
            End Set
        End Property
        Public Property modifiedby() As Integer
            Get
                Return _modifiedby

            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property
        Public Property isdeleted() As Boolean
            Get
                Return _isdeleted

            End Get
            Set(ByVal Value As Boolean)
                _isdeleted = Value
            End Set
        End Property
     
        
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
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetCurrency() As DataSet
            Dim SqlQuery As String = "select currencyid,currency,currencycode,addedon,addedby,isNull(modifiedon,'') modifiedon,isnull(modifiedby,0) modifiedby ,isdeleted from t_currency " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        'Public Function GetCdpBillCustomer(ByVal isPopulated As Boolean) As BiilToCustomerCollection
        '    'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
        '    Dim SqlQuery As String = "select  distinct billtocustomerid, billtocustomer  V_CDPBillCustomer " & WhereClause & OrderBy

        '    Return FillCDPBillCustomer(GetDataReader(SqlQuery), isPopulated)
        'End Function
        'Public Function GetCitCustomer(ByVal isPopulated As Boolean) As BiilToCustomerCollection
        '    'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
        '    Dim SqlQuery As String = "select billtocustomerid, billtocustomer, citycode, cityname, stateid, statecode, statename, countrycode, countryname, countryid, zoneid, address, cityid, pincode, phone, mobile, fax, remarks from V_BillToCustomer " & WhereClause & OrderBy

        '    Return FillCitCustomer(GetDataReader(SqlQuery), isPopulated)
        'End Function
        'Public Function GetCdpBillCustomer1(ByVal isPopulated As Boolean) As BiilToCustomerCollection
        '    'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
        '    Dim SqlQuery As String = "select  distinct  billtocustomerid, branchid, billtocustomer from  V_CDPBillCustomer " & WhereClause & OrderBy

        '    Return FillCDPBillCustomer1(GetDataReader(SqlQuery), isPopulated)
        'End Function
        'Public Function GetCdpBillCustomer2(ByVal isPopulated As Boolean) As BiilToCustomerCollection
        '    'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
        '    Dim SqlQuery As String = "select  distinct  billtocustomerid, billtocustomer from  V_CDPBillCustomer " & WhereClause & OrderBy

        '    Return FillCDPBillCustomer2(GetDataReader(SqlQuery), isPopulated)
        'End Function
        Private Function GetDataReader(ByVal Query As String) As DataSet
            Dim ds As DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Return ds
        End Function
        'Private Function FillCurrency(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As DataSet
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CurrencyCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New Currency(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New Currency(DataReader("currencyid"), DataReader("currency"), DataReader("currencycode"), DataReader("addedby"), DataReader("addedon"), DataReader("modifiedby"), DataReader("modifiedon"), DataReader("isdeleted")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    'Disposing or dereferincing all the object
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillnetwork

        'Private Function FillCitCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("address"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("stateid"), DataReader("statecode"), DataReader("statename"), DataReader("countryid"), DataReader("countrycode"), DataReader("countryname"), DataReader("zoneid"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("remarks"), DataReader("fax")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    'Disposing or dereferincing all the object
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillnetwork
        'Private Function FillCDPBillCustomer1(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New BiilToCust(Nothing, Nothing, "--Select--"))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("branchid"), DataReader("billtocustomer")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    'Disposing or dereferincing all the object
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillnetwork
        'Private Function FillCDPBillCustomer2(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--"))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("billtocustomer")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    'Disposing or dereferincing all the object
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillnetwork
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        'Public Function Save() As Integer

        '    Dim sqlParams(10) As SqlParameter
        '    Dim RetValue As Integer
        '    ' sqlParams(0) = New SqlParameter("@branchid", branchid)
        '    sqlParams(0) = New SqlParameter("@billtocustomer", billtocustomer)
        '    sqlParams(1) = New SqlParameter("@address", address)
        '    sqlParams(2) = New SqlParameter("@cityid", cityid)
        '    sqlParams(3) = New SqlParameter("@pincode", pincode)
        '    sqlParams(4) = New SqlParameter("@phone", phone)
        '    sqlParams(5) = New SqlParameter("@mobile", mobile)
        '    sqlParams(6) = New SqlParameter("@fax", faxno)
        '    sqlParams(7) = New SqlParameter("@email", emailid)
        '    sqlParams(8) = New SqlParameter("@remarks", remarks)
        '    sqlParams(9) = New SqlParameter("@addedby", AddedBy)
        '    sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertBillToCustomer", sqlParams)
        '    RetValue = sqlParams(10).Value

        '    sqlParams = Nothing
        '    Return RetValue
        'End Function 'Save
        'Public Function Edit() As Integer

        '    Dim sqlParams(11) As SqlParameter
        '    Dim RetValue As Integer
        '    sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
        '    'sqlParams(1) = New SqlParameter("@branchid", branchid)
        '    sqlParams(1) = New SqlParameter("@billtocustomer", billtocustomer)
        '    sqlParams(2) = New SqlParameter("@address", address)
        '    sqlParams(3) = New SqlParameter("@cityid", cityid)
        '    sqlParams(4) = New SqlParameter("@pincode", pincode)
        '    sqlParams(5) = New SqlParameter("@phone", phone)
        '    sqlParams(6) = New SqlParameter("@mobile", mobile)
        '    sqlParams(7) = New SqlParameter("@fax", faxno)
        '    sqlParams(8) = New SqlParameter("@email", emailid)
        '    sqlParams(9) = New SqlParameter("@remarks", remarks)
        '    sqlParams(10) = New SqlParameter("@modifeidby", ModifiedBy)
        '    sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateBillToCustomer", sqlParams)
        '    RetValue = sqlParams(11).Value

        '    sqlParams = Nothing
        '    Return RetValue
        'End Function
        'Public Function Delete() As Integer

        '    Dim sqlparams(1) As SqlParameter
        '    Dim retvalue As Integer
        '    sqlparams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
        '    sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBillToCustomer", sqlparams)
        '    retvalue = sqlparams(1).Value

        '    sqlparams = Nothing
        '    Return retvalue
        'End Function

    End Class
End Namespace