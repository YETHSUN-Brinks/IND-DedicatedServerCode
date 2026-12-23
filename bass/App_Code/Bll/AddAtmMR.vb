
Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AddAtmMR
        Inherits System.ComponentModel.Component
        Private _routeid As Integer
        Private _runno As String
        Private _branchid As Integer
        Private _customerid As Integer
        Private _shiftid As Integer
        Private _atmid As Integer
        Private _dayno As Integer
        Private _stopid As Integer
        Private _stopname As String
        Private _stopdesc As String
        Private _masterrunatmid As Integer
        Private _arrivaltime As String
        Private _servicetypeid As Integer
        Private _atmnumber As String
        Private _branchcode As String
        Private _branchname As String
        Private _customername As String
        Private _masterrunid As Integer
        Private _starttime As String
        Private _endtime As String
        Private _servicegroupid As Integer
        Private _WhereClause As String
        Private _AddedBy As Integer
        Private _OrderBy As String

        Public Property starttime() As String
            Get
                Return _starttime
            End Get
            Set(ByVal Value As String)
                _starttime = Value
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
        Public Property AddedBy() As String
            Get
                Return _AddedBy
            End Get
            Set(ByVal Value As String)
                _AddedBy = Value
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
        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal value As String)
                _stopdesc = value
            End Set
        End Property

        Public Property servicegroupid() As Integer
            Get
                Return _servicegroupid
            End Get
            Set(ByVal Value As Integer)
                _servicegroupid = Value
            End Set
        End Property

        Public Property masterrunatmid() As Integer
            Get
                Return _masterrunatmid
            End Get
            Set(ByVal Value As Integer)
                _masterrunatmid = Value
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

        Public Property servicetypeid() As Integer
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As Integer)
                _servicetypeid = Value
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

        Public Property branchcode() As String
            Get
                Return _branchcode
            End Get
            Set(ByVal Value As String)
                _branchcode = Value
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

        Public Property customername() As String
            Get
                Return _customername
            End Get
            Set(ByVal Value As String)
                _customername = Value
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

        Public Property masterrunid() As Integer
            Get
                Return _masterrunid
            End Get
            Set(ByVal Value As Integer)
                _masterrunid = Value
            End Set
        End Property


        Public Property routeid() As Integer
            Get
                Return _routeid
            End Get
            Set(ByVal Value As Integer)
                _routeid = Value
            End Set
        End Property 'BranchId
        Public Property runno() As String
            Get
                Return _runno
            End Get
            Set(ByVal Value As String)
                _runno = Value
            End Set
        End Property 'BranchId
        Public Property branchid() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal Value As Integer)
                _branchid = Value
            End Set
        End Property 'BranchId
        Public Property customerid() As Integer
            Get
                Return _customerid
            End Get
            Set(ByVal Value As Integer)
                _customerid = Value
            End Set
        End Property 'BranchId
        Public Property shiftid() As Integer
            Get
                Return _shiftid
            End Get
            Set(ByVal Value As Integer)
                _shiftid = Value
            End Set
        End Property 'BranchId
        Public Property atmid() As Integer
            Get
                Return _atmid
            End Get
            Set(ByVal Value As Integer)
                _atmid = Value
            End Set
        End Property 'BranchId

        Public Property stopid() As Integer
            Get
                Return _stopid
            End Get
            Set(ByVal Value As Integer)
                _stopid = Value
            End Set
        End Property

        Public Property WhereClause() As String
            Get
                Return _WhereClause
            End Get
            Set(ByVal Value As String)
                _WhereClause = Value
            End Set
        End Property 'BranchId
        Public Property OrderBy() As String
            Get
                Return _OrderBy
            End Get
            Set(ByVal Value As String)
                _OrderBy = Value
            End Set
        End Property 'BranchId


