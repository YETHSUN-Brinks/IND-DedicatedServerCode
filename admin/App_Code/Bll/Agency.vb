Imports Microsoft.VisualBasic
Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer
Imports Admin.BrinksArya.BusinessLogicLayer.Collections

Namespace Admin.BrinksArya.BusinessLogicLayer

    Public Class Agency

        Inherits System.ComponentModel.Component
        Private _agencyid As Integer
        Private _agencyname As String
        Private _agencycode As String
        Private _agencytype As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _branchid As Integer
        Private _branchname As String
        Private _userid As Integer
        Private _username As String
        Private _userbranch As String
        Private _usertype As String
        Private _usertypeid As Integer
        Private _branchids As String
        Private _password As String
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
        Public Property BranchId() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'BranchId
        Public Property UserId() As Integer
            Get
                Return _userid
            End Get
            Set(ByVal Value As Integer)
                _userid = Value
            End Set
        End Property 'BranchId

        Public Property usertypeid() As Integer
            Get
                Return _usertypeid
            End Get
            Set(ByVal Value As Integer)
                _usertypeid = Value
            End Set
        End Property 'BranchId
        Public Property UserName() As String
            Get
                Return _username
            End Get
            Set(ByVal Value As String)
                _username = Value
            End Set
        End Property 'BranchName
        Public Property userbranch() As String
            Get
                Return _userbranch
            End Get
            Set(ByVal Value As String)
                _userbranch = Value
            End Set
        End Property 'BranchName

        Public Property branchids() As String
            Get
                Return _branchids
            End Get
            Set(ByVal Value As String)
                _branchids = Value
            End Set
        End Property 'BranchName
        Public Property password() As String
            Get
                Return _password
            End Get
            Set(ByVal Value As String)
                _password = Value
            End Set
        End Property 'BranchName    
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

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetBranchByUser() As DataTable
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("select distinct b.branchid, branchname from T_Branch b inner join T_usermst u on b.branchid=u.branchid " & WhereClause & " " & OrderBy, conn)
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

        Public Function GetAgency(ByVal isPopulated As Boolean) As AgencyCollection
            Dim sqlquery As String = "Select agencyid, agencyname, agencycode, agencytype from T_Agency " & WhereClause & OrderBy
            Return FillAgency(GetDataReader(sqlquery), isPopulated)
        End Function 'GetAgency

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Private Function FillAgency(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As AgencyCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AgencyCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Agency(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Agency(DataReader("agencyid"), DataReader("agencyname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function
    End Class

End Namespace

