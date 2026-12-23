Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BAcustomersolutioncode
        Inherits System.ComponentModel.Component
        Dim _bacustomersolutionid As Integer
        Dim _customersolutionid As Integer
        Dim _customerid As Integer
        Dim _basolutionid As Integer
        Dim _customername As String
        Dim _customersolution As String
        Dim _basolution As String
        Dim _remarks As String
        Dim _customercode As String
        Dim _customersolutioncode As String
        Dim _basolutioncode As String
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
        'bacustomersolutionid,customerid,customername,customersolution,basolution,remarks
        Public Sub New(ByVal bacustomersolutionid As Integer, ByVal customerid As Integer, ByVal customername As String, ByVal customersolution As String, ByVal basolution As String, ByVal remarks As String)
            _bacustomersolutionid = bacustomersolutionid
            _customerid = customerid
            _customername = customername
            _customersolution = customersolution
            _basolution = basolution
            _remarks = remarks
        End Sub
        Public Sub New(ByVal bacustomersolutionid As Integer, ByVal customerid As Integer, ByVal customercode As String, ByVal customername As String, ByVal customersolutionid As Integer, ByVal customersolutioncode As String, ByVal customersolution As String, ByVal basolutionid As Integer, ByVal basolutioncode As String, ByVal basolution As String, ByVal Remarks As String)
            _bacustomersolutionid = bacustomersolutionid
            _customerid = customerid
            _customercode = customercode
            _customername = customername
            _customersolutionid = customersolutionid
            _customersolutioncode = customersolutioncode
            _customersolution = customersolution
            _basolutionid = basolutionid
            _basolutioncode = basolutioncode
            _basolution = basolution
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
        Public Property bacustomersolutionid() As Integer
            Get
                Return _bacustomersolutionid
            End Get
            Set(ByVal Value As Integer)
                _bacustomersolutionid = Value
            End Set
        End Property
        Public Property customersolutionid() As Integer
            Get
                Return _customersolutionid
            End Get
            Set(ByVal Value As Integer)
                _customersolutionid = Value
            End Set
        End Property
        Public Property basolutionid() As Integer
            Get
                Return _basolutionid
            End Get
            Set(ByVal Value As Integer)
                _basolutionid = Value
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
        Public Property customersolutioncode() As String
            Get
                Return _customersolutioncode
            End Get
            Set(ByVal Value As String)
                _customersolutioncode = Value
            End Set
        End Property
        Public Property customersolution() As String
            Get
                Return _customersolution
            End Get
            Set(ByVal Value As String)
                _customersolution = Value
            End Set
        End Property
        Public Property basolutioncode() As String
            Get
                Return _basolutioncode
            End Get
            Set(ByVal Value As String)
                _basolutioncode = Value
            End Set
        End Property
        Public Property basolution() As String
            Get
                Return _basolution
            End Get
            Set(ByVal Value As String)
                _basolution = Value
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
        Public Function GetCustomerSolutionCodeInfo() As BACustomerSolutionCodeCollection
            Query = " SELECT bacustomersolutionid,customerid,customercode,customername,customersolutionid,customersolutioncode,customersolution,basolutionid,basolutioncode,basolution,Remarks FROM V_BACustomerSolutionCode " & WhereClause & OrderBy
            Return FillCustomersolutioncodeInfo(GetDataReader(Query))
        End Function
        'Public Function GetNetworksolutioncode(ByVal isPopulated As Boolean) As CustomerSolutioncodeCollection

        'Dim SqlQuery As String = "Select customersolutionid,customerid,customername,solutioncode,solution,remarks from v_networksolutioncode " & WhereClause & OrderBy
        'Return FillCustomersolutioncode(GetDataReader(SqlQuery), isPopulated)
        'End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function FillCustomersolutioncode(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BACustomerSolutionCodeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BACustomerSolutionCodeCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New BAcustomersolutioncode(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New BAcustomersolutioncode(DataReader("bacustomersolutionid"), DataReader("customerid"), DataReader("customername"), DataReader("customersolution"), DataReader("basolution"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function
        Private Function FillCustomersolutioncodeInfo(ByVal DataReader As SqlDataReader) As BACustomerSolutionCodeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BACustomerSolutionCodeCollection
            Dim fNextResult As Boolean = True
            'If Ispopulated Then itmList.Add(New BAcustomersolutioncode(Nothing, Nothing, Nothing, Nothing, "--SELECT--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New BAcustomersolutioncode(DataReader("bacustomersolutionid"), DataReader("customerid"), DataReader("customercode"), DataReader("customername"), DataReader("customersolutionid"), DataReader("customersolutioncode"), DataReader("customersolution"), DataReader("basolutionid"), DataReader("basolutioncode"), DataReader("basolution"), DataReader("remarks")))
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
            sqlParams(0) = New SqlParameter("@Customerid", customerid)
            sqlParams(1) = New SqlParameter("@Customersolutionid", customersolutionid)
            sqlParams(2) = New SqlParameter("@basolutionid", basolutionid)
            sqlParams(3) = New SqlParameter("@remarks", Remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertBACustomerSolutionCode", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@bacustomersolutionid", bacustomersolutionid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@customersolutionid", customersolutionid)
            sqlParams(3) = New SqlParameter("@basolutionid", basolutionid)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateBACustomerSolutionCode", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@baCustomersolutionid", bacustomersolutionid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBACustomerSolutionCode", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace