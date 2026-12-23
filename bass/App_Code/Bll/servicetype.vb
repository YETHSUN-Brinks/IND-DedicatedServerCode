'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/28/2005
'Modified By    : VishalSingh
'Modified On    : 09/28/2005
'Path           : /bll/servicetype.vb
'Version        : 1.0
'Description    : This is a source code file of UI branch.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class servicetype
        Inherits System.ComponentModel.Component
        Private _servicetypeid As Integer
        Private _servicetype As String
        Private _servicesubgroupid As Integer
        Private _servicesubgroup As String
        Private _servicegroupid As Integer
        Private _servicegroup As String
        Private _isdeleted As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _operator As Boolean
        Private _isamtrequired As String
        Private _isotccloserequired As String

        Private _ActivityName As String
        Private _activityid As Integer
        Private _servicetime As Integer
        Private _iscbrrequired As String
        Private _crmoperator As String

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
        Public Sub New(ByVal servicetypeid As Integer, ByVal servicetype As String, ByVal servicesubgroupid As Integer, ByVal servicesubgroup As String, ByVal servicegroupid As Integer, ByVal servicegroup As String, ByVal remarks As String, ByVal [operator] As Boolean, ByVal activityname As String, ByVal activityid As Integer, ByVal isamtrequired As Boolean, ByVal isotccloserequired As String, ByVal servicetime As Integer, iscbrrequired As String, ByVal CRM_Operator As String)
            _servicetypeid = servicetypeid
            _servicetype = servicetype
            _servicesubgroupid = servicesubgroupid
            _servicesubgroup = servicesubgroup
            _servicegroupid = servicegroupid
            _servicegroup = servicegroup
            _remarks = remarks
            _operator = [operator]
            _ActivityName = activityname
            _activityid = activityid
            _isamtrequired = isamtrequired
            _isotccloserequired = isotccloserequired
            _servicetime = servicetime
            _iscbrrequired = iscbrrequired
            _crmoperator = CRM_Operator
        End Sub
        Public Sub New(ByVal servicetypeid As Integer, ByVal servicetype As String)
            _servicetypeid = servicetypeid
            _servicetype = servicetype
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
        Public Property isCbrRequired() As String
            Get
                Return _iscbrrequired
            End Get
            Set(ByVal Value As String)
                _iscbrrequired = Value
            End Set
        End Property
        Public Property CRM_Operator() As String
            Get
                Return _crmoperator
            End Get
            Set(ByVal Value As String)
                _crmoperator = Value
            End Set
        End Property
        Public Property ActivityId() As Integer
            Get
                Return _activityid
            End Get
            Set(ByVal Value As Integer)
                _activityid = Value
            End Set
        End Property

        Public Property ActivityName() As String
            Get
                Return _ActivityName
            End Get
            Set(ByVal Value As String)
                _ActivityName = Value
            End Set
        End Property

        Public Property [Operator]() As Boolean
            Get
                Return _operator
            End Get
            Set(ByVal Value As Boolean)
                _operator = Value
            End Set
        End Property
        Public Property servicesubgroupid() As Integer
            Get
                Return _servicesubgroupid

            End Get
            Set(ByVal Value As Integer)
                _servicesubgroupid = Value
            End Set
        End Property
        Public Property servicegroupid() As Integer
            Get
                Return _servicegroupid

            End Get
            Set(ByVal Value As Integer)
                _servicegroupid = Value
            End Set
        End Property

        Public Property servicetypeid() As Integer
            Get
                Return _servicetypeid

            End Get
            Set(ByVal Value As Integer)
                _servicetypeid = Value
            End Set
        End Property
        Public Property servicegroup() As String
            Get
                Return _servicegroup

            End Get
            Set(ByVal Value As String)
                _servicegroup = Value
            End Set
        End Property
        Public Property servicesubgroup() As String
            Get
                Return _servicesubgroup

            End Get
            Set(ByVal Value As String)
                _servicesubgroup = Value
            End Set
        End Property
        Public Property servicetype() As String
            Get
                Return _servicetype

            End Get
            Set(ByVal Value As String)
                _servicetype = Value
            End Set
        End Property


        Public Property isdeleted() As String
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As String)
                _isdeleted = Value
            End Set
        End Property

        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'remarks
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
        Public Property isamtrequired() As String
            Get
                Return _isamtrequired
            End Get
            Set(ByVal Value As String)
                _isamtrequired = Value
            End Set
        End Property 'WhereClause isotccloserequired
        Public Property isotccloserequired() As String
            Get
                Return _isotccloserequired
            End Get
            Set(ByVal Value As String)
                _isotccloserequired = Value
            End Set
        End Property

        Public Property servicetime() As Integer
            Get
                Return _servicetime
            End Get
            Set(ByVal Value As Integer)
                _servicetime = Value
            End Set
        End Property
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function Getservicetype() As servicetypecollection
            Query = " select servicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,remarks,operator,activityname,activityid,isamtrequired,isotccloserequired,isnull(servicetime,0) as servicetime,iscbrrequired,isnull(CRM_Operator,0)CRM_Operator from v_servicetype " & WhereClause & OrderBy
            Return Fillservicetype(GetDataReader(Query), False)
        End Function
        Public Function Getservicetype(ByVal isPopulated As Boolean) As servicetypecollection

            Dim SqlQuery As String = "select servicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,remarks,operator,activityname,activityid,isamtrequired,isotccloserequired,isnull(servicetime,0) as servicetime,iscbrrequired,isnull(CRM_Operator,0)CRM_Operator from v_servicetype " & WhereClause & OrderBy
            Return Fillservicetype(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Getservices(ByVal isPopulated As Boolean) As servicetypecollection

            Dim SqlQuery As String = "select T_ServiceType.servicetypeid,T_ServiceType.servicetype from T_ServiceType	 " & WhereClause & OrderBy
            Return Fillservice(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function Fillservice(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As servicetypecollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New servicetype(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New servicetype(DataReader("servicetypeid"), DataReader("servicetype")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillservicetype
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillservicetype(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As servicetypecollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New servicetype(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New servicetype(DataReader("servicetypeid"), DataReader("servicetype"), DataReader("servicesubgroupid"), DataReader("servicesubgroup"), DataReader("servicegroupid"), DataReader("servicegroup"), DataReader("remarks"), DataReader("operator"), DataReader("activityname"), DataReader("activityid"), DataReader("isamtrequired"), DataReader("isotccloserequired"), DataReader("servicetime"), DataReader("iscbrrequired"), DataReader("CRM_Operator")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillservicetype
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@servicetype", servicetype)
            sqlParams(1) = New SqlParameter("@operator", [Operator])
            sqlParams(2) = New SqlParameter("@servicesubgroupid", servicesubgroupid)
            sqlParams(3) = New SqlParameter("@activityid", ActivityId)
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@servicetime", servicetime)
            sqlParams(6) = New SqlParameter("@isamtrequired", isamtrequired)
            sqlParams(7) = New SqlParameter("@isotccloserequired", isotccloserequired)
            sqlParams(8) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(9) = New SqlParameter("@iscbrrequired", isCbrRequired)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Insertservicetype", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue

        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(1) = New SqlParameter("@operator", [Operator])
            sqlParams(2) = New SqlParameter("@servicesubgroupid", servicesubgroupid)
            sqlParams(3) = New SqlParameter("@activityid", ActivityId)
            sqlParams(4) = New SqlParameter("@servicetype", servicetype)
            sqlParams(5) = New SqlParameter("@remarks", remarks)
            sqlParams(6) = New SqlParameter("@servicetime", servicetime)
            sqlParams(7) = New SqlParameter("@isamtrequired", isamtrequired)
            sqlParams(8) = New SqlParameter("@isotccloserequired", isotccloserequired)
            sqlParams(9) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(10) = New SqlParameter("@iscbrrequired", isCbrRequired)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Updateservicetype", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue


        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Deleteservicetype", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace

