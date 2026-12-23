Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Branch
        Inherits System.ComponentModel.Component
        Private _branchid As Integer
        Private _ServicingBranchID As Integer 'shakti 22.08.2017
        Private _countrycode As String
        Private _statecode As String
        Private _branchcode As String
        Private _branchname As String
        Private _address As String
        Private _countryid As Integer
        Private _countryname As String
        Private _zoneid As Integer
        Private _zonename As String
        Private _stateid As Integer
        Private _statename As String
        Private _cityid As Integer
        Private _cityname As String
        Private _timezoneid As Integer
        Private _timezone As String
        Private _pincode As String
        Private _telephone As String
        Private _faxno As String
        Private _emailid As String

        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _agencyid As Integer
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

        Public Sub New(ByVal ServicingBranchID As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal address As String, ByVal countryid As Integer, ByVal countryname As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal stateid As Integer, ByVal statename As String, ByVal cityid As Integer, ByVal cityname As String, ByVal pincode As String, ByVal timezoneid As Integer, ByVal timezone As String, ByVal telephone As String, ByVal faxno As String, ByVal emailid As String)
            _branchcode = branchcode
            _ServicingBranchID = ServicingBranchID
            _branchname = branchname
            _address = address
            _countryid = countryid
            _countryname = countryname
            _zoneid = zoneid
            _zonename = zonename
            _stateid = stateid
            _statename = statename
            _cityid = cityid
            _cityname = cityname
            _timezoneid = timezoneid
            _timezone = timezone
            _pincode = pincode
            _telephone = telephone
            _faxno = faxno
            _emailid = emailid

        End Sub


        Public Sub New(ByVal branchid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal address As String, ByVal countryid As Integer, ByVal countryname As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal stateid As Integer, ByVal statename As String, ByVal cityid As Integer, ByVal cityname As String, ByVal pincode As String, ByVal timezoneid As Integer, ByVal timezone As String, ByVal telephone As String, ByVal faxno As String, ByVal emailid As String, ByVal remarks As String)
            _branchcode = branchcode
            _branchid = branchid
            _branchname = branchname
            _address = address
            _countryid = countryid
            _countryname = countryname
            _zoneid = zoneid
            _zonename = zonename
            _stateid = stateid
            _statename = statename
            _cityid = cityid
            _cityname = cityname
            _timezoneid = timezoneid
            _timezone = timezone
            _pincode = pincode
            _telephone = telephone
            _faxno = faxno
            _emailid = emailid
            _remarks = remarks
        End Sub
        Public Sub New(ByVal branchid As Integer, ByVal timezoneid As Integer, ByVal branchcode As String, ByVal branchname As String, ByVal cityid As Integer, ByVal remarks As String, ByVal cityname As String, ByVal address As String, ByVal pincode As String, ByVal telephone As String, ByVal faxno As String, ByVal emailid As String, ByVal stateid As Integer, ByVal statecode As String, ByVal statename As String, ByVal zoneid As Integer, ByVal zonename As String, ByVal countryid As Integer, ByVal countrycode As String, ByVal countryname As String, ByVal timezone As String)
            _branchcode = branchcode
            _branchid = branchid
            _countrycode = countrycode
            _statecode = statecode
            _branchname = branchname
            _address = address
            _countryid = countryid
            _countryname = countryname
            _zoneid = zoneid
            _zonename = zonename
            _stateid = stateid
            _statename = statename
            _cityid = cityid
            _cityname = cityname
            _timezoneid = timezoneid
            _timezone = timezone
            _pincode = pincode
            _telephone = telephone
            _faxno = faxno
            _emailid = emailid
            _remarks = remarks
        End Sub
        Public Sub New(ByVal branchid As Integer, ByVal branchname As String, ByVal timezoneid As Integer, ByVal agencyid As Integer)

            _branchid = branchid
            _branchname = branchname
            _timezoneid = timezoneid
            _agencyid = agencyid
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
        Public Property agencyid() As Integer
            Get
                Return _agencyid

            End Get
            Set(ByVal Value As Integer)
                _agencyid = Value
            End Set
        End Property
        Public Property countrycode() As Integer
            Get
                Return _countrycode

            End Get
            Set(ByVal Value As Integer)
                _countrycode = Value
            End Set
        End Property
        Public Property statecode() As Integer
            Get
                Return _statecode

            End Get
            Set(ByVal Value As Integer)
                _statecode = Value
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

        Public Property servicingbranchid() As Integer
            Get
                Return _ServicingBranchID

            End Get
            Set(ByVal Value As Integer)
                _ServicingBranchID = Value
            End Set
        End Property

        Public Property servicebranchid() As Integer
            Get

                Return _ServicingBranchID
            End Get
            Set(value As Integer)

                _ServicingBranchID = value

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
        Public Property timezoneid() As Integer
            Get
                Return _timezoneid
            End Get
            Set(ByVal Value As Integer)
                _timezoneid = Value
            End Set
        End Property 'Query
        Public Property timezone() As String
            Get
                Return _timezone
            End Get
            Set(ByVal Value As String)
                _timezone = Value
            End Set
        End Property 'Query

        Public Property telephone() As String
            Get
                Return _telephone
            End Get
            Set(ByVal Value As String)
                _telephone = Value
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
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function Getbranch() As BranchCollection
            'OrderBy = " order by branchname"
            Dim SqlQuery As String = "select branchid,branchcode, branchname,address,countryid,countryname,zoneid,zonename,stateid,statename,cityid,cityname,pincode,timezoneid,timezone,telephone,faxno,emailid,remarks from V_branch " & WhereClause & OrderBy
            Return Fillbranch(GetDataReader(SqlQuery), False)
        End Function
        Public Function Getbranch(ByVal isPopulated As Boolean) As BranchCollection
            OrderBy = " order by branchname"
            Dim SqlQuery As String = "select branchid,branchcode, branchname,address,countryid,countryname,zoneid,zonename,stateid,statename,cityid,cityname,pincode,timezoneid,timezone,telephone,faxno,emailid,remarks from V_branch " & WhereClause & OrderBy
            Return Fillbranch(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function Getservicestatebranch(ByVal isPopulated As Boolean) As BranchCollection
            OrderBy = " order by branchname"
            Dim SqlQuery As String = "select branchid as servicingbranchid ,branchcode, branchname,address,countryid,countryname,zoneid,zonename,stateid,statename,cityid,cityname,pincode,timezoneid,timezone,telephone,faxno,emailid from V_branch " & WhereClause & OrderBy
            Return Fillbranchservice(GetDataReader(SqlQuery), isPopulated)
        End Function
         Public Function Getzonenew() As SqlDataReader
            Dim SqlQuery As String = "select distinct [Region Name] from T_BranchPerformanceData " & WhereClause & OrderBy
            Return GetDataReadernew(SqlQuery)
        End Function
        Public Function Getbranchnew() As SqlDataReader
            Dim SqlQuery As String = "select distinct [BRANCH NAME] from T_BranchPerformanceData " & WhereClause & OrderBy
            Return GetDataReadernew(SqlQuery)
        End Function
        Private Function GetDataReadernew(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionStringdbr"), CommandType.Text, Query)
        End Function
        Public Function GetbranchForHolidays(ByVal isPopulated As Boolean) As BranchCollection
            OrderBy = " order by branchname"
            Dim SqlQuery As String = "select branchid,branchcode, branchname,address,countryid,countryname,zoneid,zonename,stateid,statename,cityid,cityname,pincode,timezoneid,timezone,telephone,faxno,emailid,remarks from V_branch " & OrderBy
            Return FillbranchForHolidays(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function GetbranchForDR() As SqlDataReader
            OrderBy = " order by branchname"
            Dim Query As String = "select branchid,branchname from V_GetBranchForDr " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function Getzone() As SqlDataReader
            Dim SqlQuery As String = "select distinct zoneid,zonename from V_zone " & WhereClause & OrderBy
            Return GetDataReader(SqlQuery)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function GetbranchAgency(ByVal isPopulated As Boolean) As BranchCollection
            Dim SqlQuery As String = "select distinct branchid,branchcode, branchname,address,countryid,countryname,zoneid,zonename,stateid,statename,cityid,cityname,pincode,timezoneid,timezone,telephone,faxno,emailid,remarks from V_BranchAgency " & WhereClause & OrderBy
            Return Fillbranch(GetDataReader(SqlQuery), isPopulated)
        End Function

 	Public Function Getzonebranchnew() As SqlDataReader
            Dim SqlQuery As String = "select distinct [BRANCH NAME] from T_BranchPerformanceData " & WhereClause & OrderBy
            Return GetDataReadernew(SqlQuery)
        End Function



        Public Function GetAgencybranch() As BranchCollection
            'OrderBy = " order by branchname"
            Dim SqlQuery As String = "select distinct branchid, timezoneid, branchcode, branchname,cityid, remarks, cityname, address, pincode, telephone, faxno, emailid, stateid, statecode, statename, zoneid, zonename, countryid, countrycode, countryname, timezone from V_Branch " & WhereClause & OrderBy
            Return FillAgency(GetDataReader(SqlQuery), False)
        End Function

        Public Function GetbranchDetail() As DataSet
            OrderBy = " Order by Brnachname"
            Dim SqlQuery As String = "select brnachid,Brnachname, onlysbiboiallowed, customerids, ISNULL(CashRetToVault,0) CashRetToVault from Tbl_BranchwiseImage " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
        End Function
        'Public Function GetAgency() As BranchCollection
        '    'OrderBy = " order by branchname"
        '    Dim SqlQuery As String = "select agencyid, agencyname, agencycode, agencytype, address, pincode, phoneno, isdeleted, addedby, addedon, modifiedby, modifiedon from T_Agency " & WhereClause & OrderBy
        '    Return FillAgencyCBL(GetDataReader(SqlQuery), False)
        'End Function
        'Private Function FillAgencyCBL(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New Branch(Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read
        '            itmList.Add(New Branch(DataReader("agencyid"), DataReader("agencyname"), DataReader("agencycode"), DataReader("agencytype"), DataReader("address"), DataReader("pincode"), DataReader("phoneno"), DataReader("isdeleted"), DataReader("addedby"), DataReader("addedon"), DataReader("modifiedby"), DataReader("modifiedon")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    'Disposing or dereferincing all the object
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function 'Fillagency
        Private Function FillbranchForHolidays(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Branch(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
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
        Private Function FillAgency(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Branch(Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Branch(DataReader("branchid"), DataReader("timezoneid"), DataReader("branchcode"), DataReader("branchname"), DataReader("cityid"), DataReader("remarks"), DataReader("cityname"), DataReader("address"), DataReader("pincode"), DataReader("telephone"), DataReader("faxno"), DataReader("emailid"), DataReader("stateid"), DataReader("statecode"), DataReader("statename"), DataReader("zoneid"), DataReader("zonename"), DataReader("countryid"), DataReader("countrycode"), DataReader("countryname"), DataReader("timezone")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillagency
        Private Function Fillbranch(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Branch(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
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

        Private Function Fillbranchservice(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BranchCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Branch(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Branch(DataReader("ServicingBranchID"), DataReader("branchcode"), DataReader("branchname"), DataReader("address"), DataReader("countryid"), DataReader("countryname"), DataReader("zoneid"), DataReader("zonename"), DataReader("stateid"), DataReader("statename"), DataReader("cityid"), DataReader("cityname"), DataReader("pincode"), DataReader("timezoneid"), DataReader("timezone"), DataReader("telephone"), DataReader("faxno"), DataReader("emailid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranch


        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchcode", branchcode)
            sqlParams(1) = New SqlParameter("@branchname", branchname)
            sqlParams(2) = New SqlParameter("@address", address)
            sqlParams(3) = New SqlParameter("@cityid", cityid)
            sqlParams(4) = New SqlParameter("@timezoneid", timezoneid)
            sqlParams(5) = New SqlParameter("@pincode", pincode)
            sqlParams(6) = New SqlParameter("@telephone", telephone)
            sqlParams(7) = New SqlParameter("@faxno", faxno)
            sqlParams(8) = New SqlParameter("@emailid", emailid)
            sqlParams(9) = New SqlParameter("@remarks", remarks)
            sqlParams(10) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_Insertbranch", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@branchcode", branchcode)
            sqlParams(2) = New SqlParameter("@branchname", branchname)
            sqlParams(3) = New SqlParameter("@address", address)
            sqlParams(4) = New SqlParameter("@cityid", cityid)
            sqlParams(5) = New SqlParameter("@timezoneid", timezoneid)
            sqlParams(6) = New SqlParameter("@pincode", pincode)
            sqlParams(7) = New SqlParameter("@telephone", telephone)
            sqlParams(8) = New SqlParameter("@faxno", faxno)
            sqlParams(9) = New SqlParameter("@emailid", emailid)
            sqlParams(10) = New SqlParameter("@remarks", remarks)
            sqlParams(11) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(12) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_Updatebranch", sqlParams)
            RetValue = sqlParams(12).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BAMDB..SP_Deletebranch", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        ' SHAKTI 15032017 
        Public Function GetRunType(ByVal isPopulated As Boolean) As DataSet
            OrderBy = " order by runtypeid"
            Dim SqlQuery As String = "SELECT remarks,runtype,runtypeid FROM T_RunType " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
        End Function

    End Class
End Namespace