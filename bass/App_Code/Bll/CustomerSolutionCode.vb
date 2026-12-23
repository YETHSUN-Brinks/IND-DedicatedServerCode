Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class customersolutioncode
        Inherits System.ComponentModel.Component
        Dim _customersolutionid As Integer
        Dim _customerid As Integer
        Dim _customername As String
        Dim _solutioncode As String
        Dim _solution As String
        Dim _remarks As String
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
        Public Sub New(ByVal customersolutionid As Integer, ByVal customerid As Integer, ByVal customername As String, ByVal solutioncode As String, ByVal solution As String, ByVal remarks As String)
            _customersolutionid = customersolutionid
            _customerid = customerid
            _customername = customername
            _solutioncode = solutioncode
            _solution = solution
            _remarks = remarks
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
        Public Property customersolutionid() As Integer
            Get
                Return _customersolutionid
            End Get
            Set(ByVal Value As Integer)
                _customersolutionid = Value
            End Set
        End Property
        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property
        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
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
        Public Function GetCustomersolutioncode(ByVal isPopulated As Boolean) As CustomerSolutioncodeCollection
            Query = " Select customersolutionid,customerid,customername,solutioncode,solution,remarks from V_CutomerSolutionCode " & WhereClause & OrderBy
            Return FillCustomersolutioncode(GetDataReader(Query), isPopulated)
        End Function
        Public Function GetCustomersolutioncode() As CustomerSolutioncodeCollection
            Query = " Select customersolutionid,customerid,customername,solutioncode,solution,remarks from V_CutomerSolutionCode " & WhereClause & OrderBy
            Return FillCustomersolutioncode(GetDataReader(Query), False)
        End Function
        Public Function GetNetworksolutioncode(ByVal isPopulated As Boolean) As CustomerSolutioncodeCollection
            Dim SqlQuery As String = "Select customersolutionid,customerid,customername,solutioncode,solution,remarks from v_networksolutioncode " & WhereClause & OrderBy
            Return FillCustomersolutioncode(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function FillCustomersolutioncode(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As CustomerSolutioncodeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CustomerSolutioncodeCollection

            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New customersolutioncode(Nothing, Nothing, Nothing, Nothing, "--SELECT--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New customersolutioncode(DataReader("customersolutionid"), DataReader("customerid"), DataReader("customername"), DataReader("solutioncode"), DataReader("solution"), DataReader("remarks")))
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
            sqlParams(0) = New SqlParameter("@customerid", customerid)
            sqlParams(1) = New SqlParameter("@solutioncode", solutioncode)
            sqlParams(2) = New SqlParameter("@solution", solution)
            sqlParams(3) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(4) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertCustomersolutioncode", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@customersolutionid", Me.customersolutionid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@solutioncode", solutioncode)
            sqlParams(3) = New SqlParameter("@solution", solution)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..sp_updateCustomersolutioncode", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Customersolutionid", customersolutionid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteCustomerSolutionCode", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace