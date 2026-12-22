Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class EmpDtl
        Inherits System.ComponentModel.Component
        Private _empdetlid As Integer
        Private _tkid As String
        Private _employeeid As Integer
        Private _employeetypeid As Integer
        Private _employeetype As String
        Private _branchid As Integer
        Private _branchcode As String
        Private _branchname As String
        Private _employeecode As String
        Private _fname As String
        Private _mname As String
        Private _lname As String
        Private _statusid As String
        Private _statusname As String
        Private _personalno As String
        Private _nickname As String
        Private _ismhlock As Integer
        Private _rsp1 As String
        Private _rsp2 As String
        Private _issnglock As Integer
        Private _snglockno As String
        Private _manual As Integer
        Private _manuallockno As String
        Private _question As String
        Private _answer As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _isbackupkey As Boolean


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
        Public Sub New(ByVal employeeid As Integer, ByVal employeetypeid As Integer, ByVal employeetype As String, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal employeecode As String, ByVal fname As String, ByVal mname As String, ByVal lname As String, ByVal statusid As String, ByVal statusname As String, ByVal personalno As String, ByVal nickname As String, ByVal ismhlock As Integer, ByVal rsp1 As String, ByVal rsp2 As String, ByVal issnglock As Integer, ByVal snglockno As String, ByVal manual As Integer, ByVal manuallockno As String, ByVal question As String, ByVal answer As String, ByVal remarks As String, ByVal empdetlid As Integer, ByVal isbackupkey As Boolean, ByVal tkid As String)
            _employeeid = employeeid
            _employeetypeid = employeetypeid
            _employeetype = employeetype
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _employeecode = employeecode
            _fname = fname
            _mname = mname
            _lname = lname
            _statusid = statusid
            _statusname = statusname
            _personalno = personalno
            _nickname = nickname
            _ismhlock = ismhlock
            _rsp1 = rsp1
            _rsp2 = rsp2
            _issnglock = issnglock
            _snglockno = snglockno
            _manual = manual
            _manuallockno = manuallockno
            _question = question
            _answer = answer
            _remarks = remarks
            _empdetlid = empdetlid
            _isbackupkey = isbackupkey
            _tkid = tkid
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
        Public Property IsBackUpKey() As Boolean
            Get
                Return _isbackupkey
            End Get
            Set(ByVal Value As Boolean)
                _isbackupkey = Value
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
        Public Property empdetlid() As Integer
            Get
                Return _empdetlid
            End Get
            Set(ByVal Value As Integer)
                _empdetlid = Value
            End Set
        End Property
        Public Property employeetypeid() As Integer
            Get
                Return _employeetypeid
            End Get
            Set(ByVal Value As Integer)
                _employeetypeid = Value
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

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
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

        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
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

        Public Property nickname() As String
            Get
                Return _nickname
            End Get
            Set(ByVal Value As String)
                _nickname = Value
            End Set
        End Property

        Public Property ismhlock() As Integer
            Get
                Return _ismhlock
            End Get
            Set(ByVal Value As Integer)
                _ismhlock = Value
            End Set
        End Property

        Public Property rsp1() As String
            Get
                Return _rsp1
            End Get
            Set(ByVal Value As String)
                _rsp1 = Value
            End Set
        End Property

        Public Property rsp2() As String
            Get
                Return _rsp2
            End Get
            Set(ByVal Value As String)
                _rsp2 = Value
            End Set
        End Property

        Public Property issnglock() As Integer
            Get
                Return _issnglock
            End Get
            Set(ByVal Value As Integer)
                _issnglock = Value
            End Set
        End Property
        Public Property tkid() As String
            Get
                Return _tkid
            End Get
            Set(ByVal Value As String)
                _tkid = Value
            End Set
        End Property

        Public Property snglockno() As String
            Get
                Return _snglockno
            End Get
            Set(ByVal Value As String)
                _snglockno = Value
            End Set
        End Property

        Public Property manual() As Integer
            Get
                Return _manual
            End Get
            Set(ByVal Value As Integer)
                _manual = Value
            End Set
        End Property

        Public Property manuallockno() As String
            Get
                Return _manuallockno
            End Get
            Set(ByVal Value As String)
                _manuallockno = Value
            End Set
        End Property

        Public Property question() As String
            Get
                Return _question
            End Get
            Set(ByVal Value As String)
                _question = Value
            End Set
        End Property

        Public Property answer() As String
            Get
                Return _answer
            End Get
            Set(ByVal Value As String)
                _answer = Value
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
        Public Property addedby() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property
        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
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
        Public Property Query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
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
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function Save() As Integer

            Dim sqlParams(15) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@EMPLOYEEID", employeeid)
            sqlParams(1) = New SqlParameter("@NICKNAME", nickname)
            sqlParams(2) = New SqlParameter("@ISMHLOCK", ismhlock)
            sqlParams(3) = New SqlParameter("@RSP1", rsp1)
            sqlParams(4) = New SqlParameter("@RSP2", rsp2)
            sqlParams(5) = New SqlParameter("@ISSNGLOCK", issnglock)
            sqlParams(6) = New SqlParameter("@SNGLOCKNO", snglockno)
            sqlParams(7) = New SqlParameter("@MANUAL", manual)
            sqlParams(8) = New SqlParameter("@MANUALLOCKNO", manuallockno)
            sqlParams(9) = New SqlParameter("@QUESTION", question)
            sqlParams(10) = New SqlParameter("@ANSWER", answer)
            sqlParams(11) = New SqlParameter("@isbackup", IsBackUpKey)
            sqlParams(12) = New SqlParameter("@REMARKS", remarks)
            sqlParams(13) = New SqlParameter("@tkid", tkid)
            sqlParams(14) = New SqlParameter("@ADDEDBY", addedby)
            sqlParams(15) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertEmpDetail", sqlParams)
            RetValue = sqlParams(15).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function Edit() As Integer

            Dim sqlParams(16) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@empdetlid", empdetlid)
            sqlParams(1) = New SqlParameter("@employeeid", employeeid)
            sqlParams(2) = New SqlParameter("@nickname", nickname)
            sqlParams(3) = New SqlParameter("@ismhlock", ismhlock)
            sqlParams(4) = New SqlParameter("@rsp1", rsp1)
            sqlParams(5) = New SqlParameter("@rsp2", rsp2)
            sqlParams(6) = New SqlParameter("@issnglock", issnglock)
            sqlParams(7) = New SqlParameter("@snglockno", snglockno)
            sqlParams(8) = New SqlParameter("@manual", manual)
            sqlParams(9) = New SqlParameter("@manuallockno", manuallockno)
            sqlParams(10) = New SqlParameter("@question", question)
            sqlParams(11) = New SqlParameter("@isbackup", IsBackUpKey)
            sqlParams(12) = New SqlParameter("@answer", answer)
            sqlParams(13) = New SqlParameter("@remarks", remarks)
            sqlParams(14) = New SqlParameter("@tkid", tkid)
            sqlParams(15) = New SqlParameter("@MODIFIEDBY", ModifiedBy)
            sqlParams(16) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateEmpDetail", sqlParams)
            RetValue = sqlParams(16).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@empdetlid", empdetlid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_DeleteEmpDetail", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function


        Public Function GetV_EmpDetail(ByVal isPopulated As Boolean) As EmpDetailcollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,employeetype,branchid,branchcode,branchname,employeecode,fname,mname,lname,statusid,statusname,personalno,nickname,ismhlock,rsp1,rsp2,issnglock,isnull(snglockno,'')as snglockno,manual,isnull(manuallockno,'')as manuallockno,question,answer,remarks,empdetlid,isbackupkey,tkid from V_EmpDetail " & WhereClause & OrderBy
            Return FillV_EmpDetail(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetEmpforMRun(ByVal isPopulated As Boolean) As EmpDetailcollection
            Dim SqlQuery As String = "Select employeeid,employeetypeid,employeetype,branchid,branchcode,branchname,employeecode,fname,mname,lname,statusid,statusname,personalno,nickname,ismhlock,rsp1,rsp2,issnglock,isnull(snglockno,'')as snglockno,manual,isnull(manuallockno,'')as manuallockno,question,answer,remarks,empdetlid,isbackupkey,tkid from V_EmpforMasterRun " & WhereClause & OrderBy
            Return FillV_EmpDetail(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillV_EmpDetail(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As EmpDetailcollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.EmpDetailcollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New EmpDtl(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New EmpDtl(DataReader("employeeid"), DataReader("employeetypeid"), DataReader("employeetype"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("employeecode"), DataReader("fname"), DataReader("mname"), DataReader("lname"), DataReader("statusid"), DataReader("statusname"), DataReader("personalno"), DataReader("nickname"), DataReader("ismhlock"), DataReader("rsp1"), DataReader("rsp2"), DataReader("issnglock"), DataReader("snglockno"), DataReader("manual"), DataReader("manuallockno"), DataReader("question"), DataReader("answer"), DataReader("remarks"), DataReader("empdetlid"), DataReader("isbackupkey"), DataReader("tkid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
    End Class
End Namespace
