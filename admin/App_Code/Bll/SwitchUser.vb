Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin
    Public Class SwitchUser
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _branchid As Integer
        Private _usertypeid As Integer
        Private _customerids As String
        Private _networkempname As String
        Private _branchname As String
        Private _switchempid As Integer
        Private _networkid As String
        Private _networkname As String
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
        
        Public Sub New(ByVal userid As Integer, ByVal usertypeid As Integer, ByVal branchid As Integer, ByVal groupid As Integer, ByVal username As String, ByVal networkname As String, ByVal groupname As String, ByVal networkid As Integer, ByVal customerids As String, ByVal switchempid As Integer, ByVal networkempname As String)
            _userid = userid
            _usertypeid = usertypeid
            _branchid = branchid
            _groupid = groupid
            _networkid = networkid
            _networkname = networkname
            _username = username
            _customerids = customerids
            _switchempid = switchempid
            _groupname = groupname
            _networkempname = networkempname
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
        Public Property Customerids() As String
            Get
                Return _customerids
            End Get
            Set(ByVal Value As String)
                _customerids = Value
            End Set
        End Property

        Public Property BranchId() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'BranchId
        Public Property switchempid() As Integer
            Get
                Return _switchempid
            End Get
            Set(ByVal Value As Integer)
                _switchempid = Value
            End Set
        End Property
        Public Property networkempname() As String
            Get
                Return _networkempname

            End Get
            Set(ByVal value As String)
                _networkempname = value
            End Set
        End Property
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
        Public Property networkname() As String
            Get
                Return _networkname
            End Get
            Set(ByVal Value As String)
                _networkname = Value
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
        Public Property networkid() As Integer
            Get
                Return _networkid
            End Get
            Set(ByVal Value As Integer)
                _networkid = Value
            End Set
        End Property
        Public Property usertypeid() As Integer
            Get
                Return _usertypeid
            End Get
            Set(ByVal Value As Integer)
                _usertypeid = Value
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
        Public Property OldPassword() As String
            Get
                Return _oldpassword
            End Get
            Set(ByVal Value As String)
                _oldpassword = Value
            End Set
        End Property 'Old Password    

        Public Function GetUsertypeInfo() As SwitchUserInfoCollection
            Dim sqlquery As String = "select userid,usertypeid,branchid,customerids,switchid,groupid,username,networkid,networkname,switchempid,networkempname ,groupname from V_SwitchUserInfo " & WhereClause & OrderBy
            Return FillUserInfo(GetDataReader(sqlquery))
        End Function
        Public Function GetCustomer() As SqlDataReader
            Dim strQuery As String = " select customerids from V_SwitchUserInfo " & WhereClause & OrderBy
            Return GetDataReader(strQuery)
        End Function

        Private Function FillUserInfo(ByVal DataReader As SqlDataReader) As SwitchUserInfoCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.SwitchUserInfoCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New SwitchUser(DataReader("userid"), DataReader("usertypeid"), DataReader("branchid"), DataReader("groupid"), DataReader("username"), DataReader("networkname"), DataReader("groupname"), DataReader("networkid"), DataReader("customerids"), DataReader("switchempid"), DataReader("networkempname")))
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

            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@SwitchId", networkid)
            sqlParams(1) = New SqlParameter("@usertypeid", usertypeid)
            sqlParams(2) = New SqlParameter("@customerids", Customerids)
            sqlParams(3) = New SqlParameter("@switchempid", switchempid)
            sqlParams(4) = New SqlParameter("@GROUPID", groupid)
            sqlParams(5) = New SqlParameter("@USERNAME", UserName)
            sqlParams(6) = New SqlParameter("@PASSWORD", password)
            sqlParams(7) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertSwitchUser", sqlParams)
            RetValue = sqlParams(8).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Edit() As Integer
            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", UserId)
            sqlParams(1) = New SqlParameter("@groupid", groupid)
            sqlParams(2) = New SqlParameter("@SwitchId", networkid)
            sqlParams(3) = New SqlParameter("@customerids", Customerids)
            sqlParams(4) = New SqlParameter("@switchempid", switchempid)
            sqlParams(5) = New SqlParameter("@usertypeid", usertypeid)
            sqlParams(6) = New SqlParameter("@username", UserName)
            sqlParams(7) = New SqlParameter("@password", password)
            sqlParams(8) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateSwitchUser", sqlParams)
            RetValue = sqlParams(9).Value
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
        'Public Function EditPwd() As Integer

        '    Dim sqlParams(3) As SqlParameter
        '    Dim RetValue As Integer
        '    sqlParams(0) = New SqlParameter("@userid", UserId)
        '    sqlParams(1) = New SqlParameter("@password", password)
        '    sqlParams(2) = New SqlParameter("@oldpassword", OldPassword)
        '    sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ChangePassword", sqlParams)
        '    RetValue = sqlParams(3).Value

        '    sqlParams = Nothing
        '    Return RetValue
        'End Function 'Save
    End Class

End Namespace
