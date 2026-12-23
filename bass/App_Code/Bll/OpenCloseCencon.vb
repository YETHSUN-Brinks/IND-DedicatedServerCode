Imports BASS
Imports Cencon
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class OpenCloseCencon
        Inherits System.ComponentModel.Component
        Private _atmid As String
        Private _atmnumber As String
        Private _statusid As String
        Private _rsp1id As String
        Private _retcode As String
        Private _lockid As String
        Private _empid As String
        Private _dispid As String
        Private _rundate As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _dailyrunid As String
        Private _dailyrunatmid As String
        Private _employeeid As Integer
        Private _opercode As String
        Private _pin1 As String
        Private _pin2 As String
        Private _pin3 As String
        Private _pin4 As String
        Private _auditcount As String
        Private _closeseal As String
        Private _rsp1 As String
        Private _olddailyrunatmid As Integer
        Private _newdailyrunatmid As Integer
        Private _oldatmofficerid As Integer
        Private _newatmofficerid As Integer
        Private _atmoffid As String
        Private _locktypeid As String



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
        Public Sub New(ByVal dailyrunatmid As Integer, ByVal auditcount As String, ByVal closeseal As String, ByVal rsp1 As String, ByVal dispid As String, ByVal atmnumber As String)
            _dailyrunatmid = dailyrunatmid
            _auditcount = auditcount
            _closeseal = closeseal
            _rsp1 = rsp1
            _dispid = dispid
            _atmnumber = atmnumber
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
        'Public Sub New(ByVal atmid As Integer, ByVal atmnumber As String, ByVal statusid As Integer, ByVal onholddate As String, ByVal onresumedate As String, ByVal transferdate As String, ByVal isapproved As Integer, ByVal takeoverdate As String, ByVal handedoverdate As String, ByVal flmbranchid As Integer, ByVal cashbranchid As Integer, ByVal networkid As Integer, ByVal bankid As Integer)
#End Region

#Region "Property"

        Public Property atmoffid() As String
            Get
                Return _atmoffid
            End Get
            Set(ByVal Value As String)
                _atmoffid = Value
            End Set
        End Property
        Public Property locktypeid() As String
            Get
                Return _locktypeid
            End Get
            Set(ByVal Value As String)
                _locktypeid = Value
            End Set
        End Property
        Public Property OldDailyRunAtmId() As Integer
            Get
                Return _olddailyrunatmid
            End Get
            Set(ByVal Value As Integer)
                _olddailyrunatmid = Value
            End Set
        End Property
        Public Property NewDailyRunAtmId() As Integer
            Get
                Return _newdailyrunatmid
            End Get
            Set(ByVal Value As Integer)
                _newdailyrunatmid = Value
            End Set
        End Property
        Public Property OldAtmOfficerId() As Integer
            Get
                Return _oldatmofficerid
            End Get
            Set(ByVal Value As Integer)
                _oldatmofficerid = Value
            End Set
        End Property
        Public Property NewAtmOfficerId() As Integer
            Get
                Return _newatmofficerid
            End Get
            Set(ByVal Value As Integer)
                _newatmofficerid = Value
            End Set
        End Property
        Public Property AtmNumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
            End Set
        End Property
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
        Public Property Rsp1() As String
            Get
                Return _rsp1
            End Get
            Set(ByVal Value As String)
                _rsp1 = Value
            End Set
        End Property
        Public Property retcode() As Integer
            Get
                Return _retcode
            End Get
            Set(ByVal Value As Integer)
                _retcode = Value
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
#End Region

        Function dsItmRasign(ByVal itm As ArrayList) As DataSet
            Dim dsobj As New Cencon.Cencon.CenconTransTables
            Dim ds As DataSet
            Dim dt As New DataTable
            ds = dsobj.CenconTransactionTable
            Dim reqcount As Integer
            reqcount = itm.Count
            dt = ds.Tables("dtCenconTransTransReqInfo")

            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("rc") = 0
                    rrow("posted") = 0
                    rrow("lMode") = 2
                    rrow("seq") = 0
                    rrow("callType") = 0
                    rrow("audit") = 0
                    rrow("lockname") = itm(i).atmnumber
                    rrow("route") = ""
                    rrow("coverCe") = ""
                    rrow("lockSer") = ""
                    rrow("id") = dispid
                    rrow("flmid") = rsp1id
                    rrow("flm2id") = empid
                    rrow("combo") = ""
                    rrow("combo2") = ""
                    rrow("seal") = ""
                    rrow("newFlmId") = ""
                    rrow("newFlm2Id") = ""
                    rrow("nickName") = ""
                    rrow("subAuth") = ""
                    rrow("subOpen") = ""
                    rrow("subClosed") = ""
                    rrow("numSub") = ""
                    rrow("sealExpansion") = ""
                    rrow("expand") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function

        Function dsItm(ByVal itm As ArrayList) As DataSet
            Dim dsobj As New Cencon.Cencon.CenconTransTables
            Dim ds As DataSet
            Dim dt As New DataTable
            ds = dsobj.CenconTransactionTable
            Dim reqcount As Integer
            reqcount = itm.Count
            dt = ds.Tables("dtCenconTransTransReqInfo")

            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = 0
                    rrow("rc") = 0
                    rrow("posted") = 0
                    rrow("lMode") = 2
                    rrow("seq") = 0
                    rrow("callType") = 0
                    rrow("audit") = 0
                    rrow("lockname") = itm(i).atmnumber
                    rrow("route") = ""
                    rrow("coverCe") = ""
                    rrow("lockSer") = ""
                    rrow("id") = dispid
                    rrow("flmid") = itm(i).rsp1
                    rrow("flm2id") = itm(i).atmofficer1empid
                    rrow("combo") = ""
                    rrow("combo2") = ""
                    rrow("seal") = ""
                    rrow("newFlmId") = ""
                    rrow("newFlm2Id") = ""
                    rrow("nickName") = ""
                    rrow("subAuth") = ""
                    rrow("subOpen") = ""
                    rrow("subClosed") = ""
                    rrow("numSub") = ""
                    rrow("sealExpansion") = ""
                    rrow("expand") = "1"
                    dt.Rows.Add(rrow)
                Next
            End If
            Return ds
        End Function

