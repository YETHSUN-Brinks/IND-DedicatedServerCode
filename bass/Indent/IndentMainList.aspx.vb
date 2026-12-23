Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports BASS
Partial Class IndentMainList
    Inherits System.Web.UI.Page
    Public cn As New SqlConnection
    Public cmd As New SqlCommand
    Public da As New SqlDataAdapter
    Public ds As New DataSet
    Public Flag As String

    '-------------------------
    Private Image_Name As String = Nothing
    Private Image As String
    Dim IMAGE_DOWN As String = Server.MapPath("~/images/down.gif")
    Dim IMAGE_UP As String = Server.MapPath("~/images/up.gif")
    Public ReadOnly PAGE_SIZE As Int16 = 20
    Private bSearch As Boolean
    Public currpage As Integer
    Private ViewFlag As Boolean

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim RetValue As Integer
            ' Master.Page.Title = "Indent List"
            Me.lblheader.Text = "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                "<tr> " & _
                                 "<td valign=top><img src=" & Application("APPLICATION_PATH") & "/images/logo.gif border=0 ></td>" & _
                                 "<td width=100%>" & _
                                  "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                   "<tr>" & _
                                    "<td width=100% align=center>" & _
                                           "<font size=5 color=#ffffff face=Impact> Brinks </font>" & _
                                           "<font size=5 color=#ffffff face=impact>" & _
                                             "<i>e</i>" & _
                                           "</font>" & _
                                           "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" & _
                                           "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                                           "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                                           "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " Server</font>" & _
                                         "</td>" & _
                                   "</tr>" & _
                                   "<tr>" & _
                                    "<td width=100% valign=bottom>" & _
                                     "<table cellspacing=2 cellpadding=1 border=0 width=100%>" & _
                                      "<tr>" & _
                                       "<td width=85%>&nbsp;</td>" & _
                                       "<td><a href=# title=Help>Help</a></td>" & _
                                       "<td><a href=# title=Contact>Contact</a></td>" & _
                                      "</tr>" & _
                                     "</table>" & _
                                    "</td>" & _
                                   "</tr>" & _
                                  "</table>" & _
                                 "</td>" & _
                                "</tr>" & _
                               "</table>"

            If Not Page.IsPostBack Then
                'Dim BassMst As New MPBASSMain
                'RetValue = 1
                'RetValue = BassMst.GetPermission("IndentMainList.aspx")
                ObjAuthorize.PageName = "IndentMainList.aspx"
                ObjAuthorize.GroupId = Session("GroupId")
                ObjAuthorize.UserName = Session("UserName")
                RetValue = ObjAuthorize.GetPermission
                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then
                        'SortOrder = "replenishmentdate"
                        Session("IsAddAllowed") = (RetValue And 2) / 2
                        Session("IsEditAllowed") = (RetValue And 4) / 4
                        Session("IsDeleteAllowed") = (RetValue And 8) / 8
                        dgIndent.CurrentPageIndex = 0
                        txtIndentDate.Text = DateTime.Now.Date.ToString("dd/MM/yyyy")
                        txtReplinishmentdt.Text = DateTime.Now.Date.ToString("dd/MM/yyyy") '[String].Format("{0:dd-MM-yyyy}", DateTime.Now.Date.ToString())
                        dgIndent.PagerStyle.Mode = PagerMode.NumericPages
                        dgIndent.PageSize = PAGE_SIZE
                        dgIndent.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                        'lblsearch.Text = " where statusid=46 "
                        lblsearch.Text = " where 1=2"  '& " and branchid = " & Session("branchid")
                        Call BindIndent("replenishmentdate")
                        'lbDelete.Attributes.Add("onclick", "return getconfirm();")
                        lbDelete.Attributes.Add("onclick", " return getconfirmDelete(this.checked,this.id,'ChkIndent');")
                        txtOrderNo.Attributes.Add("OnKeypress", ONLY_NUMBER)
                        'txtAtm.Attributes.Add("OnKeypress",)
                        bindBranch()
                        BindBillingCust()
                        BindCustomer(-1, -1)
                        If Session("IsAddAllowed") Then
                            lbUpload.Visible = True
                        Else
                            lbUpload.Visible = False
                        End If
                        If Session("IsDeleteAllowed") Then
                            lbDelete.Visible = True
                        Else
                            lbDelete.Visible = False
                        End If

                    End If
                    End If
            End If

        Catch ex As Exception
            Call TrapError(ex)
        Finally
            If ViewFlag Then Server.Transfer("../blankpage.aspx")
        End Try
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub


    Private Sub bindBranch()
        Dim obj As New BrinksArya.BusinessLogicLayer.Branch
        obj.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = obj.Getbranch(True)
        ddlbranch.DataBind()
        obj.Dispose()
    End Sub
    Sub BindBillingCust()
        Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        objbillingcust.OrderBy = " Order by billtocustomer"
        'objbillingcust.WhereClause = " where branchid=" & branchid
        ddlbillingcust.DataSource = objbillingcust.GetAtmBillToCustomer(True)
        ddlbillingcust.DataBind()
        objbillingcust.Dispose()
    End Sub
    Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
        Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
        objcust.OrderBy = " Order by customername"
        objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid

        ddlcitcustomer.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
        ddlcitcustomer.DataBind()
        objcust.Dispose()
    End Sub


    Private Overloads Sub BindIndent(ByVal ComandName As String)
        Dim ObjIndent As New BrinksArya.BusinessLogicLayer.Indent
        'Try
        'Objcit.WhereClause = lblsearch.Text

        Dim _WhereClause As String
        _WhereClause = lblsearch.Text

        If Not ComandName Is Nothing Then SortOrder = ComandName
        ' Toggle sort order
        If Not SortAscending Then
            ObjIndent.OrderBy = " Order by " & SortOrder & " desc "
            Image = IMAGE_DOWN
        Else
            ObjIndent.OrderBy = " Order by " & SortOrder
            Image = IMAGE_UP
        End If
        Dim dt1 As New DataTable("Indent")
        Try
            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim cmd1 As New SqlCommand("SP_AtmIndentDetailX", con)
            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999

            cmd1.Parameters.Add("@WhereClause", SqlDbType.NVarChar)
            cmd1.Parameters("@WhereClause").Value = Convert.ToString(_WhereClause + ObjIndent.OrderBy)
            Dim rdr = cmd1.ExecuteReader()

            Dim ds1 As New DataSet()

            dt1.Load(rdr)
            ds1.Tables.Add(dt1)

            dgIndent.DataSource = dt1
            dgIndent.DataBind()
        Catch ex As Exception
            TrapError(ex)
        End Try

        ' Get and Sets the record count and page defenition
        Call PagePosition.PageInfo(dgIndent.PageCount, dgIndent.CurrentPageIndex, dt1.Rows.Count)
        ObjIndent.Dispose()
        'Catch ex As Exception
        '    Call TrapError(ex)
        'End Try
    End Sub 'BindCitLoc
    Private Overloads Sub BindIndentArchive(ByVal ComandName As String)
        Dim ObjIndent As New BrinksArya.BusinessLogicLayer.Indent
        'Try
        'Objcit.WhereClause = lblsearch.Text

        Dim _WhereClause As String
        _WhereClause = lblsearch.Text

        If Not ComandName Is Nothing Then SortOrder = ComandName
        ' Toggle sort order
        If Not SortAscending Then
            ObjIndent.OrderBy = " Order by " & SortOrder & " desc "
            Image = IMAGE_DOWN
        Else
            ObjIndent.OrderBy = " Order by " & SortOrder
            Image = IMAGE_UP
        End If
        Dim dt1 As New DataTable("Indent")
        Try
            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString1")))

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim cmd1 As New SqlCommand("SP_AtmIndentDetailX_Archive", con)
            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999

            cmd1.Parameters.Add("@WhereClause", SqlDbType.NVarChar)
            cmd1.Parameters("@WhereClause").Value = Convert.ToString(_WhereClause + ObjIndent.OrderBy)
            Dim rdr = cmd1.ExecuteReader()

            Dim ds1 As New DataSet()

            dt1.Load(rdr)
            ds1.Tables.Add(dt1)

            dgIndent.DataSource = dt1
            dgIndent.DataBind()
        Catch ex As Exception
            TrapError(ex)
        End Try

        ' Get and Sets the record count and page defenition
        Call PagePosition.PageInfo(dgIndent.PageCount, dgIndent.CurrentPageIndex, dt1.Rows.Count)
        ObjIndent.Dispose()
        'Catch ex As Exception
        '    Call TrapError(ex)
        'End Try
    End Sub

    Private Sub lbUpload_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbUpload.ServerClick
        'Server.Transfer("IndentUpload.aspx")
        Response.Redirect("IndentUpload.aspx")
    End Sub

    Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        Dim imgbtn As ImageButton = CType(sender, ImageButton)
        Image_Name = imgbtn.CommandArgument
        Call BindIndent(imgbtn.CommandName)
    End Sub

    Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim imgbtn As LinkButton = CType(sender, LinkButton)
        Image_Name = imgbtn.CommandArgument
        Call BindIndent(imgbtn.CommandName)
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


    Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
        Dim strQuery As New StringBuilder
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Try
            Dim dsReport As New DataSet
            Dim StrSql As String
            'Dim dt As DataTable
            'Dim chk As String
            Dim dtfrom As String
            Dim dtto As String
            dtfrom = txtIndentDate.Text
            dtto = txtReplinishmentdt.Text
            Dim dateAr() As String = Split(dtfrom, "/")
            Dim date1Ar() As String = Split(dtto, "/")
            Dim yr = dateAr(1) & "/" & dateAr(0) & "/" & dateAr(2)
            Dim yr1 = date1Ar(1) & "/" & date1Ar(0) & "/" & date1Ar(2)
            'yr = dateAr(2)
            'If Not Me.txtrunno.Text.Trim.Equals("") Then
            'If strQuery.Length = 0 Then strQuery.Append(" WHERE runno like '%" & Objcommon.StringHandler(txtrunno.Text) & "%'") Else strQuery.Append(" and runno like '%" & Objcommon.StringHandler(txtrunno.Text) & "%'")
            'End If
            StrSql = "select Archived_Date from T_AppNameWithLastArchivedDate where App_Name='Indent'"
            dsReport = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, StrSql)

            If yr <= dsReport.Tables(0).Rows(0).Item("Archived_Date") And yr1 <= dsReport.Tables(0).Rows(0).Item("Archived_Date") Then
                dgIndent.CurrentPageIndex = 0
                'strQuery.Append(Session("BRANCH_IDS"))

                'If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                'End If
                If Convert.ToInt32(ddlbillingcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE T_BillToCustomer.billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and T_BillToCustomer.billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcitcustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE T_Customer.customerid=" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value)) Else strQuery.Append(" and T_Customer.customerid =" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value))
                End If

                If ddlbranch.SelectedValue <> 0 Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where branchid = " & ddlbranch.SelectedValue)
                    Else
                        strQuery.Append(" and branchid = " & ddlbranch.SelectedValue)
                    End If
                End If

                If txtOrderNo.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where ind.orderno like '%" & txtOrderNo.Text & "%'")
                    Else
                        strQuery.Append(" and ind.orderno like '%" & txtOrderNo.Text & "%'")
                    End If
                End If

                If txtAtm.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where ind.custatmnumber like '%" & txtAtm.Text & "%'")
                    Else
                        strQuery.Append(" and ind.custatmnumber like '%" & txtAtm.Text & "%'")
                    End If
                End If

                ' added by vivek yadav

                If txtBrinksAtm.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where t_atm.atmnumber like '%" & txtBrinksAtm.Text & "%'")
                    Else
                        strQuery.Append(" and t_atm.atmnumber like '%" & txtBrinksAtm.Text & "%'")
                    End If
                End If
                ' end by vivek yadav
                If Not Me.txtIndentDate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where ind.indentdate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtIndentDate.Text)) & "'") Else strQuery.Append(" and ind.indentdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtIndentDate.Text)) & "'")
                End If

                If Not Me.txtReplinishmentdt.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where ind.replenishmentdate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtReplinishmentdt.Text)) & "'") Else strQuery.Append(" and ind.replenishmentdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtReplinishmentdt.Text)) & "'")
                End If

                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindIndentArchive(Nothing)
            Else
                dgIndent.CurrentPageIndex = 0
                'strQuery.Append(Session("BRANCH_IDS"))

                'If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                'End If
                If Convert.ToInt32(ddlbillingcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE T_BillToCustomer.billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and T_BillToCustomer.billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcitcustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE T_Customer.customerid=" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value)) Else strQuery.Append(" and T_Customer.customerid =" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value))
                End If

                If ddlbranch.SelectedValue <> 0 Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where branchid = " & ddlbranch.SelectedValue)
                    Else
                        strQuery.Append(" and branchid = " & ddlbranch.SelectedValue)
                    End If
                End If

                If txtOrderNo.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where ind.orderno like '%" & txtOrderNo.Text & "%'")
                    Else
                        strQuery.Append(" and ind.orderno like '%" & txtOrderNo.Text & "%'")
                    End If
                End If

                If txtAtm.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where ind.custatmnumber like '%" & txtAtm.Text & "%'")
                    Else
                        strQuery.Append(" and ind.custatmnumber like '%" & txtAtm.Text & "%'")
                    End If
                End If

                ' added by vivek yadav

                If txtBrinksAtm.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append(" where t_atm.atmnumber like '%" & txtBrinksAtm.Text & "%'")
                    Else
                        strQuery.Append(" and t_atm.atmnumber like '%" & txtBrinksAtm.Text & "%'")
                    End If
                End If
                ' end by vivek yadav
                If Not Me.txtIndentDate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where ind.indentdate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtIndentDate.Text)) & "'") Else strQuery.Append(" and ind.indentdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtIndentDate.Text)) & "'")
                End If

                If Not Me.txtReplinishmentdt.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where ind.replenishmentdate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtReplinishmentdt.Text)) & "'") Else strQuery.Append(" and ind.replenishmentdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtReplinishmentdt.Text)) & "'")
                End If

                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindIndent(Nothing)

            End If
        Catch er As Exception
            TrapError(er)
        Finally
            ObjCommon.Dispose()
        End Try
    End Sub 'ibsearch_Click

    Private Sub ddlbranchname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        Try
            Call BindCustomer(ddlbranch.SelectedItem.Value, ddlbillingcust.SelectedItem.Value)
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub

    Private Sub ddlbillingcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillingcust.SelectedIndexChanged
        Try
            Call BindCustomer(ddlbranch.SelectedItem.Value, ddlbillingcust.SelectedItem.Value)
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Sub

    Public Function SetDate(ByVal DT As Date) As String
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Return objcommon.getBritishFormatDate(DT)
        objcommon.Dispose()
    End Function

    'Protected Sub dgIndent_ItemCommand(source As Object, e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgIndent.ItemCommand
    '    If e.CommandName = "View" Then
    '        Dim indentID As String = e.CommandArgument.ToString()
    '        Dim ObjIndent As New BrinksArya.BusinessLogicLayer.Indent
    '        ObjIndent.indentid = indentID
    '        gvDetailsIndent.DataSource = ObjIndent.GetIndentDetails
    '        gvDetailsIndent.DataBind()
    '        lblBilltocustomer.Text = ObjIndent.GetIndentDetails.Tables(0).Rows(0).Item("billtocustomer").ToString()
    '        lblCustomername.Text = ObjIndent.GetIndentDetails.Tables(0).Rows(0).Item("customername").ToString()
    '        lblCustomerAtmnumber.Text = ObjIndent.GetIndentDetails.Tables(0).Rows(0).Item("custatmnumber").ToString()
    '        Me.mpeDetailsIndent.Show()
    '    End If
    'End Sub


    '********************************************************************
    'dgdepartment_PageIndexChanged()  when user navigates the data
    '********************************************************************
    Private Sub dgIndent_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgIndent.PageIndexChanged
        Dim strQuery As New StringBuilder
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Dim dsReport As New DataSet
        Dim StrSql As String
        'Dim dt As DataTable
        'Dim chk As String
        Dim dtfrom As String
        Dim dtto As String
        dtfrom = txtIndentDate.Text
        dtto = txtReplinishmentdt.Text
        Dim dateAr() As String = Split(dtfrom, "/")
        Dim date1Ar() As String = Split(dtto, "/")
        Dim yr = dateAr(1) & "/" & dateAr(0) & "/" & dateAr(2)
        Dim yr1 = date1Ar(1) & "/" & date1Ar(0) & "/" & date1Ar(2)
        'yr = dateAr(2)
        'If Not Me.txtrunno.Text.Trim.Equals("") Then
        'If strQuery.Length = 0 Then strQuery.Append(" WHERE runno like '%" & Objcommon.StringHandler(txtrunno.Text) & "%'") Else strQuery.Append(" and runno like '%" & Objcommon.StringHandler(txtrunno.Text) & "%'")
        'End If
        StrSql = "select Archived_Date from T_AppNameWithLastArchivedDate where App_Name='Indent'"
        dsReport = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, StrSql)

        If yr <= dsReport.Tables(0).Rows(0).Item("Archived_Date") And yr1 <= dsReport.Tables(0).Rows(0).Item("Archived_Date") Then
            dgIndent.CurrentPageIndex = 0
            'strQuery.Append(Session("BRANCH_IDS"))

            'If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
            'End If
            If Convert.ToInt32(ddlbillingcust.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE T_BillToCustomer.billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and T_BillToCustomer.billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))
            End If
            If Convert.ToInt32(ddlcitcustomer.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE T_Customer.customerid=" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value)) Else strQuery.Append(" and T_Customer.customerid =" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value))
            End If

            If ddlbranch.SelectedValue <> 0 Then
                If strQuery.Length = 0 Then
                    strQuery.Append(" where branchid = " & ddlbranch.SelectedValue)
                Else
                    strQuery.Append(" and branchid = " & ddlbranch.SelectedValue)
                End If
            End If

            If txtOrderNo.Text <> "" Then
                If strQuery.Length = 0 Then
                    strQuery.Append(" where ind.orderno like '%" & txtOrderNo.Text & "%'")
                Else
                    strQuery.Append(" and ind.orderno like '%" & txtOrderNo.Text & "%'")
                End If
            End If

            If txtAtm.Text <> "" Then
                If strQuery.Length = 0 Then
                    strQuery.Append(" where ind.custatmnumber like '%" & txtAtm.Text & "%'")
                Else
                    strQuery.Append(" and ind.custatmnumber like '%" & txtAtm.Text & "%'")
                End If
            End If

            ' added by vivek yadav

            If txtBrinksAtm.Text <> "" Then
                If strQuery.Length = 0 Then
                    strQuery.Append(" where t_atm.atmnumber like '%" & txtBrinksAtm.Text & "%'")
                Else
                    strQuery.Append(" and t_atm.atmnumber like '%" & txtBrinksAtm.Text & "%'")
                End If
            End If
            ' end by vivek yadav
            If Not Me.txtIndentDate.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" where ind.indentdate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtIndentDate.Text)) & "'") Else strQuery.Append(" and ind.indentdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtIndentDate.Text)) & "'")
            End If

            If Not Me.txtReplinishmentdt.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" where ind.replenishmentdate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtReplinishmentdt.Text)) & "'") Else strQuery.Append(" and ind.replenishmentdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.txtReplinishmentdt.Text)) & "'")
            End If

            If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")

            lblsearch.Text = strQuery.ToString
            dgIndent.CurrentPageIndex = e.NewPageIndex
            Call BindIndentArchive(Nothing)
        Else
            dgIndent.CurrentPageIndex = e.NewPageIndex
            Call BindIndent(Nothing)
        End If

    End Sub 'dgtm_PageIndexChanged

    Private Sub dgIndent_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgIndent.ItemDataBound
        Dim cmddel As ImageButton
        Dim hledit As HyperLink
        Dim ibsort As ImageButton
        Dim indentid As Integer
        Select Case e.Item.ItemType
            'Case ListItemType.Header
            '    If Not Image_Name Is Nothing Then
            '        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
            '        ibsort.ImageUrl = ".." & Imagel
            '        ibsort.Visible = True
            '    End If

            Case ListItemType.Item
                cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                cmddel.Attributes.Add("onclick", "return getconfirm();")
                indentid = dgIndent.DataKeys(e.Item.ItemIndex)

                hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                hledit.ToolTip = EDIT_RECORD
                hledit.NavigateUrl = "EditIndent.aspx?&id=" & indentid

            Case (ListItemType.AlternatingItem)
                cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                cmddel.Attributes.Add("onclick", "return getconfirm();")
                indentid = dgIndent.DataKeys(e.Item.ItemIndex)

                hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                hledit.ToolTip = EDIT_RECORD
                hledit.NavigateUrl = "EditIndent.aspx?&id=" & indentid

        End Select
    End Sub 'dgcitloc_ItemDataBound

    Public Sub dgIndent_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgIndent.DeleteCommand
        Dim indentid As Integer
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        indentid = dgIndent.DataKeys(e.Item.ItemIndex)
        Dim ExceptionId As Integer
        Dim ErrMsg As String = ""
        Try

            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            Dim IndentData As String = " "
            Dim cmd1 As New SqlCommand("SP_DeleteIndentX", con)
            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999
            cmd1.Parameters.Add("@Indentid", SqlDbType.VarChar)
            cmd1.Parameters("@Indentid").Value = Convert.ToString(indentid & ",")
            cmd1.Parameters.Add("@DeletedBY", SqlDbType.Int)
            cmd1.Parameters("@DeletedBY").Value = Convert.ToString(Session("UserId"))
            cmd1.Parameters.Add("@returnValue", SqlDbType.Xml)
            cmd1.Parameters("@returnValue").Direction = ParameterDirection.ReturnValue
            Dim rdr = cmd1.ExecuteNonQuery()

            Dim retval As Integer = 0
            retval = Convert.ToInt32(cmd1.Parameters("@returnValue").Value)
            If retval = 1 Then

                Call BindIndent(Nothing)
            Else

            End If

            If ExceptionId < 0 Then
                ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
            Else
                Call BindIndent(Nothing) ' Binds the datagrid with remainig record
            End If
        Catch er As Exception
            Call TrapError(er)
        Finally
            ObjCommon.Dispose()
            If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
        End Try
    End Sub

    Private Sub lbDelete_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbDelete.Click
        Dim indentids As String = " "
        Dim ExceptionId As Integer
        Dim ErrMsg As String = ""
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        Try

            For Each i As DataGridItem In dgIndent.Items
                Dim _chk As CheckBox = TryCast(i.FindControl("ChkIndent"), CheckBox)
                If (_chk.Checked = True) Then
                    Dim _lblIndentID As Label = TryCast(i.FindControl("hdnlblindentid"), Label)
                    indentids = indentids & _lblIndentID.Text & ","
                End If
            Next

            If String.IsNullOrEmpty(indentids.Trim()) Then

            Else
                Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                Dim IndentData As String = " "
                Dim cmd1 As New SqlCommand("SP_DeleteIndentX", con)
                cmd1.CommandType = CommandType.StoredProcedure
                cmd1.CommandTimeout = 999999
                cmd1.Parameters.Add("@Indentid", SqlDbType.VarChar)
                cmd1.Parameters("@Indentid").Value = Convert.ToString(indentids)
                cmd1.Parameters.Add("@DeletedBY", SqlDbType.Int)
                cmd1.Parameters("@DeletedBY").Value = Convert.ToString(Session("UserId"))
                Dim rdr = cmd1.ExecuteReader()
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindIndent(Nothing) ' Binds the datagrid with remainig record
                End If

            End If

        Catch er As Exception
            Call TrapError(er)
        Finally
            ObjCommon.Dispose()
            If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
        End Try

    End Sub

    Protected Sub ImageButton1_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImageButton1.Click
        Response.ContentType = "Application/xlsx"
        Response.AppendHeader("Content-Disposition", "attachment; filename=Indent_Upload_Format.xlsx")
        Response.TransmitFile(Server.MapPath("~/UploadExcelFormat/Indent_Upload_Format.xlsx"))


        Response.End()
    End Sub

    Protected Sub lnkDownload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkDownload.Click
        Response.ContentType = "Application/xlsx"
        Response.AppendHeader("Content-Disposition", "attachment; filename=Indent_Upload_Format.xlsx")
        Response.TransmitFile(Server.MapPath("~/UploadExcelFormat/Indent_Upload_Format.xlsx"))


        Response.End()
    End Sub
End Class
