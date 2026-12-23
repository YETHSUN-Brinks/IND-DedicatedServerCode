Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class StopListing
        Inherits System.ComponentModel.Component

        Private _cdpid As String
        Private _Reason As String
        Private _stopid As Integer
        Private _stopdesc As String
        Private _stopname As String
        Private _customerunid As String
        Private _branchname As String
        Private _customername As String
        Private _customerid As Integer
        Private _branchid As String
        Private _pickupdate As String
        Private _depslipno As String
        Private _sealno As String
        Private _totalamtpc As String
        Private _totalamtds As String
        Private _remarks As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _dealercode As String
        Private _isattended As Integer
        Private _reasonid As Integer
        Private _billtocustomerid As Integer
        Private _routeid As Integer
        Private _dailyrunstopid As Integer
        Private _addedon As String
        Private _sourceid As Integer
        Private _isclose As Integer
        Private _PhotoID As Integer
        Private _cdpdisid As String
        Private _stoptypeID As Integer
        Private _pending As Integer
        Private _descripAmt As Integer
        Private _stoptype As String
        Private _Operator1 As String
        Private _branchdayend As Integer
        Private _Active As String
		Private _fromdate As String
		Private _todate As String
        Public Property branchdayend() As Integer
            Get
                Return _branchdayend
            End Get
            Set(ByVal value As Integer)
                _branchdayend = value
            End Set
        End Property
        Private _statusid As Integer
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal value As Integer)
                _statusid = value
            End Set
        End Property
        Private _entryfrom As String
        Public Property entryfrom() As String
            Get
                Return _entryfrom
            End Get
            Set(ByVal value As String)
                _entryfrom = value
            End Set
        End Property

        Public Property Active() As String
            Get
                Return _Active
            End Get
            Set(ByVal value As String)
                _Active = value
            End Set
        End Property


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

        Public Sub New(ByVal cdpid As String, ByVal stopid As Integer, ByVal stopdesc As String, ByVal stopname As String, ByVal branchname As String, ByVal customerunid As String, ByVal customername As String, ByVal customerid As Integer, ByVal branchid As String, ByVal pickupdate As String, ByVal TotalAmtDS As String, ByVal TotalAmtPC As String, ByVal depslipno As String, ByVal sealno As String, ByVal dealercode As String, ByVal isattended As Integer, ByVal reasonid As Integer, ByVal billtocustomerid As Integer, ByVal routeid As Integer, ByVal dailyrunstopid As Integer, ByVal addedon As String, ByVal sourceid As Integer, ByVal isclose As Integer, ByVal PhotoID As Integer, ByVal stoptypeid As Integer, ByVal pending As Integer, ByVal discrepamt As Integer, ByVal stoptype As String, ByVal Operator1 As String, ByVal branchdayend As Integer, ByVal statusid As Integer, ByVal entryfrom As String, ByVal Active As String)
            _cdpid = cdpid
            _stopid = stopid
            _stopdesc = stopdesc
            _stopname = stopname
            _customername = customername
            _customerunid = customerunid
            _branchname = branchname
            _customerid = customerid
            _branchid = branchid
            _pickupdate = pickupdate
            _totalamtds = TotalAmtDS
            _totalamtpc = TotalAmtPC
            _depslipno = depslipno
            _sealno = sealno
            _dealercode = dealercode
            _isattended = isattended
            _reasonid = reasonid
            _billtocustomerid = billtocustomerid
            _routeid = routeid
            _dailyrunstopid = dailyrunstopid
            _addedon = addedon
            _sourceid = sourceid
            _isclose = isclose
            _PhotoID = PhotoID

            _stoptypeID = stoptypeid
            _pending = pending
            _descripAmt = discrepamt
            _stoptype = stoptype
            _Operator1 = Operator1
            _branchdayend = branchdayend
            _statusid = statusid
            _entryfrom = entryfrom
            _Active = Active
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


        Public Property cdpdisid() As String
            Get
                Return _cdpdisid
            End Get
            Set(ByVal Value As String)
                _cdpdisid = Value
            End Set
        End Property

        Public Property stoptypeID() As Integer
            Get
                Return _stoptypeID
            End Get
            Set(ByVal Value As Integer)
                _stoptypeID = Value
            End Set
        End Property

        Public Property pending() As Integer
            Get
                Return _pending
            End Get
            Set(ByVal Value As Integer)
                _pending = Value
            End Set
        End Property

        Public Property descripAmt() As Integer
            Get
                Return _descripAmt
            End Get
            Set(ByVal Value As Integer)
                _descripAmt = Value
            End Set
        End Property

        Public Property stoptype() As String
            Get
                Return _stoptype
            End Get
            Set(ByVal Value As String)
                _stoptype = Value
            End Set
        End Property



        Public Property Operator1() As String
            Get
                Return _Operator1
            End Get
            Set(ByVal Value As String)
                _Operator1 = Value
            End Set
        End Property


        Public Property PhotoID() As Integer
            Get
                Return _PhotoID
            End Get
            Set(ByVal Value As Integer)
                _PhotoID = Value
            End Set
        End Property

        Public Property isclose() As Integer
            Get
                Return _isclose
            End Get
            Set(ByVal Value As Integer)
                _isclose = Value
            End Set
        End Property

        Public Property dealercode() As String
            Get
                Return _dealercode
            End Get
            Set(ByVal Value As String)
                _dealercode = Value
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
        Public Property totalamtpc() As String
            Get
                Return _totalamtpc
            End Get
            Set(ByVal Value As String)
                _totalamtpc = Value
            End Set
        End Property
        Public Property totalamtds() As String
            Get
                Return _totalamtds
            End Get
            Set(ByVal Value As String)
                _totalamtds = Value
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
        Public Property Reason() As String
            Get
                Return _Reason
            End Get
            Set(ByVal Value As String)
                _Reason = Value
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

        Public Property customerid() As String
            Get
                Return _customerid
            End Get
            Set(ByVal Value As String)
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
        Public Property isAttended() As Integer
            Get
                Return _isattended
            End Get
            Set(ByVal Value As Integer)
                _isattended = Value
            End Set
        End Property
        Public Property ReasonId() As Integer
            Get
                Return _reasonid
            End Get
            Set(ByVal Value As Integer)
                _reasonid = Value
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
        Public Property routeid() As Integer
            Get
                Return _routeid
            End Get
            Set(ByVal Value As Integer)
                _routeid = Value
            End Set
        End Property
        Public Property dailyrunstopid() As Integer
            Get
                Return _dailyrunstopid
            End Get
            Set(ByVal Value As Integer)
                _dailyrunstopid = Value
            End Set
        End Property
        Public Property sourceid() As Integer
            Get
                Return _sourceid
            End Get
            Set(ByVal Value As Integer)
                _sourceid = Value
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
        Public Property AddedOn() As String
            Get
                Return _addedon
            End Get
            Set(ByVal Value As String)
                _addedon = Value
            End Set
        End Property 'addedon
		  Public Property fromdate() As String
			  Get
				  Return _fromdate
			  End Get
			  Set(ByVal Value As String)
				  _fromdate = Value
			  End Set
		  End Property
		  Public Property todate() As String
			  Get
				  Return _todate
			  End Get
			  Set(ByVal Value As String)
				  _todate = Value
			  End Set
		  End Property
        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        ' Public Function GetCdpStopEntry(ByVal isPopulated As Boolean) As CdpStopEntryCollection
            ' 'Dim SqlQuery As String = "Select cdpid,depslipno,billtocustomerid,routeid,dailyrunstopid,sealno,stopid,stopdesc,stopname,customerunid,branchname,customername,customerid,branchid,pickupdate,TotalAmtDS,TotalAmtPC,dealercode,convert(int,isattended) as isattended,reasonid,addedon,sourceid,isclose,PhotoID,stoptypeid,Pending,DiscrepAmt ,stoptype,operator,branchdayend,statusid from V_CDPStopListing " & WhereClause & OrderBy
            ' Dim SqlQuery As String = "Select cdpid,depslipno,billtocustomerid,routeid,dailyrunstopid,sealno,stopid,stopdesc,stopname,customerunid,branchname,customername,customerid,branchid,pickupdate,isnull(TotalAmtDS,0) TotalAmtDS,isnull(TotalAmtPC,0) TotalAmtPC,dealercode,convert(int,isattended) as isattended,isnull(reasonid,0) reasonid,addedon,sourceid,isclose,PhotoID,stoptypeid,Pending,DiscrepAmt ,stoptype,operator,branchdayend,statusid,case when sourceid=2 then 'PDA' else 'System' end as entryfrom,Active  from V_CDPStopListing" & WhereClause & OrderBy
            ' Return FillCdpStopEnrty(GetDataReader(SqlQuery), isPopulated)
        ' End Function
		  Public Function GetCdpStopEntry(ByVal isPopulated As Boolean) As CdpStopEntryCollection
			  Dim constr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
			  Dim cn As New SqlConnection(constr)
			  Dim cmd As New SqlCommand("uspGetCDPStopListing", cn)

			  cmd.CommandType = CommandType.StoredProcedure

			  Try
				  Dim status
				  If Me.statusid = 1 Then
					  status = 1
				  ElseIf Me.statusid = 2 Then
					  status = 2
				  Else
					  status = 0
				  End If
				  cmd.Parameters.AddWithValue("@branchid", Me.branchid)
				  cmd.Parameters.AddWithValue("@stopname", Me.stopname)
				  cmd.Parameters.AddWithValue("@fromdate", Me.fromdate)
				  cmd.Parameters.AddWithValue("@todate", Me.todate)
				  cmd.Parameters.AddWithValue("@billtocustomerid", Me.billtocustomerid)
				  cmd.Parameters.AddWithValue("@customerid", Me.customerid)
				  cmd.Parameters.AddWithValue("@depslipno", Me.depslipno)
				  cmd.Parameters.Add("@stoptypeid", Me.stoptypeID)
				  cmd.Parameters.AddWithValue("@status", status)
				  cn.Open()
				  Dim dr As SqlDataReader = cmd.ExecuteReader()
				  Return FillCdpStopEnrty(dr, isPopulated)

			  Catch ex As Exception
				  Throw
			  Finally
				  If cn.State = ConnectionState.Open Then cn.Close()
				  cn.Dispose()
			  End Try

  End Function
        'Getbranch
        'Public Function GetCdpStopEntrynew(ByVal isPopulated As Boolean) As DataTable
        '    Dim constr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
        '    Dim con As New SqlConnection(constr)
        '    con.Open()
        '    Dim SqlQuery As String = "Select cdpid,depslipno,billtocustomerid,routeid,dailyrunstopid,sealno,stopid,stopdesc,stopname,customerunid,branchname,customername,customerid,branchid,pickupdate,TotalAmtDS,TotalAmtPC,dealercode,convert(int,isattended) as isattended,reasonid,addedon,sourceid,isclose,PhotoID,stoptypeid,Pending,DiscrepAmt ,stoptype,operator,branchdayend,statusid,case when sourceid=2 then 'PDA' else 'System' end as entryfrom,Active  from V_CDPStopListingnew" & WhereClause & OrderBy
        '    Dim command As SqlCommand = New SqlCommand(SqlQuery, con)
        '    Dim adp As SqlDataAdapter = New SqlDataAdapter(command)
        '    Dim ds As DataTable = New DataTable
        '    adp.Fill(ds)
        '    con.Close()
        '    Return ds
        'End Function 'Getbranch

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Private Function FillCdpStopEnrty(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As CdpStopEntryCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.CdpStopEntryCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New StopListing(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New StopListing(DataReader("cdpid"), DataReader("stopid"), DataReader("stopdesc"), DataReader("stopname"), DataReader("branchname"), DataReader("customerunid"), DataReader("customername"), DataReader("customerid"), DataReader("branchid"), DataReader("pickupdate"), If(IsDBNull(DataReader("TotalAmtDS")), 0, DataReader("TotalAmtDS")), If(IsDBNull(DataReader("TotalAmtPC")), 0, DataReader("TotalAmtPC")), DataReader("depslipno"), DataReader("sealno"), DataReader("dealercode"), DataReader("isattended"), DataReader("reasonid"), DataReader("billtocustomerid"), DataReader("routeid"), DataReader("dailyrunstopid"), DataReader("addedon"), DataReader("sourceid"), DataReader("isclose"), DataReader("PhotoID"), DataReader("stoptypeid"), DataReader("Pending"), DataReader("DiscrepAmt"), DataReader("stoptype"), DataReader("Operator"), DataReader("branchdayend"), DataReader("statusid"), DataReader("entryfrom"), DataReader("Active")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch2023+++


        Public Function IsCDPDiscrepEntry(ByVal CDPID As String) As Integer
            Dim SqlQuery As String = "select count(1) from T_CdpStopEntry C , T_CdpDiscrepStopEntry D  where C.cdpid='" & CDPID & "' and D.cdpid='" & CDPID & "'"

            Dim server_connection As String = ConfigurationManager.AppSettings("connectionString")
            Dim myConnection As New SqlConnection(server_connection)
            Dim ds1 As New DataSet()
            Dim da1 As SqlDataAdapter
            da1 = New SqlDataAdapter(SqlQuery, myConnection)
            da1.SelectCommand.CommandType = CommandType.Text
            da1.Fill(ds1, "Results")
            Dim Count As Integer

            Count = CInt(ds1.Tables(0).Rows(0)(0).ToString())
            Return Count



        End Function

        Public Function is_OLD_NEW_PickupEntryIconVisible_MVC(ByVal userid As Integer) As DataSet
            Dim SqlQuery As String = "MVC_PickupEntryConfiguration_CIT"

            Dim server_connection As String = ConfigurationManager.AppSettings("connectionString")
            Dim myConnection As New SqlConnection(server_connection)
            myConnection.Open()
            Dim da1 As New SqlDataAdapter
            Dim ds1 As New DataSet()
            Dim cmd As New SqlCommand(SqlQuery, myConnection)
            cmd.Parameters.AddWithValue("@userid", userid)
            cmd.CommandType = CommandType.StoredProcedure
            da1.SelectCommand = cmd
            da1.Fill(ds1)
	    myConnection.Close()

            Return ds1

        End Function

        Public Function Isaddeddata(ByVal CDPID As String) As Integer
            Dim SqlQuery As String = "select count(1) from T_CdpStopEntry C where C.cdpid='" & CDPID & "'"

            Dim server_connection As String = ConfigurationManager.AppSettings("connectionString")
            Dim myConnection As New SqlConnection(server_connection)
            Dim ds1 As New DataSet()
            Dim da1 As SqlDataAdapter
            da1 = New SqlDataAdapter(SqlQuery, myConnection)
            da1.SelectCommand.CommandType = CommandType.Text
            da1.Fill(ds1, "Results")
            Dim Count As Integer

            Count = CInt(ds1.Tables(0).Rows(0)(0).ToString())
            Return Count
        End Function


        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BRANCHID", branchid)
            sqlParams(1) = New SqlParameter("@CUSTOMERID", customerid)
            sqlParams(2) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(3) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_InsertBranchCustomer", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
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
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@cdpid", cdpid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCdpStopEntry", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
        Public Function DeleteCDPStopEntry(ByVal userid As Integer) As Integer

            Dim sqlparams(3) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@cdpid", cdpid)
            sqlparams(1) = New SqlParameter("@deletedby", userid)
            sqlparams(2) = New SqlParameter("@Reason", Reason)
            sqlparams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCdpStopEntry", sqlparams)
            retvalue = sqlparams(3).Value
            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
