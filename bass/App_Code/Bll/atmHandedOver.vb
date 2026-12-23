Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class atmHandedOver
        Inherits System.ComponentModel.Component
        Private _atmdetailid As Integer
        Private _atmid As Integer
        Private _atmnumber As String
        Private _customerid As Integer
        Private _customername As String
        Private _branchid As Integer
        Private _branchname As String
        Private _HandedOverDate As String
        Private _remarks As String
        Private _reasonid As Integer
        Private _reason As String
        Private _isapproved As String
        Private _approvedbyid As Integer
        Private _approvedon As String
        'Private _approvedbyname As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _isrejected As String
        Private _statusid As String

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
        Public Sub New(ByVal atmdetailid As Integer, ByVal atmid As Integer, ByVal atmnumber As String, ByVal customerid As Integer, ByVal customername As String, ByVal branchid As Integer, ByVal branchname As String, ByVal handedOverDate As String, ByVal remarks As String, ByVal reasonid As Integer, ByVal reason As String, ByVal isapproved As String, ByVal approvedbyid As Integer, ByVal approvedon As String, ByVal isrejected As String)
            _atmdetailid = atmdetailid
            _atmid = atmid
            _atmnumber = atmnumber
            _customerid = customerid
            _customername = customername
            _branchid = branchid
            _branchname = branchname
            _HandedOverDate = handedOverDate
            _remarks = remarks
            _reasonid = reasonid
            _reason = reason
            _isapproved = isapproved
            _approvedbyid = approvedbyid
            _approvedon = approvedon
            ' _approvedbyname = approvedbyname
            _isrejected = isrejected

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

        Public Property atmdetailid() As Integer
            Get
                Return _atmdetailid
            End Get
            Set(ByVal Value As Integer)
                _atmdetailid = Value
            End Set
        End Property
        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
            End Set
        End Property
        Public Property isrejected() As String
            Get
                Return _isrejected
            End Get
            Set(ByVal Value As String)
                _isrejected = Value
            End Set
        End Property
        Public Property atmnumber() As String
            Get
                Return _atmnumber
            End Get
            Set(ByVal Value As String)
                _atmnumber = Value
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

        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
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
        Public Property HandedOverDate() As String
            Get
                Return _HandedOverDate
            End Get
            Set(ByVal Value As String)
                _HandedOverDate = Value
            End Set
        End Property
        Public Property isapproved() As String
            Get
                Return _isapproved
            End Get
            Set(ByVal Value As String)
                _isapproved = Value
            End Set
        End Property
        Public Property approvedbyid() As Integer
            Get
                Return _approvedbyid
            End Get
            Set(ByVal Value As Integer)
                _approvedbyid = Value
            End Set
        End Property

        Public Property approvedon() As String
            Get
                Return _approvedon
            End Get
            Set(ByVal Value As String)
                _approvedon = Value
            End Set
        End Property
        'Public Property approvedbyname() As String
        '    Get
        '        Return _approvedbyname
        '    End Get
        '    Set(ByVal Value As String)
        '        _approvedbyname = Value
        '    End Set
        'End Property
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property
        Public Property reasonid() As Integer
            Get
                Return _reasonid
            End Get
            Set(ByVal Value As Integer)
                _reasonid = Value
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

        Public Property statusid() As String
            Get
                Return _statusid
            End Get
            Set(ByVal Value As String)
                _statusid = Value
            End Set
        End Property 'Query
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
        Public Function GetAtmInRSCount() As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@rundate", HandedOverDate)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAtmInRouteCount", sqlParams)
            sqlParams = Nothing
            Return RetValue
        End Function 'Save 
        Public Function GetAtmInRS() As SqlDataReader
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@rundate", HandedOverDate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAtmInRouteDS", sqlParams)
            sqlParams = Nothing
        End Function 'Save 
        Public Function GetAtmInRSComp() As SqlDataReader
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@rundate", HandedOverDate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAtmInRouteDSComp", sqlParams)
            sqlParams = Nothing
        End Function 'Save 
        Public Function GetAtmInRSCompCount() As Integer
            Dim rv
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@rundate", HandedOverDate)
            rv = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAtmInRouteDSCompCount", sqlParams)
            sqlParams = Nothing
            Return rv
        End Function 'Save 
        Public Function GetCBRnotDoneAtm() As DataSet
            Dim ds As New DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@rundate", HandedOverDate)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetCBRnotDoneDataForAtmHandOver", sqlParams)
            sqlParams = Nothing
            Return ds
        End Function 'Save 
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function Get_atmHandedOver() As AtmHandedOverCollection
            Dim SqlQuery As String = "select atmdetailid,atmid,atmnumber,cashbranchid,branchname,customerid,customername,handedoverdate,remarks,reasonid,reason,isapproved,isnull(approvedbyid,0) as approvedbyid,isnull(approvedon,'') as approvedon,isrejected  from V_AtmHandedOver  " & WhereClause & " " & OrderBy
            Return Fill_AtmHandedOver(GetDataReader(SqlQuery), False)
        End Function
        Public Function Get_atmHandedOver(ByVal isPopulated As Boolean) As AtmHandedOverCollection
            Dim SqlQuery As String = "select atmdetailid,atmid,atmnumber,cashbranchid,branchname,customerid,customername,handedoverdate,remarks,reasonid,reason,isapproved,isnull(approvedbyid,0) as approvedbyid,isnull(approvedon,'') as approvedon,isrejected  from V_AtmHandedOver  " & WhereClause & " " & OrderBy
            Return Fill_AtmHandedOver(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function Fill_AtmHandedOver(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmHandedOverCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmHandedOverCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New atmHandedOver(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New atmHandedOver(DataReader("atmdetailid"), DataReader("atmid"), DataReader("atmnumber"), DataReader("customerid"), DataReader("customername"), DataReader("cashbranchid"), DataReader("branchname"), DataReader("handedoverdate"), DataReader("remarks"), DataReader("reasonid"), DataReader("reason"), DataReader("isapproved"), DataReader("approvedbyid"), DataReader("approvedon"), DataReader("isrejected")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Public Function Save() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim statusidHandover As Integer = ConfigurationManager.AppSettings("HandedOver")
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@statusid", statusidHandover)
            sqlParams(2) = New SqlParameter("@handoverdate", HandedOverDate)
            sqlParams(3) = New SqlParameter("@isapproved", isapproved)
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@reasonid", reasonid)
            sqlParams(6) = New SqlParameter("@addedby", AddedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertATMHandOver", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save      
        Public Function ApproveATM() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmdetailid", atmdetailid)
            sqlParams(1) = New SqlParameter("@remarks", remarks)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ApproveATM", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Approve

        Public Function Edit() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@atmdetailid", atmdetailid)
            sqlParams(1) = New SqlParameter("@atmid", atmid)
            sqlParams(2) = New SqlParameter("@statusid", statusid)
            sqlParams(3) = New SqlParameter("@handedoverdate", HandedOverDate)
            sqlParams(4) = New SqlParameter("@isapproved", isapproved)
            sqlParams(5) = New SqlParameter("@approvedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@reasonid", reasonid)
            sqlParams(7) = New SqlParameter("@remarks", remarks)
            sqlParams(8) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(9) = New SqlParameter("@isrejected", isrejected)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAtmHandOver", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Approve


        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmdetailid", atmdetailid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "Sp_CancelAtm", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Delete

        Public Function GetRouteSheetAtmDetails() As DataSet
            Dim ds As New DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@handoverdate", HandedOverDate)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckAtmEntryForHandover", sqlParams)
            sqlParams = Nothing
            Return ds
        End Function 'Save 

        Public Function GetRouteSheetAtmLockDetails() As DataSet
            Dim ds As New DataSet
            Dim sqlParams(2) As SqlParameter
            sqlParams(0) = New SqlParameter("@atmid", atmid)
            sqlParams(1) = New SqlParameter("@handoverdate", HandedOverDate)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckAtmLockEntryForHandover", sqlParams)
            sqlParams = Nothing
            Return ds
        End Function 'Save 
        Public Function DeleteATmFromRoute(ByVal rundate As Date, ByVal dailyrunatmid As Integer, ByVal dailyrunid As String, ByVal deletedby As Integer, ByVal delremarks As String) As Integer

            Dim sqlparams(6) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@atmid", atmid)
            sqlparams(1) = New SqlParameter("@rundate", rundate)
            sqlparams(2) = New SqlParameter("@dailyrunatmid", dailyrunatmid)
            sqlparams(3) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(4) = New SqlParameter("@deletedby", deletedby)
            sqlparams(5) = New SqlParameter("@remarks", delremarks)
            sqlparams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_HandoverAtmDeleteFromRoute", sqlparams)
            retvalue = sqlparams(6).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Delete
    End Class
End Namespace
