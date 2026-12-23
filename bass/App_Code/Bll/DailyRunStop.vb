Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class DailyRunStop
        Inherits System.ComponentModel.Component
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
        Private _dailyrunid As String
        Private _stopid As String
        Private _arrivaltime As String
        Private _servicetypeid As String
        Private _servicegroup As String
        Private _dailyrunstopid As String
        Private _stopname As String
        Private _statusid As String
        Private _amount As String
        Private _remarks As String
        Private _updated As String
        Private _addedby As String
        Private _WhereClause As String
        Public Sub New(ByVal dailyrunid As String, ByVal stopid As String, ByVal arrivaltime As String, ByVal servicetypeid As String, ByVal servicegroup As String, ByVal dailyrunstopid As String, ByVal stopname As String, ByVal statusid As String, ByVal amount As String, ByVal remarks As String, ByVal updated As String)
            _dailyrunid = dailyrunid
            _stopid = stopid
            _arrivaltime = arrivaltime
            _servicetypeid = servicetypeid
            _servicegroup = servicegroup
            _dailyrunstopid = dailyrunstopid
            _stopname = stopname
            _statusid = statusid
            _amount = amount
            _remarks = remarks
            _updated = updated
        End Sub
        Public Property WhereClause() As String
            Get
                Return _WhereClause
            End Get
            Set(ByVal Value As String)
                _WhereClause = Value
            End Set
        End Property
        Public Property AddedBy() As String
            Get
                Return _addedby
            End Get
            Set(ByVal Value As String)
                _addedby = Value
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

        Public Property stopid() As String
            Get
                Return _stopid
            End Get
            Set(ByVal Value As String)
                _stopid = Value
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

        Public Property servicetypeid() As String
            Get
                Return _servicetypeid
            End Get
            Set(ByVal Value As String)
                _servicetypeid = Value
            End Set
        End Property

        Public Property servicegroup() As String
            Get
                Return _servicegroup
            End Get
            Set(ByVal Value As String)
                _servicegroup = Value
            End Set
        End Property

        Public Property dailyrunstopid() As String
            Get
                Return _dailyrunstopid
            End Get
            Set(ByVal Value As String)
                _dailyrunstopid = Value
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

        Public Property statusid() As String
            Get
                Return _statusid
            End Get
            Set(ByVal Value As String)
                _statusid = Value
            End Set
        End Property

        Public Property amount() As String
            Get
                Return _amount
            End Get
            Set(ByVal Value As String)
                _amount = Value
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

        Public Property updated() As String
            Get
                Return _updated
            End Get
            Set(ByVal Value As String)
                _updated = Value
            End Set
        End Property


        Public Function Save() As Integer

            Dim sqlParams(11) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", dailyrunid)
            sqlParams(1) = New SqlParameter("@stopid", stopid)
            sqlParams(2) = New SqlParameter("@arrivaltime", arrivaltime)
            sqlParams(3) = New SqlParameter("@servicetypeid", servicetypeid)
            sqlParams(4) = New SqlParameter("@remarks", remarks)
            sqlParams(5) = New SqlParameter("@addedby", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertDailyRunStop", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 

        Public Function GetDailyRunStop(ByVal isPopulated As Boolean) As DailyRunStopColloection
            Dim SqlQuery As String = "Select dailyrunid,stopid,arrivaltime,servicetypeid,servicegroup,dailyrunstopid,stopname,statusid,amount,remarks,updated, from DailyRunStop & WhereClause & OrderBy "
            Return FillDailyRunStop(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetStop() As SqlDataReader
            Dim Query As String
            ' Query = "select dailyrunstopid,dailyrunid,stopid,stopname,runno,branchname,rundate from V_DailyRunStopCancel  " & WhereClause
            Query = "select dailyrunstopid,dailyrunid,stopid,stopname,runno,branchname,rundate,activitycode from V_DailyRunStopCancel left join T_servicetype on V_DailyRunStopCancel.servicetypeid=T_servicetype.servicetypeid left join T_Activity on T_ServiceType.activityid=T_Activity.activityid" & WhereClause
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function GetBGSJobForCancel() As SqlDataReader
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@dailyruniacid", dailyrunstopid)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "BGS_DailyRunJobForCancel", sqlParams)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillDailyRunStop(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As DailyRunStopColloection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.DailyRunStopColloection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New DailyRunStop(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New DailyRunStop(DataReader("dailyrunid"), DataReader("stopid"), DataReader("arrivaltime"), DataReader("servicetypeid"), DataReader("servicegroup"), DataReader("dailyrunstopid"), DataReader("stopname"), DataReader("statusid"), DataReader("amount"), DataReader("remarks"), DataReader("updated")))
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