Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class DailyRunEmail
        Inherits System.ComponentModel.Component
        Private _dailyrunid As String
        Private _dailyrunatmid As String
        Private _km As Integer
        Private _arrivaltime As String
        Private _departuretime As String
        Private _closeseal As Integer
        Private _auditcount As Integer
        Private _atmid As Integer
        Private _atmnumber As String
        Private _atmsite As String
        Private _statusid As Integer
        Private _rundate As String
        Private _upperlockid As Integer
        Private _lowerlockid As Integer
        Private _atmofficer1name As String
        Private _rsp1 As String
        Private _rsp2 As String
        Private _comodity As String
        Private _oper As String
        Private _parcelvalue As Integer
        Private _comodityid As Integer
        Private _servicetype As String
        Private _servicetypeid As Integer
        Private _quantity As Integer
        Private _isCounted As Integer
        Private _oprresult As Integer
        Private _branchid As Integer
        Private _locktypeid As Integer
        Private _pin1 As String
        Private _pin2 As String
        Private _pin3 As String
        Private _pin4 As String
        Private _stoptypeid As Integer
        Private _ocombo As Integer
        Private _isbackupkey As Integer
        Private _operators As Integer
        Private _PV As Integer
        Private _lock1 As Integer
        Private _lock2 As Integer
        Private _lock3 As Integer
        Private _lock4 As Integer
        Private _swapamount As Integer
        Private _repleamount As Integer
        Private _atmamount As Integer
        Private _Bck As Integer
        Private _lockType As String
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
       
        Public Sub New(ByVal dailyrunid As String, ByVal dailyrunatmid As String, ByVal km As Integer, ByVal arrivaltime As String, ByVal departuretime As String, ByVal closeseal As Integer, ByVal auditcount As Integer, ByVal atmid As Integer, ByVal atmnumber As String, ByVal atmsite As String, ByVal statusid As Integer, ByVal rundate As String, ByVal upperlockid As Integer, ByVal lowerlockid As Integer, ByVal atmofficer1name As String, ByVal rsp1 As String, ByVal rsp2 As String, ByVal comodity As String, ByVal oper As Integer, ByVal parcelvalue As Integer, ByVal comodityid As Integer, ByVal servicetype As String, ByVal servicetypeid As Integer, ByVal quantity As Integer, ByVal isCounted As Integer, ByVal oprresult As Integer, ByVal branchid As Integer, ByVal locktypeid As Integer, ByVal pin1 As String, ByVal pin2 As String, ByVal pin3 As String, ByVal pin4 As String, ByVal stoptypeid As Integer, ByVal ocombo As Integer, ByVal isbackupkey As Integer, ByVal operators As Integer, ByVal PV As Integer, ByVal lock1 As Integer, ByVal lock2 As Integer, ByVal lock3 As Integer, ByVal lock4 As Integer, ByVal swapamount As Integer, ByVal repleamount As Integer, ByVal atmamount As Integer, ByVal Bck As Integer, ByVal lockType As String)
            _dailyrunid = dailyrunid
            _dailyrunatmid = dailyrunatmid
            _km = km
            _arrivaltime = arrivaltime
            _departuretime = departuretime
            _closeseal = closeseal
            _auditcount = auditcount
            _atmid = atmid
            _atmnumber = atmnumber
            _atmsite = atmsite
            _statusid = statusid
            _rundate = rundate
            _upperlockid = upperlockid
            _lowerlockid = lowerlockid
            _atmofficer1name = atmofficer1name
            _rsp1 = rsp1
            _rsp2 = rsp2
            _comodity = comodity
            _oper = oper
            _parcelvalue = parcelvalue
            _comodityid = comodityid
            _servicetype = servicetype
            _servicetypeid = servicetypeid
            _quantity = quantity
            _isCounted = isCounted
            _oprresult = oprresult
            _branchid = branchid
            _locktypeid = locktypeid
            _pin1 = pin1
            _pin2 = pin2
            _pin3 = pin3
            _pin4 = pin4
            _stoptypeid = stoptypeid
            _ocombo = ocombo
            _isbackupkey = isbackupkey
            _operators = operators
            _PV = PV
            _lock1 = lock1
            _lock2 = lock2
            _lock3 = lock3
            _lock4 = lock4
            _swapamount = swapamount
            _repleamount = repleamount
            _atmamount = atmamount
            _Bck = Bck
            _lockType = lockType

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
#Region "properties"
        Public Property dailyrunid() As String
            Get
                Return _dailyrunid
            End Get
            Set(ByVal Value As String)
                _dailyrunid = Value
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
        Public Property km() As Integer
            Get
                Return _km
            End Get
            Set(ByVal Value As Integer)
                _km = Value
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
        Public Property departuretime() As String
            Get
                Return _departuretime
            End Get
            Set(ByVal Value As String)
                _departuretime = Value
            End Set
        End Property
        Public Property closeseal() As Integer
            Get
                Return _closeseal
            End Get
            Set(ByVal Value As Integer)
                _closeseal = Value
            End Set
        End Property

        Public Property auditcount() As Integer
            Get
                Return _auditcount
            End Get
            Set(ByVal Value As Integer)
                _auditcount = Value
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

        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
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
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property

        Public Property upperlockid() As Integer
            Get
                Return _upperlockid
            End Get
            Set(ByVal Value As Integer)
                _upperlockid = Value
            End Set
        End Property
        Public Property lowerlockid() As Integer
            Get
                Return _lowerlockid
            End Get
            Set(ByVal Value As Integer)
                _lowerlockid = Value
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

        Public Property rundate() As String
            Get
                Return _rundate
            End Get
            Set(ByVal Value As String)
                _rundate = Value
            End Set
        End Property

        Public Property atmofficer1name() As String
            Get
                Return _atmofficer1name
            End Get
            Set(ByVal Value As String)
                _atmofficer1name = Value
            End Set
        End Property

        Public Property comodity() As String
            Get
                Return _comodity
            End Get
            Set(ByVal Value As String)
                _comodity = Value
            End Set
        End Property

        Public Property rsp2() As Integer
            Get
                Return _rsp2
            End Get
            Set(ByVal Value As Integer)
                _rsp2 = Value
            End Set
        End Property

        Public Property rsp1() As Integer
            Get
                Return _rsp1
            End Get
            Set(ByVal Value As Integer)
                _rsp1 = Value
            End Set
        End Property

        Public Property locktypeid() As Integer
            Get
                Return _locktypeid
            End Get
            Set(ByVal Value As Integer)
                _locktypeid = Value
            End Set
        End Property

        Public Property pin1() As String
            Get
                Return _pin1
            End Get
            Set(ByVal Value As String)
                _pin1 = Value
            End Set
        End Property
        Public Property pin2() As String
            Get
                Return _pin2
            End Get
            Set(ByVal Value As String)
                _pin2 = Value
            End Set
        End Property
        Public Property pin3() As String
            Get
                Return _pin3
            End Get
            Set(ByVal Value As String)
                _pin3 = Value
            End Set
        End Property
        Public Property pin4() As String
            Get
                Return _pin4
            End Get
            Set(ByVal Value As String)
                _pin4 = Value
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

        Public Property oper() As String
            Get
                Return _oper
            End Get
            Set(ByVal Value As String)
                _oper = Value
            End Set
        End Property

        Public Property parcelvalue() As Integer
            Get
                Return _parcelvalue
            End Get
            Set(ByVal Value As Integer)
                _parcelvalue = Value
            End Set
        End Property

        Public Property oprresult() As Integer
            Get
                Return _oprresult
            End Get
            Set(ByVal Value As Integer)
                _oprresult = Value
            End Set
        End Property

        Public Property isCounted() As Integer
            Get
                Return _isCounted
            End Get
            Set(ByVal Value As Integer)
                _isCounted = Value
            End Set
        End Property

        Public Property quantity() As Integer
            Get
                Return _quantity
            End Get
            Set(ByVal Value As Integer)
                _quantity = Value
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

        Public Property servicetype() As String
            Get
                Return _servicetype
            End Get
            Set(ByVal Value As String)
                _servicetype = Value
            End Set
        End Property

        Public Property comodityid() As Integer
            Get
                Return _comodityid
            End Get
            Set(ByVal Value As Integer)
                _comodityid = Value
            End Set
        End Property

        Public Property ocombo() As Integer
            Get
                Return _ocombo
            End Get
            Set(ByVal Value As Integer)
                _ocombo = Value
            End Set
        End Property

        Public Property isbackupkey() As Integer
            Get
                Return _isbackupkey
            End Get
            Set(ByVal Value As Integer)
                _isbackupkey = Value
            End Set
        End Property

        Public Property operators() As Integer
            Get
                Return _operators
            End Get
            Set(ByVal Value As Integer)
                _operators = Value
            End Set
        End Property

        Public Property PV() As Integer
            Get
                Return _PV
            End Get
            Set(ByVal Value As Integer)
                _PV = Value
            End Set
        End Property

        Public Property lock1() As Integer
            Get
                Return _lock1
            End Get
            Set(ByVal Value As Integer)
                _lock1 = Value
            End Set
        End Property

        Public Property lock2() As Integer
            Get
                Return _lock2
            End Get
            Set(ByVal Value As Integer)
                _lock2 = Value
            End Set
        End Property
        Public Property lock3() As Integer
            Get
                Return _lock3
            End Get
            Set(ByVal Value As Integer)
                _lock3 = Value
            End Set
        End Property
        Public Property lock4() As Integer
            Get
                Return _lock4
            End Get
            Set(ByVal Value As Integer)
                _lock4 = Value
            End Set
        End Property
        Public Property swapamount() As Integer
            Get
                Return _swapamount
            End Get
            Set(ByVal Value As Integer)
                _swapamount = Value
            End Set
        End Property


        Public Property repleamount() As Integer
            Get
                Return _repleamount
            End Get
            Set(ByVal Value As Integer)
                _repleamount = Value
            End Set
        End Property

        Public Property atmamount() As Integer
            Get
                Return _atmamount
            End Get
            Set(ByVal Value As Integer)
                _atmamount = Value
            End Set
        End Property
        Public Property Bck() As Integer
            Get
                Return _Bck
            End Get
            Set(ByVal Value As Integer)
                _Bck = Value
            End Set
        End Property
        Public Property lockType() As String
            Get
                Return _lockType
            End Get
            Set(ByVal Value As String)
                _lockType = Value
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

