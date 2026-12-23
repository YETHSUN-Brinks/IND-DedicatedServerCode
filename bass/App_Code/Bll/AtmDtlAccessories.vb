Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AtmDtlAccessories
        Inherits System.ComponentModel.Component
        Private _atmdtlAssid As Integer
        Private _atmid As String
        Private _stopids As String
        Private _accessoriesid As Integer
        Private _name As String
        Private _description As String
        Private _remarks As String
        Private _atmnumber As String
        Private _branchid As String
        Private _branchname As String
        Private _WhereClause As String
        Private _OrderBy As String
        Private _addedby As String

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
        Public Property Stopids() As String
            Get
                Return _stopids
            End Get
            Set(ByVal Value As String)
                _stopids = Value
            End Set
        End Property
        Public Property Addedby() As String
            Get
                Return _addedby
            End Get
            Set(ByVal Value As String)
                _addedby = Value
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
        Public Property WhereClause() As String
            Get
                Return _WhereClause
            End Get
            Set(ByVal Value As String)
                _WhereClause = Value
            End Set
        End Property
        Public Property atmdtlAssid() As Integer
            Get
                Return _atmdtlAssid
            End Get
            Set(ByVal Value As Integer)
                _atmdtlAssid = Value
            End Set
        End Property

        Public Property atmid() As String
            Get
                Return _atmid
            End Get
            Set(ByVal Value As String)
                _atmid = Value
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

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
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
        Public Sub New(ByVal atmdtlAssid As Integer, ByVal atmid As Integer, ByVal accessoriesid As Integer, ByVal name As String, ByVal description As String, ByVal remarks As String, ByVal atmnumber As String, ByVal branchid As String, ByVal branchname As String)
            _atmdtlAssid = atmdtlAssid
            _atmid = atmid
            _accessoriesid = accessoriesid
            _name = name
            _description = description
            _remarks = remarks
            _atmnumber = atmnumber
            _branchid = branchid
            _branchname = branchname
        End Sub
        Public Function GetV_AtmDtlAccessories(ByVal isPopulated As Boolean) As AtmDtlAccessoriesCollection
            Dim SqlQuery As String = "Select atmdtlAssid,atmid,accessoriesid,name,description,remarks,atmnumber,branchid,branchname from V_AtmDtlAccessories" & WhereClause & OrderBy
            Return FillAtmDtlAccessories(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function FillAtmDtlAccessories(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmDtlAccessoriesCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmDtlAccessoriesCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmDtlAccessories(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmDtlAccessories(DataReader("atmdtlAssid"), DataReader("atmid"), DataReader("accessoriesid"), DataReader("name"), DataReader("description"), DataReader("remarks"), DataReader("atmnumber"), DataReader("branchid"), DataReader("branchname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Save() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmids", atmid)
            sqlParams(1) = New SqlParameter("@accessoriesid", accessoriesid)
            sqlParams(2) = New SqlParameter("@addedby", Addedby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAtmDtlAccessories", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function SaveStop() As Integer
            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopids", Stopids)
            sqlParams(1) = New SqlParameter("@accessoriesid", accessoriesid)
            sqlParams(2) = New SqlParameter("@addedby", Addedby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertStopDtlAccessories", sqlParams)
            RetValue = sqlParams(3).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Delete() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmdtlids", atmid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeletetAtmDtlAccessories", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function
    End Class
End Namespace
