Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS

Public Class User
    Inherits System.ComponentModel.Component
    Private _query As String
    Private _orderby As String
    Private _where As String
    Private _branchid As Integer
    Private _empid As Integer
    Private _empname As String
    Private _branchname As String
    Private _userid As Integer
    Private _username As String
    Private _userbranch As String
    Private _groupname As String
    Private _groupid As Integer
    Private _branchids As String
    Private _password As String
        Private _addedby As Integer
        Private _oldpassword As String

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
    Public Sub New(ByVal groupid As Integer, ByVal groupname As String)
        _groupid = groupid
        _groupname = groupname
    End Sub

    Public Sub New(ByVal groupid As Integer, ByVal groupname As String, ByVal userid As Integer, ByVal username As String)
        _groupid = groupid
        _groupname = groupname
        _userid = userid
        _username = username

    End Sub

    Public Sub New(ByVal userid As Integer, ByVal branchid As Integer, ByVal groupid As Integer, ByVal username As String, ByVal branchids As String, ByVal branchname As String, ByVal groupname As String, ByVal empid As Integer, ByVal empname As String)
        _userid = userid
        _branchid = branchid
        _groupid = groupid
        '_password = password
        _username = username
        _branchids = branchids
        _branchname = branchname
        '_userbranch = UserBranch
        _groupname = groupname
        _empid = empid
        _empname = empname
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
        Public Property OldPassword() As String
            Get
                Return _oldpassword
            End Get
            Set(ByVal Value As String)
                _oldpassword = Value
            End Set
        End Property 'Old Password    
    Public Property EmpId() As Integer
        Get
            Return _empid
        End Get
        Set(ByVal Value As Integer)
            _empid = Value
        End Set
    End Property 'BranchId
    Public Property Empname() As String
        Get
            Return _empname
        End Get
        Set(ByVal Value As String)
            _empname = Value
        End Set
    End Property 'BranchId
    Public Property BranchId() As Integer
        Get
            Return _branchid
        End Get
        Set(ByVal Value As Integer)
            _branchid = Value
        End Set
    End Property 'BranchId
    Public Property UserId() As Integer
        Get
            Return _userid
        End Get
        Set(ByVal Value As Integer)
            _userid = Value
        End Set
    End Property 'BranchId

    Public Property groupid() As Integer
        Get
            Return _groupid
        End Get
        Set(ByVal Value As Integer)
            _groupid = Value
        End Set
    End Property 'BranchId
    Public Property UserName() As String
        Get
            Return _username
        End Get
        Set(ByVal Value As String)
            _username = Value
        End Set
    End Property 'BranchName
    Public Property userbranch() As String
        Get
            Return _userbranch
        End Get
        Set(ByVal Value As String)
            _userbranch = Value
        End Set
    End Property 'BranchName
    Public Property groupname() As String
        Get
            Return _groupname
        End Get
        Set(ByVal Value As String)
            _groupname = Value
        End Set
    End Property 'BranchName

    Public Property branchids() As String
        Get
            Return _branchids
        End Get
        Set(ByVal Value As String)
            _branchids = Value
        End Set
    End Property 'BranchName
    Public Property password() As String
        Get
            Return _password
        End Get
        Set(ByVal Value As String)
            _password = Value
        End Set
    End Property 'BranchName    
    Public Property branchname() As String
        Get
            Return _branchname
        End Get
        Set(ByVal Value As String)
            _branchname = Value
        End Set
    End Property 'BranchName   
    Public Property AddedBy() As Integer
        Get
            Return _addedby
        End Get
        Set(ByVal Value As Integer)
            _addedby = Value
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
    Public Function GetId() As SqlDataReader
        Dim sqlquery As String = "select userid from v_user" & WhereClause
        Return (GetDataReader(sqlquery))
    End Function
    Public Function GetUserType(ByVal isPopulated As Boolean) As UserCollection
        Dim sqlquery As String = "Select groupid,groupname,userid,username from v_user " & WhereClause & OrderBy
        Return FillType(GetDataReader(sqlquery), isPopulated)
    End Function
    Public Function GetGroup(ByVal isPopulated As Boolean) As UserCollection
        Dim sqlquery As String = "select groupid,groupname from v_group " & WhereClause & OrderBy
        Return FillGroup(GetDataReader(sqlquery), isPopulated)
    End Function
    Public Function FillGroup(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As UserCollection
        Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.UserCollection
        Dim fNextResult As Boolean = True
        If isPopulated Then itmList.Add(New User(Nothing, "--Select--"))
        Do Until Not fNextResult
            Do While DataReader.Read
                itmList.Add(New User(DataReader("groupid"), DataReader("groupname")))
            Loop
            fNextResult = DataReader.NextResult
        Loop
        'Disposing or dereferincing all the object
        DataReader.Close()
        DataReader = Nothing

        Return itmList
        itmList = Nothing
    End Function
    Public Function GetUserInfo() As UserCollection
        Dim sqlquery As String = "select userid,branchid,groupid,username,branchids,branchname ,groupname,employeeid,fname from v_user " & WhereClause & OrderBy
        Return FillUserInfo(GetDataReader(sqlquery))
    End Function
    Public Function GetUser() As SqlDataReader
        Dim sqlquery As String = " select * from V_SwitchUser " & WhereClause & OrderBy
        Return (GetDataReader(sqlquery))
    End Function
    Private Function FillUserInfo(ByVal DataReader As SqlDataReader) As UserCollection
        Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.UserCollection
        Dim fNextResult As Boolean = True
        Do Until Not fNextResult
            Do While DataReader.Read
                itmList.Add(New User(DataReader("userid"), DataReader("branchid"), DataReader("groupid"), DataReader("username"), DataReader("branchids"), DataReader("branchname"), DataReader("groupname"), DataReader("employeeid"), DataReader("fname")))
            Loop
            fNextResult = DataReader.NextResult
        Loop
        'Disposing or dereferincing all the object
        DataReader.Close()
        DataReader = Nothing

        Return itmList
        itmList = Nothing
    End Function
    Private Function FillType(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As UserCollection
        Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.UserCollection
        Dim fNextResult As Boolean = True
        If isPopulated Then itmList.Add(New User(Nothing, "--Select--", Nothing, "--Select--"))
        Do Until Not fNextResult
            Do While DataReader.Read
                itmList.Add(New User(DataReader("groupid"), DataReader("groupname"), DataReader("userid"), DataReader("username")))
            Loop
            fNextResult = DataReader.NextResult
        Loop
        'Disposing or dereferincing all the object
        DataReader.Close()
        DataReader = Nothing

        Return itmList
        itmList = Nothing
    End Function
    Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function Save() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@EMPID", EmpId)
            sqlParams(1) = New SqlParameter("@BRANCHID", BranchId)
            sqlParams(2) = New SqlParameter("@GROUPID", groupid)
            sqlParams(3) = New SqlParameter("@USERNAME", UserName)
            sqlParams(4) = New SqlParameter("@PASSWORD", password)
            sqlParams(5) = New SqlParameter("@BRANCHIDS", branchids)
            sqlParams(6) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertUser", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Edit() As Integer
            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", UserId)
            sqlParams(1) = New SqlParameter("@groupid", groupid)
            sqlParams(2) = New SqlParameter("@branchid", BranchId)
            sqlParams(3) = New SqlParameter("@username", UserName)
            sqlParams(4) = New SqlParameter("@password", password)
            sqlParams(5) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateUser", sqlParams)
            RetValue = sqlParams(6).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@userid", UserId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteUser", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function EditPwd() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", UserId)
            sqlParams(1) = New SqlParameter("@password", password)
            sqlParams(2) = New SqlParameter("@oldpassword", OldPassword)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ChangePassword", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
End Class

End Namespace
