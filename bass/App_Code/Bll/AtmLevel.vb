Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AtmLevel
        Inherits System.ComponentModel.Component
        Private _statusid As Integer
        Private _atmids As String
        Private _statusname As String
        Private _atmid As Integer
        Private _atmnumber As String
        Private _atmlevelid As Integer
        Private _locationid As Integer
        Private _atmsiteid As Integer
        Private _landmarkid As Integer
        Private _atmlevel As Integer
        Private _atmlevels As String
        Private _isdeleted As Integer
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
        'Public Sub New(ByVal timezoneid As Integer, ByVal timezone As String)
        '    _timezoneid = timezoneid
        '    _timezone = timezone

        'End Sub
        Public Sub New(ByVal atmid As Integer, ByVal locationid As Integer, ByVal landmarkid As Integer, ByVal atmsiteid As Integer, ByVal atmlevelid As Integer, ByVal atmlevel As Integer, ByVal isdeleted As Integer, ByVal atmnumber As String, ByVal statusid As Integer, ByVal statusname As String)
            _atmid = atmid
            _locationid = locationid
            _landmarkid = landmarkid
            _atmsiteid = atmsiteid
            _atmlevelid = atmlevelid
            _atmlevel = atmlevel
            _isdeleted = isdeleted
            _atmnumber = atmnumber
            _statusid = statusid
            _statusname = statusname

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
        Public Property atmsiteid() As Integer
            Get
                Return _atmsiteid
            End Get
            Set(ByVal Value As Integer)
                _atmsiteid = Value
            End Set
        End Property
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
            End Set
        End Property
        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
            End Set
        End Property
        Public Property landmarkid() As Integer
            Get
                Return _landmarkid
            End Get
            Set(ByVal Value As Integer)
                _landmarkid = Value
            End Set
        End Property
        Public Property locationid() As Integer
            Get
                Return _locationid
            End Get
            Set(ByVal Value As Integer)
                _locationid = Value
            End Set
        End Property
        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
            End Set
        End Property
        Public Property atmids() As String
            Get
                Return _atmids
            End Get
            Set(ByVal Value As String)
                _atmids = Value
            End Set
        End Property
        Public Property atmlevels() As String
            Get
                Return _atmlevels
            End Get
            Set(ByVal Value As String)
                _atmlevels = Value
            End Set
        End Property
        Public Property isdeleted() As Integer
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As Integer)
                _isdeleted = Value
            End Set
        End Property
        Public Property atmlevelid() As Integer
            Get
                Return _atmlevelid
            End Get
            Set(ByVal Value As Integer)
                _atmlevelid = Value
            End Set
        End Property
        Public Property atmlevel() As Integer
            Get
                Return _atmlevel
            End Get
            Set(ByVal Value As Integer)
                _atmlevel = Value
            End Set
        End Property

        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks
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

        Public Function GetAtmLevel() As AtmLevelCollection
            Dim SqlQuery As String = "Select atmid,atmnumber,statusid,statusname,locationid,landmarkid,atmsiteid,isdeleted,atmlevelid,atmlevel from V_AtmLevel " & WhereClause & " " & OrderBy
            Return FillAtmLevel(GetDataReader(SqlQuery), False)
        End Function

        

        Public Function FillAtmLevel(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmLevelCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmLevelCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmLevel(Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmLevel(DataReader("atmid"), DataReader("locationid"), DataReader("landmarkid"), DataReader("atmsiteid"), DataReader("atmlevelid"), DataReader("atmlevel"), DataReader("isdeleted"), DataReader("atmnumber"), DataReader("statusid"), DataReader("statusname")))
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
        Public Function SaveLevel() As Integer
            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmids", atmids)
            sqlParams(1) = New SqlParameter("@atmlevels", atmlevels)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertLevel", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmid", atmid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteAtmLevel", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
     
    End Class
End Namespace