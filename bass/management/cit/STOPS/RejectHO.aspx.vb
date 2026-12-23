Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Partial Class RejectHO
        Inherits System.Web.UI.Page
        Private Image_Name As String = Nothing
        Private Image As String
        'Private isSessionTimeout As Boolean
        Private ds As New DataSet
        Private stopids As String
        Private ViewFlag As Boolean
        Private isStatusChanged As Boolean = False
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'If Not Session("userid") Is Nothing Then
                'isSessionTimeout = False
                If Page.IsPostBack = False Then
                    RetValue = objcommon.GetPermission("RejectHO.aspx", Session("GroupId"))
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Me.dgrejectstop.CurrentPageIndex = 0
                            Me.dgrejectstop.PagerStyle.Mode = PagerMode.NumericPages
                            Me.dgrejectstop.PageSize = 10
                            Me.dgrejectstop.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Me.lbltitle.Text = "Reject Multiple Hand Over Stops"

                            If Request.QueryString("id") = Nothing Then
                                'Me.lblsearch.Text = Session("BRANCH_IDS") & " and statusid=" & ConfigurationManager.AppSettings("StopHOrequest")
                                Me.lblsearch.Text = " where statusid = -1"
                            Else
                                If CheckStopStatus(Request.QueryString("id")) = 0 Then isStatusChanged = True
                                'Me.lblsearch.Text = Session("BRANCH_IDS") & " and statusid=" & ConfigurationManager.AppSettings("StopHOrequest") & " and stopid=" & Request.QueryString("id")
                                Me.lblsearch.Text = Session("BRANCH_IDS") & " and (statusid = " & ConfigurationManager.AppSettings("StopHOrequest") & " or (statusid=" & ConfigurationManager.AppSettings("StopActive") & " and ishandoverrequest=1)) and stopid=" & Request.QueryString("id")
                            End If

                            Call bindBranch()
                            Call BindCity()
                            Call BindBillingCust()
                            Call bindrejectreason()
                            Call BindCustomer(-1, -1)
                            Call BindStopReject("customername")
                            Me.btnsubmit.Attributes.Add("OnClick", "return Validation('dgrejectstop'," & Me.dgrejectstop.ClientID & ",'chk','Please select at least one stop.');")
                            Me.btnSubmitexit.Attributes.Add("OnClick", "return Validation('" & Me.dgrejectstop.ClientID & "','Please select atleast one stop.');")
                            Me.ddlreasonall.Attributes.Add("OnChange", "SelectDDL('" & Me.dgrejectstop.ClientID & "','chk');")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
                'Else
                'isSessionTimeout = True
                'End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                'If isSessionTimeout = True Then
                'Server.Transfer(SessionTimeOutPage & "?flg=1")
                'Else
                If ViewFlag Then
                    Server.Transfer("errormsg.aspx?flg=3")
                ElseIf isStatusChanged = True Then
                    Server.Transfer("errormsg.aspx?flg=2")
                End If
                'End If
                objcommon.Dispose()
            End Try
        End Sub
        Private Function CheckStopStatus(ByVal Stopid As Integer) As Integer
            Dim retval As Integer
            Dim sql As String = "select count(1) from t_stop where stopid=" & Stopid & " and statusid=" & ConfigurationManager.AppSettings("StopHOrequest")
            retval = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            Return retval
        End Function

