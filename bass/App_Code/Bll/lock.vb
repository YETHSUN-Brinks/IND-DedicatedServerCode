Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class lock
        Inherits System.ComponentModel.Component
        Private _locktypeid As Integer
        Private _locktypecode As String
        Private _locktypename As String
        Private _remarks As String
        Private _addedby As String
        Private _orderby As String
        Private _where As String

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

        Public Property locktypename() As String
            Get
                Return _locktypename
            End Get
            Set(ByVal Value As String)
                _locktypename = Value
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

        Public Property addedby() As String
            Get
                Return _addedby
            End Get
            Set(ByVal Value As String)
                _addedby = Value
            End Set
        End Property
        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property

        Public Sub New(ByVal locktypeid As Integer, ByVal locktypecode As String, ByVal locktypename As String, ByVal remarks As String, ByVal addedby As String)
            _locktypeid = locktypeid
            _locktypecode = locktypecode
            _locktypename = locktypename
            _remarks = remarks
            _addedby = addedby
        End Sub
        Public Function GetT_LockType(ByVal isPopulated As Boolean) As LockTypeColloection
            Dim SqlQuery As String = "Select locktypeid,locktypecode,locktypename,remarks,addedby from V_LockType" & WhereClause & OrderBy
            Return FillT_LockType(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillT_LockType(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As LockTypeColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.LockTypeColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Lock(Nothing, Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Lock(DataReader("locktypeid"), DataReader("locktypecode"), DataReader("locktypename"), DataReader("remarks"), DataReader("addedby")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
    End Class
End Namespace