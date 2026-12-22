Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class NetworkContact
        Inherits System.ComponentModel.Component
        Private _networkcontactid As Integer
        Private _networkid As String
        Private _contactperson As String
        Private _mobile As String
        Private _telephone As String
        Private _email As String
        Private _address1 As String
        Private _cityid As Integer
        Private _stateid As Integer
        Private _statename As String
        Private _pincode As String
        Private _remarks As String
        Private _cityname As String
        Private _networkname As String
        Private _zonename As String
        Private _countryname As String
        Private _countryid As Integer
        Private _zoneid As Integer
        Private _fax As String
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
        Public Sub New(ByVal networkcontactid As Integer, ByVal networkid As Integer, ByVal contactperson As String, ByVal mobile As String, ByVal telephone As String, ByVal email As String, ByVal address1 As String, ByVal cityid As Integer, ByVal pincode As String, ByVal remarks As String, ByVal cityname As String, ByVal networkname As String, ByVal statename As String, ByVal zonename As String, ByVal countryname As String, ByVal countryid As Integer, ByVal stateid As Integer, ByVal fax As String, ByVal zoneid As Integer)
            _networkcontactid = networkcontactid
            _networkid = networkid
            _contactperson = contactperson
            _mobile = mobile
            _telephone = telephone
            _email = email
            _address1 = address1
            _cityid = cityid
            _pincode = pincode
            _remarks = remarks
            _cityname = cityname
            _networkname = networkname
            _statename = statename
            _zonename = zonename
            _countryname = countryname
            _countryid = countryid
            _stateid = stateid
            _fax = fax
            _zoneid = zoneid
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

        Public Property networkcontactid() As Integer
            Get
                Return _networkcontactid

            End Get
            Set(ByVal Value As Integer)
                _networkcontactid = Value
            End Set
        End Property
        Public Property networkid() As String
            Get
                Return _networkid

            End Get
            Set(ByVal Value As String)
                _networkid = Value
            End Set
        End Property
        Public Property contactperson() As String
            Get
                Return _contactperson

            End Get
            Set(ByVal Value As String)
                _contactperson = Value
            End Set
        End Property
        'Public Property mobile() As String
        '    Get
        '        Return _mobile

        '    End Get
        '    Set(ByVal Value As String)
        '        _mobile = Value
        '    End Set
        'End Property
        Public Property telephone() As String
            Get
                Return _telephone

            End Get
            Set(ByVal Value As String)
                _telephone = Value
            End Set
        End Property
        Public Property email() As String
            Get
                Return _email

            End Get
            Set(ByVal Value As String)
                _email = Value
            End Set
        End Property
        Public Property address1() As String
            Get
                Return _address1
            End Get
            Set(ByVal Value As String)
                _address1 = Value
            End Set
        End Property
        Public Property cityid() As Integer
            Get
                Return _cityid

            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property
        Public Property zoneid() As Integer
            Get
                Return _zoneid

            End Get
            Set(ByVal Value As Integer)
                _zoneid = Value
            End Set
        End Property
        Public Property stateid() As Integer
            Get
                Return _stateid

            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property
        Public Property statename() As String
            Get
                Return _statename

            End Get
            Set(ByVal Value As String)
                _statename = Value
            End Set
        End Property
        Public Property mobile() As String
            Get
                Return _mobile

            End Get
            Set(ByVal Value As String)
                _mobile = Value
            End Set
        End Property
        'Public Property stateid() As Integer
        '    Get
        '        Return _stateid

        '    End Get
        '    Set(ByVal Value As Integer)
        '        _stateid = Value
        '    End Set
        'End Property
        Public Property pincode() As String
            Get
                Return _pincode

            End Get
            Set(ByVal Value As String)
                _pincode = Value
            End Set
        End Property
        'Public Property networkname() As String
        '    Get
        '        Return _networkname

        '    End Get
        '    Set(ByVal Value As String)
        '        _networkname = Value
        '    End Set
        'End Property
        Public Property zonename() As String
            Get
                Return _zonename
            End Get
            Set(ByVal Value As String)
                _zonename = Value
            End Set
        End Property
        Public Property cityname() As String
            Get
                Return _cityname

            End Get
            Set(ByVal Value As String)
                _cityname = Value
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
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'remarks
        Public Property countryId() As Integer
            Get
                Return _countryid
            End Get
            Set(ByVal Value As Integer)
                _countryid = Value
            End Set
        End Property 'countryid

        Public Property countryname() As String
            Get
                Return _countryname
            End Get
            Set(ByVal Value As String)
                _countryname = Value
            End Set
        End Property 'countryname
        Public Property fax() As String
            Get
                Return _fax
            End Get
            Set(ByVal Value As String)
                _fax = Value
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
        Public Property ModifiedBy() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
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
        Public Function Getnetworkcontact() As SwitchContactCollection
            Dim SqlQuery As String = "select networkcontactid,networkid,contactperson,mobile,telephone,email,address1,cityid,pincode,remarks,cityname,networkname,statename,zonename,countryname,countryid,stateid,fax,zoneid from V_NetworkContact " & WhereClause & OrderBy
            Return Fillnetworkcontact(GetDataReader(SqlQuery), False)
        End Function
        Public Function Getnetworkcontact(ByVal isPopulated As Boolean) As SwitchContactCollection
            Dim SqlQuery As String = "select networkcontactid,networkid,contactperson,mobile,telephone,email,address1,cityid,pincode,remarks,cityname,networkname,statename,zonename,countryname,countryid,stateid,fax,zoneid from V_NetworkContact " & WhereClause & OrderBy
            Return Fillnetworkcontact(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function Fillnetworkcontact(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As SwitchContactCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.SwitchContactCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New NetworkContact(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New NetworkContact(DataReader("networkcontactid"), DataReader("networkid"), DataReader("contactperson"), DataReader("mobile"), DataReader("telephone"), DataReader("email"), DataReader("address1"), DataReader("cityid"), DataReader("pincode"), DataReader("remarks"), DataReader("cityname"), DataReader("networkname"), DataReader("statename"), DataReader("zonename"), DataReader("countryname"), DataReader("countryid"), DataReader("stateid"), DataReader("fax"), DataReader("zoneid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkid", networkid)
            sqlParams(1) = New SqlParameter("@contactperson", contactperson)
            sqlParams(2) = New SqlParameter("@mobile", mobile)
            sqlParams(3) = New SqlParameter("@telephone", telephone)
            sqlParams(4) = New SqlParameter("@email", email)
            sqlParams(5) = New SqlParameter("@address1", address1)
            sqlParams(6) = New SqlParameter("@cityid", cityid)
            sqlParams(7) = New SqlParameter("@pincode", pincode)
            sqlParams(8) = New SqlParameter("@fax", fax)
            sqlParams(9) = New SqlParameter("@remarks", remarks)
            sqlParams(10) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertnetworkcontact", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkcontactid", networkcontactid)
            sqlParams(1) = New SqlParameter("@networkid", networkid)
            sqlParams(2) = New SqlParameter("@contactperson", contactperson)
            sqlParams(3) = New SqlParameter("@mobile", mobile)
            sqlParams(4) = New SqlParameter("@telephone", telephone)
            sqlParams(5) = New SqlParameter("@email", email)
            sqlParams(6) = New SqlParameter("@address1", address1)
            sqlParams(7) = New SqlParameter("@cityid", cityid)
            sqlParams(8) = New SqlParameter("@pincode", pincode)
            sqlParams(9) = New SqlParameter("@fax", fax)
            sqlParams(10) = New SqlParameter("@remarks", remarks)
            sqlParams(11) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updatenetworkcontact", sqlParams)
            RetValue = sqlParams(12).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@networkcontactid", networkcontactid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Deletenetworkcontact", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace