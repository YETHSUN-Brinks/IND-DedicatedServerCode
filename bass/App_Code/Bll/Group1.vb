Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS

Public Class Group1
    Inherits System.ComponentModel.Component
    Private _query As String
    Private _orderby As String
    Private _where As String
    Private _groupname As String
    Private _remarks As String
    Private _groupid As Integer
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
    Public Sub New(ByVal groupid As Integer, ByVal groupname As String, ByVal remarks As String)
        _groupid = groupid
        _groupname = groupname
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

    Public Property groupid() As Integer
        Get
            Return _groupid
        End Get
        Set(ByVal Value As Integer)
            _groupid = Value
        End Set
    End Property 'BranchId    
    Public Property groupname() As String
        Get
            Return _groupname
        End Get
        Set(ByVal Value As String)
            _groupname = Value
        End Set
    End Property 'BranchName

    Public Property remarks() As String
        Get
            Return _remarks
        End Get
        Set(ByVal Value As String)
            _remarks = Value
        End Set
    End Property 'BranchNames    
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
    Public Function GetGroupInfo() As GroupCollection
        Dim sqlquery As String = "select * from v_group " & WhereClause & OrderBy
        Return FillGroupInfo(GetDataReader(sqlquery))
    End Function
    Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
    End Function 'GetDataReader
    Private Function FillGroupInfo(ByVal DataReader As SqlDataReader) As GroupCollection
        Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.GroupCollection
        Dim fNextResult As Boolean = True
        Do Until Not fNextResult
            Do While DataReader.Read
                itmList.Add(New Group1(DataReader("groupid"), DataReader("groupname"), DataReader("remarks")))
            Loop
            fNextResult = DataReader.NextResult
        Loop
        'Disposing or dereferincing all the object
        DataReader.Close()
        DataReader = Nothing
        Return itmList
        itmList = Nothing
    End Function
    Public Function Save() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@groupname", groupname)
            sqlParams(1) = New SqlParameter("@remarks", remarks)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertGroup", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Edit() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@groupid", groupid)
            sqlParams(1) = New SqlParameter("@groupname", groupname)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateGroup", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@GroupId", GroupId)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteGroup", sqlParams)
            RetValue = sqlParams(1).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Delete
End Class

End Namespace
