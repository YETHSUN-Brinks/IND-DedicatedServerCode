Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class GST_BilltoCust
        Inherits System.ComponentModel.Component
        Private _billtocustomerid As Integer
        Private _billtocustomer As String
        Private _StateID As Integer
        Private _StateName As String
        Private _GSTIN As String
        Private _Address As String
        Private _PAN As String
        Private _BANKDetails As String
        Private _GSTRegister As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _WhereClause As Integer
        Private _BankName As String
        Private _AccountNo As String
        Private _IFSCCd As String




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
        Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String, ByVal statename As String, ByVal address As String, ByVal GSTIN As String, ByVal PAN As String, ByVal BANKDetails As String, ByVal GSTRegister As String, ByVal StateID As Integer, ByVal BankName As String, ByVal AccountNo As String, ByVal IFSCCd As String)
            _billtocustomerid = billtocustomerid
            _billtocustomer = billtocustomer

            _StateName = statename
            _Address = address
            _GSTIN = GSTIN
            _PAN = PAN

            _BANKDetails = BANKDetails

            _GSTRegister = GSTRegister
            _StateID = StateID
            _BankName = BankName
            _AccountNo = AccountNo
            _IFSCCd = IFSCCd


        End Sub




        'Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String)

        '    _billtocustomerid = billtocustomerid
        '    _billtocustomer = billtocustomer
        'End Sub

     
        Sub New(ByVal stateid As Integer, ByVal statename As String)

            _StateName = statename

            _StateID = stateid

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

#End Region


        Public Property query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
            End Set
        End Property

        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property
        Public Property orderby() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property
        Public Property billtocustomerid() As String
            Get
                Return _billtocustomerid
            End Get
            Set(ByVal Value As String)
                _billtocustomerid = Value
            End Set
        End Property
        Public Property billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal Value As String)
                _billtocustomer = Value
            End Set
        End Property

        Public Property StateName() As String
            Get
                Return _StateName
            End Get
            Set(ByVal Value As String)
                _StateName = Value
            End Set
        End Property


        Public Property GSTIN() As String
            Get
                Return _GSTIN
            End Get
            Set(ByVal Value As String)
                _GSTIN = Value
            End Set
        End Property
        Public Property Address() As String
            Get
                Return _Address
            End Get
            Set(ByVal Value As String)
                _Address = Value
            End Set
        End Property

        Public Property PAN() As String
            Get
                Return _PAN
            End Get
            Set(ByVal Value As String)
                _PAN = Value
            End Set
        End Property

        Public Property BANKDetails() As String
            Get
                Return _BANKDetails
            End Get
            Set(ByVal Value As String)
                _BANKDetails = Value
            End Set
        End Property
        Public Property GSTRegister() As String
            Get
                Return _GSTRegister
            End Get
            Set(ByVal Value As String)
                _GSTRegister = Value
            End Set
        End Property
        Public Property StateID() As String
            Get
                Return _StateID
            End Get
            Set(ByVal Value As String)
                _StateID = Value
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
        Public Property BankName() As String
            Get
                Return _BankName
            End Get
            Set(ByVal Value As String)
                _BankName = Value
            End Set
        End Property

        Public Property AccountNo() As String
            Get
                Return _AccountNo
            End Get
            Set(ByVal Value As String)
                _AccountNo = Value
            End Set
        End Property
        Public Property IFSCCd() As String
            Get
                Return _IFSCCd
            End Get
            Set(ByVal Value As String)
                _IFSCCd = Value
            End Set
        End Property
      

        'Required by the Component Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Component Designer
        'It can be modified using the Component Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common 'BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function GetCitstate(ByVal isPopulated As Boolean) As GST_BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select stateid,statename+'-'+statecode statename from BAMDB.[dbo].[GST_StateMaster] " & WhereClause & orderby

            Return Fillstate(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function GetCustomerName(ByVal isPopulated As Boolean) As GST_BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select billtocustomerid,billtocustomer from [dbo].[T_BillToCustomer] "

            Return fillCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function GETCustomer(ByVal isPopulated As Boolean) As GST_BiilToCustomerCollection
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "select BilltoCustId billtocustomerid , billtoCustomer,StateName statename,BankAddress address,GSTIN,PAN,BankDetails,GSTIN,PAN,GSTRegister ,StateId StateID,isnull(BankName,'')BankName,isnull(AccountNo,'')AccountNo,isnull(IFSCCd,'')IFSCCd from T_GSTBillToCustomer" & WhereClause '& orderby

            Return FillCitCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function FillCitCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As GST_BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.GST_BiilToCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New GST_BilltoCust(Nothing, Nothing, "--select --", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            '(New GST_BilltoCust(Nothing, Nothing, "--select --", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New GST_BilltoCust(DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("statename"), DataReader("address"), DataReader("GSTIN"), DataReader("PAN"), DataReader("BANKDetails"), DataReader("GSTRegister"), DataReader("StateID"), DataReader("BankName"), DataReader("AccountNo"), DataReader("IFSCCd")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork

        Private Function fillCustomer(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As GST_BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.GST_BiilToCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New GST_BilltoCust(Nothing, "--select --", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            '(New GST_BilltoCust(Nothing, Nothing, "--select --", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New GST_BilltoCust(DataReader("billtocustomerid"), DataReader("billtocustomer"), Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork

        Private Function Fillstate(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As GST_BiilToCustomerCollection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.GST_BiilToCustomerCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New GST_BilltoCust(Nothing, "--select --"))
            '(New GST_BilltoCust(Nothing, Nothing, "--select --", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New GST_BilltoCust(DataReader("stateid"), DataReader("statename")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillnetwork
        Public Function Save() As Integer

            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(0) = New SqlParameter("@billtocustomer", billtocustomer)
            sqlParams(1) = New SqlParameter("@address", Address)
            sqlParams(2) = New SqlParameter("@StateName", StateName)
            sqlParams(3) = New SqlParameter("@GSTIN", GSTIN)

            sqlParams(4) = New SqlParameter("@PAN", PAN)
            sqlParams(5) = New SqlParameter("@BANKDetails", BANKDetails)
            sqlParams(6) = New SqlParameter("@GSTRegister", GSTRegister)
            sqlParams(7) = New SqlParameter("@stateid", StateID)
            sqlParams(8) = New SqlParameter("@Action", "I")
            sqlParams(9) = New SqlParameter("@BilltoCustId", billtocustomerid)
            sqlParams(10) = New SqlParameter("@BankName", BankName)
            sqlParams(11) = New SqlParameter("@AccountNo", AccountNo)
            sqlParams(12) = New SqlParameter("@IFSCCd", IFSCCd)
            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_GSTBillTOCustomer", sqlParams)
            RetValue = sqlParams(13).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(0) = New SqlParameter("@billtocustomer", billtocustomer)
            sqlParams(1) = New SqlParameter("@address", Address)
            sqlParams(2) = New SqlParameter("@StateName", StateName)
            sqlParams(3) = New SqlParameter("@GSTIN", GSTIN)
            sqlParams(4) = New SqlParameter("@PAN", PAN)
            sqlParams(5) = New SqlParameter("@BANKDetails", BANKDetails)
            sqlParams(6) = New SqlParameter("@GSTRegister", GSTRegister)
            sqlParams(7) = New SqlParameter("@stateid", StateID)
            sqlParams(8) = New SqlParameter("@Action", "E")
            sqlParams(9) = New SqlParameter("@BilltoCustId", billtocustomerid)
            sqlParams(10) = New SqlParameter("@BankName", BankName)
            sqlParams(11) = New SqlParameter("@AccountNo", AccountNo)
            sqlParams(12) = New SqlParameter("@IFSCCd", IFSCCd)
            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_GSTBillTOCustomer", sqlParams)
            RetValue = sqlParams(13).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Delete() As Integer

            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(0) = New SqlParameter("@billtocustomer", billtocustomer)
            sqlParams(1) = New SqlParameter("@address", Address)
            sqlParams(2) = New SqlParameter("@StateName", StateName)
            sqlParams(3) = New SqlParameter("@GSTIN", GSTIN)
            sqlParams(4) = New SqlParameter("@PAN", PAN)
            sqlParams(5) = New SqlParameter("@BANKDetails", BANKDetails)
            sqlParams(6) = New SqlParameter("@GSTRegister", GSTRegister)
            sqlParams(7) = New SqlParameter("@stateid", StateID)
            sqlParams(8) = New SqlParameter("@Action", "D")
            sqlParams(9) = New SqlParameter("@BilltoCustId", billtocustomerid)
            sqlParams(10) = New SqlParameter("@BankName", BankName)
            sqlParams(11) = New SqlParameter("@AccountNo", AccountNo)
            sqlParams(12) = New SqlParameter("@IFSCCd", IFSCCd)

            sqlParams(13) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_GSTBillTOCustomer", sqlParams)
            RetValue = sqlParams(13).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

     
       
    End Class
End Namespace
