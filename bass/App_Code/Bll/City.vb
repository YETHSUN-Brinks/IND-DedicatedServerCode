
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class City
        Inherits System.ComponentModel.Component


       
        Private _cityid As Integer
        Private _stateid As Integer
        Private _citycode As String
        Private _cityname As String
        Private _statecode As String
        Private _statename As String
        Private _countrycode As String
        Private _countryname As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _GSTStateID As Integer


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
        'Public Sub New(ByVal cityId As Integer, ByVal stateId As Integer, ByVal Cityname As String, ByVal citycode As String, ByVal statename As String)

        '    _cityid = cityId
        '    _stateid = StateID
        '    _cityname = Cityname
        '    _citycode = citycode

        '    _remarks = Remarks
        '    '_statecode = statecode
        '    _statename = statename
        '    '_countrycode = countrycode
        '    '_countryname = countryname

        'End Sub
        Public Sub New(ByVal cityId As Integer, ByVal stateId As Integer, ByVal Cityname As String, ByVal citycode As String, ByVal remarks As String, ByVal statename As String)

            _cityid = cityId
            _stateid = stateId
            _cityname = Cityname
            _citycode = citycode

            _remarks = remarks
            '_statecode = statecode
            _statename = Statename
            '_countrycode = countrycode
            '_countryname = countryname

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

        Public Property CityId() As Integer
            Get

                Return _cityid
            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property 'cityId
        Public Property StateID() As Integer
            Get
                Return _stateid
            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property 'stateId

        Public Property CityCode() As String
            Get
                Return _citycode
            End Get
            Set(ByVal Value As String)
                _citycode = Value
            End Set
        End Property 'citycode

        Public Property Cityname() As String
            Get
                Return _cityname
            End Get
            Set(ByVal Value As String)
                _cityname = Value
            End Set
        End Property 'cityname

        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks

        Public Property StateCode() As String
            Get
                Return _statecode
            End Get
            Set(ByVal Value As String)
                _statecode = Value
            End Set
        End Property 'statecode

        Public Property Statename() As String
            Get
                Return _statename
            End Get
            Set(ByVal Value As String)
                _statename = Value
            End Set
        End Property 'statename
        Public Property CountyCode() As String
            Get
                Return _countrycode
            End Get
            Set(ByVal Value As String)
                _countrycode = Value
            End Set
        End Property 'citycode
        Public Property countrycode() As String
            Get
                Return _countrycode
            End Get
            Set(ByVal Value As String)
                _countrycode = Value
            End Set
        End Property 'countrcodde
        Public Property countryname() As String
            Get
                Return _countryname
            End Get
            Set(ByVal Value As String)
                _countryname = Value
            End Set
        End Property 'countryname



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
        Public Property GSTStateID() As Integer
            Get

                Return _GSTStateID
            End Get
            Set(ByVal Value As Integer)
                _GSTStateID = Value
            End Set
        End Property

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function Getcity() As CityCollection
            Dim Query As String = " SELECT cityid,stateid,cityname,citycode,statename,remarks FROM v_city " & WhereClause & OrderBy
            Return Fillcitylist(GetDataReader(Query), False)
        End Function
        Public Function GetcityForBillToCust(ByVal Queryn As String) As CityCollection
            Dim Query As String = Queryn
            Return Fillcitylist(GetDataReader(Query), False)
        End Function

        Public Function Getcity(ByVal isPopulated As Boolean) As CityCollection
            Dim Query As String = " SELECT cityid,stateid,cityname,citycode,statename,remarks FROM v_city " & WhereClause & OrderBy
            Return Fillcitylist(GetDataReader(Query), isPopulated)
        End Function

        Private Function Fillcitylist(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As CityCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CityCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New city(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New city(DataReader("cityid"), DataReader("stateid"), DataReader("Cityname"), DataReader("citycode"), DataReader("remarks"), DataReader("statename")))

                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillcitylist
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        'Public Function GetcityList() As CityCollection

        '    Query = "Select cityid,citycode,cityname,statename,remarks from v_city " & WhereClause & OrderBy
        '    Return Fillcitylist(GetDataReader(Query), False)
        'End Function

        'Public Function GetcityList(ByVal isPopulated As Boolean) As CityCollection
        '    Dim SqlQuery As String = "Select cityid,citycode,cityname,statename,remarks from v_city " & WhereClause & OrderBy
        '    Return Fillcitylist(GetDataReader(SqlQuery), isPopulated)
        'End Function
        'Private Function Fillcity(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As CityCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CityCollection
        '    Dim fNextResult As Boolean = True
        '    ' If Ispopulated Then itmList.Add(New city(Nothing, "--Select --", "--Select --", "--Select --", "--Select --", "--Select --", ))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New city(DataReader("cityid"), DataReader("stateid"), DataReader("Cityname"), DataReader("citycode"), DataReader("remarks"), DataReader("statename")))


        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    'Disposing or dereferincing all the object
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillcity

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stateid", StateID)
            sqlParams(1) = New SqlParameter("@citycode", CityCode)
            sqlParams(2) = New SqlParameter("@cityname", Cityname)
            sqlParams(3) = New SqlParameter("@remarks", Remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@GSTStateID", GSTStateID)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_InsertCity", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(7) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@cityid", CityId)
            sqlparams(1) = New SqlParameter("@stateid", StateID)
            sqlparams(2) = New SqlParameter("@citycode", CityCode)
            sqlparams(3) = New SqlParameter("@cityname", Cityname)
            sqlparams(4) = New SqlParameter("@remarks", Remarks)
            sqlparams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(6) = New SqlParameter("@GSTStateID", GSTStateID)
            sqlparams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_UpdateCity", sqlparams)
            retvalue = sqlparams(7).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@cityid", CityId)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_DeleteCity", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class




End Namespace