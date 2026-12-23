Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class SLA
        Inherits System.ComponentModel.Component


        Private _slaid As Integer
        Private _billtoCustid As Integer
        Private _billtoCust As String
        Private _ServiceCustid As Integer
        Private _ServiceCust As String
        Private _SLAType As String
        Private _query As String
        Private _orderby As String
        Private _where As String
        Private _addedby As Integer
        Private _modifiedby As Integer
        Private _isDeleted As Boolean

        Public Property slaid() As Integer
            Get
                Return _slaid
            End Get
            Set(ByVal Value As Integer)
                _slaid = Value
            End Set
        End Property


        Public Property billtoCustid() As Integer
            Get
                Return _billtoCustid
            End Get
            Set(ByVal Value As Integer)
                _billtoCustid = Value
            End Set
        End Property

        Public Property billtoCust() As String
            Get
                Return _billtoCust
            End Get
            Set(ByVal Value As String)
                _billtoCust = Value
            End Set
        End Property

        Public Property ServiceCustid() As Integer
            Get
                Return _ServiceCustid
            End Get
            Set(ByVal Value As Integer)
                _ServiceCustid = Value
            End Set
        End Property

        Public Property ServiceCust() As String
            Get
                Return _ServiceCust
            End Get
            Set(ByVal Value As String)
                _ServiceCust = Value
            End Set
        End Property

        Public Property SLAType() As String
            Get
                Return _SLAType
            End Get
            Set(ByVal Value As String)
                _SLAType = Value
            End Set
        End Property

        Public Property query() As String
            Get
                Return _query
            End Get
            Set(ByVal Value As String)
                _query = Value
            End Set
        End Property

        Public Property orderby() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property

        Public Property whereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property
        Public Property addedby() As Integer
            Get
                Return _addedby
            End Get
            Set(ByVal Value As Integer)
                _addedby = Value
            End Set
        End Property
        Public Property modifiedby() As Integer
            Get
                Return _modifiedby
            End Get
            Set(ByVal Value As Integer)
                _modifiedby = Value
            End Set
        End Property
        Public Property isDeleted() As Boolean
            Get
                Return _isDeleted
            End Get
            Set(ByVal Value As Boolean)
                _isDeleted = Value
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
        Public Sub New(ByVal slatypeid As Integer, ByVal billtocustomerId As Integer, ByVal billtocustname As String, ByVal servicecustomerid As String, ByVal servicecustname As String, ByVal SLATypename As String)

            _slaid = slatypeid
            _billtoCustid = billtocustomerId
            _billtoCust = billtocustname
            _ServiceCustid = servicecustomerid
            _ServiceCust = servicecustname
            _SLAType = SLATypename

        End Sub
        Public Sub New(ByVal billtocustomerId As Integer, ByVal servicecustomerid As String, ByVal SLATypename As String)
            _billtoCustid = billtocustomerId
            _ServiceCustid = servicecustomerid
            _SLAType = SLATypename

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

        Private Function StringHandler(ByVal Param As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Return ObjCommon.StringHandler(Param)
            ObjCommon.Dispose()
        End Function

        Public Function GetSLA() As SLATypeCollection
            query = "SELECT billtocustomerid,billtocustomer,servicecustomrid,customername,SLAtype,SLAid  from V_SLAtype " & whereClause & orderby
            Return FillSLA(GetDataReader(query), False)
        End Function
        'Public Function GetSLA(ByVal isPopulated As Boolean) As SLATypeCollection

        '    Dim SqlQuery As String = "SELECT billtocustomerid,billtocustomer,servicecustomrid,customername,SLAtype  from V_SLAtype" & whereClause & orderby
        '    Return FillSLA(GetDataReader(SqlQuery), isPopulated)
        'End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function FillSLA(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As SLATypeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.SLATypeCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New SLA(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read
                    itmList.Add(New SLA(DataReader("SLAid"), DataReader("billtocustomerid"), DataReader("billtocustomer"), DataReader("servicecustomrid"), DataReader("customername"), DataReader("SLAtype")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@BilltToCustomerid", billtoCustid)
            sqlParams(1) = New SqlParameter("@serviceCustomerid", ServiceCustid)
            sqlParams(2) = New SqlParameter("@SLAtype", SLAType)
            sqlParams(3) = New SqlParameter("@addedby", addedby)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertSLAtype", sqlParams)
            RetValue = sqlParams(4).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@SLAid", slaid)
            sqlParams(1) = New SqlParameter("@BilltToCustomerid", billtoCustid)
            sqlParams(2) = New SqlParameter("@serviceCustomerid", ServiceCustid)
            sqlParams(3) = New SqlParameter("@SLAtype", SLAType)
            sqlParams(4) = New SqlParameter("@modifiedby", modifiedby)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateSLAtype", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@SLAid", slaid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_DeleteSLA", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
    
End Namespace
