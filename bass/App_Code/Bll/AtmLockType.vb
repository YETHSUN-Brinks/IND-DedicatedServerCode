
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AtmLockType
        Inherits System.ComponentModel.Component
        Private _atmid As Integer
        Private _atmlockid As Integer
        Private _isupper As string
        Private _route As Integer
        Private _flm As Integer
        Private _serial As String
        Private _remarks As String
        Private _locktypeid As Integer
        Private _locktypecode As String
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

            '   InitializeComponent()
            'Add any initialization after the InitializeComponent() call

        End Sub
        
        Public Sub New(ByVal atmlockid As Integer, ByVal atmid As Integer, ByVal isupper As Integer, ByVal locktypeid As Integer, ByVal locktypecode As String, ByVal route As Integer, ByVal flm As Integer, ByVal serial As String, ByVal remarks As String)
            _atmlockid = atmlockid
            _atmid = atmid
            _isupper = isupper
            _locktypeid = locktypeid
            _locktypecode = locktypecode
            _route = route
            _flm = flm
            _serial = serial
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


#End Region
        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
            End Set
        End Property


        Public Property isupper() As String
            Get
                Return _isupper
            End Get
            Set(ByVal Value As String)
                _isupper = Value
            End Set
        End Property

        Public Property flm() As Integer
            Get
                Return _flm
            End Get
            Set(ByVal Value As Integer)
                _flm = Value
            End Set
        End Property
        Public Property route() As Integer
            Get
                Return _route
            End Get
            Set(ByVal Value As Integer)
                _route = Value
            End Set
        End Property

        Public Property locktypeid() As Integer
            Get
                Return _locktypeid
            End Get
            Set(ByVal Value As Integer)
                _locktypeid = Value
            End Set
        End Property


        Public Property locktypecode() As String
            Get
                Return _locktypecode
            End Get
            Set(ByVal Value As String)
                _locktypecode = Value
            End Set
        End Property
        Public Property serial() As String
            Get
                Return _serial
            End Get
            Set(ByVal Value As String)
                _serial = Value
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

        Public Function GetAtmLock() As SqlDataReader
            Dim SqlQuery As String = "select atmlockid,atmid,isupper,locktypeid,locktypecode,route,flm,serial,remarks,Genration from v_atmlocktype " & WhereClause & " " & OrderBy
            Return (GetDataReader(SqlQuery))
        End Function

        Public Function FillAtmLock(ByVal DataReader As SqlDataReader) As AtmLockTypeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmLockTypeCollection
            Dim fNextResult As Boolean = True
            'If isPopulated Then itmList.Add(New AtmLockType(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmLockType(DataReader("atmlockid"), DataReader("atmid"), DataReader("isupper"), DataReader("locktypeid"), DataReader("locktypecode"), DataReader("route"), DataReader("flm"), DataReader("serial"), DataReader("remarks")))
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

    End Class
End Namespace