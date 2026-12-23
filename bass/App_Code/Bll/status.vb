'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/16/2005
'Modified By    : VishalSingh
'Modified On    : 09/16/2005
'Path           : /bll/status.vb
'Version        : 1.0
'Description    : This is a source code file of UI branch.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class status
        Inherits System.ComponentModel.Component

        Private _statusid As Integer
        Private _parentid As Integer
        Private _statusname As String
        Private _statusparent As String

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
        Public Sub New(ByVal statusid As Integer, ByVal parentid As Integer, ByVal statusname As String, ByVal remarks As String, ByVal statusparent As String)
            _statusid = statusid
            _parentid = parentid
            _statusname = statusname
            _remarks = remarks
            _statusparent = statusparent
        End Sub
        Public Sub New(ByVal statusid As Integer, ByVal parentid As Integer, ByVal statusname As String, ByVal remarks As String)
            _statusid = statusid
            _parentid = parentid
            _statusname = statusname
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
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property
        Public Property statusparent() As String
            Get
                Return _statusparent
            End Get
            Set(ByVal Value As String)
                _statusparent = Value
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
        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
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
        Public Function Getstatus() As StatusCollection

            Query = " SELECT * FROM v_status " & WhereClause & OrderBy
            Return Fillstatus(GetDataReader(Query), False)
        End Function
        Public Function GetEmpStatus(ByVal isPopulated As Boolean) As StatusCollection

            Dim SqlQuery As String = "Select * from V_EmployeeStatus " & WhereClause & OrderBy
            Return Fillstatus(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Getstatus(ByVal isPopulated As Boolean) As StatusCollection

            Dim SqlQuery As String = "Select * from v_status " & WhereClause & OrderBy
            Return Fillstatus(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Getallstatusconfig(ByVal isPopulated As Boolean) As StatusCollection

            Query = " SELECT * FROM V_AllStatusConfig " & WhereClause & OrderBy
            Return Fillstatus(GetDataReader(Query), isPopulated)
        End Function
        Public Function Getallstatus() As StatusCollection

            Query = " SELECT * FROM v_allstatus " & WhereClause & OrderBy
            Return Fillstatus(GetDataReader(Query), False)
        End Function
        Public Function Getallstatus(ByVal isPopulated As Boolean) As StatusCollection

            Dim SqlQuery As String = "Select * from v_allstatus " & WhereClause & OrderBy
            Return Fillstatus(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function GetStatusWithParent(ByVal isPopulated As Boolean) As StatusCollection
            Dim SqlQuery As String = "Select * from V_StatusParent " & WhereClause & OrderBy
            Return FillPstatus(GetDataReader(SqlQuery), isPopulated)
        End Function


        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Fillstatus(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StatusCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StatusCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New status(Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New status(DataReader("statusid"), DataReader("parentid"), DataReader("statusname"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillstatus
        Private Function FillPstatus(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StatusCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StatusCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New status(Nothing, Nothing, "--Select--", Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New status(DataReader("statusid"), DataReader("parentid"), DataReader("statusname"), DataReader("remarks"), DataReader("parentstatus")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillstatus
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@statusid", statusid)
            sqlParams(1) = New SqlParameter("@parentid", parentid)
            sqlParams(2) = New SqlParameter("@statusname", statusname)
            sqlParams(3) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(4) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertStatus", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@statusid", statusid)
            sqlParams(1) = New SqlParameter("@parentid", parentid)
            sqlParams(2) = New SqlParameter("@statusname", statusname)
            sqlParams(3) = New SqlParameter("@remarks", Remarks)
            sqlParams(4) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updatestatus", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@statusid", statusid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletestatus", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace