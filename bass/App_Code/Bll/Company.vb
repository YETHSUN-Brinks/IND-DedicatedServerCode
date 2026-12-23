Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS.BrinksArya
Imports BAIPL



Namespace BASS


    Public Class Company
        Inherits System.ComponentModel.Component
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _companyid As Integer
        Private _companyname As String
        Private _address1 As String
        Private _address2 As String
        Private _cityid As Integer
        Private _pincode As String
        Private _remarks As String
        Private _addedby As Integer
        Private _cityname As String
        Private _objDataset As DataSet
        Private _datareader As SqlDataReader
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
        Public Sub New(ByVal CompanyId As Integer, ByVal CompanyName As String)
            _companyid = CompanyId
            _companyname = CompanyName
        End Sub
        Public Sub New(ByVal companyid As Integer, ByVal companyname As String, ByVal address1 As String, ByVal address2 As String, ByVal cityid As Integer, ByVal cityname As String, ByVal pincode As String, ByVal remarks As String)
            _companyid = companyid
            _companyname = companyname
            _address1 = address1
            _address2 = address2
            _cityid = cityid
            _cityname = cityname
            _pincode = pincode
            _remarks = remarks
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
        Public Property ObjDataReader() As SqlDataReader
            Get
                Return _datareader
            End Get

            Set(ByVal Value As SqlDataReader)
                _datareader = Value
            End Set
        End Property
        Public Property objDataset() As DataSet
            Get
                Return _objDataset
            End Get

            Set(ByVal Value As DataSet)
                _objDataset = Value
            End Set
        End Property
        Public Property CompanyId() As Integer
            Get
                Return _companyid
            End Get
            Set(ByVal Value As Integer)
                _companyid = Value
            End Set
        End Property 'CompanyId
        Public Property address1() As String
            Get
                Return _address1
            End Get
            Set(ByVal Value As String)
                _address1 = Value
            End Set
        End Property 'address1
        Public Property cityname() As String
            Get
                Return _cityname
            End Get
            Set(ByVal Value As String)
                _cityname = Value
            End Set
        End Property 'cityname
        Public Property address2() As String
            Get
                Return _address2
            End Get
            Set(ByVal Value As String)
                _address2 = Value
            End Set
        End Property 'address2
        Public Property cityid() As Integer
            Get
                Return _cityid
            End Get
            Set(ByVal Value As Integer)
                _cityid = Value
            End Set
        End Property 'cityid
        Public Property addedby() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property 'addedby
        Public Property pincode() As String
            Get
                Return _pincode
            End Get
            Set(ByVal Value As String)
                _pincode = Value
            End Set
        End Property 'pincode
        Public Property remarks() As String
            Get
                Return _remarks
            End Get
            Set(ByVal Value As String)
                _remarks = Value
            End Set
        End Property 'remarks
        Public Property CompanyName() As String
            Get
                Return _companyname
            End Get
            Set(ByVal Value As String)
                _companyname = Value
            End Set
        End Property 'CompanyName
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
            Dim ObjCommon As New BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function 'StringHandler
        Public Function GetCompany() As BusinessLogicLayer.Collections.CompanyCollection
            Query = " SELECT * FROM BAMDB..vw_company " & WhereClause & OrderBy
            Return FillCompany(GetDataReader(Query), False)
        End Function 'GetCompany
        Public Function Getcompanyinfo() As BusinessLogicLayer.Collections.CompanyCollection
            Query = " select companyid,companyname,isnull(address1,'')as address1,isnull(address2,'')as address2,cityid,isnull(cityname,'')as cityname,isnull(pincode,'')as pincode,isnull(remarks,'')as remarks from BAMDB..vw_company " & WhereClause & OrderBy
            Return Fillcompanyinfo(GetDataReader(Query))
        End Function 'Getcompanyinfo
        Public Function GetCompany(ByVal isPopulated As Boolean) As BusinessLogicLayer.Collections.CompanyCollection
            Dim SqlQuery As String = "Select companyid,companyname from BAMDB..vw_company " & WhereClause & OrderBy
            Return FillCompany(GetDataReader(SqlQuery), isPopulated)
        End Function 'GetCompany(isPopulated)
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader
            Dim ObjData As New DataAccessLayer.SqlHelper
            ObjDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connstrveh"), CommandType.Text, Query)
            ObjData = Nothing
            Return ObjDataReader
        End Function 'GetDataReader
        Private Function Fillcompanyinfo(ByVal DataReader As SqlDataReader) As BusinessLogicLayer.Collections.CompanyCollection
            Dim itmList As New BusinessLogicLayer.Collections.CompanyCollection
            Dim fNextResult As Boolean = True
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Company(DataReader("companyid"), DataReader("Companyname"), DataReader("address1"), DataReader("address2"), DataReader("cityid"), DataReader("cityname"), DataReader("pincode"), DataReader("remarks")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'Fillcompanyinfo
        Private Function FillCompany(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BusinessLogicLayer.Collections.CompanyCollection
            Dim itmList As New BusinessLogicLayer.Collections.CompanyCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New Company(Nothing, "--Select--"))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New Company(DataReader("Companyid"), DataReader("Companyname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing
            Return itmList
            itmList = Nothing
        End Function 'FillCompany
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(7) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@companyname", CompanyName)
            sqlParams(1) = New SqlParameter("@address1", address1)
            sqlParams(2) = New SqlParameter("@address2", address2)
            sqlParams(3) = New SqlParameter("@cityid", cityid)
            sqlParams(4) = New SqlParameter("@pincode", pincode)
            sqlParams(5) = New SqlParameter("@remarks", remarks)
            sqlParams(6) = New SqlParameter("@addedby", addedby)
            sqlParams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_InsertCompany", sqlParams)
            RetValue = sqlParams(7).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        '********************************************************************************
        'Edit() subroutine edits data into the table
        '********************************************************************************
        Public Function Edit() As Integer
            Dim ObjDa As New BAIPL.DataAccessLayer.SqlHelper
            Dim sqlParams(8) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@companyid", CompanyId)
            sqlParams(1) = New SqlParameter("@companyname", CompanyName)
            sqlParams(2) = New SqlParameter("@address1", address1)
            sqlParams(3) = New SqlParameter("@address2", address2)
            sqlParams(4) = New SqlParameter("@cityid", cityid)
            sqlParams(5) = New SqlParameter("@pincode", pincode)
            sqlParams(6) = New SqlParameter("@remarks", remarks)
            sqlParams(7) = New SqlParameter("@modifiedby", addedby)
            sqlParams(8) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connstrveh"), CommandType.StoredProcedure, "SP_UpdateCompany", sqlParams)
            RetValue = sqlParams(8).Value
            ObjDa = Nothing
            sqlParams = Nothing
            Return RetValue
        End Function 'Edit
    End Class

End Namespace
