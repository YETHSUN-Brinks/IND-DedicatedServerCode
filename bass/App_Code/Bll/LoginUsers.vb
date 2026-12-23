

Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class LoginUsers
        Inherits System.ComponentModel.Component

        Private _userid As Integer
        Private _checkid As Integer
        Private _logindatetime As String
        Private _employeeid As Integer
        Private _scheckid As String
        Private _logoutdatetime As String
        Private _fullname As String
        Private _mname As String
        Private _lname As String
        Private _fname As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _Checkindatetime As String
        Private _branchname As String
        Private _Checkoutdatetime As String
        Private _checkinempname As String
        Private _loginusername As String
        Private _logoutusername As String
        Private _employeetype As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _branch As String
        Private _ischeck As String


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
        Public Sub New(ByVal fullname As String, ByVal branchname As String, ByVal fname As String, ByVal mname As String, ByVal checkindatetime As String, ByVal checkoutdatetime As String, ByVal employeeid As Integer, ByVal lname As String, ByVal checkinempname As String, ByVal checkoutempname As String, ByVal employeetype As String, ByVal ischeck As String)
            _fullname = fullname
            _branchname = branchname
            _fname = fname
            _mname = mname
            _Checkindatetime = checkindatetime
            _Checkoutdatetime = checkoutdatetime
            _employeeid = employeeid
            _lname = lname
            _checkinempname = checkinempname
            _Checkoutdatetime = checkoutdatetime
            _employeetype = employeetype
            _ischeck = ischeck
        End Sub

        Public Sub New(ByVal employeeid As Integer, ByVal Checkindatetime As String, ByVal branchname As String, ByVal Checkoutdatetime As String, ByVal fullname As String, ByVal mname As String, ByVal lname As String, ByVal fname As String, ByVal checkinempname As String, ByVal IsCheck As String, ByVal employeetype As String)
            _employeeid = employeeid
            _Checkindatetime = Checkindatetime
            _branchname = branchname
            _Checkoutdatetime = Checkoutdatetime
            _fullname = fullname
            _mname = mname
            _lname = lname
            _fname = fname
            _checkinempname = checkinempname
            _ischeck = IsCheck
            _employeetype = employeetype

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
        Public Property userid() As Integer
            Get
                Return _userid
            End Get
            Set(ByVal Value As Integer)
                _userid = Value
            End Set
        End Property 'cityId
        Public Property checkid() As Integer
            Get
                Return _checkid
            End Get
            Set(ByVal Value As Integer)
                _checkid = Value
            End Set
        End Property 'cityId

        Public Property employeeid() As Integer
            Get
                Return _employeeid
            End Get
            Set(ByVal Value As Integer)
                _employeeid = Value
            End Set
        End Property 'cityId

        Public Property IsCheck() As String
            Get
                Return _ischeck
            End Get
            Set(ByVal value As String)
                _ischeck = value
            End Set
        End Property
        Public Property Checkindatetime() As String
            Get
                Return _Checkindatetime
            End Get
            Set(ByVal value As String)
                _Checkindatetime = value
            End Set
        End Property
        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal value As String)
                _branchname = value
            End Set
        End Property
        Public Property scheckid() As String
            Get
                Return _scheckid
            End Get
            Set(ByVal value As String)
                _scheckid = value
            End Set
        End Property

        '_scheckid
        Public Property Checkoutdatetime() As String
            Get
                Return _Checkoutdatetime
            End Get
            Set(ByVal value As String)
                _Checkoutdatetime = value
            End Set
        End Property
        Public Property checkinempname() As String
            Get
                Return _checkinempname
            End Get
            Set(ByVal value As String)
                _checkinempname = value
            End Set
        End Property

        Public Property checkoutempname() As String
            Get
                Return _checkinempname
            End Get
            Set(ByVal value As String)
                _checkinempname = value
            End Set
        End Property

        Public Property branch() As String
            Get
                Return _branch
            End Get
            Set(ByVal Value As String)
                _branch = Value
            End Set
        End Property 'shiftname

        Public Property logindatetime() As String
            Get
                Return _logindatetime
            End Get
            Set(ByVal Value As String)
                _logindatetime = Value
            End Set
        End Property 'shiftname

        Public Property logoutdatetime() As String
            Get
                Return _logoutdatetime
            End Get
            Set(ByVal Value As String)
                _logoutdatetime = Value
            End Set
        End Property 'Remarks
        Public Property employeetype() As String
            Get
                Return _employeetype
            End Get
            Set(ByVal Value As String)
                _employeetype = Value
            End Set
        End Property 'Remarks
        Public Property fullname() As String
            Get
                Return _fullname
            End Get
            Set(ByVal Value As String)
                _fullname = Value
            End Set
        End Property 'Remarks
        Public Property mname() As String
            Get
                Return _mname
            End Get
            Set(ByVal Value As String)
                _mname = Value
            End Set
        End Property 'RemarksPublic Property logoutdatetime() As String
        Public Property lname() As String
            Get
                Return _lname
            End Get
            Set(ByVal Value As String)
                _lname = Value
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
        Public Property loginusername() As String
            Get
                Return _loginusername
            End Get
            Set(ByVal Value As String)
                _loginusername = Value
            End Set
        End Property 'WhereClause
        Public Property logoutusername() As String
            Get
                Return _logoutusername
            End Get
            Set(ByVal Value As String)
                _logoutusername = Value
            End Set
        End Property 'WhereClause
        'Private Function StringHandler(ByVal Param As String) As String
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Return ObjCommon.StringHandler(Param)
        '    ObjCommon.Dispose()
        'End Function
        Public Function Getdesg() As SqlDataReader
            Dim SqlQuery As String = "select userid,logindatetime,logoutdatetime,fullname,mname,lname,fname,loginusername,logoutusername,employeetype from v_Login  " & WhereClause & " " & OrderBy
            Return (GetDataReader(SqlQuery))
        End Function

        Public Function Getdesignation() As LoginuserCollection2
            Dim Query As String = "select employeeid,Checkindatetime,branchname,Checkoutdatetime ,fullname,mname,lname,fname,checkinempname ,ischeck, employeetype from v_CheckOut  " & WhereClause & OrderBy
            Return FillCheck1(GetDataReader(Query), False)
        End Function

        Public Function GetCheckIn() As LoginuserCollection2
            Dim Query As String = "select employeeid,Checkindatetime,branchname, checkid as 'Checkoutdatetime' ,fullname,mname,lname,fname,checkinempname ,ischeck, employeetype from v_CheckOut  " & WhereClause & OrderBy
            Return FillCheck1(GetDataReader(Query), False)
        End Function

        Public Function GetCheckOut() As LoginuserCollection2
            Dim Query As String = "select employeeid,Checkindatetime = '',branchname,Checkoutdatetime ,fullname,mname,lname,fname,checkinempname = '' ,ischeck = '', employeetype from V_CheckInEmployee  " & WhereClause & OrderBy
            Return FillCheck1(GetDataReader(Query), False)
        End Function


        Public Function GetCheckStatus(ByVal isPopulated As Boolean) As FillCheckCollection
            'Dim Query As String = "select logindatetime,logoutdatetime,fullname,mname,lname,firstname as 'fname',loginusername,logoutusername,employeetype,branchid,branchname as 'branch'  from v_Login " & WhereClause & OrderBy
            Dim Query As String = "select fullname,branchname , fname,mname,Checkindatetime ,Checkoutdatetime ,employeeid ,lname,checkinempname ,checkoutempname , ischeck, employeetype from V_Check " & WhereClause & OrderBy
            Return FillCheck(GetDataReader(Query), isPopulated)
        End Function

        Private Function FillCheck(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As FillCheckCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.FillCheckCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New LoginUsers(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    '                    itmList.Add(New LoginUsers(DataReader("fullname"), DataReader("branch"), DataReader("fname"), DataReader("mname"), DataReader("logindatetime"), DataReader("logoutdatetime"), DataReader("employeeid"), DataReader("lname"), DataReader("loginusername"), DataReader("logoutusername"), DataReader("employeetype"), DataReader("ischeck")))
                    itmList.Add(New LoginUsers(DataReader("fullname"), DataReader("branchname"), DataReader("fname"), DataReader("mname"), DataReader("Checkindatetime"), DataReader("Checkoutdatetime"), DataReader("employeeid"), DataReader("lname"), DataReader("checkinempname"), DataReader("checkoutempname"), DataReader("employeetype"), DataReader("ischeck")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillcitylist
        Private Function FillCheck1(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As LoginuserCollection2
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.LoginuserCollection2
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New LoginUsers(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New LoginUsers(DataReader("employeeid"), DataReader("Checkindatetime"), DataReader("branchname"), DataReader("Checkoutdatetime"), DataReader("fullname"), DataReader("mname"), DataReader("lname"), DataReader("fname"), DataReader("checkinempname"), DataReader("IsCheck"), DataReader("employeetype")))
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
        End Function

        Public Function InsertCheckIn() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", userid)
            sqlParams(1) = New SqlParameter("@empid", employeeid)
            sqlParams(2) = New SqlParameter("@Checkindatetime", Checkindatetime)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertCheckIn", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function UpdateCheckIn() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@checkid", checkid)
            sqlParams(1) = New SqlParameter("@userid", userid)
            sqlParams(2) = New SqlParameter("@checkoutdatetime", logoutdatetime)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertCheckOut", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

    End Class
End Namespace


