Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class CompanyGST
        Inherits System.ComponentModel.Component

        Private _Companyname As String
        Private _companyid As Integer
        Private _stateid As Integer
        Private _statecode As String
        Private _statename As String
        Private _address As String
        Private _PAN As String
        Private _GSTIN As String
        Private _BANK As String
        Private _Rating As String
        Private _bankname As String
        Private _bankaddress As String
        Private _ifsc As String
        Private _query As String
        Private _orderby As String
        Private _where As String

       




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
        Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String, ByVal address As String, ByVal cityid As Integer, ByVal citycode As String, ByVal cityname As String, ByVal stateid As Integer, ByVal statecode As String, ByVal statename As String, ByVal countryid As Integer, ByVal countrycode As String, ByVal countryname As String, ByVal zoneid As Integer, ByVal pincode As String, ByVal telephone As String, ByVal mobile As String, ByVal remarks As String, ByVal fax As String)
            '_billtocustomerid = billtocustomerid
            '_billtocustomer = billtocustomer
            '_address = address
            '_cityid = cityid
            '_citycode = citycode
            '_cityname = cityname
            '_stateid = stateid
            '_statecode = statecode
            '_statename = statename
            '_countryid = countryid
            '_countrycode = countrycode
            '_countryname = countryname
            '_zoneid = zoneid

            '_pincode = pincode
            '_telephone = telephone
            '_mobile = mobile

            '_remarks = remarks
            '_fax = fax
        End Sub
        Public Sub New(ByVal billtocustomerid As Integer, ByVal billtocustomer As String)
            '_billtocustomerid = billtocustomerid
            '_billtocustomer = billtocustomer
        End Sub
        Public Sub New(ByVal billtocustomerid As Integer)
            '  _billtocustomerid = billtocustomerid

        End Sub
        Public Sub New(ByVal employeeid As Integer, ByVal fname As String, ByVal branchid As String)
            '_employeeid = employeeid
            '_fname = fname
            '_branchid = branchid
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


        Public Sub New(ByVal customerid As Integer, ByVal companyname As String, ByVal stateid As Integer, ByVal address As String, ByVal pan As String, ByVal gstin As String, ByVal rating As String, ByVal bank As String, ByVal bankname As String, ByVal bankadd As String, ByVal ifsc As String)
            _Companyname = companyname
            _stateid = stateid

            _address = address
            _PAN = pan
            _GSTIN = gstin
            _BANK = bank
            _Rating = rating
            _bankname = bankname
            _bankaddress = bankadd
            _ifsc = ifsc
        End Sub

