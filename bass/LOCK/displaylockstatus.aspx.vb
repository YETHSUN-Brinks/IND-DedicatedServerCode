Imports System.Data.SqlClient
Imports BAIPL.DataAccessLayer.SqlHelper
Imports System.Data
Imports System
Namespace BASS
    Partial Class displaylockstatus
        Inherits System.Web.UI.Page
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Try
                If Not Page.IsPostBack Then
                    'Call BindDG()
                    Me.dgatm.CurrentPageIndex = 0
                    Me.dgatm.PagerStyle.Mode = PagerMode.NumericPages
                    Me.dgatm.PageSize = 20 'PAGE_SIZE
                    Me.dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                    Call BindBranch()
                    Call BindLockDG(" where branchid=-1 ")
                End If
            Catch ex As Exception
                TrapError(ex)
            End Try
        End Sub
        Private Sub BindLockDG(ByVal WhereClause As String)
            Dim sqlparam(1) As SqlParameter
            Dim ds As New DataSet
            sqlparam(0) = New SqlParameter("@whereclause", WhereClause)
            'sqlparam(0) = New SqlParameter("@whereclause", "")
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetAtmLockStatus1_Test", sqlparam)
            'ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.StoredProcedure, "SP_GetAtmLockStatus", sqlparam)
            Me.dgatm.DataSource = ds
            Me.dgatm.DataBind()
            Call PagePosition.PageInfo(Me.dgatm.PageCount, Me.dgatm.CurrentPageIndex, ds.Tables(0).Rows.Count)
        End Sub
        Public Function GetDate(ByVal mydate As Date) As String
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Return objcommon.getBritishFormatDate(mydate)
        End Function
        Private Function WhereClause() As String
            Dim StrBuilder As New StringBuilder
            Dim objCommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            If Me.ddlbranch.SelectedItem.Value <> 0 Then
                If StrBuilder.Length = 0 Then StrBuilder.Append(" where branchid=" & Me.ddlbranch.SelectedItem.Value) Else StrBuilder.Append(" and branchid=" & Me.ddlbranch.SelectedItem.Value)
            Else
                StrBuilder.Append(" where branchid in (" & Session("branchids") & ")")
            End If

            If Me.txtatmnumber.Text <> "" Then
                If StrBuilder.Length = 0 Then StrBuilder.Append(" where atmnumber like '%" & Me.txtatmnumber.Text & "%'") Else StrBuilder.Append(" and atmnumber like '%" & Me.txtatmnumber.Text & "%'")
            End If

            If Me.txtdate.Text <> "" Then
                If StrBuilder.Length = 0 Then StrBuilder.Append(" where transactiondate = '" & objCommon.GetUSFormatDate(Me.txtdate.Text) & "'") Else StrBuilder.Append(" and transactiondate = '" & objCommon.GetUSFormatDate(Me.txtdate.Text) & "'")
            End If

            If Me.ddllocktype.SelectedItem.Value <> 0 Then
                If StrBuilder.Length = 0 Then StrBuilder.Append(" where locktype='" & Me.ddllocktype.SelectedItem.Text & "'") Else StrBuilder.Append(" and locktype='" & Me.ddllocktype.SelectedItem.Text & "'")
            End If

            If Me.ddlsystem.SelectedItem.Value <> 0 Then
                If StrBuilder.Length = 0 Then StrBuilder.Append(" where systemname='" & Me.ddlsystem.SelectedItem.Text & "'") Else StrBuilder.Append(" and systemname='" & Me.ddlsystem.SelectedItem.Text & "'")
            End If
            objCommon.Dispose()
            Return StrBuilder.ToString()
        End Function
        Private Sub BindBranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Me.ddlbranch.DataSource = obj.Getbranch(True)
            Me.ddlbranch.DataBind()
            obj.Dispose()
        End Sub

        Private Sub BindDG()
            Dim myds As New DataSet
            Dim Table1 As New DataTable
            Dim row1, row2, row3 As DataRow
            Dim atmnumber As New DataColumn("atmnumber", System.Type.GetType("System.String"))
            Dim branch As New DataColumn("branch", System.Type.GetType("System.String"))
            Dim runno As New DataColumn("runno", System.Type.GetType("System.String"))
            Dim rundate As New DataColumn("rundate", System.Type.GetType("System.String"))
            Dim lockstatus As New DataColumn("lockstatus", System.Type.GetType("System.String"))
            Dim dailyrunatmid As New DataColumn("dailyrunatmid", System.Type.GetType("System.Int64"))
            Dim locktype As New DataColumn("locktype", System.Type.GetType("System.String"))

            Table1.Columns.Add(atmnumber)
            Table1.Columns.Add(branch)
            Table1.Columns.Add(runno)
            Table1.Columns.Add(rundate)
            Table1.Columns.Add(lockstatus)
            Table1.Columns.Add(dailyrunatmid)
            Table1.Columns.Add(locktype)

            Dim mycolumn(2) As DataColumn
            mycolumn(0) = Table1.Columns("dailyrunatmid")
            mycolumn(1) = Table1.Columns("branch")
            Table1.PrimaryKey = mycolumn

            row1 = Table1.NewRow()
            row1("atmnumber") = "ICICI001"
            row1("branch") = "ANDHERI"
            row1("runno") = "01/01/01"
            row1("rundate") = "10/11/2008"
            row1("lockstatus") = "CLOSED"
            row1("dailyrunatmid") = 1
            row1("locktype") = "S&G"
            Table1.Rows.Add(row1)

            row2 = Table1.NewRow()
            row2("atmnumber") = "ICICI002"
            row2("branch") = "ANDHERI"
            row2("runno") = "01/01/01"
            row2("rundate") = "10/11/2008"
            row2("lockstatus") = "Open From eCall System"
            row2("dailyrunatmid") = 2
            row2("locktype") = "CENCON"
            Table1.Rows.Add(row2)

            row3 = Table1.NewRow()
            row3("atmnumber") = "ICICI003"
            row3("branch") = "ANDHERI"
            row3("runno") = "01/01/01"
            row3("rundate") = "10/11/2008"
            row3("lockstatus") = "Reassigne"
            row3("dailyrunatmid") = 3
            row3("locktype") = "FIXED"
            Table1.Rows.Add(row3)

            myds.Tables.Add(Table1)

            Me.dgatm.DataSource = myds
            Me.dgatm.DataBind()



        End Sub

        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Try
                Me.dgatm.CurrentPageIndex = 0
                Call BindLockDG(WhereClause())
            Catch ex As Exception
                TrapError(ex)
            End Try
        End Sub
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError

        Protected Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            Me.dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindLockDG(WhereClause())
        End Sub

        Protected Sub CmdHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmdHome.Click
            Response.Redirect("../default.aspx")
        End Sub
    End Class

End Namespace
