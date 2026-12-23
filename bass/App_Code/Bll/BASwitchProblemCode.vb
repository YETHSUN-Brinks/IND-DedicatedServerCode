Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BASwtproblemcode
        Inherits System.ComponentModel.Component
        Dim _banetworkproblemid As Integer
        Dim _networkproblemid As Integer
        Dim _networkid As Integer
        Dim _baproblemid As Integer
        Dim _networkname As String
        Dim _customerproblem As String
        Dim _baproblem As String
        Dim _remarks As String
        Dim _customercode As String
        Dim _networkproblem As String
        Dim _networkproblemcode As String
        Dim _baproblemcode As String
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

        Public Sub New(ByVal banetworkproblemid As Integer, ByVal networkId As Integer, ByVal networkname As String, ByVal networkproblemid As Integer, ByVal networkproblemcode As String, ByVal networkproblem As String, ByVal baproblemid As Integer, ByVal baproblemcode As String, ByVal baproblem As String, ByVal Remarks As String)

            _banetworkproblemid = banetworkproblemid
            _networkid = networkId
            _networkname = networkname
            _networkproblemid = networkproblemid
            _networkproblemcode = networkproblemcode
            _networkproblem = networkproblem
            _baproblemid = baproblemid
            _baproblemcode = baproblemcode
            _baproblem = baproblem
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
        Public Property banetworkproblemid() As Integer
            Get
                Return _banetworkproblemid
            End Get
            Set(ByVal Value As Integer)
                _banetworkproblemid = Value
            End Set
        End Property
        Public Property networkproblemid() As Integer
            Get
                Return _networkproblemid
            End Get
            Set(ByVal Value As Integer)
                _networkproblemid = Value
            End Set
        End Property
        Public Property baproblemid() As Integer
            Get
                Return _baproblemid
            End Get
            Set(ByVal Value As Integer)
                _baproblemid = Value
            End Set
        End Property
        Public Property networkId() As Integer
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
        Public Property networkproblemcode() As String
            Get
                Return _networkproblemcode
            End Get
            Set(ByVal Value As String)
                _networkproblemcode = Value
            End Set
        End Property
        Public Property networkproblem() As String
            Get
                Return _networkproblem
            End Get
            Set(ByVal Value As String)
                _networkproblem = Value
            End Set
        End Property
        Public Property baproblemcode() As String
            Get
                Return _baproblemcode
            End Get
            Set(ByVal Value As String)
                _baproblemcode = Value
            End Set
        End Property
        Public Property baproblem() As String
            Get
                Return _baproblem
            End Get
            Set(ByVal Value As String)
                _baproblem = Value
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
        'Public Function GetCustomersolutioncode() As BACustomerSolutionCodeCollection
        '    Query = " Select bacustomersolutionid,customerid,customername,customersolution,basolution,remarks from V_BACustomerSolutionCode " & WhereClause & OrderBy
        '    Return FillCustomersolutioncode(GetDataReader(Query), False)
        'End Function
        Public Function GetSwtProblemCodeInfo() As BASwtProblemCodeCollection
            Query = " select banetworkproblemid,networkid,networkname,networkproblemid,networkproblemcode,networkproblem,baproblemid,baproblemcode,baproblem,remarks from V_banetworkproblemcode " & WhereClause & OrderBy
            Return FillSwtproblemcodeInfo(GetDataReader(Query))
        End Function
        'Public Function GetNetworksolutioncode(ByVal isPopulated As Boolean) As CustomerSolutioncodeCollection

        'Dim SqlQuery As String = "Select customersolutionid,customerid,customername,solutioncode,solution,remarks from v_networksolutioncode " & WhereClause & OrderBy
        'Return FillCustomersolutioncode(GetDataReader(SqlQuery), isPopulated)
        'End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        'Private Function FillCustomersolutioncode(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BACustomerSolutionCodeCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BACustomerSolutionCodeCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New BAcustomerproblemcode(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read

        '            itmList.Add(New BAcustomerproblemcode(DataReader("bacustomersolutionid"), DataReader("customerid"), DataReader("customername"), DataReader("customersolution"), DataReader("basolution"), DataReader("remarks")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function
        Private Function FillSwtproblemcodeInfo(ByVal DataReader As SqlDataReader) As BASwtProblemCodeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BASwtProblemCodeCollection
            Dim fNextResult As Boolean = True
            'If Ispopulated Then itmList.Add(New BAcustomersolutioncode(Nothing, Nothing, Nothing, Nothing, "--SELECT--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BASwtProblemCode(DataReader("banetworkproblemid"), DataReader("networkId"), DataReader("networkname"), DataReader("networkproblemid"), DataReader("networkproblemcode"), DataReader("networkproblem"), DataReader("baproblemid"), DataReader("baproblemcode"), DataReader("baproblem"), DataReader("remarks")))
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

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkid", networkId)
            sqlParams(1) = New SqlParameter("@networkproblemid", networkproblemid)
            sqlParams(2) = New SqlParameter("@baproblemid", baproblemid)
            sqlParams(3) = New SqlParameter("@remarks", Remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertBANetworkproblemCode", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@banetworkproblemid", banetworkproblemid)
            sqlParams(1) = New SqlParameter("@networkid", networkId)
            sqlParams(2) = New SqlParameter("@networkproblemid", networkproblemid)
            sqlParams(3) = New SqlParameter("@baproblemid", baproblemid)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateBANetworkProblemCode", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@banetworkproblemid", banetworkproblemid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBANetworkproblemCode", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace