Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Imports BAIPL.DataAccessLayer.SqlHelper
Imports Admin.BrinksArya.BusinessLogicLayer
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient

Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class GroupPages
        Inherits System.ComponentModel.Component
        Private _groupid As Integer
        Private _groupname As String
        Private _pageid As Integer
        Private _pagename As String
        Private _accessname As String
        Private _accessid As Long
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
        Private _interfaceid As String
        Private _interfacename As String
        Private _pageaccessid As Long



        'Niranjan - 3rd March
        Private ReadOnly GPQuery As String = " select GroupId,pageid,pagedesc,Accessid,grouppageid,interfaceid,interfacename,groupname,pageaccessid from v_grouppage" 'as vgp inner join v_page as vp on vgp.pageid=vp.pageid "
        Private ReadOnly DGPQuery As String = " select GroupId,pageid,pagedesc,Accessid,pagegroupid from v_defaultgrouppage"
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

        Public Sub New(ByVal GroupId As Integer, ByVal PageId As Integer, ByVal AccessTypeId As Long)
            _groupid = GroupId
            _pageid = PageId
            _accessid = AccessTypeId
        End Sub 'New

        Public Sub New(ByVal GroupId As String, ByVal PageId As String, ByVal pagedesc As String, ByVal Accesstypeid As Long, ByVal grouppageid As Integer, ByVal interfaceid As String, ByVal interfacename As String, ByVal groupname As String, ByVal pageaccessid As Long)
            _groupid = GroupId
            _pageid = PageId
            _pagedesc = pagedesc
            _accessid = Accesstypeid
            _gpid = grouppageid
            _interfaceid = interfaceid
            _interfacename = interfacename
            _groupname = groupname
            _pageaccessid = pageaccessid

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
#Region "Property"
        Public Property GroupId() As String
            Get
                Return _groupid
            End Get
            Set(ByVal Value As String)
                _groupid = Value
            End Set
        End Property 'GroupId
        Public Property grouppageid() As Integer
            Get
                Return _gpid
            End Get
            Set(ByVal Value As Integer)
                _gpid = Value
            End Set
        End Property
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

        Public Property AccessId() As Long
            Get
                Return _accessid
            End Get
            Set(ByVal Value As Long)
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
        Public Property InterfaceName() As String
            Get
                Return _interfacename
            End Get
            Set(ByVal Value As String)
                _interfacename = Value
            End Set
        End Property
        Public Property InterfaceId() As String
            Get
                Return _interfaceid
            End Get
            Set(ByVal Value As String)
                _interfaceid = Value
            End Set
        End Property 'Query

        Public Property PageAccessId() As Long
            Get
                Return _pageaccessid
            End Get
            Set(ByVal Value As Long)
                _pageaccessid = Value
            End Set
        End Property 'Query

#End Region

        Public Function GetWebServerIP() As SqlDataReader
            Dim Sql As String = "select distinct serverip,localname from T_Interface"
            Return GetDataReader(Sql)
        End Function
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function 'StringHandler
        '************************************************************
        ''GetLoad() Inserts values to ReasonCodeCollection and 
        'returns it. 
        '************************************************************
        Public Function GetGroupPageDtl(ByVal ispopulated As Boolean) As GroupPageCollection
            'Dim sqlQuery As String = "select vgp.groupid,vgp.pageid,vp.Description as 'PageName',((vgp.accesstype & 1)/1) as 'View',((vgp.accesstype & 2)/2) as 'Add',((vgp.accesstype & 4)/4) as 'Edit',((vgp.accesstype & 8)/8) as 'Delete' from v_grouppage as vgp inner join v_page as vp on vgp.pageid=vp.pageid " & WhereClause & OrderBy
            Query = GPQuery & WhereClause & OrderBy
            '& " WHERE GroupId =" & GroupId & OrderBy
            Return FillGroupPageDtl(GetDataReader(Query), ispopulated)
        End Function 'GetGroupPageDtl
        Public Function GetDefGroupPageDtl(ByVal Groupid As Integer) As DefGroupPageCollection
            Query = DGPQuery & " WHERE GroupId =" & Groupid & OrderBy
            Return FillDefGroupPageDtl(GetDataReader(Query))
        End Function
        Public Function GetGroupPageDtl(ByVal GroupId As Integer, ByVal PageId As Integer) As GroupPageCollection
            Dim sqlQuery As String = "select *  from v_grouppage where GroupId = " & GroupId & " AND PageId = " & PageId
            Return FillGroupPage(GetDataReader(sqlQuery))
        End Function 'GetGroupPageDtl
        Private Function GetDataReader(ByVal SqlQuery As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function 'GetDataReader
        Private Function FillGroupPageDtl(ByVal DataReader As SqlDataReader, ByVal ispopulated As Boolean) As GroupPageCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.GroupPageCollection
            Dim fNextResult As Boolean = True
            If ispopulated Then itmList.Add(New GroupPages(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New GroupPages(DataReader("GroupId"), DataReader("PageId"), Convert.ToString(DataReader("pagedesc")), DataReader("Accessid"), DataReader("grouppageid"), DataReader("interfaceid"), DataReader("interfacename"), DataReader("groupname"), DataReader("pageaccessid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillGroupPageDtl
        Private Function FillDefGroupPageDtl(ByVal DataReader As SqlDataReader) As DefGroupPageCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DefGroupPageCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New GroupPages(DataReader("GroupId"), DataReader("PageId"), Convert.ToString(DataReader("pagedesc")), DataReader("Accessid"), DataReader("pagegroupid"), DataReader("interfaceid"), DataReader("interfacename"), DataReader("groupname"), DataReader("pageaccessid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillGroupPageDtl
        Private Function FillGroupPage(ByVal DataReader As SqlDataReader) As GroupPageCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.GroupPageCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New GroupPages(DataReader("GroupId"), DataReader("PageId"), Convert.ToInt32(DataReader("Accessid"))))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillGroupPage

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@GroupID", GroupId)
            sqlParams(1) = New SqlParameter("@PageID", PageId)
            sqlParams(2) = New SqlParameter("@accessid", AccessId)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertGroupPage", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function SaveDGP() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@groupid", GroupId)
            sqlParams(1) = New SqlParameter("@pageid", PageId)
            sqlParams(2) = New SqlParameter("@accessid", AccessId)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDefaultGroupPage", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        '********************************************************************************
        'Modify() subroutine Modify data into the table
        '********************************************************************************
        Public Function Modify() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            'sqlParams(0) = New SqlParameter("@GroupID", GroupId)
            'sqlParams(1) = New SqlParameter("@PageID", PageId)
            'sqlParams(2) = New SqlParameter("@AccessType", AccessId)
            sqlParams(0) = New SqlParameter("@grouppageid", grouppageid)
            sqlParams(1) = New SqlParameter("@accessid", AccessId)
            sqlParams(2) = New SqlParameter("@modifiedby", modifiedby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateGroupPage", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Modify
        Public Function ModifyDGP() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@pagegroupid", pagegroupid)
            sqlParams(1) = New SqlParameter("@accessid", AccessId)
            sqlParams(2) = New SqlParameter("@modifiedby", modifiedby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDefaultGroupPage", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        '********************************************************************************
        'Delete() subroutine Delete data from the table
        '********************************************************************************
        Public Function Delete() As Integer

            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@GroupID", GroupId)
            sqlParams(1) = New SqlParameter("@PageID", PageId)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteGroupPage", sqlParams)
            RetValue = sqlParams(2).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Delete

    End Class 'GroupPages
End Namespace 'SI.BusinessLogicLayer

