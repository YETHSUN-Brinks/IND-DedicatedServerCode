Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class EmployeePinReset
        Inherits System.ComponentModel.Component
        Private _resetemployeepinid As String
        Private _branchid As String
        Private _employeeid As String
        Private _locktypeid As String
        Private _branchname As String
        Private _oldpin1 As Integer
        Private _oldpin2 As Integer
        Private _oldpin3 As Integer
        Private _oldpin4 As Integer
        Private _remarks As String
        Private _orderby As String
        Private _where As String
        Private _locktypename As String
        Private _addedby As String
        Private _keypad As Integer
        Private _modifiedby As String
        Private _fname As String
        Private _resetpinid As Integer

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
        Public Sub New(ByVal resetemployeepinid As Integer, ByVal branchid As Integer, ByVal employeeid As Integer, ByVal locktypeid As Integer, ByVal oldpin1 As Integer, ByVal oldpin2 As Integer, ByVal oldpin3 As Integer, ByVal oldpin4 As Integer, ByVal remarks As String, ByVal keypad As Integer, ByVal branchname As String, ByVal fname As String, ByVal locktypename As String)
            _resetemployeepinid = resetemployeepinid
            _branchid = branchid
            _employeeid = employeeid
            _locktypeid = locktypeid
            _oldpin1 = oldpin1
            _oldpin2 = oldpin2
            _oldpin3 = oldpin3
            _oldpin4 = oldpin4
            _remarks = remarks
            _keypad = keypad
            _branchname = branchname
            _fname = fname
            _locktypename = locktypename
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
        Public Property LockTypeName() As String
            Get
                Return _locktypename
            End Get
            Set(ByVal Value As String)
                _locktypename = Value
            End Set
        End Property
        Public Property ResetPinId() As Integer
            Get
                Return _resetpinid
            End Get
            Set(ByVal Value As Integer)
                _resetpinid = Value
            End Set
        End Property
        Public Property resetemployeepinid() As String
            Get
                Return _resetemployeepinid
            End Get
            Set(ByVal Value As String)
                _resetemployeepinid = Value
            End Set
        End Property
        Public Property Fname() As String
            Get
                Return _fname
            End Get
            Set(ByVal Value As String)
                _fname = Value
            End Set
        End Property
        Public Property BranchName() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property
        Public Property ModifiedBy() As String
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As String)
                _modifiedby = Value
            End Set
        End Property
        Public Property AddedBy() As String
            Get
                Return _addedby
            End Get
            Set(ByVal Value As String)
                _addedby = Value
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
        Public Property employeeid() As String
            Get
                Return _employeeid
            End Get
            Set(ByVal Value As String)
                _employeeid = Value
            End Set
        End Property

        Public Property locktypeid() As String
            Get
                Return _locktypeid
            End Get
            Set(ByVal Value As String)
                _locktypeid = Value
            End Set
        End Property

        Public Property oldpin1() As Integer
            Get
                Return _oldpin1
            End Get
            Set(ByVal Value As Integer)
                _oldpin1 = Value
            End Set
        End Property
        Public Property KeyPad() As Integer
            Get
                Return _keypad
            End Get
            Set(ByVal Value As Integer)
                _keypad = Value
            End Set
        End Property

        Public Property oldpin2() As Integer
            Get
                Return _oldpin2
            End Get
            Set(ByVal Value As Integer)
                _oldpin2 = Value
            End Set
        End Property

        Public Property oldpin3() As Integer
            Get
                Return _oldpin3
            End Get
            Set(ByVal Value As Integer)
                _oldpin3 = Value
            End Set
        End Property

        Public Property oldpin4() As Integer
            Get
                Return _oldpin4
            End Get
            Set(ByVal Value As Integer)
                _oldpin4 = Value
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
        Public Function GetEmployeePinReset(ByVal isPopulated As Boolean) As EmployeePinResetCollection
            Dim SqlQuery As String = "Select resetemployeepinid,branchid,employeeid,locktypeid,oldpin1,oldpin2,oldpin3,oldpin4,remarks,keypad,branchname,fname,locktypename from v_EmployeePinReset" & WhereClause & OrderBy
            Return Fillemployeepinreset(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Fillemployeepinreset(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As EmployeePinResetCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.EmployeePinResetCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New EmployeePinReset(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New EmployeePinReset(DataReader("resetemployeepinid"), DataReader("branchid"), DataReader("employeeid"), DataReader("locktypeid"), DataReader("oldpin1"), DataReader("oldpin2"), DataReader("oldpin3"), DataReader("oldpin4"), DataReader("remarks"), DataReader("keypad"), DataReader("branchname"), DataReader("fname"), DataReader("locktypename")))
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

        Public Function Save() As Integer

            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@employeeid", employeeid)
            sqlParams(3) = New SqlParameter("@locktypeid", locktypeid)
            sqlParams(4) = New SqlParameter("@pinresetreasonid", ResetPinId)
            sqlParams(5) = New SqlParameter("@oldpin1", oldpin1)
            sqlParams(6) = New SqlParameter("@oldpin2", oldpin2)
            sqlParams(7) = New SqlParameter("@oldpin3", oldpin3)
            sqlParams(8) = New SqlParameter("@oldpin4", oldpin4)
            sqlParams(9) = New SqlParameter("@keypad", KeyPad)
            sqlParams(10) = New SqlParameter("@remarks", remarks)
            sqlParams(11) = New SqlParameter("@addedby", AddedBy)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertEmployeePinReset", sqlParams)
            RetValue = sqlParams(12).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(8) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@resetemployeepinid", resetemployeepinid)
            sqlparams(1) = New SqlParameter("@branchid", branchid)
            sqlparams(2) = New SqlParameter("@employeeid", employeeid)
            sqlparams(6) = New SqlParameter("@remarks", remarks)
            sqlparams(7) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateEmployeePinReset", sqlparams)
            retvalue = sqlparams(8).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@resetemployeepinid", resetemployeepinid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteemployeepinReset", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
