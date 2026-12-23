Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AtmTransfer
        Inherits System.ComponentModel.Component

        Private _atmtransferid As Integer
        Private _cashbranchid As Integer
        Private _frombranchname As String
        Private _tobranchid As Integer
        Private _tobranchname As String
        Private _oldatmid As Integer
        Private _oldatmnumber As String
        Private _newatmid As Integer
        Private _newatmnumber As String
        Private _reason As String
        Private _transferdate As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _isapproved As Integer
        Private _branchidfrom As Integer
        Private _branchidto As Integer
        Private _reasonid As Integer
        Private _customerid As Integer
        Private _customername As String
        Private _isrejected As String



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
        Public Sub New(ByVal atmtransferid As Integer, ByVal cashbranchid As Integer, ByVal frombranchname As String, ByVal tobranchid As Integer, ByVal tobranchname As String, ByVal oldatmid As Integer, ByVal oldatmnumber As String, ByVal newatmnumber As String, ByVal transferdate As String, ByVal remarks As String, ByVal customerid As Integer, ByVal customername As String, ByVal reasonid As Integer, ByVal isapproved As Integer, ByVal isrejected As String, ByVal reason As String)
            _atmtransferid = atmtransferid
            _cashbranchid = cashbranchid
            _frombranchname = frombranchname
            _tobranchid = tobranchid
            _tobranchname = tobranchname
            _oldatmid = oldatmid
            _oldatmnumber = oldatmnumber
            '_newatmid = newatmid
            _newatmnumber = newatmnumber
            _transferdate = transferdate
            _remarks = remarks
            _customerid = customerid
            _customername = customername
            _reasonid = reasonid
            _isapproved = isapproved
            _isrejected = isrejected
            _reason = reason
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

        Public Property atmtransferid() As Integer
            Get
                Return _atmtransferid
            End Get
            Set(ByVal Value As Integer)
                _atmtransferid = Value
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

        Public Property cashbranchid() As Integer
            Get
                Return _cashbranchid
            End Get
            Set(ByVal Value As Integer)
                _cashbranchid = Value
            End Set
        End Property

        Public Property frombranchname() As String
            Get
                Return _frombranchname
            End Get
            Set(ByVal Value As String)
                _frombranchname = Value
            End Set
        End Property

        Public Property tobranchid() As Integer
            Get
                Return _tobranchid
            End Get
            Set(ByVal Value As Integer)
                _tobranchid = Value
            End Set
        End Property

        Public Property tobranchname() As String
            Get
                Return _tobranchname
            End Get
            Set(ByVal Value As String)
                _tobranchname = Value
            End Set
        End Property

        Public Property oldatmid() As Integer
            Get
                Return _oldatmid
            End Get
            Set(ByVal Value As Integer)
                _oldatmid = Value
            End Set
        End Property

        Public Property oldatmnumber() As String
            Get
                Return _oldatmnumber
            End Get
            Set(ByVal Value As String)
                _oldatmnumber = Value
            End Set
        End Property
        Public Property reason() As String
            Get
                Return _reason
            End Get
            Set(ByVal Value As String)
                _reason = Value
            End Set
        End Property

        Public Property newatmid() As Integer
            Get
                Return _newatmid
            End Get
            Set(ByVal Value As Integer)
                _newatmid = Value
            End Set
        End Property

        Public Property newatmnumber() As String
            Get
                Return _newatmnumber
            End Get
            Set(ByVal Value As String)
                _newatmnumber = Value
            End Set
        End Property

        Public Property transferdate() As String
            Get
                Return _transferdate
            End Get
            Set(ByVal Value As String)
                _transferdate = Value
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

        Public Property isrejected() As String
            Get
                Return _isrejected
            End Get
            Set(ByVal Value As String)
                _isrejected = Value
            End Set
        End Property 'Remarks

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
        Public Property isapproved() As Integer
            Get
                Return _isapproved
            End Get
            Set(ByVal Value As Integer)
                _isapproved = Value
            End Set
        End Property 'WhereClause
        Public Property branchidfrom() As Integer
            Get
                Return _branchidfrom
            End Get
            Set(ByVal Value As Integer)
                _branchidfrom = Value
            End Set
        End Property 'WhereClause
        Public Property branchidto() As Integer
            Get
                Return _branchidto
            End Get
            Set(ByVal Value As Integer)
                _branchidto = Value
            End Set
        End Property 'WhereClause
        Public Property reasonid() As Integer
            Get
                Return _reasonid
            End Get
            Set(ByVal Value As Integer)
                _reasonid = Value
            End Set
        End Property 'WhereClause

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function Get_AtmTransfer() As Collections.AtmTransferCollection
            Dim SqlQuery As String = "Select atmtransferid,cashbranchid,frombranchname,tobranchid,tobranchname,oldatmid,oldatmnumber,newatmnumber,transferdate,remarks,customerid,customername,reasonid,isapproved,isrejected,reason  from V_AtmTransfer " & WhereClause & OrderBy
            Return Fill_AtmTransfer(GetDataReader(SqlQuery), False)
        End Function

        Public Function Get_AtmTransfer(ByVal isPopulated As Boolean) As AtmTransferCollection
            Dim SqlQuery As String = "Select atmtransferid,cashbranchid,frombranchname,tobranchid,tobranchname,oldatmid,oldatmnumber,newatmnumber,transferdate,remarks,customerid,customername,reasonid,isapproved,isrejected,reason  from V_AtmTransfer " & WhereClause & OrderBy
            Return Fill_AtmTransfer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        Public Function GetEditAtmTransfer() As OnHoldAtmCollection
            'Dim SqlQuery As String = "select atmid,atmnumber from V_onholdatm  " & WhereClause & " " & OrderBy
            Dim SqlQuery As String = "select atmid,atmnumber from V_GetAtmForEditTransfer  " & WhereClause & " " & OrderBy
            Return Fill_EditTransfer(GetDataReader(SqlQuery), True)
        End Function
        Public Function GetTransferAtm() As OnHoldAtmCollection
            'Dim SqlQuery As String = "select atmid,atmnumber from V_onholdatm  " & WhereClause & " " & OrderBy
            Dim SqlQuery As String = "select atmid,atmnumber from V_GetAtmForTransfer  " & WhereClause & " " & OrderBy
            Return Fill_EditTransfer(GetDataReader(SqlQuery), True)
        End Function
        Public Function Fill_EditTransfer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As OnHoldAtmCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.OnHoldAtmCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New OnHoldAtm(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New OnHoldAtm(DataReader("atmid"), DataReader("atmnumber")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function Fill_AtmTransfer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmTransferCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmTransferCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmTransfer(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmTransfer(DataReader("atmtransferid"), DataReader("cashbranchid"), DataReader("frombranchname"), DataReader("tobranchid"), DataReader("tobranchname"), DataReader("oldatmid"), DataReader("oldatmnumber"), DataReader("newatmnumber"), DataReader("transferdate"), DataReader("remarks"), DataReader("customerid"), DataReader("customername"), DataReader("reasonid"), DataReader("isapproved"), DataReader("isrejected"), DataReader("reason")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@frombranchid", branchidfrom)
            sqlParams(1) = New SqlParameter("@tobranchid ", branchidto)
            sqlParams(2) = New SqlParameter("@oldatmid", oldatmid)
            sqlParams(3) = New SqlParameter("@newatmnumber ", newatmnumber)
            sqlParams(4) = New SqlParameter("@transferdate", transferdate)
            sqlParams(5) = New SqlParameter("@reasonid", reasonid)
            sqlParams(6) = New SqlParameter("@remarks", Remarks)
            sqlParams(7) = New SqlParameter("@isapproved", isapproved)
            sqlParams(8) = New SqlParameter("@addedby", AddedBy)
            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAtmTransfer", sqlParams)
            RetValue = sqlParams(9).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim statusid As String = ConfigurationManager.AppSettings("Transfer")
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@atmtransferid", atmtransferid)
            sqlParams(1) = New SqlParameter("@frombranchid", branchidfrom)
            sqlParams(2) = New SqlParameter("@tobranchid", branchidto)
            sqlParams(3) = New SqlParameter("@oldatmid", oldatmid)
            sqlParams(4) = New SqlParameter("@newatmnumber", newatmnumber)
            sqlParams(5) = New SqlParameter("@transferdate", transferdate)
            sqlParams(6) = New SqlParameter("@reasonid", reasonid)
            sqlParams(7) = New SqlParameter("@isapproved", isapproved)
            sqlParams(8) = New SqlParameter("@isrejected", isrejected)
            sqlParams(9) = New SqlParameter("@remarks", Remarks)
            sqlParams(10) = New SqlParameter("@modifiedby", AddedBy)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAtmTransfer", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Approve
        Public Function ApproveATM() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmtransferid", atmtransferid)
            sqlParams(1) = New SqlParameter("@oldatmid", oldatmid)
            sqlParams(2) = New SqlParameter("@remarks", Remarks)
            sqlParams(3) = New SqlParameter("@addedby", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ApproveATMTR", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        'Public Function Delete() As Integer
        '     
        '    Dim sqlparams(1) As SqlParameter
        '    Dim retvalue As Integer
        '    sqlparams(0) = New SqlParameter("@cellularid", cellularId)
        '    sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        '    BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCellularMaster", sqlparams)
        '    retvalue = sqlparams(1).Value
        '     
        '    sqlparams = Nothing
        '    Return retvalue
        'End Function
    End Class


End Namespace
