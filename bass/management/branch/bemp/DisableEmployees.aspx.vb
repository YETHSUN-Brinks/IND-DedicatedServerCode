Imports System.Data
Imports System.Data.SqlClient
Imports BASS

Partial Class DisableEmplyoees
    Inherits System.Web.UI.Page
    'Dim txtStartTime1 As New TextBox, txtEndTime1 As New TextBox

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Dim dt1 As New DataTable, strQuery As String = ""
            
            Call bindbranch()

            Call GetDetails()

        End If
    End Sub
    Protected Sub GetDetails()
        Try
            Dim dt As New DataTable, strQuery As String = ""

            'strQuery = "select distinct U.Userid,E.employeeid, B.branchname,ltrim(rtrim(E.fname +' '+E.mname+' '+E.lname)) as EmpName,E.employeecode,U.username,E.EmployeeRollType,U.lastlogin,"
            'strQuery += " DATEDIFF(day,U.lastlogin,GETDATE()) as NoOfDays from T_Employee E "
            'strQuery += " inner join T_Usermst U on U.empid=E.employeeid"
            'strQuery += " inner join V_Branch B on B.branchid=E.branchid  "
            'strQuery += " where DATEDIFF(day,U.lastlogin,GETDATE()) >=90    "
            ''strQuery += "where U.statusid=36 and u.agencyid=1 and u.isdeleted=0 and lastlogin < DATEADD(DAY,-90, convert(date,GETDATE())) "
            ''strQuery += " and isnull(u.deletedon,dateadd(d,1,GETDATE())) > GETDATE() and u.addedon <= GETDATE() "

            'If ddlbranch.SelectedItem.Text <> "--Select--" Then
            '    strQuery += " and E.branchid=" & ddlbranch.SelectedValue & ""
            'End If
            ''strQuery += " order by DATEDIFF(day,U.lastlogin,GETDATE()) desc"

            strQuery = "Exec sp_GetDormatUsersDets '" & ddlbranch.SelectedValue & "'"
            dt = GetDatatable(strQuery)
            'If dt.Rows.Count > 0 Then
            grdEmp.DataSource = Nothing
            grdEmp.DataSource = dt
            ViewState("dt") = dt
            grdEmp.DataBind()
            'End If
            lblCount.Text = dt.Rows.Count
            'grdEmp.AllowPaging = False

           

        Catch

        End Try
    End Sub
    'Protected Sub OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs)
    '    grdEmp.PageIndex = e.NewPageIndex
    '    Call GetDetails()
    'End Sub
    Sub bindbranch()
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = Objbranch.Getbranch(True)
        ddlbranch.DataBind()

        Objbranch.Dispose()

        Dim strQuery As String = "", dt As New DataTable

        strQuery = "select rejectedreasonid,rejectedreason from T_RejectedReason where parentid in (283,285)"
        dt = GetDatatable(strQuery)

        If dt.Rows.Count > 0 Then
            ddlReason.DataSource = dt
            ddlReason.DataTextField = "rejectedreason"
            ddlReason.DataValueField = "rejectedreasonid"
            ddlReason.DataBind()
            ddlReason.Items.Insert(0, New ListItem("--Select--", "0"))
        End If
        ViewState("dt1") = dt
    End Sub
  
    Protected Sub ibsearch_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        Try
            Call GetDetails()
        Catch er As Exception
            TrapError(er)
       
        End Try
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub
   
  
    Public Function GetDatatable(ByVal strQuery As String) As DataTable

        Dim dt As New DataTable
        Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
        'Dim connStr As String = ConfigurationManager.AppSettings("connectionString")

        Dim con As New SqlConnection(connStr)
        con.Open()
        Dim cmd As New SqlCommand(strQuery, con)
        Dim da As New SqlDataAdapter(cmd)
        da.Fill(dt)

        Return dt
    End Function
   
   
   
    Protected Sub grdEmp_RowDataBound1(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles grdEmp.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim ddl = DirectCast(e.Row.FindControl("ddlReason"), DropDownList)
            Dim strQuery As String = "", dt As New DataTable

            'strQuery = "select rejectedreasonid,rejectedreason from T_RejectedReason where parentid in (283,285)"
            dt = ViewState("dt1")
            If dt.Rows.Count > 0 Then
                ddl.DataSource = dt
                ddlReason.DataTextField = "rejectedreason"
                ddlReason.DataValueField = "rejectedreasonid"
                ddl.DataBind()
                ddl.Items.Insert(0, New ListItem("--Select--", "0"))
            End If

        End If
    End Sub

    Protected Sub lbsubmit_ServerClick(sender As Object, e As System.EventArgs) Handles lbsubmit.ServerClick
        Try
            Dim employeeID As Integer = 0
            Dim blsave As Boolean = False, blChk As Boolean = False, blTik As Boolean = False
            Dim jscript As String

            For i As Integer = 0 To grdEmp.Rows.Count - 1
                Dim chk As CheckBox = grdEmp.Rows(i).FindControl("chkSelect")
                If chk.Checked = True Then
                    Dim remarks As String = TryCast(grdEmp.Rows(i).FindControl("txtRemarks"), TextBox).Text
                    Dim Id As Integer = TryCast(grdEmp.Rows(i).FindControl("ddlReason"), DropDownList).SelectedValue
                    If remarks = "" Or Id = 0 Then
                        grdEmp.Rows(i).BackColor = Color.SteelBlue
                        blChk = True
                    End If
                    blTik = True
                End If
            Next

            If blChk = True Then
                jscript = "<script language=JavaScript>alert('Please enter Remarks or Reason.')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                Exit Sub
            End If
            If blTik = False Then
                jscript = "<script language=JavaScript>alert('Please select atleast one record.')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                Exit Sub
            End If

            Dim dtNew As New DataTable
            dtNew.Columns.Add("employeeID")
            dtNew.Columns.Add("Remarks")
            dtNew.Columns.Add("ReasonID")
            dtNew.Columns.Add("Username")
            dtNew.Columns.Add("LastLoginDateTime")
            dtNew.Columns.Add("NoOfDaysNotLoggedIn")
            dtNew.Columns.Add("Action")
            dtNew.Columns.Add("LoggedBy")

            For i As Integer = 0 To grdEmp.Rows.Count - 1
                Dim chk As CheckBox = grdEmp.Rows(i).FindControl("chkSelect")
                If chk.Checked = True Then
                    Dim remarks As String = TryCast(grdEmp.Rows(i).FindControl("txtRemarks"), TextBox).Text
                    Dim Id As Integer = TryCast(grdEmp.Rows(i).FindControl("ddlReason"), DropDownList).SelectedValue
                    employeeID = Convert.ToInt32(grdEmp.DataKeys(i).Value)
                    
                    dtNew.Rows.Add(employeeID, remarks, Id, grdEmp.Rows(i).Cells(4).Text, grdEmp.Rows(i).Cells(6).Text, grdEmp.Rows(i).Cells(7).Text, "Disabled", Session("UserId"))
                    blsave = True
                End If
            Next

            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
            con.Open()


            Dim cmd As SqlCommand
            cmd = New SqlCommand("sp_UpdateEmployeeStatus", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@datatable", dtNew)
            'cmd.Parameters.AddWithValue("@Remarks", remarks)
            'cmd.Parameters.AddWithValue("@ReasonID", ID)
            'cmd.Parameters.AddWithValue("@Username", grdEmp.Rows(i).Cells(4).Text)
            ''cmd.Parameters.AddWithValue("@LastLoginDateTime", grdEmp.Rows(i).Cells(6).Text)
            ''cmd.Parameters.AddWithValue("@NoOfDaysNotLoggedIn", grdEmp.Rows(i).Cells(7).Text)
            'cmd.Parameters.AddWithValue("@LastLoginDateTime", "18/08/2016 11:25")
            'cmd.Parameters.AddWithValue("@NoOfDaysNotLoggedIn", 300)
            'cmd.Parameters.AddWithValue("@Action", "Disabled")
            'cmd.Parameters.AddWithValue("@LoggedBy", Session("UserId"))

            cmd.ExecuteNonQuery()
            con.Close()

            If blsave = True Then
                lblmessage.Text = "Data Updated Successfully"
                jscript = "<script language=JavaScript>alert('Data Updated Successfully.')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If
            Call GetDetails()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnApply_ServerClick(sender As Object, e As System.EventArgs) Handles btnApply.ServerClick
        For i As Integer = 0 To grdEmp.Rows.Count - 1
            Dim chk As CheckBox = grdEmp.Rows(i).FindControl("chkSelect")
            If chk.Checked = True Then
                Dim txtRemarks1 As TextBox = grdEmp.Rows(i).FindControl("txtRemarks")
                txtRemarks1.Text = txtRemarks.Text
                Dim ddlReason1 As DropDownList = grdEmp.Rows(i).FindControl("ddlReason")
                ddlReason1.SelectedValue = ddlReason.SelectedValue
                'Dim chk As CheckBox = grdEmp.Rows(i).FindControl("chkSelect")
                'If chk.Checked = False Then
                '    chk.Checked = True
                'Else
                '    chk.Checked = False
                'End If
            End If
        Next
        'Dim chkAll As CheckBox = grdEmp.HeaderRow.FindControl("chkSelectAll")
        'chkAll.Checked = True
        'If chkAll.Checked = False Then
        '    chkAll.Checked = True
        'Else
        '    chkAll.Checked = False
        'End If
    End Sub

    Protected Sub grdEmp_Sorting(sender As Object, e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles grdEmp.Sorting
        Dim sortingDirection As String = String.Empty
       If direction = SortDirection.Ascending Then
            direction = SortDirection.Descending
            sortingDirection = "Desc"
        ElseIf direction = SortDirection.Descending Then
            direction = SortDirection.Ascending
            sortingDirection = "Asc"
        End If

        Dim sortedView As New DataView(ViewState("dt"))
        'Dim sortedView As New DataView(ViewState("StopDetails"))
        If Convert.ToString(e.SortExpression) <> "Remarks" Then
            If Convert.ToString(e.SortExpression) <> "Reason" Then
                sortedView.Sort = Convert.ToString(e.SortExpression) + " " + sortingDirection
                If sortedView.Count > 0 Then
                    grdEmp.DataSource = sortedView
                    grdEmp.DataBind()
                End If
            End If
        End If
    End Sub

    Public Property direction() As SortDirection
        Get
            If ViewState("directionState") Is Nothing Then
                ViewState("directionState") = SortDirection.Ascending
            End If
            Return DirectCast(ViewState("directionState"), SortDirection)
        End Get
        Set(value As SortDirection)
            ViewState("directionState") = value
        End Set
    End Property

    Protected Sub btnExport_Click(sender As Object, e As System.EventArgs) Handles btnExport.Click
        Dim ds As New DataSet
        'ds = TryCast(ViewState("dt"), DataSet)
        ds.Tables.Add(ViewState("dt"))
        If ds.Tables(0).Rows.Count <> 0 Then

            Dim attachment As String = "attachment; filename=DormatUsers.xls"
            Response.ClearContent()
            Response.AddHeader("content-disposition", attachment)
            Response.ContentType = "application/vnd.ms-excel"
            Dim tab As String = ""

            For j As Integer = 2 To ds.Tables(0).Columns.Count - 1
                Response.Write(tab + ds.Tables(0).Columns(j).ColumnName)
                tab = vbTab
            Next

            Response.Write(vbLf)
            Dim i As Integer
            For Each dr As DataRow In ds.Tables(0).Rows
                tab = ""
                For i = 2 To ds.Tables(0).Columns.Count - 1
                    Response.Write(tab & dr(i).ToString())
                    tab = vbTab
                Next
                Response.Write(vbLf)
            Next

            Response.[End]()
        End If
    End Sub
End Class
