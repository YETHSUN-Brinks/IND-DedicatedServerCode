Imports Admin
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin.BrinksArya.BusinessLogicLayer
    Public Class Security
        Inherits System.ComponentModel.Component
        Private _securityid As Integer
        Private _securitycode As String
        Private _security As String
        Private _remarks As String
        Private _isdeleted As String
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
        Public Sub New(ByVal Securityid As Integer, ByVal SecurityCode As String, ByVal Security As String, ByVal Remarks As String)
            _securityid = Securityid
            _securitycode = SecurityCode
            _security = Security
            _remarks = Remarks
        End Sub
        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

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

        Public Property Securityid() As Integer
            Get
                Return _securityid
            End Get
            Set(ByVal Value As Integer)
                _securityid = Value
            End Set
        End Property
        Public Property SecurityCode() As String
            Get
                Return _securitycode
            End Get
            Set(ByVal Value As String)
                _securitycode = Value
            End Set
        End Property
        Public Property Security() As String
            Get
                Return _security
            End Get
            Set(ByVal Value As String)
                _security = Value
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
        Public Property isdeleted() As String
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As String)
                _isdeleted = Value
            End Set
        End Property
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
        Public Function GetSecurity() As SecurityCollection
            Dim SqlQuery As String = "Select securityid,securitycode,security,remarks from V_Security " & WhereClause & OrderBy
            Return FillSecurity(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetSecurity(ByVal isPopulated As Boolean) As SecurityCollection
            Dim SqlQuery As String = "Select securityid,securitycode,security,remarks from V_Security " & WhereClause & OrderBy
            Return FillSecurity(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillSecurity(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As SecurityCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.SecurityCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New Security(Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Security(DataReader("Securityid"), DataReader("securitycode"), DataReader("security"), DataReader("remarks")))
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

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@securitycode", SecurityCode)
            sqlParams(1) = New SqlParameter("@security", Security)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@AddedBy", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertSecurity", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Edit() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@securityid", Securityid)
            sqlParams(1) = New SqlParameter("@securitycode", SecurityCode)
            sqlParams(2) = New SqlParameter("@security", Security)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateSecurity", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@SecurityID", Securityid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteSecurity", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace