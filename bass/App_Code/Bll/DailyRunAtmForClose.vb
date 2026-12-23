Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class DailyRunAtmForClose
        Inherits System.ComponentModel.Component
        Private _dailyrunatmid As String
        Private _dailyrunid As String
        Private _atmid As String
        Private _arrivaltime As String
        Private _servicetypeid As String
        Private _atmamount As String
        Private _remarks As String
        Private _branchid As String
        Private _rundate As String
        Private _dayno As String
        Private _runno As String
        Private _runamt As String
        Private _shiftid As String
        Private _starttime As String
        Private _endtime As String
        Private _isfinalised As String
        Private _atmnumber As String
        Private _landmarkname As String
        Private _customername As String
        Private _lowerlocktypeid As String
        Private _lowerlocktypecode As String
        Private _lowerlockserial As String
        Private _upperlocktypeid As String
        Private _upperlocktypecode As String
        Private _upperlockserial As String
        Private _atmofficer1empid As String
        Private _rsp1 As String
        Private _rsp2 As String
        Private _snglockno As String
        Private _ocombo As String
        Private _oprresult As String
        Private _tkid As String
        Private _auditcount As String
        Private _closeseal As String

        Private _WhereClause As String
        Private _AddedBy As Integer
        Private _OrderBy As String

#Region "Property"


        Public Property AuditCount() As String
            Get
                Return _auditcount
            End Get
            Set(ByVal Value As String)
                _auditcount = Value
            End Set
        End Property
        Public Property CloseSeal() As String
            Get
                Return _closeseal
            End Get
            Set(ByVal Value As String)
                _closeseal = Value
            End Set
        End Property
        Public Property tkid() As String
            Get
                Return _tkid
            End Get
            Set(ByVal Value As String)
                _tkid = Value
            End Set
        End Property
        Public Property oprresult() As String
            Get
                Return _oprresult
            End Get
            Set(ByVal Value As String)
                _oprresult = Value
            End Set
        End Property
        Public Property ocombo() As String
            Get
                Return _ocombo
            End Get
            Set(ByVal Value As String)
                _ocombo = Value
            End Set
        End Property
        Public Property dailyrunatmid() As String
            Get
                Return _dailyrunatmid
            End Get
            Set(ByVal Value As String)
                _dailyrunatmid = Value
            End Set
        End Property

        Public Property dailyrunid() As String
            Get
                Return _dailyrunid
            End Get
            Set(ByVal Value As String)
                _dailyrunid = Value
            End Set
        End Property

        Public Property atmid() As String
            Get
                Return _atmid
            End Get
            Set(ByVal Value As String)
                _atmid = Value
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

        Public Property servicetypeid() As String
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As String)
                _servicetypeid = Value
            End Set
        End Property

        Public Property atmamount() As String
            Get
                Return _atmamount
            End Get
            Set(ByVal Value As String)
                _atmamount = Value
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

        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
                _branchid = Value
            End Set
        End Property

        Public Property rundate() As String
            Get
                Return _rundate
            End Get
            Set(ByVal Value As String)
                _rundate = Value
            End Set
        End Property

        Public Property dayno() As String
            Get
                Return _dayno
            End Get
            Set(ByVal Value As String)
                _dayno = Value
            End Set
        End Property

        Public Property runno() As String
            Get
                Return _runno
            End Get
            Set(ByVal Value As String)
                _runno = Value
            End Set
        End Property

        Public Property runamt() As String
            Get
                Return _runamt
            End Get
            Set(ByVal Value As String)
                _runamt = Value
            End Set
        End Property

        Public Property shiftid() As String
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As String)
                _shiftid = Value
            End Set
        End Property

        Public Property starttime() As String
            Get
                Return _starttime
            End Get
            Set(ByVal Value As String)
                _starttime = Value
            End Set
        End Property

        Public Property endtime() As String
            Get
                Return _endtime
            End Get
            Set(ByVal Value As String)
                _endtime = Value
            End Set
        End Property

        Public Property isfinalised() As String
            Get
                Return _isfinalised
            End Get
            Set(ByVal Value As String)
                _isfinalised = Value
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
        Public Property landmarkname() As String
            Get
                Return _landmarkname
            End Get
            Set(ByVal Value As String)
                _landmarkname = Value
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
        Public Property lowerlocktypeid() As String
            Get
                Return _lowerlocktypeid
            End Get
            Set(ByVal Value As String)
                _lowerlocktypeid = Value
            End Set
        End Property

        Public Property lowerlocktypecode() As String
            Get
                Return _lowerlocktypecode
            End Get
            Set(ByVal Value As String)
                _lowerlocktypecode = Value
            End Set
        End Property

        Public Property lowerlockserial() As String
            Get
                Return _lowerlockserial
            End Get
            Set(ByVal Value As String)
                _lowerlockserial = Value
            End Set
        End Property

        Public Property upperlocktypeid() As String
            Get
                Return _upperlocktypeid
            End Get
            Set(ByVal Value As String)
                _upperlocktypeid = Value
            End Set
        End Property

        Public Property upperlocktypecode() As String
            Get
                Return _upperlocktypecode
            End Get
            Set(ByVal Value As String)
                _upperlocktypecode = Value
            End Set
        End Property

        Public Property upperlockserial() As String
            Get
                Return _upperlockserial
            End Get
            Set(ByVal Value As String)
                _upperlockserial = Value
            End Set
        End Property

        Public Property atmofficer1empid() As String
            Get
                Return _atmofficer1empid
            End Get
            Set(ByVal Value As String)
                _atmofficer1empid = Value
            End Set
        End Property

        Public Property rsp1() As String
            Get
                Return _rsp1
            End Get
            Set(ByVal Value As String)
                _rsp1 = Value
            End Set
        End Property

        Public Property rsp2() As String
            Get
                Return _rsp2
            End Get
            Set(ByVal Value As String)
                _rsp2 = Value
            End Set
        End Property

        Public Property snglockno() As String
            Get
                Return _snglockno
            End Get
            Set(ByVal Value As String)
                _snglockno = Value
            End Set
        End Property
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
#End Region


#Region " Component Designer generated code "
        Public Sub New(ByVal dailyrunatmid As String, ByVal dailyrunid As String, ByVal atmid As String, ByVal arrivaltime As String, ByVal servicetypeid As String, ByVal atmamount As String, ByVal remarks As String, ByVal branchid As String, ByVal rundate As String, ByVal dayno As String, ByVal runno As String, ByVal runamt As String, ByVal shiftid As String, ByVal starttime As String, ByVal endtime As String, ByVal isfinalised As String, ByVal atmnumber As String, ByVal landmarkname As String, ByVal customername As String, ByVal lowerlocktypeid As String, ByVal lowerlocktypecode As String, ByVal lowerlockserial As String, ByVal upperlocktypeid As String, ByVal upperlocktypecode As String, ByVal upperlockserial As String, ByVal atmofficer1empid As String, ByVal rsp1 As String, ByVal rsp2 As String, ByVal snglockno As String, ByVal ocombo As String, ByVal oprresult As String, ByVal tkid As String, ByVal auditcount As String, ByVal closeseal As String)
            _dailyrunatmid = dailyrunatmid
            _dailyrunid = dailyrunid
            _atmid = atmid
            _arrivaltime = arrivaltime
            _servicetypeid = servicetypeid
            _atmamount = atmamount
            _remarks = remarks
            _branchid = branchid
            _rundate = rundate
            _dayno = dayno
            _runno = runno
            _runamt = runamt
            _shiftid = shiftid
            _starttime = starttime
            _endtime = endtime
            _isfinalised = isfinalised
            _atmnumber = atmnumber
            _landmarkname = landmarkname
            _customername = customername
            _lowerlocktypeid = lowerlocktypeid
            _lowerlocktypecode = lowerlocktypecode
            _lowerlockserial = lowerlockserial
            _upperlocktypeid = upperlocktypeid
            _upperlocktypecode = upperlocktypecode
            _upperlockserial = upperlockserial
            _atmofficer1empid = atmofficer1empid
            _rsp1 = rsp1
            _rsp2 = rsp2
            _snglockno = snglockno
            _ocombo = ocombo
            _oprresult = oprresult
            _tkid = tkid
            _auditcount = auditcount
            _closeseal = closeseal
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
        End Function
        Public Function GetDailyRunAtmForLock() As DailyRunAtmForLockColloectionC
            Dim SqlQuery As String = "Select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,lowerlockserial,upperlocktypeid,upperlocktypecode,upperlockserial,atmofficer1empid,rsp1,rsp2,snglockno,ocombo,oprresult,tkid,auditcount,closeseal from V_DailyRunAtmForLockClose " & WhereClause & OrderBy
            Return FillDailyRunAtmForLock(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetDailyRunAtmForLockNew() As DataSet
            Dim SqlQuery As String = "Select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,lowerlockserial,upperlocktypeid,upperlocktypecode,upperlockserial,atmofficer1empid,rsp1,rsp2,snglockno,ocombo,oprresult,tkid,auditcount,closeseal,statusid,lockstatus from V_GetCloseLockData " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
        End Function

        Public Function GetTotalLock() As String
            Dim Query As String = " select count(*) as TotalLock from V_DailyRunAtmForLockCloseCount " & WhereClause & OrderBy

            Dim DReader As SqlDataReader
            Dim str As String = ""
            DReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While DReader.Read
                str = DReader("TotalLock")
            Loop
            Return str
        End Function

        Public Function GetLockTooltip(ByVal lbl As Label) As String
            Dim Query As String = "select atmnumber  from V_DailyRunAtmForLockClose " & WhereClause & OrderBy

            Dim DReader As SqlDataReader
            Dim str As String = ""
            Dim i As Int32 = 0
            DReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While DReader.Read
                str += DReader("atmnumber") & "-"
                i += 1
            Loop
            lbl.Text = i & " Errors"
            lbl.ToolTip = str

            Return str
        End Function
        Public Function GetLockNotOpen() As String
            Dim Query As String = " select atmnumber  from V_DailyRunAtmForLockClose " & WhereClause & OrderBy

            Dim DReader As SqlDataReader
            Dim str As String = ""
            Dim i As Int32 = 0
            DReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While DReader.Read
                str += DReader("atmnumber") & "-"
                i += 1
            Loop
            Return str
        End Function
        Public Function GetLockStatus(ByVal SGLockSend As String, ByVal SGLockGet As String, ByVal MHLockSend As String, ByVal MHLockGet As String) As SqlDataReader
            Dim sqlParams(3) As SqlParameter
            sqlParams(0) = New SqlParameter("@SGLockSend", SGLockSend)
            sqlParams(1) = New SqlParameter("@SGLockGet", SGLockGet)
            sqlParams(2) = New SqlParameter("@MHLockSend", MHLockSend)
            sqlParams(3) = New SqlParameter("@MHLockGet", MHLockGet)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetRoutesheetStopReasign", sqlParams)
        End Function
        Public Function GetErrorLock() As String
            Dim Query As String = " select count(*) as TotalLock from V_DailyRunAtmForLockClose " & WhereClause & OrderBy
            Dim DReader As SqlDataReader
            Dim str As String = ""
            DReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While DReader.Read
                str = DReader("TotalLock")
            Loop
            Return str
        End Function
        Public Function GetBranch() As SqlDataReader
            Dim Query As String = " select distinct branchid,cashbranchname from V_GetCloseLockData " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        'Public Function GetBranch() As SqlDataReader
        '    Dim Query As String = " select distinct branchid,cashbranchname from V_DailyRunAtmForLockClose " & WhereClause & OrderBy
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        'End Function
        Public Function GetRunNo() As SqlDataReader
            Dim Query As String = " select distinct routeid,runno from V_GetCloseLockData " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        'Public Function GetRunNo() As SqlDataReader
        '    Dim Query As String = " select distinct routeid,runno from V_DailyRunAtmForLockClose " & WhereClause & OrderBy
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        'End Function
        Public Function GetAtm() As Hashtable
            Dim DR As SqlDataReader
            Dim HT As New Hashtable
            Dim Query As String = " select atmid,atmnumber,rsp1,lowerlocktypeid,upperlocktypeid,closeseal,auditcount from V_GetCloseLockData " & WhereClause & OrderBy
            DR = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)

            If DR.HasRows Then
                While DR.Read
                    If (DR("lowerlocktypeid") = 2 Or DR("upperlocktypeid") = 2) And (DR("closeseal") <> "0" Or DR("auditcount") <> "0") And (DR("closeseal") <> "" Or DR("auditcount") <> "") Then
                        HT.Add(DR("atmid"), DR("atmnumber"))
                    ElseIf DR("lowerlocktypeid") = 3 Or DR("upperlocktypeid") = 3 Then
                        HT.Add(DR("atmid"), DR("atmnumber"))
                    End If
                End While
            End If
            Return HT
        End Function
        'Public Function GetAtm() As SqlDataReader
        '    Dim Query As String = " select atmid,atmnumber,rsp1 from V_DailyRunAtmForLockClose " & WhereClause & OrderBy
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        'End Function
        Public Function FillDailyRunAtmForLock(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunAtmForLockColloectionC
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloectionC
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunAtmForClose(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunAtmForClose(DataReader("dailyrunatmid"), DataReader("dailyrunid"), DataReader("atmid"), DataReader("arrivaltime"), DataReader("servicetypeid"), DataReader("atmamount"), DataReader("remarks"), DataReader("branchid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("runamt"), DataReader("shiftid"), DataReader("starttime"), DataReader("endtime"), DataReader("isfinalised"), DataReader("atmnumber"), DataReader("landmarkname"), DataReader("customername"), DataReader("lowerlocktypeid"), DataReader("lowerlocktypecode"), DataReader("lowerlockserial"), DataReader("upperlocktypeid"), DataReader("upperlocktypecode"), DataReader("upperlockserial"), DataReader("atmofficer1empid"), DataReader("rsp1"), DataReader("rsp2"), DataReader("snglockno"), DataReader("ocombo"), DataReader("oprresult"), DataReader("tkid"), DataReader("auditcount"), DataReader("closeseal")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function LockOpened(ByVal wherequery As String) As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@query", wherequery)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateDailyrunCompleted", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
        'added by vinayak patil new  cencon details

        Public Function getClosingLockDetail() As DataSet
            Dim sqlparams(5) As SqlParameter
            Dim retvalue As Integer

            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..sp_getClosingLockDetail", sqlparams)
            Return ds
        End Function

    End Class
End Namespace
