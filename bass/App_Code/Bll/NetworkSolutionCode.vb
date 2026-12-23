Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class NetworkSolutionCode
        Inherits System.ComponentModel.Component

        Private _networksolutionid As Integer
        Private _networkid As Integer
        Private _networkname As String
        Dim _solutioncode As String
        Dim _solution As String
        Dim _iscorrected As String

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
        Public Sub New(ByVal networksolutionid As Integer, ByVal networkid As Integer, ByVal networkname As String, ByVal solutioncode As String, ByVal solution As String, ByVal Remarks As String)
            _networksolutionid = networksolutionid
            _networkid = networkid
            _networkname = networkname
            _solutioncode = solutioncode
            _solution = solution
            _remarks = Remarks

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
        Public Property networksolutionid() As Integer
            Get
                Return _networksolutionid
            End Get
            Set(ByVal Value As Integer)
                _networksolutionid = Value
            End Set
        End Property
        Public Property networkid() As Integer
            Get
                Return _networkid
            End Get
            Set(ByVal Value As Integer)
                _networkid = Value
            End Set
        End Property
        Public Property networkname() As String
            Get
                Return _networkname
            End Get
            Set(ByVal Value As String)
                _networkname = Value
            End Set
        End Property
        Public Property solutioncode() As String
            Get
                Return _solutioncode

            End Get
            Set(ByVal Value As String)
                _solutioncode = Value
            End Set
        End Property
        Public Property solution() As String
            Get
                Return _solution

            End Get
            Set(ByVal Value As String)
                _solution = Value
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
        Public Function Getsolutioncode() As NetworkSolutioncodeCollection
            Query = " Select networksolutionid,networkid,networkname,solutioncode,solution,remarks from V_NetworkSolutionCode " & WhereClause & OrderBy
            Return FillNetSolutionCode(GetDataReader(Query), False)
        End Function
        Public Function Getsolutioncode(ByVal isPopulated As Boolean) As NetworkSolutioncodeCollection
            Dim SqlQuery As String = " Select networksolutionid,networkid,networkname,solutioncode,solution,remarks from V_NetworkSolutionCode " & WhereClause & OrderBy
            Return FillNetSolutionCode(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function FillNetSolutionCode(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As NetworkSolutioncodeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.NetworkSolutioncodeCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New NetworkSolutionCode(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New NetworkSolutionCode(DataReader("networksolutionid"), DataReader("networkid"), DataReader("networkname"), DataReader("solutioncode"), DataReader("solution"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetsolutioncode
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkid", networkid)
            sqlParams(1) = New SqlParameter("@solutioncode", solutioncode)
            sqlParams(2) = New SqlParameter("@solution", solution)
            sqlParams(3) = New SqlParameter("@remarks", Remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertNetworkSolutionCode", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networksolutionid", networksolutionid)
            sqlParams(1) = New SqlParameter("@networkid", networkid)
            'sqlParams(1) = New SqlParameter("@networkname", networkname)
            sqlParams(2) = New SqlParameter("@solutioncode", solutioncode)
            sqlParams(3) = New SqlParameter("@solution", solution)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateNetworkSolutionCode", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@networksolutionid", networksolutionid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteNetworkSolutionCode", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace