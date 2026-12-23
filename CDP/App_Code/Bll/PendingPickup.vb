Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class PendingPickup
        Inherits System.ComponentModel.Component
        Private _cdpid As String
        Private _cdpids As String
        Private _batchmasterid As Integer
        Private _stopname As String
        Private _customerid As Integer
        Private _customerids As String
        Private _customername As String
        Private _branchid As Integer
        Private _branchname As String
        Private _pickupdate As String
        Private _stopdesc As String
        Private _accountno As String
        Private _hierarchycode As String
        Private _baiplstopid As String
        Private _handoverdate As String
        Private _customerunid As String
        Private _billtocustomer As String
        Private _billtocustomerid As Integer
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
        'Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal billtocustomernameid As Integer, ByVal billtocustomernamename As String, ByVal countryid As Integer, ByVal countrycode As String, ByVal countryname As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal stateid As Integer, ByVal statecode As String, ByVal statename As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal distencekm As Double, ByVal locationname As String, ByVal locationaddres As String, ByVal landmarkid As Integer, ByVal pincode As String, ByVal phone As String, ByVal mobile As String, ByVal remarks As String)
        Public Sub New(ByVal cdpid As String, ByVal branchid As Integer, ByVal branchname As String, ByVal customername As String, ByVal customerid As Integer, ByVal stopname As String, ByVal stopdesc As String, ByVal pickupdate As String, ByVal accountno As String, ByVal hierarchycode As String, ByVal handoverdate As String, ByVal customerunid As String, ByVal billtocustomer As String, ByVal billtocustomerid As Integer)
            _cdpid = cdpid
            _branchid = branchid
            _branchname = branchname
            _customerid = customerid
            _customername = customername
            _stopname = stopname
            stopdesc = stopdesc
            _pickupdate = pickupdate
            _handoverdate = handoverdate
            _accountno = accountno
            _hierarchycode = hierarchycode
            _customerunid = customerunid
            _billtocustomer = billtocustomer
            _billtocustomerid = billtocustomerid



        End Sub
        Public Sub New(ByVal cdpid As String, ByVal baiplstopid As String, ByVal pickupdate As String)
            _baiplstopid = baiplstopid
            _cdpid = cdpid
            _pickupdate = pickupdate

        End Sub
        Public Sub New(ByVal cdpid As String, ByVal stopname As String)
            _stopname = stopname
            _cdpid = cdpid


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

        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal Value As String)
                _stopdesc = Value
            End Set
        End Property
        Public Property billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal value As String)
                _billtocustomer = value
            End Set
        End Property
        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomer
            End Get
            Set(ByVal value As Integer)
                _billtocustomer = value
            End Set
        End Property



        Public Property customerids() As String
            Get
                Return _customerids
            End Get
            Set(ByVal Value As String)
                _customerids = Value
            End Set
        End Property
        Public Property baiplstopid() As String
            Get
                Return _baiplstopid
            End Get
            Set(ByVal Value As String)
                _baiplstopid = Value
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
        Public Property cdpids() As String
            Get
                Return _cdpids

            End Get
            Set(ByVal Value As String)
                _cdpids = Value
            End Set
        End Property



        Public Property cdpid() As String
            Get
                Return _cdpid

            End Get
            Set(ByVal Value As String)
                _cdpid = Value
            End Set
        End Property

        Public Property pickupdate() As String
            Get
                Return _pickupdate

            End Get
            Set(ByVal Value As String)
                _pickupdate = Value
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
        Public Property batchmasterid() As Integer
            Get
                Return _batchmasterid
            End Get
            Set(ByVal Value As Integer)
                _batchmasterid = Value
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
        Public Property handoverdate() As String
            Get
                Return _handoverdate

            End Get
            Set(ByVal Value As String)
                _handoverdate = Value
            End Set
        End Property
        Public Property customerunid() As String
            Get
                Return _customerunid

            End Get
            Set(ByVal Value As String)
                _customerunid = Value
            End Set
        End Property
        Public Property hierarchycode() As String
            Get
                Return _hierarchycode

            End Get
            Set(ByVal Value As String)
                _hierarchycode = Value
            End Set
        End Property
        Public Property accountno() As String
            Get
                Return _accountno

            End Get
            Set(ByVal Value As String)
                _accountno = Value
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

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetPickup(ByVal isPopulated As Boolean) As PendingPickupCollection
            Dim sqlQuery As String = "select cdpid,stopname,pickupdate,stopdesc,accountno,hierarchycode,handoverdate,customerunid,customerid,branchid,branchname,customername,billtocustomerid,billtocustomer from  V_CdpPendingPickupDetails" & WhereClause & OrderBy
            Return FillPickup(GetDataReader(sqlQuery), isPopulated)
        End Function
        Public Function GetdistinctPickup(ByVal isPopulated As Boolean) As PendingPickupCollection
            Dim sqlQuery As String = "select cdpid,stopname from  V_CdpPendingPickupDetails" & WhereClause & OrderBy
            Return FilldistinctPickup(GetDataReader(sqlQuery), isPopulated)
        End Function
        Public Function GetPendinBatch() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@pickupdate", pickupdate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDPGETBATCHLIST", sqlParams)
        End Function
        Public Function GetBAIPLPickup(ByVal isPopulated As Boolean) As PendingPickupCollection
            Dim sqlQuery As String = "select cdpid,baiplstopid,pickupdate,customerid from  V_CdpPendingPickup" & WhereClause & OrderBy
            Return FillBAIPLPickup(GetDataReader(sqlQuery), isPopulated)
        End Function
        Public Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function FilldistinctPickup(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As PendingPickupCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PendingPickupCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New PendingPickup(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New PendingPickup(DataReader("cdpid"), DataReader("stopname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork 
        Private Function FillBAIPLPickup(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As PendingPickupCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PendingPickupCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New PendingPickup(Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New PendingPickup(DataReader("cdpid"), DataReader("baiplstopid"), DataReader("pickupdate")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork 
        Private Function FillPickup(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As PendingPickupCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.PendingPickupCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New PendingPickup(Nothing, Nothing, "--Select--", "--Select--", Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New PendingPickup(DataReader("cdpid"), DataReader("branchid"), DataReader("branchname"), DataReader("customername"), DataReader("customerid"), DataReader("stopname"), DataReader("stopdesc"), DataReader("pickupdate"), DataReader("accountno"), DataReader("hierarchycode"), DataReader("handoverdate"), DataReader("customerunid"), DataReader("billtocustomer"), DataReader("billtocustomerid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork 
        Public Function SavePickup() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", cdpid)
            sqlParams(1) = New SqlParameter("@servicecustoemrids", customerids)
            sqlParams(2) = New SqlParameter("@batchmasterid", batchmasterid)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCDPBatchPickup", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function SaveALLPickup() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", cdpid)
            sqlParams(2) = New SqlParameter("@batchmasterid", batchmasterid)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCDPBatchPickupALL", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        'Public Function Edit() As Integer

        '    Dim sqlParams(18) As SqlParameter
        '    Dim RetValue As Integer
        '    sqlParams(0) = New SqlParameter("@stopid", stopid)
        '    sqlParams(1) = New SqlParameter("@branchid", branchid)
        '    sqlParams(2) = New SqlParameter("@customerid", customerid)
        '    sqlParams(3) = New SqlParameter("@distencekm", distencekm)
        '    sqlParams(4) = New SqlParameter("@stopname", stopname)
        '    sqlParams(5) = New SqlParameter("@stopdesc", stopdesc)
        '    sqlParams(6) = New SqlParameter("@locationaddres", locationaddres)
        '    sqlParams(7) = New SqlParameter("@landmarkid", landmarkid)
        '    sqlParams(8) = New SqlParameter("@cityid", cityid)
        '    sqlParams(9) = New SqlParameter("@srvicetypeid", srvicetypeid)
        '    sqlParams(10) = New SqlParameter("@pincode", pincode)
        '    sqlParams(11) = New SqlParameter("@phone", phone)
        '    sqlParams(12) = New SqlParameter("@mobile", mobile)
        '    sqlParams(13) = New SqlParameter("@remarks", remarks)
        '    sqlParams(14) = New SqlParameter("@modifiedby", ModifiedBy)
        '    sqlParams(15) = New SqlParameter("@routeid", routeid)
        '    sqlParams(16) = New SqlParameter("@statusid", statusid)
        '    sqlParams(17) = New SqlParameter("@stoptypeid", stoptypeid)
        '    sqlParams(18) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateStop", sqlParams)
        '    RetValue = sqlParams(18).Value

        '    sqlParams = Nothing
        '    Return RetValue
        'End Function
        Public Function RemoveAllPickup() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@cdpids", cdpids)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCDPBatchPickupALL", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace