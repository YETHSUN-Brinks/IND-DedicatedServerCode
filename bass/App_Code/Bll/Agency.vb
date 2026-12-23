Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Agency

        Inherits System.ComponentModel.Component
        Private _agencyid As Integer
        Private _agencyname As String
        Private _agencycode As String
        Private _agencytype As String
        Private _address As String
        Private _pincode As Integer
        Private _phone As String
        Private _branchid As Integer
        Private _allocatedon As Date
        Private _batch As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _flag As Integer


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
        Public Sub New(ByVal agencyid As Integer, ByVal agencyname As String)
            _agencyid = agencyid
            _agencyname = agencyname
        End Sub

        'Public Sub New(ByVal agencyid As Integer, ByVal agencyname As String)
        '    _agencyid = agencyid
        '    _agencyname = agencyname
        'End Sub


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

        Public Property AgencyId() As Integer
            Get
                Return _agencyid
            End Get
            Set(ByVal Value As Integer)
                _agencyid = Value
            End Set
        End Property 'AgencyId
        Public Property AgencyName() As String
            Get
                Return _agencyname
            End Get
            Set(ByVal Value As String)
                _agencyname = Value
            End Set
        End Property 'AgencyName
        Public Property AgencyCode() As String
            Get
                Return _agencycode
            End Get
            Set(ByVal Value As String)
                _agencycode = Value
            End Set
        End Property 'AgencyCode
        Public Property AgencyType() As String
            Get
                Return _agencytype
            End Get
            Set(ByVal Value As String)
                _agencytype = Value
            End Set
        End Property 'AgencyType
        Public Property Address() As String
            Get
                Return _address
            End Get
            Set(ByVal Value As String)
                _address = Value
            End Set
        End Property 'Address 
        Public Property Pincode() As Integer
            Get
                Return _pincode
            End Get
            Set(ByVal Value As Integer)
                _pincode = Value
            End Set
        End Property 'Pincode  
        Public Property Phone() As String
            Get
                Return _phone
            End Get
            Set(ByVal Value As String)
                _phone = Value
            End Set
        End Property 'Phone 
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
        End Property
        Public Property Branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'Branchid

        Public Property Allocatedon() As Date
            Get
                Return _allocatedon
            End Get
            Set(ByVal Value As Date)
                _allocatedon = Value
            End Set
        End Property 'Allocatedon
        Public Property Batch() As Integer
            Get
                Return _batch
            End Get
            Set(ByVal Value As Integer)
                _batch = Value
            End Set
        End Property 'Batch

        Public Property Flag() As Integer
            Get
                Return _flag
            End Get
            Set(ByVal Value As Integer)
                _flag = Value
            End Set
        End Property 'Flag
        Public Function GetAgency() As DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            OrderBy = " order by agencyname "
            Dim cmd As SqlCommand = New SqlCommand("select * from T_Agency" & WhereClause & " " & OrderBy, conn)
            cmd.CommandType = CommandType.Text
            Dim adopter As New SqlDataAdapter(cmd)
            Dim dTable As New DataTable()
            Try
                adopter.Fill(dTable)
            Catch ex As Exception
                Throw ex
            Finally
                adopter.Dispose()
                cmd.Dispose()
                conn.Dispose()
            End Try
            Return dTable
        End Function
        Public Function GetAgencyEmp() As DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("select employeeid , fname + ' ' + lname as employeename from V_Employee " & WhereClause & " " & OrderBy, conn)
            cmd.CommandType = CommandType.Text
            Dim adopter As New SqlDataAdapter(cmd)
            Dim dTable As New DataTable()
            Try
                adopter.Fill(dTable)
            Catch ex As Exception
                Throw ex
            Finally
                adopter.Dispose()
                cmd.Dispose()
                conn.Dispose()
            End Try
            Return dTable
        End Function

        Public Function GetBranch() As DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("select * from V_Branch" & WhereClause & " " & OrderBy, conn)
            cmd.CommandType = CommandType.Text
            Dim adopter As New SqlDataAdapter(cmd)
            Dim dTable As New DataTable()
            Try
                adopter.Fill(dTable)
            Catch ex As Exception
                Throw ex
            Finally
                adopter.Dispose()
                cmd.Dispose()
                conn.Dispose()
            End Try
            Return dTable
        End Function
        Public Function GetBillingCust() As DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("select distinct c.billtocustomerid,c.billtocustomer from T_Atm a inner join t_branch b on a.flmbranchid=b.branchid inner join T_BillToCustomer c on a.billtocustomerid=c.billtocustomerid" & WhereClause & " " & OrderBy, conn)
            cmd.CommandType = CommandType.Text
            Dim adopter As New SqlDataAdapter(cmd)
            Dim dTable As New DataTable()
            Try
                adopter.Fill(dTable)
            Catch ex As Exception
                Throw ex
            Finally
                adopter.Dispose()
                cmd.Dispose()
                conn.Dispose()
            End Try
            Return dTable
        End Function
        Public Function GetCust() As DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("select distinct c.customerid,c.customername from T_Atm a inner join t_branch b on a.flmbranchid=b.branchid inner join T_Customer c on a.bankid=c.customerid" & WhereClause & " " & OrderBy, conn)
            cmd.CommandType = CommandType.Text
            Dim adopter As New SqlDataAdapter(cmd)
            Dim dTable As New DataTable()
            Try
                adopter.Fill(dTable)
            Catch ex As Exception
                Throw ex
            Finally
                adopter.Dispose()
                cmd.Dispose()
                conn.Dispose()
            End Try
            Return dTable
        End Function
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@agencyid", AgencyId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteAgency", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Save() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@agencyname", AgencyName)
            sqlParams(1) = New SqlParameter("@agencycode", AgencyCode)
            sqlParams(2) = New SqlParameter("@agencytype", AgencyType)
            sqlParams(3) = New SqlParameter("@address", Address)
            sqlParams(4) = New SqlParameter("@pincode", Pincode)
            sqlParams(5) = New SqlParameter("@phoneno", Phone)
            sqlParams(6) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAgency", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Edit() As Integer
            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@agencyid", AgencyId)
            sqlParams(1) = New SqlParameter("@agencyname", AgencyName)
            sqlParams(2) = New SqlParameter("@agencycode", AgencyCode)
            sqlParams(3) = New SqlParameter("@agencytype", AgencyType)
            sqlParams(4) = New SqlParameter("@address", Address)
            sqlParams(5) = New SqlParameter("@pincode", Pincode)
            sqlParams(6) = New SqlParameter("@phoneno", Phone)
            sqlParams(7) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAgency", sqlParams)
            RetValue = sqlParams(8).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function AllocateATMByBranch() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@agencyid", AgencyId)
            sqlParams(1) = New SqlParameter("@branchid", Branchid)
            sqlParams(2) = New SqlParameter("@allocatedon", Allocatedon)
            sqlParams(3) = New SqlParameter("@flag", Flag)
            sqlParams(4) = New SqlParameter("@batch", Batch)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)

            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Agency_ATM_Allocation", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
    End Class

End Namespace