#End Region


        Public Property BankName() As String
            Get
                Return _bankname
            End Get
            Set(ByVal Value As String)
                _bankname = Value
            End Set
        End Property

        Public Property BankAddress() As String
            Get
                Return _bankaddress
            End Get
            Set(ByVal Value As String)
                _bankaddress = Value
            End Set
        End Property

        Public Property IFSCCODE() As String
            Get
                Return _ifsc
            End Get
            Set(ByVal Value As String)
                _ifsc = Value
            End Set
        End Property

        Public Property Companyname() As String
            Get
                Return _Companyname
            End Get
            Set(ByVal Value As String)
                _Companyname = Value
            End Set
        End Property

        Public Property Stateid() As Integer
            Get
                Return _stateid
            End Get
            Set(ByVal Value As Integer)
                _stateid = Value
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
         
        
         
         
         
         
        Public Property statecode() As String
            Get
                Return _statecode
            End Get
            Set(ByVal Value As String)
                _statecode = Value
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
         
         
         
        Public Property panno() As String
            Get
                Return _PAN

            End Get
            Set(ByVal Value As String)
                _PAN = Value
            End Set
        End Property
        Public Property gstinno() As String
            Get
                Return _GSTIN
            End Get
            Set(ByVal Value As String)
                _GSTIN = Value
            End Set
        End Property
         
        Public Property bank() As String
            Get
                Return _BANK
            End Get
            Set(ByVal Value As String)
                _BANK = Value
            End Set
        End Property
        Public Property rating() As String
            Get
                Return _Rating
            End Get
            Set(ByVal Value As String)
                _Rating = Value
            End Set
        End Property
        Public Property companyid() As Integer
            Get
                Return _companyid
            End Get
            Set(ByVal Value As Integer)
                _companyid = Value
            End Set
        End Property
         
          'remarks
         
         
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
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common 'BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
         
         
        'Public Function GetBillToCustomerForBranch() As DataSet
        '    Dim sqlParams(0) As SqlParameter
        '    sqlParams(0) = New SqlParameter("@branchid", branchid)
        '    Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetBillToCustomerForBranch", sqlParams)
        'End Function
        Public Function GetData(ByVal isPopulated As Boolean) As DataTable
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            If WhereClause.Length = 0 Then

                WhereClause = " isdeleted=0"
            Else
                WhereClause = WhereClause & " and  isdeleted=0"
            End If

            Dim SqlQuery As String = " select COMP.CompanyId ,Comp.AccountNo ,Comp.Address ,comp.GSTComplianceRating ,comp.PAN ,comp.GSTIN ,comp.PAN ,comp.CompanyName, comp.stateid,StateM.statename  from T_CompanyGSTDetails COMP join   BAMDB.dbo.GST_StateMaster  StateM on StateM.stateid=comp.Stateid Where " & WhereClause & OrderBy
            Dim dt As New DataTable
            Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Using connection As New SqlConnection(ConnectionString)
                Dim dataAdapter As New SqlDataAdapter(Query, connection)
                dataAdapter.SelectCommand.CommandType = CommandType.Text
                dataAdapter.SelectCommand.CommandText = SqlQuery
                dataAdapter.Fill(dt)
                ' Dim dr As DataRow = dt.NewRow
                '  dr.Item(0) = "0"
                '  dr.Item(1) = "Select"

                '  dt.Rows.InsertAt(dr, 0)

            End Using
            Return dt
        End Function
        Public Function GetselectedData(ByVal companyid As Integer, ByVal stateid As Integer) As DataTable
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "SP_GETCompanyGST"
            Dim dt As New DataTable
            Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Using connection As New SqlConnection(ConnectionString)

                Dim cmd As New SqlCommand(SqlQuery, connection)
                Dim dataAdapter As New SqlDataAdapter(cmd)
                dataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure
                dataAdapter.SelectCommand.CommandText = SqlQuery
                cmd.Parameters.AddWithValue("@companyid", companyid)
                cmd.Parameters.AddWithValue("@stateid", stateid)
                

                dataAdapter.Fill(dt)
                ' Dim dr As DataRow = dt.NewRow
                '  dr.Item(0) = "0"
                '  dr.Item(1) = "Select"

                '  dt.Rows.InsertAt(dr, 0)

            End Using
            Return dt
        End Function

        Public Function GetselectedstateData(ByVal companyname As String, ByVal stateid As Integer) As DataTable
            'Dim SqlQuery As String = "select billtocustomerid,billtocustomer,address,cityid,citycode,cityname,stateid,statecode,statename,countryid,countrycode,countryname,zoneid,pincode,phone,mobile,remarks,fax from V_BillToCustomer " & WhereClause & OrderBy
            Dim SqlQuery As String = "SP_GETCompanyStateGST"
            Dim dt As New DataTable
            Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Using connection As New SqlConnection(ConnectionString)

                Dim cmd As New SqlCommand(SqlQuery, connection)
                Dim dataAdapter As New SqlDataAdapter(cmd)
                dataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure
                dataAdapter.SelectCommand.CommandText = SqlQuery
                cmd.Parameters.AddWithValue("@companyname", companyname)
                cmd.Parameters.AddWithValue("@stateid", stateid)


                dataAdapter.Fill(dt)
                ' Dim dr As DataRow = dt.NewRow
                '  dr.Item(0) = "0"
                '  dr.Item(1) = "Select"

                '  dt.Rows.InsertAt(dr, 0)

            End Using
            Return dt
        End Function
         
         
         
       
         
         

         
         

         
         
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
          'Fillnetwork

          'Fillnetwork

          'Fillnetwork
          'Fillnetwork
          'Fillnetwork

        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(0) = New SqlParameter("@companyname", Companyname)
            sqlParams(1) = New SqlParameter("@address", address)
            sqlParams(2) = New SqlParameter("@stateid", Stateid)
            sqlParams(3) = New SqlParameter("@pan", panno)
            sqlParams(4) = New SqlParameter("@gstin", gstinno)

            sqlParams(5) = New SqlParameter("@bank", bank)
            sqlParams(6) = New SqlParameter("@ComplianceRating", rating)

            sqlParams(7) = New SqlParameter("@bankname", BankName)
            sqlParams(8) = New SqlParameter("@bankaddress", BankAddress)
            sqlParams(9) = New SqlParameter("@ifsc", IFSCCODE)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertCompanyGST", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(12) As SqlParameter
            Dim RetValue As Integer
            ' sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(0) = New SqlParameter("@companyname", Companyname)
            sqlParams(1) = New SqlParameter("@address", address)
            sqlParams(2) = New SqlParameter("@stateid", Stateid)
            sqlParams(3) = New SqlParameter("@pan", panno)
            sqlParams(4) = New SqlParameter("@gstin", gstinno)

            sqlParams(5) = New SqlParameter("@bank", bank)
            sqlParams(6) = New SqlParameter("@ComplianceRating", _Rating)
            sqlParams(7) = New SqlParameter("@companyid", companyid)
            sqlParams(8) = New SqlParameter("@bankname", BankName)
            sqlParams(9) = New SqlParameter("@bankaddress", BankAddress)
            sqlParams(10) = New SqlParameter("@ifsc", IFSCCODE)
            sqlParams(11) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateCompanyGST", sqlParams)
            RetValue = sqlParams(11).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@companyid", companyid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteCompanyGST", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

        Public Function GetBillToCustomerDetailinfo(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode,branchid from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetServiceCustomerDetailinfo(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetServiceCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
      
        Public Function GetIACCustomer(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct customerid AS customerid, customername as customername from V_IACStopMaster " & WhereClause & OrderBy
            Return FillV_GetServiceCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function FillV_GetServiceCustomerDetailinfo(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("customerid"), DataReader("customername")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Public Function GetBillToCustomerDetailinfo1(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_CDPBillToCustomer " & WhereClause & OrderBy
            Return FillV_GetBillToCustomerDetailinfo(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function FillV_GetBillToCustomerDetailinfo(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("customerid"), DataReader("customername"), DataReader("billtocustomerid"), DataReader("BillToCustomer"), DataReader("customercode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        ''added by abhishek pandey
        Public Function GetBillToCustomer(ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim SqlQuery As String = "Select distinct servicecustomerid, ServiceCustomer as customername,billtocustomerid,billtocustomer,customercode from V_BillToCustomerDetail " & WhereClause & OrderBy
            Return FillV_GetBillToCustomer(GetDataReader(SqlQuery), isPopulated)
        End Function

        Public Function FillV_GetBillToCustomer(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As BillToCustDtColloection
            Dim itmList As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New BiilToCust(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New BiilToCust(DataReader("servicecustomerid"), DataReader("customername"), DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("customercode")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function

    End Class
    
     
End Namespace
