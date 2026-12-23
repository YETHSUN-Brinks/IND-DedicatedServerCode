Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class MasterRunAtmRemove
        Inherits System.ComponentModel.Component
        Private _routeid As Integer
        Private _runno As String
        Private _branchid As Integer
        Private _customerid As Integer
        Private _shiftid As Integer
        Private _atmid As Integer
        Private _timezoneid As Integer
        Private _dayno As Integer
        Private _masterrunatmid As Integer
        Private _arrivaltime As String
        Private _servicetypeid As Integer
        Private _atmnumber As String
        Private _branchcode As String
        Private _branchname As String
        Private _customername As String
        Private _masterrunid As Integer
        Private _landmarkname As String
        Private _distkmfrombranch As String
        Private _locationname As String
        Private _masterrunids As String

        Private _WhereClause As String
        Private _AddedBy As Integer
        Private _OrderBy As String

        Private _masterrunatmstopids As String


        Public Property masterrunatmstopids() As String
            Get
                Return _masterrunatmstopids
            End Get
            Set(ByVal Value As String)
                _masterrunatmstopids = Value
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
        Public Property AddedBy() As String
            Get
                Return _AddedBy
            End Get
            Set(ByVal Value As String)
                _AddedBy = Value
            End Set
        End Property

        Public Property distkmfrombranch() As String
            Get
                Return _distkmfrombranch
            End Get
            Set(ByVal Value As String)
                _distkmfrombranch = Value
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

        Public Property timezoneid() As Integer
            Get
                Return _timezoneid
            End Get
            Set(ByVal Value As Integer)
                _timezoneid = Value
            End Set
        End Property

        Public Property dayno() As Integer
            Get
                Return _dayno
            End Get
            Set(ByVal Value As Integer)
                _dayno = Value
            End Set
        End Property



        Public Property masterrunatmid() As Integer
            Get
                Return _masterrunatmid
            End Get
            Set(ByVal Value As Integer)
                _masterrunatmid = Value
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

        Public Property servicetypeid() As Integer
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As Integer)
                _servicetypeid = Value
            End Set
        End Property

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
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

        Public Property masterrunid() As Integer
            Get
                Return _masterrunid
            End Get
            Set(ByVal Value As Integer)
                _masterrunid = Value
            End Set
        End Property


        Public Property routeid() As Integer
            Get
                Return _routeid
            End Get
            Set(ByVal Value As Integer)
                _routeid = Value
            End Set
        End Property 'BranchId
        Public Property runno() As String
            Get
                Return _runno
            End Get
            Set(ByVal Value As String)
                _runno = Value
            End Set
        End Property 'BranchId
        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'BranchId
        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property 'BranchId
        Public Property shiftid() As Integer
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As Integer)
                _shiftid = Value
            End Set
        End Property 'BranchId
        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
            End Set
        End Property 'BranchId

        Public Property WhereClause() As String
            Get
                Return _WhereClause
            End Get
            Set(ByVal Value As String)
                _WhereClause = Value
            End Set
        End Property 'BranchId
        Public Property OrderBy() As String
            Get
                Return _OrderBy
            End Get
            Set(ByVal Value As String)
                _OrderBy = Value
            End Set
        End Property 'BranchId
        Public Property masterrunids() As String
            Get
                Return _masterrunids
            End Get
            Set(ByVal Value As String)
                _masterrunids = Value
            End Set
        End Property

