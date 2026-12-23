Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Partial Class management_cit_STOPS_StopApproverMulti
        Inherits System.Web.UI.Page
        Private ds As New DataSet
        Private statusid As Integer
        Dim jscript As String = ""
        Dim approvestatus As Integer
        Private Image_Name As String = Nothing
        Private Image As String
        Private RetVal As Integer
        Private viewflag As Boolean = True
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'If Not Session("userid") Is Nothing Then
                'isSessionTimeout = False
                If Page.IsPostBack = False Then
                    Dim strQuery As New StringBuilder
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("Stops.aspx")
                    If RetVal > 0 Then

                        If (RetVal And 1) / 1 Then


                            If Session("isApproveAllowed") = 0 Then
                                Me.btnSubmitexit.Visible = False
                                Me.Button1.Visible = False
                            End If

                           

                            strQuery.Append("where branchid in ( " & Session("branchids") & ")")
                            strQuery.Append(" and (statusid = " & ConfigurationManager.AppSettings("stopHandoveremail") & ")")
                            lblsearch.Text = strQuery.ToString

                            BindStopApprove("stopid")

                            Call bindBranch()
                            Call BindCity()
                            Call BindBillingCust()
                            Call BindCustomer(-1, -1)
                        Else
                            viewflag = False
                        End If
                    Else
                        viewflag = False
                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If viewflag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub


        Protected Sub dgApprovestop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgApprovestop.ItemDataBound

            Dim chkall As CheckBox
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    chkall = CType(e.Item.FindControl("chkall"), CheckBox)
                    chkall.Attributes.Add("OnClick", "SelectAll(this,'" & dgApprovestop.ClientID & "');")
                Case ListItemType.Item
                    Dim chk As CheckBox
                    chk = CType(e.Item.FindControl("chk"), CheckBox)
                    chk.Attributes.Add("onclick", "DisableErrorOnCheckbox('dgApprovestop'," & chk.ClientID & ")")
                Case ListItemType.AlternatingItem
                    Dim chk As CheckBox
                    chk = CType(e.Item.FindControl("chk"), CheckBox)
                    chk.Attributes.Add("onclick", "DisableErrorOnCheckbox('dgApprovestop'," & chk.ClientID & ")")
            End Select
        End Sub

        Private Sub dgApprovestop_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgApprovestop.ItemCommand
            'Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
            Dim ExceptionId As Integer

            Dim oC As New BrinksArya.BusinessLogicLayer.Common
            If e.CommandName = "Approve" Then
                Try
                    Dim statusid As Integer
                    Dim drdate1 As Date = CType(e.Item.FindControl("lbltakeoverdate"), Label).Text

                    Dim drdate As String = drdate1.ToShortDateString()
                    'Dim DD = oC.getBritishFormatDate(drdate)
                    Dim drid As String = dgApprovestop.DataKeys(e.Item.ItemIndex)
                    statusid = CType(e.Item.FindControl("lblstatusid"), Label).Text
                    Dim stopname As String = CType(e.Item.FindControl("lblstopname"), Label).Text

                    approvestatus = 0

                    Response.Redirect("SingleStopApprove.aspx?statusid=" & statusid & "&takeoverdate=" & drdate & "&newstopname=" & stopname & "&userid=" & Session("UserId") & "&approvestatus=" & approvestatus)

                Catch ex As Exception

                    TrapError(ex)

                End Try
            End If
            If e.CommandName = "Reject" Then
                Try
                    Dim statusid As Integer
                    Dim drdate1 As Date = CType(e.Item.FindControl("lbltakeoverdate"), Label).Text
                    Dim drdate As String = drdate1.ToShortDateString()
                    Dim drid As String = dgApprovestop.DataKeys(e.Item.ItemIndex)
                    statusid = CType(e.Item.FindControl("lblstatusid"), Label).Text
                    Dim stopname As String = CType(e.Item.FindControl("lblstopname"), Label).Text
                    approvestatus = 1
                    Response.Redirect("SingleStopApprove.aspx?statusid=" & statusid & "&takeoverdate=" & drdate & "&newstopname=" & stopname & "&userid=" & Session("UserId") & "&approvestatus=" & approvestatus)
                Catch ex As Exception

                    TrapError(ex)
                End Try

            End If






            'Response.Redirect("test.aspx")
            'Response.Redirect("rsauditcloseseallist.aspx?flg=2&id=" & drid)

        End Sub
        Private Overloads Sub BindStopApprove(ByVal ComandName As String)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.StopDetail
            Objcit.branchid = 1
            'Objcit.statusid = Request.QueryString("statusid")
            'Objcit.takeoverdate = Request.QueryString("takeoverdate")
            'Objcit.statusid = 100
            'Objcit.takeoverdate = "07/09/2014"

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objcit.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objcit.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Objcit.WhereClause = lblsearch.Text
            Dim stopsemail As DataSet = Objcit.stopstakeover()
            Me.dgApprovestop.DataSource = stopsemail
            Me.dgApprovestop.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Me.dgApprovestop.PageCount, Me.dgApprovestop.CurrentPageIndex, stopsemail.Tables(0).Rows.Count)
            If Me.dgApprovestop.Items.Count >= 1 Then
                Me.Button1.Enabled = True
                Me.btnSubmitexit.Enabled = True
            Else
                Me.Button1.Enabled = False
                Me.btnSubmitexit.Enabled = False
            End If
            Objcit.Dispose()

        End Sub 'Bind DG TO Stop

        Private Function GetDataGridDataSet() As DataTable
            Dim t_stop As New DataTable
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dgr As DataGridItem
            t_stop.TableName = "t_stop"
            Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
            Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int64"))
            Dim Aprovedby As New DataColumn("Aprovedby", System.Type.GetType("System.Int64"))
            Dim StopName As New DataColumn("StopName", System.Type.GetType("System.String"))
            Dim takeoverdate As New DataColumn("takeoverdate", System.Type.GetType("System.String"))

            t_stop.Columns.Add(stopid)
            t_stop.Columns.Add(statusid)
            t_stop.Columns.Add(Aprovedby)
            t_stop.Columns.Add(StopName)
            t_stop.Columns.Add(takeoverdate)

            Dim dr As DataRow
            For Each dgr In Me.dgApprovestop.Items
                Dim chk As CheckBox
                chk = CType(dgr.FindControl("chk"), CheckBox)
                If chk.Checked = True Then
                    Dim lblstopname, lblstopdesc, lblstatusid, lbltakeoverdate As Label
                    lblstopname = CType(dgr.FindControl("lblstopname"), Label)
                    lblstopdesc = CType(dgr.FindControl("lblstopdesc"), Label)
                    lblstatusid = CType(dgr.FindControl("lblstatusid"), Label)
                    lbltakeoverdate = CType(dgr.FindControl("lbltakeoverdate"), Label)
                    dr = t_stop.NewRow()
                    dr("stopid") = Me.dgApprovestop.DataKeys(dgr.ItemIndex)
                    dr("statusid") = lblstatusid.Text
                    dr("Aprovedby") = Session("userid")
                    dr("StopName") = lblstopname.Text
                    dr("takeoverdate") = lbltakeoverdate.Text
                    t_stop.Rows.Add(dr)
                End If
            Next
            objcommon.Dispose()
            Return t_stop
        End Function

        Private Sub StopDetails()
            Dim dt As New DataTable
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
            Dim RetVal As Integer
            dt = GetDataGridDataSet()
            If dt.Rows.Count >= 1 Then
                For Each itm As DataRow In dt.Rows
                    obj.stopid = itm("stopid")
                    obj.statusid = statusid
                    Dim drdate1 As Date = itm("takeoverdate")
                    Dim drdate As String = drdate1.ToShortDateString()
                    obj.takeoverdate = drdate
                    obj.ModifiedBy = Session("UserId")
                    obj.remarks = ""
                    obj.isRejected = 0
                    RetVal = obj.UpdtaeStopshandover()
                Next
            Else
                Dim approved As String = "<b><i><font color=red size=4>Please select atleast one stop</i></b>"
                Me.lblmessage.Text = approved
            End If
        End Sub

        Protected Sub Button1_Click(sender As Object, e As System.EventArgs) Handles Button1.Click

            statusid = ConfigurationManager.AppSettings("stopapprovemail")
            Call StopDetails()
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            jscript = "<script language=JavaScript>alert('Stops Approved Sucessfully')</script>"
            Call BindStopApprove(Nothing)

        End Sub

        Protected Sub rejectbtn_Click(sender As Object, e As System.EventArgs) Handles rejectbtn.Click
            statusid = 47
            Call StopDetails()
            jscript = "<script language=JavaScript>alert('Stops Rejected Sucessfully')</script>"
            Call BindStopApprove(Nothing)
        End Sub

        Protected Sub btnSubmitexit_Click(sender As Object, e As System.EventArgs) Handles btnSubmitexit.Click
            statusid = ConfigurationManager.AppSettings("stopapprovemail")
            Call StopDetails()
            jscript = "<script language=JavaScript>alert('Stops Approved Sucessfully')</script>"
            Call BindStopApprove(Nothing)

        End Sub

        Protected Sub Button2_Click(sender As Object, e As System.EventArgs) Handles Button2.Click
            statusid = 47
            Call StopDetails()
            jscript = "<script language=JavaScript>alert('Stops Rejected Sucessfully')</script>"
            Call BindStopApprove(Nothing)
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
            'objbillingcust.WhereClause = " where branchid=" & branchid
            objbillingcust.OrderBy = "order by billtocustomer"
            ddlbillingcust.DataSource = objbillingcust.GetCitCustomer(True)
            ddlbillingcust.DataBind()
            objbillingcust.Dispose()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objcust.OrderBy = "order by customername"
            objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid
            ddlcustomer.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
            ddlcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Sub BindCity()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Objcityname.OrderBy = "order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Try
                Call BindCustomer(ddlbranch.SelectedItem.Value, ddlbillingcust.SelectedItem.Value)
            Catch ex As Exception
                TrapError(ex)
            End Try
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                Me.dgApprovestop.CurrentPageIndex = 0
                If Convert.ToInt32(ddlbillingcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))
                End If
                If Convert.ToInt32(Me.ddlcustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(Me.ddlcustomer.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcityname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cityid=" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value)) Else strQuery.Append(" and cityid =" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value))
                End If
                If txtstopid.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where stopname like '%" & txtstopid.Text & "%'")
                    Else
                        strQuery.Append("and stopname like '%" & txtstopid.Text & "%'")
                    End If
                End If

                If txtstopname.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where stopdesc like '%" & txtstopname.Text & "%'")
                    Else
                        strQuery.Append("and stopdesc like '%" & txtstopname.Text & "%'")
                    End If
                End If

                If ddlbranch.SelectedValue <> 0 Then
                    If strQuery.Length = 0 Then strQuery.Append("where branchid = " & ddlbranch.SelectedValue) Else strQuery.Append("and branchid = " & ddlbranch.SelectedValue)
                Else
                    If strQuery.Length = 0 Then strQuery.Append("where branchid in ( " & Session("branchids") & ")") Else strQuery.Append("and branchid in( " & Session("branchids") & ")")
                End If
                strQuery.Append(" and (statusid = " & ConfigurationManager.AppSettings("stopHandoveremail") & ")")
                lblsearch.Text = strQuery.ToString
                Call BindStopApprove(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub


        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(DEL_ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(DEL_ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Protected Sub dgApprovestop_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgApprovestop.PageIndexChanged
            Me.dgApprovestop.CurrentPageIndex = e.NewPageIndex
            Call BindStopApprove(Nothing)


        End Sub


        Protected Sub chkall_changed(sender As Object, e As System.EventArgs)

            Dim ChkBoxHeader As CheckBox = CType(sender, CheckBox)
            'Dim chkall As CheckBox
            'chkall = CType(e.Item.FindControl("chkall"), CheckBox)

            'Dim childtable As Table = CType(dgApprovestop.Controls(0), Table)


            'Dim ChkBoxHeader As CheckBox = CType(childtable.Rows(0).FindControl("chk"), CheckBox)
            Dim chk As CheckBox
            If ChkBoxHeader.Checked = True Then
                For Each dgr In Me.dgApprovestop.Items

                    chk = CType(dgr.FindControl("chk"), CheckBox)

                    chk.Checked = True

                Next
            Else
                For Each dgr In Me.dgApprovestop.Items

                    chk = CType(dgr.FindControl("chk"), CheckBox)

                    chk.Checked = False

                Next

            End If





        End Sub

        Protected Sub btncancel_Click(sender As Object, e As System.EventArgs) Handles btncancel.Click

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
        Private Property SortAscending() As Boolean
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
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStopApprove(imgbtn.CommandName)
        End Sub


        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStopApprove(imgbtn.CommandName)
        End Sub

    End Class
End Namespace