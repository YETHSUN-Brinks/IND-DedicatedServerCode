Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Page
        Inherits System.ComponentModel.Component
        Private _pageid As String
        Private _pagename As String
        Private _pagedesc As String
        Private _whereclause As String
        Private _orderby As String
        Private _connectionstring As String
        Private _pageurl As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private ReadOnly PageQuery As String = "select * from v_page"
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

        Public Sub New(ByVal PageId As String, ByVal PageName As String, ByVal PageDesc As String, ByVal PageURL As String)
            _pageid = PageId
            _pagename = PageName
            _pagedesc = PageDesc
            _pageurl = PageURL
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
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property
        Public Property PageName() As String
            Get
                Return _pagename
            End Get
            Set(ByVal Value As String)
                _pagename = Value
            End Set
        End Property 'PageName

        Public Property PageDesc() As String
            Get
                Return _pagedesc
            End Get
            Set(ByVal Value As String)
                _pagedesc = Value
            End Set
        End Property 'PageName
        Public Property PageUrl() As String
            Get
                Return _pageurl
            End Get
            Set(ByVal Value As String)
                _pageurl = Value
            End Set
        End Property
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

        Public Property ConnectionString() As String
            Get
                Return _connectionstring
            End Get
            Set(ByVal Value As String)
                _connectionstring = Value
            End Set
        End Property 'ConnectionString

        '************************************************************
        'GetPage(ByVal IsPopulated As Boolean) Inserts values to PageCollection and returns it. 
        '************************************************************
        Public Overloads Function GetPage(ByVal IsPopulated As Boolean) As PageCollection
            Query = PageQuery
            Return BindPage(GetDataReader(Query), IsPopulated)
        End Function 'GetPage

        '************************************************************
        'GetPage(ByVal PageId As Integer) Inserts values to PageCollection and returns it. 
        '************************************************************
        Public Overloads Function GetPage(ByVal PageId As Integer) As PageCollection
            Return BindPage(GetDataReader("select * from v_page where PageId=" & PageId), False)
        End Function 'GetPage
        Public Function GetPageInfo() As PageCollection
            Dim strQuery As String = "select * from v_page " '& WhereClause
            Return BindPage(GetDataReader(strQuery))
        End Function
        Private Function BindPage(ByVal DR As SqlDataReader) As PageCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PageCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DR.Read
                    itmList.Add(New Page(DR("PageId"), DR("pagename"), DR("pagedesc"), DR("pageurl")))
                Loop
                fNextResult = DR.NextResult
            Loop
            'Disposing or dereferincing all the object
            DR.Close()
            DR = Nothing
            Return itmList
            itmList = Nothing
        End Function 'BindPage
        '************************************************************
        'GetPage(ByVal PageId As Integer) Inserts values to PageCollection and returns it. 
        '************************************************************
        Public Overloads Function GetPage(ByVal GroupId As Integer, ByVal IsPopulated As Boolean) As PageCollection
            Dim strQuery As String = "select * from v_Page where pageid not in (Select PageId from v_grouppage where groupid = " & GroupId & ") and isList = 1"
            Return BindPage(GetDataReader(strQuery), IsPopulated)
        End Function 'GetPage
        Public Function GetDefPage(ByVal IsPopulated As Boolean) As PageCollection
            Dim strQuery As String = "select * from v_Page where pageid not in (Select PageId from v_defaultgrouppage)"
            Return BindPage(GetDataReader(strQuery), IsPopulated)
        End Function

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
        Private Function BindPage(ByVal DR As SqlDataReader, ByVal isPopulated As Boolean) As PageCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PageCollection
            If isPopulated Then itmList.Add(New Page(Nothing, "--Select--", Nothing, Nothing))

            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DR.Read
                    itmList.Add(New Page(DR("PageId"), DR("pagename"), DR("pagedesc"), DR("pageurl")))
                Loop
                fNextResult = DR.NextResult
            Loop
            'Disposing or dereferincing all the object
            DR.Close()
            DR = Nothing
            Return itmList
            itmList = Nothing
        End Function 'BindPage

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@pagename", PageName)
            sqlParams(1) = New SqlParameter("@pageurl", PageUrl)
            sqlParams(2) = New SqlParameter("@pagedesc", PageDesc)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertPage", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        '********************************************************************************
        'Edit() subroutine Edit data into the table
        '********************************************************************************
        Public Function Edit() As Integer

            Dim sqlparams(5) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@pageid", PageId)
            sqlparams(1) = New SqlParameter("@pagename", PageName)
            sqlparams(2) = New SqlParameter("@pageurl", PageUrl)
            sqlparams(3) = New SqlParameter("@pagedesc", PageDesc)
            sqlparams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionstring"), CommandType.StoredProcedure, "SP_UpdatePage", sqlparams)
            retValue = sqlparams(5).Value

            sqlparams = Nothing
            Return retValue
        End Function 'Edit

    End Class 'BindGroup



End Namespace 'SI.BusinessLogicLayer

