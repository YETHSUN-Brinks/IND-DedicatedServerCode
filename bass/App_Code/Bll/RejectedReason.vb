Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class RejectedReason
        Inherits System.ComponentModel.Component
        Private _rejectedreasonid As Integer
        Private _parentid As Integer
        Private _rejectedreason As String
        Private _branchid As Integer
        Private _branchname As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _atmdetailid As Integer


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

        Public Sub New(ByVal rejectedreasonid As Integer, ByVal parentid As Integer, ByVal rejectedreason As String, ByVal remarks As String)
            _rejectedreasonid = rejectedreasonid
            _parentid = parentid
            _rejectedreason = rejectedreason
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

        Public Property rejectedreasonid() As Integer
            Get
                Return _rejectedreasonid
            End Get
            Set(ByVal Value As Integer)
                _rejectedreasonid = Value
            End Set
        End Property
        Public Property parentid() As Integer
            Get
                Return _parentid
            End Get
            Set(ByVal Value As Integer)
                _parentid = Value
            End Set
        End Property
        Public Property atmdetailid() As Integer
            Get
                Return _atmdetailid
            End Get
            Set(ByVal Value As Integer)
                _atmdetailid = Value
            End Set
        End Property

        Public Property rejectedreason() As String
            Get
                Return _rejectedreason
            End Get
            Set(ByVal Value As String)
                _rejectedreason = Value
            End Set
        End Property
        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property
        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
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
        Public Function GetRejectReason() As SqlDataReader
            Dim SqlQuery As String = "select rejectedreasonid,parentid,rejectedreason,isnull(remarks,'') remarks from V_rejectedreason  " & WhereClause & " " & OrderBy
            Return (GetDataReader(SqlQuery))
        End Function
        Public Function Get_atmrejectedreason() As RejectedReasonCollection
            Dim SqlQuery As String = "select rejectedreasonid,parentid,rejectedreason,isnull(remarks,'') remarks from V_rejectedreason  " & WhereClause & " " & OrderBy
            Return Fill_Atmrejectedreason(GetDataReader(SqlQuery), False)
        End Function
        Public Function Get_atmrejectedreason(ByVal isPopulated As Boolean) As RejectedReasonCollection
            Dim SqlQuery As String = "select rejectedreasonid,parentid,rejectedreason,isnull(remarks,'') remarks from V_rejectedreason  " & WhereClause & " " & OrderBy
            Return Fill_Atmrejectedreason(GetDataReader(SqlQuery), isPopulated)
        End Function
        ' New Function for Stop Cancel Reason (Start) as on 13-04-2009
        Public Function Get_StopCancelReasson(ByVal isPopulated As Boolean) As RejectedReasonCollection
            Dim SqlQuery As String = "select rejectedreasonid,parentid,rejectedreason,remarks from V_StopCancelReasson   " & WhereClause & " " & OrderBy
            Return Fill_Atmrejectedreason(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Get_AtmCancelReasson(ByVal isPopulated As Boolean) As RejectedReasonCollection
            Dim SqlQuery As String = "select rejectedreasonid,parentid,rejectedreason,remarks from V_AtmCancelReasson   " & WhereClause & " " & OrderBy
            Return Fill_Atmrejectedreason(GetDataReader(SqlQuery), isPopulated)
        End Function
        ' New Function for Stop Cancel Reason (End)


        Public Function Fill_Atmrejectedreason(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As RejectedReasonCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.RejectedReasonCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RejectedReason(Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RejectedReason(DataReader("rejectedreasonid"), DataReader("parentid"), DataReader("rejectedreason"), DataReader("remarks")))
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

            sqlParams(0) = New SqlParameter("@rejectedreason", rejectedreason)
            sqlParams(1) = New SqlParameter("@parentid", parentid)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertRejectedReason", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Reject() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmdetailid", atmdetailid)
            sqlParams(1) = New SqlParameter("@rejectedreasonid", rejectedreasonid)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RejectATM", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function RejectTransfer() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmdetailid", atmdetailid)
            sqlParams(1) = New SqlParameter("@rejectedreasonid", rejectedreasonid)
            sqlParams(2) = New SqlParameter("@remarks", remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RejectATMTR", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@rejectedreasonid", rejectedreasonid)
            sqlparams(1) = New SqlParameter("@rejectedreason", rejectedreason)
            sqlparams(2) = New SqlParameter("@parentid", parentid)
            sqlparams(3) = New SqlParameter("@remarks", remarks)
            sqlparams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateRejectedReason", sqlparams)
            retvalue = sqlparams(5).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save 2603105

        Public Function Deletes() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@rejectedreasonid", rejectedreasonid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteRejectedReasons", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@rejectedreasonid", rejectedreasonid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteRejectedReason", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