#Region "Old Open & Reassign Code 22-OCT-2008"
        'Function dsItmOpen(ByVal itm As ArrayList) As Integer
        '    Dim reqcount As Integer
        '    reqcount = itm.Count

        '    If reqcount > 0 Then

        '        Dim i As Integer
        '        For i = 0 To reqcount - 1

        '            Dim dsobj As New Cencon.Cencon.CenconTransTables
        '            Dim ds As DataSet
        '            Dim dt As New DataTable

        '            ds = dsobj.CenconTransactionTable
        '            dt = ds.Tables("dtCenconTransTransReqInfo")

        '            Dim rrow As DataRow = dt.NewRow()
        '            rrow("transCode") = "0" ' 0
        '            rrow("rc") = "0" '0
        '            rrow("posted") = "0"
        '            rrow("lMode") = "2"
        '            rrow("seq") = "0"
        '            rrow("callType") = "0"
        '            rrow("audit") = "0"
        '            rrow("lockname") = Trim(itm(i).atmnumber)  '"DEMOLOCK111" 
        '            rrow("route") = ""
        '            rrow("coverCe") = ""
        '            rrow("lockSer") = ""
        '            rrow("id") = dispid.Trim   '"123456789123456789111" 
        '            rrow("flmid") = Trim(itm(i).rsp1)
        '            rrow("flm2id") = Trim(itm(i).dailyrunatmid)
        '            rrow("combo") = "123456"
        '            rrow("combo2") = ""
        '            rrow("seal") = ""
        '            rrow("newFlmId") = ""
        '            rrow("newFlm2Id") = ""
        '            rrow("nickName") = ""
        '            rrow("subAuth") = ""
        '            rrow("subOpen") = ""
        '            rrow("subClosed") = ""
        '            rrow("numSub") = ""
        '            rrow("sealExpansion") = ""
        '            rrow("expand") = "1"
        '            dt.Rows.Add(rrow)
        '            If GetOpenLock(ds) = -1 Then
        '                Return -1
        '                Exit For
        '            End If
        '        Next
        '    End If
        'End Function
#End Region

#Region "New Open & Reassign code 22-OCT-2008"
        Function dsItmOpen(ByVal itm As ArrayList) As Integer
            Dim reqcount As Integer
            reqcount = itm.Count

            If reqcount > 0 Then

                Dim i As Integer
                For i = 0 To reqcount - 1

                    Dim dsobj As New Cencon.Cencon.CenconTransTables
                    Dim ds As DataSet
                    Dim dt As New DataTable

                    ds = dsobj.CenconTransactionTable
                    dt = ds.Tables("dtCenconTransTransReqInfo")

                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = "0" ' 0
                    rrow("rc") = "0" '0
                    rrow("posted") = "0"
                    rrow("lMode") = "2"
                    rrow("seq") = "0"
                    rrow("callType") = "0"
                    rrow("audit") = "0"
                    rrow("lockname") = Trim(itm(i).atmnumber)  '"DEMOLOCK111" 
                    rrow("route") = ""
                    rrow("coverCe") = ""
                    rrow("lockSer") = ""
                    rrow("id") = dispid.Trim   '"123456789123456789111" 
                    rrow("flmid") = Trim(itm(i).rsp1)
                    rrow("flm2id") = Trim(itm(i).dailyrunatmid)
                    rrow("combo") = ""
                    rrow("combo2") = ""
                    rrow("seal") = ""
                    rrow("newFlmId") = ""
                    rrow("newFlm2Id") = ""
                    rrow("nickName") = ""
                    rrow("subAuth") = ""
                    rrow("subOpen") = ""
                    rrow("subClosed") = ""
                    rrow("numSub") = ""
                    rrow("sealExpansion") = ""
                    rrow("expand") = "1"
                    dt.Rows.Add(rrow)
                    If GetOpenLock(ds) = -1 Then
                        Return -1
                        Exit For
                    End If
                Next
            End If
        End Function
