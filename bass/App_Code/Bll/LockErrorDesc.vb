Imports Microsoft.VisualBasic
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class LockErrorDesc
        Inherits System.ComponentModel.Component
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


        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region
        Private _errcode As String
        Public Property ErrCode() As String
            Get
                Return _errcode
            End Get
            Set(ByVal value As String)
                _errcode = value
            End Set
        End Property
        Public Function GetCenConErrorDesc() As DataSet
            Dim Query As String = Nothing
            Query = "select * from T_LockReturnCodes where parentid in (" & _
                                    "select codeid from T_LockReturnCodes where parentid = (select codeid from T_LockReturnCodes where returndesc = 'CENCON')" & _
                                        "and returndesc = 'Open Cencon Lock')"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
    End Class
End Namespace