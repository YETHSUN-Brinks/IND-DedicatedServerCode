Imports System.Data
Imports System.Data.SqlClient

Namespace BASS.BrinksArya.BusinessLogicLayer


    Public Class Annexure
        Inherits System.ComponentModel.Component
        Dim _whereclause As String
        Dim _orderby As String
        Dim _annexure8id As Integer
        Dim _clientname As String
        Dim _stopaddress As String
        Dim _limit As Decimal
        Dim _isoncall As Boolean
        Dim _isfeasible As Boolean
        Dim _isbcl As Boolean
        Dim _km As Long
        Dim _solid As String
        Dim _agencylimit As Decimal
        Dim _charges As Decimal
        Dim _addedby As Integer
        Dim _modifiedby As Integer
        Dim _statusid As String
        Dim _servicetype As String
        Dim _requestdate As Date
        'Dim _modifiedfrom As String




#Region "Property"
        Public Property ServiceType() As String
            Get
                Return _servicetype
            End Get
            Set(ByVal Value As String)
                _servicetype = Value
            End Set
        End Property 'KM
        Public Property StatusID() As String
            Get
                Return _statusid
            End Get
            Set(ByVal Value As String)
                _statusid = Value
            End Set
        End Property 'KM
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property 'ModifiedBy
        Public Property Addedby() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property 'Addedby
        Public Property Charges() As Decimal
            Get
                Return _charges
            End Get
            Set(ByVal Value As Decimal)
                _charges = Value
            End Set
        End Property 'AgencyLimit
        Public Property AgencyLimit() As Decimal
            Get
                Return _agencylimit
            End Get
            Set(ByVal Value As Decimal)
                _agencylimit = Value
            End Set
        End Property 'AgencyLimit
        Public Property SolID() As String
            Get
                Return _solid
            End Get
            Set(ByVal Value As String)
                _solid = Value
            End Set
        End Property 'KM
        Public Property KM() As Long
            Get
                Return _km
            End Get
            Set(ByVal Value As Long)
                _km = Value
            End Set
        End Property 'KM
        Public Property isBCL() As Boolean
            Get
                Return _isbcl
            End Get
            Set(ByVal Value As Boolean)
                _isbcl = Value
            End Set
        End Property 'isFeasible
        Public Property isFeasible() As Boolean
            Get
                Return _isfeasible
            End Get
            Set(ByVal Value As Boolean)
                _isfeasible = Value
            End Set
        End Property 'isFeasible
        Public Property isOnCall() As Boolean
            Get
                Return _isoncall
            End Get
            Set(ByVal Value As Boolean)
                _isoncall = Value
            End Set
        End Property 'isOnCall
        Public Property Limit() As Decimal
            Get
                Return _limit
            End Get
            Set(ByVal Value As Decimal)
                _limit = Value
            End Set
        End Property 'Limit
        Public Property StopAddress() As String
            Get
                Return _stopaddress
            End Get
            Set(ByVal Value As String)
                _stopaddress = Value
            End Set
        End Property 'StopAddress
        Public Property ClientName() As String
            Get
                Return _clientname
            End Get
            Set(ByVal Value As String)
                _clientname = Value
            End Set
        End Property 'ClientName
        Public Property Annexure8ID() As Integer
            Get
                Return _annexure8id
            End Get
            Set(ByVal Value As Integer)
                _annexure8id = Value
            End Set
        End Property 'Annexure8ID
        Public Property WhereClause() As String
            Get
                Return _whereclause
            End Get
            Set(ByVal Value As String)
                _whereclause = Value
            End Set
        End Property 'WhereClause
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'Order By

        Public Property RequestDate() As Date
            Get
                Return _RequestDate
            End Get
            Set(ByVal Value As Date)
                _RequestDate = Value
            End Set
        End Property 'Order By

        Public ReadOnly Property ModifiedFrom() As String
            Get
                Return "CDP"
            End Get
        End Property
#End Region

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
        Public Function Annexure8Detail() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@whereclause", WhereClause)
            sqlParams(1) = New SqlParameter("@OrderBy", OrderBy)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_Annexure8Detail", sqlParams)
        End Function

        Public Function UpdateAnnexure8() As Integer
            Dim sqlParams(16) As SqlParameter

            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@annexure8id", Annexure8ID)
            sqlParams(1) = New SqlParameter("@clientname", ClientName)
            sqlParams(2) = New SqlParameter("@stopaddress", StopAddress)
            sqlParams(3) = New SqlParameter("@limit", Limit)
            sqlParams(4) = New SqlParameter("@isoncall", isOnCall)
            sqlParams(5) = New SqlParameter("@servicetype", ServiceType)
            sqlParams(6) = New SqlParameter("@isfeasible", isFeasible)
            sqlParams(7) = New SqlParameter("@isBCL", isBCL)
            sqlParams(8) = New SqlParameter("@km", KM)
            sqlParams(9) = New SqlParameter("@solid", SolID)
            sqlParams(10) = New SqlParameter("@agencylimit", AgencyLimit)
            sqlParams(11) = New SqlParameter("@charges", Charges)
            sqlParams(12) = New SqlParameter("@statusid", StatusID)
            sqlParams(13) = New SqlParameter("@requestdate", RequestDate)
            sqlParams(14) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(15) = New SqlParameter("@modifiedfrom", ModifiedFrom)
            sqlParams(16) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_UpdateAnnexure8", sqlParams)
            RetValue = sqlParams(16).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@annexure8id", Annexure8ID)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_DeleteAnnexure8", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Close() As Integer
            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@annexure8id", Annexure8ID)
            sqlparams(1) = New SqlParameter("@closedby", Addedby)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_CloseAnnexure8", sqlparams)
            retvalue = sqlparams(2).Value
            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
