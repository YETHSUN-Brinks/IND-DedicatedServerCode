Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BranchHoliday
        Inherits System.ComponentModel.Component
        Private _branchholidayid As String
        Private _branchid As String
        Private _branchname As String
        Private _holidayid As String
        Private _holiday As String
        Private _hdate As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _cnt As Integer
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
        Public Sub New(ByVal branchholidayid As Integer, ByVal branchid As String, ByVal branchname As String, ByVal holidayid As String, ByVal holiday As String, ByVal hdate As String, ByVal remarks As String)
            _branchholidayid = branchholidayid
            _branchid = branchid
            _branchname = branchname
            _holidayid = holidayid
            _holiday = holiday
            _hdate = hdate
            _remarks = remarks
        End Sub
        Public Sub New(ByVal branchid As String, ByVal branchname As String, ByVal cnt As Integer)
            _branchid = branchid
            _branchname = branchname
            _cnt = cnt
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
        Public Property cnt() As Integer
            Get
                Return _cnt
            End Get
            Set(ByVal Value As Integer)
                _cnt = Value
            End Set
        End Property
        Public Property branchholidayid() As String
            Get
                Return _branchholidayid
            End Get
            Set(ByVal Value As String)
                _branchholidayid = Value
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
        Public Property holidayid() As String
            Get
                Return _holidayid
            End Get
            Set(ByVal Value As String)
                _holidayid = Value
            End Set
        End Property
        Public Property holiday() As String
            Get
                Return _holiday
            End Get
            Set(ByVal Value As String)
                _holiday = Value
            End Set
        End Property
        Public Property hdate() As String
            Get
                Return _hdate
            End Get
            Set(ByVal Value As String)
                _hdate = Value
            End Set
        End Property
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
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
        Public Function GetHoliday() As BranchHolidayColloection
            Dim Query As String = "Select branchholidayid,branchid,branchname,holidayid,holiday,hdate,remarks from V_BranchHoliday " & WhereClause & OrderBy
            Return FillBranchHoliday(GetDataReader(Query), False)
        End Function
        Public Function GetHolidayDist() As BranchHolidayColloection
            Dim Query As String = "select branchid,branchname,count(1) cnt from v_branchholiday " & WhereClause & " group by branchid,branchname " & OrderBy
            Return FillBranchHolidayD(GetDataReader(Query), False)
        End Function
        Public Function GetHoliday(ByVal isPopulated As Boolean) As BranchHolidayColloection
            Dim Query As String = "Select branchholidayid,branchid,branchname,holidayid,holiday,hdate,remarks from V_BranchHoliday " & WhereClause & OrderBy
            Return FillBranchHoliday(GetDataReader(Query), isPopulated)
        End Function
        Public Function FillBranchHoliday(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchHolidayColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchHolidayColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BranchHoliday(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchHoliday(DataReader("branchholidayid"), DataReader("branchid"), DataReader("branchname"), DataReader("holidayid"), DataReader("holiday"), DataReader("hdate"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FillBranchHolidayD(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchHolidayColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchHolidayColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BranchHoliday(Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchHoliday(DataReader("branchid"), DataReader("branchname"), DataReader("cnt")))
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
        End Function 'GetDataReader
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@holidayid", holidayid)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertBranchHoliday", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer

            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateEmployeeType", sqlparams)
            retvalue = sqlparams(4).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@branchholidayid", branchholidayid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBranchHoliday", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue

        End Function

        Public Function Saverenewal() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@holidayid", holidayid)
            sqlParams(2) = New SqlParameter("@holiday", holiday)
            sqlParams(3) = New SqlParameter("@hdate", hdate)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RenewalHoliday", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Updateholidaymaster() As Integer



            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@holidayid", holidayid)
            sqlParams(1) = New SqlParameter("@holiday", holiday)
            sqlParams(2) = New SqlParameter("@hdate", hdate)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            'sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RenewalHolidayMaster", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function

    End Class
End Namespace