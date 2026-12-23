Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Partial Class AddHO
        Inherits System.Web.UI.Page
        Private Image_Name As String = Nothing
        Private Image As String
        'Private isSessionTimeout As Boolean
        Private ds As New DataSet
        Private stopids As String
        Private ViewFlag As Boolean
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'If Not Session("userid") Is Nothing Then
                'isSessionTimeout = False
                If Page.IsPostBack = False Then
                    RetValue = objcommon.GetPermission("AddHO.aspx", Session("GroupId"))
                    Me.btnapprove.Visible = Session("IsApproveAllowed")
                    Me.btnapproveexit.Visible = Session("IsApproveAllowed")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Me.dgHOstop.CurrentPageIndex = 0
                            Me.dgHOstop.PagerStyle.Mode = PagerMode.NumericPages
                            Me.dgHOstop.PageSize = 10
                            Me.dgHOstop.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Me.lbltitle.Text = "Add Multiple Hand Over Stops"
                            'Me.lblsearch.Text = Session("BRANCH_IDS") & " and statusid=" & ConfigurationManager.AppSettings("StopActive")
                            Me.lblsearch.Text = " where statusid = -1"
                            Call bindBranch()
                            Call BindCity()
                            Call BindBillingCust()
                            Call bindrejectreason()
                            Call BindCustomer(-1, -1)
                            Call BindStopHO("customername")
                            'Me.btnsubmit.Attributes.Add("OnClick", "return isValidDate();")
                            Me.btnsubmit.Attributes.Add("OnClick", "return Validation('dgHOstop'," & Me.dgHOstop.ClientID & ",'chk','Please select atleast one stop.');")
                            Me.btnSubmitexit.Attributes.Add("OnClick", "return Validation('dgHOstop'," & Me.dgHOstop.ClientID & ",'chk','Please select atleast one stop.');")
                            Me.chkapplytoall.Attributes.Add("onclick", "return ApplyAll();")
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
                End If
                'End If
                objcommon.Dispose()
            End Try
        End Sub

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
        '    Me.dgaddHOstop.DataSource = ds.Tables(0).DefaultView
        '    Me.dgaddHOstop.DataBind()
        '    ds.Dispose()
        'End Sub
#End Region
        Private Function GetRejectedReason() As DataSet
            Dim sql As String = "select rejectedreasonid,rejectedreason from v_rejectedreason where parentid=" & ConfigurationManager.AppSettings("StopHOreasonId")
            Dim dt As New DataTable
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            Return ds
        End Function

        Sub bindrejectreason()
            Dim objrejreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrejreason.WhereClause = "where parentid =  " & ConfigurationManager.AppSettings("StopHOreasonId")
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
        Private Overloads Sub BindStopHO(ByVal ComandName As String)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.StopDetail
            'Try
            ds = GetRejectedReason()
            Objcit.WhereClause = lblsearch.Text & "and stopid not in (select stopid from t_stopdetail where statusid=" & ConfigurationManager.AppSettings("StopHO") & ")"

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
            Me.dgHOstop.DataSource = GetArrya
            Me.dgHOstop.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Me.dgHOstop.PageCount, Me.dgHOstop.CurrentPageIndex, GetArrya.Count)

            If Me.dgHOstop.Items.Count >= 1 Then
                Me.btnsubmit.Disabled = False
                Me.btnSubmitexit.Disabled = False
                Me.btnapprove.Disabled = False
                Me.btnapproveexit.Disabled = False
            Else
                Me.btnsubmit.Disabled = True
                Me.btnSubmitexit.Disabled = True
                Me.btnapprove.Disabled = True
                Me.btnapproveexit.Disabled = True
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
            Call BindStopHO(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStopHO(imgbtn.CommandName)
        End Sub


        'Protected Sub chkapplytoall_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkapplytoall.CheckedChanged
        '    If Me.chkapplytoall.Checked = True Then
        '        Me.txthodate1.Enabled = True
        '        Call DisableHODATE()
        '    Else
        '        Me.txthodate1.Enabled = False
        '    End If
        'End Sub

        Private Sub DisableHODATE()
            For Each itm As DataGridItem In Me.dgHOstop.Items
                Select Case itm.ItemType
                    Case ListItemType.Item
                        Dim txthodate As TextBox
                        txthodate = CType(itm.FindControl("txthodate"), TextBox)
                        txthodate.Enabled = False
                    Case ListItemType.AlternatingItem
                        Dim txthodate As TextBox
                        txthodate = CType(itm.FindControl("txthodate"), TextBox)
                        txthodate.Enabled = False
                End Select
            Next
        End Sub

        Protected Sub dgHOstop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgHOstop.ItemDataBound
            Dim ddlreason As DropDownList
            Dim txthodate As TextBox
            Dim chkall As CheckBox
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    chkall = CType(e.Item.FindControl("chkall"), CheckBox)
                    chkall.Attributes.Add("OnClick", "SelectAll(this,'" & Me.dgHOstop.ClientID & "');")
                Case ListItemType.Item
                    Dim chk As CheckBox

                    ddlreason = CType(e.Item.FindControl("ddlreason"), DropDownList)
                    chk = CType(e.Item.FindControl("chk"), CheckBox)
                    ddlreason.DataSource = ds.Tables(0).DefaultView
                    ddlreason.DataBind()
                    ddlreason.Items.Insert(0, New ListItem("--Select--", 0))
                    ddlreason.Attributes.Add("onchange", "GetCheckBoxCheckUnCheck('" & ddlreason.ClientID & "','" & chk.ClientID & "')")

                    txthodate = CType(e.Item.FindControl("txthodate"), TextBox)
                    txthodate.Attributes.Add("onblur", "return DisableErrorHOdate('dgHOstop'," & txthodate.ClientID & ")")
                    chk.Attributes.Add("onclick", "DisableErrorOnCheckbox('dgHOstop'," & chk.ClientID & ")")
                Case ListItemType.AlternatingItem
                    Dim chk As CheckBox
                    ddlreason = CType(e.Item.FindControl("ddlreason"), DropDownList)
                    chk = CType(e.Item.FindControl("chk"), CheckBox)
                    ddlreason.DataSource = ds.Tables(0).DefaultView
                    ddlreason.DataBind()
                    ddlreason.Items.Insert(0, New ListItem("--Select--", 0))
                    ddlreason.Attributes.Add("onchange", "GetCheckBoxCheckUnCheck('" & ddlreason.ClientID & "','" & chk.ClientID & "')")

                    txthodate = CType(e.Item.FindControl("txthodate"), TextBox)
                    txthodate.Attributes.Add("onblur", "return DisableErrorHOdate('dgHOstop'," & txthodate.ClientID & ")")
                    chk.Attributes.Add("onclick", "DisableErrorOnCheckbox('dgHOstop'," & chk.ClientID & ")")
            End Select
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
                Me.dgHOstop.CurrentPageIndex = 0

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

                strQuery.Append(" and ishandoverrequest=0 and isapproved=1 and isrejected=0 and statusid=" & ConfigurationManager.AppSettings("StopActive"))

                lblsearch.Text = strQuery.ToString

                Call BindStopHO(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub

        Private Function GetDataGridCount() As Integer
            Dim Cnt As Integer = 0
            For Each itm As DataGridItem In Me.dgHOstop.Items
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
            Dim HOdate As New DataColumn("HOdate", System.Type.GetType("System.String"))
            Dim newstatusid As New DataColumn("newstatusid", System.Type.GetType("System.Int64"))
            Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int64"))
            Dim HOreasonid As New DataColumn("HOreasonid", System.Type.GetType("System.Int64"))
            Dim HOaddedby As New DataColumn("HOaddedby", System.Type.GetType("System.Int64"))
            Dim RetVal As New DataColumn("retval", System.Type.GetType("System.Int64"))
            Dim StopName As New DataColumn("StopName", System.Type.GetType("System.String"))
            Dim StopDesc As New DataColumn("StopDesc", System.Type.GetType("System.String"))
            Dim Message As New DataColumn("Message", System.Type.GetType("System.String"))

            t_stop.Columns.Add(stopid)
            t_stop.Columns.Add(HOdate)
            t_stop.Columns.Add(newstatusid)
            t_stop.Columns.Add(statusid)
            t_stop.Columns.Add(HOreasonid)
            t_stop.Columns.Add(HOaddedby)
            t_stop.Columns.Add(RetVal)
            t_stop.Columns.Add(StopName)
            t_stop.Columns.Add(StopDesc)
            t_stop.Columns.Add(Message)


            Dim dr As DataRow
            For Each dgr In Me.dgHOstop.Items
                Dim chk As CheckBox
                chk = CType(dgr.FindControl("chk"), CheckBox)
                If chk.Checked = True Then
                    Dim lblstopname, lblstopdesc As Label
                    Dim ddlreason As DropDownList
                    Dim txthodate As TextBox
                    lblstopname = CType(dgr.FindControl("lblstopname"), Label)
                    lblstopdesc = CType(dgr.FindControl("lblstopdesc"), Label)
                    ddlreason = CType(dgr.FindControl("ddlreason"), DropDownList)
                    txthodate = CType(dgr.FindControl("txthodate"), TextBox)

                    dr = t_stop.NewRow()
                    dr("stopid") = Me.dgHOstop.DataKeys(dgr.ItemIndex)
                    dr("HOdate") = objcommon.GetUSFormatDate(txthodate.Text)
                    dr("newstatusid") = ConfigurationManager.AppSettings("StopHOrequest")
                    dr("statusid") = ConfigurationManager.AppSettings("StopActive")
                    dr("HOreasonid") = ddlreason.SelectedItem.Value
                    dr("HOaddedby") = Session("userid")
                    dr("StopName") = lblstopname.Text
                    dr("StopDesc") = lblstopdesc.Text
                    t_stop.Rows.Add(dr)
                End If
            Next
            objcommon.Dispose()
            Return t_stop
        End Function

        Private Sub SubmitValues(ByVal VReturn As Boolean, ByVal BtnType As String)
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
                        obj.HOdate = itm("HOdate")
                        obj.HOreasonid = itm("HOreasonid")
                        obj.HOaddedby = itm("HOaddedby")
                        If BtnType = "Submit" Then
                            obj.NewStatusID = itm("newstatusid")
                            obj.statusid = itm("statusid")
                            obj.isApproved = 0
                        ElseIf BtnType = "Approve" Then
                            obj.NewStatusID = ConfigurationManager.AppSettings("StopHO")
                            obj.statusid = itm("statusid")
                            obj.isApproved = 1
                        End If
                        RetVal = obj.AddHO()
                        itm("retval") = RetVal
                        itm("message") = GetMessage(RetVal, BtnType)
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
                        Server.Transfer("Message.aspx?flg=NHO")
                    End If
                Else
                    Me.lblmessage.Text = "Please contact to System Administrator"
                End If

            End Try

        End Sub
        Private Function GetMessage(ByVal RetVal As Integer, ByVal BtnType As String) As String
            Dim msg As String = Nothing
            If BtnType = "Submit" Then
                Select Case RetVal
                    Case 0
                        msg = "Stop hand over request has been sucessfully saved."
                    Case -1
                        msg = "Stop cannot be request for handover because stop status is changed."
                    Case -3
                        msg = "Contact to system administrator."
                    Case -4
                        msg = "Stop used in dailyrun after handover date."
                    Case -5
                        msg = "Hand over date should not be less than Taken over date."
                    Case -6
                        msg = "Stop data entry still not completed."
                End Select
            ElseIf BtnType = "Approve" Then
                Select Case RetVal
                    Case 0
                        msg = "Stop hand over request has been sucessfully saved and approved."
                    Case -1
                        msg = "Stop cannot be request & approve for handover because stop status is changed."
                    Case -3
                        msg = "Contact to system administrator."
                    Case -4
                        msg = "Stop used in dailyrun after handover date."
                    Case -5
                        msg = "Hand over date should not be less than Taken over date."
                    Case -6
                        msg = "Stop data entry still not completed."
                End Select
            End If
            Return msg
        End Function

        Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
            If Page.IsValid Then
                Call SubmitValues(False, "Submit")
                Call BindStopHO(Nothing)
            End If
        End Sub

        Protected Sub btnSubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmitexit.ServerClick
            If Page.IsValid Then
                Call SubmitValues(True, "Submit")
                Call BindStopHO(Nothing)
            End If
        End Sub

#Region "Old Functionality Code"


        'Private Function GetDataGridDataSet() As DataTable
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim t_stopdetail As New DataTable
        '    Dim dgr As DataGridItem
        '    t_stopdetail.TableName = "t_stopdetail"
        '    Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
        '    Dim HOdate As New DataColumn("HOdate", System.Type.GetType("System.String"))
        '    Dim newstatusid As New DataColumn("newstatusid", System.Type.GetType("System.Int64"))
        '    Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int64"))
        '    Dim HOreasonid As New DataColumn("HOreasonid", System.Type.GetType("System.Int64"))
        '    Dim HOaddedby As New DataColumn("HOaddedby", System.Type.GetType("System.Int64"))


        '    t_stopdetail.Columns.Add(stopid)
        '    t_stopdetail.Columns.Add(HOdate)
        '    t_stopdetail.Columns.Add(newstatusid)
        '    t_stopdetail.Columns.Add(statusid)
        '    t_stopdetail.Columns.Add(HOreasonid)
        '    t_stopdetail.Columns.Add(HOaddedby)
        '    Dim dr As DataRow
        '    For Each dgr In Me.dgHOstop.Items
        '        Dim chk As CheckBox
        '        chk = CType(dgr.FindControl("chk"), CheckBox)
        '        If chk.Checked = True Then
        '            Dim txthodate As TextBox
        '            Dim ddlreason As DropDownList
        '            txthodate = CType(dgr.FindControl("txthodate"), TextBox)
        '            ddlreason = CType(dgr.FindControl("ddlreason"), DropDownList)

        '            dr = t_stopdetail.NewRow()
        '            dr("stopid") = Me.dgHOstop.DataKeys(dgr.ItemIndex)
        '            stopids = Me.dgHOstop.DataKeys(dgr.ItemIndex) & "," & stopids
        '            dr("HOdate") = objcommon.GetUSFormatDate(txthodate.Text)
        '            dr("HOreasonid") = ddlreason.SelectedItem.Value
        '            dr("HOaddedby") = Session("userid")
        '            t_stopdetail.Rows.Add(dr)
        '        End If
        '    Next
        '    objcommon.Dispose()
        '    Return t_stopdetail
        'End Function
        'Private Sub GetChange()
        '    Dim conn As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
        '    Dim dt As New DataTable
        '    dt = GetDataGridDataSet()

        '    Dim where As String = "where statusid=" & ConfigurationManager.AppSettings("StopActive") & " and stopid in (" & stopids.Substring(0, stopids.Length - 1) & ")"
        '    Dim sda As New SqlDataAdapter("select stopid,HOdate,statusid as newstatusid,statusid,HOreasonid,HOaddedby from T_Stop " & where, conn)
        '    Dim sc As New SqlCommand()
        '    sda.InsertCommand = sc
        '    sc.Connection = conn
        '    sc.CommandText = "SP_InsertStopHandOver"
        '    sc.CommandType = CommandType.StoredProcedure
        '    Dim sqlparam(6) As SqlParameter

        '    sqlparam(0) = New SqlParameter("@stopid", SqlDbType.Int)
        '    sqlparam(0).SourceColumn = "stopid"
        '    sqlparam(0).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(0))

        '    sqlparam(1) = New SqlParameter("@HOdate", SqlDbType.DateTime)
        '    sqlparam(1).SourceColumn = "HOdate"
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

        '    sqlparam(4) = New SqlParameter("@HOreasonid", SqlDbType.Int)
        '    sqlparam(4).SourceColumn = "HOreasonid"
        '    sqlparam(4).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(4))

        '    sqlparam(5) = New SqlParameter("@HOaddedby", SqlDbType.Int)
        '    sqlparam(5).SourceColumn = "HOaddedby"
        '    sqlparam(5).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(5))
        '    Dim ds As New DataSet()
        '    sda.Fill(ds, "T_StopDetail")

        '    For Each itm As DataRow In dt.Rows
        '        Dim dr As DataRow
        '        dr = ds.Tables("T_stopdetail").NewRow()
        '        dr("stopid") = itm("stopid")
        '        dr("HOdate") = itm("HOdate")
        '        dr("newstatusid") = ConfigurationManager.AppSettings("StopHOrequest")
        '        dr("statusid") = ConfigurationManager.AppSettings("StopActive")
        '        dr("HOreasonid") = itm("HOreasonid")
        '        dr("HOaddedby") = itm("HOaddedby")
        '        ds.Tables("T_stopdetail").Rows.Add(dr)
        '    Next

        '    sda.Update(ds, "T_StopDetail")
        '    ds.AcceptChanges()
        '    sda.Dispose()
        '    sc.Dispose()
        '    conn.Close()
        'End Sub

        'Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
        '    Try
        '        If Page.IsValid Then
        '            If GetDataGridCount() >= 1 Then
        '                Call GetChange()
        '                Call BindStopHO(Nothing)
        '                Dim jscript As String
        '                jscript = "<script language=JavaScript>window.opener.location.reload()<" & "/" & "script>"
        '                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '                Me.lblmessage.Text = "Stops has been hand overed successfully."
        '            Else
        '                Me.lblmessage.Text = "Please select atleast one stop."
        '            End If
        '        Else
        '            Me.pnlerrorsummary.Visible = True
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

        Protected Sub dgHOstop_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgHOstop.PageIndexChanged
            Me.dgHOstop.CurrentPageIndex = e.NewPageIndex
            Call BindStopHO(Nothing)
        End Sub

        Protected Sub btnapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnapprove.ServerClick
            If Page.IsValid Then
                Call SubmitValues(False, "Approve")
                Call BindStopHO(Nothing)
            End If
        End Sub

        Protected Sub btnapproveexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnapproveexit.ServerClick
            If Page.IsValid Then
                Call SubmitValues(True, "Approve")
                Call BindStopHO(Nothing)
            End If
        End Sub
    End Class
End Namespace

