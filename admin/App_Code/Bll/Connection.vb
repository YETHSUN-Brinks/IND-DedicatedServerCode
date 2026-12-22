'*******************************************************************
'Created By : ShamshulArphin
'Created On : 11/22/2003
'Copyright  : Brinks Arya India Pvt. Ltd.
'Version    : 1.0
'Path       : /bll/Connection.vb
'Description: Exposes Connection object on reaquest
'   Input Parameter:
'               ConnectionString as String
'   Ouput Parameter:
'               Connection as SqlConnection
'*******************************************************************

Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlConnection

Namespace Admin.BrinksArya.DataConnectionlayer
    Public Class Connection
        Inherits System.ComponentModel.Component
        Private _connectionString As String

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

        End Sub 'New

        Public Sub New(ByVal ConnectionString As String)
            _connectionString = ConnectionString
        End Sub 'New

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

        Public Property ConnectionString() As String
            Get
                Return _connectionString
            End Get
            Set(ByVal Value As String)
                _connectionString = Value
            End Set
        End Property 'ConnectionString


        '****************************************************
        'OpenConnection() functions open the Connections and
        'returns it 
        '****************************************************
        Public Function OpenConnection() As Boolean
            Dim ObjConn As New SqlClient.SqlConnection
            ObjConn.ConnectionString = ConnectionString
            ObjConn.Open()
            If ObjConn.State = ConnectionState.Open Then
                ObjConn.Close()
                Return True
            Else
                Return False
            End If
        End Function 'OpenConnection

    End Class 'Connection
End Namespace 'BrinksArya.DataConnectionlayer

