Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Holiday
        Inherits System.ComponentModel.Component
        Private _holidayid As Integer
        Private _holiday As String
        Private _hdate As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _branchid As Integer
        Private _branchname As String
        Private _isdeleted As String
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
        Public Sub New(ByVal holidayid As Integer, ByVal Holiday As String, ByVal hdate As String, ByVal remarks As String, ByVal branchid As Integer, ByVal branchname As String)
            _holidayid = holidayid
            _holiday = Holiday
            _hdate = hdate
            _remarks = remarks
            _branchid = branchid
            _branchname = branchname
        End Sub
        Public Sub New(ByVal holidayid As Integer, ByVal Holiday As String, ByVal hdate As String, ByVal remarks As String, ByVal isdeleted As String)
            _holidayid = holidayid
            _holiday = Holiday
            _hdate = hdate
            _remarks = remarks
            _isdeleted = isdeleted
        End Sub
        Public Sub New(ByVal holidayid As Integer, ByVal Holiday As String, ByVal hdate As String, ByVal remarks As String)
            _holidayid = holidayid
            _holiday = Holiday
            _hdate = hdate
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
        Public Property holidayid() As Integer
            Get
                Return _holidayid
            End Get
            Set(ByVal Value As Integer)
                _holidayid = Value
            End Set
        End Property 'cityId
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
        Public Property holiday() As String
            Get
                Return _holiday
            End Get
            Set(ByVal Value As String)
                _holiday = Value
            End Set
        End Property 'shiftname

        Public Property hdate() As String
            Get
                Return _hdate
            End Get
            Set(ByVal Value As String)
                _hdate = Value
            End Set
        End Property 'Remarks
        Public Property remarks() As String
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
        Public Property isdeleted() As String
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As String)
                _isdeleted = Value
            End Set
        End Property 'WhereClause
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

        Public Function GetHoliday() As HolidayColloection
            Dim Query As String = "SELECT holidayid,holiday,hdate,remarks FROM v_holiday " & WhereClause & OrderBy
            Return FillHoliday(GetDataReader(Query), False)
        End Function

        Public Function GetHoliday(ByVal isPopulated As Boolean) As HolidayColloection
            Dim Query As String = " Select holidayid,holiday,hdate,remarks FROM v_holiday " & WhereClause & OrderBy
            Return FillHoliday(GetDataReader(Query), isPopulated)
        End Function

        Public Function FillHoliday(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As HolidayColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.HolidayColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Holiday(Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Holiday(DataReader("holidayid"), DataReader("holiday"), DataReader("hdate"), DataReader("remarks")))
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
            sqlParams(0) = New SqlParameter("@HOLIDAY", holiday)
            sqlParams(1) = New SqlParameter("@HDATE", hdate)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertHoliday", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@HOLIDAYID", holidayid)
            sqlparams(1) = New SqlParameter("@HOLIDAY", holiday)
            sqlparams(2) = New SqlParameter("@HDATE", hdate)
            sqlparams(3) = New SqlParameter("@remarks", remarks)
            sqlparams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateHoliday", sqlparams)
            retvalue = sqlparams(5).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@holidayid", holidayid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteHoliday", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue

        End Function
        Public Function GetHolidayrenewal(ByVal isPopulated As Boolean) As BranchHolidayColloection
            Dim Query As String = " Select distinct holidayid,holiday,hdate,remarks,branchid,branchname FROM V_BranchHoliday " & WhereClause & OrderBy
            Return FillHolidayrenewal(GetDataReader(Query), isPopulated)
        End Function

        Public Function GetHolidayrenewalduplicateval() As Integer
            Dim Query As String = " select count(1) from T_Holiday inner join T_BranchHoliday on T_Holiday.holidayid=T_BranchHoliday.holidayid  " & WhereClause
            'Dim cnt As Integer
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function


        Public Function GetHolidayrenewalduplicate() As Integer
            Dim Query As String = " select count(1) from T_Holiday   " & WhereClause
            'Dim cnt As Integer
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillHolidayrenewal(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BranchHolidayColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchHolidayColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Holiday(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Holiday(DataReader("holidayid"), DataReader("holiday"), DataReader("hdate"), DataReader("remarks"), DataReader("branchid"), DataReader("branchname")))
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