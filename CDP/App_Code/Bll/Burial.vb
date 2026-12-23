Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Globalization

Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Burial
        Inherits System.ComponentModel.Component
        Private _bankname As String
        Private _accountnumber As String
        Private _remarks As String
        Private _userid As String
        Private _burialaccountid As Integer
        Private _bankstatementid As Integer
        Private _billtocustomer As String
        Private _depositedate As String
        Private _amount As Decimal

        Private _transactiondate As String
        Private _flag As String

        Private _pickupamount As Decimal
        Private _depositeamoont As Decimal
        Private _Depositdiscrepancyamount As Decimal
        Private _bankstatementamount As Decimal
        Private _isapproved As Integer
        Private _burialdayendid As Integer
        Private _billtocustomername As String

        Private _orderby As String
        Private _orderbyBranch As String
        Private _sorton As String
        Private _branchid As String
        Private _stopid As String
        Private _customerid As String
        Private _where As String

        Private _pickupdiscramount As Decimal
        Private _totaldiscramount As Decimal
        Private _phypickupamount As Decimal
        Private _consolidatedDiscrepancy As Decimal
        Private _phypickupamountentered As Decimal
        Private _actualdepositamount As Decimal
        Private _pendingdiscamount As Decimal
        Private _depositdiscrenteredamt As Decimal
        Private _burialbankid As Integer
        Private _accountname As String
        Private _brinksbranchid As Integer
        Private _burialbranchid As Integer
        Private _bankamount As Double
        Private _burialbankstatementid As Integer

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

