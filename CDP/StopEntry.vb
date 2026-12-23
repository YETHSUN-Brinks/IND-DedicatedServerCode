Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class StopEntry
        Inherits System.ComponentModel.Component
        Private _cdpid As String
        Private _stopid As String
        Private _stopdesc As String
        Private _stopname As String
        Private _customerunid As String
        Private _branchname As String
        Private _customername As String
        Private _pickupdate As String
        Private _depslipno As String
        Private _sealno As String
        Private _scratchcardno As String
        Private _dsn1000 As Integer
        Private _pcn1000 As Integer
        Private _dsn500 As Integer
        Private _pcn500 As Integer
        Private _dsn100 As Integer
        Private _pcn100 As Integer
        Private _dsn50 As Integer
        Private _pcn50 As Integer
        Private _dsn20 As Integer
        Private _pcn20 As Integer
        Private _dsn10 As Integer
        Private _pcn10 As Integer
        Private _dsn5 As Integer
        Private _pcn5 As Integer
        Private _dsn2 As Integer
        Private _pcn2 As Integer
        Private _dsn1 As Integer
        Private _pcn1 As Integer
        Private _dsc5 As Integer
        Private _pcc5 As Integer
        Private _dsc2 As Integer
        Private _pcc2 As Integer
        Private _dsc1 As Integer
        Private _pcc1 As Integer
        Private _dsc50 As Integer
        Private _pcc50 As Integer
        Private _dsc25 As Integer
        Private _pcc25 As Integer
        Private _iscoinentry As Boolean
        Private _isdayendcompleted As Boolean
        Private _TotalAmtDS As String
        Private _TotalAmtPC As String
        Private _customerid As Integer
        Private _branchid As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _iscounted As Boolean
        Private _billtocustomerid As Integer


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
        Public Sub New(ByVal cdpid As String, ByVal stopid As String, ByVal stopdesc As String, ByVal stopname As String, ByVal customerunid As String, ByVal branchname As String, ByVal customername As String, ByVal pickupdate As String, ByVal depslipno As String, ByVal sealno As String, ByVal dsn1000 As Integer, ByVal pcn1000 As Integer, ByVal dsn500 As Integer, ByVal pcn500 As Integer, ByVal dsn100 As Integer, ByVal pcn100 As Integer, ByVal dsn50 As Integer, ByVal pcn50 As Integer, ByVal dsn20 As Integer, ByVal pcn20 As Integer, ByVal dsn10 As Integer, ByVal pcn10 As Integer, ByVal dsn5 As Integer, ByVal pcn5 As Integer, ByVal dsn2 As Integer, ByVal pcn2 As Integer, ByVal dsn1 As Integer, ByVal pcn1 As Integer, ByVal dsc5 As Integer, ByVal pcc5 As Integer, ByVal dsc2 As Integer, ByVal pcc2 As Integer, ByVal dsc1 As Integer, ByVal pcc1 As Integer, ByVal dsc50 As Integer, ByVal pcc50 As Integer, ByVal dsc25 As Integer, ByVal pcc25 As Integer, ByVal iscoinentry As Integer, ByVal customerid As Integer, ByVal branchid As Integer, ByVal iscounted As Boolean, ByVal billtocustomerid As Integer, ByVal scratchcardno As String)
            _cdpid = cdpid
            _stopid = stopid
            _stopdesc = stopdesc
            _stopname = stopname
            _customerunid = customerunid
            _branchname = branchname
            _customername = customername
            _pickupdate = pickupdate
            _depslipno = depslipno
            _sealno = sealno
            _dsn1000 = dsn1000
            _pcn1000 = pcn1000
            _dsn500 = dsn500
            _pcn500 = pcn500
            _dsn100 = dsn100
            _pcn100 = pcn100
            _dsn50 = dsn50
            _pcn50 = pcn50
            _dsn20 = dsn20
            _pcn20 = pcn20
            _dsn10 = dsn10
            _pcn10 = pcn10
            _dsn5 = dsn5
            _pcn5 = pcn5
            _dsn2 = dsn2
            _pcn2 = pcn2
            _dsn1 = dsn1
            _pcn1 = pcn1
            _dsc5 = dsc5
            _pcc5 = pcc5
            _dsc2 = dsc2
            _pcc2 = pcc2
            _dsc1 = dsc1
            _pcc1 = pcc1
            _dsc50 = dsc50
            _pcc50 = pcc50
            _dsc25 = dsc25
            _pcc25 = pcc25
            _iscoinentry = iscoinentry
            _customerid = customerid
            _branchid = branchid
            _iscounted = iscounted
            _billtocustomerid = billtocustomerid
            _scratchcardno = scratchcardno
        End Sub
        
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
        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property

        Public Property IsCounted() As Boolean
            Get
                Return _iscounted
            End Get
            Set(ByVal Value As Boolean)
                _iscounted = Value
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

        Public Property stopid() As Integer
            Get
                Return _stopid
            End Get
            Set(ByVal Value As Integer)
                _stopid = Value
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

        Public Property stopname() As String
            Get
                Return _stopname
            End Get
            Set(ByVal Value As String)
                _stopname = Value
            End Set
        End Property

        Public Property customerunid() As Integer
            Get
                Return _customerunid
            End Get
            Set(ByVal Value As Integer)
                _customerunid = Value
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

        Public Property pickupdate() As String
            Get
                Return _pickupdate
            End Get
            Set(ByVal Value As String)
                _pickupdate = Value
            End Set
        End Property

        Public Property depslipno() As String
            Get
                Return _depslipno
            End Get
            Set(ByVal Value As String)
                _depslipno = Value
            End Set
        End Property

        Public Property sealno() As String
            Get
                Return _sealno
            End Get
            Set(ByVal Value As String)
                _sealno = Value
            End Set
        End Property
        Public Property scratchcardno() As String
            Get
                Return _scratchcardno
            End Get
            Set(ByVal Value As String)
                _scratchcardno = Value
            End Set
        End Property
        Public Property dsn1000() As Integer
            Get
                Return _dsn1000
            End Get
            Set(ByVal Value As Integer)
                _dsn1000 = Value
            End Set
        End Property

        Public Property pcn1000() As Integer
            Get
                Return _pcn1000
            End Get
            Set(ByVal Value As Integer)
                _pcn1000 = Value
            End Set
        End Property

        Public Property dsn500() As Integer
            Get
                Return _dsn500
            End Get
            Set(ByVal Value As Integer)
                _dsn500 = Value
            End Set
        End Property

        Public Property pcn500() As Integer
            Get
                Return _pcn500
            End Get
            Set(ByVal Value As Integer)
                _pcn500 = Value
            End Set
        End Property

        Public Property dsn100() As Integer
            Get
                Return _dsn100
            End Get
            Set(ByVal Value As Integer)
                _dsn100 = Value
            End Set
        End Property

        Public Property pcn100() As Integer
            Get
                Return _pcn100
            End Get
            Set(ByVal Value As Integer)
                _pcn100 = Value
            End Set
        End Property

        Public Property dsn50() As Integer
            Get
                Return _dsn50
            End Get
            Set(ByVal Value As Integer)
                _dsn50 = Value
            End Set
        End Property

        Public Property pcn50() As Integer
            Get
                Return _pcn50
            End Get
            Set(ByVal Value As Integer)
                _pcn50 = Value
            End Set
        End Property

        Public Property dsn20() As Integer
            Get
                Return _dsn20
            End Get
            Set(ByVal Value As Integer)
                _dsn20 = Value
            End Set
        End Property

        Public Property pcn20() As Integer
            Get
                Return _pcn20
            End Get
            Set(ByVal Value As Integer)
                _pcn20 = Value
            End Set
        End Property

        Public Property dsn10() As Integer
            Get
                Return _dsn10
            End Get
            Set(ByVal Value As Integer)
                _dsn10 = Value
            End Set
        End Property

        Public Property pcn10() As Integer
            Get
                Return _pcn10
            End Get
            Set(ByVal Value As Integer)
                _pcn10 = Value
            End Set
        End Property

        Public Property dsn5() As Integer
            Get
                Return _dsn5
            End Get
            Set(ByVal Value As Integer)
                _dsn5 = Value
            End Set
        End Property

        Public Property pcn5() As Integer
            Get
                Return _pcn5
            End Get
            Set(ByVal Value As Integer)
                _pcn5 = Value
            End Set
        End Property

        Public Property dsn2() As Integer
            Get
                Return _dsn2
            End Get
            Set(ByVal Value As Integer)
                _dsn2 = Value
            End Set
        End Property

        Public Property pcn2() As Integer
            Get
                Return _pcn2
            End Get
            Set(ByVal Value As Integer)
                _pcn2 = Value
            End Set
        End Property

        Public Property dsn1() As Integer
            Get
                Return _dsn1
            End Get
            Set(ByVal Value As Integer)
                _dsn1 = Value
            End Set
        End Property

        Public Property pcn1() As Integer
            Get
                Return _pcn1
            End Get
            Set(ByVal Value As Integer)
                _pcn1 = Value
            End Set
        End Property

        Public Property dsc5() As Integer
            Get
                Return _dsc5
            End Get
            Set(ByVal Value As Integer)
                _dsc5 = Value
            End Set
        End Property

        Public Property pcc5() As Integer
            Get
                Return _pcc5
            End Get
            Set(ByVal Value As Integer)
                _pcc5 = Value
            End Set
        End Property

        Public Property dsc2() As Integer
            Get
                Return _dsc2
            End Get
            Set(ByVal Value As Integer)
                _dsc2 = Value
            End Set
        End Property

        Public Property pcc2() As Integer
            Get
                Return _pcc2
            End Get
            Set(ByVal Value As Integer)
                _pcc2 = Value
            End Set
        End Property

        Public Property dsc1() As Integer
            Get
                Return _dsc1
            End Get
            Set(ByVal Value As Integer)
                _dsc1 = Value
            End Set
        End Property

        Public Property pcc1() As Integer
            Get
                Return _pcc1
            End Get
            Set(ByVal Value As Integer)
                _pcc1 = Value
            End Set
        End Property

        Public Property dsc50() As Integer
            Get
                Return _dsc50
            End Get
            Set(ByVal Value As Integer)
                _dsc50 = Value
            End Set
        End Property

        Public Property pcc50() As Integer
            Get
                Return _pcc50
            End Get
            Set(ByVal Value As Integer)
                _pcc50 = Value
            End Set
        End Property

        Public Property dsc25() As Integer
            Get
                Return _dsc25
            End Get
            Set(ByVal Value As Integer)
                _dsc25 = Value
            End Set
        End Property

        Public Property pcc25() As Integer
            Get
                Return _pcc25
            End Get
            Set(ByVal Value As Integer)
                _pcc25 = Value
            End Set
        End Property

        Public Property iscoinentry() As Boolean
            Get
                Return _iscoinentry
            End Get
            Set(ByVal Value As Boolean)
                _iscoinentry = Value
            End Set
        End Property

        Public Property isdayendcompleted() As Boolean
            Get
                Return _isdayendcompleted
            End Get
            Set(ByVal Value As Boolean)
                _isdayendcompleted = Value
            End Set
        End Property

        Public Property TotalAmtDS() As String
            Get
                Return _TotalAmtDS
            End Get
            Set(ByVal Value As String)
                _TotalAmtDS = Value
            End Set
        End Property

        Public Property TotalAmtPC() As String
            Get
                Return _TotalAmtPC
            End Get
            Set(ByVal Value As String)
                _TotalAmtPC = Value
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

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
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
        Public Function GetCDPStop(ByVal isPopulated As Boolean) As CDPStopColloection
            Dim SqlQuery As String = "Select cdpid,stopid,stopdesc,stopname,customerunid,branchname,customername,pickupdate,depslipno,sealno,dsn1000,pcn1000,dsn500,pcn500,dsn100,pcn100,dsn50,pcn50,dsn20,pcn20,dsn10,pcn10,dsn5,pcn5,dsn2,pcn2,dsn1,pcn1,dsc5,pcc5,dsc2,pcc2,dsc1,pcc1,dsc50,pcc50,dsc25,pcc25,iscoinentry,customerid,branchid,iscounted,billtocustomerid,scratchcardno from V_CDPStopNew " & WhereClause & OrderBy
            Return FillCDPStop(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function FillCDPStop(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As CDPStopColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CDPStopColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New StopEntry(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, False, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New StopEntry(DataReader("cdpid"), DataReader("stopid"), DataReader("stopdesc"), DataReader("stopname"), DataReader("customerunid"), DataReader("branchname"), DataReader("customername"), DataReader("pickupdate"), DataReader("depslipno"), DataReader("sealno"), DataReader("dsn1000"), DataReader("pcn1000"), DataReader("dsn500"), DataReader("pcn500"), DataReader("dsn100"), DataReader("pcn100"), DataReader("dsn50"), DataReader("pcn50"), DataReader("dsn20"), DataReader("pcn20"), DataReader("dsn10"), DataReader("pcn10"), DataReader("dsn5"), DataReader("pcn5"), DataReader("dsn2"), DataReader("pcn2"), DataReader("dsn1"), DataReader("pcn1"), DataReader("dsc5"), DataReader("pcc5"), DataReader("dsc2"), DataReader("pcc2"), DataReader("dsc1"), DataReader("pcc1"), DataReader("dsc50"), DataReader("pcc50"), DataReader("dsc25"), DataReader("pcc25"), DataReader("iscoinentry"), DataReader("customerid"), DataReader("branchid"), DataReader("iscounted"), DataReader("billtocustomerid"), DataReader("scratchcardno")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Save(ByVal IsDuplicate As Boolean) As Integer
            Dim sqlParams(37) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@STOPID", stopid)
            sqlParams(1) = New SqlParameter("@PICKUPDATE", pickupdate)
            sqlParams(2) = New SqlParameter("@DEPSLIPNO", depslipno)
            sqlParams(3) = New SqlParameter("@SEALNO", sealno)
            sqlParams(4) = New SqlParameter("@DSN1000", dsn1000)
            sqlParams(5) = New SqlParameter("@PCN1000", pcn1000)
            sqlParams(6) = New SqlParameter("@DSN500", dsn500)
            sqlParams(7) = New SqlParameter("@PCN500", pcn500)
            sqlParams(8) = New SqlParameter("@DSN100", dsn100)
            sqlParams(9) = New SqlParameter("@PCN100", pcn100)
            sqlParams(10) = New SqlParameter("@DSN50", dsn50)
            sqlParams(11) = New SqlParameter("@PCN50", pcn50)
            sqlParams(12) = New SqlParameter("@DSN20", dsn20)
            sqlParams(13) = New SqlParameter("@PCN20", pcn20)
            sqlParams(14) = New SqlParameter("@DSN10", dsn10)
            sqlParams(15) = New SqlParameter("@PCN10", pcn10)
            sqlParams(16) = New SqlParameter("@DSN5", dsn5)
            sqlParams(17) = New SqlParameter("@PCN5", pcn5)
            sqlParams(18) = New SqlParameter("@DSN2", dsn2)
            sqlParams(19) = New SqlParameter("@PCN2", pcn2)
            sqlParams(20) = New SqlParameter("@DSN1", dsn1)
            sqlParams(21) = New SqlParameter("@PCN1", pcn1)
            sqlParams(22) = New SqlParameter("@DSC5", dsc5)
            sqlParams(23) = New SqlParameter("@PCC5", pcc5)
            sqlParams(24) = New SqlParameter("@DSC2", dsc2)
            sqlParams(25) = New SqlParameter("@PCC2", pcc2)
            sqlParams(26) = New SqlParameter("@DSC1", dsc1)
            sqlParams(27) = New SqlParameter("@PCC1", pcc1)
            sqlParams(28) = New SqlParameter("@DSC50", dsc50)
            sqlParams(29) = New SqlParameter("@PCC50", pcc50)
            sqlParams(30) = New SqlParameter("@DSC25", dsc25)
            sqlParams(31) = New SqlParameter("@PCC25", pcc25)
            sqlParams(32) = New SqlParameter("@ISCOINENTRY", iscoinentry)
            sqlParams(33) = New SqlParameter("@checkduplicate", IsDuplicate)
            'sqlParams(34) = New SqlParameter("@completestopcount", SqlDbType.Int)
            'sqlParams(34).Direction = ParameterDirection.Output
            'sqlParams(34).Size = 4
            'sqlParams(35) = New SqlParameter("@incompletestopcount", SqlDbType.Int)
            'sqlParams(35).Direction = ParameterDirection.Output
            'sqlParams(35).Size = 4
            sqlParams(34) = New SqlParameter("@addedby", AddedBy)
            sqlParams(35) = New SqlParameter("@iscounted", IsCounted)
            sqlParams(36) = New SqlParameter("@scratchcardno", scratchcardno)
            sqlParams(37) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCdpStopEntry", sqlParams)
            RetValue = sqlParams(37).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function Update(ByVal IsDuplicate As Boolean) As Integer
            Dim sqlParams(38) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@CDPID", cdpid)
            sqlParams(1) = New SqlParameter("@STOPID", stopid)
            sqlParams(2) = New SqlParameter("@PICKUPDATE", pickupdate)
            sqlParams(3) = New SqlParameter("@DEPSLIPNO", depslipno)
            sqlParams(4) = New SqlParameter("@SEALNO", sealno)
            sqlParams(5) = New SqlParameter("@DSN1000", dsn1000)
            sqlParams(6) = New SqlParameter("@PCN1000", pcn1000)
            sqlParams(7) = New SqlParameter("@DSN500", dsn500)
            sqlParams(8) = New SqlParameter("@PCN500", pcn500)
            sqlParams(9) = New SqlParameter("@DSN100", dsn100)
            sqlParams(10) = New SqlParameter("@PCN100", pcn100)
            sqlParams(11) = New SqlParameter("@DSN50", dsn50)
            sqlParams(12) = New SqlParameter("@PCN50", pcn50)
            sqlParams(13) = New SqlParameter("@DSN20", dsn20)
            sqlParams(14) = New SqlParameter("@PCN20", pcn20)
            sqlParams(15) = New SqlParameter("@DSN10", dsn10)
            sqlParams(16) = New SqlParameter("@PCN10", pcn10)
            sqlParams(17) = New SqlParameter("@DSN5", dsn5)
            sqlParams(18) = New SqlParameter("@PCN5", pcn5)
            sqlParams(19) = New SqlParameter("@DSN2", dsn2)
            sqlParams(20) = New SqlParameter("@PCN2", pcn2)
            sqlParams(21) = New SqlParameter("@DSN1", dsn1)
            sqlParams(22) = New SqlParameter("@PCN1", pcn1)
            sqlParams(23) = New SqlParameter("@DSC5", dsc5)
            sqlParams(24) = New SqlParameter("@PCC5", pcc5)
            sqlParams(25) = New SqlParameter("@DSC2", dsc2)
            sqlParams(26) = New SqlParameter("@PCC2", pcc2)
            sqlParams(27) = New SqlParameter("@DSC1", dsc1)
            sqlParams(28) = New SqlParameter("@PCC1", pcc1)
            sqlParams(29) = New SqlParameter("@DSC50", dsc50)
            sqlParams(30) = New SqlParameter("@PCC50", pcc50)
            sqlParams(31) = New SqlParameter("@DSC25", dsc25)
            sqlParams(32) = New SqlParameter("@PCC25", pcc25)
            sqlParams(33) = New SqlParameter("@ISCOINENTRY", iscoinentry)
            sqlParams(34) = New SqlParameter("@checkduplicate", IsDuplicate)
            sqlParams(35) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(36) = New SqlParameter("@iscounted", IsCounted)
            sqlParams(37) = New SqlParameter("@scratchcardno", scratchcardno)
            sqlParams(38) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateCdpStopEntry", sqlParams)
            RetValue = sqlParams(38).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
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
    End Class
End Namespace