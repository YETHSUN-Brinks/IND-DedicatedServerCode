Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BranchEmpCell
        Inherits System.ComponentModel.Component
        Private _empcellid As Integer
        Private _employeeid As String
        Private _employeecode As String
        Private _fname As String
        Private _mname As String
        Private _lname As String
        Private _branchcode As String
        Private _branchname As String
        Private _fullname As String
        Private _cellularid As String
        Private _cellnumber As String
        Private _cellulardescription As String
        Private _allotedon As String
        Private _revokedon As String
        Private _remarks As String
        Private _isdeleted As String
        Private _branchid As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _fullnamecode As String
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
        Public Sub New(ByVal empcellid As Integer, ByVal employeeid As String, ByVal employeecode As String, ByVal fname As String, ByVal branchcode As String, ByVal branchname As String, ByVal cellularid As String, ByVal cellnumber As String, ByVal cellulardescription As String, ByVal allotedon As String, ByVal revokedon As String, ByVal remarks As String, ByVal branchid As String, ByVal fullname As String, ByVal mname As String, ByVal lname As String)
            _empcellid = empcellid
            _employeeid = employeeid
            _employeecode = employeecode
            _fname = fname
            _branchcode = branchcode
            _branchname = branchname
            _cellularid = cellularid
            _cellnumber = cellnumber
            _cellulardescription = cellulardescription
            _allotedon = allotedon
            _revokedon = revokedon
            _remarks = remarks
            _branchid = branchid
            _fullname = fullname
            _lname = lname
            _mname = mname
        End Sub


        Public Sub New(ByVal empcellid As Integer, ByVal employeeid As String, ByVal employeecode As String, ByVal fname As String, ByVal branchcode As String, ByVal branchname As String, ByVal cellularid As String, ByVal cellnumber As String, ByVal cellulardescription As String, ByVal allotedon As String, ByVal revokedon As String, ByVal remarks As String, ByVal branchid As String, ByVal fullname As String, ByVal mname As String, ByVal lname As String, ByVal fullnamecode As String)
            _empcellid = empcellid
            _employeeid = employeeid
            _employeecode = employeecode
            _fname = fname
            _branchcode = branchcode
            _branchname = branchname
            _cellularid = cellularid
            _cellnumber = cellnumber
            _cellulardescription = cellulardescription
            _allotedon = allotedon
            _revokedon = revokedon
            _remarks = remarks
            _branchid = branchid
            _fullname = fullname
            _lname = lname
            _mname = mname
            _fullnamecode = fullnamecode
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



        Public Property empcellid() As Integer
            Get
                Return _empcellid
            End Get
            Set(ByVal Value As Integer)
                _empcellid = Value
            End Set
        End Property

        Public Property employeeid() As String
            Get
                Return _employeeid
            End Get
            Set(ByVal Value As String)
                _employeeid = Value
            End Set
        End Property
        Public Property fullname() As String
            Get
                Return _fullname
            End Get
            Set(ByVal Value As String)
                _fullname = Value
            End Set
        End Property
        Public Property fullnamecode() As String
            Get
                Return _fullnamecode
            End Get
            Set(ByVal Value As String)
                _fullnamecode = Value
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

        Public Property cellularid() As String
            Get
                Return _cellularid
            End Get
            Set(ByVal Value As String)
                _cellularid = Value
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

        Public Property cellulardescription() As String
            Get
                Return _cellulardescription
            End Get
            Set(ByVal Value As String)
                _cellulardescription = Value
            End Set
        End Property

        Public Property allotedon() As String
            Get
                Return _allotedon
            End Get
            Set(ByVal Value As String)
                _allotedon = Value
            End Set
        End Property

        Public Property revokedon() As String
            Get
                Return _revokedon
            End Get
            Set(ByVal Value As String)
                _revokedon = Value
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

        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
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
        Public Function GetBranchEmpCell() As BranchEmpCellCollection
            Dim SqlQuery As String = "Select empcellid,employeeid,employeecode,fullname,fname,mname,lname,branchcode,branchname,cellularid,cellnumber,cellulardescription,allotedon,revokedon,remarks,branchid from V_EmployeeCell " & WhereClause & OrderBy
            Return FillBranchEmpCell(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetBranchEmpCellnew1() As BranchEmpCellCollection
            Dim SqlQuery As String = "Select empcellid,employeeid,employeecode,fullname,fname,mname,lname,branchcode,branchname,cellularid,cellnumber,cellulardescription,allotedon,revokedon,remarks,branchid,fullnamecode from V_EmployeeCellnew " & WhereClause & OrderBy
            Return FillBranchEmpCellnew(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetBranchEmpCell(ByVal isPopulated As Boolean) As BranchEmpCellCollection
            Dim SqlQuery As String = "Select empcellid,employeeid,employeecode,fullname,fname,mname,lname,branchcode,branchname,cellularid,cellnumber,cellulardescription,allotedon,revokedon,remarks,branchid from V_EmployeeCell " & WhereClause & OrderBy
            Return FillBranchEmpCell(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function FillBranchEmpCell(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchEmpCellCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchEmpCellCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BranchEmpCell(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchEmpCell(DataReader("empcellid"), DataReader("employeeid"), DataReader("employeecode"), DataReader("fname"), DataReader("branchcode"), DataReader("branchname"), DataReader("cellularid"), DataReader("cellnumber"), DataReader("cellulardescription"), DataReader("allotedon"), DataReader("revokedon"), DataReader("remarks"), DataReader("branchid"), DataReader("fullname"), DataReader("mname"), DataReader("lname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranchEmpCell


        Private Function FillBranchEmpCellnew(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchEmpCellCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchEmpCellCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BranchEmpCell(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchEmpCell(DataReader("empcellid"), DataReader("employeeid"), DataReader("employeecode"), DataReader("fname"), DataReader("branchcode"), DataReader("branchname"), DataReader("cellularid"), DataReader("cellnumber"), DataReader("cellulardescription"), DataReader("allotedon"), DataReader("revokedon"), DataReader("remarks"), DataReader("branchid"), DataReader("fullname"), DataReader("mname"), DataReader("lname"), DataReader("fullnamecode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranchEmpCell


        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeeid", employeeid)
            sqlParams(1) = New SqlParameter("@cellularid", cellularid)
            sqlParams(2) = New SqlParameter("@allotedon", allotedon)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..Sp_insertemployeecell", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@empcellid", empcellid)
            sqlParams(1) = New SqlParameter("@revokedon", revokedon)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..Sp_updateemployeecell", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@empcellid", empcellid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..Sp_deleteemployeecell", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace