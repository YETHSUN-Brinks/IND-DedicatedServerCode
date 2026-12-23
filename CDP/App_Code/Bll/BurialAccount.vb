Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class BurialAccount : Inherits System.ComponentModel.Component




        Private _transactiondate As String
        Private _pickupfromdate As String
        Private _pickuptodate As String
        Private _flag As String
        Private _billtocustomer As Integer
        Private _sortby As String
        Private _isapproved As Integer
        Private _branchid As String
        Private _sorton As String

#Region "Property"

        Private _transdate As DateTime
        Public Property TransDate() As DateTime
            Get
                Return _transdate
            End Get
            Set(ByVal value As DateTime)
                _transdate = value
            End Set
        End Property
        Private _pickupamount_slip As Double
        Public Property PickupAmount_Slip() As Double
            Get
                Return _pickupamount_slip
            End Get
            Set(ByVal value As Double)
                _pickupamount_slip = value
            End Set
        End Property
        Private _pickupamount_phy As Double
        Public Property PickupAmount_Phy() As Double
            Get
                Return _pickupamount_phy
            End Get
            Set(ByVal value As Double)
                _pickupamount_phy = value
            End Set
        End Property
        Private _depositamount As Double
        Public Property DepositAmount() As Double
            Get
                Return _depositamount
            End Get
            Set(ByVal value As Double)
                _depositamount = value
            End Set
        End Property
        Private _pickup_discripancy As Double
        Public Property Pickup_Discripancy() As Double
            Get
                Return _pickup_discripancy
            End Get
            Set(ByVal value As Double)
                _pickup_discripancy = value
            End Set
        End Property
        Private _deposit_discripancy As Double
        Public Property Deposit_Discripancy() As Double
            Get
                Return _deposit_discripancy
            End Get
            Set(ByVal value As Double)
                _deposit_discripancy = value
            End Set
        End Property
        Private _total_discripancy As Double
        Public Property Total_Discripancy() As Double
            Get
                Return _total_discripancy
            End Get
            Set(ByVal value As Double)
                _total_discripancy = value
            End Set
        End Property

        Private _addedby As Integer
        Public Property AddedBy() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal value As Integer)
                _addedby = value
            End Set
        End Property
        Private _actual_deposit_amt As Double
        Public Property Actual_deposit_amt() As Double
            Get
                Return _actual_deposit_amt
            End Get
            Set(ByVal value As Double)
                _actual_deposit_amt = value
            End Set
        End Property

        Private _consolidatedDiscrepancy As Double
        Public Property Consolidateddiscrepancy() As Double
            Get
                Return _consolidatedDiscrepancy
            End Get
            Set(ByVal value As Double)
                _consolidatedDiscrepancy = value
            End Set
        End Property
        ' new properties 


        Private _AllPK As Integer
        Public Property AllPK() As Integer
            Get
                Return _AllPK
            End Get
            Set(ByVal value As Integer)
                _AllPK = value
            End Set
        End Property


        Private _ATTPK As Integer
        Public Property ATTPK() As Integer
            Get
                Return _ATTPK
            End Get
            Set(ByVal value As Integer)
                _ATTPK = value
            End Set
        End Property

        Private _PENPK As Integer
        Public Property PENPK() As Integer
            Get
                Return _PENPK
            End Get
            Set(ByVal value As Integer)
                _PENPK = value
            End Set
        End Property

        Private _ALLDEP As Integer
        Public Property ALLDEP() As Integer
            Get
                Return _ALLDEP
            End Get
            Set(ByVal value As Integer)
                _ALLDEP = value
            End Set
        End Property

        Private _ATTDEP As Integer
        Public Property ATTDEP() As Integer
            Get
                Return _ATTDEP
            End Get
            Set(ByVal value As Integer)
                _ATTDEP = value
            End Set
        End Property

        Private _PENDEP As Integer
        Public Property PENDEP() As Integer
            Get
                Return _PENDEP
            End Get
            Set(ByVal value As Integer)
                _PENDEP = value
            End Set
        End Property



        Private _Pickupdepositslip As Double
        Public Property Pickupdepositslip() As Double
            Get
                Return _Pickupdepositslip
            End Get
            Set(ByVal value As Double)
                _Pickupdepositslip = value
            End Set
        End Property

        Private _Pickupactual As Double
        Public Property Pickupactual() As Double
            Get
                Return _Pickupactual
            End Get
            Set(ByVal value As Double)
                _Pickupactual = value
            End Set
        End Property

        Private _Pickupdescr As Double
        Public Property Pickupdescr() As Double
            Get
                Return _Pickupdescr
            End Get
            Set(ByVal value As Double)
                _Pickupdescr = value
            End Set
        End Property

        Private _Pickuppendingdescr As Double
        Public Property Pickuppendingdescr() As Double
            Get
                Return _Pickuppendingdescr
            End Get
            Set(ByVal value As Double)
                _Pickuppendingdescr = value
            End Set
        End Property



        Private _Depdepositslip As Double
        Public Property Depdepositslip() As Double
            Get
                Return _Depdepositslip
            End Get
            Set(ByVal value As Double)
                _Depdepositslip = value
            End Set
        End Property

        Private _Depactual As Double
        Public Property Depactual() As Double
            Get
                Return _Depactual
            End Get
            Set(ByVal value As Double)
                _Depactual = value
            End Set
        End Property

        Private _Deppdescr As Double
        Public Property Deppdescr() As Double
            Get
                Return _Deppdescr
            End Get
            Set(ByVal value As Double)
                _Deppdescr = value
            End Set
        End Property

        Private _Deppendingdescr As Double
        Public Property Deppendingdescr() As Double
            Get
                Return _Deppendingdescr
            End Get
            Set(ByVal value As Double)
                _Deppendingdescr = value
            End Set
        End Property


        Private _Totaldescr As Double
        Public Property Totaldescr() As Double
            Get
                Return _Totaldescr
            End Get
            Set(ByVal value As Double)
                _Totaldescr = value
            End Set
        End Property

        Private _PendingDesc As Double
        Public Property PendingDesc() As Double
            Get
                Return _PendingDesc
            End Get
            Set(ByVal value As Double)
                _PendingDesc = value
            End Set
        End Property



        Private _Depperbranch As Double
        Public Property Depperbranch() As Double
            Get
                Return _Depperbranch
            End Get
            Set(ByVal value As Double)
                _Depperbranch = value
            End Set
        End Property

        Private _Depperbank As Double
        Public Property Depperbank() As Double
            Get
                Return _Depperbank
            End Get
            Set(ByVal value As Double)
                _Depperbank = value
            End Set
        End Property

        Private _Diff As Double
        Public Property Diff() As Double
            Get
                Return _Diff
            End Get
            Set(ByVal value As Double)
                _Diff = value
            End Set
        End Property


        'new properties 







        Public Property SortOn() As String
            Get
                Return _sorton
            End Get
            Set(ByVal value As String)
                _sorton = value
            End Set
        End Property

        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal value As String)
                _branchid = value
            End Set
        End Property

        Public Property IsApproved() As Integer
            Get
                Return _isapproved
            End Get
            Set(ByVal value As Integer)
                _isapproved = value
            End Set
        End Property

        Public Property SortBy() As String
            Get
                Return _sortby
            End Get
            Set(ByVal value As String)
                _sortby = value
            End Set
        End Property

        Public Property BillToCustomer() As Integer
            Get
                Return _billtocustomer
            End Get
            Set(ByVal value As Integer)
                _billtocustomer = value
            End Set
        End Property

        Public Property Flag() As String
            Get
                Return _flag
            End Get
            Set(ByVal value As String)
                _flag = value
            End Set
        End Property

        Public Property TransactionDate() As String
            Get
                Return _transactiondate
            End Get
            Set(ByVal value As String)
                _transactiondate = value
            End Set
        End Property

        Public Property Pickupfromdate() As String
            Get
                Return _pickupfromdate
            End Get
            Set(ByVal value As String)
                _pickupfromdate = value
            End Set
        End Property

        Public Property Pickuptodate() As String
            Get
                Return _pickuptodate
            End Get
            Set(ByVal value As String)
                _pickuptodate = value
            End Set
        End Property






