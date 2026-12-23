Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AtmForMasterRun
        Inherits System.ComponentModel.Component
        Private _branchid As String
        Private _dailyrunid As String
        Private _atmid As String
        Private _atmnumber As String
        Private _routeid As String
        Private _upperrouteid As String
        Private _indent As Integer
        Private _Nonindent As Integer
        Private _landmarkname As String
        Private _distkmfrombranch As String
        Private _upperlockid As String
        Private _upperlock As String
        Private _lowerlockid As String
        Private _lowerlock As String
        Private _customerid As String
        Private _atmaddress As String
        Private _locationid As String
        Private _locationname As String
        Private _landmarkid As String
        Private _routeno As String
        Private _serviceid As String
        Private _servicetype As String
        Private _customername As String
        Private _billtocustomer As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _rundate As String
        Private _runtypeid As Integer
        Private _dayno As Integer
#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub
        Public Sub New(ByVal branchid As String, ByVal atmid As String, ByVal atmnumber As String, ByVal routeid As String, ByVal landmarkname As String, ByVal distkmfrombranch As String, ByVal upperlockid As String, ByVal upperlock As String, ByVal lowerlockid As String, ByVal lowerlock As String, ByVal customerid As String, ByVal atmaddress As String, ByVal locationid As String, ByVal locationname As String, ByVal landmarkid As String, ByVal routeno As String, ByVal serviceid As String, ByVal servicetype As String, ByVal customername As String, ByVal billtocustomer As String)
            _branchid = branchid
            _atmid = atmid
            _atmnumber = atmnumber
            _routeid = routeid
            _landmarkname = landmarkname
            _distkmfrombranch = distkmfrombranch
            _upperlockid = upperlockid
            _upperlock = upperlock
            _lowerlockid = lowerlockid
            _lowerlock = lowerlock
            _customerid = customerid
            _atmaddress = atmaddress
            _locationid = locationid
            _locationname = locationname
            _landmarkid = landmarkid
            _routeno = routeno
            _serviceid = serviceid
            _servicetype = servicetype
            _customername = customername
            _billtocustomer = billtocustomer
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

        Public Property branchid() As String
            Get
                Return _branchid
            End Get
            Set(ByVal Value As String)
                _branchid = Value
            End Set
        End Property

        Public Property dailyrunid() As String
            Get
                Return _dailyrunid
            End Get
            Set(ByVal Value As String)
                _dailyrunid = Value
            End Set
        End Property


        Public Property atmid() As String
            Get
                Return _atmid
            End Get
            Set(ByVal Value As String)
                _atmid = Value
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

         Public Property upperrouteid() As String
            Get
                Return _upperrouteid
            End Get
            Set(ByVal Value As String)
                _upperrouteid = Value
            End Set
        End Property


        Public Property indent() As Integer
            Get
                Return _indent
            End Get
            Set(ByVal Value As Integer)
                _indent = Value
            End Set
        End Property


        Public Property Nonindent() As Integer
            Get
                Return _Nonindent
            End Get
            Set(ByVal Value As Integer)
                _Nonindent = Value
            End Set
        End Property 

        Public Property routeid() As String
            Get
                Return _routeid
            End Get
            Set(ByVal Value As String)
                _routeid = Value
            End Set
        End Property

        Public Property landmarkname() As String
            Get
                Return _landmarkname
            End Get
            Set(ByVal Value As String)
                _landmarkname = Value
            End Set
        End Property

        Public Property distkmfrombranch() As String
            Get
                Return _distkmfrombranch
            End Get
            Set(ByVal Value As String)
                _distkmfrombranch = Value
            End Set
        End Property

        Public Property upperlockid() As String
            Get
                Return _upperlockid
            End Get
            Set(ByVal Value As String)
                _upperlockid = Value
            End Set
        End Property

        Public Property upperlock() As String
            Get
                Return _upperlock
            End Get
            Set(ByVal Value As String)
                _upperlock = Value
            End Set
        End Property

        Public Property lowerlockid() As String
            Get
                Return _lowerlockid
            End Get
            Set(ByVal Value As String)
                _lowerlockid = Value
            End Set
        End Property

        Public Property lowerlock() As String
            Get
                Return _lowerlock
            End Get
            Set(ByVal Value As String)
                _lowerlock = Value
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

        Public Property atmaddress() As String
            Get
                Return _atmaddress
            End Get
            Set(ByVal Value As String)
                _atmaddress = Value
            End Set
        End Property

        Public Property locationid() As String
            Get
                Return _locationid
            End Get
            Set(ByVal Value As String)
                _locationid = Value
            End Set
        End Property

        Public Property locationname() As String
            Get
                Return _locationname
            End Get
            Set(ByVal Value As String)
                _locationname = Value
            End Set
        End Property

        Public Property landmarkid() As String
            Get
                Return _landmarkid
            End Get
            Set(ByVal Value As String)
                _landmarkid = Value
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

        Public Property serviceid() As String
            Get
                Return _serviceid
            End Get
            Set(ByVal Value As String)
                _serviceid = Value
            End Set
        End Property

        Public Property servicetype() As String
            Get
                Return _servicetype
            End Get
            Set(ByVal Value As String)
                _servicetype = Value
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
        Public Property billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal Value As String)
                _billtocustomer = Value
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

        'Added on 25/10/2016 for merge route
        Public Property rundate() As String
            Get
                Return _rundate
            End Get
            Set(ByVal Value As String)
                _rundate = Value
            End Set
        End Property
        Public Property runtypeid() As Integer
            Get
                Return _runtypeid
            End Get
            Set(ByVal Value As Integer)
                _runtypeid = Value
            End Set
        End Property
        Public Property dayno() As Integer
            Get
                Return _dayno
            End Get
            Set(ByVal Value As Integer)
                _dayno = Value
            End Set
        End Property




        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetAtmForMasterRun(ByVal isPopulated As Boolean) As AtmForMasterRunColloection
            Dim SqlQuery As String = "Select branchid,atmid,atmnumber,routeid,landmarkname,distkmfrombranch,upperlockid,upperlock,lowerlockid,lowerlock,customerid,atmaddress,locationid,locationname,landmarkid,routeno,serviceid,servicetype,customername from V_GetAtmForMasterRun " & WhereClause & OrderBy
            Return FillAtmForMasterRun(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetAtmForMasterRun() As AtmForMasterRunColloection
            Dim SqlQuery As String = "Select branchid,atmid,atmnumber,routeid,landmarkname,distkmfrombranch,upperlockid,upperlock,lowerlockid,lowerlock,customerid,atmaddress,locationid,locationname,landmarkid,routeno,serviceid,servicetype,customername,billtocustomer from V_GetAtmForMasterRun " & WhereClause & OrderBy
            Return FillAtmForMasterRun(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetAtmForMasterRunWithBNACRM() As AtmForMasterRunColloection
            Dim SqlQuery As String = "Select branchid,atmid,atmnumber,routeid,landmarkname,distkmfrombranch,upperlockid,upperlock,lowerlockid,lowerlock,customerid,atmaddress,locationid,locationname,landmarkid,routeno,serviceid,servicetype,customername,billtocustomer from V_GetAtmForMasterRunWithBNACRM " & WhereClause & OrderBy
            Return FillAtmForMasterRun(GetDataReader(SqlQuery), False)
        End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillAtmForMasterRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmForMasterRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmForMasterRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmForMasterRun(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmForMasterRun(DataReader("branchid"), DataReader("atmid"), DataReader("atmnumber"), DataReader("routeid"), DataReader("landmarkname"), DataReader("distkmfrombranch"), DataReader("upperlockid"), DataReader("upperlock"), DataReader("lowerlockid"), DataReader("lowerlock"), DataReader("customerid"), DataReader("atmaddress"), DataReader("locationid"), DataReader("locationname"), DataReader("landmarkid"), DataReader("routeno"), DataReader("serviceid"), DataReader("servicetype"), DataReader("customername"), DataReader("billtocustomer")))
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

        'New Method for MergedData 1
        Public Function BindMergeBranchSearch() As DataTable
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@rundate", rundate)
            sqlParams(2) = New SqlParameter("@billtocustomerid", billtocustomer)
            sqlParams(3) = New SqlParameter("@customerid", customerid)
            sqlParams(4) = New SqlParameter("@atmnumber", atmnumber)
            sqlParams(5) = New SqlParameter("@custatmnumber", customername)
            sqlParams(6) = New SqlParameter("@runtypeid", runtypeid)
            sqlParams(7) = New SqlParameter("@dayno", dayno)
            sqlParams(8) = New SqlParameter("@otherroutemasterrunid", routeid)
            sqlParams(9) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(10) = New SqlParameter("@machinetype", AddedBy)
            sqlParams(11) = New SqlParameter("@isotherroute", ModifiedBy)
            sqlParams(12) = New SqlParameter("@isindentatm", indent)
            sqlParams(13) = New SqlParameter("@isnotindentatm", Nonindent)
            'sqlParams(14) = New SqlParameter("@upperrouteid", upperrouteid)


            Dim Command As SqlCommand = New SqlCommand("SP_GetPendingAtm_MergedRoute_NEW", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            Command.CommandType = CommandType.StoredProcedure
            Command.Parameters.AddRange(sqlParams)
            Dim adapter As SqlDataAdapter = New SqlDataAdapter(Command)
            sqlParams = Nothing
            Dim dt As DataTable = New DataTable()
            adapter.Fill(dt)
            Return dt
        End Function
        Public Function BindMergeBranchSearchWithBNACRM() As DataTable
            Dim sqlParams(13) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@rundate", rundate)
            sqlParams(2) = New SqlParameter("@billtocustomerid", billtocustomer)
            sqlParams(3) = New SqlParameter("@customerid", customerid)
            sqlParams(4) = New SqlParameter("@atmnumber", atmnumber)
            sqlParams(5) = New SqlParameter("@custatmnumber", customername)
            sqlParams(6) = New SqlParameter("@runtypeid", runtypeid)
            sqlParams(7) = New SqlParameter("@dayno", dayno)
            sqlParams(8) = New SqlParameter("@otherroutemasterrunid", routeid)
            sqlParams(9) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(10) = New SqlParameter("@machinetype", AddedBy)
            sqlParams(11) = New SqlParameter("@isotherroute", ModifiedBy)
            sqlParams(12) = New SqlParameter("@isindentatm", indent)
            sqlParams(13) = New SqlParameter("@isnotindentatm", Nonindent)
            'sqlParams(14) = New SqlParameter("@upperrouteid", upperrouteid)


            Dim Command As SqlCommand = New SqlCommand("SP_GetPendingAtm_MergedRoute_NEW_WithBNACRM", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            Command.CommandType = CommandType.StoredProcedure
            Command.Parameters.AddRange(sqlParams)
            Dim adapter As SqlDataAdapter = New SqlDataAdapter(Command)
            sqlParams = Nothing
            Dim dt As DataTable = New DataTable()
            adapter.Fill(dt)
            Return dt
        End Function
        Public Function BindMergeBranchSearch_Holiday() As DataTable
            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@billtocustomerid", billtocustomer)
            sqlParams(2) = New SqlParameter("@customerid", customerid)
            sqlParams(3) = New SqlParameter("@atmnumber", atmnumber)
            sqlParams(4) = New SqlParameter("@custatmnumber", customername)
            sqlParams(5) = New SqlParameter("@dayno", dayno)
            sqlParams(6) = New SqlParameter("@routeid", routeid)
            sqlParams(7) = New SqlParameter("@masterrunid", dailyrunid)
            sqlParams(8) = New SqlParameter("@machinetype", AddedBy)

            Dim Command As SqlCommand = New SqlCommand("SP_GetPendingAtm_MergedRoute_Holiday", New SqlConnection(ConfigurationManager.AppSettings("connectionString")))
            Command.CommandType = CommandType.StoredProcedure
            Command.Parameters.AddRange(sqlParams)
            Dim adapter As SqlDataAdapter = New SqlDataAdapter(Command)
            sqlParams = Nothing
            Dim dt As DataTable = New DataTable()
            adapter.Fill(dt)
            Return dt
        End Function

        Public Function GetAtmForMasterRunEOD() As AtmForMasterRunColloection
            Dim SqlQuery As String = "Select branchid,atmid,atmnumber,routeid,landmarkname,distkmfrombranch,upperlockid,upperlock,lowerlockid,lowerlock,customerid,atmaddress,locationid,locationname,landmarkid,routeno,serviceid,servicetype,customername,billtocustomer from V_GetAtmForMasterRunEOD " & WhereClause & OrderBy
            Return FillAtmForMasterRunEOD(GetDataReader(SqlQuery), False)
        End Function




        Public Function FillAtmForMasterRunEOD(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AtmForMasterRunColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AtmForMasterRunColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AtmForMasterRun(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AtmForMasterRun(DataReader("branchid"), DataReader("atmid"), DataReader("atmnumber"), DataReader("routeid"), DataReader("landmarkname"), DataReader("distkmfrombranch"), DataReader("upperlockid"), DataReader("upperlock"), DataReader("lowerlockid"), DataReader("lowerlock"), DataReader("customerid"), DataReader("atmaddress"), DataReader("locationid"), DataReader("locationname"), DataReader("landmarkid"), DataReader("routeno"), DataReader("serviceid"), DataReader("servicetype"), DataReader("customername"), DataReader("billtocustomer")))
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