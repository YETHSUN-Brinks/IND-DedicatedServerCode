Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.HttpResponse

Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class CommonReportFunction
        Inherits System.ComponentModel.Component
        Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionstring"))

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
        Public Sub binkbanklist(ByVal chkboxlist As CheckBoxList, ByVal sql As String)

            Dim objredbank As SqlDataReader
            Dim objcmdbank As New SqlCommand
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
            objcmdbank.Connection = conn
            objcmdbank.CommandText = sql
            objredbank = objcmdbank.ExecuteReader
            chkboxlist.DataSource = objredbank
            chkboxlist.DataBind()
            objredbank.Close()
            objcmdbank.Dispose()
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Sub
          End Class
End Namespace