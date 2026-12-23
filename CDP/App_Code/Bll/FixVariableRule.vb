Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class FixVariableRule
        Inherits System.ComponentModel.Component

        Private _billtocustomerid As Integer
        Private _billtocustomer As String
        Private _customerid As Integer
        Private _customername As String
        Private _fromamount As Decimal
        Private _toamount As Decimal
        Private _charges As Decimal
        Private _chargetype As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _where As String
        Private _orderby As String
        Private _mode As String
        Private _branchid As Integer
        Private _stopid As Integer
        Private _isapplytoall As Boolean


#Region "Property"
        Public Property Mode() As String
            Get
                Return _mode
            End Get
            Set(ByVal Value As String)
                _mode = Value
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


        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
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

        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal value As Integer)
                _billtocustomerid = value
            End Set
        End Property
        Public Property stopid() As Integer
            Get
                Return _stopid
            End Get
            Set(ByVal value As Integer)
                _stopid = value
            End Set
        End Property


        Public Property billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal value As String)
                _billtocustomer = value
            End Set
        End Property

        Public Property fromamount() As Decimal
            Get
                Return _fromamount
            End Get
            Set(ByVal value As Decimal)
                _fromamount = value
            End Set
        End Property

        Public Property toamount() As Decimal
            Get
                Return _toamount
            End Get
            Set(ByVal value As Decimal)
                _toamount = value
            End Set
        End Property

        Public Property charges() As Decimal
            Get
                Return _charges
            End Get
            Set(ByVal value As Decimal)
                _charges = value
            End Set
        End Property

        Public Property chargetype() As String
            Get
                Return _chargetype
            End Get
            Set(ByVal value As String)
                _chargetype = value
            End Set
        End Property

        Public Property addedby() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal value As Integer)
                _addedby = value
            End Set
        End Property
        Public Property modifiedby() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal value As Integer)
                _modifiedby = value
            End Set
        End Property

        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property 'WhereClause
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'Order By
        Public Property IsApplyToAll() As Boolean
            Get
                Return _isapplytoall
            End Get
            Set(ByVal value As Boolean)
                _isapplytoall = value
            End Set
        End Property
#End Region


        Public Sub New(ByVal custId As Integer, ByVal billCust As Integer, ByVal stopid As Integer, ByVal frmAmt As Decimal, ByVal toAmt As Decimal, ByVal chges As Decimal, ByVal chgType As String, ByVal addBy As Integer)
            _customerid = custId
            _billtocustomerid = billCust
            _stopid = stopid
            _fromamount = frmAmt
            _toamount = toAmt
            _charges = chges
            _chargetype = chgType
            _addedby = addBy
        End Sub
        Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String, ByVal customerid As Integer, ByVal customername As String)
            _billtocustomerid = billtocustomerid
            _billtocustomer = billtocustomer
            _customerid = customerid
            _customername = customername
        End Sub
        Public Sub New()

        End Sub

        Public Function GetRuleForListing() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@whereclause", WhereClause)
            sqlParams(1) = New SqlParameter("@OrderBy", OrderBy)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_RuleForListing", sqlParams)

        End Function
        Public Function Save() As Integer
            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@fromamount", fromamount)
            sqlParams(3) = New SqlParameter("@toamount", toamount)
            sqlParams(4) = New SqlParameter("@charges", charges)
            sqlParams(5) = New SqlParameter("@chargetype", chargetype)
            sqlParams(6) = New SqlParameter("@addedby", addedby)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_InsertFixVariableRule", sqlParams)
            RetValue = sqlParams(7).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function SaveRule(ByVal customerid As Integer, ByVal billtocustomerid As Integer, ByVal branch_id As Integer, ByVal fromamount As Decimal, ByVal toamount As Decimal, ByVal charges As Decimal, ByVal stopid As Integer, ByVal addedby As Integer, ByVal isapply As Boolean, ByVal _table As DataTable) As Integer
            Dim sqlParams(10) As SqlParameter
            'Dim myparam As SqlParameter = sqlParams.Parameters.Add("@Mparam", SqlDbType.Structured)
            'myparam = _table
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@branchid", branch_id)
            sqlParams(3) = New SqlParameter("@fromamount", fromamount)
            sqlParams(4) = New SqlParameter("@toamount", toamount)
            sqlParams(5) = New SqlParameter("@charges", charges)
            sqlParams(6) = New SqlParameter("@stopid", stopid)
            sqlParams(7) = New SqlParameter("@addedby", addedby)
            sqlParams(8) = New SqlParameter("@isapplytoall", isapply)
            sqlParams(9) = New SqlParameter("@UDT", _table)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_InsertFixVariableRule", sqlParams)
            RetValue = sqlParams(10).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function EditRule(ByVal customerid As Integer, ByVal billtocustomerid As Integer, ByVal fromamount As Decimal, ByVal toamount As Decimal, ByVal charges As Decimal, ByVal stopid As Integer, ByVal modifiedby As Integer, ByVal isapply As Boolean, ByVal _table As DataTable) As Integer
            Dim sqlParams(8) As SqlParameter
            'Dim myparam As SqlParameter = sqlParams.Parameters.Add("@Mparam", SqlDbType.Structured)
            'myparam = _table
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@fromamount", fromamount)
            sqlParams(3) = New SqlParameter("@toamount", toamount)
            sqlParams(4) = New SqlParameter("@charges", charges)
            sqlParams(5) = New SqlParameter("@stopid", stopid)
            sqlParams(6) = New SqlParameter("@modifiedby", modifiedby)
            sqlParams(7) = New SqlParameter("@UDT", _table)
            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_UpdateFixVariableRule", sqlParams)
            RetValue = sqlParams(8).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function DeleteRule() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@stopid", stopid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_DeleteRule", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function GetBillToCustomer() As DataSet
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_PendingBillToCustomer")
        End Function

        Public Function GetCustomer() As DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@mode", Mode)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_PendingCustomer", sqlParams)
        End Function

        Public Function GetRuleDetail() As DataSet
            Dim sqlParams(3) As SqlParameter
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@stopid", stopid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_RuleDetail", sqlParams)

        End Function

        Public Function GetStop() As DataSet
            Dim sqlParams(4) As SqlParameter
            sqlParams(0) = New SqlParameter("@billtocustomerid", billtocustomerid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            sqlParams(2) = New SqlParameter("@branchid", branchid)
            sqlParams(3) = New SqlParameter("@mode", Mode)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDP_PendingStop", sqlParams)

        End Function
    End Class
End Namespace