#Region "Property"

        Public Property BurialbankstatementId() As Integer
            Get
                Return _burialbankstatementid
            End Get
            Set(ByVal Value As Integer)
                _burialbankstatementid = Value
            End Set
        End Property

        Public Property Bankamount() As Double
            Get
                Return _bankamount
            End Get
            Set(ByVal Value As Double)
                _bankamount = Value
            End Set
        End Property

        Public Property Billtocustomername() As String
            Get
                Return _billtocustomername
            End Get
            Set(ByVal Value As String)
                _billtocustomername = Value
            End Set
        End Property

        Public Property Brinksbranchid() As Integer
            Get
                Return _brinksbranchid
            End Get
            Set(ByVal Value As Integer)
                _brinksbranchid = Value
            End Set
        End Property

        Public Property Burialbranchid() As Integer
            Get
                Return _burialbranchid
            End Get
            Set(ByVal Value As Integer)
                _burialbranchid = Value
            End Set
        End Property

        Public Property Burialdayend() As Integer
            Get
                Return _burialdayendid
            End Get
            Set(ByVal Value As Integer)
                _burialdayendid = Value
            End Set
        End Property

        Public Property StopID() As String
            Get
                Return _stopid
            End Get
            Set(ByVal Value As String)
                _stopid = Value
            End Set
        End Property


        Public Property CustomerId() As String
            Get
                Return _customerid
            End Get
            Set(ByVal Value As String)
                _customerid = Value
            End Set
        End Property

        Public Property BranchId() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
                _branchid = Value
            End Set
        End Property
        Public Property PhyPickupdiscramountentered() As Decimal
            Get
                Return _phypickupamountentered
            End Get
            Set(ByVal Value As Decimal)
                _phypickupamountentered = Value
            End Set
        End Property

        Public Property Depositdiscrenteredamt() As Decimal
            Get
                Return _depositdiscrenteredamt
            End Get
            Set(ByVal Value As Decimal)
                _depositdiscrenteredamt = Value
            End Set
        End Property
        Public Property Actualdepositamount() As Decimal
            Get
                Return _actualdepositamount
            End Get
            Set(ByVal Value As Decimal)
                _actualdepositamount = Value
            End Set
        End Property
        Public Property Pendingdiscramount() As Decimal
            Get
                Return _pendingdiscamount
            End Get
            Set(ByVal Value As Decimal)
                _pendingdiscamount = Value
            End Set
        End Property

        Public Property Pickupdiscramount() As Decimal
            Get
                Return _pickupdiscramount
            End Get
            Set(ByVal Value As Decimal)
                _pickupdiscramount = Value
            End Set
        End Property

        Public Property Totaldiscramount() As Decimal
            Get
                Return _totaldiscramount
            End Get
            Set(ByVal Value As Decimal)
                _totaldiscramount = Value
            End Set
        End Property

        Public Property PhyPickamount() As Decimal
            Get
                Return _phypickupamount
            End Get
            Set(ByVal Value As Decimal)
                _phypickupamount = Value
            End Set
        End Property

        Public Property Pickupamount() As Decimal
            Get
                Return _pickupamount
            End Get
            Set(ByVal Value As Decimal)
                _pickupamount = Value
            End Set
        End Property

        Public Property Depositeamount() As Decimal
            Get
                Return _depositeamoont
            End Get
            Set(ByVal Value As Decimal)
                _depositeamoont = Value
            End Set
        End Property

        Public Property DepositDiscrepancyamount() As Decimal
            Get
                Return _Depositdiscrepancyamount
            End Get
            Set(ByVal Value As Decimal)
                _Depositdiscrepancyamount = Value
            End Set
        End Property

        Public Property ConsolidatedDiscr() As Decimal
            Get
                Return _consolidatedDiscrepancy
            End Get
            Set(ByVal Value As Decimal)
                _consolidatedDiscrepancy = Value
            End Set
        End Property

        Public Property Bankstatementamount() As Decimal
            Get
                Return _bankstatementamount
            End Get
            Set(ByVal Value As Decimal)
                _bankstatementamount = Value
            End Set
        End Property

        Public Property Isapproved() As Integer
            Get
                Return _isapproved
            End Get
            Set(ByVal Value As Integer)
                _isapproved = Value
            End Set
        End Property


        Public Property TransactionDate() As String
            Get
                Return _transactiondate
            End Get
            Set(ByVal Value As String)
                _transactiondate = Value
            End Set
        End Property

        Public Property Flag() As String
            Get
                Return _flag
            End Get
            Set(ByVal Value As String)
                _flag = Value
            End Set
        End Property

        Public Property BankName() As String
            Get
                Return _bankname
            End Get
            Set(ByVal Value As String)
                _bankname = Value
            End Set
        End Property

        Public Property AccountNumber() As String
            Get
                Return _accountnumber
            End Get
            Set(ByVal Value As String)
                _accountnumber = Value
            End Set
        End Property

        Public Property Remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property

        Public Property Userid() As String
            Get
                Return _userid
            End Get
            Set(ByVal Value As String)
                _userid = Value
            End Set
        End Property


        Public Property BuraialID() As Integer
            Get
                Return _burialaccountid
            End Get
            Set(ByVal Value As Integer)
                _burialaccountid = Value
            End Set
        End Property


        Public Property BankStatementid() As Integer
            Get
                Return _bankstatementid
            End Get
            Set(ByVal Value As Integer)
                _bankstatementid = Value
            End Set
        End Property
        Public Property Billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal Value As String)
                _billtocustomer = Value
            End Set
        End Property
        Public Property Depositedate() As String
            Get
                Return _depositedate
            End Get
            Set(ByVal Value As String)
                _depositedate = Value
            End Set
        End Property
        Public Property Burialaccountid() As Integer
            Get
                Return _burialaccountid
            End Get
            Set(ByVal Value As Integer)
                _burialaccountid = Value
            End Set
        End Property
        Public Property Amount() As Decimal
            Get
                Return _amount
            End Get
            Set(ByVal Value As Decimal)
                _amount = Value
            End Set
        End Property

        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'Order By

        Public Property OrderByBranch() As String
            Get
                Return _orderbyBranch
            End Get
            Set(ByVal Value As String)
                _orderbyBranch = Value
            End Set
        End Property 'Order By
        Public Property SortOn() As String
            Get
                Return _sorton
            End Get
            Set(ByVal Value As String)
                _sorton = Value
            End Set
        End Property '

        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property
        Public Property AccountName() As String
            Get
                Return _accountname
            End Get
            Set(ByVal Value As String)
                _accountname = Value
            End Set
        End Property
        Public Property BurialBankId() As Integer
            Get
                Return _burialbankid
            End Get
            Set(ByVal Value As Integer)
                _burialbankid = Value
            End Set
        End Property 'WhereClause

        
