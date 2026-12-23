Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BAIPL.DataAccessLayer
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class CdpIncompelteStop
        Inherits System.ComponentModel.Component

        'Dim branchid As String
        'Dim customerid As Integer
        'Dim stopid As String
        ' Dim customstopid As String
        'Dim Stopname As String
        'Dim fdate As String
        Private _Branchids As String
        Private _fromdate As String
        Private stopids As String
        Private _customerstopid As String


        Private _cdpid As String
        Private _stopid As Integer
        Private _stopdesc As String
        Private _stopname As String
        Private _customerunid As String
        Private _branchname As String
        Private _customername As String
        Private _branchid As Integer
        Private _brinksstopid As String
        Private _customerid As Integer
        Private _accountno As String
        Private _hierarchycode As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _billtocustomerid As Integer
        Private _stopdate As Date
        Private _regionid As Integer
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
        Private _dsc010 As Integer
        Private _pcc010 As Integer
        Private _dsc05 As Integer
        Private _pcc05 As Integer
        Private _dsc01 As Integer
        Private _pcc01 As Integer
        Private _dsc020 As Integer
        Private _pcc020 As Integer
        Private _iscounted As Boolean
        Private _scratchcardno As String
        Private _pickupdate As String
        Private _depslipno As String
        Private _sealno As String
        Private _reasonid As Integer
        Private _isattended As Integer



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
        Public Sub New(ByVal stopid As Integer, ByVal branchid As Integer, ByVal branchname As String, ByVal stopname As String, ByVal stopdesc As String, ByVal customerunid As String, ByVal customername As String, ByVal brinksstopid As String, ByVal customerid As Integer, ByVal accountno As String, ByVal hierarchycode As String, ByVal billtocustomerid As Integer)
            _stopid = stopid
            _branchid = branchid
            _branchname = branchname
            _customername = customername
            _stopname = stopname
            _stopdesc = stopdesc
            _customerunid = customerunid
            _brinksstopid = brinksstopid
            _customerid = customerid
            _accountno = accountno
            _hierarchycode = hierarchycode
            _billtocustomerid = billtocustomerid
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

        Public Property Branchids As String
            Get
                Return _Branchids
            End Get
            Set(ByVal Value As String)
                _Branchids = Value
            End Set
        End Property
        Public Property InStopids As String
            Get
                Return stopids
            End Get
            Set(ByVal Value As String)
                stopids = Value
            End Set
        End Property

        Public Property Customerstopid As String
            Get
                Return _customerstopid
            End Get
            Set(ByVal Value As String)
                _customerstopid = Value
            End Set
        End Property

        Public Property Fromdate As String
            Get
                Return _fromdate
            End Get
            Set(ByVal Value As String)
                _fromdate = Value
            End Set
        End Property

      

      
        Public Property IsAttended() As Integer
            Get
                Return _isattended
            End Get
            Set(ByVal Value As Integer)
                _isattended = Value
            End Set
        End Property
        Public Property Reasonid() As Integer
            Get
                Return _reasonid
            End Get
            Set(ByVal Value As Integer)
                _reasonid = Value
            End Set
        End Property
        Public Property dsc01() As Integer
            Get
                Return _dsc01
            End Get
            Set(ByVal Value As Integer)
                _dsc01 = Value
            End Set
        End Property

        Public Property pcc01() As Integer
            Get
                Return _pcc01
            End Get
            Set(ByVal Value As Integer)
                _pcc01 = Value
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

        Public Property dsc020() As Integer
            Get
                Return _dsc020
            End Get
            Set(ByVal Value As Integer)
                _dsc020 = Value
            End Set
        End Property

        Public Property pcc020() As Integer
            Get
                Return _pcc020
            End Get
            Set(ByVal Value As Integer)
                _pcc020 = Value
            End Set
        End Property


        Public Property dsc010() As Integer
            Get
                Return _dsc010
            End Get
            Set(ByVal Value As Integer)
                _dsc010 = Value
            End Set
        End Property

        Public Property pcc010() As Integer
            Get
                Return _pcc010
            End Get
            Set(ByVal Value As Integer)
                _pcc010 = Value
            End Set
        End Property

        Public Property dsc05() As Integer
            Get
                Return _dsc05
            End Get
            Set(ByVal Value As Integer)
                _dsc05 = Value
            End Set
        End Property
        Public Property pcc05() As Integer
            Get
                Return _pcc05
            End Get
            Set(ByVal Value As Integer)
                _pcc05 = Value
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
        Public Property cdpid() As String
            Get
                Return _cdpid
            End Get
            Set(ByVal Value As String)
                _cdpid = Value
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

        Public Property accountno() As String
            Get
                Return _accountno
            End Get
            Set(ByVal Value As String)
                _accountno = Value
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
        Public Property brinksstopid() As String
            Get
                Return _brinksstopid
            End Get
            Set(ByVal Value As String)
                _brinksstopid = Value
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
        Public Property stopname() As String
            Get
                Return _stopname
            End Get
            Set(ByVal Value As String)
                _stopname = Value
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

        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
                _branchid = Value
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
        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'Remarks
        Public Property stopid() As Integer
            Get
                Return _stopid
            End Get
            Set(ByVal Value As Integer)
                _stopid = Value
            End Set
        End Property
        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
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

        Public Property stopdate() As Date
            Get
                Return _stopdate
            End Get
            Set(ByVal Value As Date)
                _stopdate = Value
            End Set
        End Property

        Public Property Regionid() As Integer
            Get
                Return _regionid
            End Get
            Set(ByVal Value As Integer)
                _regionid = Value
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

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function


        Public Function Getpenddingstops() As DataSet

            Dim ds As DataSet
            Dim sqlParams(7) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchids", Branchids)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@stopname", InStopids)
            sqlParams(3) = New SqlParameter("@stopdesc", stopname)
            sqlParams(4) = New SqlParameter("@customerrunid", Customerstopid)
            sqlParams(5) = New SqlParameter("@pickupdate", Fromdate)

            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetPendingStops", sqlParams)
            Return ds

        End Function



        Public Function GetIncompelteStop(ByVal isPopulated As Boolean) As CdpIncompleteStopCollection
            Dim SqlQuery As String = "Select stopid, branchid,customername,customerid,branchname, stopname,brinksstopid, stopdesc, customerunid,accountno,hierarchycode,billtocustomerid from V_StopCdp " & WhereClause & OrderBy
            Return FillStopIncomplete(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch

        Public Function GetICdpNotAttrendedStop(ByVal isPopulated As Boolean) As CdpIncompleteStopCollection
            Dim SqlQuery As String = "Select stopid, branchid,customername,customerid,branchname, stopname,brinksstopid, stopdesc, customerunid,accountno,hierarchycode,billtocustomerid from V_StopCdp " & WhereClause & OrderBy
            Return FillStopIncomplete(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Private Function FillStopIncomplete(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As CdpIncompleteStopCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CdpIncompleteStopCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New CdpIncompelteStop(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New CdpIncompelteStop(DataReader("stopid"), DataReader("branchid"), DataReader("branchname"), DataReader("stopname"), DataReader("stopdesc"), DataReader("customerunid"), DataReader("customername"), DataReader("brinksstopid"), DataReader("customerid"), DataReader("accountno"), DataReader("hierarchycode"), DataReader("billtocustomerid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch
        Public Function Save(ByVal IsDuplicate As Boolean) As Integer
            Dim sqlParams(41) As SqlParameter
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
            sqlParams(34) = New SqlParameter("@addedby", AddedBy)
            sqlParams(35) = New SqlParameter("@iscounted", IsCounted)
            sqlParams(36) = New SqlParameter("@scratchcardno", scratchcardno)
            'sqlParams(37) = New SqlParameter("@dsc010", dsc010)
            'sqlParams(38) = New SqlParameter("@pcc010", pcc010)
            'sqlParams(39) = New SqlParameter("@dsc05", dsc05)
            'sqlParams(40) = New SqlParameter("@pcc05", pcc05)
            'sqlParams(41) = New SqlParameter("@dsc01", dsc01)
            'sqlParams(42) = New SqlParameter("@pcc01", pcc01)
            'sqlParams(43) = New SqlParameter("@dsc020", dsc020)
            'sqlParams(44) = New SqlParameter("@pcc020", pcc020)
            'sqlParams(45) = New SqlParameter("@pcc020", pcc020)
            sqlParams(37) = New SqlParameter("@reasonid", Reasonid)
            sqlParams(38) = New SqlParameter("@isattended", IsAttended)
            sqlParams(39) = New SqlParameter("@remarks", Remarks)
            sqlParams(40) = New SqlParameter("@branchid", branchid)
            sqlParams(41) = New SqlParameter("@RetValue", SqlDbType.VarChar, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCdpNotAttendedStopEntry", sqlParams)
            RetValue = sqlParams(41).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 


        Public Function SaveConvertNotAttended() As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", cdpid)
            sqlParams(1) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(2) = New SqlParameter("@Reasonid", Reasonid)
            sqlParams(3) = New SqlParameter("@remarks", Remarks)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDPConvertToNotAttendedStop", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        'Public Function Save() As Integer

        '    Dim sqlParams(6) As SqlParameter
        '    Dim RetValue As Integer
        '    sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
        '    sqlParams(1) = New SqlParameter("@CUSTOMERID", customerid)
        '    sqlParams(2) = New SqlParameter("@REMARKS", Remarks)
        '    sqlParams(3) = New SqlParameter("@ADDEDBY", AddedBy)
        '    sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertBranchCustomer", sqlParams)
        '    RetValue = sqlParams(4).Value

        '    sqlParams = Nothing
        '    Return RetValue
        'End Function 'Save
        'Public Function Edit() As Integer

        '    Dim sqlParams(7) As SqlParameter
        '    Dim RetValue As Integer
        '    sqlParams(0) = New SqlParameter("@BRANCHCUSTOMERID", branchcustomerid)
        '    sqlParams(1) = New SqlParameter("@BRANCHID", branchid)
        '    sqlParams(2) = New SqlParameter("@BRANCHNAME", branchname)
        '    sqlParams(3) = New SqlParameter("@CUSTOMERID", customerid)
        '    sqlParams(4) = New SqlParameter("@customername", customername)
        '    sqlParams(5) = New SqlParameter("@remarks", Remarks)
        '    sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
        '    sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateBranchCustomer", sqlParams)
        '    RetValue = sqlParams(7).Value

        '    sqlParams = Nothing
        '    Return RetValue
        'End Function
        'Public Function Delete() As Integer

        '    Dim sqlparams(1) As SqlParameter
        '    Dim retvalue As Integer
        '    sqlparams(0) = New SqlParameter("@cdpid", cdpid)
        '    sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCdpStopEntry", sqlparams)
        '    retvalue = sqlparams(1).Value
        '    sqlparams = Nothing
        '    Return retvalue
        'End Function

        Public Function getdata() As DataSet
            Dim ds As New DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@WhereClause", WhereClause)
            sqlParams(1) = New SqlParameter("@pickupdate", stopdate)
            sqlParams(2) = New SqlParameter("@orderby", OrderBy)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetCdpnotAttendedStop", sqlParams)
            Return ds
        End Function
    End Class
End Namespace
