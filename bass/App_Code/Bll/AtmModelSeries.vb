Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class atmModelSeries
        Inherits System.ComponentModel.Component
        Private _atmmodelseriesid As Integer
        Private _atmmodelid As Integer
        Private _atmseries As String
        Private _atmmodelcode As String
        Private _atmmodel As String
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

            '   InitializeComponent()
            'Add any initialization after the InitializeComponent() call

        End Sub
        Public Sub New(ByVal atmmodelseriesid As Integer, ByVal atmodelid As Integer, ByVal atmseries As String, ByVal atmmodel As String, ByVal atmmodelcode As String, ByVal remarks As String)
            _atmmodelseriesid = atmmodelseriesid
            _atmmodelid = atmodelid
            _atmseries = atmseries
            _atmmodelcode = atmmodelcode
            _atmmodel = atmmodel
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


#End Region
        Public Property atmModelid() As Integer
            Get
                Return _atmmodelid
            End Get
            Set(ByVal Value As Integer)
                _atmmodelid = Value
            End Set
        End Property
        Public Property atmModelseriesid() As Integer
            Get
                Return _atmmodelseriesid
            End Get
            Set(ByVal Value As Integer)
                _atmmodelseriesid = Value
            End Set
        End Property
        Public Property atmseries() As String
            Get
                Return _atmseries
            End Get
            Set(ByVal Value As String)
                _atmseries = Value
            End Set
        End Property
        Public Property atmmodel() As String
            Get
                Return _atmmodel
            End Get
            Set(ByVal Value As String)
                _atmmodel = Value
            End Set
        End Property
        Public Property atmmodelcode() As String
            Get
                Return _atmmodelcode
            End Get
            Set(ByVal Value As String)
                _atmmodelcode = Value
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
        Public Function Get_atmModelSeries() As AtmModelSeriesCollection
            Dim SqlQuery As String = "Select atmmodelseriesid,atmmodelid,atmseries,atmmodel,atmmodelcode,remarks from V_atmmodelseries  " & WhereClause & " " & OrderBy
            Return Fill_atmseriesData(GetDataReader(SqlQuery), False)
        End Function
        Public Function Get_atmseriesData(ByVal isPopulated As Boolean) As AtmModelSeriesCollection
            Dim SqlQuery As String = "Select atmmodelseriesid,atmmodelid,atmseries,atmmodel,atmmodelcode,remarks from  V_atmmodelseries " & WhereClause & " " & OrderBy
            Return Fill_atmseriesData(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Fill_atmseriesData(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmModelSeriesCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmModelSeriesCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New atmModelSeries(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New atmModelSeries(DataReader("atmmodelseriesid"), DataReader("atmmodelid"), DataReader("atmseries"), DataReader("atmmodel"), DataReader("atmmodelcode"), DataReader("remarks")))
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


        ' ********************************************************************************
        '  Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmmodelid", atmModelid)
            sqlParams(1) = New SqlParameter("@atmseries", atmseries)
            sqlParams(2) = New SqlParameter("@atmmodelcode", atmmodelcode)
            sqlParams(3) = New SqlParameter("@remarks", remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertATMModelSeries", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmmodelseriesid", atmModelseriesid)
            sqlparams(1) = New SqlParameter("@atmmodelid", atmModelid)
            sqlparams(2) = New SqlParameter("@atmseries", atmseries)
            sqlparams(3) = New SqlParameter("@atmmodelcode", atmmodelcode)
            sqlparams(4) = New SqlParameter("@remarks", remarks)
            sqlparams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateAtmModelSeries", sqlparams)
            retvalue = sqlparams(6).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmmodelseriesid", atmModelseriesid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteAtmModelSeries", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
