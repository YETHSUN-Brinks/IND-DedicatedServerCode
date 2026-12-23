Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class atmsite
        Inherits System.ComponentModel.Component
        Private _atmsiteid As Integer
        Private _atmsitecode As String
        Private _atmsite As String
        Private _remarks As String
        Private _isdeleted As String

        Private _landmarkid As String
        Private _landmarkname As String
        Private _locationid As String
        Private _locationname As String
        Private _branchid As String
        Private _branchname As String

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
        Public Sub New(ByVal atmsiteid As Integer, ByVal atmsiteCode As String, ByVal atmsite As String, ByVal Remarks As String, ByVal landmarkid As String, ByVal landmarkname As String, ByVal locationid As String, ByVal locationname As String, ByVal branchid As String, ByVal branchname As String)
            _atmsiteid = atmsiteid
            _atmsitecode = atmsiteCode
            _atmsite = atmsite
            _remarks = Remarks
            _landmarkid = landmarkid
            _landmarkname = landmarkname
            _locationid = locationid
            _locationname = locationname
            _branchid = branchid
            _branchname = branchname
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

        Public Property landmarkid() As String
            Get
                Return _landmarkid
            End Get
            Set(ByVal Value As String)
                _landmarkid = Value
            End Set
        End Property

        Public Property landmarkname() As String
            Get
                Return _landmarkname
            End Get
            Set(ByVal Value As String)
                _landmarkname = Value
            End Set
        End Property

        Public Property locationid() As String
            Get
                Return _locationid
            End Get
            Set(ByVal Value As String)
                _locationid = Value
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

        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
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
        Public Property atmsiteid() As Integer
            Get
                Return _atmsiteid
            End Get
            Set(ByVal Value As Integer)
                _atmsiteid = Value
            End Set
        End Property
        Public Property atmsiteCode() As String
            Get
                Return _atmsitecode
            End Get
            Set(ByVal Value As String)
                _atmsitecode = Value
            End Set
        End Property
        Public Property atmsite() As String
            Get
                Return _atmsite
            End Get
            Set(ByVal Value As String)
                _atmsite = Value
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
        Public Function Getatmsite() As atmsiteCollection
            Dim SqlQuery As String = "Select atmsiteid,atmsitecode,atmsite,remarks,landmarkid,landmarkname,locationid,locationname,branchid,branchname from V_atmsite " & WhereClause & OrderBy
            Return Fillatmsite(GetDataReader(SqlQuery), False)
        End Function
        Public Function Getatmsite(ByVal isPopulated As Boolean) As atmsiteCollection
            Dim SqlQuery As String = "Select atmsiteid,atmsitecode,atmsite,remarks,landmarkid,landmarkname,locationid,locationname,branchid,branchname from V_atmsite " & WhereClause & OrderBy
            Return Fillatmsite(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function Fillatmsite(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As atmsiteCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.atmsiteCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New atmsite(Nothing, Nothing, "--Select-", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New atmsite(DataReader("atmsiteid"), DataReader("atmsitecode"), DataReader("atmsite"), DataReader("remarks"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("locationid"), DataReader("locationname"), DataReader("branchid"), DataReader("branchname")))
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
            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@LANDMARKID", landmarkid)
            sqlParams(1) = New SqlParameter("@locationid", locationid)
            sqlParams(2) = New SqlParameter("@atmsitecode", atmsiteCode)
            sqlParams(3) = New SqlParameter("@atmsite", atmsite)
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@AddedBy", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Insertatmsite", sqlParams)
            RetValue = sqlParams(6).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Edit() As Integer
            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmsiteid", atmsiteid)
            sqlParams(1) = New SqlParameter("@LANDMARKID", landmarkid)
            sqlParams(2) = New SqlParameter("@locationid", locationid)
            sqlParams(3) = New SqlParameter("@atmsitecode", atmsiteCode)
            sqlParams(4) = New SqlParameter("@atmsite", atmsite)
            sqlParams(5) = New SqlParameter("@remarks", remarks)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Updateatmsite", sqlParams)
            RetValue = sqlParams(7).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmsiteID", atmsiteid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Deleteatmsite", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace