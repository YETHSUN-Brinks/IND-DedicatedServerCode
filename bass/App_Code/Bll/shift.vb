Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Shift
        Inherits System.ComponentModel.Component
        Private _shiftid As Integer
        Private _shiftname As String
        Private _shiftno As Integer
        Private _starttime As String
        Private _endtime As String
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
        Public Sub New(ByVal shiftId As Integer, ByVal shiftname As String, ByVal shiftno As Integer, ByVal starttime As String, ByVal endtime As String, ByVal remarks As String)
            _shiftid = shiftId
            _shiftname = shiftname
            _shiftno = shiftno
            _starttime = starttime
            _endtime = endtime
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

        Public Property shiftId() As Integer
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As Integer)
                _shiftid = Value
            End Set
        End Property 'cityId
        Public Property shiftno() As Integer
            Get
                Return _shiftno
            End Get
            Set(ByVal Value As Integer)
                _shiftno = Value
            End Set
        End Property 'cityId
        Public Property Shiftname() As String
            Get
                Return _shiftname
            End Get
            Set(ByVal Value As String)
                _shiftname = Value
            End Set
        End Property 'shiftname

        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks

        Public Property Endtime() As String
            Get
                Return _endtime
            End Get
            Set(ByVal Value As String)
                _endtime = Value
            End Set
        End Property 'end time
        Public Property Starttime() As String
            Get
                Return _starttime
            End Get
            Set(ByVal Value As String)
                _starttime = Value
            End Set
        End Property 'start time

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

        Public Function Getshift() As shiftCollection
            Dim Query As String = " SELECT shiftid,shiftname,shiftno,starttime,endtime,remarks FROM v_shift " & WhereClause & OrderBy
            Return Fillshiftlist(GetDataReader(Query), False)
        End Function

        Public Function Getshift(ByVal isPopulated As Boolean) As shiftCollection
            Dim Query As String = "SELECT shiftid,shiftname,shiftno,starttime,endtime,remarks FROM v_shift " & WhereClause & OrderBy
            Return Fillshiftlist(GetDataReader(Query), isPopulated)
        End Function

        Private Function Fillshiftlist(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As shiftCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.shiftCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New shift(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New shift(DataReader("shiftid"), DataReader("shiftname"), DataReader("Shiftno"), DataReader("starttime"), DataReader("endtime"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillcitylist
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@shiftno", shiftno)
            sqlParams(1) = New SqlParameter("@shiftname", Shiftname)
            sqlParams(2) = New SqlParameter("@starttime", Starttime)
            sqlParams(3) = New SqlParameter("@endtime", Endtime)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@addedby", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertShift", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(7) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@shiftid", shiftId)
            sqlparams(1) = New SqlParameter("@shiftno", shiftno)
            sqlparams(2) = New SqlParameter("@shiftname", Shiftname)
            sqlparams(3) = New SqlParameter("@starttime", Starttime)
            sqlparams(4) = New SqlParameter("@endtime", Endtime)
            sqlparams(5) = New SqlParameter("@remarks", Remarks)
            sqlparams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateShift", sqlparams)
            retvalue = sqlparams(7).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@shiftid", shiftId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteShift", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class

End Namespace