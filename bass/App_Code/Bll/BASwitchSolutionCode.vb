Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class BASwitchSolutionCode
        Inherits System.ComponentModel.Component
        Private _banetworksolutionid As Integer
        Private _networksolutionid As Integer
        Private _networkid As Integer
        Private _basolutionid As Integer
        Private _networkname As String
        Private _networksolution As String
        Private _basolution As String
        Private _remarks As String
        Private _customercode As String
        Private _networksolutioncode As String
        Private _basolutioncode As String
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
        'bacustomersolutionid,customerid,customername,customersolution,basolution,remarks
        'Public Sub New(ByVal bacustomersolutionid As Integer, ByVal customerid As Integer, ByVal customername As String, ByVal customersolution As String, ByVal basolution As String, ByVal remarks As String)
        '    _bacustomersolutionid = bacustomersolutionid
        '    _customerid = customerid
        '    _customername = customername
        '    _customersolution = customersolution
        '    _basolution = basolution
        '    _remarks = remarks
        'End Sub
        Public Sub New(ByVal banetworksolutionid As Integer, ByVal networkid As Integer, ByVal networkname As String, ByVal networksolutionid As Integer, ByVal networksolutioncode As String, ByVal networksolution As String, ByVal basolutionid As Integer, ByVal basolutioncode As String, ByVal basolution As String, ByVal Remarks As String)
            _banetworksolutionid = banetworksolutionid
            _networkid = networkid
            _networkname = networkname
            _networksolutionid = networksolutionid
            _networksolutioncode = networksolutioncode
            _networksolution = networksolution
            _basolutionid = basolutionid
            _basolutioncode = basolutioncode
            _basolution = basolution
            _remarks = Remarks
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
        Public Property banetworksolutionid() As Integer
            Get
                Return _banetworksolutionid
            End Get
            Set(ByVal Value As Integer)
                _banetworksolutionid = Value
            End Set
        End Property
        Public Property networksolutionid() As Integer
            Get
                Return _networksolutionid
            End Get
            Set(ByVal Value As Integer)
                _networksolutionid = Value
            End Set
        End Property
        Public Property basolutionid() As Integer
            Get
                Return _basolutionid
            End Get
            Set(ByVal Value As Integer)
                _basolutionid = Value
            End Set
        End Property
        Public Property networkid() As Integer
            Get
                Return _networkid
            End Get
            Set(ByVal Value As Integer)
                _networkid = Value
            End Set
        End Property
        Public Property networkname() As String
            Get
                Return _networkname
            End Get
            Set(ByVal Value As String)
                _networkname = Value
            End Set
        End Property
        Public Property networksolutioncode() As String
            Get
                Return _networksolutioncode
            End Get
            Set(ByVal Value As String)
                _networksolutioncode = Value
            End Set
        End Property
        Public Property networksolution() As String
            Get
                Return _networksolution
            End Get
            Set(ByVal Value As String)
                _networksolution = Value
            End Set
        End Property
        Public Property basolutioncode() As String
            Get
                Return _basolutioncode
            End Get
            Set(ByVal Value As String)
                _basolutioncode = Value
            End Set
        End Property
        Public Property basolution() As String
            Get
                Return _basolution
            End Get
            Set(ByVal Value As String)
                _basolution = Value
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
        'Public Function Getnetworksolutioncode() As BAnetworksolutioncodeCollection
        '    Query = " Select banetworksolutionid,customerid,networkname,networksolution,basolution,remarks from V_BAnetworksolutioncode " & WhereClause & OrderBy
        '    Return Fillnetworksolutioncode(GetDataReader(Query), False)
        'End Function
        Public Function GetSwtSolutionCodeInfo() As BASwtSolutionCodeCollection
            Query = " SELECT banetworksolutionid,networkid,networkname,networksolutionid,networksolutioncode,networksolution,basolutionid,basolutioncode,basolution,Remarks FROM V_banetworksolutioncode " & WhereClause & OrderBy
            Return FillswtsolutioncodeInfo(GetDataReader(Query))
        End Function
        'Public Function GetNetworksolutioncode(ByVal isPopulated As Boolean) As networksolutioncodeCollection

        'Dim SqlQuery As String = "Select networksolutionid,customerid,networkname,solutioncode,solution,remarks from v_networksolutioncode " & WhereClause & OrderBy
        'Return Fillnetworksolutioncode(GetDataReader(SqlQuery), isPopulated)
        'End Function
        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function
        'Private Function Fillnetworksolutioncode(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As BAnetworksolutioncodeCollection
        '    Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BAnetworksolutioncodeCollection
        '    Dim fNextResult As Boolean = True
        '    If Ispopulated Then itmList.Add(New BAnetworksolutioncode(Nothing, Nothing, Nothing, Nothing, "--Select--", Nothing))
        '    Do Until Not fNextResult
        '        Do While DataReader.Read

        '            itmList.Add(New BAnetworksolutioncode(DataReader("banetworksolutionid"), DataReader("customerid"), DataReader("networkname"), DataReader("networksolution"), DataReader("basolution"), DataReader("remarks")))
        '        Loop
        '        fNextResult = DataReader.NextResult
        '    Loop
        '    DataReader.Close()
        '    DataReader = Nothing

        '    Return itmList
        '    itmList = Nothing
        'End Function
        Private Function FillswtsolutioncodeInfo(ByVal DataReader As SqlDataReader) As BASwtSolutionCodeCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.BASwtSolutionCodeCollection
            Dim fNextResult As Boolean = True
            'If Ispopulated Then itmList.Add(New BAnetworksolutioncode(Nothing, Nothing, Nothing, Nothing, "--SELECT--", Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New BASwitchSolutionCode(DataReader("banetworksolutionid"), DataReader("networkid"), DataReader("networkname"), DataReader("networksolutionid"), DataReader("networksolutioncode"), DataReader("networksolution"), DataReader("basolutionid"), DataReader("basolutioncode"), DataReader("basolution"), DataReader("remarks")))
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

            Dim sqlParams(5) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@networkid", networkid)
            sqlParams(1) = New SqlParameter("@networksolutionid", networksolutionid)
            sqlParams(2) = New SqlParameter("@basolutionid", basolutionid)
            sqlParams(3) = New SqlParameter("@remarks", Remarks)
            sqlParams(4) = New SqlParameter("@addedby", AddedBy)
            sqlParams(5) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertBANetworkSolutionCode", sqlParams)
            RetValue = sqlParams(5).Value

            sqlParams = Nothing
            Return RetValue
        End Function 'Save
        Public Function Edit() As Integer

            Dim sqlParams(6) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@banetworksolutionid", banetworksolutionid)
            sqlParams(1) = New SqlParameter("@networkid", networkid)
            sqlParams(2) = New SqlParameter("@networksolutionid", networksolutionid)
            sqlParams(3) = New SqlParameter("@basolutionid", basolutionid)
            sqlParams(4) = New SqlParameter("@remarks", Remarks)
            sqlParams(5) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(6) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateBAnetworksolutioncode", sqlParams)
            RetValue = sqlParams(6).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@banetworksolutionid", banetworksolutionid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_DeleteBANetworkSolutionCode", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace