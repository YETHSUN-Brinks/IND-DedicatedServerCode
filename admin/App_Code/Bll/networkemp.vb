Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class networkemp
        Inherits System.ComponentModel.Component
        Private _networkempid As Integer
        Private _networkid As Integer
        Private _statusid As Integer
        Private _networkname As String
        Private _customerid As Integer
        Private _customername As String
        Private _networkempname As String
        Private _isverbalok As String
        Private _statusname As String
        Private _isdeleted As String
        Private _telephone As String
        Private _emailid As String
        Private _cellnumber As String
        Private _remarks As String
        Private _networkempcode As String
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
        Public Sub New(ByVal networkempid As Integer, ByVal networkid As Integer, ByVal networkname As String, ByVal networkempname As String, ByVal telephone As String, ByVal cellnumber As String, ByVal emailid As String, ByVal statusid As Integer, ByVal statusname As String, ByVal Remarks As String, ByVal networkempcode As String)
            _networkempid = networkempid
            _networkid = networkid
            _networkname = networkname
            _networkempname = networkempname
            '_isverbalok = isverbalok
            _telephone = telephone
            _cellnumber = cellnumber
            _emailid = emailid
            _statusid = statusid
            _statusname = statusname
            _remarks = Remarks
            _networkempcode = networkempcode

        End Sub
        Public Sub New(ByVal netwokid As Integer, ByVal networkname As String, ByVal customerid As Integer, ByVal customername As String)
            _networkid = networkid
            _networkname = networkname
            _customerid = customerid
            _customername = customername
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

        Public Property networkempid() As Integer
            Get
                Return _networkempid
            End Get
            Set(ByVal Value As Integer)
                _networkempid = Value
            End Set
        End Property
        Public Property networkid() As Integer
            Get
                Return _networkid
            End Get
            Set(ByVal Value As Integer)
                _networkid = Value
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
        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property
        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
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
        Public Property telephone() As String
            Get
                Return _telephone
            End Get
            Set(ByVal Value As String)
                _telephone = Value
            End Set
        End Property
        Public Property isverbalok() As String
            Get
                Return _isverbalok
            End Get
            Set(ByVal Value As String)
                _isverbalok = Value
            End Set
        End Property
        Public Property cellnumber() As String
            Get
                Return _cellnumber
            End Get
            Set(ByVal Value As String)
                _cellnumber = Value
            End Set
        End Property
        Public Property emailid() As String
            Get
                Return _emailid
            End Get
            Set(ByVal Value As String)
                _emailid = Value
            End Set
        End Property
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property
        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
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
        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks
        Public Property networkempcode() As String
            Get
                Return _networkempcode

            End Get
            Set(ByVal Value As String)
                _networkempcode = Value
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
        Public Function Getnetworkemp() As networkempCollection

            Query = "Select networkempid,networkid,networkname,networkempname,telephone,cellnumber,emailid,statusid,statusname,Remarks,networkempcode from v_networkemp " & WhereClause & OrderBy
            Return Fillnetworkemp(GetDataReader(Query), False)
        End Function
        Public Function GetnetworkCustomer(ByVal isPopulated As Boolean) As networkempCollection

            Query = "Select networkid,networkname,customername,customerid from V_SwitchCustomers " & WhereClause & OrderBy
            Return FillnetworkCustomer(GetDataReader(Query), isPopulated)
        End Function

        Public Function Getnetworkemp(ByVal isPopulated As Boolean) As networkempCollection

            Dim SqlQuery As String = "Select networkempid,networkid,networkname,networkempname,telephone,cellnumber,emailid,statusid,statusname,Remarks,networkempcode from v_networkemp " & WhereClause & OrderBy
            Return Fillnetworkemp(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillnetworkemp(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As networkempCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.networkempCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New networkemp(Nothing, Nothing, "--Select--", "--Select", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New networkemp(DataReader("networkempid"), DataReader("networkid"), DataReader("networkname"), DataReader("networkempname"), DataReader("telephone"), DataReader("cellnumber"), DataReader("emailid"), DataReader("statusid"), DataReader("statusname"), DataReader("remarks"), DataReader("networkempcode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetworkemp

        Private Function FillnetworkCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As networkempCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.networkempCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New networkemp(Nothing, "--Select--", Nothing, "--Select"))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New networkemp(DataReader("networkid"), DataReader("networkname"), DataReader("customerid"), DataReader("customername")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkid", networkid) ' networkid)
            sqlParams(1) = New SqlParameter("@networkempcode", networkempcode)
            sqlParams(2) = New SqlParameter("@networkempname", networkempname)
            sqlParams(3) = New SqlParameter("@telephone", telephone)
            sqlParams(4) = New SqlParameter("@cellnumber", cellnumber)
            sqlParams(5) = New SqlParameter("@emailid", emailid)
            sqlParams(6) = New SqlParameter("@statusid", statusid)
            sqlParams(7) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(8) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertnetworkemp", sqlParams)
            RetValue = sqlParams(9).Value

            sqlParams = Nothing
            Return RetValue

        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkempid", networkempid)
            sqlParams(1) = New SqlParameter("@networkid", networkid) ')networkid)
            sqlParams(2) = New SqlParameter("@networkempcode", networkempcode)
            sqlParams(3) = New SqlParameter("@networkempname", networkempname)
            sqlParams(4) = New SqlParameter("@telephone", telephone)
            sqlParams(5) = New SqlParameter("@cellnumber", cellnumber)
            sqlParams(6) = New SqlParameter("@emailid", emailid)
            sqlParams(7) = New SqlParameter("@statusid", statusid)
            sqlParams(8) = New SqlParameter("@remarks", Remarks)
            sqlParams(9) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updatenetworkemp", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@networkempid", networkempid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Deletenetworkemp", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace