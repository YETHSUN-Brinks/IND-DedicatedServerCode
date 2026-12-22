Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class Interface1
        Inherits System.ComponentModel.Component
        Private _interfaceid As Integer
        Private _interfacename As String
        Private _query As String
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
        Public Sub New(ByVal interfaceid As Integer, ByVal interfacename As String)
            _interfaceid = interfaceid
            _interfacename = interfacename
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
#Region "Property Designer"


        Public Property interfaceId() As Integer
            Get
                Return _interfaceid
            End Get
            Set(ByVal Value As Integer)
                _interfaceid = Value
            End Set
        End Property 'interfaceid
        Public Property interfaceName() As String
            Get
                Return _interfacename
            End Get
            Set(ByVal Value As String)
                _interfacename = Value
            End Set
        End Property ' Interface Name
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
#End Region
        Public Overloads Function GetInterface(ByVal IsPopulate As Boolean) As InterfaceCollection
            Query = " SELECT interfaceid,interfacename FROM T_Interface " & WhereClause & OrderBy
            Return FillInterface(GetDataReader(Query), IsPopulate)
        End Function
        Public Overloads Function GetInterface() As InterfaceCollection
            Query = " SELECT interfaceid,interfacename FROM T_Interface " & WhereClause & OrderBy
            Return FillInterface(GetDataReader(Query), False)
        End Function
        Private Function FillInterface(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As InterfaceCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.InterfaceCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Interface1(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Interface1(DataReader("interfaceid"), DataReader("interfacename")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillauthority

       
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

    End Class
End Namespace