#End Region


        Public Function Viewbankstatementsdetails() As DataSet
            Dim sqlprams(0) As SqlParameter
            sqlprams(0) = New SqlParameter("@burialbankstatementid", BurialbankstatementId)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_ViewBurialbankstatementdetails", sqlprams)
        End Function

        Public Function SearchBurial() As DataSet
            Dim sqlprams(2) As SqlParameter
            sqlprams(0) = New SqlParameter("@burialbankid", BurialBankId)
            sqlprams(1) = New SqlParameter("@accountnumber", AccountNumber)
            sqlprams(2) = New SqlParameter("@accountname", AccountName)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_SearchBurial", sqlprams)
        End Function

        Public Function GetStopwiseBurial() As DataSet
            Dim sqlprams(4) As SqlParameter

            Dim strTransactiondate As String = ""
            If TransactionDate <> "" Then
                strTransactiondate = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@transactiondate", strTransactiondate)
            Else
                sqlprams(0) = New SqlParameter("@transactiondate", TransactionDate)
            End If
            sqlprams(1) = New SqlParameter("@stopid", StopID)
            sqlprams(2) = New SqlParameter("@branchid", BranchId)
            sqlprams(3) = New SqlParameter("@billtocustomerid", Billtocustomer)
            sqlprams(4) = New SqlParameter("@customernameid", CustomerId)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetBurialDayEndDataStopwise", sqlprams)
        End Function


        Public Function GetBankStatement() As DataSet
            Dim sqlprams(0) As SqlParameter
            sqlprams(0) = New SqlParameter("@bankstatementId", BankStatementid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_GetBindbankstatement", sqlprams)
        End Function

        Public Function BindBurialPhoto() As DataSet
            Dim sqlprams(1) As SqlParameter
            sqlprams(0) = New SqlParameter("@branchid", 6)
            sqlprams(1) = New SqlParameter("@rundate", TransactionDate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_BurialPhotoBind", sqlprams)
        End Function

        Public Function GetBurialDayendprocess() As DataSet
            Dim sqlprams(2) As SqlParameter
            Dim strTransactiondate As String = ""
            If TransactionDate <> "" Then
                strTransactiondate = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@transactiondate", strTransactiondate)
            Else
                sqlprams(0) = New SqlParameter("@transactiondate", TransactionDate)
            End If
            sqlprams(1) = New SqlParameter("@flag", Flag)
            'sqlprams(2) = New SqlParameter("@billtocustomer", Billtocustomer)
            sqlprams(2) = New SqlParameter("@Isaprroved", Isapproved)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetBurialDayEndData", sqlprams)
        End Function

        Public Function GetBurialBranchwisedetails() As DataSet
            Dim sqlprams(0) As SqlParameter
            Dim strTransactiondate As String = ""
            If TransactionDate <> "" Then
                strTransactiondate = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@transactiondate", strTransactiondate)
            Else
                sqlprams(0) = New SqlParameter("@transactiondate", TransactionDate)
            End If
            'sqlprams(1) = New SqlParameter("@sortby", OrderByBranch)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_Getburialbranchwisedetails", sqlprams)
        End Function

        Public Function GetBurialBranchwiseBilltocustomerdetails() As DataSet
            Dim sqlprams(1) As SqlParameter
            Dim strTransactiondate As String = ""
            If TransactionDate <> "" Then
                strTransactiondate = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@transactiondate", strTransactiondate)
            Else
                sqlprams(0) = New SqlParameter("@transactiondate", TransactionDate)
            End If
            sqlprams(1) = New SqlParameter("@billtocustomerid", Billtocustomer)
            'sqlprams(2) = New SqlParameter("@sortby", OrderByBranch)
            'sqlprams(3) = New SqlParameter("@sorton", SortOn)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_Getburialbranchwisebillcustomerdetails", sqlprams)

        End Function

        Public Function GetBurialDayendprocessChild() As DataSet
            Dim sqlprams(0) As SqlParameter
            If TransactionDate <> "" Then
                Dim strTransactiondate As String = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@transactiondate", strTransactiondate)
            Else
                sqlprams(0) = New SqlParameter("@transactiondate", TransactionDate)
            End If
            'sqlprams(1) = New SqlParameter("@flag", Flag)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetBurialDayEndDataChild1", sqlprams)
        End Function
        Public Function GetBurialDayendprocessChild_1() As DataSet
            Dim sqlprams(1) As SqlParameter
            If TransactionDate <> "" And TransactionDate = "Nothing" Then
                Dim strTransactiondate As String = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@transactiondate", strTransactiondate)
            Else
                sqlprams(0) = New SqlParameter("@transactiondate", TransactionDate)
            End If

            sqlprams(1) = New SqlParameter("@flag", Flag)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetBurialDayEndDataChild", sqlprams)
        End Function
        Public Function GetBurialcashbankdeposit() As DataSet
            Dim sqlprams(1) As SqlParameter
            Dim strDepositdate As String = ""
            If Depositedate <> "" Then
                strDepositdate = DateTime.ParseExact(Depositedate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@depositedate", strDepositdate)
            Else
                sqlprams(0) = New SqlParameter("@depositedate", Depositedate)
            End If
            sqlprams(1) = New SqlParameter("@billtocustomerid", Billtocustomer)
            'sqlprams(1) = New SqlParameter("@depositedate", Depositedate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_Getburialcashbankdeposit", sqlprams)
        End Function

        Public Function GetBurial() As DataSet
            Dim sqlprams(0) As SqlParameter
            sqlprams(0) = New SqlParameter("@burialaccountid", BuraialID)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_GetBurial", sqlprams)
        End Function

        Public Function CheckEodbankstatement() As Integer
            Dim sqlprams(0) As SqlParameter
            Dim RetValue As Integer
            sqlprams(0) = New SqlParameter("@branchid", BuraialID)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_IsEodburialbankstatement", sqlprams)
            Return RetValue
        End Function

        Public Function GetBilltocustomerid() As DataSet
            Dim sqlprams(0) As SqlParameter
            sqlprams(0) = New SqlParameter("@billtocustomername", Billtocustomername)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_Getbilltocustomerid", sqlprams)
        End Function

        Public Function BindBurialDetails() As DataSet
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_BindBurial")
        End Function

        Public Function BindBrinksbranch() As DataSet
            OrderBy = " order by branchname"
            Dim SqlQuery As String = "select branchid,branchname from V_branch " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
        End Function

        Public Function BindAccountid() As DataSet
            OrderBy = " order by accountnumber"
            Dim SqlQuery As String = "select burialaccountid ,accountnumber  from T_BurialAccountMaster where burialbankid= " & BurialBankId & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
        End Function

        Public Function BindBankBranch() As DataSet
            OrderBy = " order by location"
            ' Dim SqlQuery As String = "select distinct solid,location  from T_BurialBankBranch where burialbankid= " & BurialBankId & " and solid=" & BranchId & OrderBy
            Dim SqlQuery As String = " select distinct solid,location from V_BankBranch where  burialbankid= " & BurialBankId & " and branchid=" & BranchId & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
        End Function

        Public Function BindBilltocustomer() As DataSet
            Dim strBilltocustomer As String = "select Billtocustomerid,billtocustomer from t_billtocustomer order by billtocustomer"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strBilltocustomer)
        End Function

        'Public Function BindCustomer() As DataSet

        '    Dim strCustomer As String = "select customerid ,customername from T_Customer order by customername"
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strCustomer)
        'End Function

        Public Function BindCustomer() As DataSet
            OrderBy = " Order by customername"
            Dim strCustomer As String = "Select distinct customerid,customername from V_BranchCustomer " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strCustomer)
        End Function

        Public Function BindStop() As DataSet
            Dim strStop As String = "select stopname as stopid,stopdesc as stopname from t_stop order by stopname"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strStop)
        End Function

        Public Function BindBranch() As DataSet
            OrderBy = " order by branchname"
            Dim strBranch As String = "select branchid ,branchname  from V_Branch " & WhereClause & OrderBy
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, strBranch)
        End Function

        Public Function BindBurialBank() As DataSet
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_BindBurialBank")
        End Function

        Public Function BindBankStatement() As DataSet
            Dim sqlprams(1) As SqlParameter
            If TransactionDate <> Nothing Then
                Dim strTransactiondate As String = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@depositedate", Convert.ToDateTime(strTransactiondate))
            Else
                sqlprams(0) = New SqlParameter("@depositedate", TransactionDate)
            End If

            sqlprams(1) = New SqlParameter("@amount", Amount)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_Bindbankstatement", sqlprams)
        End Function

            Public Function BindBankStatementDetails() As DataSet
            Dim sqlprams(5) As SqlParameter
            If Depositedate <> Nothing Then
                Dim strTransactiondate As String = DateTime.ParseExact(Depositedate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
                sqlprams(0) = New SqlParameter("@depdate", Convert.ToDateTime(strTransactiondate))
            Else
                TransactionDate = ""
                sqlprams(0) = New SqlParameter("@depdate", TransactionDate)

            End If
            sqlprams(1) = New SqlParameter("@solid", Burialbranchid)
            sqlprams(2) = New SqlParameter("@amount", Bankamount)
            sqlprams(3) = New SqlParameter("@bankname", BurialBankId)
            If AccountNumber <> Nothing Then
                sqlprams(4) = New SqlParameter("@accountno", AccountNumber)
            Else
                AccountNumber = ""
                sqlprams(4) = New SqlParameter("@accountno", AccountNumber)
            End If

            sqlprams(5) = New SqlParameter("@brinkbranch", Brinksbranchid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_BindBurialbankstatementdetails", sqlprams)
        End Function


        Public Function BindBankStatementdetailsbydate() As DataSet
            Dim sqlprams(0) As SqlParameter
            'If TransactionDate <> Nothing Then
            'Dim strTransactiondate As String = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            'sqlprams(0) = New SqlParameter("@depositdate", Convert.ToDateTime(strTransactiondate))
            'Else
            sqlprams(0) = New SqlParameter("@depositdate", TransactionDate)
            'End If


            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_burialbankstatementbydate_Bind", sqlprams)
        End Function

        Public Function SaveBurialDayendprocess() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(15) As SqlParameter
            Dim RetValue As Integer
            Dim strTransactiondate As String = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            sqlParams(0) = New SqlParameter("@transactiondate", Convert.ToDateTime(strTransactiondate))
            sqlParams(1) = New SqlParameter("@pickupamount", Pickupamount)
            sqlParams(2) = New SqlParameter("@phypickupamount", PhyPickamount)
            sqlParams(3) = New SqlParameter("@depositamount", Depositeamount)
            sqlParams(4) = New SqlParameter("@pickdiscramount", Pickupdiscramount)
            sqlParams(5) = New SqlParameter("@depositdiscramount", DepositDiscrepancyamount)
            sqlParams(6) = New SqlParameter("@bankstatementamount", Bankstatementamount)
            sqlParams(7) = New SqlParameter("@totaldescramount", Totaldiscramount)
            sqlParams(8) = New SqlParameter("@addedby", Userid)
            sqlParams(9) = New SqlParameter("@isapproved", Isapproved)
            sqlParams(10) = New SqlParameter("@consolidatedDiscrepancy", ConsolidatedDiscr)
            sqlParams(11) = New SqlParameter("@phypickupamountEntered", PhyPickupdiscramountentered)
            sqlParams(12) = New SqlParameter("@actualdepositamount", Actualdepositamount)
            sqlParams(13) = New SqlParameter("@pendingdiscramount", Pendingdiscramount)
            sqlParams(14) = New SqlParameter("@deposit_discr_entered", Depositdiscrenteredamt)
            sqlParams(15) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertBurialDayEndProcess", sqlParams)
            RetValue = sqlParams(15).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function SaveBurial() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@burialbankid", BurialBankId)
            sqlParams(1) = New SqlParameter("@accountnumber", AccountNumber)
            sqlParams(2) = New SqlParameter("@remarks", Remarks)
            sqlParams(3) = New SqlParameter("@addedby", Userid)
            sqlParams(4) = New SqlParameter("@modifiedby", Userid)
            sqlParams(5) = New SqlParameter("@burialaccountid", BuraialID)
            sqlParams(6) = New SqlParameter("@accountname", AccountName)
            'sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_insertBurialaccoutn", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function SaveBurialBankStatement() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            Dim strDepositdate As String = DateTime.ParseExact(Depositedate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            'sqlParams(0) = New SqlParameter("@BillCustomer", Billtocustomer)
            sqlParams(0) = New SqlParameter("@DepositeDate", Convert.ToDateTime(strDepositdate))
            'sqlParams(2) = New SqlParameter("@Burialaccountid", Burialaccountid)
            sqlParams(1) = New SqlParameter("@remarks", Remarks)
            sqlParams(2) = New SqlParameter("@addedby", Userid)
            sqlParams(3) = New SqlParameter("@Amount", Amount)
            sqlParams(4) = New SqlParameter("@modifiedby", Userid)
            sqlParams(5) = New SqlParameter("@bankstatementId", BankStatementid)
            'sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_InsUpdBankstatement", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function DeleteBurial() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@burialaccountid", BuraialID)
            sqlParams(1) = New SqlParameter("@deletedby", Userid)
            'sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_DeleteBurial", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function Rollbackburialdayend() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(0) As SqlParameter
            Dim RetValue As Integer
            Dim strTransdate As String = DateTime.ParseExact(TransactionDate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            sqlParams(0) = New SqlParameter("@transdate", strTransdate)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_Rollbackburialdayend", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function BurialbankstatementdetailsInsert() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer
            Dim strTransdate As String = DateTime.ParseExact(Depositedate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            sqlParams(0) = New SqlParameter("@branchid", Brinksbranchid)
            sqlParams(1) = New SqlParameter("@burialbankid", BurialBankId)
            sqlParams(2) = New SqlParameter("@burialaccountid", Burialaccountid)
            sqlParams(3) = New SqlParameter("@burialbankbranchid", Burialbranchid)
            sqlParams(4) = New SqlParameter("@locationname", BankName)
            sqlParams(5) = New SqlParameter("@depositamount", Amount)
            sqlParams(6) = New SqlParameter("@depositdate", strTransdate)
            sqlParams(7) = New SqlParameter("@remarks", Remarks)
            sqlParams(8) = New SqlParameter("@userid", Userid)
            sqlParams(9) = New SqlParameter("@BurialbankstatementdetailsId", BurialbankstatementId)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_Insert_Burialbankstatementdetails", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function



        Public Function CheckAmountBurialbankstatementdetails() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            Dim strTransdate As String = DateTime.ParseExact(Depositedate, "dd/MM/yyyy", Nothing).ToString("MM/dd/yyyy")
            sqlParams(0) = New SqlParameter("@branchid", Brinksbranchid)
            sqlParams(1) = New SqlParameter("@burialbankid", BurialBankId)
            sqlParams(2) = New SqlParameter("@burialaccountid", Burialaccountid)
            sqlParams(3) = New SqlParameter("@burialbankbranchid", Burialbranchid)
            sqlParams(4) = New SqlParameter("@depositamount", Amount)
            sqlParams(5) = New SqlParameter("@depositdate", strTransdate)
            sqlParams(6) = New SqlParameter("@BurialbankstatementdetailsId", BurialbankstatementId)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_CheckamountBurialbankstatementdetails", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function



        Public Function DeleteBankstatement() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@bankstatementId", BankStatementid)
            sqlParams(1) = New SqlParameter("@deletedby", Userid)
            'sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_Deletebankstatement", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function DeleteBankstatementdetails() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BurialbankstatementdetailsId", BankStatementid)
            sqlParams(1) = New SqlParameter("@userid", Userid)
            'sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_deleteBurialbankstatementdetails", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function ReadAndInsertRevenueRatio(ByVal dt As DataTable, ByVal userid As Integer) As Integer
            Dim sqlDT As New DataTable
            Dim RetValue As Integer
            Dim myConnection = New SqlConnection()
            Try
                myConnection.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                myConnection.Open()
                Dim myCommand As New SqlCommand("SP_ImportBurialbankstatementdetails", myConnection)
                myCommand.CommandTimeout = 9999
                Dim myparam As SqlParameter = myCommand.Parameters.Add("@datatable", SqlDbType.Structured)
                myparam.Value = dt

                'Dim mymonth As SqlParameter = myCommand.Parameters.Add("@month", SqlDbType.Int)
                'mymonth.Value = monthid

                'Dim myyear As SqlParameter = myCommand.Parameters.Add("@year", SqlDbType.Int)
                'myyear.Value = yearid

                Dim myuserid As SqlParameter = myCommand.Parameters.Add("@userid", SqlDbType.Int)
                myuserid.Value = userid

                'Dim myerrormsg As SqlParameter = myCommand.Parameters.Add("@errormsg", SqlDbType.VarChar, 100)
                'myerrormsg.Direction = ParameterDirection.Output

                myCommand.CommandType = CommandType.StoredProcedure
                RetValue = myCommand.ExecuteNonQuery()
                Return RetValue

            Catch ex As Exception

            End Try
        End Function

        Public Function CHECKEXISTINGRECORD(ByVal dt As DataTable) As DataTable
            Dim sqlDT As New DataTable
            Dim dtTypes As DataTable
            Dim myConnection = New SqlConnection()
            Try
                myConnection.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                myConnection.Open()
                Dim myCommand As New SqlCommand("SP_Checkexistingbankstatementdetails", myConnection)
                myCommand.CommandTimeout = 9999
                Dim myparam As SqlParameter = myCommand.Parameters.Add("@datatable", SqlDbType.Structured)
                myparam.Value = dt

                'Dim mymonth As SqlParameter = myCommand.Parameters.Add("@month", SqlDbType.Int)
                'mymonth.Value = monthid

                'Dim myyear As SqlParameter = myCommand.Parameters.Add("@year", SqlDbType.Int)
                'myyear.Value = yearid

                ' Dim myuserid As SqlParameter = myCommand.Parameters.Add("@userid", SqlDbType.Int)
                ' myuserid.Value = userid

                'Dim myerrormsg As SqlParameter = myCommand.Parameters.Add("@errormsg", SqlDbType.VarChar, 100)
                'myerrormsg.Direction = ParameterDirection.Output

                myCommand.CommandType = CommandType.StoredProcedure
                dtTypes = New DataTable
                dtTypes.Load(myCommand.ExecuteReader())
                Return dtTypes

            Catch ex As Exception

            End Try
        End Function

        Public Function Insertbanstatementwithflag(ByVal dt As DataTable, ByVal userid As Integer, ByVal flag As String) As Integer
            Dim sqlDT As New DataTable
            Dim RetValue As Integer
            Dim myConnection = New SqlConnection()
            Try
                myConnection.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                myConnection.Open()
                Dim myCommand As New SqlCommand("SP_Insertbankstatementwithflag", myConnection)
                myCommand.CommandTimeout = 9999
                Dim myparam As SqlParameter = myCommand.Parameters.Add("@datatable", SqlDbType.Structured)
                myparam.Value = dt

                'Dim mymonth As SqlParameter = myCommand.Parameters.Add("@month", SqlDbType.Int)
                'mymonth.Value = monthid

                'Dim myyear As SqlParameter = myCommand.Parameters.Add("@year", SqlDbType.Int)
                'myyear.Value = yearid

                Dim myuserid As SqlParameter = myCommand.Parameters.Add("@userid", SqlDbType.Int)
                myuserid.Value = userid

                Dim myflag As SqlParameter = myCommand.Parameters.Add("@flag", SqlDbType.VarChar)
                myflag.Value = flag

                'Dim myerrormsg As SqlParameter = myCommand.Parameters.Add("@errormsg", SqlDbType.VarChar, 100)
                'myerrormsg.Direction = ParameterDirection.Output

                myCommand.CommandType = CommandType.StoredProcedure
                RetValue = myCommand.ExecuteNonQuery()
                Return RetValue

            Catch ex As Exception

            End Try
        End Function

    End Class
End Namespace
