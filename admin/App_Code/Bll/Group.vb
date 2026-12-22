Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.brinksarya.BusinessLogicLayer.Collections
Imports System.Data
Imports System.Data.SqlClient

Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class Group
        Inherits System.ComponentModel.Component
        Private _groupid As String
        Private _groupname As String
        Private _whereclause As String
        Private _orderby As String
        Private _connectionstring As String
        Private _description As String
        Private _sourcegroupid As Integer
        Private _targetgroupid As Integer
        Private _addedby As Integer

        'Niranjan - 3rd March
        Private ReadOnly GrpQuery As String = "select * from v_group "
        Private _query As String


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

        Public Sub New(ByVal GroupId As String, ByVal GroupName As String)
            _groupid = GroupId
            _groupname = GroupName
        End Sub 'New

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
#Region "Property"
        Public Property GroupId() As String
            Get
                Return _groupid
            End Get
            Set(ByVal Value As String)
                _groupid = Value
            End Set
        End Property 'GroupId

        Public Property GroupName() As String
            Get
                Return StringHandler(_groupname)
            End Get
            Set(ByVal Value As String)
                _groupname = Value
            End Set
        End Property 'GroupName

        Public Property Description() As String
            Get
                Return StringHandler(_description)
            End Get
            Set(ByVal Value As String)
                _description = Value
            End Set
        End Property 'Description

        Public Property WhereClause() As String
            Get
                Return _whereclause
            End Get
            Set(ByVal Value As String)
                _whereclause = Value
            End Set
        End Property 'WhereClause

        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'OrderBy

        Public Property Query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
            End Set
        End Property 'Query
        Public Property SourceGroupId() As Integer
            Get
                Return _sourcegroupid
            End Get
            Set(ByVal Value As Integer)
                _sourcegroupid = Value
            End Set
        End Property
        Public Property TargetGroupId() As Integer
            Get
                Return _targetgroupid
            End Get
            Set(ByVal Value As Integer)
                _targetgroupid = Value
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

#End Region

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        '************************************************************
        'GetGroup(ByVal IsPopulated As Boolean) Inserts values to UserGroupCollection and returns it. 
        '************************************************************
        Public Overloads Function GetGroup(ByVal IsPopulated As Boolean) As UserGroupCollection
            Query = GrpQuery
            Return BindGroup(GetDataReader(Query), IsPopulated)
        End Function 'GetGroup

        '************************************************************
        'GetGroup(ByVal GroupId As Integer) Inserts values to UserGroupCollection and returns it. 
        '************************************************************
        Public Overloads Function GetGroup(ByVal GroupId As Integer) As UserGroupCollection
            Return BindGroup(GetDataReader("select * from v_group where groupid=" & GroupId), False)
        End Function 'GetGroup


        '************************************************************
        'GetDataReader(ByVal Query As String) As SqlDataReader return the datareader
        '************************************************************
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Dim sql As String = Query & WhereClause & OrderBy

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sql)
        End Function 'GetDataReader


        '*****************************************************************************************************
        'BindGroup(ByVal DR As SqlDataReader, ByVal isPopulated As Boolean) fills the Array and returns it
        '*****************************************************************************************************
        Private Function BindGroup(ByVal DR As SqlDataReader, ByVal isPopulated As Boolean) As UserGroupCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.UserGroupCollection
            If isPopulated Then itmList.Add(New Group(Nothing, "--Select--"))

            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DR.Read
                    itmList.Add(New Group(DR("groupid"), DR("groupname")))
                Loop
                fNextResult = DR.NextResult
            Loop

            'Disposing or dereferincing all the object
            DR.Close()
            DR = Nothing
            Return itmList
            itmList = Nothing
        End Function

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@Name", GroupName)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertGroup", sqlParams)
            RetValue = sqlParams(1).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        '********************************************************************************
        'Delete() subroutine Delete data from the table
        '********************************************************************************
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
        Public Function CopyPermission() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@sourcegroupid", SourceGroupId)
            sqlParams(1) = New SqlParameter("@targetgroupid", TargetGroupId)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CopyGroup", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function
    End Class 'BindGroup
End Namespace 'SI.BusinessLogicLayer

