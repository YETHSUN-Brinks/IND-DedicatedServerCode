Imports BAIPL.DataAccessLayer.SqlHelper
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Imports System.Text
Imports System.Data.SqlClient
Namespace Admin
    Public Class Switch
        Inherits System.ComponentModel.Component
        Private _where As String
        Private _orderby As String
        Private _networkname As String
        Private _networkempname As String
        Private _groupname As String
        Private _networkcode As String
        Private _networkid As Integer
        Private _userid As Integer
        Private _customerids As String
        Private _username As String
        Private _unamentcode As String
        Private _userids As String
        Private _clsid As Integer
#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub
        Public Sub New( ByVal userid As Integer, ByVal username As String, ByVal networkid As Integer, ByVal networkcode As String, ByVal networkname As String, ByVal unamentcode As String)
            _userid = userid
            _username = username
            _networkid = networkid
            _networkcode = networkcode
            _networkname = networkname
            _unamentcode = unamentcode
        End Sub
        Public Sub New(ByVal userid As Integer, ByVal username As String, ByVal networkname As String, ByVal networkcode As String, ByVal networkid As Integer, ByVal groupname As String, ByVal networkempname As String)
            _userid = userid
            _username = username
            _networkname = networkname
            _networkcode = networkcode
            _networkid = networkid
            _networkempname = networkempname
            _groupname = groupname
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
#Region "Properties"
        Public Property Clsid() As Integer
            Get
                Return _clsid
            End Get
            Set(ByVal Value As Integer)
                _clsid = Value
            End Set
        End Property

        Public Property Networkid() As Integer
            Get
                Return _networkid
            End Get
            Set(ByVal Value As Integer)
                _networkid = Value
            End Set
        End Property
        Public Property Networkcode() As String
            Get
                Return _networkcode
            End Get
            Set(ByVal Value As String)
                _networkcode = Value
            End Set
        End Property

        Public Property networkname() As String
            Get
                Return _networkname
            End Get
            Set(ByVal Value As String)
                _networkname = Value
            End Set
        End Property
        Public Property networkempname() As String
            Get
                Return _networkempname
            End Get
            Set(ByVal Value As String)
                _networkempname = Value
            End Set
        End Property
        Public Property groupname() As String
            Get
                Return _groupname
            End Get
            Set(ByVal Value As String)
                _groupname = Value
            End Set
        End Property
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
        Public Property Userid() As Integer
            Get
                Return _userid
            End Get
            Set(ByVal Value As Integer)
                _userid = Value
            End Set
        End Property
        Public Property Customerids() As String
            Get
                Return _customerids
            End Get
            Set(ByVal Value As String)
                _customerids = Value
            End Set
        End Property
        Public Property Username() As String
            Get
                Return _username
            End Get
            Set(ByVal Value As String)
                _username = Value
            End Set
        End Property
        Public Property UnamentCode() As String
            Get
                Return _unamentcode
            End Get
            Set(ByVal Value As String)
                _unamentcode = Value
            End Set
        End Property
        Public Property Userids() As String
            Get
                Return _userids
            End Get
            Set(ByVal Value As String)
                _userids = Value
            End Set
        End Property
#End Region

        Public Function GetSwitch(ByVal isPopulated As Boolean) As NetworkCollection
            'Dim strQuery As String = " select networkid,networkcode,networkname from V_network "
            Dim strQuery As String = " select userid,username,networkid,networkcode,networkname,unamentcode from V_SwitchUser " & WhereClause & OrderBy
            Return FillNetwork(GetDataReader(strQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function FillNetwork(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As NetworkCollection
            Dim itmList As New NetworkCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Switch(Nothing, Nothing, Nothing, Nothing, Nothing, "---Select---"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Switch(DataReader("userid"), DataReader("username"), DataReader("networkid"), DataReader("networkcode"), DataReader("networkname"), DataReader("unamentcode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Save() As Integer
            Dim sqlparams(2) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@userid", Userid)
            sqlparams(1) = New SqlParameter("@customerids", Customerids)
            ' sqlparams(2) = New SqlParameter("@networkid", Networkid)
            sqlparams(2) = New SqlParameter("@retValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertUserCustomer", sqlparams)
            retValue = sqlparams(2).Value
            sqlparams = Nothing
            Return retValue
        End Function
        Public Function SaveUser() As Integer
            Dim sqlparams(2) As SqlParameter
            Dim retValue As Integer
            sqlparams(0) = New SqlParameter("@userids", Userids)
            sqlparams(1) = New SqlParameter("@networkid", Networkid)
            sqlparams(2) = New SqlParameter("@retValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertSwicthUser", sqlparams)
            retValue = sqlparams(2).Value
            sqlparams = Nothing
            Return retValue

        End Function
        Public Function GetCustomer() As SqlDataReader
            Dim strQuery As String = " select customerids from V_SwitchUser " & WhereClause & OrderBy
            Return GetDataReader(strQuery)
        End Function

        Public Function GetSwitchList() As NetworkCollection
            Dim strQuery As String = " select userid,username,networkname,networkcode,networkid,groupname,networkempname,groupid from V_SwitchUser " & WhereClause & OrderBy
            Return FillSwitchList(GetDataReader(strQuery))
        End Function
        Private Function FillSwitchList(ByVal datareader As SqlDataReader) As NetworkCollection
            Dim itmList As New NetworkCollection
            Dim fNextResult As Boolean = True
            '  If isPopulated Then itmList.Add(New Switch(Nothing, "---Select---"))
            Do Until Not fNextResult
                Do While datareader.Read
                    itmList.Add(New Switch(datareader("userid"), datareader("username"), datareader("networkname"), datareader("networkcode"), datareader("networkid"), datareader("groupname"), datareader("networkempname")))
                Loop
                fNextResult = datareader.NextResult
            Loop
            datareader.Close()
            datareader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetSwitchCustomer() As SqlDataReader
            'Dim strQuery As String = " select customerid,customercode,customername from V_customer " & WhereClause & OrderBy
            'Return GetDataReader(strQuery)
            Dim objComm As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlparams(0) As SqlParameter
            sqlparams(0) = New SqlParameter("@userid", Userid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetSwitchUserCustomer", sqlparams)
        End Function
        Public Function Delete() As Integer
            Dim retvalue As Integer
            Dim sqlparam(1) As SqlParameter
            Dim objComm As New BAIPL.DataAccessLayer.SqlHelper
            sqlparam(0) = New SqlParameter("@clsid", Clsid)
            sqlparam(1) = New SqlParameter("@retValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteSwitchCustomer", sqlparam)
            retvalue = sqlparam(1).Value
            sqlparam = Nothing
        End Function
    End Class
End Namespace
