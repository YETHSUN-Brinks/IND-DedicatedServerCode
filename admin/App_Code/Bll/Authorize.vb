Imports System.Data
Imports System.Data.SqlClient

Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class Authorize
        Inherits System.ComponentModel.Component
        Dim _pagename As String
        Dim _accesstype, _groupid As Integer
        Dim _username As String
        Dim _connectionstring As String

        Public Property PageName() As String
            Get
                Return _pagename
            End Get
            Set(ByVal Value As String)
                _pagename = Value
            End Set
        End Property 'PageName

        Public Property AccessType() As Integer
            Get
                Return _accesstype
            End Get
            Set(ByVal Value As Integer)
                _accesstype = Value
            End Set
        End Property 'AccessType

        Public Property UserName() As String
            Get
                Return _username
            End Get
            Set(ByVal Value As String)
                _username = Value
            End Set
        End Property 'UserName
        Public Property GroupId() As Integer
            Get
                Return _groupid
            End Get
            Set(ByVal Value As Integer)
                _groupid = Value
            End Set
        End Property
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

        Public Function GetPermission() As Long

            'Dim sqlParams(3) As SqlParameter
            'Dim RetValue As Integer
            'sqlParams(0) = New SqlParameter(("@PageName"), PageName)
            'sqlParams(1) = New SqlParameter(("@groupid"), GroupId)
            'sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            'BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
            'RetValue = sqlParams(2).Value

            'sqlParams = Nothing
            'Return RetValue
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Long
            sqlParams(0) = New SqlParameter(("@PageName"), PageName)
            sqlParams(1) = New SqlParameter(("@groupid"), GroupId)
            sqlParams(2) = New SqlParameter(("@accessid"), Convert.ToInt64(0))
            sqlParams(2).Direction = ParameterDirection.Output
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.BigInt, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
            RetValue = sqlParams(2).Value
            Return RetValue
        End Function
    End Class
End Namespace

