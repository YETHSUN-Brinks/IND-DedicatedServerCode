Imports BASS
'Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class EmailRoute
        Inherits System.ComponentModel.Component
        Private _branchid As Integer
        Private _branchcode As String
        Private _mailid As String
        Private _cc As String
        Private _branchmanager As String
        Private _whereclause As String
        Private _orderby As String
        Private _objDataReader As SqlDataReader
#Region "Property"
        Public Property BranchId() As Integer
            Get
                Return _branchid
            End Get
            Set(ByVal value As Integer)
                _branchid = value
            End Set
        End Property
        Public Property BranchCode() As String
            Get
                Return _branchcode
            End Get
            Set(ByVal value As String)
                _branchcode = value
            End Set
        End Property
        Public Property MailId() As String
            Get
                Return _mailid
            End Get
            Set(ByVal value As String)
                _mailid = value
            End Set
        End Property
        Public Property CC() As String
            Get
                Return _cc
            End Get
            Set(ByVal value As String)
                _cc = value
            End Set
        End Property
        Public Property BranchManager() As String
            Get
                Return _branchmanager
            End Get
            Set(ByVal value As String)
                _branchmanager = value
            End Set
        End Property
        Public Property WhereClause() As String
            Get
                Return _whereclause
            End Get
            Set(ByVal value As String)
                _whereclause = value
            End Set
        End Property
        Public Property OrderBy() As String
            Get
                Return _orderby
            End Get
            Set(ByVal value As String)
                _orderby = value
            End Set
        End Property
        Public Property objDataReader() As SqlDataReader
            Get
                Return _objDataReader
            End Get
            Set(ByVal Value As SqlDataReader)
                _objDataReader = Value
            End Set
        End Property
#End Region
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
        Public Sub New(ByVal branchid As Integer, ByVal branchcode As String, ByVal mailid As String, ByVal cc As String, ByVal branchmanager As String)
            _branchid = branchid
            _branchcode = branchcode
            _mailid = mailid
            _cc = cc
            _branchmanager = branchmanager
        End Sub
        'Public Sub New(ByVal flmcallid As String, ByVal branchname As String, ByVal atmnumber As String, ByVal locationname As String, ByVal atmid As Integer, ByVal statusid As Integer, ByVal downtime As String, ByVal notifytime As String, ByVal accepttime As String, ByVal dispatchtime As String, ByVal remarks As String, ByVal tokenno As String, ByVal complaintno As Integer, ByVal custodianid1 As Integer, ByVal custodianid As Integer, ByVal approvedby As Integer, ByVal isslm As Boolean, ByVal callfowadedby As Integer, ByVal engineerid As Integer, ByVal isapprove As Boolean, ByVal registerid As Integer, ByVal isCancel As Integer, ByVal isCustodian As Integer, ByVal isSave As Integer, ByVal isRback As Integer, ByVal flmbranchid As Integer, ByVal isflm As Integer)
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
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            objDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Return objDataReader
        End Function
        Public Function GetEmail() As EmailCollection
            Dim sqlquery As String = "select branchid, branchcode, mailid, cc, branchmanager from V_Email " & WhereClause & OrderBy
            Return FillEmail(GetDataReader(sqlquery), False)
        End Function
        Private Function FillEmail(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As EmailCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.EmailCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New EmailRoute(Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New EmailRoute(DataReader("branchid"), DataReader("branchcode"), DataReader("mailid"), DataReader("cc"), DataReader("branchmanager")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Fillbranch
    End Class

End Namespace


