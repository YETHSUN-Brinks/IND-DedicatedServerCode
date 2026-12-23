Imports System.Data.SqlClient
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Comodity
        Inherits System.ComponentModel.Component
        Private _comodityid As Integer
        Private _comodity As String
        Private _remarks As String
        Private _addedby As String
        Private _addedon As String
        Private _modifiedby As String
        Private _modifiedon As String
        Private _isdeleted As String
        Private _whereclause As String
        Private _orderby As String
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


        Public Property comodityid() As Integer
            Get
                Return _comodityid
            End Get
            Set(ByVal Value As Integer)
                _comodityid = Value
            End Set
        End Property

        Public Property comodity() As String
            Get
                Return _comodity
            End Get
            Set(ByVal Value As String)
                _comodity = Value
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

        Public Property addedon() As String
            Get
                Return _addedon
            End Get
            Set(ByVal Value As String)
                _addedon = Value
            End Set
        End Property

        Public Property modifiedby() As String
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As String)
                _modifiedby = Value
            End Set
        End Property

        Public Property modifiedon() As String
            Get
                Return _modifiedon
            End Get
            Set(ByVal Value As String)
                _modifiedon = Value
            End Set
        End Property

        Public Property isdeleted() As String
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As String)
                _isdeleted = Value
            End Set
        End Property
        Public Property WhereClause() As String
            Get
                Return _whereclause
            End Get
            Set(ByVal Value As String)
                _whereclause = Value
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
        Public Sub New(ByVal comodityid As Integer, ByVal comodity As String, ByVal remarks As String)
            _comodityid = comodityid
            _comodity = comodity
            _remarks = remarks
        End Sub

        Public Function GetV_Comodity(ByVal isPopulated As Boolean) As BrinksArya.BusinessLogicLayer.Collections.ComodityCollection
            Dim SqlQuery As String = "Select comodityid,comodity,remarks from v_commodity " & WhereClause & OrderBy
            Return FillV_Comodity(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillV_Comodity(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BrinksArya.BusinessLogicLayer.Collections.ComodityCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ComodityCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Comodity(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Comodity(DataReader("comodityid"), DataReader("comodity"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@commodity", comodity)
            sqlParams(1) = New SqlParameter("@remarks", remarks)
            sqlParams(2) = New SqlParameter("@addedby", addedby)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCommodity", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@commodityid", comodityid)
            sqlParams(1) = New SqlParameter("@commodity", comodity)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", addedby)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateCommodity", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Delete() As Integer
            Dim obj As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlparam(1) As SqlParameter
            Dim RetValue As Integer
            sqlparam(0) = New SqlParameter("@Commodityid", comodityid)
            sqlparam(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCommodity", sqlparam)
            RetValue = sqlparam(1).Value
            Return RetValue
        End Function
    End Class
End Namespace
