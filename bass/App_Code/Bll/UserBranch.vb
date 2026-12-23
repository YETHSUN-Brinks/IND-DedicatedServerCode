Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS

Public Class User_Branch
    Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _agencyid As Integer
        Private _agencyuserid As Integer
        Private _branchid As Integer
        Private _agencyids As String
        Private _branchname As String
        Private _userid As Integer
        Private _username As String
        Private _userbranch As String
        Private _usertype As String
        Private _usertypeid As Integer
        Private _branchids As String
        Private _password As String
        Private _addedby As Integer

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
    Public Sub New(ByVal userid As Integer, ByVal username As String)
        _userid = userid
        _username = username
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
        Public Property AgencyUserId() As Integer
            Get
                Return _agencyuserid
            End Get
            Set(ByVal Value As Integer)
                _agencyuserid = Value
            End Set
        End Property 'AgencyUserId
        Public Property AgencyId() As Integer
            Get
                Return _agencyid
            End Get
            Set(ByVal Value As Integer)
                _agencyid = Value
            End Set
        End Property 'AgencyId
        Public Property AgencyIds() As String
            Get
                Return _agencyids
            End Get
            Set(ByVal Value As String)
                _agencyids = Value
            End Set
        End Property 'AgencyIds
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

    Public Property usertypeid() As Integer
        Get
            Return _usertypeid
        End Get
        Set(ByVal Value As Integer)
            _usertypeid = Value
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

    Private Function StringHandler(ByVal Param As String) As String
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Return ObjCommon.StringHandler(Param)
        ObjCommon.Dispose()
        End Function

        Public Function GetUserBind() As DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("select userid, empid, branchid, groupid, usertypeid, username, branchids, isdeleted, agencyid, agencyids  from T_Usermst" & WhereClause & " " & OrderBy, conn)
            cmd.CommandType = CommandType.Text
            Dim adopter As New SqlDataAdapter(cmd)
            Dim dTable As New DataTable()
            Try
                adopter.Fill(dTable)
            Catch ex As Exception
                Throw ex
            Finally
                adopter.Dispose()
                cmd.Dispose()
                conn.Dispose()
            End Try
            Return dTable
        End Function

    Public Function GetUser(ByVal isPopulated As Boolean) As UserBranchCollection
        Dim SqlQuery As String = "Select userid,UserBranch from v_User " & WhereClause & " order by username"
        Return FillUser(GetDataReader(SqlQuery), isPopulated)
    End Function 'GetDepartment
    'Public Function GetUserType(ByVal isPopulated As Boolean) As UserBranchCollection
    '    Dim sqlquery As String = "Select usertypeid,usertype from v_user " & WhereClause & OrderBy
    '    Return FillType(GetDataReader(sqlquery), isPopulated)
    'End Function
    'Private Function FillType(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As UserBranchCollection
    '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.UserBranchCollection
    '    Dim fNextResult As Boolean = True
    '    If isPopulated Then itmList.Add(New User_Branch(Nothing, "--Select--"))
    '    Do Until Not fNextResult
    '        Do While DataReader.Read
    '            itmList.Add(New User_Branch(DataReader("usertypeid"), DataReader("usertype")))
    '        Loop
    '        fNextResult = DataReader.NextResult
    '    Loop
    '    'Disposing or dereferincing all the object
    '    DataReader.Close()
    '    DataReader = Nothing

    '    Return itmList
    '    itmList = Nothing
    'End Function
    Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Private Function FillUser(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As UserBranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.UserBranchCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New User_Branch(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New User_Branch(DataReader("userid"), DataReader("userbranch")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function
        Public Function GetUserDtl() As SqlDataReader
            Dim sqlquery As String = "select username,isnull(branchids,'')as branchids from v_User" & WhereClause
            Return (GetDataReader(sqlquery))
        End Function
        Public Function GetAgencyBind() As SqlDataReader
            Dim sqlquery As String = "select isnull(agencyids,0) as agencyids from T_Usermst" & WhereClause
            Return (GetDataReader(sqlquery))
        End Function
        'Public Function GetAgencyBind() As SqlDataReader
        '    Dim sqlquery As String = "select isnull(agencyids,0) as agencyids, isnull(agencyid,0) as agencyid from T_Usermst" & WhereClause
        '    Return (GetDataReader(sqlquery))
        'End Function
        Public Function GetAgencyNameBind() As SqlDataReader
            Dim sqlquery As String = "Select agencyid, agencyname from V_AgencyName" & WhereClause
            Return (GetDataReader(sqlquery))
        End Function
        Public Function GetAgency() As SqlDataReader
            Dim sqlquery As String = "select agencyid, branchid from t_agencybranchallocation" & WhereClause
            Return (GetDataReader(sqlquery))
        End Function
        Public Function GetAgencyUser() As SqlDataReader
            Dim sqlquery As String = "select employeeid,branchid from T_EmployeeBranch" & WhereClause
            Return (GetDataReader(sqlquery))
        End Function
        Public Function Save() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", UserId)
            sqlParams(1) = New SqlParameter("@branchids", branchids)
            sqlParams(2) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertUserBranch", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function SaveAgencyId() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", UserId)
            sqlParams(1) = New SqlParameter("@agencyids", AgencyIds)
            sqlParams(2) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAgencyId", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function InsertAgencyBranch() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@agencyid", AgencyId)
            sqlParams(1) = New SqlParameter("@branchid", branchids)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAgencyBranch", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function InsertAgencyUserBranch() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@agencyuserid", AgencyUserId)
            sqlParams(1) = New SqlParameter("@branchid", branchids)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertUserAgencyBranch", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function
End Class

End Namespace
