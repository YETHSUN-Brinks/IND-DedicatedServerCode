Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Device
        Inherits System.ComponentModel.Component

        Dim _deviceid As Integer
        Dim _device As String
        Dim _networkaddress As String
        Dim _isdeleted As Integer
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
        Public Sub New(ByVal deviceid As Integer, ByVal device As String, ByVal networkaddress As String, ByVal remarks As String)
            _deviceid = deviceid
            _device = device
            _networkaddress = networkaddress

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
        Public Property deviceid() As Integer
            Get
                Return _deviceid

            End Get
            Set(ByVal Value As Integer)
                _deviceid = Value
            End Set
        End Property
        Public Property device() As String
            Get
                Return _device

            End Get
            Set(ByVal Value As String)
                _device = Value
            End Set
        End Property
        Public Property networkaddress() As String
            Get
                Return _networkaddress
            End Get
            Set(ByVal Value As String)
                _networkaddress = Value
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
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function Getdevice() As DeviceCollection

            Query = " SELECT * FROM v_device " & WhereClause & OrderBy
            Return Filldevice(GetDataReader(Query), False)
        End Function
        Public Function Getdevice(ByVal isPopulated As Boolean) As DeviceCollection

            Dim SqlQuery As String = "Select * from v_device " & WhereClause & OrderBy
            Return Filldevice(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Filldevice(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As DeviceCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DeviceCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New device(Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New device(DataReader("deviceid"), DataReader("device"), DataReader("networkaddress"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Filldevice
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@device", device)
            sqlParams(1) = New SqlParameter("@networkaddress", networkaddress)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertdevice", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue

        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@deviceid", deviceid)
            sqlParams(1) = New SqlParameter("@device", device)
            sqlParams(2) = New SqlParameter("@networkaddress", networkaddress)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updatedevice", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue


        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@deviceid", deviceid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletedevice", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace