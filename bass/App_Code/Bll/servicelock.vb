Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class servicelock
        Inherits System.ComponentModel.Component
        Private _servicelockid As String
        Private _interfaceid As Integer
        Private _interfacename As String
        Private _servicetypeid As String
        Private _servicetype As String
        Private _remarks As String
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
        Public Sub New(ByVal servicelockid As String, ByVal interfaceid As Integer, ByVal interfacename As String, ByVal servicetypeid As String, ByVal servicetype As String, ByVal remarks As String)
            _servicelockid = servicelockid
            _interfaceid = interfaceid
            _interfacename = interfacename
            _servicetypeid = servicetypeid
            _servicetype = servicetype
            _remarks = remarks
        End Sub
        Public Sub New(ByVal interfaceid As Integer, ByVal interfacename As String)
            _interfaceid = interfaceid
            _interfacename = interfacename
        End Sub
        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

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

        Public Property servicelockid() As String
            Get
                Return _servicelockid
            End Get
            Set(ByVal Value As String)
                _servicelockid = Value
            End Set
        End Property

        Public Property interfaceid() As Integer
            Get
                Return _interfaceid
            End Get
            Set(ByVal Value As Integer)
                _interfaceid = Value
            End Set
        End Property

        Public Property interfacename() As String
            Get
                Return _interfacename
            End Get
            Set(ByVal Value As String)
                _interfacename = Value
            End Set
        End Property

        Public Property servicetypeid() As String
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As String)
                _servicetypeid = Value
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
        Public Function GetServiceLock(ByVal isPopulated As Boolean) As ServiceLockCollections
            Dim SqlQuery As String = " Select servicelockid,interfaceid,interfacename,servicetypeid,servicetype,remarks from V_ServiceLock " & WhereClause & OrderBy
            Return FillServiceLock(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetDistServiceLock(ByVal isPopulated As Boolean) As ServiceLockCollections
            Dim SqlQuery As String = " select distinct interfaceid,interfacename  from v_servicelock " & WhereClause & OrderBy
            Return FilldistServiceLock(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillServiceLock(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As ServiceLockCollections
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ServiceLockCollections
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New servicelock(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New servicelock(DataReader("servicelockid"), DataReader("interfaceid"), DataReader("interfacename"), DataReader("servicetypeid"), DataReader("servicetype"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function FilldistServiceLock(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As ServiceLockCollections
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ServiceLockCollections
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New servicelock(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New servicelock(DataReader("interfaceid"), DataReader("interfacename")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        '********************************************************************************
        'Save() subroutine saves data into the table
        '***********
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@INTERFACEID", interfaceid)
            sqlParams(1) = New SqlParameter("@SERVICETYPEID", servicetypeid)
            sqlParams(2) = New SqlParameter("@REMARKS", remarks)
            sqlParams(3) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertServiceLock", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@SERVICELOCKID", servicelockid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteServiceLock", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace