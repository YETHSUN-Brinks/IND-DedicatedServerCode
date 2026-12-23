Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections

Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class SpokeLocation
        Inherits System.ComponentModel.Component

        Private _spokelocationid As Integer
        Private _branchid As Integer
        Private _branchname As String
        Private _spokelocation As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer



        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub

        Public Sub New()
            MyBase.New()
        End Sub

        Public Sub New(ByVal spokelocationid As Integer, ByVal branchid As Integer, ByVal branchname As String, ByVal spokelocation As String, ByVal addedby As String)
            _spokelocationid = spokelocationid
            _branchid = branchid
            _branchname = branchname
            _spokelocation = spokelocation
            _addedby = addedby

        End Sub

        Public Property spokelocationid() As Integer
            Get
                Return _spokelocationid
            End Get
            Set(ByVal Value As Integer)
                _spokelocationid = Value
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

        Public Property spokelocation() As String
            Get
                Return _spokelocation
            End Get
            Set(ByVal Value As String)
                _spokelocation = Value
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

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function GetSpokelocation() As SpokeLocationCollection
            Dim SqlQuery As String = "select distinct branchid,branchname,spokelocationid,spokelocation,addedon,addedby  from V_SpokeLocation" & WhereClause & OrderBy
            Return Fill_SpokeLocationDist(GetDataReader(SqlQuery), False)
        End Function

        Public Function Get_SpokelocationDist(ByVal isPopulated As Boolean) As SpokeLocationCollection
            Dim SqlQuery As String = "select distinct branchid,branchname,spokelocationid,spokelocation,addedon,addedby  from V_SpokeLocation " & WhereClause & " " & OrderBy
            Return Fill_SpokeLocationDist(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function Fill_SpokeLocation(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As SpokeLocationCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.SpokeLocationCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New SpokeLocation(Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New SpokeLocation(DataReader("spokelocationid"), DataReader("branchid"), DataReader("branchname"), DataReader("spokelocation"), DataReader("addedby")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function Fill_SpokeLocationDist(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As SpokeLocationCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.SpokeLocationCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New SpokeLocation(Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New SpokeLocation(DataReader("spokelocationid"), DataReader("branchid"), DataReader("branchname"), DataReader("spokelocation"), DataReader("addedby")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@spokelocation", spokelocation)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertSpokeLocation", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(4) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@spokelocationid", spokelocationid)
            sqlparams(1) = New SqlParameter("@branchid", branchid)
            sqlparams(2) = New SqlParameter("@spokelocation", spokelocation)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateSpokeLocation", sqlparams)
            retvalue = sqlparams(4).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@spokelocationid", spokelocationid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteSpokeLocation", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
