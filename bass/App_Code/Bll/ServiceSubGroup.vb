Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class ServiceSubGroup                  'Comp is used as  Component
        Inherits System.ComponentModel.Component
        Private _servicesubgroupid As Integer
        Private _servicesubgroup As String
        Private _servicegroupid As Integer
        Private _servicegroup As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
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

        Public Sub New(ByVal servicesubgroupid As Integer, ByVal servicesubgroup As String, ByVal servicegroupid As Integer, ByVal servicegroup As String, ByVal remarks As String)
            _servicesubgroupid = servicesubgroupid
            _servicesubgroup = servicesubgroup
            _servicegroupid = servicegroupid
            _servicegroup = servicegroup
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

        Public Property servicesubgroupid() As Integer
            Get
                Return _servicesubgroupid
            End Get
            Set(ByVal Value As Integer)
                _servicesubgroupid = Value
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
        Public Property servicegroupid() As Integer
            Get
                Return _servicegroupid
            End Get
            Set(ByVal Value As Integer)
                _servicegroupid = Value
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
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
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
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function Getservicesubgroup() As ServiceSubGroupCollection
            Dim SqlQuery As String = "select servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,remarks from V_servicesubgroup  " & WhereClause & " " & OrderBy
            Return Fillservicesubgroup(GetDataReader(SqlQuery), False)
        End Function
        Public Function Getservicesubgroup(ByVal isPopulated As Boolean) As ServiceSubGroupCollection
            Dim SqlQuery As String = "select servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,remarks from V_servicesubgroup  " & WhereClause & " " & OrderBy
            Return Fillservicesubgroup(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Fillservicesubgroup(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As ServiceSubGroupCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ServiceSubGroupCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New ServiceSubGroup(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New ServiceSubGroup(DataReader("servicesubgroupid"), DataReader("servicesubgroup"), DataReader("servicegroupid"), DataReader("servicegroup"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@servicesubgroup", servicesubgroup)
            sqlParams(1) = New SqlParameter("@servicegroupid", servicegroupid)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Insertservicesubgroup", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@servicesubgroupid", servicesubgroupid)
            sqlparams(1) = New SqlParameter("@servicesubgroup", servicesubgroup)
            sqlparams(2) = New SqlParameter("@servicegroupid", servicegroupid)
            sqlparams(3) = New SqlParameter("@remarks", remarks)
            sqlparams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Updateservicesubgroup", sqlparams)
            retvalue = sqlparams(5).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@servicesubgroupid", servicesubgroupid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deleteservicesubgroup", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace
