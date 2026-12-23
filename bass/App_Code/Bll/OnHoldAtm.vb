Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class OnHoldAtm
        Inherits System.ComponentModel.Component
        Private _atmid As Integer
        Private _atmnumber As String
        Private _statusid As Integer
        Private _onholddate As String
        Private _onresumedate As String
        Private _transferdate As String
        Private _isapproved As Integer
        Private _takeoverdate As String
        Private _handedoverdate As String
        Private _flmbranchid As Integer
        Private _cashbranchid As Integer
        Private _networkid As Integer
        Private _bankid As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String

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

        'Public Sub New(ByVal atmid As Integer, ByVal atmnumber As String, ByVal statusid As Integer, ByVal onholddate As String, ByVal onresumedate As String, ByVal transferdate As String, ByVal isapproved As Integer, ByVal takeoverdate As String, ByVal handedoverdate As String, ByVal flmbranchid As Integer, ByVal cashbranchid As Integer, ByVal networkid As Integer, ByVal bankid As Integer)
        Public Sub New(ByVal atmid As Integer, ByVal atmnumber As String)
            _atmid = atmid
            _atmnumber = atmnumber
            '_statusid = statusid
            '_onholddate = onholddate
            '_onresumedate = onresumedate
            '_transferdate = transferdate
            '_isapproved = isapproved
            '_takeoverdate = takeoverdate
            '_handedoverdate = handedoverdate
            '_flmbranchid = flmbranchid
            '_cashbranchid = cashbranchid
            '_networkid = networkid
            '_bankid = bankid
        End Sub
        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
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
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property
        Public Property onholddate() As String
            Get
                Return _onholddate
            End Get
            Set(ByVal Value As String)
                _onholddate = Value
            End Set
        End Property
        Public Property onresumedate() As String
            Get
                Return _onresumedate
            End Get
            Set(ByVal Value As String)
                _onresumedate = Value
            End Set
        End Property
        Public Property transferdate() As String
            Get
                Return _transferdate
            End Get
            Set(ByVal Value As String)
                _transferdate = Value
            End Set
        End Property
        Public Property isapproved() As Integer
            Get
                Return _isapproved
            End Get
            Set(ByVal Value As Integer)
                _isapproved = Value
            End Set
        End Property
        Public Property takeoverdate() As String
            Get
                Return _takeoverdate
            End Get
            Set(ByVal Value As String)
                _takeoverdate = Value
            End Set
        End Property
        Public Property handedoverdate() As String
            Get
                Return _handedoverdate
            End Get
            Set(ByVal Value As String)
                _handedoverdate = Value
            End Set
        End Property
        Public Property flmbranchid() As Integer
            Get
                Return _flmbranchid
            End Get
            Set(ByVal Value As Integer)
                _flmbranchid = Value
            End Set
        End Property
        Public Property cashbranchid() As String
            Get
                Return _cashbranchid
            End Get
            Set(ByVal Value As String)
                _cashbranchid = Value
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

        Public Function Getonholdatm() As OnHoldAtmCollection
            'Dim SqlQuery As String = "select atmid,atmnumber from V_onholdatm  " & WhereClause & " " & OrderBy
            Dim SqlQuery As String = "select atmid,atmnumber from V_GetAtmForHold  " & WhereClause & " " & OrderBy
            Return Fill_onholdatm(GetDataReader(SqlQuery), True)
        End Function
        Public Function GetEditonholdatm() As OnHoldAtmCollection
            'Dim SqlQuery As String = "select atmid,atmnumber from V_onholdatm  " & WhereClause & " " & OrderBy
            Dim SqlQuery As String = "select atmid,atmnumber from V_GetAtmForEditHold  " & WhereClause & " " & OrderBy
            Return Fill_onholdatm(GetDataReader(SqlQuery), True)
        End Function
        Public Function GetonResumeatm() As OnHoldAtmCollection
            'Dim SqlQuery As String = "select atmid,atmnumber from V_onholdatm  " & WhereClause & " " & OrderBy
            Dim SqlQuery As String = "select atmid,atmnumber from V_GetAtmForResume  " & WhereClause & " " & OrderBy
            Return Fill_onholdatm(GetDataReader(SqlQuery), True)
        End Function
        Public Function GetEditonResumeatm() As OnHoldAtmCollection
            'Dim SqlQuery As String = "select atmid,atmnumber from V_onholdatm  " & WhereClause & " " & OrderBy
            Dim SqlQuery As String = "select atmid,atmnumber from V_GetAtmForEditResume  " & WhereClause & " " & OrderBy
            Return Fill_onholdatm(GetDataReader(SqlQuery), True)
        End Function

        Public Function Fill_onholdatm(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As OnHoldAtmCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.OnHoldAtmCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New OnHoldAtm(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New OnHoldAtm(DataReader("atmid"), DataReader("atmnumber")))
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
