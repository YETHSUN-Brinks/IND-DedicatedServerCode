Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class StopDtlAccessories
        Inherits System.ComponentModel.Component
        Private _stopdtlAssid As String
        Private _stopid As String
        Private _accessoriesid As String
        Private _accessoriesgrpid As String
        Private _name As String
        Private _description As String
        Private _remarks As String
        Private _branchid As String
        Private _branchname As String
        Private _stopname As String
        Private _stopdesc As String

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
        Public Property stopdtlAssid() As String
            Get
                Return _stopdtlAssid
            End Get
            Set(ByVal Value As String)
                _stopdtlAssid = Value
            End Set
        End Property

        Public Property stopid() As String
            Get
                Return _stopid
            End Get
            Set(ByVal Value As String)
                _stopid = Value
            End Set
        End Property

        Public Property accessoriesid() As String
            Get
                Return _accessoriesid
            End Get
            Set(ByVal Value As String)
                _accessoriesid = Value
            End Set
        End Property

        Public Property accessoriesgrpid() As String
            Get
                Return _accessoriesgrpid
            End Get
            Set(ByVal Value As String)
                _accessoriesgrpid = Value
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

        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
                _branchid = Value
            End Set
        End Property

        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property

        Public Property stopname() As String
            Get
                Return _stopname
            End Get
            Set(ByVal Value As String)
                _stopname = Value
            End Set
        End Property

        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal Value As String)
                _stopdesc = Value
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
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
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
        Public Sub New(ByVal stopdtlAssid As String, ByVal stopid As String, ByVal accessoriesid As String, ByVal accessoriesgrpid As String, ByVal name As String, ByVal description As String, ByVal remarks As String, ByVal branchid As String, ByVal branchname As String, ByVal stopname As String, ByVal stopdesc As String)
            _stopdtlAssid = stopdtlAssid
            _stopid = stopid
            _accessoriesid = accessoriesid
            _accessoriesgrpid = accessoriesgrpid
            _name = name
            _description = description
            _remarks = remarks
            _branchid = branchid
            _branchname = branchname
            _stopname = stopname
            _stopdesc = stopdesc
        End Sub
        Public Function GetStopDtlAccessories(ByVal isPopulated As Boolean) As StopDtlAccessoriesColloection
            Dim SqlQuery As String = "Select stopdtlAssid,stopid,accessoriesid,accessoriesgrpid,name,description,remarks,branchid,branchname,stopname,stopdesc from V_StopDtlAccessories " & WhereClause & OrderBy
            Return FillStopDtlAccessories(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillStopDtlAccessories(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As StopDtlAccessoriesColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopDtlAccessoriesColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New StopDtlAccessories(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New StopDtlAccessories(DataReader("stopdtlAssid"), DataReader("stopid"), DataReader("accessoriesid"), DataReader("accessoriesgrpid"), DataReader("name"), DataReader("description"), DataReader("remarks"), DataReader("branchid"), DataReader("branchname"), DataReader("stopname"), DataReader("stopdesc")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function SaveStop() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopids", stopid)
            sqlParams(1) = New SqlParameter("@accessoriesid", accessoriesid)
            sqlParams(2) = New SqlParameter("@addedby", Me.Addedby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertStopDtlAccessories", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Delete() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopdtlids", stopid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeletetStopDtlAccessories", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function
    End Class
End Namespace
