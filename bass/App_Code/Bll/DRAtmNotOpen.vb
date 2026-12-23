Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class DRAtmNotOpen
        Inherits System.ComponentModel.Component
        Private _locknotopenid As String
        Private _atmid As String
        Private _atmnumber As String
        Private _routeid As String
        Private _routeno As String
        Private _fromdate As String
        Private _todate As String
        Private _branchid As String
        Private _branchname As String
        Private _remarks As String
        Private _customerid As String
        Private _customername As String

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
        Public Sub New(ByVal locknotopenid As String, ByVal atmid As String, ByVal atmnumber As String, ByVal routeid As String, ByVal routeno As String, ByVal fromdate As String, ByVal todate As String, ByVal branchid As String, ByVal branchname As String, ByVal remarks As String, ByVal customerid As String, ByVal customername As String)
            _locknotopenid = locknotopenid
            _atmid = atmid
            _atmnumber = atmnumber
            _routeid = routeid
            _routeno = routeno
            _fromdate = fromdate
            _todate = todate
            _branchid = branchid
            _branchname = branchname
            _remarks = remarks
            _customerid = customerid
            _customername = customername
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


        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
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
        Public Property locknotopenid() As String
            Get
                Return _locknotopenid
            End Get
            Set(ByVal Value As String)
                _locknotopenid = Value
            End Set
        End Property

        Public Property atmid() As String
            Get
                Return _atmid
            End Get
            Set(ByVal Value As String)
                _atmid = Value
            End Set
        End Property

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
            End Set
        End Property

        Public Property routeid() As String
            Get
                Return _routeid
            End Get
            Set(ByVal Value As String)
                _routeid = Value
            End Set
        End Property

        Public Property routeno() As String
            Get
                Return _routeno
            End Get
            Set(ByVal Value As String)
                _routeno = Value
            End Set
        End Property

        Public Property fromdate() As String
            Get
                Return _fromdate
            End Get
            Set(ByVal Value As String)
                _fromdate = Value
            End Set
        End Property

        Public Property todate() As String
            Get
                Return _todate
            End Get
            Set(ByVal Value As String)
                _todate = Value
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
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetDRAtmLockNotOpen(ByVal isPopulated As Boolean) As DRAtmLockNotOpenColloection
            Dim SqlQuery As String = " Select locknotopenid,atmid,atmnumber,routeid,routeno,fromdate,todate,branchid,branchname,remarks,customerid,customername from V_DRAtmLockNotOpen " & WhereClause & OrderBy
            Return FillDRAtmLockNotOpen(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillDRAtmLockNotOpen(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DRAtmLockNotOpenColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DRAtmLockNotOpenColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DRAtmNotOpen(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DRAtmNotOpen(DataReader("locknotopenid"), DataReader("atmid"), DataReader("atmnumber"), DataReader("routeid"), DataReader("routeno"), DataReader("fromdate"), DataReader("todate"), DataReader("branchid"), DataReader("branchname"), DataReader("remarks"), DataReader("customerid"), DataReader("customername")))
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

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@ATMID", atmid)
            sqlParams(1) = New SqlParameter("@FROMDATE", fromdate)
            sqlParams(2) = New SqlParameter("@TODATE", todate)
            sqlParams(3) = New SqlParameter("@REMARKS", remarks)
            sqlParams(4) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDRAtmLockNotOpen", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function Edit() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@LOCKNOTOPENID", locknotopenid)
            sqlParams(1) = New SqlParameter("@ATMID", atmid)
            sqlParams(2) = New SqlParameter("@FROMDATE", fromdate)
            sqlParams(3) = New SqlParameter("@TODATE", todate)
            sqlParams(4) = New SqlParameter("@REMARKS", remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDRAtmLockNotOpen", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@LOCKNOTOPENID", locknotopenid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteDRAtmLockNotOpen", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace