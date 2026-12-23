Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class IgnoreListing
        Inherits System.ComponentModel.Component

        Private _cdpid As String
        Private _stopid As Integer
        Private _stopdesc As String
        Private _stopname As String
        Private _billtocustomer As String
        Private _billtocustomerid As Integer
        Private _branchname As String
        Private _customername As String
        Private _customerid As Integer
        Private _branchid As Integer
        Private _pickupdate As String
        Private _accountno As String
        Private _handoverdate As String
        Private _hierarchycode As String
        Private _remarks As String
        Private _query As String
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

        Public Sub New()
            MyBase.New()
            'This call is required by the Component Designer.
            InitializeComponent()
            'Add any initialization after the InitializeComponent() call

        End Sub

        Public Sub New(ByVal cdpid As String, ByVal stopid As Integer, ByVal stopdesc As String, ByVal stopname As String, ByVal branchname As String, ByVal accountno As String, ByVal customername As String, ByVal customerid As Integer, ByVal branchid As Integer, ByVal pickupdate As String, ByVal handoverdate As String, ByVal hierarchycode As String, ByVal billtocustomer As String, ByVal billtocustomerid As Integer)
            _cdpid = cdpid
            _stopid = stopid
            _stopdesc = stopdesc
            _stopname = stopname
            _customername = customername
            _accountno = accountno
            _branchname = branchname
            _customerid = customerid
            _branchid = branchid
            _pickupdate = pickupdate
            _handoverdate = handoverdate
            _hierarchycode = hierarchycode
            _billtocustomer = billtocustomer
            _billtocustomerid = billtocustomerid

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


        Public Property accountno() As String
            Get
                Return _accountno
            End Get
            Set(ByVal Value As String)
                _accountno = Value
            End Set
        End Property
        Public Property billtocustomer() As String
            Get
                Return _billtocustomer
            End Get
            Set(ByVal value As String)
                _billtocustomer = value
            End Set
        End Property
        Public Property billtocustomerid() As Integer
            Get
                Return _billtocustomer
            End Get
            Set(ByVal value As Integer)
                _billtocustomer = value
            End Set
        End Property
        Public Property handoverdate() As String
            Get
                Return _handoverdate
            End Get
            Set(ByVal Value As String)
                _handoverdate = Value
            End Set
        End Property
        Public Property hierarchycode() As String
            Get
                Return _hierarchycode
            End Get
            Set(ByVal Value As String)
                _hierarchycode = Value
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
        Public Property pickupdate() As String
            Get
                Return _pickupdate
            End Get
            Set(ByVal Value As String)
                _pickupdate = Value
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

        Public Function GetIgnoreStop(ByVal isPopulated As Boolean) As IgnoreListCollection
            Dim SqlQuery As String = "select cdpid,stopid,stopdesc,stopname,accountno,customerid,hierarchycode,handoverdate,customername,remarks,pickupdate,branchid,branchname,billtocustomerid,billtocustomer from V_CDPIgnoredPickup " & WhereClause & OrderBy
            Return FillCdpStopEnrty(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function 'GetDataReader
        Private Function FillCdpStopEnrty(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As IgnoreListCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.IgnoreListCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New IgnoreListing(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New IgnoreListing(DataReader("cdpid"), DataReader("stopid"), DataReader("stopdesc"), DataReader("stopname"), DataReader("branchname"), DataReader("accountno"), DataReader("customername"), DataReader("customerid"), DataReader("branchid"), DataReader("pickupdate"), DataReader("handoverdate"), DataReader("hierarchycode"), DataReader("billtocustomer"), DataReader("billtocustomerid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch


        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", cdpid)
            sqlParams(1) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(2) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDPIgnorePickup", sqlParams)
            RetValue = sqlParams(3).Value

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
        Public Function RollBack() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@cdpid", cdpid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDPIgnorePickupRollBack", sqlparams)
            retvalue = sqlparams(1).Value
            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace
