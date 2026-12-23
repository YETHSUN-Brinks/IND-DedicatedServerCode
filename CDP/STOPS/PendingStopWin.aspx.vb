Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS

    Partial Class PendingStopWin
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean

        Private branchid As String
        Private customerid As Integer
        Private stopid As String
        Private customstopid As String
        Private Stopname As String
        Private fdate As String
        Private status As Boolean = True

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            If Not Page.IsPostBack Then

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            dgcdp.CurrentPageIndex = 0
            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                dgcdp.PageSize = 17 'PAGE_SIZE
                dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                ibsearch.Attributes.Add("onClick", "return CheckTodate(); ")
                'txtfromdate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txtfromdate.ClientID & "','Pickup Date');")
            BindBranch()
            BindCustomer(-1)
            If Convert.ToInt16(Request.QueryString("flg")) = 1 Then
                lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
            Else
                lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
            End If
                'lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
            ddlbranch.ClearSelection()
            ddlbranch.Items.FindByValue(0).Selected = True
                BindCDP("branchname")
            txtfromdate.Text = objcommon.getBritishFormatDate(Now())

            End If
        End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
        '******************************
        'Binds a Data Grid '
        '******************************
        Private Overloads Sub BindCDP(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.CdpIncompelteStop
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common


        
            Dim branchidser As Boolean = False
            Dim strval As String = ""
            Dim arr As String()
            arr = ConfigurationManager.AppSettings("branchid").Split(",")
            For i As Integer = 0 To arr.Length - 1
                strval = arr(i)

                If Session("branchid") = strval Then
                    branchidser = True
                    If Not status Then
                        Obj.stopname = Stopname
                        Obj.Branchids = branchid
                        Obj.customerid = customerid
                        Obj.Customerstopid = customstopid
                        Obj.InStopids = stopid
                        Obj.Fromdate = fdate
                    Else
                        Obj.stopname = Stopname
                        Obj.Branchids = Session("branchids")
                        Obj.customerid = customerid
                        Obj.Customerstopid = customstopid
                        Obj.InStopids = stopid
                        Obj.Fromdate = fdate
                    End If

                    Dim GetAtm As DataSet = Obj.Getpenddingstops()
                    dgcdp.DataSource = GetAtm
                    dgcdp.DataBind()
                    Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, GetAtm.Tables(0).Rows.Count)
                    Exit For
                End If
               
            Next

            If branchidser = False Then
                Obj.WhereClause = lblsearch.Text
                Dim GetAtm As ArrayList = Obj.GetIncompelteStop(False)
                dgcdp.DataSource = GetAtm
                dgcdp.DataBind()
                Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, GetAtm.Count)
            End If



            'If Not ComandName Is Nothing Then SortOrder = ComandName
            '' Toggle sort order
            'If Not SortAscending Then
            '    Obj.OrderBy = "Order by " & SortOrder & " desc "
            '    Image = IMAGE_DOWN1
            'Else
            '    Obj.OrderBy = "Order by " & SortOrder
            '    Image = IMAGE_UP1
            'End If


            ' Get and Sets the record count and page defenition

            Obj.Dispose()

        End Sub 'BindATM
        '******************************
        'Binds a Branch dropdownlist'
        '******************************
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub 'dgtm_PageIndexChanged
        '**********************************************************************************
        'dgatm_ItemDataBound called when Item gets bound to a datagrid
        '**********************************************************************************
        Private Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound
            Dim ibsort As ImageButton
            Dim hladd As HyperLink
            Dim branchid, lbstopid, customerid, billtocustomerid As String
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    'FindControl() finds a control in the datagrid'
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    lbstopid = CType(e.Item.FindControl("lbstopid"), Label).Text
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    hladd.ToolTip = "Add Information"
                    branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text
                    customerid = CType(e.Item.FindControl("lblcustomerid"), Label).Text
                    billtocustomerid = CType(e.Item.FindControl("lblbilltocustomerid"), Label).Text
                    hladd.Attributes.Add("href", "javascript:viewaddcit(3, " & branchid & "," & billtocustomerid & "," & customerid & "," & lbstopid & ",'" & txtfromdate.Text.Trim & "');")
                Case (ListItemType.AlternatingItem)
                    lbstopid = CType(e.Item.FindControl("lbstopid"), Label).Text
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    hladd.ToolTip = "Add Information"
                    branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text
                    customerid = CType(e.Item.FindControl("lblcustomerid"), Label).Text
                    customerid = CType(e.Item.FindControl("lblcustomerid"), Label).Text
                    billtocustomerid = CType(e.Item.FindControl("lblbilltocustomerid"), Label).Text
                    hladd.Attributes.Add("href", "javascript:viewaddcit(3, " & branchid & "," & billtocustomerid & "," & customerid & "," & lbstopid & ",'" & txtfromdate.Text.Trim & "');")


            End Select
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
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
        ' SortAscending property is tracked in ViewState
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
        '***************************************
        'bind datagrid with filtered records
        '***************************************
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            status = False
            Dim Obj As New BrinksArya.BusinessLogicLayer.CdpIncompelteStop
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                dgcdp.CurrentPageIndex = 0
                strQuery.Append(" where stopid not in(select stopid from T_cdpStopEntry where pickupdate='" & ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim) & " ')")
                If Convert.ToInt32(ddlbranch.SelectedValue) > 0 Then
                    branchid = ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)

                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                Else
                    branchid = Session("branchids")

                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid in(" & Session("branchids") & ")")
                End If

                If Convert.ToInt32(ddlcustname.SelectedItem.Value) > 0 Then
                    customerid = ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)
                    If strQuery.Length = 0 Then strQuery.Append(" where customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                End If

                If Not txtstopid.Text.Trim.Equals("") Then
                    stopid = ObjCommon.StringHandler(txtstopid.Text.Trim)
                    If strQuery.Length = 0 Then strQuery.Append(" where stopname like '%" & ObjCommon.StringHandler(txtstopid.Text.Trim) & "%'") Else strQuery.Append(" and stopname like '%" & ObjCommon.StringHandler(txtstopid.Text.Trim) & "%'")
                Else
                    stopid = Nothing
                End If

                If Not txtcuststopid.Text.Trim.Equals("") Then
                    customstopid = ObjCommon.StringHandler(txtcuststopid.Text.Trim)
                    If strQuery.Length = 0 Then strQuery.Append(" where customerunid like '%" & ObjCommon.StringHandler(txtcuststopid.Text.Trim) & "%'") Else strQuery.Append(" and customerunid like '%" & ObjCommon.StringHandler(txtcuststopid.Text.Trim) & "%'")
                Else
                    customstopid = Nothing


                End If
                If Not txtstopname.Text.Trim.Equals("") Then

                    Stopname = ObjCommon.StringHandler(txtstopname.Text.Trim)

                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stopdesc like '%" & ObjCommon.StringHandler(txtstopname.Text.Trim) & "%'") Else strQuery.Append(" and stopdesc like '%" & ObjCommon.StringHandler(txtstopname.Text.Trim) & "%'")
                End If

                If Not txtfromdate.Text.Trim.Equals("") Then

                    fdate = ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)

                End If

                'If Not txtfromdate.Text.Trim.Equals("") And Not txttodate.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE pickupdate between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'") Else strQuery.Append(" and pickupdate between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'")
                'End If





                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        Public Function GetDate(ByVal Date1 As Date) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub dgcdp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindCustomer(ddlbranch.SelectedItem.Value)
        End Sub

        Protected Sub txtstopname_TextChanged(sender As Object, e As System.EventArgs) Handles txtstopname.TextChanged

        End Sub
    End Class
End Namespace
