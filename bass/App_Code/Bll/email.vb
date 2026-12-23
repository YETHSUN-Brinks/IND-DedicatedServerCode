Imports Microsoft.VisualBasic
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class email
        Inherits System.ComponentModel.Component
        Private _billtocustomerid As Integer
        Private _cityid As Integer
        Private _bcustmailid As Integer
        Private _cityname As String
        Private _toemailid As String
        Private _ccemailid As String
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

        'Public Sub New(ByVal lobid As Integer, ByVal lob As String, ByVal remarks As String)
        '    _lobid = lobid
        '    _lob = lob
        '    _remarks = remarks
        'End Sub

        ''Component overrides dispose to clean up the component list.
        'Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        '    If disposing Then
        '        If Not (components Is Nothing) Then
        '            components.Dispose()
        '        End If
        '    End If
        '    MyBase.Dispose(disposing)
        'End Sub

        'Required by the Component Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Component Designer
        'It can be modified using the Component Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region


        Public Property cityid() As Integer
            Get
                Return _cityid
            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property
        Public Property toemailid() As String
            Get
                Return _toemailid
            End Get
            Set(ByVal Value As String)
                _toemailid = Value
            End Set
        End Property

        Public Property ccemailid() As String
            Get
                Return _ccemailid
            End Get
            Set(ByVal Value As String)
                _ccemailid = Value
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
        Public Property modifiedby() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property

        Public Property cityname() As Integer
            Get
                Return _cityname
            End Get
            Set(ByVal Value As Integer)
                _cityname = Value
            End Set
        End Property
        'Public Property Public Property cityid() As Integer
        '    Get
        '        Return _modifiedby
        '    End Get
        '    Set(ByVal Value As Integer)
        '        _modifiedby = Value
        '    End Set
        'End Property
        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property 'Query

        Public Property bcustmailid() As Integer
            Get
                Return _bcustmailid
            End Get
            Set(ByVal Value As Integer)
                _bcustmailid = Value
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
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        'Public Function GetLob() As LobColloection
        '    Dim SqlQuery As String = "Select lobid,lob,remarks from V_Lob  " & WhereClause & " " & OrderBy
        '    Return Fill_lob(GetDataReader(SqlQuery), False)
        'End Function
        'Public Function GetLob(ByVal isPopulated As Boolean) As LobColloection
        '    Dim SqlQuery As String = "Select lobid,lob,remarks from V_Lob  " & WhereClause & " " & OrderBy
        '    Return Fill_lob(GetDataReader(SqlQuery), isPopulated)
        'End Function
        'Public Function Fill_lob(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As LobColloection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.LobColloection
        '    Dim fNextResult As Boolean = True
        '    If isPopulated Then itmList.Add(New lob(Nothing, "--Select--", Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New lob(DataReader("lobid"), DataReader("lob"), DataReader("remarks")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    DataReader.Close()
        '    DataReader = Nothing
        '    Return itmList
        '    itmList = Nothing
        'End Function

        'Private Function GetDataReader(ByVal Query As String) As SqlDataReader

        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        'End Function 'GetDataReader

        Public Function Save() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@cityid", cityid)
            sqlParams(2) = New SqlParameter("@email", toemailid)
            sqlParams(3) = New SqlParameter("@ccemail", ccemailid)
            sqlParams(4) = New SqlParameter("@addedby", addedby)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertBillToCustEmail", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Update() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@bcustmailid", bcustmailid)
            sqlParams(1) = New SqlParameter("@email", toemailid)
            sqlParams(2) = New SqlParameter("@ccemail", ccemailid)
            sqlParams(3) = New SqlParameter("@modifiedby", modifiedby)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateBillToCustEmail", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'update

        'Public Function Edit() As Integer

        '    Dim sqlparams(4) As SqlParameter
        '    Dim retvalue As Integer
        '    sqlparams(0) = New SqlParameter("@lobid", cityid)
        '    sqlparams(1) = New SqlParameter("@toemailid", toemailid)
        '    sqlparams(2) = New SqlParameter("@ccemailid", ccemailid)
        '    sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
        '    sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateLob", sqlparams)
        '    retvalue = sqlparams(4).Value

        '    sqlparams = Nothing
        '    Return retvalue
        'End Function 'Save
        'Public Function Delete() As Integer

        '    Dim sqlparams(1) As SqlParameter
        '    Dim retvalue As Integer
        '    sqlparams(0) = New SqlParameter("@cityid", cityid)
        '    sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletelob", sqlparams)
        '    retvalue = sqlparams(1).Value

        '    sqlparams = Nothing
        '    Return retvalue
        'End Function
    End Class
End Namespace
