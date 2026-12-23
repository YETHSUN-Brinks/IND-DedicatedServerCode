Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BranchCustomer
        Inherits System.ComponentModel.Component
       
        Private _branchcustomerid As String
        Private _branchid As String
        Private _billtocustomerid As String
        Private _branchname As String
        Private _customerid As String
        Private _customername As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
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

        Public Sub New(ByVal branchcustomerid As Integer, ByVal branchid As Integer, ByVal billtocustomerid As Integer, ByVal branchname As String, ByVal customerid As Integer, ByVal customername As String, ByVal remarks As String)
            _branchcustomerid = branchcustomerid
            _branchid = branchid
            _billtocustomerid = billtocustomerid
            _branchname = branchname
            _customerid = customerid
            _customername = customername
            _remarks = remarks
        End Sub
        Public Sub New(ByVal branchid As String, ByVal branchname As String)
            _branchid = branchid
            _branchname = branchname
        End Sub
        Public Sub New(ByVal customerid As String, ByVal customername As String, ByVal remarks As String)
            _customerid = customerid
            _customername = customername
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


        Public Property branchcustomerid() As String
            Get
                Return _branchcustomerid
            End Get
            Set(ByVal Value As String)
                _branchcustomerid = Value
            End Set
        End Property

        Public Property billtocustomerid() As String
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As String)
                _billtocustomerid = Value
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

        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property customerid() As String
            Get
                Return _customerid
            End Get
            Set(ByVal Value As String)
                _customerid = Value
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

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetBranchCustomerdist() As BranchCustomerCollection

            Query = "select distinct branchid,branchname from v_branchcustomer " & WhereClause & OrderBy
            Return FillBranchCustomerDist(GetDataReader(Query), False)
        End Function 'Getbranch
        Public Function GetBranchCustomer() As BranchCustomerCollection

            Query = "Select branchcustomerid,branchid,branchname,customerid,customername,remarks from V_BranchCustomer " & WhereClause & OrderBy
            Return FillBranchCustomer(GetDataReader(Query), False)
        End Function
        Public Function GetdistCustomer() As BranchCustomerCollection

            Query = "Select distinct customerid,customername,remarks from V_BranchCustomer " & WhereClause & OrderBy
            Return FilldistCustomer(GetDataReader(Query), False)
        End Function 'Getbranch
        Public Function GetServiceDtl() As SqlDataReader
            Dim sqlquery As String = "select customername,isnull(customerid,'')as customerid from V_BranchCustomer" & WhereClause
            Return (GetDataReader(sqlquery))
        End Function
        Public Function GetBranchCustomer(ByVal isPopulated As Boolean) As BranchCustomerCollection
            Dim SqlQuery As String = "Select branchcustomerid,branchid,billtocustomerid,branchname,customerid,customername,remarks from V_BranchCustomer " & WhereClause & OrderBy
            Return FillBranchCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch

        Public Function GetDistinctBranchCustomer(ByVal isPopulated As Boolean) As BranchCustomerCollection
            Dim SqlQuery As String = "Select distinct branchcustomerid,branchid,0 as billtocustomerid ,branchname,customerid,customername,remarks from V_BranchCustomer " & WhereClause & OrderBy
            Return FillBranchCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch
        Public Function GetDistinctBranchCustomerDCV(ByVal isPopulated As Boolean) As BranchCustomerCollection
            Dim SqlQuery As String = "Select distinct customerid,customername,remarks from V_BranchCustomerDCV order by customername"
            Return FillBranchCustomerDCV(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Private Function FillBranchCustomerDCV(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCustomerCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BranchCustomer(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchCustomer(DataReader("customerid"), DataReader("customername"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch

        Private Function FillBranchCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCustomerCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BranchCustomer(Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchCustomer(DataReader("branchcustomerid"), DataReader("branchid"), DataReader("billtocustomerid"), DataReader("branchname"), DataReader("customerid"), DataReader("customername"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch
        Private Function FillBranchCustomerDist(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCustomerCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BranchCustomer(Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchCustomer(DataReader("branchid"), DataReader("branchname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch
        Private Function FilldistCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCustomerCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BranchCustomer(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchCustomer(DataReader("customerid"), DataReader("customername"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function '

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(1) = New SqlParameter("@CUSTOMERID", customerid)
            sqlParams(2) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(3) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertBranchCustomer", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BRANCHCUSTOMERID", branchcustomerid)
            sqlParams(1) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(2) = New SqlParameter("@BRANCHNAME", branchname)
            sqlParams(3) = New SqlParameter("@CUSTOMERID", customerid)
            sqlParams(4) = New SqlParameter("@customername", customername)
            sqlParams(5) = New SqlParameter("@remarks", Remarks)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateBranchCustomer", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@BRANCHCUSTOMERID", branchcustomerid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletebranchcustomer", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