#End Region

        Function dsReassignItm(ByVal itm As ArrayList) As Integer
            Dim reqcount As Integer
            Dim ret As Integer
            reqcount = itm.Count

            If reqcount > 0 Then

                Dim i As Integer
                For i = 0 To reqcount - 1

                    Dim dsobj As New Cencon.CenconTransTables
                    Dim ds As DataSet
                    Dim dt As New DataTable

                    ds = dsobj.CenconTransactionTable
                    dt = ds.Tables("dtCenconTransTransReqInfo")

                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = "0" ' 0
                    rrow("rc") = "0" '0
                    rrow("posted") = "0"
                    rrow("lMode") = "2"
                    rrow("seq") = "0"
                    rrow("callType") = "0"
                    rrow("audit") = "0"
                    rrow("lockname") = Trim(itm(i).atmnumber)  '"DEMOLOCK111" 
                    rrow("route") = ""
                    rrow("coverCe") = ""
                    rrow("lockSer") = ""
                    rrow("id") = dispid.Trim   ''"123456789123456789111" 
                    rrow("flmid") = Trim(itm(i).rsp1)
                    rrow("flm2id") = ""
                    rrow("combo") = ""
                    rrow("combo2") = ""
                    rrow("seal") = ""
                    rrow("newFlmId") = Trim(itm(i).rsp2)
                    rrow("newFlm2Id") = ""
                    rrow("nickName") = ""
                    rrow("subAuth") = ""
                    rrow("subOpen") = ""
                    rrow("subClosed") = ""
                    rrow("numSub") = ""
                    rrow("sealExpansion") = ""
                    rrow("expand") = "1"
                    dt.Rows.Add(rrow)
                    DailyRunAtmid = itm(i).dailyrunatmid
                    EmployeeID = itm(i).newatmofficerid
                    ret = GetReasignLock(ds)
                Next
            End If
        End Function