#End Region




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


        Public Function BindBurial() As DataSet
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "sp_BindBurialAccount")
        End Function
        Public Function GetBurialDayEndData_Branch() As DataSet
            Dim sqlparams(4) As SqlParameter
            sqlparams(0) = New SqlParameter("@branchids", branchid)
            If TransactionDate <> "" And TransactionDate <> Nothing Then
                sqlparams(1) = New SqlParameter("@transactiondate", Convert.ToDateTime(TransactionDate))
            Else
                sqlparams(1) = New SqlParameter("@transactiondate", TransactionDate)
            End If

            'sqlparams(3) = New SqlParameter("@billtocustomer", BillToCustomer)
            ' sqlparams(2) = New SqlParameter("@sortby", SortBy)
            ' sqlparams(3) = New SqlParameter("@sorton", SortOn)
            sqlparams(2) = New SqlParameter("@Isaprroved", IsApproved)
            sqlparams(3) = New SqlParameter("@flag", Flag)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetBurialEOD_Branch", sqlparams)
        End Function

        Public Function GetBurialToCustomer() As DataSet
            Dim sqlparams(4) As SqlParameter
            sqlparams(0) = New SqlParameter("@BillingcustomerId", BillToCustomer)
            sqlparams(1) = New SqlParameter("@BranchIds", branchid)
            If Pickupfromdate <> "" And Pickupfromdate <> Nothing Then
                sqlparams(2) = New SqlParameter("@pickupfromdate", Convert.ToDateTime(Pickupfromdate))
            Else
                sqlparams(2) = New SqlParameter("@pickupfromdate", Pickupfromdate)
            End If
            If Pickuptodate <> "" And Pickuptodate <> Nothing Then
                sqlparams(3) = New SqlParameter("@pickuptodate", Convert.ToDateTime(Pickuptodate))
            Else
                sqlparams(3) = New SqlParameter("@pickuptodate", Pickuptodate)
            End If
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_GetBurialtoCustomer", sqlparams)
        End Function
        Public Function RollbackBurialDayEndData_Branch() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", Convert.ToInt32(branchid))
            sqlParams(1) = New SqlParameter("@transdate", TransDate)
            'sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_Rollbackburialdayend_branch", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function InsertBurialDayEnd_Branch() As Integer
            Dim sqlparams(22) As SqlParameter
            Dim RetValue As Integer
            sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@transdate", TransDate)

            sqlparams(2) = New SqlParameter("@AllPK", AllPK)
            sqlparams(3) = New SqlParameter("@ATTPK", ATTPK)
            sqlparams(4) = New SqlParameter("@PENPK", PENPK)
            sqlparams(5) = New SqlParameter("@ALLDEP", ALLDEP)
            sqlparams(6) = New SqlParameter("@ATTDEP", ATTDEP)
            sqlparams(7) = New SqlParameter("@PENDEP", PENDEP)


            sqlparams(8) = New SqlParameter("@Pickupdepositslip", Pickupdepositslip)
            sqlparams(9) = New SqlParameter("@Pickupactual", Pickupactual)
            sqlparams(10) = New SqlParameter("@Pickupdescr", Pickupdescr)
            sqlparams(11) = New SqlParameter("@Pickuppendingdescr", Pickuppendingdescr)


            sqlparams(12) = New SqlParameter("@Depdepositslip", Depdepositslip)
            sqlparams(13) = New SqlParameter("@Depactual", Depactual)
            sqlparams(14) = New SqlParameter("@Deppdescr", Deppdescr)
            sqlparams(15) = New SqlParameter("@Deppendingdescr", Deppendingdescr)


            sqlparams(16) = New SqlParameter("@Total_Discripancy", Total_Discripancy)
            sqlparams(17) = New SqlParameter("@PendingDesc", PendingDesc)


            sqlparams(18) = New SqlParameter("@Depperbranch", Depperbranch)
            sqlparams(19) = New SqlParameter("@Depperbank", Depperbank)
            sqlparams(20) = New SqlParameter("@Diff", Diff)
            sqlparams(21) = New SqlParameter("@addedby", AddedBy)



            'sqlparams(2) = New SqlParameter("@pickupamount_slip", PickupAmount_Slip)
            'sqlparams(3) = New SqlParameter("@pickupamount_phy", PickupAmount_Phy)
            'sqlparams(4) = New SqlParameter("@depositamount", DepositAmount)
            'sqlparams(5) = New SqlParameter("@pickup_discripancy", Pickup_Discripancy)
            'sqlparams(6) = New SqlParameter("@deposit_discripancy", Deposit_Discripancy)
            'sqlparams(7) = New SqlParameter("@total_discripancy", Total_Discripancy)

            'sqlparams(9) = New SqlParameter("@isapproved", IsApproved)
            'sqlparams(10) = New SqlParameter("@consolidateddiscripancy", Consolidateddiscrepancy)
            'sqlparams(11) = New SqlParameter("@actual_deposit_amt", Actual_deposit_amt)




            sqlparams(22) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertBurialDayEnd_Branch", sqlparams)
            RetValue = sqlparams(22).Value
            sqlparams = Nothing
            Return RetValue
        End Function

        Public Function GetBank() As SqlDataReader
            'OrderBy = " order by branchname"
            Dim SqlQuery As String = "SELECT  burialbankid,bankname FROM T_BurialBankMaster order by bankname"
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function

        ' added by prashant more
        Public Function GetBurialPendingPickupDepositStop() As DataSet
            Dim sqlparams(4) As SqlParameter
            sqlparams(0) = New SqlParameter("@branchid", branchid)
            If TransactionDate <> "" And TransactionDate <> Nothing Then
                sqlparams(1) = New SqlParameter("@rundate", Convert.ToDateTime(TransactionDate))
            Else
                sqlparams(1) = New SqlParameter("@rundate", TransactionDate)
            End If

            'sqlparams(3) = New SqlParameter("@billtocustomer", BillToCustomer)
            ' sqlparams(2) = New SqlParameter("@sortby", SortBy)
            ' sqlparams(3) = New SqlParameter("@sorton", SortOn)
            'sqlparams(2) = New SqlParameter("@Isaprroved", IsApproved)
            sqlparams(2) = New SqlParameter("@type", Flag)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetBurialPendingPickupDepositStop", sqlparams)
        End Function

        Public Function GetBurialDiscPendingForClearedStop() As DataSet
            Dim sqlparams(4) As SqlParameter
            sqlparams(0) = New SqlParameter("@branchid", branchid)
            If TransactionDate <> "" And TransactionDate <> Nothing Then
                sqlparams(1) = New SqlParameter("@rundate", Convert.ToDateTime(TransactionDate))
            Else
                sqlparams(1) = New SqlParameter("@rundate", TransactionDate)
            End If

            'sqlparams(3) = New SqlParameter("@billtocustomer", BillToCustomer)
            ' sqlparams(2) = New SqlParameter("@sortby", SortBy)
            ' sqlparams(3) = New SqlParameter("@sorton", SortOn)
            'sqlparams(2) = New SqlParameter("@Isaprroved", IsApproved)
            sqlparams(2) = New SqlParameter("@type", Flag)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetBurialDiscPendingForClearedStop", sqlparams)
        End Function


   
     

        Public Function GetRejectedReason() As SqlDataReader

            Dim SqlQuery As String = "select rejectedreasonid,rejectedreason,remarks,parentid   from V_RejectedReason where parentid =207 "
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function
        Public Function GetBurialDayEndData_Recon() As DataSet
            Dim sqlparams(4) As SqlParameter
            ' sqlparams(0) = New SqlParameter("@branchids", branchid)
            If TransactionDate <> "" And TransactionDate <> Nothing Then
                sqlparams(0) = New SqlParameter("@transactiondate", Convert.ToDateTime(TransactionDate))
            Else
                sqlparams(0) = New SqlParameter("@transactiondate", TransactionDate)
            End If

            'sqlparams(3) = New SqlParameter("@billtocustomer", BillToCustomer)
            ' sqlparams(2) = New SqlParameter("@sortby", SortBy)
            ' sqlparams(3) = New SqlParameter("@sorton", SortOn)
            sqlparams(1) = New SqlParameter("@Isaprroved", IsApproved)
            sqlparams(2) = New SqlParameter("@flag", Flag)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_getburialeod_Recon", sqlparams)
        End Function

        Public Function RollbackBurialDayEndData_Recon() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", Convert.ToInt32(branchid))
            sqlParams(1) = New SqlParameter("@transdate", TransDate)
            'sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteNonQuery(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_Rollbackburialdayend_Recon", sqlParams)
            'RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function InsertBurialDayEnd_Recon() As Integer
            Dim sqlparams(21) As SqlParameter
            Dim RetValue As Integer
            ' sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(0) = New SqlParameter("@transdate", TransDate)

            sqlparams(1) = New SqlParameter("@AllPK", AllPK)
            sqlparams(2) = New SqlParameter("@ATTPK", ATTPK)
            sqlparams(3) = New SqlParameter("@PENPK", PENPK)
            sqlparams(4) = New SqlParameter("@ALLDEP", ALLDEP)
            sqlparams(5) = New SqlParameter("@ATTDEP", ATTDEP)
            sqlparams(6) = New SqlParameter("@PENDEP", PENDEP)


            sqlparams(7) = New SqlParameter("@Pickupdepositslip", Pickupdepositslip)
            sqlparams(8) = New SqlParameter("@Pickupactual", Pickupactual)
            sqlparams(9) = New SqlParameter("@Pickupdescr", Pickupdescr)
            sqlparams(10) = New SqlParameter("@Pickuppendingdescr", Pickuppendingdescr)


            sqlparams(11) = New SqlParameter("@Depdepositslip", Depdepositslip)
            sqlparams(12) = New SqlParameter("@Depactual", Depactual)
            sqlparams(13) = New SqlParameter("@Deppdescr", Deppdescr)
            sqlparams(14) = New SqlParameter("@Deppendingdescr", Deppendingdescr)


            sqlparams(15) = New SqlParameter("@Total_Discripancy", Total_Discripancy)
            sqlparams(16) = New SqlParameter("@PendingDesc", PendingDesc)


            sqlparams(17) = New SqlParameter("@Depperbranch", Depperbranch)
            sqlparams(18) = New SqlParameter("@Depperbank", Depperbank)
            sqlparams(19) = New SqlParameter("@Diff", Diff)
            sqlparams(20) = New SqlParameter("@addedby", AddedBy)



            'sqlparams(2) = New SqlParameter("@pickupamount_slip", PickupAmount_Slip)
            'sqlparams(3) = New SqlParameter("@pickupamount_phy", PickupAmount_Phy)
            'sqlparams(4) = New SqlParameter("@depositamount", DepositAmount)
            'sqlparams(5) = New SqlParameter("@pickup_discripancy", Pickup_Discripancy)
            'sqlparams(6) = New SqlParameter("@deposit_discripancy", Deposit_Discripancy)
            'sqlparams(7) = New SqlParameter("@total_discripancy", Total_Discripancy)

            'sqlparams(9) = New SqlParameter("@isapproved", IsApproved)
            'sqlparams(10) = New SqlParameter("@consolidateddiscripancy", Consolidateddiscrepancy)
            'sqlparams(11) = New SqlParameter("@actual_deposit_amt", Actual_deposit_amt)




            sqlparams(21) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertBurialDayEnd_Recon", sqlparams)
            RetValue = sqlparams(21).Value
            sqlparams = Nothing
            Return RetValue
        End Function

    End Class
End Namespace
