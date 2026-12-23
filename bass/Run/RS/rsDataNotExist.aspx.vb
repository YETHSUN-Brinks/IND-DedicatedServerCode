Imports System.Data.SqlClient
Imports BASS
Namespace BASS
    Partial Class rsDataNotExist
        Inherits System.Web.UI.Page
        Private drid As String
        Private drrundate As String
        Private Image As String
        Private Image_Name As String
        Private table As New DataTable

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            If Not Page.IsPostBack Then

                drid = Request.QueryString("id")
                drrundate = Request.QueryString("rundate")
                Dim obj As SqlDataReader = CheckCBRExist(drid, drrundate)
                table.Load(obj)
                dgatm.DataSource = table
                dgatm.DataBind()
            End If

            'Dim ordertbl As New DataTable=obj.
        End Sub
        Public Function CheckCBRExist(ByVal drid As String, ByVal drrundate As String) As SqlDataReader

            Dim sqlParams(3) As SqlParameter
            'Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@dailyrunid", drid)
            sqlParams(1) = New SqlParameter("@rundate", drrundate)

            sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Xml, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_CheckCBRExist", sqlParams)
            'RetValue = sqlParams(4).Value
            sqlParams = Nothing
            ' Return RetValue
        End Function
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            'Dim ordertbl As New DataTable = myds.tables(0)

            Dim myview As New DataView
            myview = table.DefaultView
            myview.Sort = " DESC"
            dgatm.DataSource = myview
        End Sub
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy ")
        End Function
        Public Function ConvertFormatTime(ByVal Dte As DateTime) As String
            Return Format(Dte, "HH:mm")
        End Function

        Public Function ConvertFormatDate(ByVal Dte As DateTime) As String
            Return Format(Dte, "dd/MM/yyyy")
        End Function

        'Private Overloads Sub BindRSList(ByVal ComandName As String)
        '    Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun

        '    objrslist.WhereClause = lblsearch.Text & " and iscompleted=1 and isclose in (0,2) "
        '    If Not ComandName Is Nothing Then SortOrder = ComandName
        '    ' Toggle sort order
        '    If Not SortAscending Then
        '        objrslist.OrderBy = "Order by " & SortOrder & " desc "
        '        Image = IMAGE_DOWN1
        '    Else
        '        objrslist.OrderBy = "Order by " & SortOrder
        '        Image = IMAGE_UP1
        '    End If
        '    Dim GetVeh As ArrayList = objrslist.GetDailyRun()
        '    dgatm.DataSource = GetVeh
        '    dgatm.DataBind()
        '    ' Get and Sets the record count and page defenition
        '    Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetVeh.Count)

        'End Sub
        'Private Property SortOrder() As String
        '    Get
        '        Dim o As Object = ViewState("SortOrder")
        '        If o Is Nothing Then
        '            Return [String].Empty
        '        End If
        '        Return CStr(o)
        '    End Get
        '    Set(ByVal Value As String)
        '        If Value = SortOrder Then
        '            ' same as current sort file, toggle sort direction
        '            SortAscending = Not SortAscending
        '        End If
        '        ViewState("SortOrder") = Value
        '    End Set
        'End Property

        '*********************************************************************
        '
        ' SortAscending property is tracked in ViewState
        '
        '*********************************************************************
        Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set

        End Property
    End Class
End Namespace
