Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class EmployeePin
        Inherits System.ComponentModel.Component
        Private _pinid As Integer
        Private _employeeid As String
        Private _fname As String
        Private _branchid As String
        Private _branchname As String
        Private _mhpin As Integer
        Private _sngpin As Integer
        Private _manualpin As Integer
        Private _keypad As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _lockid As Integer
        Private _pin1 As Integer
        Private _pin2 As Integer
        Private _pin3 As Integer
        Private _pin4 As Integer
        Private _pin5 As Integer
        Private _locktypename As String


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
        Public Sub New(ByVal pinid As Integer, ByVal employeeid As Integer, ByVal branchid As Integer, ByVal branchname As String, ByVal keypad As Integer, ByVal remarks As String, ByVal fname As String, ByVal lockid As Integer, ByVal Pin1 As Integer, ByVal Pin2 As Integer, ByVal Pin3 As Integer, ByVal Pin4 As Integer, ByVal locktypename As String, ByVal Pin5 As Integer)
            _pinid = pinid
            _employeeid = employeeid
            _branchid = branchid
            _branchname = branchname
            _keypad = keypad
            _remarks = remarks
            _fname = fname
            _lockid = lockid
            _pin1 = Pin1
            _pin2 = Pin2
            _pin3 = Pin3
            _pin4 = Pin4
            _locktypename = locktypename
            _pin5 = Pin5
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
        Public Property LockId() As Integer
            Get
                Return _lockid
            End Get
            Set(ByVal Value As Integer)
                _lockid = Value
            End Set
        End Property
        Public Property Pin1() As Integer
            Get
                Return _pin1
            End Get
            Set(ByVal Value As Integer)
                _pin1 = Value
            End Set
        End Property
        Public Property Pin2() As Integer
            Get
                Return _pin2
            End Get
            Set(ByVal Value As Integer)
                _pin2 = Value
            End Set
        End Property
        Public Property Pin3() As Integer
            Get
                Return _pin3
            End Get
            Set(ByVal Value As Integer)
                _pin3 = Value
            End Set
        End Property
        Public Property Pin4() As Integer
            Get
                Return _pin4
            End Get
            Set(ByVal Value As Integer)
                _pin4 = Value
            End Set
        End Property
        Public Property Pin5() As Integer
            Get
                Return _pin5
            End Get
            Set(ByVal Value As Integer)
                _pin5 = Value
            End Set
        End Property
        Public Property pinid() As Integer
            Get
                Return _pinid
            End Get
            Set(ByVal Value As Integer)
                _pinid = Value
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
        Public Property fname() As String
            Get
                Return _fname
            End Get
            Set(ByVal Value As String)
                _fname = Value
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
        Public Property LockTypeName() As String
            Get
                Return _locktypename
            End Get
            Set(ByVal Value As String)
                _locktypename = Value
            End Set
        End Property
        Public Property mhpin() As Integer
            Get
                Return _mhpin
            End Get
            Set(ByVal Value As Integer)
                _mhpin = Value
            End Set
        End Property
        Public Property sngpin() As Integer
            Get
                Return _sngpin
            End Get
            Set(ByVal Value As Integer)
                _sngpin = Value
            End Set
        End Property
        Public Property manualpin() As Integer
            Get
                Return _manualpin
            End Get
            Set(ByVal Value As Integer)
                _manualpin = Value
            End Set
        End Property
        Public Property Keypad() As Integer
            Get
                Return _keypad
            End Get
            Set(ByVal Value As Integer)
                _keypad = Value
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
        Public Function GetEmployeePin(ByVal isPopulated As Boolean) As EmployeePinCollection
            Dim SqlQuery As String = "Select pinid,employeeid,branchid,branchname,keypad,remarks,fname,locktypeid,pin1,pin2,pin3,pin4,pin5,locktypename from v_EmployeePin " & WhereClause & OrderBy
            Return Fillemployeepin(GetDataReader(SqlQuery), isPopulated)
        End Function


        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function Fillemployeepin(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As EmployeePinCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.EmployeePinCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New EmployeePin(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New EmployeePin(DataReader("pinid"), DataReader("employeeid"), DataReader("branchid"), DataReader("branchname"), DataReader("keypad"), DataReader("remarks"), DataReader("fname"), DataReader("locktypeid"), DataReader("pin1"), DataReader("pin2"), DataReader("pin3"), DataReader("pin4"), DataReader("locktypename"), DataReader("pin5")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Save() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@lockid", LockId)
            sqlParams(2) = New SqlParameter("@pin1", Pin1)
            sqlParams(3) = New SqlParameter("@pin2", Pin2)
            sqlParams(4) = New SqlParameter("@pin3", Pin3)
            sqlParams(5) = New SqlParameter("@pin4", Pin4)
            sqlParams(6) = New SqlParameter("@keypad", Keypad)
            sqlParams(7) = New SqlParameter("@remarks", remarks)
            sqlParams(8) = New SqlParameter("@addedby", AddedBy)
            sqlParams(9) = New SqlParameter("@pin5", Pin5)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertEmployeePin", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(11) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@pinid", pinid)
            sqlparams(1) = New SqlParameter("@employeeid", employeeid)
            sqlparams(2) = New SqlParameter("@locktypeid", LockId)
            sqlparams(3) = New SqlParameter("@pin1", Pin1)
            sqlparams(4) = New SqlParameter("@pin2", Pin2)
            sqlparams(5) = New SqlParameter("@pin3", Pin3)
            sqlparams(6) = New SqlParameter("@pin4", Pin4)
            sqlparams(7) = New SqlParameter("@keypad", Keypad)
            sqlparams(8) = New SqlParameter("@remarks", remarks)
            sqlparams(9) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(10) = New SqlParameter("@pin5", Pin5)
            sqlparams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateEmployeePin", sqlparams)
            retvalue = sqlparams(11).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save
        Public Function EditPin() As Integer

            Dim sqlparams(7) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@employeeid", employeeid)
            sqlparams(1) = New SqlParameter("@mhPin", mhpin)
            sqlparams(2) = New SqlParameter("@sngPin", sngpin)
            sqlparams(3) = New SqlParameter("@manualPin", manualpin)
            sqlparams(4) = New SqlParameter("@keypad", Keypad)
            sqlparams(5) = New SqlParameter("@remarks", remarks)
            sqlparams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateEmployeePin1", sqlparams)
            retvalue = sqlparams(7).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@pinid", pinid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deleteemployeepin", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace
