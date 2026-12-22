
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Imports BAIPL.DataAccessLayer.SqlHelper
Imports Admin.BrinksArya.BusinessLogicLayer
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient


Namespace Admin

    Public Class defgrouppage
        Inherits System.ComponentModel.Component
        Private _groupid As Integer
        Private _groupname As String
        Private _pageid As Integer
        Private _pagename As String
        Private _accessname As String
        Private _accessid As Integer
        Private _view As String
        Private _add As String
        Private _edit As String
        Private _delete As String
        Private _connectionstring As String
        Private _pagedesc As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _orderby As String
        Private _where As String
        Private _gpid As Integer
        Private ReadOnly DGPQuery As String = "select pageid,pagedesc,Accessid,pagegroupid from v_defaultgrouppage"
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
        Public Sub New(ByVal PageId As Integer, ByVal pagedesc As String, ByVal Accesstypeid As Integer, ByVal pagegroupid As Integer)
            _pageid = PageId
            _pagedesc = pagedesc
            _accessid = Accesstypeid
            _gpid = pagegroupid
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

        Public Property GroupId() As String
            Get
                Return _groupid
            End Get
            Set(ByVal Value As String)
                _groupid = Value
            End Set
        End Property 'GroupId
        Public Property pagegroupid() As Integer
            Get
                Return _gpid
            End Get
            Set(ByVal Value As Integer)
                _gpid = Value
            End Set
        End Property
        Public Property GroupName() As String
            Get
                Return _groupname
            End Get
            Set(ByVal Value As String)
                _groupname = Value
            End Set
        End Property 'GroupName

        Public Property PageId() As String
            Get
                Return _pageid
            End Get
            Set(ByVal Value As String)
                _pageid = Value
            End Set
        End Property 'PageId
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property
        Public Property PageName() As String
            Get
                Return _pagename
            End Get
            Set(ByVal Value As String)
                _pagename = Value
            End Set
        End Property
        Public Property modifiedby() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property

        Public Property AccessId() As Integer
            Get
                Return _accessid
            End Get
            Set(ByVal Value As Integer)
                _accessid = Value
            End Set
        End Property 'LocationId

        Public Property AccessType() As String
            Get
                Return _accessname
            End Get
            Set(ByVal Value As String)
                _accessname = Value
            End Set
        End Property

        Public Property PageDesc() As String
            Get
                Return _pagedesc
            End Get
            Set(ByVal Value As String)
                _accessname = Value
            End Set
        End Property

        Public Property View() As String
            Get
                If Convert.ToInt16(_view) = 1 Then Return "Yes" Else Return "No"
            End Get
            Set(ByVal Value As String)
                _view = Value
            End Set
        End Property 'View

        Public Property Add() As String
            Get
                If Convert.ToInt16(_add) = 1 Then Return "Yes" Else Return "No"
            End Get
            Set(ByVal Value As String)
                _add = Value
            End Set
        End Property 'Add

        Public Property Edit() As String
            Get
                If Convert.ToInt16(_edit) = 1 Then Return "Yes" Else Return "No"
            End Get
            Set(ByVal Value As String)
                _edit = Value
            End Set
        End Property 'Edit

        Public Property Remove() As String
            Get
                If Convert.ToInt16(_delete) = 1 Then Return "Yes" Else Return "No"
            End Get
            Set(ByVal Value As String)
                _delete = Value
            End Set
        End Property 'Remove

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

        Public Property ConnectionString() As String
            Get
                Return _connectionstring
            End Get
            Set(ByVal Value As String)
                _connectionstring = Value
            End Set
        End Property 'ConnectionString

        Public Property Query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
            End Set
        End Property 'Query
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function 'StringHandler    
        Public Function GetDefGroupPageDtl() As DefGroupPageCollection
            Query = DGPQuery & OrderBy
            Return FillDefGroupPageDtl(GetDataReader(Query))
        End Function
        Private Function GetDataReader(ByVal SqlQuery As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function 'GetDataReader  
        Private Function FillDefGroupPageDtl(ByVal DataReader As SqlDataReader) As DefGroupPageCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DefGroupPageCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New defgrouppage(DataReader("PageId"), Convert.ToString(DataReader("pagedesc")), DataReader("Accessid"), DataReader("pagegroupid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillGroupPageDtl
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            'sqlParams(0) = New SqlParameter("@GroupID", GroupId)
            sqlParams(0) = New SqlParameter("@PageID", PageId)
            sqlParams(1) = New SqlParameter("@accessid", AccessId)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDefaultGroupPage", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        '********************************************************************************
        'Modify() subroutine Modify data into the table
        '********************************************************************************
        'Public Function Modify() As Integer
        '     
        '    Dim sqlParams(3) As SqlParameter
        '    Dim RetValue As Integer
        '    'sqlParams(0) = New SqlParameter("@GroupID", GroupId)
        '    'sqlParams(1) = New SqlParameter("@PageID", PageId)
        '    'sqlParams(2) = New SqlParameter("@AccessType", AccessId)
        '    sqlParams(0) = New SqlParameter("@grouppageid", grouppageid)
        '    sqlParams(1) = New SqlParameter("@accessid", AccessId)
        '    sqlParams(2) = New SqlParameter("@modifiedby", modifiedby)
        '    sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateGroupPage", sqlParams)
        '    RetValue = sqlParams(3).Value
        '     
        '    sqlParams = Nothing
        '    Return RetValue
        'End Function 'Modify
        '********************************************************************************
        'Delete() subroutine Delete data from the table
        '********************************************************************************
        Public Function Delete() As Integer

            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@pagegroupid", pagegroupid)
            'sqlParams(1) = New SqlParameter("@PageID", PageId)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteDefaultGroupPage", sqlParams)
            RetValue = sqlParams(1).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Delete

    End Class 'GroupPages

End Namespace


