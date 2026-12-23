
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class AtmAccessories
        Inherits System.ComponentModel.Component
        Private _accessoriesid As Integer
        Private _name As String
        Private _accessoriesgrpid As String
        Private _grpname As String
        Private _description As String
        Private _remarks As String
        Private _WhereClause As String
        Private _OrderBy As String
        Private _addedby As Integer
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
        Public Property accessoriesgrpid() As String
            Get
                Return _accessoriesgrpid
            End Get
            Set(ByVal Value As String)
                _accessoriesgrpid = Value
            End Set
        End Property

        Public Property grpname() As String
            Get
                Return _grpname
            End Get
            Set(ByVal Value As String)
                _grpname = Value
            End Set
        End Property
        Public Property addedby() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property
        Public Property accessoriesid() As Integer
            Get
                Return _accessoriesid
            End Get
            Set(ByVal Value As Integer)
                _accessoriesid = Value
            End Set
        End Property

        Public Property name() As String
            Get
                Return _name
            End Get
            Set(ByVal Value As String)
                _name = Value
            End Set
        End Property

        Public Property description() As String
            Get
                Return _description
            End Get
            Set(ByVal Value As String)
                _description = Value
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
        Public Property WhereClause() As String
            Get
                Return _WhereClause
            End Get
            Set(ByVal Value As String)
                _WhereClause = Value
            End Set
        End Property
        Public Property OrderBy() As String
            Get
                Return _OrderBy
            End Get
            Set(ByVal Value As String)
                _OrderBy = Value
            End Set
        End Property

        Public Function GetT_AtmAccessories(ByVal isPopulated As Boolean) As BrinksArya.BusinessLogicLayer.Collections.AtmAccessoriesColloection
            Dim SqlQuery As String = "Select accessoriesid,name,description,remarks,accessoriesgrpid,grpname from V_AtmAccessories " & WhereClause & OrderBy
            Return FillT_AtmAccessories(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Sub New(ByVal accessoriesid As Integer, ByVal name As String, ByVal description As String, ByVal remarks As String, ByVal accessoriesgrpid As Integer, ByVal grpname As String)
            _accessoriesid = accessoriesid
            _name = name
            _description = description
            _remarks = remarks
            _accessoriesgrpid = accessoriesgrpid
            _grpname = grpname
        End Sub
        Public Function FillT_AtmAccessories(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BrinksArya.BusinessLogicLayer.Collections.AtmAccessoriesColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmAccessoriesColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmAccessories(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmAccessories(DataReader("accessoriesid"), DataReader("name"), DataReader("description"), DataReader("remarks"), DataReader("accessoriesgrpid"), DataReader("grpname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function Save() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@name", name)
            sqlParams(1) = New SqlParameter("@accessoriesgrpid", accessoriesgrpid)
            sqlParams(2) = New SqlParameter("@description", description)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@addedby", addedby)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAtmAccessories", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Update() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@accessoriesid", accessoriesid)
            sqlParams(1) = New SqlParameter("@name", name)
            sqlParams(2) = New SqlParameter("@accessoriesgrpid", accessoriesgrpid)
            sqlParams(3) = New SqlParameter("@description", description)
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", addedby)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAtmAccessories", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@accessoriesid", accessoriesid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteAtmAccessories", sqlParams)
            RetValue = sqlParams(1).Value

            sqlParams = Nothing
            Return RetValue
        End Function
    End Class
End Namespace
