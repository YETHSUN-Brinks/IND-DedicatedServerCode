Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer

    Public Class RouteLiab
        Inherits System.ComponentModel.Component
        Private _dailyrunatmid As Integer
        Private _dailyrunid As String
        Private _atmid As Integer
        Private _arrivaltime As String
        Private _branchname As String
        Private _servicetypeid As Integer
        Private _atmamount As Double
        Private _remarks As String
        Private _branchid As Integer
        Private _rundate As String
        Private _dayno As Integer
        Private _runno As String
        Private _runamt As Double
        Private _shiftid As Integer
        Private _starttime As String
        Private _endtime As String
        Private _isfinalised As Integer
        Private _atmnumber As String
        Private _landmarkname As String
        Private _customername As String
        Private _lowerlocktypeid As String
        Private _lowerlocktypecode As String
        Private _lowerlockserial As String
        Private _upperlocktypeid As String
        Private _upperlocktypecode As String
        Private _upperlockseria As String
        Private _updated As Integer
        Private _locationname As String
        Private _distkmfrombranch As Double
        Private _iscompleted As Integer
        Private _statusid As Integer
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _customerid As Integer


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
        
        Public Sub New(ByVal dailyrunatmid As Integer, ByVal dailyrunid As String, ByVal atmid As String, ByVal arrivaltime As String, ByVal servicetypeid As Integer, ByVal rundate As String, ByVal dayno As Integer, ByVal runno As String, ByVal atmamount As Double, ByVal endtime As String, ByVal atmnumber As String, ByVal remarks As String, ByVal isfinalised As Integer, ByVal iscompleted As Integer, ByVal branchid As Integer, ByVal branchname As String, ByVal customername As String)
            _dailyrunatmid = dailyrunatmid
            _dailyrunid = dailyrunid
            _atmid = atmid
            _arrivaltime = arrivaltime
            _servicetypeid = servicetypeid
            _rundate = rundate
            _dayno = dayno
            _runno = runno
            _atmamount = atmamount
            _endtime = endtime
            _atmnumber = atmnumber
            _remarks = remarks
            _branchid = branchid
            _isfinalised = isfinalised
            _iscompleted = iscompleted
            _branchname = branchname
            _customername = customername
        End Sub
        Public Sub New(ByVal dailyrunatmid As Integer, ByVal dailyrunid As String, ByVal atmid As String, ByVal rundate As String, ByVal runno As String, ByVal atmamount As Double, ByVal atmnumber As String, ByVal branchid As Integer, ByVal branchname As String, ByVal customerid As Integer, ByVal customername As String)
            _dailyrunatmid = dailyrunatmid
            _dailyrunid = dailyrunid
            _atmid = atmid
            _rundate = rundate
            _runno = runno
            _atmamount = atmamount
            _atmnumber = atmnumber
            _branchid = branchid
            _branchname = branchname
            _customerid = customerid
            _customername = customername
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
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
            End Set
        End Property
        Public Property iscompleted() As Integer
            Get
                Return _iscompleted
            End Get
            Set(ByVal Value As Integer)
                _iscompleted = Value
            End Set
        End Property
        Public Property distkmfrombranch() As Double
            Get
                Return _distkmfrombranch
            End Get
            Set(ByVal Value As Double)
                _distkmfrombranch = Value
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
        Public Property branchname() As String
            Get
                Return _branchname
            End Get
            Set(ByVal Value As String)
                _branchname = Value
            End Set
        End Property
        Public Property updated() As Integer
            Get
                Return _updated
            End Get
            Set(ByVal Value As Integer)
                _updated = Value
            End Set
        End Property
        Public Property upperlockseria() As String
            Get
                Return _upperlockseria
            End Get
            Set(ByVal Value As String)
                _upperlockseria = Value
            End Set
        End Property
        Public Property upperlocktypecode() As String
            Get
                Return _upperlocktypecode
            End Get
            Set(ByVal Value As String)
                _upperlocktypecode = Value
            End Set
        End Property
        Public Property upperlocktypeid() As String
            Get
                Return _upperlocktypeid
            End Get
            Set(ByVal Value As String)
                _upperlocktypeid = Value
            End Set
        End Property
        Public Property lowerlockserial() As String
            Get
                Return _lowerlockserial
            End Get
            Set(ByVal Value As String)
                _lowerlockserial = Value
            End Set
        End Property
        Public Property lowerlocktypecode() As String
            Get
                Return _lowerlocktypecode
            End Get
            Set(ByVal Value As String)
                _lowerlocktypecode = Value
            End Set
        End Property
        Public Property lowerlocktypeid() As String
            Get
                Return _lowerlocktypeid
            End Get
            Set(ByVal Value As String)
                _lowerlocktypeid = Value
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
        Public Property CustomerId() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property 'WhereClause
        Public Property landmarkname() As String
            Get
                Return _landmarkname
            End Get
            Set(ByVal Value As String)
                _landmarkname = Value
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
        Public Property isfinalised() As Integer
            Get
                Return _isfinalised
            End Get
            Set(ByVal Value As Integer)
                _isfinalised = Value
            End Set
        End Property
        Public Property endtime() As String
            Get
                Return _endtime
            End Get
            Set(ByVal Value As String)
                _endtime = Value
            End Set
        End Property
        Public Property starttime() As String
            Get
                Return _starttime
            End Get
            Set(ByVal Value As String)
                _starttime = Value
            End Set
        End Property
        Public Property shiftid() As Integer
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As Integer)
                _shiftid = Value
            End Set
        End Property
        Public Property runamt() As Double
            Get
                Return _runamt
            End Get
            Set(ByVal Value As Double)
                _runamt = Value
            End Set
        End Property
        Public Property runno() As String
            Get
                Return _runno
            End Get
            Set(ByVal Value As String)
                _runno = Value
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
        Public Property rundate() As String
            Get
                Return _rundate
            End Get
            Set(ByVal Value As String)
                _rundate = Value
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
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property
        Public Property atmamount() As Double
            Get
                Return _atmamount
            End Get
            Set(ByVal Value As Double)
                _atmamount = Value
            End Set
        End Property
        Public Property servicetypeid() As Integer
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As Integer)
                _servicetypeid = Value
            End Set
        End Property
        Public Property arrivaltime() As String
            Get
                Return _arrivaltime
            End Get
            Set(ByVal Value As String)
                _arrivaltime = Value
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

        Public Property dailyrunatmid() As Integer
            Get
                Return _dailyrunatmid
            End Get
            Set(ByVal Value As Integer)
                _dailyrunatmid = Value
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
        Public Function GetDailyRun(ByVal isPopulated As Boolean) As RouteLiabcollection
            Dim SqlQuery As String = "select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,branchname,rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,lowerlockserial,upperlocktypeid,upperlocktypecode,upperlockserial,updated,locationname,distkmfrombranch,iscompleted,statusid from  V_RSUpdateLiab " & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetDailyRun() As RouteLiabcollection
            Dim SqlQuery As String = "select dailyrunatmid,dailyrunid,atmid,arrivaltime,servicetypeid,atmamount,remarks,branchid,branchname,rundate,dayno,runno,runamt,shiftid,starttime,endtime,isfinalised,atmnumber,landmarkname,customername,lowerlocktypeid,lowerlocktypecode,lowerlockserial,upperlocktypeid,upperlocktypecode,upperlockserial,updated,locationname,distkmfrombranch,iscompleted,statusid from  V_RSUpdateLiab " & WhereClause & OrderBy
            Return FillDailyRun(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetDailyRunAtmAmount() As RouteLiabcollection
            Dim SqlQuery As String = "select dailyrunatmid,dailyrunid,atmid,atmamount,branchid,branchname,rundate,runno,atmnumber,customername,customerid from  v_dailyrunatmstopamount " & WhereClause & OrderBy
            Return FillDailyRunAtmAmont(GetDataReader(SqlQuery), False)
        End Function
        Public Function FillDailyRunAtmAmont(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As RouteLiabcollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.RouteLiabcollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RouteLiab(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RouteLiab(DataReader("dailyrunatmid"), DataReader("dailyrunid"), DataReader("atmid"), DataReader("rundate"), DataReader("runno"), DataReader("atmamount"), DataReader("atmnumber"), DataReader("branchid"), DataReader("branchname"), DataReader("customerid"), DataReader("customername")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function


        Public Function FillDailyRun(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As RouteLiabcollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.RouteLiabcollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New RouteLiab(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New RouteLiab(DataReader("dailyrunatmid"), DataReader("dailyrunid"), DataReader("atmid"), DataReader("arrivaltime"), DataReader("servicetypeid"), DataReader("rundate"), DataReader("dayno"), DataReader("runno"), DataReader("atmamount"), DataReader("endtime"), DataReader("atmnumber"), DataReader("remarks"), DataReader("isfinalised"), DataReader("iscompleted"), DataReader("branchid"), DataReader("branchname"), DataReader("customername")))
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
      

        Public Function Edit() As Integer

            Dim sqlparams(4) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RouteNo", dailyrunid)
            sqlparams(2) = New SqlParameter("@remarks", remarks)
            sqlparams(3) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlparams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_UpdateRoute", sqlparams)
            retvalue = sqlparams(4).Value

            sqlparams = Nothing
            Return retvalue
        End Function 'Save

        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@Routeid", dailyrunid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteRoute", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function


    End Class
End Namespace