#Region " Component Designer generated code "
        Public Sub New(ByVal routeid As Integer, ByVal dayno As Integer, ByVal runno As String, ByVal shiftid As Integer, ByVal masterrunatmid As Integer, ByVal atmid As Integer, ByVal arrivaltime As String, ByVal servicetypeid As Integer, ByVal atmnumber As String, ByVal branchcode As String, ByVal branchname As String, ByVal customername As String, ByVal masterrunid As Integer, ByVal branchid As Integer, ByVal customerid As Integer, ByVal servicegroupid As Integer)
            _routeid = routeid
            _dayno = dayno
            _runno = runno
            _shiftid = shiftid
            _masterrunatmid = masterrunatmid
            _atmid = atmid
            _arrivaltime = arrivaltime
            _servicetypeid = servicetypeid
            _atmnumber = atmnumber
            _branchcode = branchcode
            _branchname = branchname
            _customername = customername
            _masterrunid = masterrunid
            _branchid = branchid
            _customerid = customerid
            _servicegroupid = servicegroupid

        End Sub
        Public Sub New(ByVal atmid As Integer, ByVal atmnumber As String)
            _atmid = atmid
            _atmnumber = atmnumber

        End Sub
        Public Sub New(ByVal stopid As Integer, ByVal stopname As String, ByVal routeid As Integer, ByVal stopdesc As String)
            _stopid = stopid
            _stopname = stopname
            _routeid = routeid
            _stopdesc = stopdesc

        End Sub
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

       
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader

        Public Function GetMasterRunAtmNotInMR() As AddAtmMRCollection
            Dim SqlQuery As String = "Select distinct routeid,dayno,runno,servicegroupid,shiftid,masterrunatmid,atmid,arrivaltime,servicetypeid,atmnumber,branchcode,branchname,customername,masterrunid,branchid,customerid  from V_GetATMNotInMasterRun " & WhereClause & OrderBy
            Return FillMR(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetAtmMR() As AddAtmMRCollection
            Dim dr As SqlDataReader
            dr = GetAtm()
            Return FillATM(dr, True)
        End Function
        Public Function GetStopMR() As AddAtmMRCollection
            Dim dr As SqlDataReader
            dr = GetStop()
            Return FillStop(dr, True)
        End Function
        Public Function GetAtm() As SqlDataReader
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAtmForAddMR", sqlParams)

        End Function
        Public Function GetStop() As SqlDataReader
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@customerid", customerid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetStopForAddMR", sqlParams)

        End Function
        Public Function GetMRAtm() As SqlDataReader
            Dim sqlParams(3) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@routeid", routeid)
            sqlParams(2) = New SqlParameter("@shiftid", shiftid)
            sqlParams(3) = New SqlParameter("@atmid", atmid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAddMR", sqlParams)
           
        End Function
        Public Function GetMRStop() As SqlDataReader
            Dim sqlParams(3) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@routeid", routeid)
            sqlParams(2) = New SqlParameter("@shiftid", shiftid)
            sqlParams(3) = New SqlParameter("@StopID", atmid)

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetAddStopMR", sqlParams)
          
        End Function
        Private Function FillMR(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As AddAtmMRCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AddAtmMRCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New AddAtmMR(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AddAtmMR(DataReader("routeid"), DataReader("dayno"), DataReader("runno"), DataReader("shiftid"), DataReader("masterrunatmid"), DataReader("atmid"), DataReader("arrivaltime"), DataReader("servicetypeid"), DataReader("atmnumber"), DataReader("branchcode"), DataReader("branchname"), DataReader("customername"), DataReader("masterrunid"), DataReader("branchid"), DataReader("customerid"), DataReader("servicegroupid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillbranch
        Private Function FillATM(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As AddAtmMRCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AddAtmMRCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New AddAtmMR(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AddAtmMR(DataReader("atmid"), DataReader("atmnumber")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function
        Private Function FillStop(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As AddAtmMRCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AddAtmMRCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New AddAtmMR(Nothing, "--Select--", Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AddAtmMR(DataReader("stopid"), DataReader("stopname"), DataReader("routeid"), DataReader("stopdesc")))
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