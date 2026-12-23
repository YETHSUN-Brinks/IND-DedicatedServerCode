Imports BASS
Imports SNG
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class OpenCloseSNG
        Inherits System.ComponentModel.Component
        Private _atmid As String
        Private _dailyrunid As String
        Private _dailyrunatmid As String
        Private _statusid As String
        Private _rsp1id As String

        Private _lockid As String
        Private _empid As String
        Private _dispid As String
        Private _rundate As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _DifHRLIM As String
        Private _HRLIM As String
        Private _employeeid As Integer
        Private _opercode As String
        Private _pin1 As String
        Private _pin2 As String
        Private _pin3 As String
        Private _pin4 As String
        Private _retcode As String
        Private _flmcallid As String

        Private _sngdt1 As DataTable
        Private _sngMSGdt As DataTable

        'Remove Below Written Code
        Private _flag As String
        Private _billtocustid As Integer

        Public Property billtocustid() As String
            Get
                Return _billtocustid
            End Get
            Set(ByVal value As String)
                _billtocustid = value
            End Set
        End Property

        Public Property flmcallid() As String
            Get
                Return _flmcallid
            End Get
            Set(ByVal value As String)
                _flmcallid = value
            End Set
        End Property
        ''''''''''''''''''''''''''''
        Public Property Flag() As String
            Get
                Return _flag
            End Get
            Set(ByVal value As String)
                _flag = value
            End Set
        End Property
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
        Public Property SngMSGdt() As DataTable
            Get
                Return _sngMSGdt
            End Get
            Set(ByVal value As DataTable)
                _sngMSGdt = value
            End Set
        End Property
        'Public Sub New(ByVal atmid As Integer, ByVal atmnumber As String, ByVal statusid As Integer, ByVal onholddate As String, ByVal onresumedate As String, ByVal transferdate As String, ByVal isapproved As Integer, ByVal takeoverdate As String, ByVal handedoverdate As String, ByVal flmbranchid As Integer, ByVal cashbranchid As Integer, ByVal networkid As Integer, ByVal bankid As Integer)
        Public Property sngDT1() As DataTable
            Get
                Return _sngdt1
            End Get
            Set(ByVal Value As DataTable)
                _sngdt1 = Value
            End Set
        End Property
        Public Property DailyRunAtmid() As String
            Get
                Return _dailyrunatmid
            End Get
            Set(ByVal Value As String)
                _dailyrunatmid = Value
            End Set
        End Property
        Public Property OperCode() As String
            Get
                Return _opercode
            End Get
            Set(ByVal Value As String)
                _opercode = Value
            End Set
        End Property
        Public Property EmployeeID() As Integer
            Get
                Return _employeeid
            End Get
            Set(ByVal Value As Integer)
                _employeeid = Value
            End Set
        End Property
        Public Property Pin1() As String
            Get
                Return _pin1
            End Get
            Set(ByVal Value As String)
                _pin1 = Value
            End Set
        End Property
        Public Property Pin2() As String
            Get
                Return _pin2
            End Get
            Set(ByVal Value As String)
                _pin2 = Value
            End Set
        End Property
        Public Property Pin3() As String
            Get
                Return _pin3
            End Get
            Set(ByVal Value As String)
                _pin3 = Value
            End Set
        End Property
        Public Property Pin4() As String
            Get
                Return _pin4
            End Get
            Set(ByVal Value As String)
                _pin4 = Value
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
        Public Property rsp1id() As String
            Get
                Return _rsp1id
            End Get
            Set(ByVal Value As String)
                _rsp1id = Value
            End Set
        End Property
        Public Property statusid() As String
            Get
                Return _statusid
            End Get
            Set(ByVal Value As String)
                _statusid = Value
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
        Public Property empid() As String
            Get
                Return _empid
            End Get
            Set(ByVal Value As String)
                _empid = Value
            End Set
        End Property
        Public Property lockid() As String
            Get
                Return _lockid
            End Get
            Set(ByVal Value As String)
                _lockid = Value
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

        Public Property dispid() As String
            Get
                Return _dispid
            End Get
            Set(ByVal Value As String)
                _dispid = Value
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
        Public Property DifHRLIM() As String
            Get
                Return _DifHRLIM
            End Get
            Set(ByVal value As String)
                _DifHRLIM = value
            End Set
        End Property
        Public Property HRLIM() As String
            Get
                Return _HRLIM
            End Get
            Set(ByVal value As String)
                _HRLIM = value
            End Set
        End Property
        Public Property retcode() As String
            Get
                Return _retcode
            End Get
            Set(ByVal value As String)
                _retcode = value
            End Set
        End Property
        Function dsItmReasign(ByVal openSNGDs As DataSet) As DataSet
            Dim dsobj As New SNG.SNGTransLinkTables
            Dim ds As New DataSet
            Dim dt As New DataTable
            ds = dsobj.SNGLinkTransactionTable()
            Dim reqcount As Integer
            reqcount = openSNGDs.Tables(0).Rows.Count
            dt = ds.Tables("dtTransReqInfo")
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("retCode") = 0
                    rrow("posted") = 0
                    rrow("reqCount") = reqcount
                    rrow("dispId") = dispid
                    rrow("lockId") = ""
                    rrow("atmId") = openSNGDs.Tables(0).Rows(i).Item("atmnumber").ToString.Trim()
                    rrow("userId") = openSNGDs.Tables(0).Rows(i).Item("newsnglockno").ToString.Trim()
                    rrow("routeId") = ""
                    rrow("tkId") = ""
                    rrow("operDate") = Now
                    rrow("operHour") = Now
                    'rrow("operHourLimit") = Trim(ConfigurationManager.AppSettings("HRSLIMIT"))
                    rrow("operHourLimit") = openSNGDs.Tables(0).Rows(i).Item("oper_hour_limit_new").ToString.Trim()
                    rrow("lockStat") = ""
                    rrow("statRet") = ""
                    rrow("operCode") = ""
                    rrow("operRet") = ""
                    rrow("operResult") = ""
                    rrow("spare") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function
#Region "Old Code Item Open DS 23-JAN_2009"
        'Function dsItmOpen(ByVal itm As ArrayList) As DataSet
        '    Dim dsobj As New SNG.SNGTransLinkTables
        '    Dim ds As New DataSet
        '    Dim dt As New DataTable
        '    ds = dsobj.SNGLinkTransactionTable()
        '    Dim reqcount As Integer
        '    reqcount = itm.Count
        '    dt = ds.Tables("dtTransReqInfo")
        '    If reqcount > 0 Then
        '        Dim i As Integer
        '        For i = 0 To reqcount - 1
        '            Dim rrow As DataRow = dt.NewRow()
        '            rrow("transCode") = 0
        '            rrow("retCode") = 0
        '            rrow("posted") = 0
        '            rrow("reqCount") = reqcount
        '            rrow("dispId") = dispid '"SAMSHUL"
        '            rrow("lockId") = "" 'itm(i).sglockid
        '            rrow("atmId") = itm(i).atmnumber
        '            rrow("userId") = itm(i).rsp1
        '            rrow("routeId") = Trim(itm(i).dailyrunatmid)
        '            rrow("tkId") = "" 'itm(i).tkid
        '            rrow("operDate") = Now
        '            rrow("operHour") = Now
        '            rrow("operHourLimit") = Trim(ConfigurationManager.AppSettings("HRSLIMIT"))
        '            rrow("lockStat") = ""
        '            rrow("statRet") = ""
        '            rrow("operCode") = ""
        '            rrow("operRet") = ""
        '            rrow("operResult") = ""
        '            rrow("spare") = "1"
        '            dt.Rows.Add(rrow)
        '        Next
        '    End If
        '    Return ds
        'End Function
#End Region

#Region "New Code Item Open DS 23-JAN-2009"
        Function dsItmOpen(ByVal sngDT As DataTable) As DataSet
            Dim dsobj As New SNG.SNGTransLinkTables
            Dim ds As New DataSet
            Dim dt As New DataTable
            ds = dsobj.SNGLinkTransactionTable()
            Dim reqcount As Integer
            reqcount = sngDT.Rows.Count
            dt = ds.Tables("dtTransReqInfo")
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("retCode") = 0
                    rrow("posted") = 0
                    rrow("reqCount") = reqcount
                    rrow("dispId") = dispid
                    rrow("lockId") = ""
                    rrow("atmId") = sngDT.Rows(i).Item("atmnumber").ToString.Trim()
                    rrow("userId") = sngDT.Rows(i).Item("snglockno").ToString.Trim()
                    rrow("routeId") = ""
                    rrow("tkId") = ""
                    rrow("operDate") = Now
                    rrow("operHour") = Now
                    'rrow("operHourLimit") = Trim(ConfigurationManager.AppSettings("HRSLIMIT"))
                    rrow("operHourLimit") = HRLIM
                    rrow("lockStat") = ""
                    rrow("statRet") = ""
                    rrow("operCode") = ""
                    rrow("operRet") = ""
                    rrow("operResult") = ""
                    rrow("spare") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function
#End Region
        Function dsItmClose(ByVal itm As ArrayList) As DataSet
            Dim dsobj As New SNG.SNGTransLinkTables
            Dim ds As New DataSet
            Dim dt As New DataTable
            ds = dsobj.SNGLinkTransactionTable()
            Dim reqcount As Integer
            reqcount = itm.Count
            dt = ds.Tables("dtTransReqInfo")
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("retCode") = 0
                    rrow("posted") = 0
                    rrow("reqCount") = reqcount
                    rrow("dispId") = dispid
                    rrow("lockId") = ""
                    rrow("atmId") = itm(i).atmnumber
                    rrow("userId") = itm(i).rsp1
                    rrow("routeId") = ""
                    rrow("tkId") = ""
                    rrow("operDate") = Now
                    rrow("operHour") = Now
                    rrow("operHourLimit") = Trim(ConfigurationManager.AppSettings("HRSLIMIT"))
                    rrow("lockStat") = ""
                    rrow("statRet") = ""
                    rrow("operCode") = ""
                    rrow("operRet") = ""
                    rrow("operResult") = ""
                    rrow("spare") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function

        ''Cretaed by ANAND on 25/02/2009 11.07AM
        Function dsItmCloseSingle() As DataSet
            Dim dsobj As New SNG.SNGTransLinkTables
            Dim ds As New DataSet
            Dim dt As New DataTable
            ds = dsobj.SNGLinkTransactionTable()
            Dim reqcount As Integer
            reqcount = 1
            dt = ds.Tables("dtTransReqInfo")
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("retCode") = 0
                    rrow("posted") = 0
                    rrow("reqCount") = reqcount
                    rrow("dispId") = dispid
                    rrow("lockId") = ""
                    rrow("atmId") = atmid
                    rrow("userId") = rsp1id
                    rrow("routeId") = ""
                    rrow("tkId") = ""
                    rrow("operDate") = Now
                    rrow("operHour") = Now
                    rrow("operHourLimit") = HRLIM
                    rrow("lockStat") = ""
                    rrow("statRet") = ""
                    rrow("operCode") = ""
                    rrow("operRet") = ""
                    rrow("operResult") = ""
                    rrow("spare") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function
        Function dsItmCloseMultiple(ByVal sngDS As DataSet) As DataSet
            Dim dsobj As New SNG.SNGTransLinkTables
            Dim ds As New DataSet
            Dim dt As New DataTable
            ds = dsobj.SNGLinkTransactionTable()
            Dim reqcount As Integer
            reqcount = sngDS.Tables(0).Rows.Count
            dt = ds.Tables("dtTransReqInfo")
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("retCode") = 0
                    rrow("posted") = 0
                    rrow("reqCount") = reqcount
                    rrow("dispId") = dispid
                    rrow("lockId") = ""
                    rrow("atmId") = sngDS.Tables(0).Rows(i).Item("atmnumber").ToString.Trim()
                    rrow("userId") = sngDS.Tables(0).Rows(i).Item("snglockno").ToString.Trim()
                    rrow("routeId") = ""
                    rrow("tkId") = ""
                    rrow("operDate") = Now
                    rrow("operHour") = Now
                    'rrow("operHourLimit") = Trim(ConfigurationManager.AppSettings("HRSLIMIT"))
                    rrow("operHourLimit") = HRLIM
                    rrow("lockStat") = ""
                    rrow("statRet") = ""
                    rrow("operCode") = ""
                    rrow("operRet") = ""
                    rrow("operResult") = ""
                    rrow("spare") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function
        Function dsItmCloseMultipleHour(ByVal sngDS As DataSet) As DataSet
            Dim dsobj As New SNG.SNGTransLinkTables
            Dim ds As New DataSet
            Dim dt As New DataTable
            ds = dsobj.SNGLinkTransactionTable()
            Dim reqcount As Integer
            reqcount = sngDS.Tables(0).Rows.Count
            dt = ds.Tables("dtTransReqInfo")
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("retCode") = 0
                    rrow("posted") = 0
                    rrow("reqCount") = reqcount
                    rrow("dispId") = dispid
                    rrow("lockId") = ""
                    rrow("atmId") = sngDS.Tables(0).Rows(i).Item("atmnumber").ToString.Trim()
                    rrow("userId") = sngDS.Tables(0).Rows(i).Item("snglockno").ToString.Trim()
                    rrow("routeId") = ""
                    rrow("tkId") = ""
                    rrow("operDate") = Now
                    rrow("operHour") = Now
                    'rrow("operHourLimit") = Trim(ConfigurationManager.AppSettings("HRSLIMIT"))
                    rrow("operHourLimit") = sngDS.Tables(0).Rows(i).Item("oper_hour_limit").ToString.Trim()
                    rrow("lockStat") = ""
                    rrow("statRet") = ""
                    rrow("operCode") = ""
                    rrow("operRet") = ""
                    rrow("operResult") = ""
                    rrow("spare") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function

        Public Function GetOpenLockNoTouchKey(ByVal ds As DataSet) As Integer
            'Dim SNGTrans As New SNG.SNG.Transactions
            Dim SNGTrans As New BAIPL.SNG.Transactions
            Dim SNGTimeout As Double
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))
            ds = SNGTrans.OpenLockNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            If SNGTrans.istimeout = False Then
                Return -1
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    WriteDataToServer(ds)
                End If
            End If

        End Function
        Public Function GetOpenLockNoTouchKeyMultiple(ByVal ds As DataSet) As Integer
            'Dim SNGTrans As New SNG.SNG.Transactions
            Dim SNGTrans As New BAIPL.SNG.Transactions
            Dim SNGTimeout As Double
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))
            ''Dummy Code
            'SNGTrans.Flag = Flag
            ''
            ds = SNGTrans.OpenLockNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            If SNGTrans.istimeout = False Then
                Return -1
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    WriteDataToServerMultiple(ds)
                End If
            End If

        End Function

        Public Function GetOpenLockNoTouchKeySingle(ByVal ds As DataSet) As Integer
            'Dim SNGTrans As New SNG.SNG.Transactions
            Dim SNGTrans As New BAIPL.SNG.Transactions
            Dim SNGTimeout As Double
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))
            ''Dummy Code
            'SNGTrans.Flag = Flag
            ''
            ds = SNGTrans.OpenLockNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            If SNGTrans.istimeout = False Then
                Return -1
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    WriteDataToServerSingle(ds)
                End If
            End If

        End Function
#Region "Get Employee PIN"
        Public Function addzero(ByVal str As String) As String
            If str <= -1 And str >= -9 Then
                str = "-0" & str.Substring(1, 1)
            End If

            If str >= 0 And str <= 9 Then
                str = "0" & str
            End If
            Return str
        End Function
        Public Function CheckDigit(ByVal str As String) As String
            Dim st As String
            If Len(str) > 2 Then
                If str.Substring(0, 1) = "-" And Len(str) = 4 Then
                    st = "-" & str.Substring(2, 2)
                End If
                If str.Substring(0, 1) <> "-" And Len(str) = 3 Then
                    st = str.Substring(1, 2)
                End If
                If str.Substring(0, 1) = "-" And Len(str) = 3 Then
                    st = str
                End If
            Else
                st = str
            End If
            Return st
        End Function
        Public Function GetPin1(ByVal ocombo As String, ByVal pin1 As Integer) As String
            If Not ocombo = "" Then
                Dim Result As String
                Dim r1 As String
                r1 = addzero(Convert.ToInt64(ocombo.Substring(0, 2)) + (pin1))
                Result = CheckDigit(r1)
                Return Result
            End If
        End Function
        Public Function GetPin2(ByVal ocombo As String, ByVal pin2 As Integer) As String
            If Not ocombo = "" Then
                Dim Result As String
                Dim r2 As String
                r2 = addzero(Convert.ToInt64(ocombo.Substring(2, 2)) + (pin2))
                Result = CheckDigit(r2)
                Return Result
            End If
        End Function
        Public Function GetPin3(ByVal ocombo As String, ByVal pin3 As Integer) As String
            If Not ocombo = "" Then
                Dim Result As String
                Dim r3 As String
                r3 = addzero(Convert.ToInt64(ocombo.Substring(4, 2)) + (pin3))
                Result = CheckDigit(r3)
                Return Result
            End If
        End Function
        Public Function GetPin4(ByVal ocombo As String, ByVal pin4 As Integer) As String
            If Not ocombo = "" Then
                Dim Result As String
                Dim r4 As String
                r4 = addzero(Convert.ToInt64(ocombo.Substring(6, 2)) + (pin4))
                Result = CheckDigit(r4)
                Return Result
            End If
        End Function

        Public Function GetEmployeePin(ByVal WhereClause As String) As SqlDataReader
            'Dim SqlQuery As String = "Select pinid,employeeid,locktypeid,pin1,pin2,pin3,pin4,pin5,pin6,mhpin,sngpin,manualpin,keypad,remarks from T_EmployeePin " & WhereClause
            Dim SqlQuery As String = "Select * from V_EmpPinLock " & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        Public Function UpdateCombination() As Integer
            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@pin1", Pin1)
            sqlParams(1) = New SqlParameter("@pin2", Pin2)
            sqlParams(2) = New SqlParameter("@pin3", Pin3)
            sqlParams(3) = New SqlParameter("@pin4", Pin4)
            sqlParams(4) = New SqlParameter("@dailyrunatmid", DailyRunAtmid)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateLockCombination", sqlParams)
            RetValue = sqlParams(5).Value
            sqlParams = Nothing
        End Function
#End Region
        Public Function GetOpenLockWithTouchKey(ByVal ds As DataSet) As Integer
            Dim SNGTrans As New SNG.SNG.Transactions
            Dim SNGTimeout As Double
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))
            ds = SNGTrans.OpenLock(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            If SNGTrans.istimeout = False Then
                Return -1
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    WriteDataToServer(ds)
                End If
            End If

        End Function
        Public Function GetCloseLockNoTouchKey(ByVal ds As DataSet) As Integer
            Dim SNGTrans As New BAIPL.SNG.Transactions
            Dim SNGTimeout As Double
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))
            ds = SNGTrans.CloseCodeNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            If SNGTrans.istimeout = False Then
                Return -1
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    WriteDataToServer(ds)
                End If
                Return 0
            End If
        End Function
        'Cretaed by Anand on 
        Public Function GetCloseLockNoTouchKeySingle(ByVal ds As DataSet, ByVal id As String) As Integer
            Dim SNGTrans As New BAIPL.SNG.Transactions
            Dim SNGTimeout As Double
            Dim NCRsngatmAvilable As Integer
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))
            NCRsngatmAvilable = GetNCRSngATm(ds.Tables(0).Rows(0)("atmId"))

            If (_billtocustid = 174) Then

                If NCRsngatmAvilable = 1 Then

                    ds = SNGTrans.CloseCodeNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDERNCR")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDERNCR")), ".REQ", ".REC", SNGTimeout)
                Else

                    ds = SNGTrans.CloseCodeNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)

                End If

            Else
                ds = SNGTrans.CloseCodeNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            End If



            If SNGTrans.istimeout = False Then
                Return Convert.ToInt32(retcode)
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    If (_billtocustid = 174) Then

                        WriteDataToServerNewNCR(ds, id)

                    Else

                        WriteDataToServerNew(ds, id)
                    End If


                End If
                Return Convert.ToInt32(retcode)
            End If
        End Function
        Public Function GetCloseLockNoTouchKeyMultiple(ByVal ds As DataSet) As Integer
            Dim SNGTrans As New BAIPL.SNG.Transactions
            Dim SNGTimeout As Double
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))

            ''Dummy Code
            'SNGTrans.Flag = Flag
            ' '''
            ds = SNGTrans.CloseCodeNoTouchKey(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            If SNGTrans.istimeout = False Then
                Return -1
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    WriteDataToServerMultiple(ds)
                End If
                Return 0
            End If
        End Function
        Public Function GetCloseLockWithTouchKey(ByVal ds As DataSet) As Integer
            Dim SNGTrans As New SNG.SNG.Transactions
            Dim SNGTimeout As Double
            SNGTimeout = CDbl(ConfigurationManager.AppSettings("SNGTimeOut"))
            ds = SNGTrans.CloseCode(ds, Trim(ConfigurationManager.AppSettings("SNGTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("SNGSERVERFOLDER")), ".REQ", ".REC", SNGTimeout)
            If SNGTrans.istimeout = False Then
                Return -1
            Else
                If ds.Tables("dtTransReqInfo").Rows.Count > 0 Then
                    WriteDataToServer(ds)
                End If
                Return 0
            End If
        End Function

        Sub WriteDataToServer(ByVal dstrans As DataSet)
            Dim sql As String = "select * from t_sngtransaction where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim i As Integer
            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "t_sngtransaction")

            For i = 0 To dstrans.Tables(0).Rows.Count - 1
                rownew = ds.Tables(0).NewRow
                rownew("trans_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
                rownew("ret_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
                rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
                rownew("req_count") = Left(Trim(dstrans.Tables(0).Rows(i).Item("reqCount")), 3)
                rownew("disp_id") = Trim(dstrans.Tables(0).Rows(i).Item("dispId"))
                rownew("lock_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockid")), 8)
                rownew("atm_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("atmid")), 10)
                rownew("user_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("userId")), 3)
                rownew("route_id") = Trim(dstrans.Tables(0).Rows(i).Item("routeId"))
                rownew("tk_id") = Trim(dstrans.Tables(0).Rows(i).Item("tkId"))
                rownew("oper_date") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operDate")), 8)
                rownew("oper_hour") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHour")), 2)
                rownew("oper_hour_limit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHourLimit")), 2)
                rownew("lock_stat") = Trim(dstrans.Tables(0).Rows(i).Item("lockStat"))
                rownew("stat_ret") = Trim(dstrans.Tables(0).Rows(i).Item("statRet"))
                rownew("oper_Code") = Trim(dstrans.Tables(0).Rows(i).Item("opercode"))
                rownew("oper_ret") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operRet")), 8)
                rownew("oper_Result") = Trim(dstrans.Tables(0).Rows(i).Item("operResult"))
                rownew("spare") = Trim(dstrans.Tables(0).Rows(i).Item("spare"))
                rownew("isdeleted") = 0
                rownew("oper_hour_orignal") = Now()
                ds.Tables(0).Rows.Add(rownew)
            Next
            Dim cb As New SqlCommandBuilder(adapters)
            adapters = cb.DataAdapter
            adapters.Update(ds, "t_sngtransaction")
            con.Close()
        End Sub
        'Created By Anand
        Sub WriteDataToServerNew(ByVal dstrans As DataSet, ByVal id As String)
            Dim sql As String = "select * from t_sngtransaction where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim i As Integer
            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "t_sngtransaction")

            For i = 0 To dstrans.Tables(0).Rows.Count - 1
                rownew = ds.Tables(0).NewRow
                rownew("trans_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
                rownew("ret_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
                rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
                rownew("req_count") = Left(Trim(dstrans.Tables(0).Rows(i).Item("reqCount")), 3)
                rownew("disp_id") = Trim(dstrans.Tables(0).Rows(i).Item("dispId"))
                rownew("lock_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockid")), 8)
                rownew("atm_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("atmid")), 10)
                rownew("user_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("userId")), 3)
                'rownew("user_id") = Trim(dstrans.Tables(0).Rows(i).Item("userId"))
                rownew("route_id") = Trim(dstrans.Tables(0).Rows(i).Item("routeId"))
                rownew("tk_id") = Trim(dstrans.Tables(0).Rows(i).Item("tkId"))
                rownew("oper_date") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operDate")), 8)
                rownew("oper_hour") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHour")), 2)
                rownew("oper_hour_limit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHourLimit")), 2)
                rownew("lock_stat") = Trim(dstrans.Tables(0).Rows(i).Item("lockStat"))
                rownew("stat_ret") = Trim(dstrans.Tables(0).Rows(i).Item("statRet"))
                rownew("oper_Code") = Trim(dstrans.Tables(0).Rows(i).Item("opercode"))
                rownew("oper_ret") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operRet")), 8)
                rownew("oper_Result") = Trim(dstrans.Tables(0).Rows(i).Item("operResult"))
                rownew("spare") = "1"
                rownew("isdeleted") = 0
                rownew("oper_hour_orignal") = Now()
                If id = 1 Then
                    rownew("col_2") = DailyRunAtmid
                ElseIf id = 2 Then
                    rownew("flmcallid") = flmcallid
                End If
                ds.Tables(0).Rows.Add(rownew)

                retcode = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
            Next
            Dim cb As New SqlCommandBuilder(adapters)
            adapters = cb.DataAdapter
            adapters.Update(ds, "t_sngtransaction")
            con.Close()
        End Sub

        Sub WriteDataToServerNewNCR(ByVal dstrans As DataSet, ByVal id As String)
            Dim sql As String = "select * from t_sngtransaction where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim i As Integer
            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "t_sngtransaction")

            For i = 0 To dstrans.Tables(0).Rows.Count - 1
                rownew = ds.Tables(0).NewRow
                rownew("trans_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
                rownew("ret_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
                rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
                rownew("req_count") = Left(Trim(dstrans.Tables(0).Rows(i).Item("reqCount")), 3)
                rownew("disp_id") = Trim(dstrans.Tables(0).Rows(i).Item("dispId"))
                rownew("lock_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockid")), 8)
                rownew("atm_id") = Replace(dstrans.Tables(0).Rows(i).Item("atmid"), Convert.ToChar(0),"")
                rownew("user_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("userId")), 3)
                'rownew("user_id") = Trim(dstrans.Tables(0).Rows(i).Item("userId"))
                rownew("route_id") = Trim(dstrans.Tables(0).Rows(i).Item("routeId"))
                rownew("tk_id") = Trim(dstrans.Tables(0).Rows(i).Item("tkId"))
                rownew("oper_date") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operDate")), 8)
                rownew("oper_hour") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHour")), 2)
                rownew("oper_hour_limit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHourLimit")), 2)
                rownew("lock_stat") = Trim(dstrans.Tables(0).Rows(i).Item("lockStat"))
                rownew("stat_ret") = Trim(dstrans.Tables(0).Rows(i).Item("statRet"))
                rownew("oper_Code") = Trim(dstrans.Tables(0).Rows(i).Item("opercode"))
                rownew("oper_ret") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operRet")), 8)
                rownew("oper_Result") = Trim(dstrans.Tables(0).Rows(i).Item("operResult"))
                rownew("spare") = "1"
                rownew("isdeleted") = 0
                rownew("oper_hour_orignal") = Now()
                If id = 1 Then
                    rownew("col_2") = DailyRunAtmid
                ElseIf id = 2 Then
                    rownew("flmcallid") = flmcallid
                End If
                ds.Tables(0).Rows.Add(rownew)

                retcode = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
            Next
            Dim cb As New SqlCommandBuilder(adapters)
            adapters = cb.DataAdapter
            adapters.Update(ds, "t_sngtransaction")
            con.Close()
        End Sub

        Sub WriteDataToServerMultiple(ByVal dstrans As DataSet)
            Dim sql As String = "select * from t_sngtransaction where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim dr1 As DataRelation
            Dim i As Integer = 0
            Dim htErrorDesc As New Hashtable
            htErrorDesc = GetLockReturnDesc(" where transcode=15")

            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "t_sngtransaction")

            dstrans.Tables.Add(sngDT1)
            dstrans.Tables(2).TableName = "Child"

            dr1 = New DataRelation("dr1_1", dstrans.Tables("dtTransReqInfo").Columns("atmid"), dstrans.Tables("child").Columns("atmnumber"), False)
            dstrans.Relations.Add(dr1)

            For Each parentRow As DataRow In dstrans.Tables(0).Rows
                rownew = ds.Tables(0).NewRow
                rownew("trans_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
                rownew("ret_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
                rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
                rownew("req_count") = Left(Trim(dstrans.Tables(0).Rows(i).Item("reqCount")), 3)
                rownew("disp_id") = Trim(dstrans.Tables(0).Rows(i).Item("dispId"))
                rownew("lock_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockid")), 8)
                rownew("atm_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("atmid")), 10)
                'rownew("user_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("userId")), 3)
                rownew("user_id") = Trim(dstrans.Tables(0).Rows(i).Item("userId"))
                rownew("route_id") = Trim(dstrans.Tables(0).Rows(i).Item("routeId"))
                rownew("tk_id") = Trim(dstrans.Tables(0).Rows(i).Item("tkId"))
                rownew("oper_date") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operDate")), 8)
                rownew("oper_hour") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHour")), 2)
                rownew("oper_hour_limit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHourLimit")), 2)
                rownew("lock_stat") = Trim(dstrans.Tables(0).Rows(i).Item("lockStat"))
                rownew("stat_ret") = Trim(dstrans.Tables(0).Rows(i).Item("statRet"))
                rownew("oper_Code") = Trim(dstrans.Tables(0).Rows(i).Item("opercode"))
                rownew("oper_ret") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operRet")), 8)
                rownew("oper_Result") = Trim(dstrans.Tables(0).Rows(i).Item("operResult"))
                'rownew("spare") = Trim(dstrans.Tables(0).Rows(i).Item("spare"))
                rownew("spare") = "1"
                rownew("isdeleted") = 0
                rownew("oper_hour_orignal") = Now()
                For Each childRow As DataRow In parentRow.GetChildRows("dr1_1")
                    rownew("col_2") = childRow("dailyrunatmid")
                    childRow("ret_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
                    Dim no As Integer = Convert.ToInt16(Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2))
                    childRow("errdesc") = htErrorDesc(no)
                Next
                ds.Tables(0).Rows.Add(rownew)
                i = i + 1
            Next

            SngMSGdt = dstrans.Tables("child").DefaultView.ToTable()

            Dim cb As New SqlCommandBuilder(adapters)
            adapters = cb.DataAdapter
            adapters.Update(ds, "t_sngtransaction")
            con.Close()
        End Sub
        Sub WriteDataToServerSingle(ByVal dstrans As DataSet)
            Dim sql As String = "select * from t_sngtransaction where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim dr1 As DataRelation
            Dim i As Integer = 0
            Dim htErrorDesc As New Hashtable
            htErrorDesc = GetLockReturnDesc(" where transcode=15")

            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "t_sngtransaction")

            dstrans.Tables.Add(sngDT1)
            dstrans.Tables(2).TableName = "Child"

            dr1 = New DataRelation("dr1_1", dstrans.Tables("dtTransReqInfo").Columns("atmid"), dstrans.Tables("child").Columns("atmnumber"), False)
            dstrans.Relations.Add(dr1)

            For Each parentRow As DataRow In dstrans.Tables(0).Rows
                rownew = ds.Tables(0).NewRow
                rownew("trans_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
                rownew("ret_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
                rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
                rownew("req_count") = Left(Trim(dstrans.Tables(0).Rows(i).Item("reqCount")), 3)
                rownew("disp_id") = Trim(dstrans.Tables(0).Rows(i).Item("dispId"))
                rownew("lock_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockid")), 8)
                rownew("atm_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("atmid")), 10)
                'rownew("user_id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("userId")), 3)
                rownew("user_id") = Trim(dstrans.Tables(0).Rows(i).Item("userId"))
                rownew("route_id") = Trim(dstrans.Tables(0).Rows(i).Item("routeId"))
                rownew("tk_id") = Trim(dstrans.Tables(0).Rows(i).Item("tkId"))
                rownew("oper_date") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operDate")), 8)
                rownew("oper_hour") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHour")), 2)
                rownew("oper_hour_limit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operHourLimit")), 2)
                rownew("lock_stat") = Trim(dstrans.Tables(0).Rows(i).Item("lockStat"))
                rownew("stat_ret") = Trim(dstrans.Tables(0).Rows(i).Item("statRet"))
                rownew("oper_Code") = Trim(dstrans.Tables(0).Rows(i).Item("opercode"))
                rownew("oper_ret") = Left(Trim(dstrans.Tables(0).Rows(i).Item("operRet")), 8)
                rownew("oper_Result") = Trim(dstrans.Tables(0).Rows(i).Item("operResult"))
                'rownew("spare") = Trim(dstrans.Tables(0).Rows(i).Item("spare"))
                rownew("spare") = "1"
                rownew("isdeleted") = 0
                rownew("oper_hour_orignal") = Now()
                For Each childRow As DataRow In parentRow.GetChildRows("dr1_1")
                    rownew("col_2") = childRow("dailyrunatmid")
                    childRow("ret_code") = Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2)
                    Dim no As Integer = Convert.ToInt16(Left(Trim(dstrans.Tables(0).Rows(i).Item("retCode")), 2))
                    childRow("errdesc") = htErrorDesc(no)
                Next
                ds.Tables(0).Rows.Add(rownew)
                i = i + 1
            Next

            SngMSGdt = dstrans.Tables("child").DefaultView.ToTable()
            sngDT1.Dispose()
            Dim cb As New SqlCommandBuilder(adapters)
            adapters = cb.DataAdapter
            adapters.Update(ds, "t_sngtransaction")
            con.Close()
        End Sub
        Private Function GetLockReturnDesc(ByVal WhereClause As String) As Hashtable
            Dim sqlquery As String = "select * from V_GetSNGRetCode " & WhereClause
            Dim dr As SqlDataReader
            Dim ht As New Hashtable
            dr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sqlquery)
            If dr.HasRows Then
                While dr.Read
                    ht.Add(dr("returncode"), dr("description"))
                End While
            End If
            Return ht
        End Function
        Function UpdateCloseSGLock(ByVal atmno As String)

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@atmid", atmno)
            sqlParams(2) = New SqlParameter("@statusid", statusid)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CloseAtmLockComb", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function GetNCRSngATm(ByVal custatmnumber As String) As Integer

            Dim str As String = "select * from T_NCRSNGActiveATM where  CustAtmnumber='" & Trim(custatmnumber) & "'"
            Dim atmstatus As Integer

            Dim dr As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)

            Dim dt As DataTable = New DataTable()
            dt.Load(dr)

            If dt.Rows.Count > 0 Then

                atmstatus = 1

            Else

                atmstatus = 0
            End If

            Return atmstatus

        End Function

    End Class
End Namespace
