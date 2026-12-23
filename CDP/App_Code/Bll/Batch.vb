Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class Batch
        Inherits System.ComponentModel.Component
        Private _batchmasterid As Integer
        Private _cdpid As String
        Private _branchname As String
        Private _branchid As Integer
        Private _stopdesc As String
        Private _servicecustoemrIds As String
        Private _batchdate As String
        Private _batchfromdate As String
        Private _batchtodate As String
        Private _pikcupcount As Integer
        Private _pickupdate As String
        Private _customername As String
        Private _customerid As Integer
        Private _baiplid As String
        Private _customerunid As String
        Private _accountno As String
        Private _handoverdate As String
        Private _remarks As String
        Private _hierarchycode As String
        Private _billtocustoemrid As String
        Private _batchnumber As String
        Private _addedby As Integer
        Private _modifiedby As Integer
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
        Public Sub New(ByVal cdpid As String, ByVal branchid As Integer, ByVal branchname As String, ByVal customerid As Integer, ByVal pickupdate As String, ByVal customername As String, ByVal baiplid As String, ByVal stopdesc As String, ByVal customerunid As String, ByVal accountno As String, ByVal hierarchycode As String, ByVal batchnumber As String, ByVal batchmasterid As Integer)
            _cdpid = cdpid
            _pickupdate = pickupdate
            _batchmasterid = batchmasterid
            _customername = customername
            _batchnumber = batchnumber
            _baiplid = baiplid
            _stopdesc = stopdesc
            _customerunid = customerunid
            _accountno = accountno
            _hierarchycode = hierarchycode
            _branchid = branchid
            _customerid = customerid
            _branchname = branchname


        End Sub
        Public Sub New(ByVal batchmasterid As Integer, ByVal batchnumber As String, ByVal branchid As Integer, ByVal branchname As String, ByVal servicecustoemrIds As String, ByVal batchdate As String, ByVal batchfromdate As String, ByVal batchtodate As String, ByVal pikcupcount As String)
            _batchmasterid = batchmasterid
            _branchname = branchname
            _batchnumber = batchnumber
            _branchid = branchid
            _servicecustoemrIds = servicecustoemrIds
            _batchdate = batchdate
            _batchfromdate = batchfromdate
            _batchtodate = batchtodate
            _pikcupcount = pikcupcount
        End Sub
        Public Sub New(ByVal batchmasterid As Integer, ByVal batchnumber As String, ByVal batchdate As String, ByVal batchfromdate As String, ByVal batchtodate As String)
            _batchmasterid = batchmasterid
            _batchnumber = batchnumber
            _batchdate = batchdate
            _batchfromdate = batchfromdate
            _batchtodate = batchtodate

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

        Public Property batchmasterid() As Integer
            Get
                Return _batchmasterid

            End Get
            Set(ByVal Value As Integer)
                _batchmasterid = Value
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
        Public Property accountno() As String
            Get
                Return _accountno
            End Get
            Set(ByVal Value As String)
                _accountno = Value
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
        Public Property stopdesc() As String
            Get
                Return _stopdesc
            End Get
            Set(ByVal Value As String)
                _stopdesc = Value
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
        Public Property customerid() As String
            Get
                Return _customerid
            End Get
            Set(ByVal Value As String)
                _customerid = Value
            End Set
        End Property

        Public Property pikcupcount() As Integer
            Get
                Return _pikcupcount

            End Get
            Set(ByVal Value As Integer)
                _pikcupcount = Value
            End Set
        End Property

        Public Property servicecustoemrIds() As String
            Get
                Return _servicecustoemrIds

            End Get
            Set(ByVal Value As String)
                _servicecustoemrIds = Value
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
        Public Property batchdate() As String
            Get
                Return _batchdate

            End Get
            Set(ByVal Value As String)
                _batchdate = Value
            End Set
        End Property
        Public Property batchfromdate() As String
            Get
                Return _batchfromdate

            End Get
            Set(ByVal Value As String)
                _batchfromdate = Value
            End Set
        End Property
        Public Property batchtodate() As String
            Get
                Return _batchtodate
            End Get
            Set(ByVal Value As String)
                _batchtodate = Value
            End Set
        End Property
        Public Property billtocustoemrid() As String
            Get
                Return _billtocustoemrid

            End Get
            Set(ByVal Value As String)
                _billtocustoemrid = Value
            End Set
        End Property
        Public Property batchnumber() As String
            Get
                Return _batchnumber

            End Get
            Set(ByVal Value As String)
                _batchnumber = Value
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
        Public Property baiplid() As String
            Get
                Return _baiplid
            End Get
            Set(ByVal Value As String)
                _baiplid = Value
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

        Public Function Getbatches(ByVal isPopulated As Boolean) As Batchcollection
            Dim SqlQuery As String = " select branchname,batchmasterid,batchnumber, branchid, servicecustoemrIds, batchdate, batchfromdate, batchtodate, pikcupcount from V_CdpBatchMaster " & WhereClause & OrderBy
            Return FillBatchEnrty(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch
        Public Function GetbatchDetail(ByVal isPopulated As Boolean) As Batchcollection
            Dim SqlQuery As String = " select cdpid,pickupdate,branchid,customerid,customername,baiplid,stopdesc,customerunid,accountno,hierarchycode,batchnumber,batchmasterid,branchname from V_CDPBatchDetails " & WhereClause & OrderBy
            Return FillBatchDetail(GetDataReader(SqlQuery), isPopulated)
        End Function
        Public Function GetbatchNo(ByVal isPopulated As Boolean) As Batchcollection
            Dim SqlQuery As String = " select batchmasterid,batchnumber, batchdate, batchfromdate, batchtodate from V_CdpBatchNo " & WhereClause & OrderBy
            Return FillBatchNo(GetDataReader(SqlQuery), isPopulated)
        End Function 'Getbranch

        Private Function FillBatchEnrty(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As Batchcollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.Batchcollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Batch(Nothing, Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Batch(DataReader("batchmasterid"), DataReader("batchnumber"), DataReader("branchid"), DataReader("branchname"), DataReader("servicecustoemrIds"), DataReader("batchdate"), DataReader("batchfromdate"), DataReader("batchtodate"), DataReader("pikcupcount")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch
        Private Function FillBatchDetail(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As Batchcollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.Batchcollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Batch(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Batch(DataReader("cdpid"), DataReader("branchid"), DataReader("branchname"), DataReader("customerid"), DataReader("pickupdate"), DataReader("customername"), DataReader("baiplid"), DataReader("stopdesc"), DataReader("customerunid"), DataReader("accountno"), DataReader("hierarchycode"), DataReader("batchnumber"), DataReader("batchmasterid")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch
        Private Function FillBatchNo(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As Batchcollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.Batchcollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Batch(Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Batch(DataReader("batchmasterid"), DataReader("batchnumber"), DataReader("batchdate"), DataReader("batchfromdate"), DataReader("batchtodate")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'FillBranch
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
       
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@branchid", branchid)
            sqlParams(1) = New SqlParameter("@servicecustoemrIds", servicecustoemrIds)
            sqlParams(2) = New SqlParameter("@batchdate", batchdate)
            sqlParams(3) = New SqlParameter("@batchfromdate", batchfromdate)
            sqlParams(4) = New SqlParameter("@batchtodate", batchtodate)
            sqlParams(5) = New SqlParameter("@addedby", AddedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCDPBatchMaster", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Savebatches() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@billtocustoemrid", billtocustoemrid)
            sqlParams(1) = New SqlParameter("@batchdate", batchdate)
            sqlParams(2) = New SqlParameter("@batchfromdate", batchfromdate)
            sqlParams(3) = New SqlParameter("@batchtodate", batchtodate)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCDPBatchMasterALLBranch", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@batchmasterid", batchmasterid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@servicecustoemrIds", servicecustoemrIds)
            sqlParams(3) = New SqlParameter("@batchdate", batchdate)
            sqlParams(4) = New SqlParameter("@batchfromdate", batchfromdate)
            sqlParams(5) = New SqlParameter("@batchtodate", batchtodate)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateCDPBatchMaster", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Remove() As Integer

            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@batchmasterid", batchmasterid)
            sqlParams(1) = New SqlParameter("@branchid", branchid)
            sqlParams(2) = New SqlParameter("@servicecustoemrIds", servicecustoemrIds)
            sqlParams(3) = New SqlParameter("@batchdate", batchdate)
            sqlParams(4) = New SqlParameter("@batchfromdate", batchfromdate)
            sqlParams(5) = New SqlParameter("@batchtodate", batchtodate)
            sqlParams(6) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateRemoveCDPBatchMaster", sqlParams)
            RetValue = sqlParams(7).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Ignore() As Integer

            Dim sqlParams(3) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", cdpid)
            sqlParams(1) = New SqlParameter("@remarks", remarks)
            sqlParams(2) = New SqlParameter("@addedby", AddedBy)
            sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CDPIgnorePickup", sqlParams)
            RetValue = sqlParams(3).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Removeone() As Integer
            Dim sqlParams(1) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@cdpid", cdpid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCDPBatchPickup", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Deletebatch() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@batchmasterid", batchmasterid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteCDPBatchMaster", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function

    End Class
End Namespace