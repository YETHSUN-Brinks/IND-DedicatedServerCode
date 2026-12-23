Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Indent
        Inherits System.ComponentModel.Component

        Private _indentid As Integer

        Private _customerid As Integer
        Private _customername As String

        Private _billtocustomerid As Integer
        Private _billtocustomer As String

        Private _branchid As Integer
        Private _branchname As String

        Private _custatmnumber As String
        Private _indentDate As DateTime
        Private _replenishMentDate As DateTime
        Private _requestedamount As Decimal
        Private _Deno2000 As Integer
        Private _Deno1000 As Integer
        Private _Deno500 As Integer
        Private _Deno200 As Integer
        Private _Deno100 As Integer
        Private _Deno50 As Integer
        Private _Orderno As String
        Private _replenishmenttype As String
        'Private  1000        500         100         50          replenishmenttype        billtocustomer      customername   branchname 


        Private _query As String
        Private _orderby As String
        Private _where As String

        Public Property indentid() As Integer
            Get
                Return _indentid
            End Get
            Set(ByVal Value As Integer)
                _indentid = Value
            End Set
        End Property 'Indent

        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property 'customerid
        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
            End Set
        End Property 'customername

        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As Integer)
                _billtocustomerid = Value
            End Set
        End Property 'billtocustomerid
        Public Property billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal Value As String)
                _billtocustomer = Value
            End Set
        End Property 'billtocustomer

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'branchid
        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property 'branchname

        Public Property custatmnumber() As String
            Get
                Return _custatmnumber
            End Get
            Set(ByVal Value As String)
                _custatmnumber = Value
            End Set
        End Property 'custatmnumber

        Public Property replenishMentDate() As DateTime
            Get
                Return _replenishMentDate
            End Get
            Set(ByVal Value As DateTime)
                _replenishMentDate = Value
            End Set
        End Property 'replenishMentDate

        Public Property indentDate() As DateTime
            Get
                Return _indentDate
            End Get
            Set(ByVal Value As DateTime)
                _indentDate = Value
            End Set
        End Property 'indentDate

        Public Property requestedamount() As Decimal
            Get
                Return _requestedamount
            End Get
            Set(ByVal Value As Decimal)
                _requestedamount = Value
            End Set
        End Property 'Query
        Public Property Deno2000() As Integer
            Get
                Return _Deno2000
            End Get
            Set(ByVal Value As Integer)
                _Deno2000 = Value
            End Set
        End Property 'Deno2000

        Public Property Deno1000() As Integer
            Get
                Return _Deno1000
            End Get
            Set(ByVal Value As Integer)
                _Deno1000 = Value
            End Set
        End Property 'Deno1000
        Public Property Deno500() As Integer
            Get
                Return _Deno500
            End Get
            Set(ByVal Value As Integer)
                _Deno500 = Value
            End Set
        End Property 'Deno500
        Public Property Deno200() As Integer
            Get
                Return _Deno200
            End Get
            Set(ByVal Value As Integer)
                _Deno200 = Value
            End Set
        End Property 'Deno200
        Public Property Deno100() As Integer
            Get
                Return _Deno100
            End Get
            Set(ByVal Value As Integer)
                _Deno100 = Value
            End Set
        End Property 'Deno100
        Public Property Deno50() As Integer
            Get
                Return _Deno50
            End Get
            Set(ByVal Value As Integer)
                _Deno50 = Value
            End Set
        End Property 'Deno50



        Public Property Orderno() As String
            Get
                Return _Orderno
            End Get
            Set(ByVal Value As String)
                _Orderno = Value
            End Set
        End Property 'Orderno

        Public Property replenishmenttype() As String
            Get
                Return _replenishmenttype
            End Get
            Set(ByVal Value As String)
                _replenishmenttype = Value
            End Set
        End Property 'replenishmenttype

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
        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()
            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub

        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.

            '   InitializeComponent()
            'Add any initialization after the InitializeComponent() call

        End Sub
        Public Sub New(ByVal indentids As Integer, ByVal customerids As Integer, ByVal customernames As String, ByVal billtocustomerids As Integer, ByVal billtocustomers As String, _
                        ByVal branchids As Integer, ByVal branchnames As String, ByVal custatmnumbers As String, ByVal indentDates As Date, ByVal replenishMentDates As Date, _
                        ByVal requestedamounts As Decimal, ByVal Deno2000s As Integer, ByVal Deno1000s As Integer, ByVal Deno500s As Integer, ByVal Deno200s As Integer, ByVal Deno100s As Integer, ByVal Deno50s As Integer, ByVal ordernos As String, _
                        ByVal replenishmenttypes As String)
            _indentid = indentids
            _customerid = customerids
            _customername = customernames
            _billtocustomerid = billtocustomerids
            _billtocustomer = billtocustomers
            _branchid = branchids
            _branchname = branchnames
            _indentDate = indentDates
            _custatmnumber = custatmnumbers
            _replenishMentDate = replenishMentDates
            _requestedamount = requestedamounts
            _Deno2000 = Deno2000s
            _Deno1000 = Deno1000s
            _Deno500 = Deno500s
            _Deno200 = Deno200s
            _Deno100 = Deno100s
            _Deno50 = Deno50s
            _Orderno = ordernos
            _replenishmenttype = replenishmenttypes

        End Sub
        Public Function GetIndentDetails() As DataSet

            'Dim query As String = " select b.branchname,a.billtocustomer,a.customername,d.custatmnumber,cast(d.requestedamount as int) as requestedamount,d.replenishmenttype,d.addedon_log,e.fname +' '+e.lname as added_by_log,d.remarks,case when d.remarks like 'ZERO AMOUNT INDENT CREATED WHILE ROUTE GENERATION' then 'SYSTEM' else 'USER' end uploadedby from T_IndentDetailsX_LogX d inner join T_Usermst  on d.addedby_log =T_Usermst.userid inner join T_Employee e on T_Usermst.empid =e.employeeid inner join v_atm a on d.atmid =a.atmid inner join V_Branch b on a.branchid =b.branchid where indentid=" & indentid & " order by addedon_log "
            Dim query As String = " select b.branchname,a.billtocustomer,a.customername,d.custatmnumber,cast(d.requestedamount as int) as requestedamount,d.replenishmenttype,d.addedon,e.fname +' '+e.lname as added_by,d.remarks,case when d.remarks like 'ZERO AMOUNT INDENT CREATED WHILE ROUTE GENERATION' then 'SYSTEM' else 'USER' end uploadedby from T_IndentDetailsX d inner join T_Usermst  on d.addedby =T_Usermst.userid inner join T_Employee e on T_Usermst.empid =e.employeeid inner join v_atm a on d.atmid =a.atmid inner join V_Branch b on a.branchid =b.branchid where indentid=" & indentid & " order by addedon "
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)

        End Function
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        'Public Function GetCitLocation(ByVal isPopulated As Boolean) As dat

        'End Function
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
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Private Function GetDataReaderSP(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, Query)
        End Function
        Public Function GetReviseIndentDetails() As DataSet

            'Dim query As String = " select b.branchname,a.billtocustomer,a.customername,d.custatmnumber,cast(d.requestedamount as int) as requestedamount,d.replenishmenttype,d.addedon_log,e.fname +' '+e.lname as added_by_log,d.remarks,case when d.remarks like 'ZERO AMOUNT INDENT CREATED WHILE ROUTE GENERATION' then 'SYSTEM' else 'USER' end uploadedby from T_IndentDetailsX_LogX d inner join T_Usermst  on d.addedby_log =T_Usermst.userid inner join T_Employee e on T_Usermst.empid =e.employeeid inner join v_atm a on d.atmid =a.atmid inner join V_Branch b on a.branchid =b.branchid where indentid=" & indentid & " order by addedon_log "
            Dim query As String = " select b.branchname,a.billtocustomer,a.customername,d.custatmnumber,cast(d.TotalfirstIndent as int) as TotalfirstIndent ,cast(d.firstDeno50 as int) as firstDeno50,cast(d.firstDeno100 as int)as firstDeno100,cast(d.firstDeno200 as int)as firstDeno200,cast(d.firstDeno500 as int) as firstDeno500,cast(d.firstDeno1000 as int) as firstDeno1000,cast(d.firstDeno2000 as int) as firstDeno2000,cast(d.TotalFinalIndent as int) as TotalFinalIndent,cast(d.FinalDeno50 as int) as FinalDeno50,cast(d.FinalDeno100 as int) as FinalDeno100,cast(d.FinalDeno200 as int) as FinalDeno200,cast(d.FinalDeno500 as int) as FinalDeno500 ,cast(d.FinalDeno1000 as int)as FinalDeno1000 ,cast(d.FinalDeno2000 as int) as FinalDeno2000,d.addedon,e.fname +' '+e.lname as addedby,'SYSTEM' uploadedby,d.replenishmenttype from t_Revisedindent_Excel d inner join T_Usermst  on d.addedby =T_Usermst.userid inner join T_Employee e on T_Usermst.empid =e.employeeid inner join v_atm a on d.atmid =a.atmid " +
                                    " inner join V_Branch b on a.branchid =b.branchid where Revindentid=" & indentid & " order by addedon "
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)

        End Function
        
        Public Function GetIndent() As IndentCollection
            Dim SqlQuery As String = "SP_AtmIndentDetailX"

            'CommandType.Parameters.Add("@WhereClause", SqlDbType.NVarChar)
            'CommandType.Parameters("@WhereClause").Value = Convert.ToString(WhereClause)
            'Dim rdr = cmd1.ExecuteReader()
            'Return FillAtmNW(GetDataReaderSP(SqlQuery), False)
        End Function

        'Private Function GetDataReaderSP(ByVal Query As String) As SqlDataReader
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, Query)
        'End Function
        Public Function Getbranch(ByVal isPopulated As Boolean) As BranchCollection
            OrderBy = " order by branchname"
            Dim SqlQuery As String = "select branchid,branchcode, branchname,address,countryid,countryname,zoneid,zonename,stateid,statename,cityid,cityname,pincode,timezoneid,timezone,telephone,faxno,emailid,remarks from V_branch " & WhereClause & OrderBy
            Return Fillbranch(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function GetBillCustomer(ByVal isPopulated As Boolean) As BiilToCustomerCollection
            OrderBy = " order by billtocustomer"
            Dim SqlQuery As String = "Select  billtocustomerid , billtocustomer ,branchid from v_AtmBillTOCustomer" & WhereClause & OrderBy
            Return FillBillCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function
       


        Public Function GetBranchCustomer(ByVal isPopulated As Boolean) As BranchCustomerCollection
            OrderBy = " order by Customername"
            Dim SqlQuery As String = "Select distinct customerid ,Customername from V_AtmCustomer_RPT " & WhereClause & OrderBy
            Return FillBranchCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch
        Public Function BindRoute() As DataSet
            OrderBy = " order by routeno"
            Dim strBranch As String = "SELECT distinct T_Route.routeid,T_Route.routeno FROM T_DailyRun INNER JOIN T_Route ON T_DailyRun.routeid = T_Route.routeid  " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strBranch)
        End Function

        Public Function GetATMO(ByVal isPopulated As Boolean) As ATMOCollection
            OrderBy = " order by fname"
            Dim SqlQuery As String = "select employeeid,fname,employeecode  from V_ATMO_Indent" & WhereClause & OrderBy
            Return FillATMO(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetBillServiceCustomer(ByVal isPopulated As Boolean) As BranchCustomerCollection
            OrderBy = " order by Customername"
            Dim SqlQuery As String = "Select ServiceCustomerid customerid ,ServiceCustomer Customername from V_BillToCustomerDetail" & WhereClause & OrderBy
            Return FillBranchCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetMasterRun(ByVal FromDt As DateTime, ByVal ToDt As DateTime) As MasterRunCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunCollection
            Dim sqlParams(3) As SqlParameter

            sqlParams(0) = New SqlParameter("@WhereClause", WhereClause)
            sqlParams(1) = New SqlParameter("@FromDate", FromDt)
            sqlParams(2) = New SqlParameter("@ToDate", ToDt)

            Dim rdr As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_RPT_MR_IndentX", sqlParams)
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While rdr.Read
                    itmList.Add(New MasterRunCol(rdr("routeid"), rdr("routeno")))
                Loop
                fNextResult = rdr.NextResult
            Loop
            'Disposing or dereferincing all the object
            rdr.Close()
            rdr = Nothing
            sqlParams = Nothing
            Return itmList

        End Function 'GetMaster Run

        Public Function GetDailyRun(ByVal FromDt As DateTime, ByVal Branchid As Integer) As MasterRunCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunCollection
            Dim sqlParams(2) As SqlParameter

            sqlParams(0) = New SqlParameter("@date", FromDt)
            sqlParams(1) = New SqlParameter("@branchid", Branchid)

            Dim rdr As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetDailyRunRoute_RPT", sqlParams)
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While rdr.Read
                    itmList.Add(New MasterRunCol(rdr("routeid"), rdr("routeno")))
                Loop
                fNextResult = rdr.NextResult
            Loop
            'Disposing or dereferincing all the object
            rdr.Close()
            rdr = Nothing
            sqlParams = Nothing
            Return itmList

        End Function 'GetDaily Run
        Public Function GetBillToCustomer(ByVal Branchids As String) As DataSet
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunCollection
            Dim sqlParams(1) As SqlParameter


            sqlParams(0) = New SqlParameter("@branchid", Branchids)

            Dim rdr As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_GetAtmBilltocustomer", sqlParams)
            Dim fNextResult As Boolean = True

            'Disposing or dereferincing all the object

            'rdr = Nothing
            sqlParams = Nothing
            Return rdr

        End Function 'GetDaily Run

        Public Function GetCustomer(ByVal Branchids As String) As DataSet
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.MasterRunCollection
            Dim sqlParams(1) As SqlParameter


            sqlParams(0) = New SqlParameter("@branchid", Branchids)

            Dim rdr As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_GetAtmBilltocustomer", sqlParams)
            Dim fNextResult As Boolean = True

            'Disposing or dereferincing all the object

            'rdr = Nothing
            sqlParams = Nothing
            Return rdr

        End Function 'GetDaily Run


        Private Function Fillbranch(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            Dim fNextResult As Boolean = True
            'If Ispopulated Then itmList.Add(New Branch(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Branch(DataReader("branchid"), DataReader("branchcode"), DataReader("branchname"), DataReader("address"), DataReader("countryid"), DataReader("countryname"), DataReader("zoneid"), DataReader("zonename"), DataReader("stateid"), DataReader("statename"), DataReader("cityid"), DataReader("cityname"), DataReader("pincode"), DataReader("timezoneid"), DataReader("timezone"), DataReader("telephone"), DataReader("faxno"), DataReader("emailid"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranch
        Private Function FillBillCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
            'BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("billtocustomerid"), DataReader("billtocustomer")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBilltoCust
        Private Function FillBranchCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCustomerCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCustomerCollection
            Dim fNextResult As Boolean = True
            'If Ispopulated Then itmList.Add(New BranchCustomer(Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BranchCustomer(DataReader("customerid"), DataReader("Customername"), Nothing))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch

        Private Function FillATMO(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As ATMOCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.ATMOCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New ATMOfficer(0, "--Select--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New ATMOfficer(DataReader("employeeid"), DataReader("fname"), DataReader("employeecode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch



        Public Class MasterRunCol
            Private _routeid As String
            Private _routeno As String

            Public Property routeid() As String
                Get
                    Return _routeid
                End Get
                Set(ByVal Value As String)
                    _routeid = Value
                End Set
            End Property

            Public Property routeno() As String
                Get
                    Return _routeno
                End Get
                Set(ByVal Value As String)
                    _routeno = Value
                End Set
            End Property

            Sub New(ByVal RouteID As String, ByVal RouteNo As String)
                _routeid = RouteID
                _routeno = RouteNo
            End Sub
        End Class

        Public Class ATMOfficer
            Private _atmoid As String
            Private _atmoname As String
            Private _atmocode As String

            Public Property atmoid() As String
                Get
                    Return _atmoid
                End Get
                Set(ByVal Value As String)
                    _atmoid = Value
                End Set
            End Property

            Public Property atmoname() As String
                Get
                    Return _atmoname
                End Get
                Set(ByVal Value As String)
                    _atmoname = Value
                End Set
            End Property

            Public Property atmocode() As String
                Get
                    Return _atmocode
                End Get
                Set(ByVal Value As String)
                    _atmocode = Value
                End Set
            End Property

            Sub New(ByVal atmo_ID As String, ByVal atmo_name As String, ByVal atmo_code As String)
                _atmoid = atmo_ID
                _atmoname = atmo_name
                _atmocode = atmo_code
            End Sub
        End Class

    End Class
   

End Namespace

