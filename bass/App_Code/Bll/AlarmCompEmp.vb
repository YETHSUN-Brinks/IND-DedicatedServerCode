Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class AlarmCompEmp
        Inherits System.ComponentModel.Component
        Private _alarmcompanyempid As Integer
        Private _alarmcompanyid As Integer
        Private _alarmcompanyname As String
        Private _alarmcompanyemp As String
        Private _remarks As String
        Private _isdeleted As String
        Private _alarmcompanyempcode As String
        Private _password As String
        Private _statusid As Integer
        Private _statusname As String
        Private _telephone As String
        Private _cellnumber As String
        Private _emailid As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer

#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub
        Public Sub New(ByVal isdeleted As String, ByVal alarmcompanyempid As Integer, ByVal alarmcompanyid As Integer, ByVal alarmcompanyname As String, ByVal alarmcompanyempcode As String, ByVal alarmcompanyemp As String, ByVal telephone As String, ByVal cellnumber As String, ByVal emailid As String, ByVal statusid As Integer, ByVal remarks As String, ByVal statusname As String)
            _isdeleted = isdeleted
            _alarmcompanyempid = alarmcompanyempid
            _alarmcompanyid = alarmcompanyid
            _alarmcompanyname = alarmcompanyname
            _alarmcompanyempcode = alarmcompanyempcode
            _alarmcompanyemp = alarmcompanyemp
            _telephone = telephone
            _cellnumber = cellnumber
            _emailid = emailid
            _statusid = statusid
            _remarks = remarks
            _statusname = statusname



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

        Public Property alarmcompanyempid() As Integer
            Get
                Return _alarmcompanyempid
            End Get
            Set(ByVal Value As Integer)
                _alarmcompanyempid = Value
            End Set
        End Property

        Public Property alarmcompanyid() As Integer
            Get
                Return _alarmcompanyid
            End Get
            Set(ByVal Value As Integer)
                _alarmcompanyid = Value
            End Set
        End Property

        Public Property alarmcompanyempcode() As String
            Get
                Return _alarmcompanyempcode
            End Get
            Set(ByVal Value As String)
                _alarmcompanyempcode = Value
            End Set
        End Property
        Public Property alarmcompanyname() As String
            Get
                Return _alarmcompanyname
            End Get
            Set(ByVal Value As String)
                _alarmcompanyname = Value
            End Set
        End Property

        Public Property alarmcompanyemp() As String
            Get
                Return _alarmcompanyemp
            End Get
            Set(ByVal Value As String)
                _alarmcompanyemp = Value
            End Set
        End Property
        Public Property password() As String
            Get
                Return _password
            End Get
            Set(ByVal Value As String)
                _password = Value
            End Set
        End Property
        Public Property statusname() As String
            Get
                Return _statusname
            End Get
            Set(ByVal Value As String)
                _statusname = Value
            End Set
        End Property
        Public Property statusid() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal Value As Integer)
                _statusid = Value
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

        Public Property isdeleted() As String
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As String)
                _isdeleted = Value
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
        Public Property telephone() As String
            Get
                Return _telephone
            End Get
            Set(ByVal Value As String)
                _telephone = Value
            End Set
        End Property

        Public Property cellnumber() As String
            Get
                Return _cellnumber
            End Get
            Set(ByVal Value As String)
                _cellnumber = Value
            End Set
        End Property
        Public Property emailid() As String
            Get
                Return _emailid
            End Get
            Set(ByVal Value As String)
                _emailid = Value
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

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function
        Public Function GetAlarmCompanyEmp() As AlarmCompEmpCollection
            Dim SqlQuery As String = "Select isdeleted,alarmcompanyempid,alarmcompanyid,alarmcompanyname,alarmcompanyempcode,alarmcompanyemp,telephone,cellnumber,emailid,statusid,remarks,statusname from V_AlarmCompanyEmp " & WhereClause & OrderBy
            Return FillAlarmCompanyEmp(GetDataReader(SqlQuery), False)
        End Function
        Public Function GetAlarmCompanyEmp(ByVal isPopulated As Boolean) As AlarmCompEmpCollection
            Dim SqlQuery As String = "Select isdeleted,alarmcompanyempid,alarmcompanyid,alarmcompanyname,alarmcompanyempcode,alarmcompanyemp,telephone,cellnumber,emailid,statusid,remarks,statusname from V_AlarmCompanyEmp " & WhereClause & OrderBy
            Return FillAlarmCompanyEmp(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Public Function FillAlarmCompanyEmp(ByVal DataReader As SqlDataReader, ByVal isPopulated As Boolean) As AlarmCompEmpCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.AlarmCompEmpCollection
            Dim fNextResult As Boolean = True
            If isPopulated Then itmList.Add(New AlarmCompEmp(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New AlarmCompEmp(DataReader("isdeleted"), DataReader("alarmcompanyempid"), DataReader("alarmcompanyid"), DataReader("alarmcompanyname"), DataReader("alarmcompanyempcode"), DataReader("alarmcompanyemp"), DataReader("telephone"), DataReader("cellnumber"), DataReader("emailid"), DataReader("statusid"), DataReader("remarks"), DataReader("statusname")))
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
            sqlParams(0) = New SqlParameter("@ALARMCOMPANYID", alarmcompanyid)
            sqlParams(1) = New SqlParameter("@alarmcompanyempcode", alarmcompanyempcode)
            sqlParams(2) = New SqlParameter("@ALARMCOMPANYEMP", alarmcompanyemp)
            sqlParams(3) = New SqlParameter("@telephone", telephone)
            sqlParams(4) = New SqlParameter("@cellnumber", cellnumber)
            sqlParams(5) = New SqlParameter("@emailid", emailid)
            sqlParams(6) = New SqlParameter("@statusid", statusid)
            sqlParams(7) = New SqlParameter("@REMARKS", remarks)
            sqlParams(8) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertAlarmCompanyEmp", sqlParams)
            RetValue = sqlParams(9).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save 


        Public Function Edit() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer

            sqlParams(0) = New SqlParameter("@ALARMCOMPANYEMPID", alarmcompanyempid)
            sqlParams(1) = New SqlParameter("@ALARMCOMPANYID", alarmcompanyid)
            sqlParams(2) = New SqlParameter("@alarmcompanyempcode", alarmcompanyempcode)
            sqlParams(3) = New SqlParameter("@ALARMCOMPANYEMP", alarmcompanyemp)
            sqlParams(4) = New SqlParameter("@telephone", telephone)
            sqlParams(5) = New SqlParameter("@cellnumber", cellnumber)
            sqlParams(6) = New SqlParameter("@emailid", emailid)
            sqlParams(7) = New SqlParameter("@statusid", statusid)
            sqlParams(8) = New SqlParameter("@REMARKS", remarks)
            sqlParams(9) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateAlarmCompanyEmp", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@ALARMCOMPANYEMPID", alarmcompanyempid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteAlarmCompanyEmp", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace