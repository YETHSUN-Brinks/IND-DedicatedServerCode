Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class branchemployees
        Inherits System.ComponentModel.Component
        Private _employeeid As String
        Private _employeetypeid As String
        Private _branchid As String
        Private _employeecode As String
        Private _fname As String
        Private _lname As String
        Private _statusid As String
        Private _remarks As String
        Private _employeetype As String
        Private _branchcode As String
        Private _branchname As String
        Private _statusname As String
        Private _personalno As String
        Private _mname As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _isapproved As Integer
        Private _approvedby As Integer
        Private _isrejected As Integer
        Private _isrejectedid As Integer
        Private _rejectedreason As String
        Private _firstname As String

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
        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal rejectedreason As String)
            _employeeid = employeeid
            _employeetypeid = employeetypeid
            _branchid = branchid
            _employeecode = employeecode
            _fname = fname
            _lname = lname
            _statusid = statusid
            _remarks = remarks
            _employeetype = employeetype
            _branchcode = branchcode
            _branchname = branchname
            _statusname = statusname
            _personalno = personalno
            _mname = mname
            _isapproved = IIf(isapproved, 1, 0)
            _isrejected = IIf(isrejected, 1, 0)
            _isrejectedid = isrejectedid
            _rejectedreason = rejectedreason
        End Sub
        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal branchid As Integer, ByVal employeecode As String, ByVal fname As String, ByVal lname As String, ByVal statusid As Integer, ByVal remarks As String, ByVal employeetype As String, ByVal branchcode As String, ByVal branchname As String, ByVal statusname As String, ByVal personalno As String, ByVal mname As String, ByVal isapproved As Integer, ByVal isrejected As Integer, ByVal isrejectedid As Integer, ByVal firstname As String, ByVal approvedby As Integer)
            _employeeid = employeeid
            _employeetypeid = employeetypeid
            _branchid = branchid
            _employeecode = employeecode
            _fname = fname
            _lname = lname
            _statusid = statusid
            _remarks = remarks
            _employeetype = employeetype
            _branchcode = branchcode
            _branchname = branchname
            _statusname = statusname
            _personalno = personalno
            _mname = mname
            _isapproved = IIf(isapproved, 1, 0)
            _isrejected = IIf(isrejected, 1, 0)
            _isrejectedid = isrejectedid
            _firstname = firstname
            _approvedby = approvedby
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
        Public Property firstname() As String
            Get
                Return _firstname
            End Get
            Set(ByVal Value As String)
                _firstname = Value
            End Set
        End Property
        Public Property rejectedreason() As String
            Get
                Return _rejectedreason
            End Get
            Set(ByVal Value As String)
                _rejectedreason = Value
            End Set
        End Property

        Public Property isrejectedid() As Integer
            Get
                Return _isrejectedid
            End Get
            Set(ByVal Value As Integer)
                _isrejectedid = Value
            End Set
        End Property
        Public Property isrejected() As Integer
            Get
                Return _isrejected
            End Get
            Set(ByVal Value As Integer)
                _isrejected = Value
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
        Public Property isapproved() As Integer
            Get
                Return _isapproved
            End Get
            Set(ByVal Value As Integer)
                _isapproved = Value
            End Set
        End Property
        Public Property approvedby() As Integer
            Get
                Return _approvedby
            End Get
            Set(ByVal Value As Integer)
                _approvedby = Value
            End Set
        End Property
        Public Property employeeid() As Integer
            Get
                Return _employeeid
            End Get
            Set(ByVal Value As Integer)
                _employeeid = Value
            End Set
        End Property

        Public Property employeetypeid() As String
            Get
                Return _employeetypeid
            End Get
            Set(ByVal Value As String)
                _employeetypeid = Value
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


        Public Property employeecode() As String
            Get
                Return _employeecode
            End Get
            Set(ByVal Value As String)
                _employeecode = Value
            End Set
        End Property
        Public Property fname() As String
            Get
                Return _fname
            End Get
            Set(ByVal Value As String)
                _fname = Value
            End Set
        End Property
        Public Property mname() As String
            Get
                Return _mname
            End Get
            Set(ByVal Value As String)
                _mname = Value
            End Set
        End Property

        Public Property lname() As String
            Get
                Return _lname
            End Get
            Set(ByVal Value As String)
                _lname = Value
            End Set
        End Property
        Public Property statusid() As String
            Get
                Return _statusid
            End Get
            Set(ByVal Value As String)
                _statusid = Value
            End Set
        End Property
        Public Property employeetype() As String
            Get
                Return _employeetype
            End Get
            Set(ByVal Value As String)
                _employeetype = Value
            End Set
        End Property

        Public Property branchcode() As String
            Get
                Return _branchcode
            End Get
            Set(ByVal Value As String)
                _branchcode = Value
            End Set
        End Property
        Public Property branchemployeesname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property
        Public Property personalno() As String
            Get
                Return _personalno
            End Get
            Set(ByVal Value As String)
                _personalno = Value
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

        Public Function GetEmpDriver(ByVal isPopulated As Boolean) As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby from V_EmployeeDriver " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpGunman(ByVal isPopulated As Boolean) As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby from V_EmployeeGunman " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpLoader(ByVal isPopulated As Boolean) As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby from V_EmployeeLoader " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), isPopulated)
        End Function 'Getbranchemployees


        Public Function GetEmpRejected() As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,rejectedreason from V_EmpRejected " & WhereClause & OrderBy
            Return FillEmpRejected(GetDataReader(Query), False)
        End Function 'Getbranchemployees
        Public Function Getbranchemployees() As branchemployeesCollection
            Query = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby from V_Employee " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(Query), False)
        End Function 'Getbranchemployees
        Public Function Getbranchemployees(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid,firstname,approvedby from V_Employee " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees
        Public Function GetEmpForPin(ByVal isPopulated As Boolean) As branchemployeesCollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,branchid,employeecode,fname,lname,statusid,remarks,employeetype,branchcode,branchname,statusname,personalno,mname,isapproved,isrejected,isrejectedid  from V_EmpPin " & WhereClause & OrderBy
            Return Fillemployee(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranchemployees

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Private Function Fillemployee(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("employeeid"), DataReader("employeetypeid"), DataReader("branchid"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("statusid"), DataReader("remarks"), DataReader("employeetype"), DataReader("branchcode"), DataReader("branchname"), DataReader("statusname"), DataReader("personalno"), DataReader("mname"), DataReader("isapproved"), DataReader("isrejected"), DataReader("isrejectedid"), DataReader("firstname"), DataReader("approvedby")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees
        Private Function FillEmpRejected(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As branchemployeesCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New branchemployees(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New branchemployees(DataReader("employeeid"), DataReader("employeetypeid"), DataReader("branchid"), DataReader("employeecode"), DataReader("fname"), DataReader("lname"), DataReader("statusid"), DataReader("remarks"), DataReader("employeetype"), DataReader("branchcode"), DataReader("branchname"), DataReader("statusname"), DataReader("personalno"), DataReader("mname"), DataReader("isapproved"), DataReader("isrejected"), DataReader("isrejectedid"), DataReader("rejectedreason")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranchemployees
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeetypeid", employeetypeid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@employeecode", employeecode)
            sqlParams(3) = New SqlParameter("@fname", firstname)
            sqlParams(4) = New SqlParameter("@lname", lname)
            sqlParams(5) = New SqlParameter("@mname", mname)
            sqlParams(6) = New SqlParameter("@statusid ", statusid)
            sqlParams(7) = New SqlParameter("@PERSONALNO", personalno)
            sqlParams(8) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(9) = New SqlParameter("@isapproved", isapproved)
            sqlParams(10) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertemployee", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Approve() As Integer

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@employeeid", employeeid)
            sqlparams(1) = New SqlParameter("@remarks", Remarks)
            sqlparams(2) = New SqlParameter("@approvedby", approvedby)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_ApproveEmployee", sqlparams)
            retvalue = sqlparams(3).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Edit() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@employeetypeid", employeetypeid)
            sqlParams(2) = New SqlParameter("@branchid", branchid)
            sqlParams(3) = New SqlParameter("@employeecode", employeecode)
            sqlParams(4) = New SqlParameter("@fname", firstname)
            sqlParams(5) = New SqlParameter("@lname", lname)
            sqlParams(6) = New SqlParameter("@mname", mname)
            sqlParams(7) = New SqlParameter("@statusid ", statusid)
            sqlParams(8) = New SqlParameter("@PERSONALNO", personalno)
            sqlParams(9) = New SqlParameter("@remarks", Remarks)
            sqlParams(10) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateEmployee", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function EmpReject() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@isrejectedid", isrejectedid)
            sqlParams(2) = New SqlParameter("@remarks", Remarks)
            sqlParams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_RejectEmployee", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@employeeid", employeeid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Deleteemployee", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class



End Namespace