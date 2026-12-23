Imports Microsoft.VisualBasic
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class brbilltocust
        Inherits System.ComponentModel.Component
        Private _btcdtlid As Integer
        Private _statusid As Integer
        Private _billtocustomerid As Integer
        Private _servicecustomerid As Integer
        Private _servicecustomerids As String
        Private _BillToCustomer As String
        Private _customercode As String
        Private _ServiceCustomer As String
        Private _customerid As Integer
        Private _customername As String
        Private _branchid As String
        Private _flag As Int16
        Private _addedby As Integer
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

        Public Sub New(ByVal customerid As Integer, ByVal customername As String, ByVal billtocustomerid As Integer, ByVal BillToCustomer As String, ByVal customercode As String)
            _customerid = customerid
            _customername = customername
            _billtocustomerid = billtocustomerid
            _BillToCustomer = BillToCustomer
            _customercode = customercode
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
        Public Property flag() As Int16
            Get
                Return _flag
            End Get
            Set(ByVal Value As Int16)
                _flag = Value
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
        Public Property btcdtlid() As Integer
            Get
                Return _btcdtlid
            End Get
            Set(ByVal Value As Integer)
                _btcdtlid = Value
            End Set
        End Property
        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
                _branchid = Value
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
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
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
        Public Property customercode() As String
            Get
                Return _customercode
            End Get
            Set(ByVal Value As String)
                _customercode = Value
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

        Public Property servicecustomerid() As Integer
            Get
                Return _servicecustomerid
            End Get
            Set(ByVal Value As Integer)
                _servicecustomerid = Value
            End Set
        End Property
        Public Property servicecustomerids() As String
            Get
                Return _servicecustomerids
            End Get
            Set(ByVal Value As String)
                _servicecustomerids = Value
            End Set
        End Property


        Public Property BillToCustomer() As String
            Get
                Return _BillToCustomer
            End Get
            Set(ByVal Value As String)
                _BillToCustomer = Value
            End Set
        End Property

        Public Property ServiceCustomer() As String
            Get
                Return _ServiceCustomer
            End Get
            Set(ByVal Value As String)
                _ServiceCustomer = Value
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
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetBillToCustomerDt(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid,ServiceCustomer as customername,branchid from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_CustomerDetail(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetBillToCustomerDetail(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select btcdtlid,billtocustomerid,servicecustomerid,BillToCustomer,ServiceCustomer from V_BillToCustomerDetail " & WhereClause & OrderBy
            Return FillV_BillToCustomerDetail(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetdistBillCust() As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct customerid,customername,customercode,statusid from V_CDPBillingCustomer " & WhereClause & OrderBy
            Return FilldistCustomer(GetDataReader(SqlQuery), False)
        End Function 'Getbranch
        Public Function GetBillToCustomer(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct billtocustomerid,billtocustomer from V_CDPBillCustomer " & WhereClause & OrderBy
            Return FillV_BillToCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Getrouteforbranch(ByVal branchid As String, ByVal dt As String) As DataSet
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@rundate", dt)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetCITRoute", sqlParams)
            sqlParams = Nothing
        End Function
        Public Function Getbilltocusbybranch(ByVal branchid As String) As DataSet
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_getbilltocustomer", sqlParams)
            sqlParams = Nothing
        End Function
        Public Function Getcustomerbybranchbill(ByVal branchid As String, ByVal billtocustomerid As String) As DataSet
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@billtocusid", billtocustomerid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_getservicecustomer", sqlParams)
            sqlParams = Nothing
        End Function
        'Public Function bindtobillcustomer1() As DataSet
        '    Dim sqlParams(0) As SqlParameter
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_getbillingcustomer", sqlParams)
        '    sqlParams = Nothing
        'End Function
        Public Function GetBillToCustomerDetailinfo1(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetBillToCustomerDt() As SqlDataReader
            Dim SqlQuery As String = "Select btcdtlid,billtocustomerid,servicecustomerid,BillToCustomer,ServiceCustomer from V_BillToCustomerDetail " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetBillToCustomerDetailinfo(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetBillToCustomerDetailinfo3(ByVal isPopulated As Boolean) As DataSet
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername from V_CDPBillToCustomer " & WhereClause & OrderBy
            'Return FillV_GetBillToCustomerDetailinfo3(GetDataReader(SqlQuery), isPopulated)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function GetBillToCustomerDetailinfobasedonbillcust(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillV_BillToCustDT(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BillToCustDt(Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BillToCustDt(DataReader("servicecustomerid"), DataReader("ServiceCustomer")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FilldistCustomer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BillToCustDt(Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BillToCustDt(DataReader("customerid"), DataReader("customername"), DataReader("customercode"), DataReader("statusid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillV_BillToCustomer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BillToCustDt(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BillToCustDt(DataReader("billtocustomerid"), DataReader("BillToCustomer")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function FillV_CustomerDetail(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BillToCustDt(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BillToCustDt(DataReader("customerid"), DataReader("customername"), DataReader("branchid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillV_BillToCustomerDetail(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BillToCustDt(Nothing, Nothing, Nothing, Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BillToCustDt(DataReader("btcdtlid"), DataReader("billtocustomerid"), DataReader("servicecustomerid"), DataReader("BillToCustomer"), DataReader("ServiceCustomer")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function FillV_GetBillToCustomerDetailinfo(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New brbilltocust(Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New brbilltocust(DataReader("customerid"), DataReader("customername"), DataReader("billtocustomerid"), DataReader("BillToCustomer"), DataReader("customercode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function Save() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@btcdtlid", btcdtlid)
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@customerids", servicecustomerids)
            sqlParams(2) = New SqlParameter("@addedby", addedby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertBillToCustomerDetails", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function Delete() As Integer

            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@id", btcdtlid)
            sqlparams(1) = New SqlParameter("@flag", flag)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBillToCustomerDetail", sqlparams)
            retvalue = sqlparams(2).Value

            sqlparams = Nothing
            Return retvalue
        End Function


        Public Function GetBillToCustomerDetailNew(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetail(GetDataReader(SqlQuery), isPopulated)
        End Function


        Public Function FillV_GetBillToCustomerDetail(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New brbilltocust(Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New brbilltocust(DataReader("customerid"), DataReader("customername"), 0, 0, 0))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetBillToCustomerDetailinfoRBK(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_CDPBillToCustomerRBK " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function


        Function GetCustomerReportAccess(UserID As String) As DataSet 'Added on 04-01-2019 Mrunmay

            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("SP_GetCustomerReportAccess", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@UserID", UserID)            
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds

        End Function

        Function bindbillcustfromCustomerAccess(branch As String, UserID As String) As DataSet 'Added on 04-01-2019 Mrunmay

            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("SP_bindbillcustfromCustomerAccess", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@UserID", UserID)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds

        End Function

        Function bindCustfromCustomerAccess(billcust As String, UserID As String) As DataSet 'Added on 04-01-2019 Mrunmay

            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("SP_bindCustfromCustomerAccess", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@billcustID", billcust)
            cmd.Parameters.AddWithValue("@UserID", UserID)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds

        End Function

        Function bindCustRBKfromCustomerAccess(billcustID As String, RouteType As String, UserID As String) As DataSet ' Added on 07-01-2019 Mrunmay

            Dim ds As New DataSet()
            Dim cmd As SqlCommand = New SqlCommand("SP_bindCustRBKfromCustomerAccess", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@billcustID", billcustID)
            cmd.Parameters.AddWithValue("@RouteType", RouteType)
            cmd.Parameters.AddWithValue("@UserID", UserID)
            Dim adr As New SqlDataAdapter(cmd)
            adr.Fill(ds)
            Return ds

        End Function

    End Class

End Namespace

