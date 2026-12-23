Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class Activity
        Inherits System.ComponentModel.Component

        Private _Activityid As Integer
        Private _ActivityCode As String
        Private _ActivityName As String
        Private _remarks As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String

        Public Property Activityid() As Integer
            Get
                Return _Activityid
            End Get
            Set(ByVal Value As Integer)
                _Activityid = Value
            End Set
        End Property

        Public Property ActivityName() As String
            Get
                Return _ActivityName
            End Get
            Set(ByVal Value As String)
                _ActivityName = Value
            End Set
        End Property


        Public Property ActivityCode() As String
            Get
                Return _ActivityCode
            End Get
            Set(ByVal Value As String)
                _ActivityCode = Value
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
        Public Sub New(ByVal Activityid As Integer, ByVal ActivityCode As String, ByVal ActivityName As String, ByVal remarks As String)
            _Activityid = Activityid
            _ActivityCode = ActivityCode
            _ActivityName = ActivityName
            _remarks = remarks
            '    _modifiedby = modifiedby
            '   _modifiedby = modifiedon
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

        Public Function Get_Activity(ByVal isPopulated As Boolean) As SqlDataReader
            Dim SqlQuery As String = "Select  activityid, activitycode, activityname, remarks, addedby, addedon, modifiedby, modifiedon, isdeleted from V_Activity  " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function



        Public Function Fill_Activity(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As ActivityCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ActivityCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Activity(Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Activity(DataReader("activityid"), DataReader("activitycode"), DataReader("activityname"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function GetActivity(ByVal isPopulated As Boolean) As ActivityCollection
            Dim SqlQuery As String = "Select activityid,activitycode, activityname, remarks  from V_Activity  " & WhereClause & " " & OrderBy
            Return Fill_Activity(GetDataReader(SqlQuery), isPopulated)
        End Function


        Public Function Save() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@activitycode", ActivityCode)
            sqlParams(1) = New SqlParameter("@remarks", remarks)
            sqlParams(2) = New SqlParameter("@activityname", ActivityName)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertActivity", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer
            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@activitycode", ActivityCode)
            sqlparams(1) = New SqlParameter("@activityname", ActivityName)
            sqlparams(2) = New SqlParameter("@activityid", Activityid)
            sqlparams(3) = New SqlParameter("@remarks", remarks)
            sqlparams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(5) = New SqlParameter("@addedby", AddedBy)
            sqlparams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateActivity", sqlparams)
            retvalue = sqlparams(6).Value
            sqlparams = Nothing
            Return retvalue
        End Function 'Save

        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@activityid", Activityid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteActivity", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function


    End Class
End Namespace


