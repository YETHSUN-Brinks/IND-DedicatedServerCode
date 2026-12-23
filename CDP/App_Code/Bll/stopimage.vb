Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class stopimage
        Inherits System.ComponentModel.Component
        Private _stopid As Integer
        Private _customerid As Integer
        Private _billtocustomername As String
        Private _branchid As String
        Private _branchcode As String
        Private _branchname As String
        Private _customername As String
        Private _distencekm As Double
        Private _locationname As String
        Private _locationid As Integer
        Private _locationaddres As String
        Private _address As String
        Private _stopname As String
        Private _landmarkid As Integer
        Private _srvicetypeid As Integer
        Private _servicetype As String
        Private _servicesubgroupid As Integer
        Private _servicesubgroup As String
        Private _servicegroup As String
        Private _servicegroupid As Integer
        Private _lobid As Integer
        Private _lob As String
        Private _landmarkname As String
        Private _countrycode As String
        Private _countryname As String
        Private _zoneid As Integer
        Private _zonename As String
        Private _stateid As Integer
        Private _stoptypeid As Integer
        Private _statecode As String
        Private _statename As String
      
        Private _cityid As Integer
        Private _citycode As String
        Private _cityname As String
        Private _pincode As String
        Private _phone As String
        Private _faxno As String
        Private _mobile As String
        Private _emailid As String
        Private _countryid As Integer
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _routeid As String
        Private _routeno As Integer
        Private _billtocustomerid As Integer
        Private _arrivaltime As String
        Private _masterruncitid As String
        Private _statusid As Integer
        Private _statusname As String
        Private _stopdesc As String
        Private _clientcode As String
        Private _hierarchycode As String
        Private _accountno As String
        Private _fromdate As String
        Private _todate As String
        Private _customer As String
        Private _depslipno As String
        Private _photoid As String
        Private _dailyrunstopid As Integer
        Private _routetype As String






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
        'Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal billtocustomernameid As Integer, ByVal billtocustomernamename As String, ByVal countryid As Integer, ByVal countrycode As String, ByVal countryname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal stateid As Integer, ByVal statecode As String, ByVal statename As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal distencekm As Double, ByVal locationname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String)
        Public Sub New(ByVal stopid As Integer, ByVal branchid As String, ByVal branchcode As String, ByVal branchname As String, ByVal customerid As Integer, ByVal customername As String, ByVal distencekm As Double, ByVal stopname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal landmarkname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal srvicetypeid As Integer, ByVal servicetype As String, ByVal servicesubgroupid As Integer, ByVal servicesubgroup As String, ByVal servicegroupid As Integer, ByVal servicegroup As String, ByVal lobid As Integer, ByVal lob As String, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String, ByVal routeid As String, ByVal routeno As Integer, ByVal stateid As Integer, ByVal statename As String, ByVal statecode As String, ByVal locationname As String, ByVal locationid As Integer, ByVal statusid As Integer, ByVal statusname As String, ByVal stopdesc As String, ByVal stoptypeid As Integer, ByVal routetype As String)
            _stopid = stopid
            _stoptypeid = stoptypeid
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _customerid = customerid
            _customername = customername
            '   _address = address
            _distencekm = distencekm
            _stopname = stopname
            _locationaddres = locationaddres
            _landmarkid = landmarkid
            '_landmarkname = landmarkname
            _locationname = locationname
            _locationid = locationid
            _cityid = cityid
            _citycode = citycode
            _cityname = cityname
            _srvicetypeid = srvicetypeid
            _servicetype = servicetype
            _servicesubgroupid = servicesubgroupid
            _servicesubgroup = servicesubgroup
            _servicegroupid = servicegroupid
            _servicegroup = servicegroup
            _lobid = lobid
            _lob = lob
            _pincode = pincode
            _phone = phone
            _mobile = mobile
            _remarks = remarks
            _routeid = routeid
            _routeno = routeno
            _stateid = stateid
            _statecode = statecode
            _statename = statename
            _locationname = locationname
            _locationid = locationid
            _statusid = statusid
            _statusname = statusname
            _stopdesc = stopdesc
            _routetype = routetype
        End Sub
        Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal distencekm As Double, ByVal stopname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal landmarkname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal srvicetypeid As Integer, ByVal servicetype As String, ByVal servicesubgroupid As Integer, ByVal servicesubgroup As String, ByVal servicegroupid As Integer, ByVal servicegroup As String, ByVal lobid As Integer, ByVal lob As String, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String, ByVal routeid As String, ByVal routeno As Integer, ByVal stateid As Integer, ByVal statename As String, ByVal statecode As String, ByVal locationname As String, ByVal locationid As Integer, ByVal arrivaltime As String, ByVal masterruncitid As String, ByVal stopdesc As String, ByVal stoptypeid As Integer, ByVal routetype As String)
            _stopid = stopid
            _stoptypeid = stoptypeid
            _branchid = branchid
            _branchcode = branchcode
            _branchname = branchname
            _distencekm = distencekm
            _stopname = stopname
            _locationaddres = locationaddres
            _landmarkid = landmarkid
            _landmarkname = landmarkname ' this is required
            _locationname = locationname 'this a location 
            _locationid = locationid
            _cityid = cityid
            _citycode = citycode
            _cityname = cityname
            _srvicetypeid = srvicetypeid
            _servicetype = servicetype
            _servicesubgroupid = servicesubgroupid
            _servicesubgroup = servicesubgroup
            _servicegroupid = servicegroupid
            _servicegroup = servicegroup
            _lobid = lobid
            _lob = lob
            _pincode = pincode
            _phone = phone
            _mobile = mobile
            _remarks = remarks
            _routeid = routeid
            _routeno = routeno
            _stateid = stateid
            _statecode = statecode
            _statename = statename
            _locationid = locationid
            _arrivaltime = Trim(arrivaltime)
            _masterruncitid = masterruncitid
            _stopdesc = stopdesc
            _routetype = routetype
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
        Public Property Dailyrunstopid() As Integer
            Get
                Return _dailyrunstopid

            End Get
            Set(ByVal Value As Integer)
                _dailyrunstopid = Value
            End Set
        End Property
        Public Property PhotoId() As String
            Get
                Return _photoid
            End Get
            Set(ByVal Value As String)
                _photoid = Value
            End Set
        End Property

        Public Property Clientcode() As String
            Get
                Return _clientcode
            End Get
            Set(ByVal Value As String)
                _clientcode = Value
            End Set
        End Property
        Public Property Hierarchycode() As String
            Get
                Return _hierarchycode
            End Get
            Set(ByVal Value As String)
                _hierarchycode = Value
            End Set
        End Property
        Public Property Accountno() As String
            Get
                Return _accountno
            End Get
            Set(ByVal Value As String)
                _accountno = Value
            End Set
        End Property
        Public Property Fromdate() As String
            Get
                Return _fromdate
            End Get
            Set(ByVal Value As String)
                _fromdate = Value
            End Set
        End Property
        Public Property Todate() As String
            Get
                Return _todate
            End Get
            Set(ByVal Value As String)
                _todate = Value
            End Set
        End Property
        Public Property Customer() As String
            Get
                Return _customer
            End Get
            Set(ByVal Value As String)
                _customer = Value
            End Set
        End Property
        Public Property Depslipno() As String
            Get
                Return _depslipno
            End Get
            Set(ByVal Value As String)
                _depslipno = Value
            End Set
        End Property

        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal Value As String)
                _stopdesc = Value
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
        Public Property Arrivaltime() As String
            Get
                Return _arrivaltime
            End Get
            Set(ByVal Value As String)
                _arrivaltime = Value
            End Set
        End Property
        Public Property Masterruncitid() As String
            Get
                Return _masterruncitid
            End Get
            Set(ByVal Value As String)
                _masterruncitid = Value
            End Set
        End Property
        Public Property stoptypeid() As Integer
            Get
                Return _stoptypeid

            End Get
            Set(ByVal Value As Integer)
                _stoptypeid = Value
            End Set
        End Property
        Public Property statusid() As Integer
            Get
                Return _statusid

            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property

        Public Property Billtocustomerid() As Integer
            Get
                Return _billtocustomerid

            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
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
        Public Property routeno() As Integer
            Get
                Return _routeno

            End Get
            Set(ByVal Value As Integer)
                _routeno = Value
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
        Public Property billtocustomername() As String
            Get
                Return _billtocustomername

            End Get
            Set(ByVal Value As String)
                _billtocustomername = Value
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

        Public Property locationid() As Integer
            Get
                Return _locationid

            End Get
            Set(ByVal Value As Integer)
                _locationid = Value
            End Set
        End Property
        Public Property servicegroup() As String
            Get
                Return _servicegroup

            End Get
            Set(ByVal Value As String)
                _servicegroup = Value
            End Set
        End Property

        Public Property lobid() As Integer
            Get
                Return _lobid

            End Get
            Set(ByVal Value As Integer)
                _lobid = Value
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
        Public Property lob() As String
            Get
                Return _lob

            End Get
            Set(ByVal Value As String)
                _lob = Value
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
        Public Property srvicetypeid() As Integer
            Get
                Return _srvicetypeid

            End Get
            Set(ByVal Value As Integer)
                _srvicetypeid = Value
            End Set
        End Property
        Public Property servicesubgroupid() As Integer
            Get
                Return _servicesubgroupid

            End Get
            Set(ByVal Value As Integer)
                _servicesubgroupid = Value
            End Set
        End Property
        Public Property servicegroupid() As Integer
            Get
                Return _servicegroupid

            End Get
            Set(ByVal Value As Integer)
                _servicegroupid = Value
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
        Public Property stopid() As Integer
            Get
                Return _stopid
            End Get
            Set(ByVal Value As Integer)
                _stopid = Value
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
        Public Property branchcode() As String
            Get
                Return _branchcode

            End Get
            Set(ByVal Value As String)
                _branchcode = Value
            End Set
        End Property
        Public Property distencekm() As Double
            Get
                Return _distencekm
            End Get
            Set(ByVal Value As Double)
                _distencekm = Value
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
        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
            End Set
        End Property
        Public Property address() As String
            Get
                Return _address

            End Get
            Set(ByVal Value As String)
                _address = Value
            End Set
        End Property
        Public Property countryid() As Integer
            Get
                Return _countryid
            End Get
            Set(ByVal Value As Integer)
                _countryid = Value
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
        Public Property locationaddres() As String
            Get
                Return _locationaddres
            End Get
            Set(ByVal Value As String)
                _locationaddres = Value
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
        Public Property countrycode() As String
            Get
                Return _countrycode

            End Get
            Set(ByVal Value As String)
                _countrycode = Value
            End Set
        End Property
        Public Property countryname() As String
            Get
                Return _countryname

            End Get
            Set(ByVal Value As String)
                _countryname = Value
            End Set
        End Property
        Public Property zoneid() As Integer
            Get
                Return _zoneid
            End Get
            Set(ByVal Value As Integer)
                _zoneid = Value
            End Set
        End Property
        Public Property zonename() As String
            Get
                Return _zonename

            End Get
            Set(ByVal Value As String)
                _zonename = Value
            End Set
        End Property
        Public Property stateid() As Integer
            Get
                Return _stateid

            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
            End Set
        End Property
        Public Property statecode() As String
            Get
                Return _statecode
            End Get
            Set(ByVal Value As String)
                _statecode = Value
            End Set
        End Property
        Public Property statename() As String
            Get
                Return _statename

            End Get
            Set(ByVal Value As String)
                _statename = Value
            End Set
        End Property
        Public Property cityid() As Integer
            Get
                Return _cityid

            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property
        Public Property citycode() As String
            Get
                Return _citycode
            End Get
            Set(ByVal Value As String)
                _citycode = Value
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
        Public Property faxno() As String
            Get
                Return _faxno

            End Get
            Set(ByVal Value As String)
                _faxno = Value
            End Set
        End Property
        Public Property emailid() As String
            Get
                Return _emailid
            End Get
            Set(ByVal Value As String)
                _emailid = Value
            End Set
        End Property
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'remarks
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
        Public Property routetype() As String
            Get
                Return _routetype
            End Get
            Set(ByVal Value As String)
                _routetype = Value
            End Set
        End Property

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetCompletedStop() As SqlDataReader
            Dim SqlQuery As String = " select * from v_CDPStatusComplete " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetInCompletedStop() As SqlDataReader
            Dim SqlQuery As String = " select * from V_CDPStatus " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        'Public Function GetCitLocation(ByVal isPopulated As Boolean) As StopsCollection
        '    Dim SqlQuery As String = "select stoptypeid, stopid,branchid,branchcode,branchname,customerid,customername,distencekm,stopname,locationaddres,landmarkid,landmarkname,cityid,citycode,cityname,srvicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,lobid,lob,pincode,phone,mobile,remarks,routeid,routeno,stateid,statename,statecode,locationname,locationid,statusid,statusname,stopdesc from V_Stop " & WhereClause & OrderBy
        '    Return FillCitLocation(GetDataReader(SqlQuery), isPopulated)
        'End Function
        'Public Function GetStops(ByVal isPopulated As Boolean) As StopsCollection
        '    Dim sqlQuery As String = "select stoptypeid, stopid,branchid,branchcode,branchname,distencekm,stopname,locationaddres,landmarkid,landmarkname,cityid,citycode,cityname,srvicetypeid,servicetype,servicesubgroupid,servicesubgroup,servicegroupid,servicegroup,lobid,lob,pincode,phone,mobile,remarks,routeid,routeno,stateid,statename,statecode,locationname,locationid, ' ' as arrivaltime, ' ' as masterruncitid,customerid,stopdesc  from V_StopCDP " & WhereClause & OrderBy
        '    Return FillstopLocation(GetDataReader(sqlQuery), isPopulated)
        'End Function
        Public Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetDataReader(ByVal param() As SqlParameter) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Get_CDP_DATA_MIS_NEW", param)
        End Function
        Public Function GetDataForCmsCustomer(ByVal param() As SqlParameter, ByVal strProcedureName As String) As DataSet
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, strProcedureName, param)
        End Function
        'Private Function FillCitLocation(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopsCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New Stops(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New Stops(DataReader("stopid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("customerid"), DataReader("customername"), DataReader("distencekm"), DataReader("stopname"), DataReader("locationaddres"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("srvicetypeid"), DataReader("servicetype"), DataReader("servicesubgroupid"), DataReader("servicesubgroup"), DataReader("servicegroupid"), DataReader("servicegroup"), DataReader("lobid"), DataReader("lob"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("remarks"), DataReader("routeid"), DataReader("routeno"), DataReader("stateid"), DataReader("statename"), DataReader("statecode"), DataReader("locationname"), DataReader("locationid"), DataReader("statusid"), DataReader("statusname"), DataReader("stopdesc"), DataReader("stoptypeid")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    DataReader.Close()
        '    DataReader = Nothing
        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillnetwork
        '**********MANISH**********************************
        'Private Function FillstopLocation(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As StopsCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New Stops(Nothing, Nothing, "--Select-- | BrinksId | Customer Code| Stop Name|Account No.|Hirarchy No.|Dealer Code", Nothing, Nothing, "--Select-- | BrinksId | Customer Code|Stop Name| Account No.|Hirarchy No.|Dealer Code", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New Stops(DataReader("stopid"), DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("distencekm"), DataReader("stopname"), DataReader("locationaddres"), DataReader("landmarkid"), DataReader("landmarkname"), DataReader("cityid"), DataReader("citycode"), DataReader("cityname"), DataReader("srvicetypeid"), DataReader("servicetype"), DataReader("servicesubgroupid"), DataReader("servicesubgroup"), DataReader("servicegroupid"), DataReader("servicegroup"), DataReader("lobid"), DataReader("lob"), DataReader("pincode"), DataReader("phone"), DataReader("mobile"), DataReader("remarks"), DataReader("routeid"), DataReader("routeno"), DataReader("stateid"), DataReader("statename"), DataReader("statecode"), DataReader("locationname"), DataReader("locationid"), DataReader("arrivaltime"), DataReader("masterruncitid"), DataReader("stopdesc"), DataReader("stoptypeid")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    DataReader.Close()
        '    DataReader = Nothing
        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillnetwork 
        Public Function Save() As Integer
            Dim sqlParams(17) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@distencekm", distencekm)
            sqlParams(3) = New SqlParameter("@stopname", stopname)
            sqlParams(4) = New SqlParameter("@stopdesc", stopdesc)
            sqlParams(5) = New SqlParameter("@locationaddres", locationaddres)
            sqlParams(6) = New SqlParameter("@landmarkid", landmarkid)
            sqlParams(7) = New SqlParameter("@cityid", cityid)
            sqlParams(8) = New SqlParameter("@srvicetypeid", srvicetypeid)
            sqlParams(9) = New SqlParameter("@pincode", pincode)
            sqlParams(10) = New SqlParameter("@phone", phone)
            sqlParams(11) = New SqlParameter("@mobile", mobile)
            sqlParams(12) = New SqlParameter("@remarks", remarks)
            sqlParams(13) = New SqlParameter("@addedby", AddedBy)
            sqlParams(14) = New SqlParameter("@routeid", routeid)
            sqlParams(15) = New SqlParameter("@statusid", statusid)
            sqlParams(16) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlParams(17) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertStop", sqlParams)
            RetValue = sqlParams(17).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(18) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopid", stopid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@customerid", customerid)
            sqlParams(3) = New SqlParameter("@distencekm", distencekm)
            sqlParams(4) = New SqlParameter("@stopname", stopname)
            sqlParams(5) = New SqlParameter("@stopdesc", stopdesc)
            sqlParams(6) = New SqlParameter("@locationaddres", locationaddres)
            sqlParams(7) = New SqlParameter("@landmarkid", landmarkid)
            sqlParams(8) = New SqlParameter("@cityid", cityid)
            sqlParams(9) = New SqlParameter("@srvicetypeid", srvicetypeid)
            sqlParams(10) = New SqlParameter("@pincode", pincode)
            sqlParams(11) = New SqlParameter("@phone", phone)
            sqlParams(12) = New SqlParameter("@mobile", mobile)
            sqlParams(13) = New SqlParameter("@remarks", remarks)
            sqlParams(14) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(15) = New SqlParameter("@routeid", routeid)
            sqlParams(16) = New SqlParameter("@statusid", statusid)
            sqlParams(17) = New SqlParameter("@stoptypeid", stoptypeid)
            sqlParams(18) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateStop", sqlParams)
            RetValue = sqlParams(18).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", stopid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteStop", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function BindStopDescrPhoto() As DataSet
            'Dim sqlprams(1) As SqlParameter
            'sqlprams(0) = New SqlParameter("@branchid", 6)
            'sqlprams(1) = New SqlParameter("@rundate", TransactionDate)
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_BurialPhotoBind", sqlprams)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR")
        End Function

        Public Function BindStopDescrPhotoSearch() As DataSet
            Dim strFromdate As String = ""
            Dim strTodate As String = ""
            Dim sqlprams(8) As SqlParameter

            sqlprams(1) = New SqlParameter("@Branchid", branchid)
            sqlprams(2) = New SqlParameter("@customer", Customer)
            'sqlprams(2) = New SqlParameter("@Billtocustid", Accountno)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Common
            If Fromdate <> "" Then
                'strFromdate = obj.GetUSFormatDate(Fromdate)
                'Dim dtfromdate As DateTime
                'dtfromdate = Convert.ToDateTime(strFromdate)
                'strFromdate = DateTime.ParseExact(Convert.ToDateTime(Fromdate), "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                'strFromdate = DateTime.ParseExact(Fromdate, "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None).ToString("MM/dd/yyyy")

                sqlprams(3) = New SqlParameter("@fromdate", Fromdate)
            Else
                sqlprams(3) = New SqlParameter("@fromdate", Fromdate)
            End If
            'If Todate <> "" Then
            '    'strTodate = obj.GetUSFormatDate(Todate)
            '    'Dim dtTodate As DateTime
            '    'dtTodate = Convert.ToDateTime(strTodate)
            '    'strTodate = DateTime.ParseExact(Convert.ToDateTime(Todate), "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            '    sqlprams(4) = New SqlParameter("@todate", Todate)
            'Else
            '    sqlprams(4) = New SqlParameter("@todate", Todate)
            'End If
            'sqlprams(5) = New SqlParameter("@city", cityname)
            sqlprams(4) = New SqlParameter("@clientcode", Clientcode)
            sqlprams(5) = New SqlParameter("@depslipno", Depslipno)
            sqlprams(6) = New SqlParameter("@stopname", stopname)
            sqlprams(7) = New SqlParameter("@billtocustomerid", Billtocustomerid)

            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_search", sqlprams)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_View_newcdp_photo", sqlprams) ' sp_STOP_PHOTO_DESCR_search_NewCDP
        End Function
        Public Function BindStopDescrPhotoSearch1() As DataSet
            Dim connetionString As String
            Dim connection As SqlConnection
            Dim adapter As SqlDataAdapter
            Dim command As New SqlCommand
            'Dim sqlprams As SqlParameter
            Dim ds As New DataSet

            connetionString = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            connection = New SqlConnection(connetionString)
            Dim i As Integer

            connection.Open()
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = "sp_STOP_PHOTO_DESCR_View_newcdp_photo"
            command.Parameters.AddWithValue("@Branchid", branchid)
            command.Parameters.AddWithValue("@customer", Customer)
            command.Parameters.AddWithValue("@fromdate ", Fromdate)
            command.Parameters.AddWithValue("@clientcode", Clientcode)
            command.Parameters.AddWithValue("@depslipno", Depslipno)
            command.Parameters.AddWithValue("@stopname ", stopname)
            command.Parameters.AddWithValue("@billtocustomerid ", Billtocustomerid)
            adapter = New SqlDataAdapter(command)
            adapter.Fill(ds)
            Return ds
            'Dim strFromdate As String = ""
            'Dim strTodate As String = ""
            'Dim sqlprams(8) As SqlParameter
            'sqlprams(1) = New SqlParameter("@Branchid", branchid)
            'sqlprams(2) = New SqlParameter("@customer", Customer)
            'Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Common
            'If Fromdate <> "" Then
            '    sqlprams(3) = New SqlParameter("@fromdate", Fromdate)
            'Else
            '    sqlprams(3) = New SqlParameter("@fromdate", Fromdate)
            'End If
            'sqlprams(4) = New SqlParameter("@clientcode", Clientcode)
            'sqlprams(5) = New SqlParameter("@depslipno", Depslipno)
            'sqlprams(6) = New SqlParameter("@stopname", stopname)
            'sqlprams(7) = New SqlParameter("@billtocustomerid", Billtocustomerid)
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_View_newcdp_photo", sqlprams) ' sp_STOP_PHOTO_DESCR_search_NewCDP
        End Function
        Public Function BindGetpendingStop() As DataSet
            Dim connetionString As String
            Dim connection As SqlConnection
            Dim adapter As SqlDataAdapter
            Dim command As New SqlCommand
            'Dim sqlprams As SqlParameter
            Dim ds As New DataSet

            connetionString = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            connection = New SqlConnection(connetionString)
            Dim i As Integer

            connection.Open()
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = "SP_GetPendingStop1"
            command.Parameters.AddWithValue("@date", Fromdate)
            command.Parameters.AddWithValue("@Branchid", branchid)
            command.Parameters.AddWithValue("@customer", Customer)
            command.Parameters.AddWithValue("@stopname ", stopname)
            command.Parameters.AddWithValue("@routeids ", routeid)
            command.Parameters.AddWithValue("@status ", statusname)
            command.Parameters.AddWithValue("@billtocustomerid ", Billtocustomerid)
            command.Parameters.AddWithValue("@routetype ", routetype)

            adapter = New SqlDataAdapter(command)
            adapter.Fill(ds)
            Return ds
            'Dim strFromdate As String = ""
            'Dim strTodate As String = ""
            'Dim sqlprams(8) As SqlParameter
            'sqlprams(1) = New SqlParameter("@Branchid", branchid)
            'sqlprams(2) = New SqlParameter("@customer", Customer)
            'Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Common
            'If Fromdate <> "" Then
            '    sqlprams(3) = New SqlParameter("@fromdate", Fromdate)
            'Else
            '    sqlprams(3) = New SqlParameter("@fromdate", Fromdate)
            'End If
            'sqlprams(4) = New SqlParameter("@clientcode", Clientcode)
            'sqlprams(5) = New SqlParameter("@depslipno", Depslipno)
            'sqlprams(6) = New SqlParameter("@stopname", stopname)
            'sqlprams(7) = New SqlParameter("@billtocustomerid", Billtocustomerid)
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_View_newcdp_photo", sqlprams) ' sp_STOP_PHOTO_DESCR_search_NewCDP
        End Function



        Public Function BindStopDescr() As DataSet
            Dim sqlprams(1) As SqlParameter
            sqlprams(0) = New SqlParameter("@dailyrunstopid", Dailyrunstopid)
            sqlprams(1) = New SqlParameter("@billtocustomerid", Billtocustomerid)
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_View", sqlprams)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_View", sqlprams)
        End Function
        Public Function BindStopDescrNoPhoto() As DataSet
            Dim sqlprams(1) As SqlParameter
            sqlprams(0) = New SqlParameter("@dailyrunstopid", Dailyrunstopid)
            sqlprams(1) = New SqlParameter("@billtocustomerid", Billtocustomerid)
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_View_NO_PHOTO", sqlprams)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_View_NO_PHOTO", sqlprams)
        End Function

        Public Function BindStopDescrView() As DataSet
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_STOP_PHOTO_DESCR_fortest")
        End Function
    End Class
End Namespace