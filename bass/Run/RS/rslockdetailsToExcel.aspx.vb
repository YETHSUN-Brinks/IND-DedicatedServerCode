Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Imports System.IO.StringWriter


Namespace BASS
    Partial Class Run_RS_rslockdetailsToExcel
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Image As String
        Private Image_Name As String
        Private _interfaceid As Integer

        Private Property Interfaceid() As Integer
            Get
                Return _interfaceid
            End Get
            Set(ByVal value As Integer)
                _interfaceid = value
            End Set
        End Property


        Private Sub EXCEL()
            Response.Clear()
            Response.Buffer = True
            Response.ContentType = "application/vnd.ms-excel"
            Response.Charset = ""
            Me.EnableViewState = False
            Dim oStringWriter As New System.IO.StringWriter()
            Dim oHtmlTextWriter As New System.Web.UI.HtmlTextWriter(oStringWriter)
            Page.RenderControl(oHtmlTextWriter)
            Response.Write(oStringWriter.ToString())
            Response.[End]()
        End Sub

        Private Sub BindLockDG(ByVal WhereClause As String, ByVal Interface_id As String)
            Dim sqlparam(2) As SqlParameter
            Dim ds As New DataSet
            sqlparam(0) = New SqlParameter("@whereclause", WhereClause)
            sqlparam(1) = New SqlParameter("@interface", Interface_id)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetAtmLockLogReport", sqlparam)
            Dim dv As DataView = ds.Tables(0).DefaultView
            If Session("Openflag") = 1 Then
                dv.RowFilter = "LockStatus = 'Open'"
            End If
            Session("Openflag") = Nothing
            Session("ex_where") = Nothing
            Session("ex_Int") = Nothing

            dv.Sort = "rundate,runno,atmnumber,transactiondatetime"
            Me.dgatm.DataSource = dv
            Me.dgatm.DataBind()
        End Sub

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Call BindLockDG(Session("ex_where"), Session("ex_Int"))
            Call EXCEL()

        End Sub

        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy ")
        End Function

    End Class
End Namespace

