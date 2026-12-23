Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AtmRejected
        Inherits System.ComponentModel.Component
        Private _atmrejectedid As String
        Private _atmdetailid As String
        Private _atmid As String
        Private _atmnumber As String
        Private _statusid As String
        Private _statusname As String
        Private _rejectedreasonid As String
        Private _rejectedreason As String
        Private _remarks As String
        Private _cashbranchid As String
        Private _branchname As String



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
        Public Sub New(ByVal atmrejectedid As String, ByVal atmdetailid As String, ByVal atmid As String, ByVal statusid As String, ByVal statusname As String, ByVal rejectedreasonid As String, ByVal rejectedreason As String, ByVal remarks As String, ByVal atmnumber As String, ByVal cashbranchid As String, ByVal branchname As String)
            _atmrejectedid = atmrejectedid
            _atmdetailid = atmdetailid
            _atmid = atmid
            _statusid = statusid
            _statusname = statusname
            _rejectedreasonid = rejectedreasonid
            _rejectedreason = rejectedreason
            _remarks = remarks
            _atmnumber = atmnumber
            _cashbranchid = cashbranchid
            _branchname = branchname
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
        Public Property cashbranchid() As String
            Get
                Return _cashbranchid
            End Get
            Set(ByVal Value As String)
                _cashbranchid = Value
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

        Public Property atmrejectedid() As String
            Get
                Return _atmrejectedid
            End Get
            Set(ByVal Value As String)
                _atmrejectedid = Value
            End Set
        End Property
        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
            End Set
        End Property

        Public Property atmdetailid() As String
            Get
                Return _atmdetailid
            End Get
            Set(ByVal Value As String)
                _atmdetailid = Value
            End Set
        End Property

        Public Property atmid() As String
            Get
                Return _atmid
            End Get
            Set(ByVal Value As String)
                _atmid = Value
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

        Public Property rejectedreasonid() As String
            Get
                Return _rejectedreasonid
            End Get
            Set(ByVal Value As String)
                _rejectedreasonid = Value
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

        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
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
        Public Function GetAtmRejected() As AtmRejectedColloection
            Dim SqlQuery As String = "Select atmrejectedid,atmdetailid,atmid,statusid,statusname,rejectedreasonid,rejectedreason,remarks,atmnumber,cashbranchid,branchname  from v_atmrejected " & WhereClause & OrderBy
            Return FillAtmRejected(GetDataReader(SqlQuery), False)
        End Function


        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillAtmRejected(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmRejectedColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmRejectedColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmRejected(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmRejected(DataReader("atmrejectedid"), DataReader("atmdetailid"), DataReader("atmid"), DataReader("statusid"), DataReader("statusname"), DataReader("rejectedreasonid"), DataReader("rejectedreason"), DataReader("remarks"), DataReader("atmnumber"), DataReader("cashbranchid"), DataReader("branchname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@ATMREJECTEDID", atmrejectedid)
            sqlParams(1) = New SqlParameter("@ATMDETAILID", atmdetailid)
            sqlParams(2) = New SqlParameter("@ATMID", atmid)
            sqlParams(3) = New SqlParameter("@STATUSID", statusid)
            sqlParams(4) = New SqlParameter("@STATUSNAME", statusname)
            sqlParams(5) = New SqlParameter("@REJECTEDREASONID", rejectedreasonid)
            sqlParams(6) = New SqlParameter("@REJECTEDREASON", rejectedreason)
            sqlParams(7) = New SqlParameter("@REMARKS", remarks)
            '   sqlParams(8) New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SpSave", sqlParams)
            RetValue = sqlParams(8).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            '   sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletebranch", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace