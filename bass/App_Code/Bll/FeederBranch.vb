Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class FeederBranch
        Inherits System.ComponentModel.Component


#Region "Properties "

        Private _remarks As String
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property
        Private _sponserbank As String
        Public Property SponserBank() As String
            Get
                Return _sponserbank
            End Get
            Set(ByVal Value As String)
                _sponserbank = Value
            End Set
        End Property
        Private _addedby As Integer
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property

        Private _modifiedby As Integer
        Public Property modifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property

        Private _query As String
        Public Property Query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
            End Set
        End Property 'Query

        Private _orderby As String
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'OrderBy

        Private _where As String
        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property 'WhereClause

        Private _FeederBranchId As Integer
        Public Property FeederBranchId() As Integer
            Get
                Return _FeederBranchId
            End Get
            Set(ByVal Value As Integer)
                _FeederBranchId = Value
            End Set
        End Property

        Private _branchid As Integer
        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property

        Private _billtocustomerid As Integer
        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property
        Private _customerid As Integer
        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property
        Private _FeederBranchName As String
        Public Property FeederBranchName() As String
            Get
                Return _FeederBranchName
            End Get
            Set(ByVal Value As String)
                _FeederBranchName = Value
            End Set
        End Property 'WhereClause
        Private _branchName As String
        Public Property branchName() As String
            Get
                Return _branchName
            End Get
            Set(ByVal Value As String)
                _branchName = Value
            End Set
        End Property 'WhereClause
        Private _Customername As String
        Public Property Customername() As String
            Get
                Return _Customername
            End Get
            Set(ByVal Value As String)
                _Customername = Value
            End Set
        End Property 'WhereClause
        Private _Billtocustomer As String
        Public Property Billtocustomer() As String
            Get
                Return _Billtocustomer
            End Get
            Set(ByVal Value As String)
                _Billtocustomer = Value
            End Set
        End Property 'WhereClause

        Private _account_number As String
        Public Property account_number() As String
            Get
                Return _account_number
            End Get
            Set(ByVal value As String)
                _account_number = value
            End Set
        End Property
        Private _feederbranchcode As String
        Public Property FeederBranchCode() As String
            Get
                Return _feederbranchcode
            End Get
            Set(ByVal value As String)
                _feederbranchcode = value
            End Set
        End Property

#End Region

#Region "Constructor"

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

        Public Sub New(ByVal FeederBranchId As Integer, ByVal FeederBranchName As String, ByVal Customername As String, ByVal Billtocustomer As String, ByVal branchId As Integer, ByVal branchname As String, ByVal billtocustomerid As Integer, ByVal customerid As Integer, ByVal accno As String, ByVal feederbranchcode As String, ByVal sponserbank As String)
            _FeederBranchId = FeederBranchId
            _FeederBranchName = FeederBranchName
            _Customername = Customername
            _Billtocustomer = Billtocustomer
            _branchid = branchId
            _branchName = branchname
            _billtocustomerid = billtocustomerid
            _customerid = customerid
            _account_number = accno
            _feederbranchcode = feederbranchcode
            _sponserbank = sponserbank
        End Sub

        Public Sub New(ByVal billtocustomerid As Integer, ByVal customerid As Integer, ByVal branchId As Integer)
            _billtocustomerid = billtocustomerid
            _customerid = customerid
            _branchid = branchId

        End Sub

        Public Sub New(ByVal modifiedBy As Integer)
            _modifiedby = modifiedBy
        End Sub

        Public Sub New(ByVal FeederBranchId As Integer, ByVal feederbranchname As String)
            _FeederBranchId = FeederBranchId
            _FeederBranchName = feederbranchname
        End Sub

#End Region
#Region "Bind Feeder Branch"
        Public Function GetFeederBranch(ByVal isPopulated As Boolean) As FeederBranchCollection
            Dim SqlQuery As String = "select FeederBranchId, FeederBranchName,account_number  from V_FeederBranch  " & WhereClause & " " & OrderBy
            Return Fill_FeederBranch(GetDataReader(SqlQuery), isPopulated)
        End Function
        ''added by abhishek pandey
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetFeeder(ByVal isPopulated As Boolean) As FeederBranchCollection
            Dim SqlQuery As String = "select FeederBranchId,FeederBranchName ,customername,billtocustomer,branchid,branchname,billtocustomerid,customerid,account_number,feederbranchcode,sponserbank from V_FeederBranch  " & WhereClause & " " & OrderBy
            Return Fill_GetFeeder(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetFeeder() As FeederBranchCollection
            Dim SqlQuery As String = "select FeederBranchId,branchid,billtocustomerid,customerid,FeederBranchName ,branchname,customername,billtocustomer,account_number,feederbranchcode,sponserbank from V_FeederBranch  " & WhereClause
            Return Fill_GetFeeder(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetBollToCustomer(ByVal isPopulated As Boolean) As FeederBranchCollection
            Dim SqlQuery As String = "select FeederBranchId,billtocustomerid from T_FeederBranch   " & WhereClause
            Return Fill_GetBillToCustomerId(GetDataReader(SqlQuery), isPopulated)
        End Function


        Public Function Fill_FeederBranch(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As FeederBranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.FeederBranchCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New FeederBranch(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New FeederBranch(DataReader("FeederBranchId"), DataReader("FeederBranchName")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Fill_GetFeeder(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As FeederBranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.FeederBranchCollection
            Dim fNextResult As Boolean = True
            'If isPopulated Then itmList.Add(New FeederBranch(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New FeederBranch(DataReader("FeederBranchId"), DataReader("FeederBranchName"), DataReader("Customername"), DataReader("Billtocustomer"), DataReader("branchid"), DataReader("branchName"), DataReader("billtocustomerid"), DataReader("customerid"), DataReader("account_number"), DataReader("feederbranchcode"), DataReader("sponserbank")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Fill_GetBillToCustomerId(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As FeederBranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.FeederBranchCollection
            Dim fNextResult As Boolean = True
            'If isPopulated Then itmList.Add(New FeederBranch(Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New FeederBranch(DataReader("FeederBranchId"), DataReader("billtocustomerid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function



        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer
            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@FeederBranchName", FeederBranchName)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@branchid", branchid)
            sqlParams(3) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(4) = New SqlParameter("@account_number", account_number)
            sqlParams(5) = New SqlParameter("@remarks", remarks)
            sqlParams(6) = New SqlParameter("@addedby", AddedBy)
            sqlParams(7) = New SqlParameter("@feederbranchcode", FeederBranchCode)
            sqlParams(8) = New SqlParameter("@sponserbank", SponserBank)
            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertFeederBranch", sqlParams)
            RetValue = sqlParams(9).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@FeederBranchName", FeederBranchName)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@branchid", BranchId)
            sqlParams(3) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(4) = New SqlParameter("@account_number", account_number)
            sqlParams(5) = New SqlParameter("@remarks", remarks)
            sqlParams(6) = New SqlParameter("@modifiedby", modifiedBy)
            sqlParams(7) = New SqlParameter("@FeederBranchId", FeederBranchId)
            sqlParams(8) = New SqlParameter("@FeederBranchCode", FeederBranchCode)
            sqlParams(9) = New SqlParameter("@sponserbank", SponserBank)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateFeederBranch", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@FeederBranchId", FeederBranchId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteFeederBranch", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function



#End Region
    End Class

End Namespace

