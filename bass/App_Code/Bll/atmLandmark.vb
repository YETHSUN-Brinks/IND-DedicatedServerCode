Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class atmLandmark
        Inherits System.ComponentModel.Component
        Private _atmLandmarkid As Integer
        Private _atmLandmarkname As String
        Private _locationid As Integer
        Private _locationname As String
        Private _branchid As Integer
        Private _branchname As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer


#Region " Component Designer generated code "

        Public Property locationid() As Integer
            Get
                Return _locationid
            End Get
            Set(ByVal Value As Integer)
                _locationid = Value
            End Set
        End Property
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

        Public Sub New(ByVal atmLandmarkid As Integer, ByVal atmLandmarkname As String, ByVal branchid As Integer, ByVal branchname As String, ByVal remarks As String, ByVal locationid As Integer, ByVal locationname As String)
            _atmLandmarkid = atmLandmarkid
            _atmLandmarkname = atmLandmarkname
            _branchid = branchid
            _branchname = branchname
            _remarks = remarks
            _locationid = locationid
            _locationname = locationname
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

        Public Property atmLandmarkid() As Integer
            Get
                Return _atmLandmarkid
            End Get
            Set(ByVal Value As Integer)
                _atmLandmarkid = Value
            End Set
        End Property
        Public Property atmLandmarkname() As String
            Get
                Return _atmLandmarkname
            End Get
            Set(ByVal Value As String)
                _atmLandmarkname = Value
            End Set
        End Property
        Public Property locationname() As String
            Get
                Return _locationname
            End Get
            Set(ByVal Value As String)
                _locationname = Value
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

        Public Function Get_atmLandmark() As AtmLandmarkCollection
            Dim SqlQuery As String = "Select landmarkid,landmarkname,branchid,branchname,remarks,isnull(locationid,0)as locationid,locationname from V_atmLandmark  " & WhereClause & " " & OrderBy
            Return Fill_AtmLandmark(GetDataReader(SqlQuery), False)
        End Function
        Public Function Get_atmLandmark(ByVal isPopulated As Boolean) As AtmLandmarkCollection
            Dim SqlQuery As String = "Select landmarkid,landmarkname,branchid,branchname,remarks,locationid,locationname from V_atmLandmark  " & WhereClause & " " & OrderBy
            Return Fill_AtmLandmark(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function Fill_AtmLandmark(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmLandmarkCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmLandmarkCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New atmlandmark(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New atmlandmark(DataReader("landmarkid"), DataReader("landmarkname"), DataReader("branchid"), DataReader("branchname"), DataReader("remarks"), DataReader("locationid"), DataReader("locationname")))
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

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@landmarkname", atmLandmarkname)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@locationid", locationid)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAtmLandmark", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@landmarkid", atmLandmarkid)
            sqlparams(1) = New SqlParameter("@landmarkname", atmLandmarkname)
            sqlparams(2) = New SqlParameter("@locationid", locationid)
            sqlparams(3) = New SqlParameter("@branchid", branchid)
            sqlparams(4) = New SqlParameter("@remarks", remarks)
            sqlparams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateAtmLandmark", sqlparams)
            retvalue = sqlparams(6).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@landmarkid", atmLandmarkid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteAtmLandmark", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace

