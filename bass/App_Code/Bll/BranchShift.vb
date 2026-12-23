Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BranchShift
        Inherits System.ComponentModel.Component

        Private _branchshiftid As String
        Private _branchid As Integer
        Private _branchname As String
        Private _shiftid As Integer
        Private _shiftno As String
        Private _shiftname As String
        Private _starttime As String
        Private _endtime As String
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
        Public Sub New(ByVal branchshiftid As String, ByVal branchid As Integer, ByVal branchname As String, ByVal shiftid As Integer, ByVal shiftno As String, ByVal shiftname As String, ByVal starttime As String, ByVal endtime As String)
            _branchshiftid = branchshiftid
            _branchid = branchid
            _branchname = branchname
            _shiftid = shiftid
            _shiftno = shiftno
            _shiftname = shiftname
            _starttime = starttime
            _endtime = endtime
        End Sub
        Public Sub New(ByVal branchid As String, ByVal branchname As String)
            _branchid = branchid
            _branchname = branchname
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


        Public Property branchshiftid() As String
            Get
                Return _branchshiftid
            End Get
            Set(ByVal Value As String)
                _branchshiftid = Value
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

        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property shiftid() As Integer
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As Integer)
                _shiftid = Value
            End Set
        End Property

        Public Property shiftno() As String
            Get
                Return _shiftno
            End Get
            Set(ByVal Value As String)
                _shiftno = Value
            End Set
        End Property

        Public Property shiftname() As String
            Get
                Return _shiftname
            End Get
            Set(ByVal Value As String)
                _shiftname = Value
            End Set
        End Property

        Public Property starttime() As String
            Get
                Return _starttime
            End Get
            Set(ByVal Value As String)
                _starttime = Value
            End Set
        End Property

        Public Property endtime() As String
            Get
                Return _endtime
            End Get
            Set(ByVal Value As String)
                _endtime = Value
            End Set
        End Property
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
        Public Function GetBranchShiftDist() As BranchShiftColloection

            Query = "select distinct branchid,branchname from v_branchshift " & WhereClause & OrderBy
            Return FillBranchShiftDist(GetDataReader(Query), False)
        End Function 'Getbranch
        Public Function GetBranchShift() As BranchShiftColloection

            Query = "Select branchshiftid,branchid,branchname,shiftid,shiftno,shiftname,starttime,endtime from V_BranchShift " & WhereClause & OrderBy
            Return FillBranchShift(GetDataReader(Query), False)
        End Function 'Getbranch
        Public Function GetBranchShift(ByVal isPopulated As Boolean) As BranchShiftColloection
            Dim SqlQuery As String = "Select branchshiftid,branchid,branchname,shiftid,shiftno,shiftname,starttime,endtime from V_BranchShift " & WhereClause & OrderBy
            Return FillBranchShift(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function FillBranchShift(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchShiftColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchShiftColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BranchShift(Nothing, Nothing, Nothing, Nothing, 0, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchshift(DataReader("branchshiftid"), DataReader("branchid"), DataReader("branchname"), DataReader("shiftid"), DataReader("shiftno"), DataReader("shiftname"), DataReader("starttime"), DataReader("endtime")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Private Function FillBranchShiftDist(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchShiftColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchShiftColloection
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

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(1) = New SqlParameter("@SHIFTID", shiftid)
            sqlParams(2) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertBranchShift", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@BRANCHSHIFTID", branchshiftid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBranchShift", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
