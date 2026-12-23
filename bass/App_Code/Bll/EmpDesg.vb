Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class EmpDesg
        Inherits System.ComponentModel.Component
        Private _remarks As String
        Private _subdesgid As Integer
        Private _subdesg As String
        Private _employeetype As String
        Private _employeetypeid As Integer
        Private _desgmapid As Integer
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
        'Public Sub New(ByVal timezoneid As Integer, ByVal timezone As String)
        '    _timezoneid = timezoneid
        '    _timezone = timezone

        'End Sub
        Public Sub New(ByVal subdesgid As Integer, ByVal desgmapid As Integer, ByVal employeetypeid As Integer, ByVal employeetype As String, ByVal subdesg As String, ByVal remarks As String)
            _subdesgid = subdesgid
            _subdesg = subdesg
            _employeetypeid = employeetypeid
            _employeetype = employeetype
            _desgmapid = desgmapid
            _remarks = remarks

        End Sub
        Public Sub New(ByVal employeetypeid As String, ByVal employeetype As String)
            _employeetypeid = employeetypeid
            _employeetype = employeetype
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
        Public Property employeetypeid() As Integer
            Get
                Return _employeetypeid
            End Get
            Set(ByVal Value As Integer)
                _employeetypeid = Value
            End Set
        End Property
        Public Property subdesgid() As Integer
            Get
                Return _subdesgid
            End Get
            Set(ByVal Value As Integer)
                _subdesgid = Value
            End Set
        End Property
        Public Property desgmapid() As Integer
            Get
                Return _desgmapid
            End Get
            Set(ByVal Value As Integer)
                _desgmapid = Value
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
        Public Property employeetype() As String
            Get
                Return _employeetype
            End Get
            Set(ByVal Value As String)
                _employeetype = Value
            End Set
        End Property
        Public Property subdesg() As String
            Get
                Return _subdesg
            End Get
            Set(ByVal Value As String)
                _subdesg = Value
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

        Public Function GetEmpDesg() As EmpDesgMapCollection
            Dim Query As String = " SELECT subdesgid,desgmapid,employeetypeid,employeetype,subdesg  FROM v_EmpDesgMap " & WhereClause & OrderBy
            Return FillEmpDesg(GetDataReader(Query), False)
        End Function

        Public Function GetEmpDesgDist() As EmpDesgMapCollection
            Dim Query As String = " SELECT distinct employeetypeid,employeetype  FROM v_EmpDesgMap   " & WhereClause & OrderBy
            Return FillEmpDesgD(GetDataReader(Query), False)
        End Function
        Public Function GetEmpDesg(ByVal isPopulated As Boolean) As EmpDesgMapCollection
            Dim Query As String = " SELECT distinct subdesgid,desgmapid,employeetypeid,employeetype,subdesg,remarks  FROM v_EmpDesgMap   " & WhereClause & OrderBy
            Return FillEmpDesg(GetDataReader(Query), isPopulated)
        End Function

        Private Function FillEmpDesg(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As EmpDesgMapCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.EmpDesgMapCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New EmpDesg(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))

            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New EmpDesg(DataReader("subdesgid"), DataReader("desgmapid"), DataReader("employeetypeid"), DataReader("employeetype"), DataReader("subdesg"), DataReader("remarks")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Filltimezonelist
        Public Function FillEmpDesgD(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As EmpDesgMapCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.EmpDesgMapCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New EmpDesg(Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New EmpDesg(DataReader("employeetypeid"), DataReader("employeetype")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader


        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@employeetypeid", employeetypeid)
            sqlParams(1) = New SqlParameter("@subdesgid", subdesgid)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDesignation", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer

            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateDesignation", sqlparams)
            retvalue = sqlparams(4).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@desgmapid", desgmapid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteDesignation", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue

        End Function
    End Class
End Namespace