#Region "Cencon Lock Reassign"
        Public Function GetReasignLock(ByVal ds As DataSet) As Integer
            Dim CENTrans As New Transactions
            ds = CENTrans.ReassignLock(ds, Trim(ConfigurationManager.AppSettings("CTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("CSERVERFOLDER")), ".RIN", ".RO")
            If CENTrans.istimeout = False Then
                Return -1
            Else
                Dim ret As String = Nothing
                If ds.Tables("dtCenconTransTransReqInfo").Rows.Count > 0 Then
                    ret = WriteDataToServer(ds)
                    If ret = 0 Then
                        Dim objemp As SqlDataReader = GetEmployeePin(" where employeeid=" & EmployeeID & " and locktypeid=2")
                        If objemp.HasRows Then
                            While objemp.Read
                                Pin1 = GetPin1(OperCode, objemp("pin1"))
                                Pin2 = GetPin2(OperCode, objemp("pin2"))
                                Pin3 = GetPin3(OperCode, objemp("pin3"))
                                Pin4 = "00"
                                Dim RetVal As Integer = UpdateCombination()
                            End While
                        End If
                        objemp.Close()
                        objemp = Nothing
                    End If
                End If
                Return Convert.ToInt32(ret)
            End If
        End Function
#End Region

        Function dsItmClose(ByVal itm As ArrayList) As Integer
            Dim reqcount As Integer
            Dim ret As Integer
            reqcount = itm.Count
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim dsobj As New Cencon.CenconTransTables
                    Dim ds As DataSet
                    Dim dt As New DataTable
                    ds = dsobj.CenconTransactionTable
                    dt = ds.Tables("dtCenconTransTransReqInfo")
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = "0" ' 0
                    rrow("rc") = "0" '0
                    rrow("posted") = "0"
                    rrow("lMode") = "2"
                    rrow("seq") = "0"
                    rrow("callType") = "0"
                    rrow("audit") = Trim(itm(i).auditcount)
                    rrow("lockname") = Trim(itm(i).atmnumber)
                    rrow("route") = ""
                    rrow("coverCe") = ""
                    rrow("lockSer") = ""
                    rrow("id") = dispid.Trim
                    rrow("flmid") = Trim(itm(i).rsp1)
                    rrow("flm2id") = ""
                    rrow("combo") = ""
                    rrow("combo2") = ""
                    rrow("seal") = Trim(itm(i).closeseal)
                    rrow("newFlmId") = ""
                    rrow("newFlm2Id") = ""
                    rrow("nickName") = ""
                    rrow("subAuth") = ""
                    rrow("subOpen") = ""
                    rrow("subClosed") = ""
                    rrow("numSub") = ""
                    rrow("sealExpansion") = ""
                    rrow("expand") = "1"
                    dt.Rows.Add(rrow)
                    DailyRunAtmid = itm(i).dailyrunatmid
                    ret = GetCloseLock(ds)
                Next
            End If
            Return ret
        End Function
        Function dsItmCloseDS(ByVal CenconDS As DataSet) As Integer
            Dim reqcount As Integer
            Dim ret As Integer
            reqcount = CenconDS.Tables(0).Rows.Count
            If reqcount > 0 Then
                Dim i As Integer
                For i = 0 To reqcount - 1
                    Dim dsobj As New Cencon.CenconTransTables
                    Dim ds As DataSet
                    Dim dt As New DataTable
                    ds = dsobj.CenconTransactionTable
                    dt = ds.Tables("dtCenconTransTransReqInfo")
                    Dim rrow As DataRow = dt.NewRow()
                    rrow("transCode") = "0" ' 0
                    rrow("rc") = "0" '0
                    rrow("posted") = "0"
                    rrow("lMode") = "2"
                    rrow("seq") = "0"
                    rrow("callType") = "0"
                    rrow("audit") = Trim(CenconDS.Tables(0).Rows(i).Item("auditcount"))
                    rrow("lockname") = Trim(CenconDS.Tables(0).Rows(i).Item("atmnumber"))
                    rrow("route") = ""
                    rrow("coverCe") = ""
                    rrow("lockSer") = ""
                    rrow("id") = dispid.Trim
                    rrow("flmid") = Trim(CenconDS.Tables(0).Rows(i).Item("rsp1"))
                    rrow("flm2id") = ""
                    rrow("combo") = ""
                    rrow("combo2") = ""
                    rrow("seal") = Trim(CenconDS.Tables(0).Rows(i).Item("closeseal"))
                    rrow("newFlmId") = ""
                    rrow("newFlm2Id") = ""
                    rrow("nickName") = ""
                    rrow("subAuth") = ""
                    rrow("subOpen") = ""
                    rrow("subClosed") = ""
                    rrow("numSub") = ""
                    rrow("sealExpansion") = ""
                    rrow("expand") = "1"
                    dt.Rows.Add(rrow)
                    DailyRunAtmid = CenconDS.Tables(0).Rows(i).Item("dailyrunatmid")
                    ret = GetCloseLock(ds)
                Next
            End If
            Return ret
        End Function
       

#Region "Old Code 22-OCT-2008"
        'Public Function GetOpenLock(ByVal ds As DataSet) As Integer
        '    Dim CENTrans As New Cencon.Cencon.Transactions
        '    ds = CENTrans.OpenLock(ds, Trim(ConfigurationManager.AppSettings("CTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("CSERVERFOLDER")), ".RIN", ".RO")
        '    If CENTrans.istimeout = False Then
        '        Return -1
        '    Else
        '        If ds.Tables("dtCenconTransTransReqInfo").Rows.Count > 0 Then
        '            WriteDataToServer(ds)
        '        End If
        '        Return 0
        '    End If
        'End Function
#End Region

#Region "New Code 22-Oct-2008"
        Public Function GetOpenLock(ByVal ds As DataSet) As Integer
            'Dim CENTrans As New Cencon.Cencon.Transactions
            Dim CENTrans As New Cencon.Transactions
            ds = CENTrans.OpenLock(ds, Trim(ConfigurationManager.AppSettings("CTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("CSERVERFOLDER")), ".RIN", ".RO")
            If CENTrans.istimeout = False Then
                Return -1
            Else
                Dim ret As String = Nothing
                If ds.Tables("dtCenconTransTransReqInfo").Rows.Count > 0 Then
                    ret = WriteDataToServer(ds)
                    If ret = 0 Then
                        Dim objemp As SqlDataReader = GetEmployeePin(" where employeeid=" & EmployeeID & " and locktypeid=2")
                        If objemp.HasRows Then
                            While objemp.Read
                                Pin1 = GetPin1(OperCode, objemp("pin1"))
                                Pin2 = GetPin2(OperCode, objemp("pin2"))
                                Pin3 = GetPin3(OperCode, objemp("pin3"))
                                Pin4 = "00"
                                Dim RetVal As Integer = UpdateCombination()
                            End While
                        End If
                        objemp.Close()
                        objemp = Nothing
                    End If
                End If
                Return Convert.ToInt32(ret)
            End If
        End Function
        'Public Function GetOpenLock(ByVal ds As DataSet) As Integer
        '    'Dim CENTrans As New Cencon.Cencon.Transactions
        '    Dim ret As String = Nothing
        '    If ds.Tables("dtCenconTransTransReqInfo").Rows.Count > 0 Then
        '        OperCode = "989376"
        '        ret = 0
        '        If ret = 0 Then
        '            Dim objemp As SqlDataReader = GetEmployeePin(" where employeeid=" & EmployeeID & " and locktypeid=2")
        '            If objemp.HasRows Then
        '                While objemp.Read
        '                    Pin1 = GetPin1(OperCode, objemp("pin1"))
        '                    Pin2 = GetPin2(OperCode, objemp("pin2"))
        '                    Pin3 = GetPin3(OperCode, objemp("pin3"))
        '                    Pin4 = "00"
        '                    Dim RetVal As Integer = UpdateCombination()
        '                End While
        '            End If
        '            objemp.Close()
        '            objemp = Nothing
        '        End If
        '    End If
        'End Function
#End Region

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


        Public Function GetCloseLock(ByVal ds As DataSet) As Integer
            'Dim CENTrans As New Cencon.Cencon.Transactions
            Dim CENTrans As New Cencon.Transactions
            ds = CENTrans.ClockLock(ds, Trim(ConfigurationManager.AppSettings("CTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("CSERVERFOLDER")), ".RIN", ".RO")
            If CENTrans.istimeout = False Then
                Return -1
            Else
                Dim ret As String = Nothing
                If ds.Tables("dtCenconTransTransReqInfo").Rows.Count > 0 Then
                    ret = WriteDataToServer(ds)
                End If
                Return Convert.ToInt32(ret)
            End If
        End Function
#Region "Old Code 22-OCT-2008"
        'Sub WriteDataToServer(ByVal dstrans As DataSet)
        '    Dim sql As String = "select * from T_CenconTransaction where 1=2"
        '    Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
        '    Dim cmd As New SqlCommand(sql, con)
        '    Dim adapters As New SqlDataAdapter(cmd)
        '    Dim ds As New DataSet
        '    Dim rownew As DataRow
        '    Dim i As Integer
        '    con.Open()
        '    adapters.FillSchema(ds, SchemaType.Source, "T_CenconTransaction")
        '    For i = 0 To dstrans.Tables(0).Rows.Count - 1
        '        rownew = ds.Tables(0).NewRow
        '        rownew("transCode") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
        '        rownew("rc") = Left(Trim(dstrans.Tables(0).Rows(i).Item("rc")), 2)
        '        rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
        '        rownew("lMode") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lMode")), 2)
        '        rownew("seq") = Left(Trim(dstrans.Tables(0).Rows(i).Item("seq")), 2)
        '        rownew("callType") = Left(Trim(dstrans.Tables(0).Rows(i).Item("callType")), 2)
        '        rownew("audit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("audit")), 2)
        '        rownew("lockname") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockname")), 11)
        '        rownew("route") = Left(Trim(dstrans.Tables(0).Rows(i).Item("route")), 9)
        '        rownew("coverCe") = Left(Trim(dstrans.Tables(0).Rows(i).Item("coverCe")), 2)
        '        rownew("lockSer") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockSer")), 7)
        '        rownew("id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("id")), 21)
        '        rownew("flmid") = Left(Trim(dstrans.Tables(0).Rows(i).Item("flmid")), 21)
        '        rownew("flm2id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("flm2id")), 21)
        '        rownew("combo") = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo")), 7)
        '        rownew("combo2") = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo2")), 7)
        '        rownew("seal") = Left(Trim(dstrans.Tables(0).Rows(i).Item("seal")), 3)
        '        rownew("newFlmId") = Left(Trim(dstrans.Tables(0).Rows(i).Item("newFlmId")), 21)
        '        rownew("newFlm2Id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("newFlm2Id")), 21)
        '        rownew("nickName") = Left(Trim(dstrans.Tables(0).Rows(i).Item("nickName")), 10)
        '        rownew("subAuth") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subAuth")), 5)
        '        rownew("subOpen") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subOpen")), 5)
        '        rownew("subClosed") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subClosed")), 5)
        '        rownew("numSub") = Left(Trim(dstrans.Tables(0).Rows(i).Item("numSub")), 2)
        '        rownew("sealExpansion") = Left(Trim(dstrans.Tables(0).Rows(i).Item("sealExpansion")), 2)
        '        rownew("expand") = Left(Trim(dstrans.Tables(0).Rows(i).Item("expand")), 15)
        '        rownew("isdeleted") = 0
        '        ds.Tables(0).Rows.Add(rownew)
        '    Next
        '    Dim cb As New SqlCommandBuilder(adapters)
        '    adapters = cb.DataAdapter
        '    adapters.Update(ds, "T_CenconTransaction")
        '    con.Close()
        'End Sub
#End Region

#Region "New Code 22-OCT-2008"
        Private Function WriteDataToServer(ByVal dstrans As DataSet) As String
            Dim sql As String = "select * from T_CenconTransaction where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim i As Integer
            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "T_CenconTransaction")
            For i = 0 To dstrans.Tables(0).Rows.Count - 1
                rownew = ds.Tables(0).NewRow
                rownew("transCode") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
                rownew("rc") = Left(Trim(dstrans.Tables(0).Rows(i).Item("rc")), 2)
                rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
                rownew("lMode") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lMode")), 2)
                rownew("seq") = Left(Trim(dstrans.Tables(0).Rows(i).Item("seq")), 2)
                rownew("callType") = Left(Trim(dstrans.Tables(0).Rows(i).Item("callType")), 2)
                rownew("audit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("audit")), 2)
                rownew("lockname") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockname")), 11)
                rownew("route") = Left(Trim(dstrans.Tables(0).Rows(i).Item("route")), 9)
                rownew("coverCe") = Left(Trim(dstrans.Tables(0).Rows(i).Item("coverCe")), 2)
                rownew("lockSer") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockSer")), 7)
                rownew("id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("id")), 21)
                rownew("flmid") = Left(Trim(dstrans.Tables(0).Rows(i).Item("flmid")), 21)
                rownew("flm2id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("flm2id")), 21)
                rownew("combo") = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo")), 7)
                rownew("combo2") = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo2")), 7)
                rownew("seal") = Left(Trim(dstrans.Tables(0).Rows(i).Item("seal")), 3)
                rownew("newFlmId") = Left(Trim(dstrans.Tables(0).Rows(i).Item("newFlmId")), 21)
                rownew("newFlm2Id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("newFlm2Id")), 21)
                rownew("nickName") = Left(Trim(dstrans.Tables(0).Rows(i).Item("nickName")), 10)
                rownew("subAuth") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subAuth")), 5)
                rownew("subOpen") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subOpen")), 5)
                rownew("subClosed") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subClosed")), 5)
                rownew("numSub") = Left(Trim(dstrans.Tables(0).Rows(i).Item("numSub")), 2)
                rownew("sealExpansion") = Left(Trim(dstrans.Tables(0).Rows(i).Item("sealExpansion")), 2)
                rownew("expand") = Left(Trim(dstrans.Tables(0).Rows(i).Item("expand")), 15)
                rownew("isdeleted") = 0
                rownew("flmcallid") = "" 'New Column in Table To FLM CAll
                rownew("col_1") = DailyRunAtmid.Trim
                rownew("col_2") = ""

                OperCode = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo")), 7)

                ds.Tables(0).Rows.Add(rownew)
            Next

            Dim cb As New SqlCommandBuilder(adapters)
            adapters = cb.DataAdapter
            adapters.Update(ds, "T_CenconTransaction")
            con.Close()
            Return Left(Trim(dstrans.Tables(0).Rows(0).Item("rc")), 2)
        End Function

#End Region
        Function UpdateCloseCenConLock(ByVal atmid As String) As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@atmid", atmid)
            sqlParams(2) = New SqlParameter("@statusid", statusid)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CloseAtmLockComb", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Function UpdateLastCombination() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@olddailyrunatmid", olddailyrunatmid)
            sqlParams(1) = New SqlParameter("@newdailyrunatmid", newdailyrunatmid)
            sqlParams(2) = New SqlParameter("@oldatmofficerid", oldatmofficerid)
            sqlParams(3) = New SqlParameter("@newatmofficerid", newatmofficerid)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateLastCombination", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Function InsertLastCombination() As Integer

            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunatmid", DailyRunAtmid)
            sqlParams(1) = New SqlParameter("@atmofficerid", EmployeeID)
            sqlParams(2) = New SqlParameter("@atmid", atmid)
            sqlParams(3) = New SqlParameter("@pin1", Pin1)
            sqlParams(4) = New SqlParameter("@pin2", Pin2)
            sqlParams(5) = New SqlParameter("@pin3", Pin3)
            sqlParams(6) = New SqlParameter("@pin4", Pin4)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertLastCombination", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function

       
        Function atostring(ByVal ar As ArrayList) As String
            Dim str As String = ""
            str = ar(0) & ar(1) & ar(2) & ar(3) & ar(4) & ar(5) & ar(6) & ar(7) & ar(8) & ar(9) & ar(10)
            Return str.Trim()
        End Function

        Public Function GetIndividualCloseLockList() As IndividualLockCloseCollection
            Dim objCencon As New BASS.BrinksArya.BusinessLogicLayer.OpenCloseCencon
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.IndividualLockCloseCollection
            itmList.Add(New OpenCloseCencon(DailyRunAtmid, AuditCount, CloseSeal, Rsp1, dispid, AtmNumber))
            Return itmList
        End Function
        Public Function GetLastCombo(ByVal ds As DataSet) As Integer
            'Dim CENTrans As New Cencon.Cencon.Transactions
            Dim CENTrans As New Transactions
            ds = CENTrans.GetLastCombo(ds, Trim(ConfigurationManager.AppSettings("CTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("CSERVERFOLDER")), ".RIN", ".RO")
            If CENTrans.istimeout = False Then
                Return -1
            Else
                Dim ret As String = Nothing
                If ds.Tables("dtCenconTransTransReqInfo").Rows.Count > 0 Then
                    ret = WriteDataToServer(ds)
                End If
                Return 0
            End If
        End Function

        Public Function GetLastComboNew(ByVal ds As DataSet) As Integer
            'Dim CENTrans As New Cencon.Cencon.Transactions
            Dim CENTrans As New Transactions
            ds = CENTrans.GetLastCombo(ds, Trim(ConfigurationManager.AppSettings("CTEMPFOLDER")), Trim(ConfigurationManager.AppSettings("CSERVERFOLDER")), ".RIN", ".RO")
            If CENTrans.istimeout = False Then
                Return -1
            Else
                Dim ret As String = Nothing
                If ds.Tables("dtCenconTransTransReqInfo").Rows.Count > 0 Then
                    ret = WriteDataToServerNew(ds)
                End If
                Return ret
            End If
        End Function
        Function closelockNew(ByVal audit As Integer, ByVal atmno As String, ByVal dis As String, ByVal rsp1 As String, ByVal closeseal As Integer, ByVal did As String) As Integer
            'Dim reqcount As Integer
            Dim ret As Integer
            'reqcount = itm.Count
            'If reqcount > 0 Then
            Dim i As Integer
            'For i = 0 To reqcount - 1
            Dim dsobj As New Cencon.CenconTransTables
            Dim ds As DataSet
            Dim dt As New DataTable
            ds = dsobj.CenconTransactionTable
            dt = ds.Tables("dtCenconTransTransReqInfo")
            Dim rrow As DataRow = dt.NewRow()
            rrow("transCode") = "0" ' 0
            rrow("rc") = "0" '0
            rrow("posted") = "0"
            rrow("lMode") = "2"
            rrow("seq") = "0"
            rrow("callType") = "0"
            rrow("audit") = audit
            rrow("lockname") = Trim(atmno)
            rrow("route") = ""
            rrow("coverCe") = ""
            rrow("lockSer") = ""
            rrow("id") = dis
            rrow("flmid") = Trim(rsp1)
            rrow("flm2id") = ""
            rrow("combo") = ""
            rrow("combo2") = ""
            rrow("seal") = closeseal
            rrow("newFlmId") = ""
            rrow("newFlm2Id") = ""
            rrow("nickName") = ""
            rrow("subAuth") = ""
            rrow("subOpen") = ""
            rrow("subClosed") = ""
            rrow("numSub") = ""
            rrow("sealExpansion") = ""
            rrow("expand") = "1"
            dt.Rows.Add(rrow)
            DailyRunAtmid = did
            ret = GetCloseLock(ds)
            'Next
            'End If
            Return ret
        End Function

        Function dsItmLastCombo() As DataSet
            'Dim reqcount As Integer
            'reqcount = itm.Count

            'If reqcount > 0 Then

            'Dim i As Integer
            'For i = 0 To reqcount - 1

            Dim dsobj As New Cencon.Cencon.CenconTransTables
            Dim ds As DataSet
            Dim dt As New DataTable

            ds = dsobj.CenconTransactionTable
            dt = ds.Tables("dtCenconTransTransReqInfo")

            Dim rrow As DataRow = dt.NewRow()
            rrow("transCode") = "0" ' 0
            rrow("rc") = "0" '0
            rrow("posted") = "0"
            rrow("lMode") = "2"
            rrow("seq") = "0"
            rrow("callType") = "0"
            rrow("audit") = "0"
            rrow("lockname") = atmnumber 'Trim(itm(i).atmnumber)  '"DEMOLOCK111" 
            rrow("route") = ""
            rrow("coverCe") = ""
            rrow("lockSer") = ""
            rrow("id") = dispid.Trim   '"123456789123456789111" 
            rrow("flmid") = rsp1 'Trim(itm(i).rsp1)
            rrow("flm2id") = "" 'Trim(itm(i).dailyrunatmid)
            rrow("combo") = ""
            rrow("combo2") = ""
            rrow("seal") = ""
            rrow("newFlmId") = ""
            rrow("newFlm2Id") = ""
            rrow("nickName") = ""
            rrow("subAuth") = ""
            rrow("subOpen") = ""
            rrow("subClosed") = ""
            rrow("numSub") = ""
            rrow("sealExpansion") = ""
            rrow("expand") = "2"
            dt.Rows.Add(rrow)
            'If GetOpenLock(ds) = -1 Then
            Return ds
            'Exit For
            'End If
            'Next
            'End If
        End Function


        'without updating the t_cencontransaction

        Private Function WriteDataToServerNew(ByVal dstrans As DataSet) As String
            Dim sql As String = "select * from T_CenconTransaction where 1=2"
            Dim con As New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As New SqlCommand(sql, con)
            Dim adapters As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            Dim rownew As DataRow
            Dim i As Integer
            con.Open()
            adapters.FillSchema(ds, SchemaType.Source, "T_CenconTransaction")
            For i = 0 To dstrans.Tables(0).Rows.Count - 1
                rownew = ds.Tables(0).NewRow
                rownew("transCode") = Left(Trim(dstrans.Tables(0).Rows(i).Item("transCode")), 2)
                rownew("rc") = Left(Trim(dstrans.Tables(0).Rows(i).Item("rc")), 2)
                rownew("posted") = Left(Trim(dstrans.Tables(0).Rows(i).Item("posted")), 10)
                rownew("lMode") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lMode")), 2)
                rownew("seq") = Left(Trim(dstrans.Tables(0).Rows(i).Item("seq")), 2)
                rownew("callType") = Left(Trim(dstrans.Tables(0).Rows(i).Item("callType")), 2)
                rownew("audit") = Left(Trim(dstrans.Tables(0).Rows(i).Item("audit")), 2)
                rownew("lockname") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockname")), 11)
                rownew("route") = Left(Trim(dstrans.Tables(0).Rows(i).Item("route")), 9)
                rownew("coverCe") = Left(Trim(dstrans.Tables(0).Rows(i).Item("coverCe")), 2)
                rownew("lockSer") = Left(Trim(dstrans.Tables(0).Rows(i).Item("lockSer")), 7)
                rownew("id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("id")), 21)
                rownew("flmid") = Left(Trim(dstrans.Tables(0).Rows(i).Item("flmid")), 21)
                rownew("flm2id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("flm2id")), 21)
                rownew("combo") = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo")), 7)
                rownew("combo2") = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo2")), 7)
                rownew("seal") = Left(Trim(dstrans.Tables(0).Rows(i).Item("seal")), 3)
                rownew("newFlmId") = Left(Trim(dstrans.Tables(0).Rows(i).Item("newFlmId")), 21)
                rownew("newFlm2Id") = Left(Trim(dstrans.Tables(0).Rows(i).Item("newFlm2Id")), 21)
                rownew("nickName") = Left(Trim(dstrans.Tables(0).Rows(i).Item("nickName")), 10)
                rownew("subAuth") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subAuth")), 5)
                rownew("subOpen") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subOpen")), 5)
                rownew("subClosed") = Left(Trim(dstrans.Tables(0).Rows(i).Item("subClosed")), 5)
                rownew("numSub") = Left(Trim(dstrans.Tables(0).Rows(i).Item("numSub")), 2)
                rownew("sealExpansion") = Left(Trim(dstrans.Tables(0).Rows(i).Item("sealExpansion")), 2)
                rownew("expand") = Left(Trim(dstrans.Tables(0).Rows(i).Item("expand")), 15)
                rownew("isdeleted") = 0
                rownew("flmcallid") = "" 'New Column in Table To FLM CAll
                rownew("col_1") = DailyRunAtmid.Trim
                rownew("col_2") = ""

                OperCode = Left(Trim(dstrans.Tables(0).Rows(i).Item("combo")), 7)

                ds.Tables(0).Rows.Add(rownew)
            Next

            'Dim cb As New SqlCommandBuilder(adapters)
            'adapters = cb.DataAdapter
            'adapters.Update(ds, "T_CenconTransaction")
            con.Close()
            Return Left(Trim(dstrans.Tables(0).Rows(0).Item("rc")), 2)
        End Function
    End Class
   


End Namespace
