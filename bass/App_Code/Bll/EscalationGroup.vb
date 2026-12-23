Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class EscalationGroup
        Inherits System.ComponentModel.Component

        Dim _escalationgroupid As Integer
        Dim _escalationid As Integer
        Dim _levelno As String
        Dim _employeeid2 As Integer
        Dim _employeeid3 As Integer
        Dim _employeeid4 As Integer
        Dim _escalationno As String
        Dim _branchcode As String
        Dim _branchname As String
        Dim _employeeid1 As Integer
        Dim _emp2 As String
        Dim _emp1 As String
        Dim _emp3 As String
        Dim _emp4 As String
        Dim _branchid As Integer
        Private _remarks As String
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
        Public Sub New(ByVal escalationgroupid As Integer, ByVal escalationid As Integer, ByVal levelno As String, ByVal employeeid2 As Integer, ByVal employeeid3 As Integer, ByVal employeeid4 As Integer, ByVal remarks As String, ByVal escalationno As String, ByVal branchcode As String, ByVal branchname As String, ByVal employeeid1 As Integer, ByVal emp2 As String, ByVal emp1 As String, ByVal emp3 As String, ByVal emp4 As String, ByVal branchid As Integer)
            _escalationgroupid = escalationgroupid
            _escalationid = escalationid
            _levelno = levelno
            _employeeid2 = employeeid2
            _employeeid3 = employeeid3
            _employeeid4 = employeeid4
            _remarks = remarks
            _escalationno = escalationno
            _branchcode = branchcode
            _branchname = branchname
            _employeeid1 = employeeid1
            _emp2 = emp2
            _emp1 = emp1
            _emp3 = emp3
            _emp4 = emp4
            _branchid = branchid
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

        Public Property emp4() As String
            Get
                Return _emp4
            End Get
            Set(ByVal Value As String)
                _emp4 = Value
            End Set
        End Property

        Public Property emp3() As String
            Get
                Return _emp3
            End Get
            Set(ByVal Value As String)
                _emp3 = Value
            End Set
        End Property
        Public Property emp1() As String
            Get
                Return _emp1
            End Get
            Set(ByVal Value As String)
                _emp1 = Value
            End Set
        End Property
        Public Property emp2() As String
            Get
                Return _emp2
            End Get
            Set(ByVal Value As String)
                _emp2 = Value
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

        Public Property employeeid1() As Integer
            Get
                Return _employeeid1
            End Get
            Set(ByVal Value As Integer)
                _employeeid1 = Value
            End Set
        End Property
        Public Property escalationno() As String
            Get
                Return _escalationno
            End Get
            Set(ByVal Value As String)
                _escalationno = Value
            End Set
        End Property
        Public Property employeeid4() As Integer
            Get
                Return _employeeid4
            End Get
            Set(ByVal Value As Integer)
                _employeeid4 = Value
            End Set
        End Property
        Public Property employeeid3() As Integer
            Get
                Return _employeeid3
            End Get
            Set(ByVal Value As Integer)
                _employeeid3 = Value
            End Set
        End Property
        Public Property employeeid2() As Integer
            Get
                Return _employeeid2
            End Get
            Set(ByVal Value As Integer)
                _employeeid2 = Value
            End Set
        End Property
        Public Property levelno() As String
            Get
                Return _levelno
            End Get
            Set(ByVal Value As String)
                _levelno = Value
            End Set
        End Property
        Public Property escalationid() As Integer
            Get
                Return _escalationid
            End Get
            Set(ByVal Value As Integer)
                _escalationid = Value
            End Set
        End Property
        Public Property escalationgroupid() As Integer
            Get
                Return _escalationgroupid
            End Get
            Set(ByVal Value As Integer)
                _escalationgroupid = Value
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
        Public Function Getescalationgroup() As EscalationGroupCollection

            Query = " SELECT * FROM v_escalationgroup " & WhereClause & OrderBy
            Return Fillescalationgroup(GetDataReader(Query), False)
        End Function
        Public Function Getescalationgroup(ByVal isPopulated As Boolean) As EscalationGroupCollection

            Dim SqlQuery As String = "select escalationgroupid,escalationid,levelno,employeeid2,employeeid3,employeeid4,remarks,escalationno,branchcode,branchname,employeeid1,emp2,emp1,emp3,emp4,branchid FROM v_escalationgroup " & WhereClause & OrderBy
            Return Fillescalationgroup(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillescalationgroup(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As EscalationGroupCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.EscalationGroupCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New EscalationGroup(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New EscalationGroup(DataReader("escalationgroupid"), DataReader("escalationid"), DataReader("levelno"), DataReader("employeeid2"), DataReader("employeeid3"), DataReader("employeeid4"), DataReader("remarks"), DataReader("escalationno"), DataReader("branchcode"), DataReader("branchname"), DataReader("employeeid1"), DataReader("emp2"), DataReader("emp1"), DataReader("emp3"), DataReader("emp4"), DataReader("branchid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillescalationgroup
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@escalationid", escalationid)
            sqlParams(1) = New SqlParameter("@employeeid1", employeeid1)
            sqlParams(2) = New SqlParameter("@employeeid2", employeeid2)
            sqlParams(3) = New SqlParameter("@employeeid3", employeeid3)
            sqlParams(4) = New SqlParameter("@employeeid4", employeeid4)
            sqlParams(5) = New SqlParameter("@branchid  ", branchid)
            sqlParams(6) = New SqlParameter("@remarks", Remarks)
            sqlParams(7) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertescalationgroup", sqlParams)
            RetValue = sqlParams(8).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@escalationgroupid", escalationgroupid)
            sqlParams(1) = New SqlParameter("@escalationid", escalationid)
            sqlParams(2) = New SqlParameter("@employeeid1", employeeid1)
            sqlParams(3) = New SqlParameter("@employeeid2", employeeid2)
            sqlParams(4) = New SqlParameter("@employeeid3", employeeid3)
            sqlParams(5) = New SqlParameter("@employeeid4", employeeid4)
            sqlParams(6) = New SqlParameter("@branchid", branchid)
            sqlParams(7) = New SqlParameter("@remarks", Remarks)
            sqlParams(8) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updateescalationgroup", sqlParams)
            RetValue = sqlParams(9).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@escalationgroupid", escalationgroupid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deleteescalationgroup", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class


End Namespace