#Region "Old Code"


        'Private Sub BindBranch()
        '    Dim branchid As New DataColumn("branchid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(branchid)
        '    dt.Columns.Add(branchname)
        '    dr = dt.NewRow()
        '    dr("branchid") = 0
        '    dr("branchname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("branchid") = 1
        '    dr1("branchname") = "Mumbai"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("branchid") = 2
        '    dr2("branchname") = "Ahmedabad"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlbranch.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlbranch.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindCity()
        '    Dim cityid As New DataColumn("cityid", System.Type.GetType("System.Int32"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(cityid)
        '    dt.Columns.Add(cityname)
        '    dr = dt.NewRow()
        '    dr("cityid") = 0
        '    dr("cityname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("cityid") = 1
        '    dr1("cityname") = "Andheri"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("cityid") = 2
        '    dr2("cityname") = "Maninagar"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlcityname.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlcityname.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindState()
        '    Dim stateid As New DataColumn("stateid", System.Type.GetType("System.Int32"))
        '    Dim statename As New DataColumn("statename", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stateid)
        '    dt.Columns.Add(statename)
        '    dr = dt.NewRow()
        '    dr("stateid") = 0
        '    dr("statename") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stateid") = 1
        '    dr1("statename") = "Maharashtra"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stateid") = 2
        '    dr2("statename") = "Gujrat"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatename.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatename.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindStatus()
        '    Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int32"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(statusid)
        '    dt.Columns.Add(statusname)
        '    dr = dt.NewRow()
        '    dr("statusid") = 0
        '    dr("statusname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("statusid") = 1
        '    dr1("statusname") = "ACTIVE"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("statusid") = 2
        '    dr2("statusname") = "TO"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatus.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatus.DataBind()
        '    ds.Dispose()
        'End Sub

        'Private Sub BindDG()
        '    Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim stopname As New DataColumn("stopname", System.Type.GetType("System.String"))
        '    Dim stopdesc As New DataColumn("stopdesc", System.Type.GetType("System.String"))
        '    Dim locationname As New DataColumn("locationname", System.Type.GetType("System.String"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim handoverdate As New DataColumn("handoverdate", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stopid)
        '    dt.Columns.Add(branchname)
        '    dt.Columns.Add(stopname)
        '    dt.Columns.Add(stopdesc)
        '    dt.Columns.Add(locationname)
        '    dt.Columns.Add(cityname)
        '    dt.Columns.Add(statusname)
        '    dt.Columns.Add(handoverdate)
        '    dr = dt.NewRow()
        '    dr("stopid") = 1
        '    dr("branchname") = "Mumbai"
        '    dr("stopname") = "CIT0001"
        '    dr("stopdesc") = "MUMBAI-CIT0001"
        '    dr("locationname") = "J.B.Nager"
        '    dr("cityname") = "Andheri"
        '    dr("statusname") = "Active"
        '    dr("handoverdate") = "29/04/2009"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stopid") = 2
        '    dr1("branchname") = "Ahmedabad"
        '    dr1("stopname") = "CIT0002"
        '    dr1("stopdesc") = "AHMEDABAD-CIT0002"
        '    dr1("locationname") = "Kamla Nagar"
        '    dr1("cityname") = "Gandhi Nagar"
        '    dr1("statusname") = "TO"
        '    dr1("handoverdate") = "29/04/2009"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stopid") = 3
        '    dr2("branchname") = "Chennai"
        '    dr2("stopname") = "CIT0003"
        '    dr2("stopdesc") = "CHENNAI-CIT0003"
        '    dr2("locationname") = "JCT"
        '    dr2("cityname") = "Kodur"
        '    dr2("statusname") = "HO"
        '    dr2("handoverdate") = "29/04/2009"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.dgapprovestop.DataSource = ds.Tables(0).DefaultView
        '    Me.dgapprovestop.DataBind()
        '    ds.Dispose()
        'End Sub
