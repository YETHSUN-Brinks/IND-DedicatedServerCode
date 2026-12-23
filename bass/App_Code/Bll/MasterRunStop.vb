Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class MasterRunStop
        Inherits System.ComponentModel.Component
        Private _masterruncitid As String
        Private _masterrunid As String
        Private _stopid As String
        Private _routeid As String
        Private _distencekm As String
        Private _stopname As String
        Private _locationaddres As String
        Private _cityid As String
        Private _cityname As String
        Private _landmarkid As String
        Private _landmarkname As String
        Private _pincode As String
        Private _phone As String
        Private _mobile As String
        Private _arrivaltime As String
        Private _srvicetypeid As String
        Private _remarks As String
        Private _updated As String
        Private _servicetype As String
        Private _servicesubgroupid As String
        Private _servicegroupid As String
        Private _servicesubgroup As String
        Private _customerid As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _stopdesc As String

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
        Public Sub New(ByVal masterruncitid As String, ByVal masterrunid As String, ByVal stopid As String, ByVal routeid As String, ByVal distencekm As String, ByVal stopname As String, ByVal locationaddres As String, ByVal cityid As String, ByVal cityname As String, ByVal landmarkid As String, ByVal landmarkname As String, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal arrivaltime As String, ByVal srvicetypeid As String, ByVal remarks As String, ByVal updated As String, ByVal servicetype As String, ByVal servicesubgroupid As String, ByVal servicegroupid As String, ByVal servicesubgroup As String, ByVal customerid As String, ByVal stopdesc As String)
            _masterruncitid = masterruncitid
            _masterrunid = masterrunid
            _stopid = stopid
            _routeid = routeid
            _distencekm = distencekm
            _stopname = stopname
            _locationaddres = locationaddres
            _cityid = cityid
            _cityname = cityname
            _landmarkid = landmarkid
            _landmarkname = landmarkname
            _pincode = pincode
            _phone = phone
            _mobile = mobile
            _arrivaltime = GetTimeFormat(arrivaltime)
            _srvicetypeid = srvicetypeid
            _remarks = remarks
            _updated = updated
            _servicetype = servicetype
            _servicesubgroupid = servicesubgroupid
            _servicegroupid = servicegroupid
            _servicesubgroup = servicesubgroup
            _customerid = customerid
            _stopdesc = stopdesc
        End Sub
        Private Function GetTimeFormat(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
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

        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal Value As String)
                _stopdesc = Value
            End Set
        End Property


        Public Property masterruncitid() As String
            Get
                Return _masterruncitid
            End Get
            Set(ByVal Value As String)
                _masterruncitid = Value
            End Set
        End Property

        Public Property masterrunid() As String
            Get
                Return _masterrunid
            End Get
            Set(ByVal Value As String)
                _masterrunid = Value
            End Set
        End Property

        Public Property stopid() As String
            Get
                Return _stopid
            End Get
            Set(ByVal Value As String)
                _stopid = Value
            End Set
        End Property

        Public Property routeid() As String
            Get
                Return _routeid
            End Get
            Set(ByVal Value As String)
                _routeid = Value
            End Set
        End Property

        Public Property distencekm() As String
            Get
                Return _distencekm
            End Get
            Set(ByVal Value As String)
                _distencekm = Value
            End Set
        End Property

        Public Property stopname() As String
            Get
                Return _stopname
            End Get
            Set(ByVal Value As String)
                _stopname = Value
            End Set
        End Property

        Public Property locationaddres() As String
            Get
                Return _locationaddres
            End Get
            Set(ByVal Value As String)
                _locationaddres = Value
            End Set
        End Property

        Public Property cityid() As String
            Get
                Return _cityid
            End Get
            Set(ByVal Value As String)
                _cityid = Value
            End Set
        End Property

        Public Property cityname() As String
            Get
                Return _cityname
            End Get
            Set(ByVal Value As String)
                _cityname = Value
            End Set
        End Property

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

        Public Property pincode() As String
            Get
                Return _pincode
            End Get
            Set(ByVal Value As String)
                _pincode = Value
            End Set
        End Property

        Public Property phone() As String
            Get
                Return _phone
            End Get
            Set(ByVal Value As String)
                _phone = Value
            End Set
        End Property

        Public Property mobile() As String
            Get
                Return _mobile
            End Get
            Set(ByVal Value As String)
                _mobile = Value
            End Set
        End Property

        Public Property arrivaltime() As String
            Get
                Return _arrivaltime
            End Get
            Set(ByVal Value As String)
                _arrivaltime = Value
            End Set
        End Property

        Public Property srvicetypeid() As String
            Get
                Return _srvicetypeid
            End Get
            Set(ByVal Value As String)
                _srvicetypeid = Value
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

        Public Property updated() As String
            Get
                Return _updated
            End Get
            Set(ByVal Value As String)
                _updated = Value
            End Set
        End Property

        Public Property servicetype() As String
            Get
                Return _servicetype
            End Get
            Set(ByVal Value As String)
                _servicetype = Value
            End Set
        End Property

        Public Property servicesubgroupid() As String
            Get
                Return _servicesubgroupid
            End Get
            Set(ByVal Value As String)
                _servicesubgroupid = Value
            End Set
        End Property

        Public Property servicegroupid() As String
            Get
                Return _servicegroupid
            End Get
            Set(ByVal Value As String)
                _servicegroupid = Value
            End Set
        End Property

        Public Property servicesubgroup() As String
            Get
                Return _servicesubgroup
            End Get
            Set(ByVal Value As String)
                _servicesubgroup = Value
            End Set
        End Property

        Public Property customerid() As String
            Get
                Return _customerid
            End Get
            Set(ByVal Value As String)
                _customerid = Value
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
        Public Function GetMasterRunStop(ByVal isPopulated As Boolean) As MasterRunStopColloection
            Dim SqlQuery As String = "Select masterruncitid,masterrunid,stopid,routeid,distencekm,stopname,locationaddres,cityid,cityname,landmarkid,landmarkname,pincode,phone,mobile,arrivaltime,srvicetypeid,isnull(remarks,'') as remarks,updated,servicetype,servicesubgroupid,servicegroupid,servicesubgroup,customerid,stopdesc from V_MasterRunStop " & WhereClause & OrderBy
            Return FillMasterRunStop(GetDataReader(SqlQuery), isPopulated)
        End Function
        
        Public Function FillMasterRunStop(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As MasterRunStopColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunStopColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New MasterRunStop(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New MasterRunStop(DataReader("masterruncitid"), DataReader("masterrunid"), DataReader("stopid"), DataReader("routeid"), DataReader("distencekm"), DataReader("stopname"), DataReader("locationaddres"), DataReader("cityid"), DataReader("cityname"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("arrivaltime"), DataReader("srvicetypeid"), DataReader("remarks"), DataReader("updated"), DataReader("servicetype"), DataReader("servicesubgroupid"), DataReader("servicegroupid"), DataReader("servicesubgroup"), DataReader("customerid"), DataReader("stopdesc")))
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

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlParams(1) = New SqlParameter("@stopid", stopid)
            sqlParams(2) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlParams(3) = New SqlParameter("@servicetypeid", srvicetypeid)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertMasterRunStop", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlparams(7) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterruncitid", masterruncitid)
            sqlparams(1) = New SqlParameter("@masterrunid", masterrunid)
            sqlparams(2) = New SqlParameter("@stopid", stopid)
            sqlparams(3) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlparams(4) = New SqlParameter("@servicetypeid", srvicetypeid)
            sqlparams(5) = New SqlParameter("@remarks", remarks)
            sqlparams(6) = New SqlParameter("@modifiedby", AddedBy)
            sqlparams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateMasterRunStop", sqlparams)
            retvalue = sqlparams(7).Value
            Return retvalue
        End Function 'Save

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteAtmreason", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
