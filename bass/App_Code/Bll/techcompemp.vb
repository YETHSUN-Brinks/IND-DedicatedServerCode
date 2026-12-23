Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS.BrinksArya.BusinessLogicLayer
    Public Class techcompemp
        Inherits System.ComponentModel.Component
        Private _techcompempid As Integer
        Private _techcompanyid As Integer
        Private _techcompanyname As String
        Private _techcompempname As String
        Private _statusid As Integer
        Private _statusname As String

        Private _isdeleted As String



        Private _remarks As String
        Private _techcompempcode As String
        Private _telephone As String
        Private _cellnumber As String
        Private _emailid As String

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

        Public Sub New(ByVal techcompempid As Integer, ByVal techcompanyid As Integer, ByVal techcompanyname As String, ByVal statusid As Integer, ByVal statusname As String, ByVal isdeleted As String, ByVal Remarks As String, ByVal telephone As String, ByVal cellnumber As String, ByVal emailid As String, ByVal techcompempcode As String, ByVal techcompempname As String)

            _techcompempid = techcompempid
            _techcompanyid = techcompanyid
            _techcompanyname = techcompanyname
            _techcompempname = techcompempname
            _statusid = statusid
            _statusname = statusname
            _isdeleted = isdeleted
            _remarks = Remarks

            _telephone = telephone
            _cellnumber = cellnumber
            _emailid = emailid
            _techcompempcode = techcompempcode
            _techcompempname = techcompempname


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

        Public Property techcompempid() As Integer
            Get
                Return _techcompempid
            End Get
            Set(ByVal Value As Integer)
                _techcompempid = Value
            End Set
        End Property
        Public Property techcompanyid() As Integer
            Get
                Return _techcompanyid
            End Get
            Set(ByVal Value As Integer)
                _techcompanyid = Value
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
        Public Property techcompanyname() As String
            Get
                Return _techcompanyname
            End Get
            Set(ByVal Value As String)
                _techcompanyname = Value
            End Set
        End Property
        
        Public Property techcompempname() As String
            Get
                Return _techcompempname
            End Get
            Set(ByVal Value As String)
                _techcompempname = Value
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

        Public Property isdeleted() As String
            Get
                Return _isdeleted
            End Get
            Set(ByVal Value As String)
                _isdeleted = Value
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
        Public Property techcompempcode() As String
            Get
                Return _techcompempcode
            End Get
            Set(ByVal Value As String)
                _techcompempcode = Value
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
        Public Function Gettechcompemp() As techcompempCollection

            Query = " SELECT * FROM v_techcompemp " & WhereClause & OrderBy
            Return Filltechcompemp(GetDataReader(Query), False)
        End Function
        Public Function Gettechcompemp(ByVal isPopulated As Boolean) As techcompempCollection

            Dim SqlQuery As String = "Select * from v_techcompemp " & WhereClause & OrderBy
            Return Filltechcompemp(GetDataReader(SqlQuery), isPopulated)
        End Function

        Private Function GetDataReader(ByVal Query As String) As SqlDataReader

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
        End Function

        Private Function Filltechcompemp(ByVal DataReader As SqlDataReader, ByVal Ispopulated As Boolean) As techcompempCollection
            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.techcompempCollection
            Dim fNextResult As Boolean = True
            If Ispopulated Then itmList.Add(New techcompemp(Nothing, Nothing, "--Select--", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing))
            Do Until Not fNextResult
                Do While DataReader.Read

                    itmList.Add(New techcompemp(DataReader("techcompempid"), DataReader("techcompanyid"), DataReader("techcompanyname"), DataReader("statusid"), DataReader("statusname"), DataReader("isdeleted"), DataReader("remarks"), DataReader("telephone"), DataReader("cellnumber"), DataReader("emailid"), DataReader("techcompempcode"), DataReader("techcompempname")))
                Loop
                fNextResult = DataReader.NextResult
            Loop
            'Disposing or dereferincing all the object
            DataReader.Close()
            DataReader = Nothing

            Return itmList
            itmList = Nothing
        End Function 'Filltechcompemp
        '********************************************************************************
        'Save() subroutine saves data into the table
        '********************************************************************************
        Public Function Save() As Integer

            Dim sqlParams(9) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@techcompanyid", techcompanyid)
            sqlParams(1) = New SqlParameter("@techcompempcode", techcompempcode)
            sqlParams(2) = New SqlParameter("@techcompempname", techcompempname)
            sqlParams(3) = New SqlParameter("@telephone", telephone)
            sqlParams(4) = New SqlParameter("@cellnumber", cellnumber)
            sqlParams(5) = New SqlParameter("@emailid", emailid)
            sqlParams(6) = New SqlParameter("@statusid", statusid)
            sqlParams(7) = New SqlParameter("@REMARKS", Remarks)
            sqlParams(8) = New SqlParameter("@ADDEDBY", AddedBy)
            sqlParams(9) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Inserttechcompemp", sqlParams)
            RetValue = sqlParams(9).Value

            sqlParams = Nothing
            Return RetValue

        End Function 'Save

        Public Function Edit() As Integer

            Dim sqlParams(10) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@techcompempid", techcompempid)
            sqlParams(1) = New SqlParameter("@techcompanyid", techcompanyid)
            sqlParams(2) = New SqlParameter("@techcompempcode", techcompempcode)
            sqlParams(3) = New SqlParameter("@techcompempname", techcompempname)
            sqlParams(4) = New SqlParameter("@telephone", telephone)
            sqlParams(5) = New SqlParameter("@cellnumber", cellnumber)
            sqlParams(6) = New SqlParameter("@emailid", emailid)
            sqlParams(7) = New SqlParameter("@statusid", statusid)
            sqlParams(8) = New SqlParameter("@remarks", Remarks)
            sqlParams(9) = New SqlParameter("@modifiedby", ModifiedBy)
            sqlParams(10) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_Updatetechcompemp", sqlParams)
            RetValue = sqlParams(10).Value

            sqlParams = Nothing
            Return RetValue
        End Function
        Public Function Delete() As Integer

            Dim sqlparams(1) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@techcompempid", techcompempid)
            sqlparams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "EBASS..SP_Deletetechcompemp", sqlparams)
            retvalue = sqlparams(1).Value

            sqlparams = Nothing
            Return retvalue
        End Function
    End Class
End Namespace