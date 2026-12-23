Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class NetworkError
        Inherits System.ComponentModel.Component

        Private _networkerrorid As Integer
        Private _networkid As Integer
        Private _networkname As String
        Private _networkerror As String
        Private _isdeleted As String
        Private _remarks As String
        Private _problem As String
        Private _unitdown As String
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
        Public Sub New(ByVal networkerrorid As Integer, ByVal networkid As Integer, ByVal networkname As String, ByVal networkerror As String, ByVal Remarks As String, ByVal isdeleted As String, ByVal problem As String, ByVal unitdown As String)
            _networkerrorid = networkerrorid
            _networkid = networkid
            _networkname = networkname
            _networkerror = networkerror
            _remarks = Remarks
            _isdeleted = isdeleted
            _problem = Problem
            _unitdown = UnitDown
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
        Public Property networkerrorid() As Integer
            Get
                Return _networkerrorid
            End Get
            Set(ByVal Value As Integer)
                _networkerrorid = Value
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
        Public Property networkerror() As String
            Get
                Return _networkerror
            End Get
            Set(ByVal Value As String)
                _networkerror = Value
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
        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks
        Public Property Problem() As String
            Get
                Return _problem
            End Get
            Set(ByVal Value As String)
                _problem = Value
            End Set
        End Property 'Remarks
        Public Property UnitDown() As String
            Get
                Return _unitdown
            End Get
            Set(ByVal Value As String)
                _unitdown = Value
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
        Public Function GetNetworkError() As NetworkErrorCollection

            Query = " SELECT networkerrorid,networkid,networkname,networkerror,remarks,isdeleted,problem,unitdown FROM v_networkerror " & WhereClause & OrderBy
            Return Fillnetworkerror(GetDataReader(Query), False)
        End Function
        Public Function Getnetworkerror(ByVal isPopulated As Boolean) As NetworkErrorCollection

            Dim SqlQuery As String = "Select * from v_networkerror " & WhereClause & OrderBy
            Return Fillnetworkerror(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillnetworkerror(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As NetworkErrorCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.NetworkErrorCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New NetworkError(Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New NetworkError(DataReader("networkerrorid"), DataReader("networkid"), DataReader("networkname"), DataReader("networkerror"), DataReader("remarks"), DataReader("isdeleted"), DataReader("problem"), DataReader("unitdown")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetworkerror
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkid", Me.networkid)
            sqlParams(1) = New SqlParameter("@networkerror", networkerror)
            sqlParams(2) = New SqlParameter("@unitdown", UnitDown)
            sqlParams(3) = New SqlParameter("@problemcodeid", Problem)
            sqlParams(4) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(5) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertnetworkerror", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkerrorid", Me.networkerrorid)
            sqlParams(1) = New SqlParameter("@networkid", Me.networkid)
            sqlParams(2) = New SqlParameter("@networkerror", networkerror)
            sqlParams(3) = New SqlParameter("@unitdown", UnitDown)
            sqlParams(4) = New SqlParameter("@problemcodeid", Problem)
            sqlParams(5) = New SqlParameter("@remarks", Remarks)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updatenetworkerror", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@networkerrorid", networkerrorid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletenetworkerror", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace