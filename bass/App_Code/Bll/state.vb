Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class state
        Inherits System.ComponentModel.Component
        Private _stateid As Integer
        Private _statecode As String
        Private _statename As String
        Private _countryname As String
        Private _countryid As Integer
        Private _zoneid As Integer
        Private _zonename As String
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
        Public Sub New(ByVal stateId As Integer, ByVal statecode As String, ByVal statename As String, ByVal countryid As String, ByVal countryname As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal Remarks As String)
            _stateid = stateId
            _statecode = statecode
            _statename = statename
            _countryid = countryid
            _countryname = countryname
            _zoneid = zoneid
            _zonename = zonename
            _remarks = Remarks
        End Sub
        Public Sub New(ByVal stateId As Integer, ByVal statecode As String, ByVal statename As String, ByVal countryid As String, ByVal countryname As String)
            _stateid = stateId
            _statecode = statecode
            _statename = statename
            _countryid = countryid
            _countryname = countryname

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
        Public Property stateId() As Integer
            Get
                Return _stateid
            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property 'stateid
        Public Property statecode() As String
            Get
                Return _statecode
            End Get
            Set(ByVal Value As String)
                _statecode = Value
            End Set
        End Property ' statecode
        Public Property statename() As String
            Get
                Return _statename
            End Get
            Set(ByVal Value As String)
                _statename = Value
            End Set
        End Property 'statename


        Public Property countryname() As String
            Get
                Return _countryname
            End Get
            Set(ByVal Value As String)
                _countryname = Value
            End Set
        End Property 'countryname

        Public Property countryid() As Integer
            Get
                Return _countryid
            End Get
            Set(ByVal Value As Integer)
                _countryid = Value
            End Set

        End Property 'countryid

        Public Property zonename() As String
            Get
                Return _zonename
            End Get
            Set(ByVal Value As String)
                _zonename = Value
            End Set
        End Property 'countryname

        Public Property zoneid() As Integer
            Get
                Return _zoneid
            End Get
            Set(ByVal Value As Integer)
                _zoneid = Value
            End Set

        End Property 'countryid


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

        Public Function Getstate() As stateCollection

            Query = "select stateid,statecode,statename,countryid,countryname,zoneid,zonename,remarks,countrycode from v_state " & WhereClause & OrderBy
            Return Fillstate(GetDataReader(Query), False)
        End Function 'GetState
        Public Function Getstate(ByVal isPopulated As Boolean) As stateCollection

            Dim SqlQuery As String = "select stateid,statecode,statename,countryid,countryname,zoneid,zonename,remarks,countrycode from v_state" & WhereClause & OrderBy
            Return Fillstate(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetState


        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Private Function Fillstate(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As stateCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.stateCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New state(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New state(DataReader("stateid"), DataReader("statecode"), DataReader("statename"), DataReader("countryid"), DataReader("countryname"), DataReader("zoneid"), DataReader("zonename"), DataReader("remarks")))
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

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@countryid", countryid)
            sqlParams(1) = New SqlParameter("@zoneid", zoneid)
            sqlParams(2) = New SqlParameter("@statecode", statecode)
            sqlParams(3) = New SqlParameter("@statename", statename)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_Insertstate", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stateid", stateId)
            sqlParams(1) = New SqlParameter("@countryid", countryid)
            sqlParams(2) = New SqlParameter("@zoneid", zoneid)
            sqlParams(3) = New SqlParameter("@statecode", statecode)
            sqlParams(4) = New SqlParameter("@statename", statename)
            sqlParams(5) = New SqlParameter("@remarks", Remarks)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_Updatestate", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stateid", stateId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_Deletestate", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function



    End Class
End Namespace