#End Region
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function


        ''*********************************** Cahnges Made By Santoh (Start) On 23-Dec-2008 **********************************************
        Public Function GetDailyRun() As DailyRunEmailCollection
            Dim SqlQuery As String = " select dailyrunid,dailyrunatmid,km,arrivaltime,departuretime,closeseal,auditcount,atmid,atmnumber,atmsite,statusid,rundate,upperlockid,lowerlockid,atmofficer1name,rsp1,rsp2,comodity,oper,parcelvalue,comodityid,servicetype,servicetypeid,quantity,isCounted,oprresult,branchid,locktypeid,pin1,pin2,pin3,pin4,stoptypeid,ocombo,isbackupkey,operator,PV,lock1,lock2,lock3,lock4,swapamount,repleamount,atmamount,Bck,lockType from V_RSEmail " & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), False)
        End Function

        Public Function FillDailyRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunEmailCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunEmailCollection
            Dim fNextResult As Boolean = True
            'If isPopulated Then itmList.Add(New DailyRunEmail(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunEmail(DataReader("dailyrunid"), DataReader("dailyrunatmid"), DataReader("km"), DataReader("arrivaltime"), DataReader("departuretime"), DataReader("closeseal"), DataReader("auditcount"), DataReader("atmid"), DataReader("atmnumber"), DataReader("atmsite"), DataReader("statusid"), DataReader("rundate"), DataReader("upperlockid"), DataReader("lowerlockid"), DataReader("atmofficer1name"), DataReader("rsp1"), DataReader("rsp2"), DataReader("comodity"), DataReader("oper"), DataReader("parcelvalue"), DataReader("comodityid"), DataReader("servicetype"), DataReader("servicetypeid"), DataReader("quantity"), DataReader("isCounted"), DataReader("oprresult"), DataReader("branchid"), DataReader("locktypeid"), DataReader("pin1"), DataReader("pin2"), DataReader("pin3"), DataReader("pin4"), DataReader("stoptypeid"), DataReader("ocombo"), DataReader("isbackupkey"), DataReader("operator"), DataReader("PV"), DataReader("lock1"), DataReader("lock2"), DataReader("lock3"), DataReader("lock4"), DataReader("swapamount"), DataReader("repleamount"), DataReader("atmamount"), DataReader("Bck"), DataReader("lockType")))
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

    End Class
End Namespace
