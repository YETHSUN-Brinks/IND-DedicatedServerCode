Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class StopType
        Inherits System.ComponentModel.Component

        Private _stoptypeid As Integer
        Private _stoptypename As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _substoptypeid As Integer
        Private _substoptype As String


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
        'Public Sub New(ByVal timezoneid As Integer, ByVal timezone As String)
        '    _timezoneid = timezoneid
        '    _timezone = timezone

        'End Sub
        Public Sub New(ByVal stoptypeid As Integer, ByVal stoptypename As String, ByVal remarks As String)
            _stoptypeid = stoptypeid
            _stoptypename = stoptypename
            _remarks = remarks

        End Sub

        Public Sub New(ByVal substoptypeid As Integer, ByVal substoptype As String)
            _substoptypeid = substoptypeid
            _substoptype = substoptype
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
        Public Property stoptypename() As String
            Get
                Return _stoptypename
            End Get
            Set(ByVal Value As String)
                _stoptypename = Value
            End Set
        End Property
        Public Property stoptypeid() As Integer
            Get
                Return _stoptypeid
            End Get
            Set(ByVal Value As Integer)
                _stoptypeid = Value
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
        Public Property SubStopType() As String
            Get
                Return _substoptype
            End Get
            Set(ByVal Value As String)
                _substoptype = Value
            End Set
        End Property
        Public Property SubStopTypeid() As Integer
            Get
                Return _substoptypeid
            End Get
            Set(ByVal Value As Integer)
                _substoptypeid = Value
            End Set
        End Property

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function GetStopType() As StopTypeCollection
            Dim Query As String = " SELECT stoptypeid,stoptypename, remarks FROM v_StopType " & WhereClause & OrderBy
            Return FillStopType(GetDataReader(Query), False)
        End Function
        Public Function GetStopTypeNew(ByVal isPopulated As Boolean) As StopTypeCollection
            Dim Query As String = " SELECT stoptypeid,stoptypename, remarks FROM t_stoptype where stoptypeid in(1,5,6,8) " & OrderBy
            Return FillStopType(GetDataReader(Query), isPopulated)
        End Function

        Public Function GetStopType(ByVal isPopulated As Boolean) As StopTypeCollection
            Dim Query As String = " SELECT stoptypeid,stoptypename, remarks FROM v_StopType  " & WhereClause & OrderBy
            Return FillStopType(GetDataReader(Query), isPopulated)
        End Function
        Public Function GetSubStopType(StopTypeId As Integer) As DataSet

            Dim sqlparams(1) As SqlParameter
            sqlparams(0) = New SqlParameter("@StopTypeId", StopTypeId)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspGetSubStopType", sqlparams)


        End Function


        Private Function FillStopType(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopTypeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopTypeCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New StopType(Nothing, "--Select--", Nothing))

            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New StopType(DataReader("stoptypeid"), DataReader("stoptypename"), DataReader("remarks")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Filltimezonelist


        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader


        Public Function Save() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stoptypename", stoptypename)
            sqlParams(1) = New SqlParameter("@remarks", Remarks)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertStopType", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(4) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlparams(1) = New SqlParameter("@stoptypename", stoptypename)
            sqlparams(2) = New SqlParameter("@remarks", Remarks)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateStopType", sqlparams)
            retvalue = sqlparams(4).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteStopType", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace