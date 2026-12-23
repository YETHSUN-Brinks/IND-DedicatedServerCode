Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BAIPL.DataAccessLayer
Imports Microsoft.VisualBasic

Namespace Brinks

    Public Class Report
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

        Private _where As String
        Private _orderby As String

        Private _ReportID As Integer
        Private _ReportName As String
        Private _ReportType As String
        Private _ReportSource As String
        Private _DisplayColumn As String
        Private _SearchColumn As String
        Private _isactive As Integer
        Private _SelectionFeildid As Integer
        Private _SelectionField As String
        Private _SelectionAlias As Integer
        Private _SelectionFieldOrder As Integer
        Private _ReportSearchid As Integer
        Private _SearchField As String
        Private _Controle As String
        Private _isDepended As Integer
        Private _DependedColumn As String
        Private _SearchCaption As String
        Private _DisplayMember As String
        Private _ValueMember As String
        Private _SearchSource As String
        Private _SPParameter As String
        Private _Dependedid As Integer
        


        Public Property WhereClause() As String
            Get
                Return _where
            End Get
            Set(ByVal Value As String)
                _where = Value
            End Set
        End Property 'WhereClause

        Public Property orderby() As String
            Get
                Return _orderby
            End Get
            Set(ByVal Value As String)
                _orderby = Value
            End Set
        End Property 'Order by Clause

        Public Property ReportID() As Integer
            Get
                Return _ReportID
            End Get
            Set(ByVal Value As Integer)
                _ReportID = Value
            End Set
        End Property

        Public Property ReportName() As String
            Get
                Return _ReportName
            End Get
            Set(ByVal Value As String)
                _ReportName = Value
            End Set
        End Property

        Public Property ReportType() As String
            Get
                Return _ReportType
            End Get
            Set(ByVal Value As String)
                _ReportType = Value
            End Set
        End Property

        Public Property ReportSource() As String
            Get
                Return _ReportSource
            End Get
            Set(ByVal Value As String)
                _ReportSource = Value
            End Set
        End Property

        Public Property DisplayColumn() As String
            Get
                Return _DisplayColumn
            End Get
            Set(ByVal Value As String)
                _DisplayColumn = Value
            End Set
        End Property

        Public Property SearchColumn() As String
            Get
                Return _SearchColumn
            End Get
            Set(ByVal Value As String)
                _SearchColumn = Value
            End Set
        End Property

        Public Property isactive() As Integer
            Get
                Return _isactive
            End Get
            Set(ByVal Value As Integer)
                _isactive = Value
            End Set
        End Property

        Public Property SelectionFeildid() As Integer
            Get
                Return _SelectionFeildid
            End Get
            Set(ByVal Value As Integer)
                _SelectionFeildid = Value
            End Set
        End Property

        Public Property SelectionField() As String
            Get
                Return _SelectionField
            End Get
            Set(ByVal Value As String)
                _SelectionField = Value
            End Set
        End Property

        Public Property SelectionAlias() As String
            Get
                Return _SelectionAlias
            End Get
            Set(ByVal Value As String)
                _SelectionAlias = Value
            End Set
        End Property

        Public Property SelectionFieldOrder() As Integer
            Get
                Return _SelectionFieldOrder
            End Get
            Set(ByVal Value As Integer)
                _SelectionFieldOrder = Value
            End Set
        End Property

        Public Property ReportSearchid() As Integer
            Get
                Return _ReportSearchid
            End Get
            Set(ByVal Value As Integer)
                _ReportSearchid = Value
            End Set
        End Property

        Public Property SearchField() As String
            Get
                Return _SearchField
            End Get
            Set(ByVal Value As String)
                _SearchField = Value
            End Set
        End Property

        Public Property Controle() As String
            Get
                Return _Controle
            End Get
            Set(ByVal Value As String)
                _Controle = Value
            End Set
        End Property

        Public Property isDepended() As Integer
            Get
                Return _isDepended
            End Get
            Set(ByVal Value As Integer)
                _isDepended = Value
            End Set
        End Property

        Public Property DependedColumn() As String
            Get
                Return _DependedColumn
            End Get
            Set(ByVal Value As String)
                _DependedColumn = Value
            End Set
        End Property

        Public Property SearchCaption() As String
            Get
                Return _SearchCaption
            End Get
            Set(ByVal Value As String)
                _SearchCaption = Value
            End Set
        End Property

        Public Property DisplayMember() As String
            Get
                Return _DisplayMember
            End Get
            Set(ByVal Value As String)
                _DisplayMember = Value
            End Set
        End Property

        Public Property ValueMember() As String
            Get
                Return _ValueMember
            End Get
            Set(ByVal Value As String)
                _ValueMember = Value
            End Set
        End Property

        Public Property SearchSource() As String
            Get
                Return _SearchSource
            End Get
            Set(ByVal Value As String)
                _SearchSource = Value
            End Set
        End Property

        Public Property SPParameter() As String
            Get
                Return _SPParameter
            End Get
            Set(ByVal Value As String)
                _SPParameter = Value
            End Set
        End Property

        Public Property Dependedid() As Integer
            Get
                Return _Dependedid
            End Get
            Set(ByVal Value As Integer)
                _Dependedid = Value
            End Set
        End Property

        Public Function ReportSelection_ForInsert(ByVal dt As DataTable) As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@ReportID", ReportID)
            sqlParams(1) = New SqlParameter("@Insert_Type_ReportSelectionCriteria", dt)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ReportSelectionCriteria_ForInsert", sqlParams)
            RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function


        Public Function ReportSearchCriteria_ForInsert(ByVal dt As DataTable) As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@ReportID", ReportID)
            sqlParams(1) = New SqlParameter("@Insert_Type_ReportSearchCriteria", dt)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ReportSearchCriteria_ForInsert", sqlParams)
            RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function ReportDependentCriteria_ForInsert(ByVal dt As DataTable) As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@ReportID", ReportID)
            sqlParams(1) = New SqlParameter("@Insert_Type_ReportDependentCriteria", dt)
            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_ReportDependentCriteria_ForInsert", sqlParams)
            RetValue = sqlParams(2).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function GetReportList(ByVal WhereClause As String, ByVal orderby As String) As DataSet
            Dim sql As String = "select Reportid,ReportType,ReportName,ReportSource,DisplayColumn,SearchColumn,isactive from V_ReportList " & WhereClause & orderby
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sql)
            Return ds
        End Function

        Public Function GetReportSearchCriteriaData(ByVal WhereClause As String, ByVal orderby As String) As DataSet
            Dim sql As String = " select ReportSearchid,Reportid,ReportType,ReportName,ReportSource,DisplayColumn,SearchColumn,SearchField,Controle,isDepended,DependedColumn,SearchCaption, "
            sql = sql & " DisplayMember, ValueMember, SearchSource,SPParameter "
            sql = sql & " from V_ReportSearchCriteria " & WhereClause & orderby
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sql)
            Return ds
        End Function

        Public Function GetReportSelectionColumns(ByVal Reportid As Integer) As String
            Dim column As String
            Dim sql As String = " select LEFT(a.item ,LEN(a.item)-1) as SelectionColumn "
            sql = sql & " from "
            sql = sql & " ( select SelectionField  + ' as '+ SelectionAlias +',' [text()] from T_ReportSelectionCriteria "
            sql = sql & " where Reportid = " & Reportid & ""
            sql = sql & " order by SelectionFieldOrder "
            sql = sql & " for xml path('') )a(item) "
            Dim ds As New DataSet
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sql)
            If ds.Tables.Count > 0 Then
                For x As Integer = 0 To ds.Tables(0).Rows.Count - 1
                    column = ds.Tables(0).Rows(x).Item("SelectionColumn")
                Next
            End If
            Return column
        End Function

        Public Function GetSPHelpData(ByVal SP As String) As DataSet

            Dim sql As String = " select "
            sql = sql & " 'Parameter_name'	= name, "
            sql = sql & " 'Type'			= type_name(user_type_id), "
            sql = sql & " 'Length'			= max_length, "
            sql = sql & " 'Prec'			= case when type_name(system_type_id) = 'uniqueidentifier' then precision "
            sql = sql & " else OdbcPrec(system_type_id, max_length, precision) end, "
            sql = sql & " 'Scale'			= OdbcScale(system_type_id, scale), "
            sql = sql & " 'Param_order'		= parameter_id, "
            sql = sql & " 'Collation'			= convert(sysname, case when system_type_id in (35, 99, 167, 175, 231, 239) "
            sql = sql & " then ServerProperty('collation') end) ,cast('' as varchar(8000)) as data "
            sql = sql & " from sys.all_parameters where object_id in (select object_id from sys.objects where name = '" & SP & "')"

            Dim ds As New DataSet

            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, sql)

            Return ds
        End Function

        Public Function DynamicSQL(ByVal para_ds As DataSet, ByVal spname As String) As DataSet
            Dim ds As New DataSet
            Dim sqlParams(para_ds.Tables(0).Rows.Count - 1) As SqlParameter
            For i As Integer = 0 To para_ds.Tables(0).Rows.Count - 1
                sqlParams(i) = New SqlParameter(para_ds.Tables(0).Rows(i).Item("Parameter_name").ToString, para_ds.Tables(0).Rows(i).Item("data"))
            Next
            'sqlParams(0) = New SqlParameter("@ReportID", ReportID)
            'sqlParams(1) = New SqlParameter("@Insert_Type_ReportDependentCriteria", dt)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, spname, sqlParams)
            Return ds
        End Function

    End Class
End Namespace