#End Region

        Protected Sub dgrejectstop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgrejectstop.ItemDataBound
            Dim ddlreason As DropDownList
            Dim chkall As CheckBox
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    chkall = CType(e.Item.FindControl("chkall"), CheckBox)
                    chkall.Attributes.Add("OnClick", "SelectAll(this,'" & Me.dgrejectstop.ClientID & "');")
                Case ListItemType.Item
                    Dim chk As CheckBox
                    ddlreason = CType(e.Item.FindControl("ddlreason"), DropDownList)
                    chk = CType(e.Item.FindControl("chk"), CheckBox)
                    ddlreason.DataSource = ds.Tables(0).DefaultView
                    ddlreason.DataBind()
                    ddlreason.Items.Insert(0, New ListItem("--Select--", 0))
                    ddlreason.Attributes.Add("onchange", "GetCheckBoxCheckUnCheck('" & ddlreason.ClientID & "','" & chk.ClientID & "')")
                    chk.Attributes.Add("onclick", "DisableErrorOnCheckbox('dgrejectstop'," & chk.ClientID & ")")
                Case ListItemType.AlternatingItem
                    Dim chk As CheckBox
                    ddlreason = CType(e.Item.FindControl("ddlreason"), DropDownList)
                    chk = CType(e.Item.FindControl("chk"), CheckBox)
                    ddlreason.DataSource = ds.Tables(0).DefaultView
                    ddlreason.DataBind()
                    ddlreason.Items.Insert(0, New ListItem("--Select--", 0))
                    ddlreason.Attributes.Add("onchange", "GetCheckBoxCheckUnCheck('" & ddlreason.ClientID & "','" & chk.ClientID & "')")
                    chk.Attributes.Add("onclick", "DisableErrorOnCheckbox('dgrejectstop'," & chk.ClientID & ")")
            End Select
        End Sub
        Private Function GetRejectedReason() As DataSet
            Dim sql As String = "select rejectedreasonid,rejectedreason from v_rejectedreason where parentid=" & ConfigurationManager.AppSettings("StopTORejectId")
            Dim dt As New DataTable
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            Return ds
        End Function

        Sub bindrejectreason()
            Dim objrejreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrejreason.WhereClause = "where parentid =  " & ConfigurationManager.AppSettings("StopTORejectId")
            Me.ddlreasonall.DataSource = objrejreason.Get_atmrejectedreason(True)
            Me.ddlreasonall.DataBind()
            objrejreason.Dispose()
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
            ddlbillingcust.DataSource = objbillingcust.GetCitCustomer(True)
            ddlbillingcust.DataBind()
            objbillingcust.Dispose()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid
            ddlcustomer.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
            ddlcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Sub BindCity()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
        End Sub
        Public Function SetDate(ByVal DT As Date) As String
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Return objcommon.getBritishFormatDate(DT)
            objcommon.Dispose()
        End Function
        Private Overloads Sub BindStopReject(ByVal ComandName As String)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.StopDetail
            'Try
            ds = GetRejectedReason()
            Objcit.WhereClause = lblsearch.Text

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objcit.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objcit.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = Objcit.GetStopDetail(False)
            Me.dgrejectstop.DataSource = GetArrya
            Me.dgrejectstop.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Me.dgrejectstop.PageCount, Me.dgrejectstop.CurrentPageIndex, GetArrya.Count)

            If Me.dgrejectstop.Items.Count >= 1 Then
                Me.btnsubmit.Disabled = False
                Me.btnSubmitexit.Disabled = False
            Else
                Me.btnsubmit.Disabled = True
                Me.btnSubmitexit.Disabled = True
            End If



            Objcit.Dispose()

        End Sub 'Bind DG TO Stop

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
            Call BindStopReject(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStopReject(imgbtn.CommandName)
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Try
                Call BindCustomer(ddlbranch.SelectedItem.Value, ddlbillingcust.SelectedItem.Value)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                Me.dgrejectstop.CurrentPageIndex = 0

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

                strQuery.Append(" and (statusid = " & ConfigurationManager.AppSettings("StopHOrequest") & " or (statusid=" & ConfigurationManager.AppSettings("StopActive") & " and ishandoverrequest=1 and isrejected=0 and isapproved=0))")

                lblsearch.Text = strQuery.ToString

                Call BindStopReject(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub


        Private Function GetDataGridCount() As Integer
            Dim Cnt As Integer = 0
            For Each itm As DataGridItem In Me.dgrejectstop.Items
                Select Case itm.ItemType
                    Case ListItemType.Item
                        Dim chk As CheckBox
                        chk = CType(itm.FindControl("chk"), CheckBox)
                        If chk.Checked = True Then
                            Cnt = Cnt + 1
                            Exit For
                        End If
                    Case ListItemType.AlternatingItem
                        Dim chk As CheckBox
                        chk = CType(itm.FindControl("chk"), CheckBox)
                        If chk.Checked = True Then
                            Cnt = Cnt + 1
                            Exit For
                        End If
                End Select
            Next
            Return Cnt
        End Function

        Private Function GetDataGridDataSet() As DataTable
            Dim t_stop As New DataTable
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dgr As DataGridItem
            t_stop.TableName = "t_stop"
            Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
            Dim newstatusid As New DataColumn("newstatusid", System.Type.GetType("System.Int64"))
            Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int64"))
            Dim StatusActive As New DataColumn("statusactive", System.Type.GetType("System.Int64"))
            Dim HOrejectedid As New DataColumn("HOrejectedid", System.Type.GetType("System.Int64"))
            Dim HOrejectedby As New DataColumn("HOrejectedby", System.Type.GetType("System.Int64"))
            Dim RetVal As New DataColumn("retval", System.Type.GetType("System.Int64"))
            Dim StopName As New DataColumn("StopName", System.Type.GetType("System.String"))
            Dim StopDesc As New DataColumn("StopDesc", System.Type.GetType("System.String"))
            Dim Message As New DataColumn("Message", System.Type.GetType("System.String"))

            t_stop.Columns.Add(stopid)
            t_stop.Columns.Add(newstatusid)
            t_stop.Columns.Add(statusid)
            t_stop.Columns.Add(StatusActive)
            t_stop.Columns.Add(HOrejectedid)
            t_stop.Columns.Add(HOrejectedby)
            t_stop.Columns.Add(RetVal)
            t_stop.Columns.Add(StopName)
            t_stop.Columns.Add(StopDesc)
            t_stop.Columns.Add(Message)


            Dim dr As DataRow
            For Each dgr In Me.dgrejectstop.Items
                Dim chk As CheckBox
                Dim ddlreason As DropDownList
                chk = CType(dgr.FindControl("chk"), CheckBox)
                ddlreason = CType(dgr.FindControl("ddlreason"), DropDownList)
                If chk.Checked = True And ddlreason.SelectedItem.Value >= 1 Then

                    Dim lblstopname, lblstopdesc, lblstatusid As Label
                    lblstopname = CType(dgr.FindControl("lblstopname"), Label)
                    lblstopdesc = CType(dgr.FindControl("lblstopdesc"), Label)
                    lblstatusid = CType(dgr.FindControl("lblstatusid"), Label)


                    dr = t_stop.NewRow()
                    dr("stopid") = Me.dgrejectstop.DataKeys(dgr.ItemIndex)
                    dr("newstatusid") = ConfigurationManager.AppSettings("StopRejectHO")
                    dr("statusid") = lblstatusid.Text
                    dr("statusactive") = ConfigurationManager.AppSettings("StopActive")
                    dr("HOrejectedid") = ddlreason.SelectedItem.Value
                    dr("HOrejectedby") = Session("userid")
                    dr("StopName") = lblstopname.Text
                    dr("StopDesc") = lblstopdesc.Text
                    t_stop.Rows.Add(dr)
                End If
            Next
            objcommon.Dispose()
            Return t_stop
        End Function

        Private Sub SubmitValues(ByVal VReturn As Boolean)
            Dim ds As New DataSet
            Dim dt As New DataTable
            Dim RetVal As Integer
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim jscript As String
            Dim MessageFlag As Boolean = False
            Try
                dt = GetDataGridDataSet()
                If dt.Rows.Count >= 1 Then
                    For Each itm As DataRow In dt.Rows
                        obj.stopid = itm("stopid")
                        obj.NewStatusID = itm("newstatusid")
                        obj.statusid = itm("statusid")
                        obj.StatusActive = itm("statusactive")
                        obj.HOrejectedid = itm("HOrejectedid")
                        obj.HOrejectedby = itm("HOrejectedby")
                        RetVal = obj.RejectHO()
                        itm("retval") = RetVal
                        itm("message") = GetMessage(RetVal)
                    Next
                    ds.Tables.Add(dt)
                    Session("stopds") = ds
                    MessageFlag = True

                Else
                    Me.lblmessage.Text = "Please select atleast one stop."
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                If MessageFlag = True Then
                    objcommon.UpdateStopXml()
                    objcommon.Dispose()
                    If VReturn = True Then
                        jscript = "<script language=JavaScript>window.opener.location.reload(); window.close(); <" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Else
                        Server.Transfer("Message.aspx?flg=HOR")
                    End If
                Else
                    Me.lblmessage.Text = "Please contact to System Administrator"
                End If

            End Try

        End Sub
        Private Function GetMessage(ByVal RetVal As Integer) As String
            Dim msg As String = Nothing
            Select Case RetVal
                Case 0
                    msg = "Stop has been rejected Successfully."
                Case -1
                    msg = "Stop cannot be rejected because stop status is changed."
                Case -2
                    msg = "Contact to system administrator."
            End Select
            Return msg
        End Function

        Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
            Call SubmitValues(False)
        End Sub

        Protected Sub btnSubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmitexit.ServerClick
            Call SubmitValues(True)
        End Sub

#Region "Old Functionality Code"

        'Private Function GetDataGridDataSet() As DataTable
        '    Dim t_stopdetail As New DataTable
        '    Dim dgr As DataGridItem
        '    t_stopdetail.TableName = "t_stopdetail"
        '    Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
        '    Dim stopdetailid As New DataColumn("stopdetailid", System.Type.GetType("System.Int64"))
        '    Dim newstatusid As New DataColumn("newstatusid", System.Type.GetType("System.Int64"))
        '    Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int64"))
        '    Dim HOrejectedid As New DataColumn("HOrejectedid", System.Type.GetType("System.Int64"))
        '    Dim HOrejectedby As New DataColumn("HOrejectedby", System.Type.GetType("System.Int64"))



        '    t_stopdetail.Columns.Add(stopid)
        '    t_stopdetail.Columns.Add(stopdetailid)
        '    t_stopdetail.Columns.Add(newstatusid)
        '    t_stopdetail.Columns.Add(statusid)
        '    t_stopdetail.Columns.Add(HOrejectedid)
        '    t_stopdetail.Columns.Add(HOrejectedby)

        '    Dim dr As DataRow
        '    For Each dgr In Me.dgrejectstop.Items
        '        Dim chk As CheckBox
        '        chk = CType(dgr.FindControl("chk"), CheckBox)
        '        If chk.Checked = True Then
        '            Dim ddlreason As DropDownList
        '            Dim lblstopdetailid As Label
        '            ddlreason = CType(dgr.FindControl("ddlreason"), DropDownList)
        '            lblstopdetailid = CType(dgr.FindControl("lblstopdetailid"), Label)

        '            dr = t_stopdetail.NewRow()
        '            dr("stopid") = Me.dgrejectstop.DataKeys(dgr.ItemIndex)
        '            dr("stopdetailid") = lblstopdetailid.Text
        '            dr("HOrejectedid") = ddlreason.SelectedItem.Value
        '            stopids = Me.dgrejectstop.DataKeys(dgr.ItemIndex) & "," & stopids
        '            t_stopdetail.Rows.Add(dr)
        '        End If
        '    Next
        '    Return t_stopdetail
        'End Function
        'Private Sub GetChange()
        '    Dim conn As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
        '    Dim dt As New DataTable
        '    dt = GetDataGridDataSet()

        '    Dim where As String = "where statusid=" & ConfigurationManager.AppSettings("StopHOrequest") & " and stopid in (" & stopids.Substring(0, stopids.Length - 1) & ")"
        '    Dim sda As New SqlDataAdapter("select stopid,HOrejectedid,statusid as newstatusid,statusid,HOrejectedby from T_Stop " & where, conn)
        '    Dim sc As New SqlCommand()
        '    sda.UpdateCommand = sc
        '    sc.Connection = conn
        '    sc.CommandText = "SP_RejectStopHandOver"
        '    sc.CommandType = CommandType.StoredProcedure
        '    Dim sqlparam(6) As SqlParameter

        '    sqlparam(0) = New SqlParameter("@stopid", SqlDbType.Int)
        '    sqlparam(0).SourceColumn = "stopid"
        '    sqlparam(0).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(0))

        '    sqlparam(1) = New SqlParameter("@HOrejectedid", SqlDbType.Int)
        '    sqlparam(1).SourceColumn = "HOrejectedid"
        '    sqlparam(1).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(1))

        '    sqlparam(2) = New SqlParameter("@newstatusid", SqlDbType.Int)
        '    sqlparam(2).SourceColumn = "newstatusid"
        '    sqlparam(2).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(2))


        '    sqlparam(3) = New SqlParameter("@statusid", SqlDbType.Int)
        '    sqlparam(3).SourceColumn = "statusid"
        '    sqlparam(3).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(3))


        '    sqlparam(4) = New SqlParameter("@HOrejectedby", SqlDbType.Int)
        '    sqlparam(4).SourceColumn = "HOrejectedby"
        '    sqlparam(4).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(4))

        '    Dim ds As New DataSet()
        '    sda.Fill(ds, "T_StopDetail")

        '    For Each itm As DataRow In dt.Rows
        '        Dim myrow() As DataRow = ds.Tables(0).Select("stopid=" & itm("stopid"))

        '        myrow(0).Item("newstatusid") = ConfigurationManager.AppSettings("StopRejectHO")
        '        myrow(0).Item("statusid") = ConfigurationManager.AppSettings("StopHOrequest")
        '        myrow(0).Item("HOrejectedid") = itm("HOrejectedid")
        '        myrow(0).Item("HOrejectedby") = Session("userid")
        '    Next

        '    sda.Update(ds, "T_StopDetail")
        '    ds.AcceptChanges()
        '    sda.Dispose()
        '    sc.Dispose()
        '    conn.Close()
        'End Sub

        'Private Function GetDataGridCount() As Integer
        '    Dim Cnt As Integer = 0
        '    For Each itm As DataGridItem In Me.dgrejectstop.Items
        '        Select Case itm.ItemType
        '            Case ListItemType.Item
        '                Dim chk As CheckBox
        '                chk = CType(itm.FindControl("chk"), CheckBox)
        '                If chk.Checked = True Then
        '                    Cnt = Cnt + 1
        '                    Exit For
        '                End If
        '            Case ListItemType.AlternatingItem
        '                Dim chk As CheckBox
        '                chk = CType(itm.FindControl("chk"), CheckBox)
        '                If chk.Checked = True Then
        '                    Cnt = Cnt + 1
        '                    Exit For
        '                End If
        '        End Select
        '    Next
        '    Return Cnt
        'End Function

        'Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
        '    Try
        '        If Page.IsValid Then
        '            If GetDataGridCount() >= 1 Then
        '                Call GetChange()
        '                Call BindStopReject(Nothing)
        '                Me.lblmessage.Text = "Taken Over Stops has been rejected successfully."
        '                Dim jscript As String
        '                jscript = "<script language=JavaScript>window.opener.location.reload(); <" & "/" & "script>"
        '                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '            Else
        '                Me.lblmessage.Text = "Please select atleast one stop."
        '            End If
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        Dim obj As New BrinksArya.BusinessLogicLayer.Common
        '        obj.UpdateStopXml()
        '        obj.Dispose()
        '    End Try
        'End Sub

        'Protected Sub btnSubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmitexit.ServerClick
        '    Try
        '        If Page.IsValid Then
        '            If GetDataGridCount() >= 1 Then
        '                Call GetChange()
        '                Dim jscript As String
        '                jscript = "<script language=JavaScript>window.close(); window.opener.location.reload(); <" & "/" & "script>"
        '                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '            Else
        '                Me.lblmessage.Text = "Please select atleast one stop."
        '            End If
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        Dim obj As New BrinksArya.BusinessLogicLayer.Common
        '        obj.UpdateStopXml()
        '        obj.Dispose()
        '    End Try
        'End Sub
#End Region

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

        Protected Sub dgrejectstop_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgrejectstop.PageIndexChanged
            Me.dgrejectstop.CurrentPageIndex = e.NewPageIndex
            Call BindStopReject(Nothing)
        End Sub
    End Class
End Namespace