#Region " Component Designer generated code "
        Public Sub New(ByVal routeid As Integer, ByVal timezoneid As Integer, ByVal dayno As Integer, ByVal runno As String, ByVal shiftid As Integer, ByVal masterrunatmid As Integer, ByVal atmid As Integer, ByVal arrivaltime As String, ByVal servicetypeid As Integer, ByVal atmnumber As String, ByVal branchcode As String, ByVal branchname As String, ByVal customername As String, ByVal masterrunid As Integer, ByVal branchid As Integer, ByVal customerid As Integer, ByVal landmarkname As String, ByVal distkmfrombranch As Integer, ByVal locationname As String)
            _routeid = routeid
            _timezoneid = timezoneid
            _dayno = dayno
            _runno = runno
            _shiftid = shiftid
            _masterrunatmid = masterrunatmid
            _atmid = atmid
            _arrivaltime = arrivaltime
            _servicetypeid = servicetypeid
            _atmnumber = atmnumber
            _branchcode = branchcode
            _branchname = branchname
            _customername = customername
            _masterrunid = masterrunid
            _branchid = branchid
            _customerid = customerid
            _landmarkname = landmarkname
            _distkmfrombranch = distkmfrombranch
            _locationname = locationname

        End Sub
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
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function GetMasterRunAtmRemove() As SqlDataReader
            Dim SqlQuery As String = "Select routeid,timezoneid,dayno,runno,shiftid,masterrunatmid,atmid,arrivaltime,servicetypeid,atmnumber,branchcode,branchname,customername,masterrunid,branchid,customerid,landmarkname ,distkmfrombranch ,locationname  from v_getmasterrunatm " & WhereClause & OrderBy
            Return (GetDataReader(SqlQuery))
        End Function
        Public Function GetMasterRunAtmRemoveN() As SqlDataReader
            Dim SqlQuery As String = "Select routeid,timezoneid,dayno,runno,shiftid,masterrunatmid,atmid,arrivaltime,servicetypeid,atmnumber,branchcode,branchname,customername,masterrunid,branchid,customerid,landmarkname ,distkmfrombranch ,locationname,servicegroupid  from v_getmasterrunatmn " & WhereClause & OrderBy
            Return (GetDataReader(SqlQuery))
        End Function
        Public Function GetMasterRunAtmStop() As SqlDataReader
            Dim SqlQuery As String = "Select routeid,timezoneid,dayno,runno,shiftid,masterrunatmid,atmid,arrivaltime,servicetypeid,atmnumber,branchcode,branchname,customername,masterrunid,branchid,customerid,landmarkname ,distkmfrombranch ,locationname,servicetype,id,atmsite ,runtypeid from V_GetMasterRunAtmStop " & WhereClause & OrderBy
            Return (GetDataReader(SqlQuery))
        End Function

        Public Function GetMasterRunAtmStop1() As MasterRunAtmRemoveCollection
            Dim SqlQuery As String = "Select routeid,timezoneid,dayno,runno,shiftid,masterrunatmid,atmid,arrivaltime,servicetypeid,atmnumber,branchcode,branchname,customername,masterrunid,branchid,customerid,landmarkname ,distkmfrombranch ,locationname,servicetype,id,atmsite,runtypeid  from V_GetMasterRunAtmStop " & WhereClause & OrderBy
            Return Fillbranch(GetDataReader(SqlQuery), False)
        End Function

        Public Function GetMRAtm() As SqlDataReader
            Dim SqlQuery As String = "Select distinct atmid as masterrunatmid,atmnumber,locationname,landmarkname,distkmfrombranch, '' as arrivaltime, 0 as servicetypeid,serviceid as servicegroupid,stoptypeid  from V_Atm " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Public Function GetMRAtmForFLM() As DataSet
            Dim SqlQuery As String = "Select distinct atmid as masterrunatmid,atmnumber,locationname,landmarkname,distkmfrombranch, '' as arrivaltime, 0 as servicetypeid,serviceid as servicegroupid,stoptypeid  from V_Atm " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function

        Public Function GetMasterRunAtmRemove(ByVal Ispopulated As Boolean) As MasterRunAtmRemoveCollection
            Dim SqlQuery As String = "Select routeid,timezoneid,dayno,runno,shiftid,masterrunatmid,atmid,arrivaltime,servicetypeid,atmnumber,branchcode,branchname,customername,masterrunid,branchid,customerid,landmarkname ,distkmfrombranch ,locationname  from v_getmasterrunatm " & WhereClause & OrderBy
            Return Fillbranch(GetDataReader(SqlQuery), Ispopulated)
        End Function
        Private Function Fillbranch(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As MasterRunAtmRemoveCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunAtmRemoveCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New MasterRunAtmRemove(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New MasterRunAtmRemove(DataReader("routeid"), DataReader("timezoneid"), DataReader("dayno"), DataReader("runno"), DataReader("shiftid"), DataReader("masterrunatmid"), DataReader("atmid"), DataReader("arrivaltime"), DataReader("servicetypeid"), DataReader("atmnumber"), DataReader("branchcode"), DataReader("branchname"), DataReader("customername"), DataReader("masterrunid"), DataReader("branchid"), DataReader("customerid"), DataReader("landmarkname"), DataReader("distkmfrombranch"), DataReader("locationname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillbranch
        Public Function UpdateMRATM() As Integer

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunatmid", masterrunatmid)
            sqlparams(1) = New SqlParameter("@serviceid", servicetypeid)
            sqlparams(2) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateMasterRunAtm", sqlparams)
            retvalue = sqlparams(3).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function MRAtmSave() As Integer

            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlparams(1) = New SqlParameter("@atmid", atmid)
            sqlparams(2) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlparams(3) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlparams(4) = New SqlParameter("@AddedBy", AddedBy)
            sqlparams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertMRAtm", sqlparams)
            retvalue = sqlparams(5).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function remove() As Integer
            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmid", atmid)
            sqlparams(1) = New SqlParameter("@masterrunids", masterrunids)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RemoveAtmsFromMasterRun", sqlparams)
            retvalue = sqlparams(2).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function Delete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunatmid", masterrunatmid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RemoveAtmFromMasterRun", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function StopDelete() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterruncitid", masterrunatmid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteMasterRunStop", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function RemoveStop() As Integer
            Dim sqlparams(2) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@stopid", atmid)
            sqlparams(1) = New SqlParameter("@masterrunids", masterrunids)
            sqlparams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RemoveStopsFromMasterRun", sqlparams)
            retvalue = sqlparams(2).Value
            sqlparams = Nothing
            Return retvalue
        End Function

        'modifed on 30112016 for hoilyday run 
        Public Function RemoveStopsAndAtms() As Integer
            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlparams(1) = New SqlParameter("@stopids", masterrunatmstopids)
            sqlparams(2) = New SqlParameter("@deletedby", AddedBy)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RemoveStopsAndAtms", sqlparams)
            retvalue = sqlparams(3).Value
            sqlparams = Nothing
            Return retvalue
        End Function


        Public Function CompleteMR() As Integer
            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@masterrunid", masterrunid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CompleteMr", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace

