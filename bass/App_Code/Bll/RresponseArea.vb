Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class responsearea
        Inherits System.ComponentModel.Component

        Private _responsezoneid As Integer
        Private _customerid As Integer
        Private _customername As String
        Private _responsearea As String
        Private _responsezone As String
        Private _responsetime1 As Integer
        Private _responsetime2 As Integer
        Private _responsetime3 As Integer
        Private _remarks As String
        Private _isdeleted As String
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
        Public Sub New(ByVal responsezoneid As Integer, ByVal customerid As Integer, ByVal customername As String, ByVal responsezone As String, ByVal responsetime1 As Integer, ByVal responsetime2 As Integer, ByVal responsetime3 As Integer, ByVal remarks As String, ByVal isdeleted As String)
            _responsezoneid = responsezoneid
            _customerid = customerid
            _customername = customername
            _responsezone = responsezone
            _responsetime1 = responsetime1
            _responsetime2 = responsetime2
            _responsetime3 = responsetime3
            _remarks = remarks
            _isdeleted = isdeleted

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
        Public Property responsezoneid() As Integer
            Get
                Return _responsezoneid
            End Get
            Set(ByVal Value As Integer)
                _responsezoneid = Value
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
        Public Property responsearea() As String
            Get
                Return _responsearea
            End Get
            Set(ByVal Value As String)
                _responsearea = Value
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
        Public Property responsezone() As String
            Get
                Return _responsezone
            End Get
            Set(ByVal Value As String)
                _responsezone = Value
            End Set
        End Property
        Public Property responsetime1() As Integer
            Get
                Return _responsetime1
            End Get
            Set(ByVal Value As Integer)
                _responsetime1 = Value
            End Set
        End Property
        Public Property responsetime2() As Integer
            Get
                Return _responsetime2
            End Get
            Set(ByVal Value As Integer)
                _responsetime2 = Value
            End Set
        End Property
        Public Property responsetime3() As Integer
            Get
                Return _responsetime3
            End Get
            Set(ByVal Value As Integer)
                _responsetime3 = Value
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
        Public Function Getresponsearea() As responseareaCollection
            Query = " SELECT * FROM v_responsearea " & WhereClause & OrderBy
            Return Fillresponsearea(GetDataReader(Query), False)
        End Function
        Public Function Getresponsearea(ByVal isPopulated As Boolean) As responseareaCollection

            Dim SqlQuery As String = "Select * from v_responsearea " & WhereClause & OrderBy
            Return Fillresponsearea(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillresponsearea(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As responseareaCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.responseareaCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New responsearea(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New responsearea(DataReader("responsezoneid"), DataReader("customerid"), DataReader("customername"), DataReader("responsezone"), DataReader("responsetime1"), DataReader("responsetime2"), DataReader("responsetime3"), DataReader("remarks"), DataReader("isdeleted")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillresponsearea
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@customerid", "1")
            sqlParams(1) = New SqlParameter("@responsezone", responsezone)
            sqlParams(2) = New SqlParameter("@responsetime1", responsetime1)
            sqlParams(3) = New SqlParameter("@responsetime2", responsetime2)
            sqlParams(4) = New SqlParameter("@responsetime3", responsetime3)
            sqlParams(5) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(6) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Insertresponsearea", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue


        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@responsezoneid", responsezoneid)
            sqlParams(1) = New SqlParameter("@customerid", "1")
            sqlParams(2) = New SqlParameter("@responsezone", responsezone)
            sqlParams(3) = New SqlParameter("@responsetime1", responsetime1)
            sqlParams(4) = New SqlParameter("@responsetime2", responsetime2)
            sqlParams(5) = New SqlParameter("@responsetime3", responsetime3)
            sqlParams(6) = New SqlParameter("@remarks", Remarks)
            sqlParams(7) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updateresponsearea", sqlParams)
            RetValue = sqlParams(8).Value

            sqlParams = Nothing
            Return RetValue

        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@responsezoneid", responsezoneid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deleteresponsearea", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace