Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Namespace BASS
    Public Class drmultipleamt
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Image As String
        Private Image_Name As String
        Private dailyrunatmids As String
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Master.Page.Title = "Route Sheet Data Entry"
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    'Dim BassMst As MPBASSMain = Me.Master
                    'RetValue = BassMst.GetPermission("rslist.aspx")
                    Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                    Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                    Call bindbranch()
                    Call bindCust(-1)
                    ddlbranch.ClearSelection()
                    'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                        ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    End If
                    'lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"

                    '  lblsearch.Text = " where rundate =' " & Now.Today & " ' and branchid=" & Session("branchid")
                    'lblsearch.Text = session("BRANCH_IDS")
                    If Request.QueryString("flg") = 1 Then
                        lblsearch.Text = " where dailyrunid='" & Request.QueryString("id") & "'"
                        Call BindRSList("runno")
                    ElseIf Request.QueryString("flg") = 2 Then
                        lblsearch.Text = " where dailyrunid='-1'"
                        Call BindRSList("runno")
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            End Try

        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindCust(ByVal branchid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.BillToCustDt
            'If billcust <> "" Then
            '    obj.WhereClause = " where branchid in(" & branchid & ") and billtocustomerid in (" & billcust & ")"

            'Else
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where branchid = " & branchid
            'End If
            ddlcst.DataSource = obj.GetdistBillCust()
            Me.ddlcst.DataBind()
            obj.Dispose()

        End Sub
        Private Overloads Sub BindRSList(ByVal ComandName As String)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.RouteLiab
            Dim obj As New BAIPL.DataAccessLayer.SqlHelper

            objrslist.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objrslist.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                objrslist.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If
            Dim GetVeh As ArrayList = objrslist.GetDailyRunAtmAmount()
            dgatm.DataSource = GetVeh
            dgatm.DataBind()

            If GetVeh.Count > 0 Then
                Me.ibsubmit.Disabled = False
                Me.ibsubmitexit.Disabled = False
            Else
                Me.ibsubmit.Disabled = True
                Me.ibsubmitexit.Disabled = True
            End If


            ' Get and Sets the record count and page defenition
            'Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetVeh.Count)
        End Sub
        Private Function GetDataGridItem() As DataSet
            Dim dgr As DataGridItem
            Dim ds As New DataSet
            Dim t_dailyrunatm As New DataTable
            t_dailyrunatm.TableName = "t_dailyrunatm"
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
            Dim sda As New SqlDataAdapter
            Dim sc As New SqlCommand()
            Dim sqlparam(3) As SqlParameter

            sc.Connection = conn
            sc.CommandType = CommandType.StoredProcedure
            sc.CommandText = "SP_UpdateDailyRunAtmAmount"

            sqlparam(0) = New SqlParameter("@dailyrunatmid", SqlDbType.BigInt)
            sqlparam(0).SourceColumn = "dailyrunatmid"
            sqlparam(0).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(0))

            sqlparam(1) = New SqlParameter("@atmamount", SqlDbType.Int)
            sqlparam(1).SourceColumn = "atmamount"
            sqlparam(1).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(1))

            sqlparam(2) = New SqlParameter("@modifiedby", SqlDbType.Int)
            sqlparam(2).SourceColumn = "modifiedby"
            sqlparam(2).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(2))


            Dim dailyrunatmid As New DataColumn("dailyrunatmid", System.Type.GetType("System.Int64"))
            Dim atmamount As New DataColumn("atmamount", System.Type.GetType("System.Int64"))
            Dim modifiedby As New DataColumn("modifiedby", System.Type.GetType("System.Int64"))

            t_dailyrunatm.Columns.Add(dailyrunatmid)
            t_dailyrunatm.Columns.Add(atmamount)
            t_dailyrunatm.Columns.Add(modifiedby)
            Dim dr As DataRow
            For Each dgr In Me.dgatm.Items
                dr = t_dailyrunatm.NewRow()
                'dr.AcceptChanges()
                dr.BeginEdit()
                dr("dailyrunatmid") = Me.dgatm.DataKeys(dgr.ItemIndex)
                dr("atmamount") = CType(dgr.Cells(4).FindControl("lbledt"), TextBox).Text
                dr("modifiedby") = Session("userid")

                dr.EndEdit()
                t_dailyrunatm.Rows.Add(dr)
            Next

            ds.Tables.Add(t_dailyrunatm)
            sda.UpdateCommand = sc
            sda.Update(ds, "t_dailyrunatm")

        End Function
        
        Private Function GetDataGridDataSet() As DataTable
            Dim t_dailyrunatm As New DataTable
            Dim dgr As DataGridItem
            t_dailyrunatm.TableName = "t_dailyrunatm"
            Dim dailyrunatmid As New DataColumn("dailyrunatmid", System.Type.GetType("System.Int64"))
            Dim atmamount As New DataColumn("atmamount", System.Type.GetType("System.Int64"))
            Dim modifiedby As New DataColumn("modifiedby", System.Type.GetType("System.Int64"))

            t_dailyrunatm.Columns.Add(dailyrunatmid)
            t_dailyrunatm.Columns.Add(atmamount)
            t_dailyrunatm.Columns.Add(modifiedby)
            Dim dr As DataRow
            For Each dgr In Me.dgatm.Items
                dr = t_dailyrunatm.NewRow()
                dr("dailyrunatmid") = Me.dgatm.DataKeys(dgr.ItemIndex)
                dailyrunatmids = Me.dgatm.DataKeys(dgr.ItemIndex) & "," & dailyrunatmids
                dr("atmamount") = CType(dgr.Cells(4).FindControl("lbledt"), TextBox).Text
                dr("modifiedby") = Session("userid")
                t_dailyrunatm.Rows.Add(dr)
            Next
            Return t_dailyrunatm
        End Function
        Private Sub GetChange()
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
            Dim dt As New DataTable
            dt = GetDataGridDataSet()

            Dim where As String = "where dailyrunatmid in (" & dailyrunatmids.Substring(0, dailyrunatmids.Length - 1) & ")"
            Dim sda As New SqlDataAdapter("select dailyrunatmid,convert(int,atmamount) as atmamount,modifiedby,type from V_DailyRunAtmStopAmount " & where, conn)
            Dim sc As New SqlCommand()
            sda.UpdateCommand = sc
            sc.Connection = conn
            sc.CommandText = "SP_UpdateDailyRunAtmStopAmount"
            sc.CommandType = CommandType.StoredProcedure
            Dim sqlparam(4) As SqlParameter

            sqlparam(0) = New SqlParameter("@dailyrunstopatmid", SqlDbType.BigInt)
            sqlparam(0).SourceColumn = "dailyrunatmid"
            sqlparam(0).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(0))

            sqlparam(1) = New SqlParameter("@amount", SqlDbType.Int)
            sqlparam(1).SourceColumn = "atmamount"
            sqlparam(1).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(1))

            sqlparam(2) = New SqlParameter("@type", SqlDbType.VarChar)
            sqlparam(2).SourceColumn = "type"
            sqlparam(2).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(2))

            sqlparam(3) = New SqlParameter("@modifiedby", SqlDbType.Int)
            sqlparam(3).SourceColumn = "modifiedby"
            sqlparam(3).SourceVersion = DataRowVersion.Current
            sc.Parameters.Add(sqlparam(3))

            Dim ds As New DataSet()
            sda.Fill(ds, "DailyRunAmount")
            
            For Each row As DataRow In dt.Rows
                Dim myrow() As DataRow = ds.Tables(0).Select("dailyrunatmid=" & row("dailyrunatmid"))
                myrow(0).Item("atmamount") = row("atmamount")
                myrow(0).Item("modifiedby") = row("modifiedby")
            Next
            'Dim tempds As New DataSet
            'tempds = ds.GetChanges()
            sda.Update(ds, "DailyRunAmount")
            ds.AcceptChanges()

            sda.Dispose()
            sc.Dispose()
            conn.Close()


        End Sub
        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound

            Dim lbupdate As LinkButton
            Dim ibsort As ImageButton
            Dim dailyrunid As String
            Dim lbledt As TextBox


            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                   
                Case ListItemType.Item
                    dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)
                    lbledt = CType(e.Item.FindControl("lbledt"), TextBox)
                    lbledt.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    'hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = EDIT_RECORD

                Case (ListItemType.AlternatingItem)
                    dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)
                    lbledt = CType(e.Item.FindControl("lbledt"), TextBox)
                    lbledt.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    'hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = EDIT_RECORD
                Case ListItemType.Footer

                    lbupdate = CType(e.Item.FindControl("lbupdate"), LinkButton)
            End Select
        End Sub 'dgatm_ItemDataBound
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy ")
        End Function
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                strQuery.Append(Session("BRANCH_IDS"))
                ' Search on Location
                If Not Me.rundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where rundate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'") Else strQuery.Append(" and rundate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'")
                End If

                If Not Me.txtrunno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where runno ='" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'") Else strQuery.Append(" and runno = '" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'")
                End If


                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedValue)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue))
                End If

                If Convert.ToInt32(Me.ddlcst.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where customerid=" & ObjCommon.StringHandler(ddlcst.SelectedValue)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcst.SelectedValue))
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records

                Call BindRSList(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
        End Sub

        Private Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property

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
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            ' GlobelFunction.SetGridColour(e)
        End Sub
        Private Sub dgatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.ItemCommand
            If e.CommandName = "Update" Then
                Try
                Catch ex As Exception
                    TrapError(ex)
                End Try

            End If
        End Sub
        Public Sub delete(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)

        End Sub
        Function CloseLockSNG(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim i As New Collection
            obj.WhereClause = "where (upperlockid=3 or lowerlockid=3) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            objsng.dispid = Session("UserName")
            objsng.dailyrunid = dailyrunid
            objsng.statusid = 17
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                ds = objsng.dsItmClose(itm)
                Return objsng.GetCloseLockWithTouchKey(ds)
            End If
        End Function
        Function CloseLockCenCon(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            objcen.dispid = Session("UserName")
            objcen.dailyrunid = dailyrunid
            objcen.statusid = 17
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            obj.WhereClause = "where (upperlockid=2 or lowerlockid=2) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                objcen.dsItmClose(itm)
            End If
        End Function

        Protected Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindRSList(Nothing)
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindCust(ddlbranch.SelectedItem.Value)
        End Sub

        Protected Sub ibsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibsubmit.ServerClick
            Call GetChange()
            Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            'Dim ds As New DataSet
            'ds = GetDataGridItem()

        End Sub

        Protected Sub ibsubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibsubmitexit.ServerClick
            Call GetChange()
            Dim jscript = "<script language=JavaScript>window.close();window.opener.location.reload(true);</script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        End Sub
    End Class
End Namespace
